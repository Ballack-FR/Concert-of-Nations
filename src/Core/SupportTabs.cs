using System;
using System.Linq;
namespace Concert {
    sealed class SupportTabs {
        // Conserver les indices du panneau pour les dépêches et les devis associés aux appels.
        internal readonly Panel Source;
        internal readonly int Other,Pending,ActiveCall=-1;
        internal readonly int[] Fronts,Calls;
        internal SupportTabs(Panel p,int other=-1){
            Source=p;Other=other;
            Fronts=Enumerable.Range(0,p.Theatres.Length).Where(i=>{
                if(other<0)return true;
                var f=p.Theatres[i];
                return f.Client==other || f.Client==p.Who && f.Helpers.Contains(other);
            }).ToArray();
            Calls=Enumerable.Range(0,p.Appeals.Length).Where(i=>other<0 || Ally(p,p.Appeals[i])==other).ToArray();
            foreach(int i in Calls){
                var a=p.Appeals[i];
                if(NeedsReply(p,a))Pending++;
                if(ActiveCall<0 && CurrentRun(a))ActiveCall=i;
            }
        }
        internal static int Ally(Panel p,Appeal a)=>a.Helper==p.Who?a.Client:a.Helper;
        internal static bool CurrentRun(Appeal a)=>a.Pending || a.Run?.Live==true;
        internal int CallIndex(int id){
            foreach(int i in Calls)if(Source.Appeals[i].Id==id)return i;
            return -1;
        }
        internal int FrontIndex(Theatre selected){
            if(selected==null)return -1;
            foreach(int i in Fronts){
                var f=Source.Theatres[i];
                if(f.Client==selected.Client && f.Target==selected.Target && f.Since==selected.Since &&
                    f.First==selected.First)return i;
            }
            return -1;
        }
        internal static DispatchItem[] TabQuestions(DispatchItem[] mail,int other)=>
            mail.Where(d=>d.Tab!=7 && (d.Tab!=9 || d.Mode<3) &&
                (other<0 || d.Tab!=8 || d.Mode!=2 || d.Other==other)).ToArray();
        internal string Title(bool calls)=>calls?L.F("Calls",Calls.Length):
            L.F("RelFront")+"   ("+Fronts.Length+")";
        internal static bool NeedsReply(Panel p,Appeal a)=>p.Turn<a.Due &&
            (a.Helper==p.Who && a.State==CallState.Asked || a.Client==p.Who && a.State==CallState.Offered);
        internal static string CallHint(int pending){
            // Both the Western and Chinese catalogues include parentheses around the count.
            string title=L.F("Calls","").TrimEnd(' ','(',')','（','）');
            string decision=pending>0?Tip16.Strong(L.F("VPending")+"   "+pending)+"\n":"";
            return Tip16.Card(title,decision+L.F("C013"));
        }
    }
}
