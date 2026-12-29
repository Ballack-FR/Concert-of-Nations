using System;
namespace Concert {
    static class EmbassyPanel16 {
        // Use the hearing projected for this seat. The target has no ballot of its own.
        internal static bool Suspended(Panel p,Permit seat,int other){
            if(seat==null || !seat.Shows(p) || !p.Congress || p.Sessions==null ||
               !EmbassyVisit.Known(p,other))return false;
            foreach(var h in p.Sessions){
                if(h==null || h.Level!=3 || p.Turn<h.Closing || p.Turn>=h.Until)continue;
                if(h.Bound && h.Target==other || h.Target==p.Who && h.Parties!=null &&
                    Array.IndexOf(h.Parties,other)>=0)return true;
            }
            return false;
        }
    }
}
