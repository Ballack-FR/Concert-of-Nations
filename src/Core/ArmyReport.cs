using System.Collections.Generic;
namespace Concert {
    // A report lives in a simulation frame. Only two yes/no observations can
    // enter the player's panel. Coordinates, agent identities and intentions never do.
    struct ArmyReport {
        internal int Observer,Target,AgentOwner,ArmyOwner,Land,Since,Total,Remaining;
        internal bool VisionGranted,TileVisible,Hidden,Decoy,OnBorder;
        internal const int Unknown=-2;
        internal static int Territory(int region,int actual,bool explored,bool claimed,int owner){
            if(!explored || region<0 || region!=actual)return Unknown;
            if(!claimed)return -1;
            return owner>=0 && owner<255?owner:Unknown;
        }
        internal static bool Border(int observer,int land,int adjacent){
            return observer>=0 && land>=-1 && adjacent>=-1 && (land==observer)!=(adjacent==observer);
        }
    }
    sealed partial class Frame {
        int reportTurn=-1;
        HashSet<(int watcher,int target)> border,tracked;
        HashSet<(int watcher,int land,int target)> present;
        internal void ReadTracking(IEnumerable<ArmyReport> current){
            reportTurn=-1;border=null;present=null;tracked=null;
            if(!Rules.Agents || current==null)return;
            foreach(var a in current){
                if(a.AgentOwner!=a.Observer || a.ArmyOwner!=a.Target || !Met(a.Observer,a.Target) ||
                   !a.VisionGranted || !a.TileVisible || a.Hidden || a.Decoy ||
                   a.Remaining<=0 || a.Remaining>a.Total || a.Since<0 || a.Since>Turn || a.Land< -1)continue;
                if(tracked==null)tracked=new HashSet<(int,int)>();
                tracked.Add((a.Observer,a.Target));
                if(a.OnBorder && AtPeace(a.Observer,a.Target)){
                    if(border==null)border=new HashSet<(int,int)>();
                    border.Add((a.Observer,a.Target));
                }
                if(!Met(a.Observer,a.Land) || !Met(a.Land,a.Target))continue;
                if(present==null)present=new HashSet<(int,int,int)>();
                present.Add((a.Observer,a.Land,a.Target));
            }
            reportTurn=Turn;
        }
        internal int TrackedEmpires(int observer){
            if(!Rules.Agents || reportTurn!=Turn || tracked==null)return 0;
            int count=0;
            foreach(var pair in tracked)if(pair.watcher==observer && Met(observer,pair.target))count++;
            return count;
        }
        internal bool BorderSeen(int observer,int target){
            return Rules.Agents && reportTurn==Turn && border!=null && AtPeace(observer,target) && border.Contains((observer,target));
        }
        internal bool TrackedInside(int observer,int client,int enemy){
            return Rules.Agents && reportTurn==Turn && present!=null && Met(observer,enemy) &&
                AtPeace(observer,client) && present.Contains((observer,client,enemy));
        }
    }
    sealed partial class Council {
        internal bool FollowedFront(int observer,int client,int enemy){
            return W.TrackedInside(observer,client,enemy) && ConfirmedWar(client,enemy) &&
                W.Fronts[client,enemy].First==enemy && (W.Friends(observer,client) || Shield(observer)?.Contains(client)==true);
        }
    }
}
