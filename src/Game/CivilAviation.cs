using System;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;
using Planner=Amplitude.Mercury.Interop.AI;
using Places=Amplitude.Mercury.Interop.AI.Entities;
namespace Concert {
    sealed partial class Native {
        static class Aviation {
            internal static readonly FieldInfo airports=Field(Empire,"Airports"),position=Field(Ground.dist,"WorldPosition"),
                guid=Field(SimType("SimulationEntity"),"GUID"),status=Field(Ground.dist,"DistrictStatus"),inactive=Field(Ground.dist,"InactiveFlags"),
                oil=Field(Empire,"Resource06AccessCount"),required=Field(Empire,"AirportUseOilPrerequisite");
            internal static readonly PropertyInfo count=Prop(airports.FieldType,"Count"),item=Prop(airports.FieldType,"Item"),
                owner=Prop(Ground.dist,"Empire"),army=Prop(SimType("Army"),"EmpireIndex");
            internal static readonly MethodInfo tile=Method(position.FieldType,"ToTileIndex"),
                visible=Method(Ground.visible.FieldType,"IsWorldPositionVisibleFor",typeof(int),typeof(int)),
                use=Method(Affairs.foreign.FieldType,"HasUseTransportAbility",typeof(int)),
                land=Method(Affairs.foreign.FieldType,"HasCrossCityAbilityWithMe",typeof(int));
            internal static int Tile(object d)=>(int)tile.Invoke(position.GetValue(d),null);
            internal static bool Visible(int at,int guest)=>
                (bool)visible.Invoke(Ground.visible.GetValue(null),new object[]{at,guest});
            internal static ulong Key(object entity)=>(SimulationEntityGUID)guid.GetValue(entity);
            internal static bool Usable(object d)=>Convert.ToInt32(status.GetValue(d))==0 && Convert.ToInt64(inactive.GetValue(d))==0;
            internal static bool Fuel(object e)=>((EditableProperty)oil.GetValue(e)).Value.Raw>=((Property)required.GetValue(e)).Value.Raw;
        }
        static bool portsInstalled;
        static Council portPolicy;
        static Native portBank;
        internal static volatile RouteSnapshot RoutePlan;
        internal static void ClearAir(){RoutePlan=null;portPolicy=null;portBank=null;}
        internal static void ArmAir(bool enabled){portsInstalled=enabled;ClearAir();}
        internal void PublishAir(Council c){
            if(!portsInstalled || c.S.Cash.Frozen || c.W.Air==null || Sidelined() || c.S.Turn!=Turn(sandbox)){ClearAir();return;}
            portBank=this;portPolicy=c;
            RoutePlan=c.S.Ports.Count==0 && c.S.Resolutions.Count==0?null:c.RoutesForAI();
        }
        bool Sidelined()=>!ReferenceEquals(sandbox,Current) || !OnThread(sandbox) || Online(sandbox);
        internal AirportMap ReadAir(Frame w){
            if(!portsInstalled || Sidelined())return null;
            try{
                var map=new AirportMap(Count);
                var sight=Ground.visible.GetValue(null);
                for(int h=0;h<Count;h++){
                    if(!w.Active(h))continue;
                    object owner=At(h),ports=Aviation.airports.GetValue(owner);
                    map.ShortFuel[h]=!Aviation.Fuel(owner);
                    int n=(int)Aviation.count.GetValue(ports,null);
                    for(int k=0;k<n;k++){
                        var d=Aviation.item.GetValue(ports,new object[]{k});
                        if(d==null || !ReferenceEquals(Aviation.owner.GetValue(d,null),owner))return null;
                        int tile=Aviation.Tile(d);
                        uint seen=0;
                        for(int i=0;i<Count;i++)if(w.AtPeace(i,h) && (bool)Aviation.visible.Invoke(sight,new object[]{tile,i}))
                            seen|=1u<<i;
                        map.Add(h,tile,Aviation.Key(d),seen,Aviation.Usable(d),
                            BailLibre36(d,owner,tile));
                    }
                }
                // Le droit général existe aussi avant la première piste.
                // Son indication ne doit pas trahir un aéroport hors de vue.
                for(int h=0;h<Count;h++)for(int i=0;i<Count;i++){
                    if(!w.AtPeace(i,h))continue;
                    object office=Affairs.foreign.GetValue(At(i));
                    object[] target={h};
                    map.Public[i,h]=(bool)Aviation.use.Invoke(office,target) && (bool)Aviation.land.Invoke(office,target);
                }
                // Called only for a currently usable right and a visible alternative.
                int observed=w.Turn;
                w.AirportDistance95=(first,second)=>Sidelined() || Turn(sandbox)!=observed
                    ?-1:WorldPosition.GetTileIndexDistance(first,second);
                return map;
            }catch(Exception e){ReadError="Aéroports • "+e.GetBaseException().GetType().Name;return null;}
        }
        // Only flight targeting and the two airport validators consult this
        // permission. Transport and movement rights remain unchanged.
        static AirPermit Permission(int i,object d){
            var n=portBank;var c=portPolicy;
            if(n==null || c==null || n.Sidelined() || c.S.Turn!=Turn(n.sandbox) || d==null || c.S.Cash.Frozen ||
                !c.W.Active(i) || c.S.Ports.Count==0 && c.S.Resolutions.Count==0)return AirPermit.Native;
            object e=Aviation.owner.GetValue(d,null);
            if(e==null || !Major.IsInstanceOfType(e))return AirPermit.Native;
            int h=(int)index.GetValue(e);
            if(!c.W.AtPeace(i,h) || !ReferenceEquals(n.At(h),e) || !(bool)alive.GetValue(e) || !(bool)alive.GetValue(n.At(i)))
                return AirPermit.Native;
            var pair=((Array)relations.GetValue(n.At(i))).GetValue(h);
            var reverse=((Array)relations.GetValue(e)).GetValue(i);
            int a=Convert.ToInt32(stance.GetValue(pair)),b=Convert.ToInt32(stance.GetValue(reverse));
            if(a<2 || a>=7 || b<2 || b>=7)return AirPermit.Native;
            var mode=c.AirPolicy(i,h,Aviation.Tile(d),Aviation.Key(d));
            return AirPermitRules.Local(mode) && !Aviation.Usable(d)?AirPermit.Native:mode;
        }
        static class FlightOccupant {
            static readonly FieldInfo armies=Field(AirportWorks.districts.DeclaringType,"ArmyMap");
            static readonly MethodInfo invisible=Method(SimType("StealthAncillary"),"IsCollectionInvisible",SimType("UnitCollection"),Major);
            internal static bool Matches(Native n,int guest,int tile,SimulationEntityGUID source,object occupant,
                int targetEmpire,SimulationEntityGUID target){
                int owner=(int)Aviation.army.GetValue(occupant,null);
                if(owner!=guest){
                    // The evaluator already resolved this army at the tile. Do not
                    // recover an invisible unit's GUID or read its position.
                    if(targetEmpire!=-1 || target!=SimulationEntityGUID.Zero)return false;
                    bool hidden=(bool)invisible.Invoke(null,new object[]{occupant,n.At(guest)});
                    return AirPermitRules.HiddenFlightArmy(guest,owner,targetEmpire,target,hidden);
                }
                var map=(SimulationEntityGUID[])armies.GetValue(null);
                return map!=null && tile<map.Length &&
                    AirPermitRules.OwnFlightArmy(guest,targetEmpire,source,target,Aviation.Key(occupant),map[tile]);
            }
        }
        // SetActionAndTargetGUID clears the district on a failed transport check.
        // Resolve it from the same map, then leave all flight checks to the game.
        internal static object FlightTarget(int tile,SimulationEntityGUID source,object army,object occupant,
            int targetEmpire,SimulationEntityGUID target,out int host,out SimulationEntityGUID key){
            host=-1;key=SimulationEntityGUID.Zero;
            var n=portBank;var c=portPolicy;
            if(n==null || c==null || n.Sidelined() || tile<0 || army==null || source==SimulationEntityGUID.Zero ||
                c.S.Turn!=Turn(n.sandbox) || c.S.Turn!=c.W.Turn || c.S.Cash.Frozen || c.S.Ports.Count==0 ||
                c.W.Air==null || Aviation.Key(army)!=(ulong)source)return null;
            int guest=(int)Aviation.army.GetValue(army,null);
            var map=(SimulationEntityGUID[])AirportWorks.districts.GetValue(null);
            if(!c.W.Active(guest) || map==null || tile>=map.Length || map[tile]==SimulationEntityGUID.Zero)return null;
            bool visible=Aviation.Visible(tile,guest);
            if(!visible)return null;
            var city=n.CityAt(tile);if(city==null)return null;
            var district=Ground.getDistrict.Invoke(city,new object[]{tile});
            if(district==null || !(Ground.label.GetValue(district) is AirportDefinition) ||
                Aviation.Tile(district)!=tile || Aviation.Key(district)!=(ulong)map[tile])return null;
            var mode=Permission(guest,district);
            if(!AirPermitRules.Local(mode) || !Passage133(army,district))return null;
            var owner=Aviation.owner.GetValue(district,null);
            host=(int)index.GetValue(owner);key=map[tile];
            var site=c.W.Air.Find(host,tile,key);
            bool transport=(bool)Aviation.use.Invoke(Affairs.foreign.GetValue(n.At(guest)),new object[]{host});
            if(!AirPermitRules.MayTarget(mode,site,guest,visible,transport))return null;
            if(occupant!=null && !FlightOccupant.Matches(n,guest,tile,source,occupant,targetEmpire,target))return null;
            var ports=Aviation.airports.GetValue(owner);
            int count=(int)Aviation.count.GetValue(ports,null);
            for(int i=0;i<count;i++)if(ReferenceEquals(Aviation.item.GetValue(ports,new object[]{i}),district))return district;
            return null;
        }
        internal static void Departure(object empire,object army,ref ArmyActionFailureFlags flags){
            var n=portBank;
            if(n==null || army==null || empire==null || !Major.IsInstanceOfType(empire) || n.Sidelined())return;
            int tile=((WorldPosition)Transit133.position.GetValue(army)).ToTileIndex();
            if(tile<0 || (int)Aviation.army.GetValue(army,null)!=(int)index.GetValue(empire))return;
            int i=(int)index.GetValue(empire);
            if(i<0 || i>=n.Count || !ReferenceEquals(n.At(i),empire))return;
            var settlement=n.CityAt(tile);if(settlement==null)return;
            var district=Ground.getDistrict.Invoke(settlement,new object[]{tile});
            var mode=Permission(i,district);
            ArmyActionFailureFlags barrier=ArmyActionFailureFlags_Part1.DiplomaticActionRequired;
            if(mode==AirPermit.Embargo)flags=flags|barrier;
            // The original method returns before checking fuel when diplomacy fails.
            else if(AirPermitRules.Local(mode) && flags==barrier && Passage133(army,district))
                flags=AirPermitRules.MayDepart(mode,true,Aviation.Fuel(empire))?VerifierGroupe133(army):
                    (ArmyActionFailureFlags)ArmyActionFailureFlags_Part1.NotEnoughStrategicResources;
        }
        internal static void Arrival(object district,object army,ref AvailableAirportFailureFlags flags){
            if(portBank==null || army==null || district==null || portBank.Sidelined())return;
            int guest=(int)Aviation.army.GetValue(army,null);
            var mode=Permission(guest,district);
            // Direct orders can bypass the cursor. Recheck sight on the simulation
            // thread before removing a diplomatic failure for this exact airport.
            bool visible=AirPermitRules.Local(mode) && Aviation.Visible(Aviation.Tile(district),guest)
                && Passage133(army,district);
            flags=(AvailableAirportFailureFlags)AirPermitRules.Arrival(mode,(uint)flags,visible);
        }
    }
    public sealed partial class Plugin {
        void HookAir(){
            Native.ArmAir(false);
            try{
                var army=Native.SimType("Army");var district=Native.SimType("District");
                Hook(Native.SimType("SimulationEvaluator"),"SetActionAndTargetGUID",
                    new[]{typeof(int),typeof(SimulationEntityGUID),typeof(PathArmyAction),army,typeof(int).MakeByRefType(),
                    typeof(PathArmyAction).MakeByRefType(),typeof(SimulationEntityGUID).MakeByRefType(),army.MakeByRefType(),
                    district.MakeByRefType()},null,nameof(AirTargetFactory));
                Hook(Native.SimType("ArmyActionHelper"),"FillUseAirportFailures",
                    new[]{Native.SimType("Empire"),army,typeof(ArmyActionFailureFlags).MakeByRefType()},null,nameof(AirDeparture));
                Hook(Native.SimType("DepartmentOfTransportation"),"GetDestinationAirportFailureFlags",
                    new[]{district,army,typeof(int)},null,nameof(AirArrival));
                Hook(typeof(Places.Territory),"HasUsableAirport",new[]{typeof(Places.MajorEmpire),typeof(bool)},null,nameof(RouteAirport));
                Native.ArmAir(true);
            }catch(Exception e){Logger.LogWarning("Aéroports indisponibles • "+e.GetBaseException().Message);}
        }
        // HarmonyX resolves this factory before patching. The two out parameters
        // require the exact internal Army& and District& types, not object&.
        static MethodInfo AirTargetFactory(MethodBase original)=>
            typeof(Plugin).GetMethod(nameof(AirTarget),BindingFlags.Static|BindingFlags.NonPublic)
                .MakeGenericMethod(Native.SimType("Army"),Native.SimType("District"));
        static void AirTarget<TArmy,TDistrict>(int __0,SimulationEntityGUID __1,PathArmyAction __2,TArmy __3,
            ref int __4,ref PathArmyAction __5,ref SimulationEntityGUID __6,ref TArmy __7,ref TDistrict __8)
            where TArmy:class where TDistrict:class {
            if(!AirPermitRules.MissingFlight((int)__2,(int)__5,__4,__6,__7!=null,__8!=null))return;
            try{
                var district=Native.FlightTarget(__0,__1,__3,__7,__4,__6,out var host,out var key) as TDistrict;
                if(district==null)return;
                // With a native army target, even its cleared identifiers belong to the game.
                if(__7==null){__4=host;__6=key;}
                __8=district;
            }catch(Exception){Native.ArmAir(false);}
        }
        static void RouteAirport(Places.Territory __instance,Places.MajorEmpire __0,ref bool __result){
            var plan=Native.RoutePlan;
            if(plan==null || ReferenceEquals(live,null) || !Solo144(live.owner) || __instance==null || __0==null || !__instance.Info.IsOwnedByCity)return;
            var game=Planner.Snapshots.Game;
            if(game==null)return;
            int visitor=__0.EmpireIndex,owner=__instance.Info.EmpireIndex,tile=__instance.AirportTileIndex;
            if(visitor==owner || tile<0)return;
            if(__result){
                __result=plan.Usable(true,game.Turn,visitor,owner,tile,0,false);return;
            }
            if(!__instance.HasAirport || __instance.Settlement==null)return;
            var districts=__instance.Settlement.Districts;
            if(districts==null)return;
            foreach(var d in districts)if(d.TileIndex==tile && d.SimulationEntityGUID!=0){
                __result=plan.Usable(false,game.Turn,visitor,owner,tile,d.SimulationEntityGUID,(int)d.DistrictStatus==0);
                return;
            }
        }
        static void AirDeparture(object __0,object __1,ref ArmyActionFailureFlags __2){
            try{Native.Departure(__0,__1,ref __2);}catch(Exception){Native.ArmAir(false);}
        }
        static void AirArrival(object __0,object __1,ref AvailableAirportFailureFlags __result){
            try{Native.Arrival(__0,__1,ref __result);}catch(Exception){Native.ArmAir(false);}
        }
    }
}
