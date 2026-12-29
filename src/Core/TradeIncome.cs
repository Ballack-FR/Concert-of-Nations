using System.Collections.Generic;

namespace Concert {
    sealed partial class Panel {
        internal TradeIncome Sales;
    }
    // A summary of the notices that are still visible to this seat. No payment API.
    sealed class TradeIncome {
        readonly HashSet<int> seen=new HashSet<int>();
        internal int Count=>seen.Count;
        internal long Gain{get;private set;}
        internal int Last{get;private set;}
        internal bool Record(int key,int raw){
            if(raw<=0 || !seen.Add(key))return false;
            Gain+=raw;Last=raw;return true;
        }
        internal static bool Changed(Panel old,Panel next){
            if(next==null || next.Sales==null)return false;
            return old==null || old.Sales==null || old.Who!=next.Who || old.Turn!=next.Turn || old.Generation!=next.Generation ||
                old.Sales.Count!=next.Sales.Count || old.Sales.Gain!=next.Sales.Gain;
        }
    }
}
