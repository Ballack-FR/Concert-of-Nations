using System;
namespace Concert {
    sealed partial class Frame {
        // Simulation only, like Fields and Market. Never exported to the HUD or the AI planner.
        internal Func<int,int,int> AirportDistance95=null;
    }
    sealed partial class Council {
        // A confirmed production round can owe zero units because the share is
        // rounded on cumulative output. Preserve a proven delivery stream until
        // production, payment or authority actually stops.
        internal bool MineInService95(Lease a){
            return W.Turn==S.Turn && !S.Cash.Frozen && a.Start>=0 && W.Turn>=a.Start &&
                W.Turn-a.Start<a.Duration && a.Shipped>0 && Dispatches.Producing(a,W.Turn) &&
                W.AtPeace(a.Operator,a.Host) && Sanction(a.Operator,a.Host)<2 &&
                !BlockedTrade(a.Operator,a.Host,a.Resource);
        }
        bool OtherSupply95(Lease mine){
            // Only deliveries to this operator count. A possible offer or a
            // second mine hosted by the same partner is not diversification.
            foreach(var a in S.Leases)
                if(a.Operator==mine.Operator && a.Host!=mine.Host && a.Resource==mine.Resource && MineInService95(a))
                    return true;
            if(W.Market!=null)for(int other=0;other<W.Count;other++){
                if(other==mine.Host || !W.AtPeace(mine.Operator,other))continue;
                var scope=RestrictionsFor(mine.Operator,other);
                foreach(var f in Imports(mine.Operator,other))
                    if(f.Resource==mine.Resource && scope.SimulatedDelivery(f)>0)return true;
            }
            return false;
        }
        bool NearbyLanding95(PortDeal right){
            if(W.AirportDistance95==null)return false;
            int visitor=right.Guest;
            bool near(int tile){
                // Match the minimum long haul in AirBuildIdeas. Never compare tile indices as distances.
                int distance=W.AirportDistance95(right.Tile,tile);
                return distance>0 && distance<8;
            }
            foreach(var site in W.Air.Sites){
                if(!site.Ready || site.Host==right.Host)continue;
                if(site.Host!=visitor && (!W.Air.Public[visitor,site.Host] || !AirDestination.Visible(site,visitor) ||
                    !W.AtPeace(visitor,site.Host) || Sanction(visitor,site.Host)>=2))continue;
                if(near(site.Tile))return true;
            }
            foreach(var other in S.Ports)
                if(other.Guest==visitor && other.Host!=right.Host && other.Start<=W.Turn &&
                    PortForPlanner(other) && near(other.Tile))return true;
            return false;
        }
        int AccessStake95(int client,int patron,int supply,ref bool byAir){
            if(supply>=45 || W.Turn!=S.Turn || S.Cash.Frozen)return supply;
            foreach(var a in S.Leases){
                if(a.Operator!=client || a.Host!=patron || !MineInService95(a))continue;
                if(!OtherSupply95(a))return 45;
                supply=Math.Max(supply,20);
            }
            var air=W.Air;
            if(supply>=15 || S.Ports.Count==0 || air==null || air.Public[client,patron] || air.ShortFuel[client] || !air.Home(client))return supply;
            foreach(var right in S.Ports){
                if(right.Guest!=client || right.Host!=patron || right.Start>W.Turn || !PortForPlanner(right))continue;
                int weight=NearbyLanding95(right)?5:15;
                if(weight>supply){byAir=true;supply=weight;}
                if(supply==15)break;
            }
            return supply;
        }
    }
}
