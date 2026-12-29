using System;
namespace Concert {
    // Public totals plus the one seat belonging to the viewer. Keep the two conditions separate.
    internal readonly struct FundReading {
        internal readonly int Last;
        internal readonly decimal? OwnWeight;
        internal readonly decimal YesRate;
        internal readonly bool QuorumMet,Majority;
        readonly bool active;
        FundReading(Docket d){
            Last=d.Close-1;
            active=d.Power>0 && d.Eligible>0;
            YesRate=active?100m*d.Yes/d.Power:0m;
            QuorumMet=active && d.Voted>=d.Quorum;
            Majority=active && 2L*d.Yes>d.Power;
            OwnWeight=active && d.Seats.Length==1 && !d.Seats[0].Suspended?
                50m/d.Eligible+100m*d.Seats[0].Quota*d.Eligible/d.Power:(decimal?)null;
        }
        internal static FundReading Of(Docket d)=>new FundReading(d);
        internal bool CanVote(Docket d,int turn,bool leaving){
            return active && d.Stage==Decision.Ballot && !leaving && turn<=Last &&
                d.Seats.Length==1 && !d.Seats[0].Suspended && d.Seats[0].Vote==0 && d.Seats[0].Empire!=d.Borrower;
        }
        internal static string Percent(decimal rate){
            var n=decimal.Round(rate,0,MidpointRounding.AwayFromZero);
            if(n==0 && rate>0)return "< 1";
            if(n==100 && rate<100)return "< 100";
            if(n==50 && rate!=50m)return rate>50?"> 50":"< 50";
            return n.ToString("0",L.Culture);
        }
        internal string Support(){
            if(!active)return "—";
            return Percent(YesRate);
        }
    }
}
