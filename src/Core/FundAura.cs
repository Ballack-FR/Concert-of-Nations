using System;
using System.Collections.Generic;

namespace Concert {
    sealed partial class Records {
        // A missing marker means the save predates this rule. Keep all existing ballots native.
        public int AuraSince=-1;
    }

    // Read-only dates and amounts, never a new stock of influence. Derive each electorate
    // from receipts through the previous turn, also after loading an ongoing native vote.
    sealed class Aura102 {
        struct Payment {
            internal int Who,Paid,Leave,Amount;
        }
        readonly Payment[] payments;
        readonly Dictionary<int,uint> suspended;
        readonly int since,count;
        internal Aura102(Records s){
            since=s.AuraSince;
            suspended=new Dictionary<int,uint>(s.AuraHolds103);
            count=s.Count;
            var dates=new Dictionary<string,int>(StringComparer.Ordinal);
            foreach(var q in s.Shares)dates.Add("fund-in-"+q.Id,q.Leave);
            var paid=new List<Payment>();
            foreach(var r in s.Cash.Entries){
                int leave;
                if(r.To==count && dates.TryGetValue(r.Id,out leave))
                    paid.Add(new Payment{Who=r.From,Paid=r.Turn,Leave=leave,Amount=r.Amount});
            }
            payments=paid.ToArray();
        }
        internal int Extra(int stock,int empire,int opened){
            if(since<0 || opened<=since || empire<0 || empire>=count || stock<=0)return 0;
            if(suspended.TryGetValue(opened-1,out uint mask) && (mask&(1u<<empire))!=0)return 0;
            long total=0,mine=0;
            foreach(var r in payments){
                if(r.Paid>=opened || r.Leave>=0 && r.Leave<opened)continue;
                total+=r.Amount;
                if(r.Who==empire)mine+=r.Amount;
            }
            if(mine<=0 || total>FundRule16.MaxReserve)return 0;
            return Bonus(stock,(int)mine,(int)total);
        }
        internal static int Bonus(int stock,int quota,int capital){
            if(stock<=0 || quota<=0 || quota>=capital || capital>FundRule16.MaxReserve)return 0;
            // 4% times share (at most 60%), phased in linearly up to 10,000.
            long extra=stock*Math.Min(5L*quota,3L*capital)/(125L*Math.Max(10000,capital));
            return stock+extra>int.MaxValue/1000?0:(int)extra;
        }
    }
}
