using System;
namespace Concert {
    sealed partial class Council {
        bool AvoidMinePartner(int who,int other){
            if(W.Countries[who].Human)return false;
            var g=Gov(who);
            return g.LastEnemy==other && g.LastLoss>=0 && W.Turn-g.LastLoss<=Duration(4);
        }

        // Only the host's own deliveries count. A stalled order, another empire's
        // stock or a deposit somewhere on the map is not an alternative supply.
        bool HasMineSupply(int host,int resource){
            foreach(var l in S.Leases)
                if(l.Operator==host && l.Resource==resource && MineInService95(l))return true;
            if(W.Market!=null)for(int seller=0;seller<W.Count;seller++){
                if(!W.AtPeace(host,seller))continue;
                var scope=RestrictionsFor(host,seller);
                foreach(var f in Imports(host,seller))
                    if(f.Resource==resource && scope.SimulatedDelivery(f)>0)return true;
            }
            return false;
        }

        int MineRoyaltyFloor(Lease a,int share){
            int unit=HasMineSupply(a.Host,a.Resource)?5:8;
            if(W.Friends(a.Host,a.Operator))unit-=2;
            if(SupplyDependence(a.Host,a.Operator)>=30)unit+=2;
            if(a.Duration>Duration(12))unit+=2;
            // Round once over the full term, as in SettleProduction. The operator
            // already funds a new extractor. No construction credit on a reuse.
            long shipped=Concert.Terms.OperatorUnits((long)a.Quantity*a.Duration,share);
            long rate=(shipped*unit+a.Duration-1)/a.Duration-Math.Min(5,a.Cost/a.Duration);
            return (int)Math.Min(100000,Math.Max(1,rate));
        }

        void HostMineReply(Lease a){
            int host=a.Host;
            bool wantsShare=Gov(host).Policy==Doctrine.Independence || W.Countries[host].Has(65536);
            int floor=MineRoyaltyFloor(a,a.Share);
            bool works=a.Share>50 && a.Fee<a.Cost/60;
            bool split=works || a.Share>50 && (wantsShare || a.Share==100 && a.Fee<floor);
            bool buy=CanBuyOil(host,a.Price,PlantValue(a));
            if(buy && !split && a.Fee>=floor){MineAnswer(host,a.Id,true);return;}
            if(a.Countered){MineAnswer(host,a.Id,false);return;}
            // Price only the units the revised contract will actually deliver.
            int fee=Math.Max(a.Fee,split?MineRoyaltyFloor(a,50):floor);
            if(split)fee=Math.Max(fee,Math.Min(100000,a.Cost/40));
            MineCounter(host,a.Id,fee,split?50:a.Share,buy?a.Price:0);
        }
    }
}
