using System;
using System.Linq;
namespace Concert {
    sealed partial class Order {
        internal object Notice119;
        // Only Execute belongs to the submitted order. Decide can append unrelated AI actions.
        internal void Identify119(Records s,Notice previous){
            Notice119=null;
            for(int i=s.History.Count-1;i>=0;i--){
                var e=s.History[i];
                if(ReferenceEquals(e,previous))break;
                if(e.Turn!=Turn || !(e.A==Who && e.B==Other || e.B==Who && e.A==Other))continue;
                e.Order119=Notice119=new object();
                break;
            }
        }
    }

    sealed class OrderRecord119 {
        readonly int who,generation,turn;
        readonly object reference;
        readonly Receipt payment;
        internal int Tab=>payment==null?3:2;
        internal OrderRecord119(Order o,Receipt paid){
            who=o.Who;generation=o.Generation;turn=o.Turn;reference=o.Notice119;payment=paid;
        }
        internal int Find(Panel p){
            if(p==null || p.Generation!=generation || p.Who!=who || p.Turn!=turn)return -1;
            if(payment==null)return reference==null?-1:Array.FindIndex(p.Events,e=>ReferenceEquals(e.Order119,reference) &&
                e.Turn==turn && (e.A==who || e.B==who));
            return Array.FindIndex(p.Receipts,r=>r.Id==payment.Id && r.Turn==turn && r.Turn==payment.Turn &&
                r.From==payment.From && r.To==payment.To && (r.From==who || r.To==who) && r.Amount==payment.Amount &&
                Brief.Before(p,r)==Brief.Before(p,payment) && Brief.After(p,r)==Brief.After(p,payment));
        }
    }

    sealed class MapReturn119 {
        internal readonly Return117 Origin;
        internal readonly int Tab;
        internal readonly bool Retry;
        readonly int generation,turn,who;
        readonly long start;
        internal bool Sent=false;
        internal MapReturn119(Panel p,Return117 origin,int tab,bool retry,long now){
            generation=p.Generation;turn=p.Turn;who=p.Who;start=now;
            Origin=origin;Tab=tab;Retry=retry;
        }
        internal bool Current(Panel p,long now)=>p!=null && p.Generation==generation && p.Who==who &&
            p.Turn==turn && now>=start && now-start<3000;
    }
    static class LostAid119 {
        internal static string Detail(Panel p,Aid proposal,bool embassy,Func<int,string> name,Func<long,string> units){
            if(proposal.To!=p.Who)return "";
            var parts=p.Aids.Where(a=>Brief.Replaces(proposal,a) && a.Periods>a.Paid).Select(a=>
                (embassy?"":name(a.From)+"    ")+units(a.Amount)+" × "+(a.Periods-a.Paid)+"    =    −"+units(a.Amount*(long)(a.Periods-a.Paid)));
            return string.Join("\n",parts.ToArray());
        }
    }
}
