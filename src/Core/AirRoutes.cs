using System.Collections.Generic;
namespace Concert {
    static class AirDestination {
        // The simulation can supply a fresher observation than the published map.
        internal static bool Visible(AirSite site,int guest,bool? live=null)=>
            site!=null && site.Ready && guest>=0 && guest<32 && guest!=site.Host && (live ?? site.Known(guest));
    }
    // All values are copied at publication. The AI thread must never access the
    // mutable sandbox, the ledger or Unity's presentation objects.
    sealed class RouteSnapshot {
        readonly int turn;
        readonly uint[] closed;
        readonly Dictionary<ulong,Stop> stops=new Dictionary<ulong,Stop>();
        sealed class Stop {
            internal int Tile,Host;
            internal uint Guests;
        }
        internal RouteSnapshot(Council c){
            turn=c.W.Turn;closed=new uint[c.W.Count];
            if(c.S.Cash.Frozen)return;
            foreach(var r in c.CollectiveTrade()){
                if(r.Kind!=Measure.Boycott)continue;
                closed[r.Issuer]|=1u<<r.Target;
                closed[r.Target]|=1u<<r.Issuer;
            }
            foreach(var a in c.S.Ports){
                if(!c.PortForPlanner(a))continue;
                Stop s;
                if(!stops.TryGetValue(a.Key,out s))stops.Add(a.Key,s=new Stop{Tile=a.Tile,Host=a.Host});
                s.Guests|=1u<<a.Guest;
            }
        }
        internal bool Usable(bool original,int now,int guest,int owner,int tile,ulong key,bool usable){
            if(now!=turn || guest==owner || guest<0 || owner<0 || guest>=closed.Length || owner>=closed.Length)return original;
            if((closed[guest] & (1u<<owner))!=0)return false;
            if(original || !usable || key==0 || tile<0)return original;
            Stop stop;
            return stops.TryGetValue(key,out stop) && stop.Host==owner && stop.Tile==tile && (stop.Guests & (1u<<guest))!=0;
        }
    }
    sealed partial class Council {
        internal bool PortForPlanner(PortDeal a)=>PortLive(a) && !W.Air.ShortFuel[a.Guest] &&
            AirDestination.Visible(W.Air.Find(a.Host,a.Tile,a.Key),a.Guest);
        internal RouteSnapshot RoutesForAI()=>new RouteSnapshot(this);
    }
}
