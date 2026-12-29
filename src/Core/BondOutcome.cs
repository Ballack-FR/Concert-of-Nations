namespace Concert {
    static class BondOutcome116 {
        internal static string Describe(BondView b,string minimum){
            if(b.Status==AuctionState.Cancelled || b.Status==AuctionState.Interrupted)return L.F("BMReleased");
            switch(b.Closure){
                case BondClosure.Unavailable:return L.F("BondUnavailable116");
                case BondClosure.Grade:return L.F("BondGrade116");
                case BondClosure.Ineligible:return L.F("BondIneligible116");
                case BondClosure.NeedEnded:return L.F("BondNeedEnded116");
                case BondClosure.Shortfall:return L.F("BondShortfall116");
                case BondClosure.Settlement:return L.F("BondSettlement116");
                default:return b.Shortfall?L.F("LoanFailed",minimum):L.F("BMFail");
            }
        }
    }
}
