using System;
using System.Collections.Generic;
using System.Reflection;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;

namespace Concert {
    sealed partial class Native {
        // Optional, read only. The game has already made and validated the order.
        // Never subscribe to the AI brain, issue an agent order or grant vision.
        static class Pursuit {
            static readonly Type army=SimType("Army"),unit=SimType("Unit"),
                collection=SimType("UnitCollection"),grid=SimType("World");
            static readonly FieldInfo entities=Field(Sandbox,"SimulationEntityRepository"),
                sight=Field(Sandbox,"VisibilityController"),map=Field(Sandbox,"World"),
                tiles=Field(Major,"TileInfo"),regions=Field(grid,"TerritoryInfo"),
                bits=Field(Major,"Bits"),carrier=Field(unit,"UnitCollection"),
                position=Field(collection,"WorldPosition"),id=Field(SimType("SimulationEntity"),"GUID"),
                shared=Field(army,"ForceEntityVisionShareEmpireBits"),flags=Field(army,"Flags");
            static readonly MethodInfo resolve=Method(entities.FieldType,"TryGetSimulationEntity",
                    typeof(SimulationEntityGUID),SimType("ISimulationEntity").MakeByRefType()),
                owner=Method(army,"get_EmpireIndex"),visible=Method(sight.FieldType,"IsWorldPositionVisibleFor",typeof(int),typeof(int)),
                explored=Method(sight.FieldType,"IsWorldPositionExploredFor",typeof(int),typeof(int)),
                invisible=Method(SimType("StealthAncillary"),"IsCollectionInvisible",collection,Major);

            internal static bool Ready()=>entities.GetValue(null)!=null && sight.GetValue(null)!=null && map.GetValue(null)!=null;
            static object FindEntity(SimulationEntityGUID key,Type kind){
                if(key==SimulationEntityGUID.Zero)return null;
                object[] args={key,null};
                if(!(bool)resolve.Invoke(entities.GetValue(null),args) || !kind.IsInstanceOfType(args[1]))return null;
                return (SimulationEntityGUID)id.GetValue(args[1])==key?args[1]:null;
            }
            static int Land(TileInfo[] cells,TerritoryInfo[] districts,int tile,int observer){
                if(tile<0 || tile>=cells.Length)return ArmyReport.Unknown;
                int region=cells[tile].TerritoryIndex;
                if(region<0 || region>=districts.Length)return ArmyReport.Unknown;
                var area=districts[region];
                bool known=(bool)explored.Invoke(sight.GetValue(null),new object[]{tile,observer});
                return ArmyReport.Territory(region,area.TerritoryIndex,known,area.Claimed,area.EmpireIndex);
            }
            internal static ArmyReport? Read(InfiltrationInfo effect,object empire){
                var target=FindEntity(effect.TargetGUID,army);
                var agent=FindEntity(effect.UnitGUID,unit);
                if(agent==null || target==null)return null;
                var source=Entity(carrier.GetValue(agent));
                if(!army.IsInstanceOfType(source) || (SimulationEntityGUID)id.GetValue(source)!=effect.ArmyGUID)return null;
                int observer=effect.ArmyEmpireIndex;
                var a=new ArmyReport{
                    Observer=observer,Target=effect.TargetEmpireIndex,
                    AgentOwner=(int)owner.Invoke(source,null),ArmyOwner=(int)owner.Invoke(target,null),
                    Since=effect.TurnCompleted,Remaining=effect.InfiltratedEffectTurnsRemaining,Total=effect.InfiltratedEffectTurnsTotal,
                    Decoy=(((ArmyFlags)flags.GetValue(target))&ArmyFlags.IsDecoy)!=0,
                    VisionGranted=((int)shared.GetValue(target)&(int)bits.GetValue(empire))!=0
                };
                if(!a.VisionGranted || a.Decoy || a.AgentOwner!=observer || a.ArmyOwner!=a.Target)return null;
                // TileIndex in the infiltration record is the initial target. Only
                // the observed army's *current* location can describe this front.
                WorldPosition here=(WorldPosition)position.GetValue(target);
                if(!here.IsWorldPositionValid())return null;
                int tile=here.ToTileIndex();
                var cells=((ArrayWithFrame<TileInfo>)tiles.GetValue(empire)).Data;
                if(cells==null || tile<0 || tile>=cells.Length)return null;
                a.TileVisible=(bool)visible.Invoke(sight.GetValue(null),new object[]{tile,observer});
                a.Hidden=(bool)invisible.Invoke(null,new object[]{target,empire});
                if(!a.TileVisible || a.Hidden)return null;
                var districts=((ArrayWithFrame<TerritoryInfo>)regions.GetValue(map.GetValue(null))).Data;
                if(districts==null)return null;
                a.Land=Land(cells,districts,tile,observer);
                if(a.Land==ArmyReport.Unknown)return null;
                int[] adjacent=new int[6];
                WorldPosition.FillNeighboursFromTileIndex(tile,adjacent);
                foreach(int next in adjacent){
                    if(next<0 || next>=cells.Length)continue;
                    if(ArmyReport.Border(observer,a.Land,Land(cells,districts,next,observer))){a.OnBorder=true;break;}
                }
                return a;
            }
        }

        void ObserveArmies(Frame w){
            if(!w.Rules.Agents)return;
            try{
                if(!Pursuit.Ready()){w.Rules.Agents=false;return;}
                var pool=(PoolAllocator<InfiltrationInfo>)Intelligence.Pool();
                List<ArmyReport> current=null;
                for(int slot=0;slot<pool.Capacity;slot++){
                    var row=pool[slot];
                    if(row.PoolAllocationIndex!=slot || row.InfiltrationType!=InfiltrationType.TrackArmy || row.ActionGuid!=0 ||
                        row.InfiltrationTurnsRemaining>0 || row.InfiltratedEffectTurnsRemaining<=0 ||
                        !w.Met(row.ArmyEmpireIndex,row.TargetEmpireIndex))continue;
                    try{
                        var fact=Pursuit.Read(row,At(row.ArmyEmpireIndex));
                        if(!fact.HasValue)continue;
                        if(current==null)current=new List<ArmyReport>();
                        current.Add(fact.Value);
                    }catch(Exception e){TrackingError=e.GetBaseException().GetType().Name;}
                }
                w.ReadTracking(current);
            }catch(Exception e){
                w.Rules.Agents=false;TrackingError=e.GetBaseException().GetType().Name;
            }
        }
        internal string TrackingError;
    }
}
