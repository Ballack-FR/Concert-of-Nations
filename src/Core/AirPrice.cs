namespace Concert {
    static class AirPrice {
        // The native cash order adds the instant component to the buyout.
        // Round the combined fixed-point amount once, at the ledger boundary.
        internal static int Money(int buyoutRaw,int instantRaw){
            if(buyoutRaw<=0 || instantRaw<0)return 0;
            long total=(long)buyoutRaw+instantRaw;
            return total<=Ledger.Limit*1000L?(int)((total+999L)/1000L):0;
        }
    }
}
