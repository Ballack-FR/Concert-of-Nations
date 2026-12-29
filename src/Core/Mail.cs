using System;
using System.Linq;
namespace Concert {
    // Positions always refer to the unmodified snapshot, including after a re-sort.
    static class AidPages109 {
        static bool Pair(Aid a,int who,int partner)=>a.Live &&
            (a.From==who && (partner<0 || a.To==partner) || a.To==who && (partner<0 || a.From==partner));
        internal static int[] For(Panel p,int partner)=>Enumerable.Range(0,p.Aids.Length)
            .Where(i=>Pair(p.Aids[i],p.Who,partner)).ToArray();
        internal static int Resolve(Panel p,int partner,int id)=>Array.FindIndex(p.Aids,a=>a.Id==id && Pair(a,p.Who,partner));
        internal static int Sent(Panel p,int partner,Order o,DecisionResult result){
            if(o==null || result==null || result.Command!=o || !result.Accepted || result.AidId109<1 ||
                p.Revision<=o.Revision || p.Generation!=o.Generation || p.Turn!=o.Turn || p.Who!=o.Who ||
                partner>=0 && partner!=o.Other)return -1;
            return Array.FindIndex(p.Aids,a=>a.Id==result.AidId109 && a.Opened==o.Turn && Pair(a,p.Who,o.Other));
        }
    }
}
