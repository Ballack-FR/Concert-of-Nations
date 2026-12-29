using System;
using System.Globalization;
namespace Concert {
    internal static class FundRule16 {
        internal const int PairLimit=100;
        internal const int MaxRequest=1000000,MinShare=10,MaxReserve=1800000;
        // For an addition x, 5*(quota+x) <= 3*(capital+x).
        // Only a genuinely empty fund permits its founder to exceed 60%.
        internal static int ShareRoom(int capital,int quota){
            if(capital<0 || quota<0 || quota>capital)return 0;
            if(capital==0)return MaxReserve;
            return (int)Math.Max(0,Math.Min(MaxReserve,3L*(capital-quota)/2-quota));
        }
        // Keep room for principal coming back to the cash account.
        internal static int Capacity(int capital,int cash,int loans)=>
            (int)Math.Max(0,MaxReserve-Math.Max(capital,(long)cash+loans));
        internal static int DepositLimit(Panel p)=>p==null?0:
            Math.Min(ShareRoom(p.Capital,p.Quota),Capacity(p.Capital,p.Reserve,p.FundLoans));
        internal static int Minimum(bool program)=>program?30:8;
    }
    // Read-only form. The Council still checks every order against the current turn.
    internal readonly struct FundAccess16 {
        internal readonly int Amount,Limit;
        internal readonly bool Allowed,Counter,NeedsMember;
        internal readonly string Reason,Details;

        FundAccess16(int amount,int limit,bool allowed,string reason,string details="",bool needsMember=false){
            Amount=amount;Limit=limit;Allowed=allowed;Counter=allowed && amount>limit;
            Reason=reason;Details=details;NeedsMember=needsMember;
        }
        // Monetary comparisons use the same integer units as the Council. The
        // explanation preserves the actual thousandths, especially near equality.
        static string Number(long units)=>units.ToString("#,0",L.Culture);
        static string RangeHint(int min,int max)=>L.F("FundAmount16",Number(min),Number(max));
        static int Read(string text){
            return Int32.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out int value)?value:0;
        }
        internal static FundAccess16 Join(Panel p,string text){
            int n=Read(text);
            string reason;
            int room=FundRule16.DepositLimit(p);
            int limit=p==null?0:Math.Min(room,Math.Max(0,p.Raw/1000));
            if(p==null || p.FundUnavailable || p.Leaving)reason=L.F("FundInactive16");
            else if(p.Era<5)reason=L.F("H088");
            else if(p.FundWait)reason=L.F("FundWaiting16");
            else if(FundRule16.ShareRoom(p.Capital,p.Quota)<FundRule16.MinShare)reason=L.F("FundCap101");
            else if(room<FundRule16.MinShare)reason=L.F("FundFull16");
            else if(p.FundPaid)reason=L.F("FundPaid101");
            else if(n>FundRule16.Capacity(p.Capital,p.Reserve,p.FundLoans))reason=L.F("FundFull16");
            else if(limit<FundRule16.MinShare)reason=L.F("H010");
            else if(n<FundRule16.MinShare || n>room)reason=RangeHint(FundRule16.MinShare,limit);
            else if(p.Raw<n*1000L)reason=L.F("H010");
            else reason="";
            if(reason.Length!=0)return new FundAccess16(n,limit,false,reason);
            long after=(long)p.Raw-1000L*n;
            string detail=p.FundThreshold>0 && after/1000>=p.FundThreshold?
                L.F("FundAfter94",(after/1000m).ToString("#,0.###",L.Culture),Number(p.FundThreshold)):
                p.Pair117?L.F("FundPair117"):p.Electors<2?L.F("FundVoters118"):"";
            return new FundAccess16(n,limit,true,reason,detail);
        }
        internal static FundAccess16 Request(Panel p,bool program,string text){
            int n=Read(text);
            if(p==null || p.FundUnavailable)return new FundAccess16(n,0,false,L.F("FundInactive16"));
            if(p.Sanction103>0)return new FundAccess16(n,0,false,L.F("FundBlocked103"),L.F("FundFreeze103"));
            int limit=program?p.ProgramLimit:p.UrgentLimit;
            int minimum=FundRule16.Minimum(program);
            string advice=L.Report(program?p.ProgramAdvice:p.UrgentAdvice);
            // H090 remains the historical journal key and the recovery programme rule.
            if(!program && advice==L.F("H090"))advice=L.F("FundVoters118");
            if(limit<=0){
                bool join=p.Quota==0 && p.Era>=5;
                string detail="";
                if(join && p.FundWait)detail=L.F("FundWaiting16");
                else if(join && program && p.Era<6)detail=L.F("H089");
                else if(p.FundThreshold>0 && p.Raw/1000>=p.FundThreshold && !p.Leaving && p.Era>=5 && (!program || p.Era>=6))
                    detail=L.F("FundCash16",Number(p.FundThreshold),(p.Raw/1000m).ToString("#,0.###",L.Culture));
                else if(join && p.Electors<2)detail=L.F(program?"H090":p.Pair117?"FundPair117":"FundVoters118");
                return new FundAccess16(n,0,false,advice,detail,join);
            }
            if(n<minimum || n>FundRule16.MaxRequest)return new FundAccess16(n,limit,false,RangeHint(minimum,FundRule16.MaxRequest),advice);
            return new FundAccess16(n,limit,true,advice);
        }
    }

    // Nothing from an unintroduced member enters the graph, even in a tooltip.
    internal readonly struct FundDisplay108 {
        internal readonly bool Founding;
        internal readonly int Unseen;
        internal readonly decimal AfterCash,BeforeShare,AfterShare;
        internal readonly bool Solo;
        internal readonly int? Gain,Bonus,Weight;
        internal FundDisplay108(Panel p,FundAccess16 order){
            Founding=p.Capital==0;
            int known=0;
            foreach(var member in p.MembersList)known+=member.Quota;
            Unseen=Math.Max(0,p.Capital-known);
            int amount=order.Allowed?order.Amount:0;
            // Ownership includes pending withdrawals. Native vote weight uses active shares only.
            BeforeShare=p.Capital>0?p.Quota/(decimal)p.Capital:0m;
            Solo=p.Capital-p.Exiting<=p.Quota;
            Bonus=p.AuraBase<0?(int?)null:p.ProjectedBonus115(amount);
            Weight=p.AuraBase+Bonus;
            Gain=order.Allowed && !Solo && p.Sanction103<3?Bonus-p.ProjectedBonus115(0):null;
            AfterCash=p.Raw/1000m-amount;
            AfterShare=p.Capital+amount>0?(p.Quota+amount)/(decimal)(p.Capital+amount):0m;
        }
    }
}
