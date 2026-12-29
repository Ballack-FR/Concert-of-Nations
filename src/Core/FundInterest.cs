using System;
using System.IO;
using System.Linq;
namespace Concert {
    sealed partial class Records {
        // One rounding per dossier. At 1 %, each unit of outstanding principal
        // contributes one hundredth. Order simultaneous coupons by draw number.
        internal void ScheduleFund(Rescue p,Loan[] draws=null){
            var loans=draws??Loans.Where(l=>l.Program==p.Id && l.Start>=0).OrderBy(l=>l.Id).ToArray();
            int carry=50;
            int Coupon(int balance){
                carry+=balance;
                int whole=carry/100;
                carry%=100;
                return whole;
            }
            // A tick can skip native turns. Only actual due dates count, even
            // on a day without a receipt. Reconstruct principal interest-first.
            int n=loans.Length;
            var step=new int[n];
            var debt=loans.Select(l=>l.Amount).ToArray();
            var unpaid=new int[n];
            var coupons=loans.Select(l=>new int[l.Length]).ToArray();
            int prior=p.Opened;
            if(p.FirstDeferred115!=null && p.FirstDeferred115.Keys.Any(t=>!p.AccrualTurns.Contains(t)))
                throw new InvalidDataException("Report du Fonds hors calendrier");
            foreach(int turn in p.AccrualTurns){
                bool used=false;
                int stop=0;
                if(p.FirstDeferred115!=null && p.FirstDeferred115.TryGetValue(turn,out stop) &&
                   !loans.Any(l=>l.Id==stop && l.Start<turn))
                    throw new InvalidDataException("Tranche du Fonds reportée inconnue");
                for(int i=0;i<n;i++){
                    var l=loans[i];
                    if(stop>0 && l.Id>=stop){
                        if(Cash.Paid("due-"+l.Id,turn)>0 && step[i]<l.Period)
                            throw new InvalidDataException("Tranche reportée déjà payée");
                        continue;
                    }
                    if(turn<=l.Start || step[i]>=l.Period)continue;
                    used=true;
                    int due=Coupon(debt[i]);
                    coupons[i][step[i]++]=due;
                    unpaid[i]+=due;
                    int paid=Cash.Paid("due-"+l.Id,turn);
                    debt[i]-=Math.Max(0,paid-unpaid[i]);
                    unpaid[i]=Math.Max(0,unpaid[i]-paid);
                    if(debt[i]<0)throw new InvalidDataException("Capital du Fonds dépassé");
                }
                if(!used || turn<=prior || turn>LastTick)throw new InvalidDataException("Calendrier du Fonds invalide");
                prior=turn;
            }
            for(int i=0;i<n;i++){
                var l=loans[i];
                int accrued=coupons[i].Sum();
                if(step[i]!=l.Period || l.InterestPaid>accrued ||
                   l.Status!=Phase.Ended && accrued!=l.InterestPaid+(long)l.InterestDue)
                    throw new InvalidDataException("Intérêts du Fonds incohérents");
            }
            // Project issued tranches only. Arrears are due at the next
            // instalment. A later draw or short payment refreshes the schedule.
            for(int t=0;t<p.Length;t++){
                for(int i=0;i<n;i++){
                    var l=loans[i];
                    int k=l.Period+t;
                    if(l.Status!=Phase.Current || k>=l.Length)continue;
                    coupons[i][k]=Coupon(t==0?l.Balance:l.Amount-k*(l.Amount/l.Length));
                }
            }
            for(int i=0;i<n;i++)loans[i].FundCoupons=coupons[i];
        }
    }
}
