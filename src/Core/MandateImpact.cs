using System;
using System.Collections.Generic;

namespace Concert {
    // The trade account reports resource accesses in thousandths. Only an
    // active exchange actually detached by Concert proves an interrupted flow.
    interface IMandateTraffic {
        SanctionFlow ReadSanctionFlow(int buyer,int seller,int level);
    }
    struct SanctionFlow {
        readonly int level;
        internal readonly bool Measured;
        internal long? Raw {get;private set;}
        internal SanctionFlow(int level,bool active,bool detached){
            this.level=level;
            Measured=level==3 && active && detached;
            Raw=active && (level==2 && !detached || level==3)?(long?)0:null;
        }
        internal void Add(int category,int bought,int delivered){
            if(!Raw.HasValue || category!=2 && !(level==3 && category==1))return;
            // Level II rounds only after aggregating all sellers for a resource.
            // Keep each bilateral estimate in thousandths.
            Raw+=DeliveryHolds.Held(level,bought,delivered);
        }
        internal string Caption(string direction){
            return L.F(direction)+"   "+(!Raw.HasValue?L.F("Unmeasured93"):
                L.F(Measured?"Interrupted93":"Estimate93")+"   "+(Raw.Value/1000m).ToString("0.###",L.Culture));
        }
    }
    sealed class MandateImpact {
        internal int Signer;
        internal int? Closed;
        internal SanctionFlow Inbound,Outbound;
        internal string Detail(int level){
            string traffic=!Inbound.Raw.HasValue && !Outbound.Raw.HasValue?L.F("Unmeasured93"):
                Inbound.Caption("In93")+"\n"+Outbound.Caption("Out93");
            if(level!=3)return traffic;
            var cards=new List<string>();
            for(int i=0;i<AgreementGate.Count;i++)
                if(((Closed??0)&(1<<i))!=0)cards.Add(L.F("Card"+i+"_93"));
            string count=Closed.HasValue?Layout.Integer(cards.Count):"—";
            return traffic+"\n"+L.F("Ended93",count)+(cards.Count==0?"":"\n"+String.Join(", ",cards));
        }
    }
    sealed partial class Records {
        // A bilateral effect is posted once even if two fronts bind the same
        // pair. The strongest active level prevails, then the oldest mandate.
        internal Resolution EffectOwner(int a,int b){
            Resolution owner=null;
            int strongest=1;
            foreach(var r in Resolutions){
                if(r.Retired || Turn<r.Closing || Turn>=r.Until)continue;
                int seat=r.Attacker==a?b:r.Attacker==b?a:-1;
                if(seat<0 || seat>=Count || r.Votes[seat]<2)continue;
                int level=r.Result();
                if(level<2 || level<strongest || r.Votes[seat]<level)continue;
                if(level==strongest && owner!=null && owner.Id<=r.Id)continue;
                owner=r;strongest=level;
            }
            return owner;
        }
        internal void ConfirmCancellation(int a,int b,int card,int prior){
            if(card<0 || card>=AgreementGate.Count || prior!=AgreementGate.Accepted && prior!=AgreementGate.Frozen)return;
            var r=EffectOwner(a,b);
            if(r==null || r.Result()!=3)return;
            int seat=r.Attacker==a?b:a;
            if(r.ClosedCards==null)r.ClosedCards=new int?[Count];
            r.ClosedCards[seat]=(r.ClosedCards[seat]??0)|(1<<card);
        }
    }
    sealed partial class Council {
        MandateImpact[] ShowEffects(int me,Hearing h,Resolution r){
            var result=new List<MandateImpact>();
            if(h.Level<2)return result.ToArray();
            var market=W.Market as IMandateTraffic;
            foreach(int signer in h.Parties){
                if(me!=signer && me!=h.Target)continue;
                int other=me==signer?h.Target:signer;
                var row=new MandateImpact{Signer=signer,Closed=r.ClosedCards?[signer]};
                if(market!=null && W.Met(me,other) && S.EffectOwner(me,other)==r){
                    row.Inbound=market.ReadSanctionFlow(me,other,h.Level);
                    row.Outbound=market.ReadSanctionFlow(other,me,h.Level);
                }
                result.Add(row);
            }
            return result.ToArray();
        }
    }
}
