using System;
using System.Linq;

namespace Concert {
    // Indices point into the untouched seat projection used by dispatches and orders.
    sealed class AssemblyRoll108 {
        internal sealed class Row {
            internal readonly int Index,Group,Due;
            internal readonly bool Native;
            internal bool Continues;
            internal Row(int i,Hearing h){
                Index=i;Group=h.Target;Due=h.CanVote?h.Closing-1:int.MaxValue;
            }
            internal Row(int i,RulingNotice r){
                Index=i;Group=-1-i;Native=true;
                Due=RulingText.NeedsReply(r)?r.Last:int.MaxValue;
            }
        }
        readonly Hearing[] sessions;
        readonly RulingNotice[] rulings;
        internal readonly Row[] Rows;
        internal readonly int Pending;
        internal AssemblyRoll108(Panel p){
            sessions=p.Sessions;rulings=p.Rulings;
            // A group's first deadline sets its place. A native verdict always
            // has its own row, even against an empire targeted by sanctions.
            Rows=rulings.Select((r,i)=>new Row(i,r)).Concat(sessions.Select((h,i)=>new Row(i,h)))
                .GroupBy(x=>x.Group).OrderBy(g=>g.Min(x=>x.Due))
                .SelectMany(g=>g.OrderBy(x=>x.Due)).ToArray();
            for(int i=0;i<Rows.Length;i++){
                if(Rows[i].Due!=int.MaxValue)Pending++;
                Rows[i].Continues=i>0 && Rows[i-1].Group==Rows[i].Group;
            }
        }
        internal bool Current(Panel p)=>sessions==p.Sessions && rulings==p.Rulings;
        internal static int Find(Panel p,int target,int victim,int since,int id)=>target<0?-1:
            Array.FindIndex(p.Sessions,h=>h.Target==target && h.Victim==victim && h.Since==since && (id==0 || h.Id==id));
    }

    static class MotionText108 {
        internal static string Mark(int v)=>v==3?"III":v==2?"II":v==1?"I":v==0?L.F("B060"):"—";
        internal static string Recorded(Hearing h)=>h.MyVote==0?L.F("H108"):Mark(h.MyVote);
        internal static string State(Hearing h,int turn){
            if(h.CanCall)return L.F("Call15");
            if(turn<h.Closing)return h.MyVote>=0?L.F("Vote15")+"    "+Recorded(h):L.F("H101");
            return h.Level==0?L.F("Lost15"):L.F("Rules",Mark(h.Level));
        }
        internal static string When(Hearing h,int turn){
            if(h.CanCall)return L.F("Majority15",h.Needed);
            if(turn<h.Closing){
                if(!h.CanVote)return L.F("H145",h.Closing-1);
                return turn==h.Closing-1?L.F("VUrgent"):L.F("VLast",h.Closing-1);
            }
            return h.Level==0?L.F("VYes")+"    "+Layout.Integer(h.Support):L.F("H145",h.Until-1);
        }
    }

    // Each mark stands for one required voice, not an elector. The number of
    // known signatories is not a tally. No interim count is available.
    readonly struct Majority108 {
        internal readonly int Goal;
        internal readonly int? Support;
        internal int Marks=>Math.Max(Goal,Support??0);
        internal Majority108(Hearing h,int turn){
            Goal=h.Needed;
            Support=!h.CanCall && turn>=h.Closing?(int?)h.Support:null;
        }
    }
}
