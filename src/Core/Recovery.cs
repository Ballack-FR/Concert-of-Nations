using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed partial class Council {
        public int RecoveryLeft(Loan l)=>l.Status==Phase.Missed?Math.Max(0,Duration(10)-l.RecoveryTurns):0;
        bool RecentDefault(Loan l)=>!l.Outstanding && l.Misses>=3 && W.Turn-l.Last<Duration(15);
        int LatePenalty(Loan l,int points){
            // Older contracts retained the number of misses on their final payment.
            if(l.Misses>=3 || l.LateSettled==0 && (l.Outstanding || l.Misses==0))return 0;
            return FadingPenalty(!l.Outstanding && l.Misses>0?l.Last:l.LateSettled,points);
        }
        int FadingPenalty(int settled,int points){
            if(settled<0)return 0;
            int span=Duration(8),left=Math.Max(0,span-(W.Turn-settled));
            return (points*left+span-1)/span;
        }

        // Once current instalments are covered, settle all defaults if possible.
        // Otherwise keep half the available cash for operations. Round once per
        // debtor, then split by largest remainder, including institutional loans.
        internal static int RecoveryBudget(int cash,long due)=>
            (int)(cash>=due?due:((long)Math.Max(0,cash)+1)/2);
        int Allocate(IEnumerable<Invoice> items,int available,bool recovery){
            long sum=items.Sum(b=>(long)b.Due);
            int cash=recovery?RecoveryBudget(available,sum):(int)Math.Min(sum,available);
            if(cash==0)return 0;
            foreach(var b in items){long amount=(long)cash*b.Due;b.Pay=(int)(amount/sum);b.Rest=amount%sum;}
            int extra=cash-items.Sum(b=>b.Pay);
            foreach(var b in items.OrderByDescending(x=>x.Rest).ThenBy(x=>(x.Contract.Id+W.Turn)%Math.Max(1,S.Serial)).Take(extra))b.Pay++;
            return cash;
        }
        void FinishRecovery(Loan l,int paid){
            l.RecoveryTurns++;
            if(l.Payoff()==0){
                CreditState(l,Phase.Done,"Défaut régularisé");
            }else if(RecoveryLeft(l)==0){
                l.Loss=l.Balance;
                l.Balance=l.InterestDue=l.Arrears=0;
                CreditState(l,Phase.Ended,"Défaut définitif • capital radié "+l.Loss);
            }else if(paid>0){
                CreditState(l,Phase.Missed,"Versé "+paid+" • défaut restant "+l.Payoff());
            }
        }
    }
}
