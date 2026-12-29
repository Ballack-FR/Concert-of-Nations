using System;
namespace Concert {
    // A draft is local to one seat and one conflict. Only the seat projection
    // can confirm the vote or reveal a result.
    sealed class VoteDraft115 {
        int generation,seat,id,target,victim,since,level;
        internal void Clear(){level=0;}
        internal void Select(Panel p,Hearing h,int value){
            if(value<1 || value>3 || !Read(p,h).Preview)return;
            generation=p.Generation;seat=p.Who;id=h.Id;target=h.Target;victim=h.Victim;since=h.Since;level=value;
        }
        internal VoteView115 Read(Panel p,Hearing h){
            bool same=level>0 && generation==p.Generation && seat==p.Who && id==h.Id &&
                target==h.Target && victim==h.Victim && since==h.Since;
            return new VoteView115(p,h,same?level:1);
        }
    }
    readonly struct VoteView115 {
        internal readonly bool Open,Recorded,Closed,CanRefer;
        internal readonly int Level,Known;
        internal readonly Majority108 Majority;
        internal bool Preview=>!Closed && !Recorded;
        internal VoteView115(Panel p,Hearing h,int choice){
            CanRefer=h.CanCall;
            Majority=new Majority108(h,p.Turn);
            Closed=Majority.Support.HasValue;
            Recorded=!h.CanCall && h.Reader==p.Who && h.MyVote>=0;
            Open=!Closed && !Recorded && !h.CanCall && h.Reader==p.Who && h.CanVote;
            Level=Closed?h.Level:Recorded?h.MyVote:choice;
            Known=Closed && Level>0?h.Parties.Length:0;
        }
    }
    // The target started the war. A third party can refer it to Congress.
    // An older ballot or a hidden requester must never be attributed by inference.
    static class VoteReading {
        // The portrait represents the author, not the recipient of the sanction.
        // Never invent an author for an earlier save or show the local player twice.
        internal static int Contact(Panel p,Hearing h){
            if(!h.CanCall && h.Requester>=0 && h.Requester!=p.Who)return h.Requester;
            return h.Target==p.Who?h.Victim:h.Target;
        }
        internal static string Title(Hearing h,Func<int,string> name){
            if(h.CanCall)return L.F("MotionCall16",name(h.Target));
            if(h.Requester<0)return L.F("MotionUnknown16",name(h.Target));
            return L.F("Motion16",name(h.Requester),name(h.Target));
        }
        internal static string Byline(Hearing h,Func<int,string> name){
            return h.Requester>=0 && !h.CanCall?L.F("Requester16")+"    "+name(h.Requester):
                L.F("Victim16")+"    "+name(h.Victim);
        }
        internal static string Level(int level)=>L.F(level==1?"Finance15":level==2?"Strategic15":"Mandate16");
        internal static string Summary(int level,string target){
            if(level<=0)return L.F("VoteAgainst115");
            return L.F(level==1?"VoteFinance115":level==2?"VoteTrade115":"VoteBreak115",target);
        }
        internal static string Effects(int level){
            if(level<=0)return L.F("VoteAgainst115");
            string text="I    "+Level(1);
            if(level>=2)text+="\nII   + "+Level(2);
            if(level>=3)text+="\nIII  + "+Level(3);
            return text;
        }
        internal static string Hint(int level){
            if(level==3)return Effects(level)+"\n"+L.F("MandateHint16")+"\n"+L.F("FundFreeze103");
            string effect=level==0?L.F("B060"):Effects(level);
            return effect+"\n"+L.F("Ceiling15")+(level>0?"\n"+L.F("FundFreeze103"):"");
        }
    }
}
