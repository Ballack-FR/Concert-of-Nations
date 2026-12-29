using System;

namespace Concert {
    static class EmbassyQueue16 {
        // The supplier is fixed when the unit is ordered, even if a different
        // partner can supply the same unit today.
        internal static bool Allowed(bool native,bool unit,int owner,int provider,Func<int,int,bool> held)=>
            native && (!unit || provider<0 || owner<0 || owner==provider || !held(owner,provider));
    }
}
