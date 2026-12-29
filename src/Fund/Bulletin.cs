using System;
using System.Linq;

namespace Concert {
    // Le bulletin public porte seulement le blason connu et le camp.
    internal readonly struct Sceau126 {
        internal readonly int Empire,Vote;
        Sceau126(Seat seat){Empire=seat.Empire;Vote=seat.Vote;}
        internal static Sceau126[] Visible(Rescue r,int who,Func<int,bool> known){
            if(r.Stage==Decision.Revision)return Array.Empty<Sceau126>();
            return r.Seats.Where(s=>!s.Suspended && s.Empire!=r.Borrower &&
                (s.Empire==who || s.Vote!=0 && known!=null && known(s.Empire))).Select(s=>new Sceau126(s)).ToArray();
        }
    }

    // L'ordre des dossiers change dès le vote. La sélection est locale à la
    // consultation, indépendante du classement, du tour et de la file du courrier.
    sealed class Selection126 {
        readonly int id,borrower,who,generation;
        Order pending;
        long start=-1;
        internal int Side131 { get; private set; }
        internal double Age131(long now)=>start<0?-1:(now-start)/1000.0;
        int oldPower,oldYes,oldNo;
        internal bool Waiting=>pending!=null;
        internal bool Refused { get; private set; }
        internal Selection126(Panel p,Docket d){
            id=d.Id;borrower=d.Borrower;who=p.Who;generation=p.Generation;
        }
        internal int Find(Panel p){
            if(p.Who!=who || p.Generation!=generation)return -1;
            for(int i=0;i<p.Dockets.Length;i++){
                var d=p.Dockets[i];if(d.Id==id && d.Borrower==borrower)return i;
            }
            return -1;
        }
        internal static bool Inline(Act a)=>a==Act.SupportFund || a==Act.OpposeFund ||
            a==Act.AcceptFund || a==Act.DeclineFund;
        internal void Send(Order o,Docket d){
            pending=o;Refused=false;start=-1;
            oldYes=d.Yes;oldNo=d.No30;oldPower=d.Power;
        }
        // Published command reference + later projection + matching ballot.
        // No motion from an AI vote, a declined order, reopening or reloading.
        internal bool Confirm(Panel p,Docket d,DecisionResult result,long now){
            var o=pending;
            if(o==null)return false;
            if(p.Turn==o.Turn && p.Revision==o.Revision)return false;
            pending=null;
            if(o.Id!=id || d.Id!=id || d.Borrower!=borrower || p.Who!=who || p.Generation!=generation ||
                o.Who!=who || o.Generation!=generation || p.Turn!=o.Turn || p.Revision<=o.Revision ||
                !ReferenceEquals(result?.Command,o))return false;
            if(!result.Accepted){Refused=true;return false;}
            int side=o.Action==Act.SupportFund?1:o.Action==Act.OpposeFund?-1:0;
            if(side==0 || d.Seats.Length!=1 || d.Seats[0].Empire!=who || d.Seats[0].Vote!=side ||
                d.Seats[0].Suspended || d.Power<=0 || d.Power!=oldPower)return false;
            Side131=side;start=now;return true;
        }
        internal double Progress(long now){
            if(start<0 || now-start>=900)return 1;
            double t=Math.Max(0,now-start)/900.0;
            return t*t*(3-2*t);
        }
        internal void Fractions(Docket d,long now,out double yes,out double no){
            double t=d.Power==oldPower?Progress(now):1;
            yes=d.Power>0?(oldYes*(1-t)+d.Yes*t)/d.Power:0;
            no=d.Power>0?(oldNo*(1-t)+d.No30*t)/d.Power:0;
        }
        internal static string Percent(int part,int total){
            if(total<=0)return "";
            return Rate131(100m*part/total);
        }
        internal static string Rate131(decimal rate){
            decimal rounded=decimal.Round(rate,1,MidpointRounding.AwayFromZero);
            if(rounded==0 && rate>0)return "< 0"+L.Culture.NumberFormat.NumberDecimalSeparator+"1 %";
            if(rounded==100 && rate<100)return "< 100 %";
            if(rounded==50 && rate!=50)return rate>50?"> 50 %":"< 50 %";
            return rounded.ToString("0.#",L.Culture)+" %";
        }
    }
}
