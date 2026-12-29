using System;
using System.Collections.Generic;
namespace Concert {
        sealed class MinePick117 {
            internal readonly Site Site;
            internal readonly Lease Lease;
            internal readonly int Partner,Direction;
            internal readonly bool Build;
            internal int Cost=>Site!=null?Site.Cost:Lease.Cost;
            internal int Tile=>Site!=null?Site.Tile:Lease.Tile;
            internal MinePick117(Panel p,int mode,int k){
                if(mode==0){
                    Site=p.Sites[k];Partner=Site.Host;Direction=-1;
                }else{
                    Lease=p.Leases[k];Partner=Lease.Party(p.Who);Direction=Lease.Operator==p.Who?-1:1;
                    Build=TradeWork.Construction(p,Lease);
                }
            }
            internal bool Eligible(Panel p)=>Site!=null || Lease.Blocage139==BlocageMine139.Aucun &&
                (Build || MineOffer16.Fresh(Lease) && !Lease.TermsChanged &&
                 Lease.Respondent==p.Who && p.Turn<=Lease.Opened+2);
            internal bool Together(MinePick117 a)=>a==null || Partner==a.Partner && Direction==a.Direction && Build==a.Build &&
                (Site==null)==(a.Site==null);
            internal bool Same(MinePick117 a){
                if(!Together(a) || Tile!=a.Tile || Cost!=a.Cost)return false;
                if(Site!=null)return Site.Pool==a.Site.Pool && Site.Resource==a.Site.Resource && Site.Quantity==a.Site.Quantity &&
                    Site.Operator==a.Site.Operator && Site.Built==a.Site.Built && Site.Transfer==a.Site.Transfer;
                var b=a.Lease;
                return Lease.Id==b.Id && Lease.Operator==b.Operator && Lease.Host==b.Host && Lease.Opened==b.Opened &&
                    Lease.Quantity==b.Quantity && Lease.Resource==b.Resource && Lease.Fee==b.Fee && Lease.Share==b.Share &&
                    Lease.Duration==b.Duration && Lease.Countered==b.Countered && Lease.Price==b.Price;
            }
        }
    sealed partial class Order {
        internal Order[] Group117=null;
        internal int Completed117=0;
    }
    static class MineBatch117 {
        // Only homogeneous, one-partner reviews. The live ledger is checked again
        // by Execute before each operation, with no retry on a failed settlement.
        internal static int Run(Order[] orders,int generation,int turn,int revision,int who,Func<Order,bool> apply){
            if(orders==null || orders.Length==0 || orders[0]==null)return 0;
            var first=orders[0];
            switch(first.Action){
                case Act.ProposeMine:case Act.AcceptMine:case Act.DeclineMine:case Act.CounterMine:case Act.BuildMine:break;
                default:return 0;
            }
            var ids=new HashSet<int>();
            foreach(var o in orders){
                if(o==null || o.Action!=first.Action || o.Other!=first.Other || o.Other==who || o.Who!=who ||
                    o.Generation!=generation || o.Turn!=turn || o.Revision!=revision ||
                    o.Action==Act.ProposeMine && o.ExpectedTile<0 || !ids.Add(o.Id))return 0;
            }
            int done=0;
            foreach(var o in orders){if(!apply(o))break;done++;}
            return done;
        }
    }
}
