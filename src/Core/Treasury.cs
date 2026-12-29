using System;
namespace Concert {
    sealed partial class Panel {
        // Native balances use thousandths. Actions spend whole units. Only
        // project the recipient's own headroom, never the counterparty's cash.
        int RoomNeeded104(int payment){
            long excess=Raw+1000L*payment-int.MaxValue;
            return excess<=0?0:(int)((excess+999)/1000);
        }
        internal int ExitRoom104=>Leaving?RoomNeeded104(ExitValue103):0;
        internal int LoanRoom104(Loan loan)=>loan.Creditor==Who && loan.Outstanding &&
            (loan.Status==Phase.Missed || !loan.Standstill) && !Terms.Interrupted(this,loan)?RoomNeeded104(loan.Instalment()):0;
        internal string RoomHint104(int needed)=>L.F("TreasuryRoom104",needed.ToString("N0",L.Culture));
    }
}
