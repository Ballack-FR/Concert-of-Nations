using System;
namespace Concert {
    sealed partial class Council {
        // Same whole units as FundCapacity. A shortfall is neither a credit
        // limit nor a reason to round a small gap up to the loan minimum.
        internal int UrgentNeed118(int i){
            if(!W.Active(i))return 0;
            long gap=FundThreshold(W.Countries[i].Net,Service(i))-W.Bank.Raw(i)/1000L;
            return (int)Math.Min(int.MaxValue,Math.Max(0L,gap));
        }

        int ShareBudget118(int i){
            var me=W.Countries[i];
            // Keep the liquidity floor, outstanding promises and an extra
            // turn of income in wartime. Only part of the surplus is invested.
            long free=W.Bank.Raw(i)/1000L-Committed(i)-Promised(i)-FundThreshold(me.Net,Service(i));
            if(me.Wars>0)free-=me.Net;
            return (int)Math.Min(LendingBudget(i)/2,Math.Max(0L,free/2));
        }
    }
}
