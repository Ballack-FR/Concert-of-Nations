using System;
namespace Concert {
    // A forecast is a preview only. Reuse disbursement and coupon rounding even for a
    // counter-offer. A recovery programme creates three separate loans if every review passes.
    internal static class FundView16 {
        internal readonly struct Estimate {
            internal readonly int Capital,Total;
            internal readonly string Tranches;
            internal int Interest=>Total-Capital;
            internal Estimate(Rescue plan){
                Capital=plan.Granted;
                int exposure=0;
                for(int i=0;i<plan.Parts;i++){
                    int amount=plan.Size(i);
                    for(int k=0;k<plan.Length;k++)exposure+=amount-k*(amount/plan.Length);
                }
                Total=Capital+Loan.Interest(exposure,1);
                Tranches=plan.LongTerm?Layout.Integer(plan.Size(0))+"   /   "+Layout.Integer(plan.Size(1))+
                    "   /   "+Layout.Integer(plan.Size(2)):Layout.Integer(Capital);
            }
        }
        internal static Estimate Preview(int amount,int limit,bool recovery){
            int granted=Math.Min(amount,limit);
            if(granted<FundRule16.Minimum(recovery) || amount>FundRule16.MaxRequest)return default;
            return new Estimate(new Rescue{Granted=granted,LongTerm=recovery});
        }
        internal static Access.Box Option(bool recovery)=>new Access.Box(recovery?455:42,227,401,40);
        // A denied counter-offer need never have reached a ballot.
        internal static bool ShowBallot(Docket d)=>d.Stage==Decision.Ballot || d.Stage==Decision.Paid ||
            d.Stage==Decision.Review || d.Stage==Decision.Hold || d.Stage==Decision.Stopped && d.Voted>0 ||
            d.Stage==Decision.Denied &&
            (d.Voted>0 || d.Reason=="Quorum non atteint" || d.Reason=="Majorité pondérée insuffisante");
        internal static int Goal(int net)=>(int)(net>=0?net*3L/4:net+Math.Max(1L,(3L-net)/4));
    }
}
