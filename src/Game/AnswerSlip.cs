using System.Threading;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        volatile DecisionResult lastDecision;
        AnswerSlip answering;
        bool QueueDecision(Panel p,Order cmd){
            if(answering!=null || !NamedOrder(p,cmd))return false;
            var slip=cmd.Action==Act.Ballot || Selection126.Inline(cmd.Action)?null:AnswerSlip.For(p,tab,cmd);
            if(Interlocked.CompareExchange(ref queued,cmd,null)!=null)return false;
            message="Décision en cours…";
            if(slip!=null){
                var origin=return117 ?? new Return117(false,false,
                    tab==10?(mineMode==2?portFirst:mineFirst):tab==6?creditFirst:tab==8?frontFirst:0);
                if(tab==10 && mineMode==2 && !origin.Mail && !origin.Tasks)origin.Civil40=registreCivil39;
                var loan=creditReturn; int emission=origineEmission127,rang=rangEmission127;
                ChangeSheet();answering=slip;return117=origin;creditReturn=loan;origineEmission127=emission;rangEmission127=rang;
                GUI.FocusControl(null);
            }
            return true;
        }
        string ReliefSummary(DecisionResult result){
            var bits=new System.Collections.Generic.List<string>();
            if(result.TotalPeriods>0)bits.Add(L.F("RelCount",result.PaidPeriods,result.TotalPeriods));
            if(result.Experience>0)bits.Add(L.F("RelUnit",result.Experience));
            if(result.Science>0)bits.Add(L.F("RelTech",result.Science));
            if(result.MissingMission)bits.Add(L.F("RelFailed"));
            return string.Join("    ·    ",bits.ToArray());
        }
        string ReliefItems(Panel p,DecisionResult result){
            var items=result.SupportPayments;
            string detail=string.Join("\n",items.Select(r=>ReceiptTitle(p,r)+"    "+Signed(Brief.Movement(p,r))).ToArray());
            if(items.Length>0)detail+="\n"+L.T("Trésor")+"    "+Stock(Brief.Before(p,items[0]).Value)+"    →    "+
                Stock(Brief.After(p,items[items.Length-1]).Value);
            if(result.TotalPeriods>0 && result.PaidPeriods==0)
                detail+=(detail.Length>0?"\n":"")+L.F("RelDeferred",p.Turn+1);
            return detail;
        }
        void ReliefReceipt(Panel p,DecisionResult result,int x){
            var items=result.SupportPayments;
            if(items.Length>0){
                Icon(2,new Rect(x,316,27,27),Gold);
                Text(x+40,310,462,39,Signed(items.Sum(r=>Brief.Movement(p,r))),Gold,22,true);
                string balances=Stock(Brief.Before(p,items[0]).Value)+"    →    "+Stock(Brief.After(p,items[items.Length-1]).Value);
                Text(x,350,504,34,balances,White,16);
                Cue(x+483,321,ReliefItems(p,result));
                Help(new Rect(x,310,463,69),ReliefItems(p,result));
            }
            Text(x,383,506,55,ReliefSummary(result),result.MissingMission?Gold:Quiet,14);
        }
        void ShowDecision(Panel p){
            var result=lastDecision;
            var state=answering.State(p,result);
            if(state==AnswerSlip.Closed){
                if(answering.MemeSiege127(p) && return117!=null &&
                   (return117.Peer<0 || return117.Peer==Peer109) && (return117.Mail || return117.Tasks ||
                    tab==6 && creditReturn?.Matches(p.LoanBook109(Peer109))==true)){
                    answering=null;
                    ReturnDecision117(p);
                }else ChangeSheet();
                return;
            }
            var paid=answering.Payment(p,result);
            var returned=answering.Refund(p,result);
            string detail=answering.Detail(p,result);
            const int x=48;
            string headline=string.IsNullOrEmpty(detail)?AnswerSlip.Headline(state):L.Report(detail);
            if(state==AnswerSlip.Refused)headline=MotifMine139.Retour(result.Command,p)??headline;
            var pact=answering.Ratification(p,result);
            int picture=answering.Picture107;
            // Reserve the same crest column while the decision is pending and after the arrow appears.
            const int badge=91;
            PaintedStrip107(picture,new Rect(43,132,813,108),90);
            if(pact!=null){
                Icon(3,new Rect(badge,169,34,34),Gold);
                Text(badge+48,140,452-badge,92,headline,Gold,20,true);
                PactSeals(p,pact);
                Text(48,374,803,45,L.F(pact.Voting?"VUnanimous":"VProtect"),White,15);
            }else{
                People(badge,151,477-badge,70,Mark(answering.Other),White,21,true);
                Text(x,245,802,64,headline,White,17,true);
                if(state==AnswerSlip.Refused && headline==Aides128.Rejet)
                    Help(new Rect(x,245,802,64),Tip16.Card(headline,L.F("CheckOutcome147")));
                if(state==AnswerSlip.Recorded && string.IsNullOrEmpty(detail))Help(new Rect(x,245,802,64),Tip16.Card(L.F("A010"),Aides128.Accuse));
            }
            if(state==AnswerSlip.Recorded && result.SupportPayments!=null)ReliefReceipt(p,result,x);
            else if(paid!=null){
                Icon(2,new Rect(x,332,29,29),Gold);
                string amount=Signed(Brief.Movement(p,paid));
                if(returned!=null)amount+="     "+Signed(Brief.Movement(p,returned));
                bool previous=paid.From==p.Who && paid.To!=answering.Other && paid.To<p.Institution && paid.Id.StartsWith("issue-");
                Text(x+40,324,previous?195:475,44,amount,Gold,24,true);
                if(previous)People(x+242,324,268,44,"→   "+Mark(paid.To),White,15,true);
                string balances=Stock(Brief.Before(p,paid).Value)+"    →    "+Stock(Brief.After(p,returned??paid).Value);
                Text(x,371,515,37,balances,White,16);
                Help(new Rect(x,328,previous?238:515,80),L.T("Trésor")+"     ·     "+ReceiptTitle(p,paid)+"     ·     "+L.F("Turn",paid.Turn));
            }
            if(state==AnswerSlip.Pending)return;
            if(atCongress){
                if(BackAt108(45,169,L.F(tab==7?"B032":"A016"))){
                    ChooseAgenda(p,tab);
                    if(tab==7)fundMode=2;
                }
                return;
            }
            if(BackAt108(45,169,Destination117(p))){
                ReturnDecision117(p);return;
            }
            bool global=viaDiplomacy && return117?.GlobalMail==true;
            int mail=Lobbies.ReplyMail(p,EnabledTab,out int next,Peer109);
            if(global && Button(552,442,281,34,L.T("Retour")+" · "+L.F("VMail"),true)){
                ReturnDecision117(p);return;
            }
            if(!global && mail>0 && Button(600,442,233,34,L.F("VMail")+"  ·  "+mail,true)){
                if(return117?.Mail==true)ReturnDecision117(p);
                else ShowMail115(p,true);
                return;
            }
            if(!global && next>=0 && Button(600,442,233,34,L.T(Lobbies.Pages[next]),true)){
                OpenDomestic(p,next);return;
            }
            var signe126=state==AnswerSlip.Recorded && tab==10 && mineMode==2?Civil126.Signe(p,result.Command):null;
            if(signe126!=null){
                if(Button(267,442,267,34,L.T("Ouvrir le dossier"))){
                    var retour=return117;
                    Choose(p,Air31.Bureau);
                    portId=signe126.Id;return117=retour;return;
                }
            }
            var entry=new OrderRecord119(result.Command,paid);
            if(entry.Find(p)>=0 && Button(!global && mail==0 && next<0?630:x,442,203,34,L.T(Lobbies.Pages[entry.Tab]))){
                var origin=return117;
                Choose(p,entry.Tab);record119=entry;return117=origin;
            }
        }
    }
}
