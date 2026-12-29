using System;
using System.Linq;
namespace Concert {
    enum RateDriver { None, Partnership, Risk, Duration, Liquidity, Burden, Competition, Independence }
    static class CreditReading {
        internal static string Label(RateDriver driver){
            switch(driver){
                case RateDriver.Partnership:return "Conditions entre partenaires";
                case RateDriver.Risk:return "Risque de non-paiement";
                case RateDriver.Duration:return "Durée du prêt";
                case RateDriver.Liquidity:return "Liquidités du prêteur";
                case RateDriver.Burden:return "Capacité de remboursement";
                case RateDriver.Competition:return "Offre concurrente";
                case RateDriver.Independence:return "Autonomie financière";
                default:return "";
            }
        }
        // Principal is divided in whole units. A long small loan can leave its
        // largest instalment at maturity; in between, interest only decreases.
        internal static int Peak(int amount,int turns,int rate){
            int last=amount/turns+amount%turns;
            return Math.Max(First(amount,turns,rate),last+Loan.Interest(last,rate));
        }
        internal static int First(int amount,int turns,int rate){
            return amount/turns+Loan.Interest(amount,rate);
        }
    }

    sealed partial class Council {
        // Only this lender's own repayment history, known conflicts and visible changes
        // of government can affect its assessment. Private fiscal capacity is for the borrower.
        internal int KnownSolvency(int lender,int debtor){
            if(!W.AtPeace(lender,debtor) || Facing(lender,debtor))return 0;
            var known=S.Loans.Where(l=>l.Debtor==debtor && l.Creditor==lender && l.Start>=0);
            int good=0,bad=0;
            foreach(var l in known){
                if(!l.Outstanding && l.Misses>=3 && !RecentDefault(l))continue;
                if(l.Loss>0 || l.Status==Phase.Missed)bad+=55;
                else if(l.Status==Phase.Replaced && l.Standstill && l.Misses<3)bad+=FadingPenalty(l.Last,22);
                else if(l.Standstill || l.Misses>=3)bad+=22;
                else if(l.Outstanding && (l.Arrears>0 || l.Misses>0))bad+=12;
                else if(l.LateSettled>0 || l.Misses>0)bad+=LatePenalty(l,12);
                else if(l.Status==Phase.Done)good+=3;
            }
            return Range(85+Math.Min(9,good)-bad-Math.Min(18,9*W.Countries[debtor].Wars)
                -(Gov(debtor).Crisis?13:0)-(Gov(debtor).Interim?8:0));
        }
        internal int MinimumRate(int creditor,int borrower,int amount,int turns,int cap,out RateDriver reason){
            int rating=KnownSolvency(creditor,borrower);
            int priority=Priority(creditor,borrower);
            int risk=Risk(creditor);
            if(cap<turns || rating<Range(72-risk/3-priority/3,20,90) || W.Countries[creditor].Revolution){
                reason=rating<55?RateDriver.Risk:RateDriver.Liquidity;return 13;
            }
            int rate=W.Friends(creditor,borrower)?1:2;
            reason=RateDriver.Partnership;
            if(turns>=10){rate+=turns>=20?2:1;reason=RateDriver.Duration;}
            if(amount*4L>cap*3L){rate++;reason=RateDriver.Liquidity;}
            if(rating<80){rate+=rating<55?4:rating<70?2:1;reason=RateDriver.Risk;}
            if(Rivalry(creditor,borrower)>=12 || priority<0){rate++;reason=RateDriver.Risk;}
            if(risk<28 && !W.Friends(creditor,borrower)){rate++;reason=RateDriver.Risk;}
            if(Gov(creditor).Policy==Doctrine.Solidarity && priority>=20 && rating>=70 && turns<=8 && rate>1)
                rate--;
            return Range(rate,1,13);
        }
        int OpeningRate(int who,int creditor,int turns){
            var me=W.Countries[who];
            int bid=W.Friends(who,creditor)?1:2;
            if(me.Wars>0)bid++;
            if(Gov(who).Policy==Doctrine.Trade || Gov(who).Policy==Doctrine.Independence)bid--;
            if(turns>=10)bid++;
            if(me.Has(128) && W.Bank.Raw(who)<me.Net*500L)bid++;
            return Range(bid,0,6);
        }
        int MaxRate(Loan l,out RateDriver reason){
            int i=l.Debtor;var me=W.Countries[i];var policy=Gov(i).Policy;
            var old=l.Replaces==0?null:S.Loans.FirstOrDefault(x=>x.Id==l.Replaces && x.Outstanding);
            if(l.Replaces!=0 && old==null){reason=RateDriver.Burden;return -1;}
            int stress=Service(i);
            if(old!=null && old.Next<=W.Turn+1)stress=Math.Max(0,stress-old.Instalment());
            long resources=Math.Max(0L,me.Net)+Math.Max(W.Bank.Raw(i),0)/6000L;
            long headroom=resources*(50+Risk(i)/2)/100-stress;
            int ceiling=2+Risk(i)/22+(me.Has(131072)?1:0);
            reason=RateDriver.Burden;
            if(policy==Doctrine.Independence || me.Has(65536)){ceiling--;reason=RateDriver.Independence;}
            if(old!=null && old.Misses==0 && !old.Standstill)ceiling=Math.Min(ceiling,old.Percent);
            if(l.Length>=12)ceiling--;
            ceiling=Range(ceiling,0,12);
            while(ceiling>=0 && CreditReading.Peak(l.Amount,l.Length,ceiling)>headroom){
                ceiling--;reason=RateDriver.Burden;
            }
            return ceiling;
        }
    }
}
