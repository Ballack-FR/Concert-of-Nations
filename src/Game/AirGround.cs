using System;
using System.Reflection;
using Amplitude.Mercury;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;

namespace Concert {
    sealed partial class Native {
        static class AirGround {
            static readonly FieldInfo terrain=Field(Ground.world,"TileInfo"),
                ordinary=Field(SimType("DepartmentOfTheInterior"),"ExploitationDefinition"),
                kind=Field(Ground.dist,"DistrictType"),settlement=Field(Ground.dist,"Settlement"),
                pool=Field(Ground.array.FieldType.GetElementType(),"PoolableIndex");

            // FreeConstructionInfo clears IsInQueue without clearing the tile index.
            // AllocateConstructionInfo sets both synchronously when AddConstruction runs.
            internal static bool Slot(object world,int tile,object added=null){
                var map=(int[])Ground.construction.GetValue(world);
                if(map==null || tile<0 || tile>=map.Length)return false;
                int index=map[tile];
                if(index<0)return added==null && AirGroundRule.Free(index,false,false);
                var jobs=(PoolAllocator<ConstructionInfo>)Ground.jobs.GetValue(world);
                if(jobs==null || index>=jobs.Capacity)return false;
                var entry=jobs[index];
                bool known=entry.PoolAllocationIndex==index && entry.TileIndex==tile;
                return added==null?AirGroundRule.Free(index,known,entry.IsInQueue):
                    known && entry.IsInQueue && (int)pool.GetValue(added)==index;
            }

            // Automatic exploitation is the game's undeveloped ground. Only that
            // exact definition may be upgraded in place, never an extension or ruin.
            internal static bool Read(object world,object city,object host,int tile,out ulong key){
                key=0;
                if(!TerreLibre36(city,host,tile))return false;
                var map=(SimulationEntityGUID[])AirportWorks.districts.GetValue(null);
                if(map==null || tile<0 || tile>=map.Length)return false;
                var district=Ground.getDistrict.Invoke(city,new object[]{tile});
                if(district==null)return AirGroundRule.Eligible(map[tile],0,false,false,false);
                key=Aviation.Key(district);
                if(key==0 || (DistrictTypes)kind.GetValue(district)!=DistrictTypes.Exploitation)return false;
                var definition=ordinary.GetValue(null);
                bool automatic=definition!=null && ReferenceEquals(definition,Ground.label.GetValue(district));
                bool same=ReferenceEquals(Entity(settlement.GetValue(district)),city) &&
                    ReferenceEquals(Aviation.owner.GetValue(district,null),host) && Aviation.Tile(district)==tile;
                var tiles=((ArrayWithFrame<TileInfo>)terrain.GetValue(world)).Data;
                return tiles!=null && tile<tiles.Length &&
                    AirGroundRule.Eligible(map[tile],key,automatic,same,tiles[tile].HasPOI());
            }
        }
    }
}
