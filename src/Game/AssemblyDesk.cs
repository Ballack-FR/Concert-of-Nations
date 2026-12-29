using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        int assemblyFirst,caseTarget=-1,caseVictim=-1,caseStart=-1,caseRuling=-1,caseVote108=-1;
        Panel letterPanel115;
        LetterTicket voteLetter115;
        Hearing letterVote115;
        static string LevelMark(int v)=>MotionText108.Mark(v);
        void ResetHearing(){
            FermerArchives132();
            choixFront132=false;premiereListe132=0;
            fundLetter116=null; scrutin126=null;
            voteDraft115.Clear();
            letterPanel115=null;voteLetter115=null;letterVote115=null;
            caseTarget=caseVictim=caseStart=caseRuling=caseVote108=-1;assemblyFirst=0;assemblyRoll108=null;
            requestedRuling=unavailableRuling=null;
        }
        void SelectHearing(Hearing h){caseTarget=h.Target;caseVictim=h.Victim;caseStart=h.Since;caseVote108=h.Id;}
        string MotionTitle(Panel p,Hearing h)=>VoteReading.Title(h,id=>Person(p,id));
        string MotionHint(Panel p,Hearing h){
            string detail=MotionTitle(p,h)+"\n"+L.F("Victim16")+"    "+NameOf(h.Victim)+"\n"+L.F("RelStarted",h.Since);
            if(h.OriginalAttacker119>=0)detail+="\n"+L.F("Coattacker119",Person(p,h.OriginalAttacker119));
            string depot=Guide128.Depot136(p,h);
            if(depot.Length>0)detail+="\n"+depot;
            return h.CanCall || p.Turn<h.Closing?detail+"\n"+L.F("Majority15",h.Needed)+"\n"+
                SanctionList118.Context119(new VoteView115(p,h,1)):detail;
        }
        void MotionRow(Panel p,Hearing h,Rect area){
            if(Event.current.type!=EventType.Repaint)return;
            SingleLine(new Rect(area.x,area.y,area.width,29),MotionTitle(p,h),plain??regular,White,14);
            SingleLine(new Rect(area.x,area.y+29,area.width,24),L.F("Victim16")+"    "+NameOf(h.Victim),plain??regular,Quiet,13);
        }
        Hearing CurrentVote115(Panel p){
            if(tab!=9 || (!atCongress && ruleMode!=3) || !p.Congress || mailView.Active ||
                answering!=null || sideId>0 || caseRuling>=0)return null;
            // The banner paints before FollowQuestion refreshes the projection index.
            if(reading!=null){
                // Resolving a ticket rebuilds all dispatches. Share one read
                // between the banner, clipping groups and body of this snapshot.
                if(letterPanel115!=p || voteLetter115!=reading){
                    letterVote115=reading.Resolve(p,false)?.Ballot(p);
                    letterPanel115=p;voteLetter115=reading;
                }
                return letterVote115;
            }
            int i=AssemblyRoll108.Find(p,caseTarget,caseVictim,caseStart,caseVote108);
            return i<0?null:p.Sessions[i];
        }
        bool WideVote115(Panel p)=>inPane98 && atCongress && CurrentVote115(p)!=null;
        bool ConfirmedVote115(Panel p,Order o){
            var h=CurrentVote115(p);
            return h!=null && p.Generation==o.Generation && p.Who==o.Who && h.Reader==p.Who &&
                h.Id==o.Id && h.Target==o.Other && h.Victim==o.Third && h.Since==o.ConflictTurn &&
                !h.CanCall && h.MyVote==o.Amount;
        }
        void SendVote115(Panel p,Hearing h,int level){
            if(!SubmitOrder(p,MotionOrder(h,Act.Ballot,level)))return;
            // A successful ballot disappears from the mail queue and can move in
            // the register. Keep this hearing open even when the order is refused.
            SelectHearing(h);reading=null;
            letterPanel115=null;voteLetter115=null;letterVote115=null;
        }
        void AssemblyDesk(Panel p){
            if(!p.Congress){Text(42,205,812,55,L.F("BondWait"),Quiet);return;}
            if(caseRuling>=0){
                int ruling=Array.FindIndex(p.Rulings,r=>r.Id==caseRuling);
                if(ruling<0){ChangeCase108();return;}
                RulingDesk(p,ruling);return;
            }
            // Mail keeps its own projection index. A normal visit always starts
            // with the register, including when there is only one item.
            int index=reading!=null?page:AssemblyRoll108.Find(p,caseTarget,caseVictim,caseStart,caseVote108);
            if(index<0 || index>=p.Sessions.Length){
                if(caseTarget>=0 || reading!=null)ChangeCase108();
                AssemblyList108(p);return;
            }
            var h=p.Sessions[index];
            if(caseVote108==0 && h.Id>0)caseVote108=h.Id;
            if(BackToCases108(p,false,index))return;
            if(!Bilateral(p,VoteReading.Contact(p,h)))return;
            VoteDesk115(p,h);
        }
        static Order MotionOrder(Hearing h,Act action,int level)=>new Order{Action=action,Other=h.Target,Third=h.Victim,
            ConflictTurn=h.Since,Id=h.Id,Amount=level};
    }
}
