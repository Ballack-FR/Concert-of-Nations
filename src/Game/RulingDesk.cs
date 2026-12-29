using System;
using System.Linq;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Helpers;
using UnityEngine;
using UiGame=Amplitude.Mercury.Interop.Snapshots;
using CrisisVote=Amplitude.Mercury.Interop.InternationalCrisisVoteInfo;
namespace Concert {
    public sealed partial class Plugin {
        static string RulingHint(Panel p,RulingNotice r){
            string when=RulingText.When(r,p.Turn);
            return L.F("E047")+"    "+L.F(r.MustReply?"RulingLost15":"RulingWon15")+"\n"+
                RulingText.Status(r)+(when.Length==0?"":"    "+when)+"\n"+RulingText.Detail(r)+
                (r.Indemnity && RulingText.Active(r)?"\n"+L.F("RulingCash151"):"")+
                (r.Applied?"":"\n"+L.F("RulingPath15"));
        }
        void RulingDesk(Panel p,int index){
            var r=p.Rulings[index];
            if(BackToCases108(p,true,index))return;
            if(!Bilateral(p,r.Other))return;
            SingleLine(new Rect(93,179,758,36),L.F("E047")+"    "+L.F(r.MustReply?"RulingLost15":"RulingWon15"),
                roman??medium??regular,Teal,18);
            TwinName(p.Who,44,218,360,L.F(r.MustReply?"RulingLost15":"RulingWon15"));
            TwinName(r.Other,492,218,360,L.F(r.MustReply?"RulingWon15":"RulingLost15"),true);
            Icon(4,new Rect(431,222,35,35),Teal);
            Rule(274);
            Text(46,283,767,39,RulingText.Status(r),Gold,19,true);
            Cue(830,291,RulingHint(p,r));
            string when=RulingText.When(r,p.Turn);
            if(r.Indemnity && RulingText.Active(r)){
                SingleLine(new Rect(46,324,397,33),when,plain??regular,White,16);
                SingleLine(new Rect(453,324,397,33),L.F("RulingCashTag151"),plain??regular,Gold,15);
                if(new Rect(453,324,397,33).Contains(Event.current.mousePosition))Help(new Rect(453,324,397,33),L.F("RulingCash151"));
            }else if(when.Length>0)Text(46,324,800,33,when,White,16,true);
            Text(46,when.Length>0?358:324,804,65,RulingText.Detail(r),White,16);
            if(r.Applied)return;
            Rule(435);
            if(r==unavailableRuling && !atCongress){
                Text(46,444,805,56,L.F("RulingPath15"),Gold,15);return;
            }
            Text(46,444,515,56,L.F("RulingPath15"),Quiet,14);
            if(Command(578,454,273,37,L.F(atCongress?"RulingBack15":"RulingGo15"))){
                if(atCongress)open=false;
                else requestedRuling=r;
            }
        }
        // Defer the explicit click until Update, like a change of embassy. A rebuilt
        // projection, hidden seat or recycled native pool entry invalidates the jump.
        RulingNotice requestedRuling,unavailableRuling;
        bool NativeCrisis116(Panel p,RulingNotice r,bool reply){
            var data=UiGame.InternationalSnapshot?.PresentationData;
            if(data==null || data.LocalEmpireIndex!=p.Who || !data.IsInternationalUnlocked ||
                !data.IsCrisisVoteUnlocked || !LiveContact(p,r.Other))return false;
            var votes=data.CrisisVoteInfos;
            for(int i=0;i<votes.Length;i++){
                var vote=votes.Data[i];
                if(!vote.IsValid() || vote.PoolAllocationIndex!=r.Pool || vote.TurnBegin!=r.Begin)continue;
                int a=vote.DeclaratorEmpireIndex,b=vote.TargetedEmpireIndex;
                if(!(a==p.Who && b==r.Other || a==r.Other && b==p.Who))return false;
                if(!reply)return true;
                if(!RulingText.NeedsReply(r) || vote.LoserActionChosen!=CrisisVote.LoserAction.None ||
                    vote.CurrentState!=CrisisVote.State.EndedByAllEmpireVotes &&
                    vote.CurrentState!=CrisisVote.State.EndedByForce &&
                    vote.CurrentState!=CrisisVote.State.EndedByTimeout)return false;
                vote.ComputeVoteResults(out int winner,out int loser);
                return loser==p.Who && winner==r.Other;
            }
            return false;
        }
        void FollowRuling(Panel p){
            var r=requestedRuling;requestedRuling=null;
            unavailableRuling=r;
            if(!open || !shortcut || (!atMap && !viaDiplomacy) || tab!=9 || ruleMode!=3 ||
               p==null || !p.Congress || !p.Rulings.Contains(r) || r.Applied)return;
            try{
                if(!DecisionAllowed(p) || viaDiplomacy && visit.Target!=r.Other)return;
                var screen=congressScreen as InternationalScreen;
                if(screen==null || !screen.Hidden || !NativeCrisis116(p,r,false) ||
                   !WindowsUtils.CanOpenWindowFromShortcut(screen))return;
                screen.SetNextOpenMode(InternationalScreenMode.Crisis,r.Pool);
                WindowsUtils.ShowWindow(screen,false);
                open=false;
            }catch(Exception e){
                Logger.LogWarning("CONCERT • navigation au Congrès • "+e.GetType().Name);
            }
        }
    }
}
