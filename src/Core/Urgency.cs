using System;
namespace Concert {
    internal static class Urgency118 {
        internal const int Maximum=100000;
        internal static int Ability(long capacity)=>(int)Math.Min(int.MaxValue,Math.Max(0,capacity)*5);
    }
    sealed partial class Council {
        int UrgentBound118(out int percent){
            int members=0,capital=0;
            foreach(var q in S.Shares){
                if(q.Closed>=0 || q.Leave>=0 || !W.Active(q.Member))continue;
                members++;
                capital+=q.Amount;
            }
            percent=members<2?0:members==2?15:members<5?20:25;
            return percent==0?0:Math.Max(100,capital*percent/100);
        }
    }
}
