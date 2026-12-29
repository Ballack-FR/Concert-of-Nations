using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        string commitment="100",request="100";
        int fundMode,seatPage;
        bool detailed;
        Order pendingFund119;

        void FundPage(int mode){
            ChangeSheet();GUI.FocusControl(null);
            fundMode=mode;page=0;message="";
        }
        bool FollowFund119(Panel p,string loan){
            var order=pendingFund119;
            if(order==null)return false;
            if(p.Generation!=order.Generation || p.Who!=order.Who){
                request="100";detailed=false;FundPage(0);return true;
            }
            var result=lastDecision;
            bool current=p.Turn==order.Turn && p.Revision>=order.Revision;
            bool same=ReferenceEquals(result?.Command,order);
            // The simulation publishes the decision before the refreshed panel.
            bool waiting=current && p.Revision==order.Revision;
            if(current && !waiting && same && result.Accepted && order.FundDocket119>0){
                int index=Array.FindIndex(p.Dockets,d=>d.Id==order.FundDocket119 && d.Borrower==p.Who &&
                    d.Requested==order.Amount && d.LongTerm==order.Exclusive);
                if(index>=0){
                    pendingFund119=null;
                    scrutin126=new Selection126(p,p.Dockets[index]);
                    if(page!=index){page=index;gesture.Cancel();confirmKey="";}
                    return false;
                }
            }
            Text(48,267,805,44,L.F("FundAmount94")+"    "+Units(order.Amount),Gold,18,true,TextAnchor.MiddleCenter);
            string note=L.F(waiting?"IssueWait109":"F088");
            if(current && !waiting && same && !result.Accepted){
                var fresh=FundAccess16.Request(p,order.Exclusive,request);
                note=fresh.Allowed?Aides128.Rejet:fresh.Reason;
            }
            Text(48,313,805,81,note,waiting?Quiet:Rust,16,true,TextAnchor.MiddleCenter);
            if(!waiting && Button(262,418,380,36,loan))FundPage(1);
            return true;
        }
        void Fund(Panel p){
            string members=L.F("FundMembers94"),loan=L.F("FundLoan108"),cases=L.F("FundBallots94",p.Dockets.Length);
            int next=fundMode;
            if(FinancePage(0,members,fundMode==0,tip:Tip16.Card(members,L.F("PoolEquity"),L.F("VQuota"),Aides128.Regle("FundTerms101"),L.F("VVoice"),L.F("VWeights"),L.F("TooltipEffect16"),Aides128.Regle("FundEffect101"))))next=0;
            if(FinancePage(1,loan,fundMode==1,tip:Aides128.Tranches(loan)))next=1;
            if(FinancePage(2,cases,fundMode==2,news:Agenda16.FundPending(p),
                tip:Tip16.Card(cases,L.F("FundTrack94"),L.F("VVoice"),L.F("VWeights"))))next=2;
            if(FinancePage(3,L.F("Chart15"),fundMode==3,tip:AideGraphique132()))next=3;
            if(next!=fundMode)FundPage(next);

            NoteEntete128(p);
            if(pendingFund119==null && LoupeGuide128(p,true,fundMode==2?Guide128.PageVoix140:0))return;
            if(FollowFund119(p,loan))return;
            if(p.Era<5 && p.Quota==0){
                Icon(2,new Rect(430,218,44,44),Brass);
                Text(62,268,780,54,fundMode==0?members:fundMode==1?loan:fundMode==3?L.F("Chart15"):cases,White,22,true,TextAnchor.MiddleCenter);
                Text(62,322,780,35,(fundMode==0?L.F("H088"):Aides128.Seuil),Gold,14,true,TextAnchor.MiddleCenter);
                Tile(new Rect(368,369,168,1),Color.white,0,thread);
                Legend(new Rect(113,381,678,78),L.F("B033"),regular,Quiet,14,.35f);
                return;
            }
            if(fundMode==3){Graphique132(p);return;}
            if(fundMode!=0 || p.Capital==0)if(fundMode!=2 || p.Dockets.Length==0)FundOverview(p);
            if(fundMode==0){FundMembers(p);return;}
            if(fundMode==1){FundRequest(p);return;}
            if(p.Dockets.Length==0 && scrutin126==null && fundLetter116==null){
                var empty=new Rect(47,286,806,94);
                FundHighlight(empty);
                Text(55,289,790,38,L.F("B051"),White,18,true,TextAnchor.MiddleCenter);
                Text(55,328,790,50,L.F("FundTrack94"),Quiet,15,false,TextAnchor.MiddleCenter);
                Help(empty,Tip16.Card(cases,L.F("VWeights"),L.F("TooltipTerms16"),L.F("B061")));
                if(Command(286,409,328,37,loan))FundPage(1);
                return;
            }
            var d=Dossier126(p,cases);
            if(d==null)return;
            if(d.Borrower!=p.Who && !p.Archived103(d.Borrower) && !Bilateral(p,d.Borrower))return;
            ShowDocket(p,d);
        }
        void FundCapital108(Panel p,FundDisplay108 view){
            if(view.Founding){
                Icon(2,new Rect(51,244,40,40),Brass);
                SingleLine(new Rect(110,226,738,33),p.ReprisePossible139i?L.F("FundMembers94"):L.F("FundFound108"),roman??medium??regular,Gold,18);
                Text(110,258,738,48,p.ReprisePossible139i?L.F("VWeights"):L.F("FundFirst108"),White,14);
                Help(new Rect(44,225,807,81),Tip16.Card(p.ReprisePossible139i?L.F("FundMembers94"):L.F("FundFound108"),p.ReprisePossible139i?Relance139i:L.F("FundTerms101"),L.F("VVoice"),L.F("VWeights")));
                return;
            }
            Capital126(p,view);
        }
        void FundMemberActions108(Panel p){
            if(Command(384,445,214,37,L.F("B043"),!p.FundUnavailable))SubmitOrder(p,new Order{Action=Act.ExitFund});
            Help(new Rect(384,445,214,37),p.FundUnavailable?Tip16.Card(L.F("B043"),null,L.F("I064"),Tip16.Gold(L.F("FundInactive16"))):Tip16.Card(L.F("B043"),p.ExitHint103+"\n"+L.F("B039"),L.F("VLoans"),p.Risk103));
            if(Command(620,445,226,37,L.F("F057")))FundPage(1);
            var view=new FundView96(p,FundAccess16.Request(p,detailed,request),detailed);
            Help(new Rect(620,445,226,37),Tip16.Card(L.F("F057"),view.SummaryWithCash));
            string alert=p.Sanction103>0?L.F("FundBlocked103"):view.CashBlocked?L.F("FundRich96"):"";
            
            if(alert!=""){
                var line=new Rect(49,483,796,35);
                Legend(line,alert,plain??regular,Rust,13,.1f,TextAnchor.MiddleLeft);
                Help(line,Tip16.Card(L.F("VLoans"),p.Risk103+"\n"+p.ExitHint103,L.F("TooltipTerms16"),p.Sanction103>0?L.F("FundFreeze103"):view.Summary));
            }
        }
        bool FundOption(bool recovery,string terms){
            var box=FundView16.Option(recovery);
            var area=ToRect(box);
            string label=L.F(recovery?"B046":"B045");
            bool active=detailed==recovery;
            bool tapped=Tap(area,label,false);
            if(Event.current.type==EventType.Repaint){
                SubTabLight(area,label,active,20);
                Caps(new Rect(area.x+6,area.y,area.width-12,area.height),label,active?Gold:White,10.8f);
                Help(area,Tip16.Card(label,terms,L.F("TooltipTerms16"),L.F(recovery?"H089":"PoolJoin")+"\n"+L.F("FundLimits103")));
            }
            return tapped && !active;
        }
        void FundRequest(Panel p){
            string urgent=L.F("B048"),programme=L.F("Programme",FundView16.Goal(p.Net));
            bool one=FundOption(false,urgent),three=FundOption(true,programme);
            if(one || three){detailed=three;GUI.FocusControl(null);gesture.Cancel();message="";}
            string terms=detailed?programme:urgent;
            if(!detailed && p.Pair117)terms=Aides128.Fonds("FundPair117")+"\n"+terms;
            Caps(new Rect(45,275,178,23),L.F("FundAmount94"),White,10.4f,TextAnchor.MiddleLeft);
            request=FieldText(45,300,169,request,7);
            var q=FundAccess16.Request(p,detailed,request);
            var view=new FundView96(p,q,detailed);
            string conditions=q.Allowed && view.Bounds118!=""?view.Headline+"\n"+q.Reason:view.SummaryWithCash;
            string help=Tip16.Card(L.F(detailed?"B052":"B053"),conditions,L.F("BMShare"),view.Bounds118,L.F("TooltipTerms16"),terms);
            Help(new Rect(43,274,180,61),Tip16.Card(L.F("FundAmount94"),
                L.F("FundAmount16",FundRule16.Minimum(detailed),FundRule16.MaxRequest.ToString("#,0",L.Culture)),
                view.Suggested118,detailed && view.Suggested118!=""?terms:view.Bounds118));
            if(q.Allowed){
                if(Event.current.type==EventType.Repaint){
                    var preview=FundView16.Preview(q.Amount,q.Limit,detailed);
                    string forecast=Tip16.Card(L.F("VExpected"),Tip16.Strong(preview.Tranches)+"\n"+terms,
                        L.F("VInterest"),L.F("LoanInterest"));
                    FundFact(233,L.F("VExpected"),preview.Tranches,forecast,White);
                    FundFact(443,L.F("VInterest"),Units(preview.Interest),forecast,White);
                    FundFact(653,L.F("VPayTotal"),Units(preview.Total),forecast,Gold);
                }
            }else if(p.Sanction103==0 && !p.FundUnavailable && !p.Leaving && p.FundThreshold>0){
                // The shared reserve is not this empire's ceiling. Keep the two
                // treasury figures side by side even before the first contribution.
                if(Event.current.type==EventType.Repaint){
                    var treasury=Tip16.Card(L.F("FundNeed96"),
                        view.CashDetails,
                        L.F("TooltipTerms16"),L.F("PoolJoin"));
                    FundFact(233,L.F("A029"),view.Treasury,treasury,view.CashBlocked?Rust:White);
                    FundFact(443,L.F("FundNeed96"),view.Threshold,treasury,Gold);
                    FundFact(653,L.F("BMShare"),view.Ceiling,
                        Tip16.Card(L.F("BMShare"),view.Summary,L.F("VQuota"),view.Bounds118==""?L.F("PoolOwn"):view.Bounds118),q.Limit>0?Gold:Rust);
                }
            }else{
                var row=new Rect(233,277,622,58);
                
                Text(242,277,600,58,L.F("LoanService",Units(p.Service)),Quiet,14);
                Help(row,Tip16.Card(L.F("F057"),L.F("PoolJoin"),L.F("LoanService",Units(p.Service)),L.F("LoanSplit")));
            }
            Rule(344);
            var access=new Rect(43,350,812,91);
            FundHighlight(access);
            SingleLine(new Rect(50,350,795,29),view.Headline,plain??regular,q.Allowed?Gold:Rust,15);
            if(q.Allowed && view.Bounds118!=""){
                SingleLine(new Rect(50,377,795,25),view.Extra,plain??regular,White,14);
                SingleLine(new Rect(50,403,795,33),p.Pair117?Aides128.Fonds("FundPair117"):urgent,plain??regular,Quiet,14);
            }else if(!string.IsNullOrEmpty(view.Guide)){
                if(!string.IsNullOrEmpty(view.Extra))
                    SingleLine(new Rect(50,377,795,24),view.Extra,plain??regular,White,14);
                if(string.IsNullOrEmpty(view.Extra))Text(50,379,795,58,view.Guide,Quiet,14);
                else Text(50,401,795,40,view.Guide,Quiet,14);
            }else Text(50,379,795,65,string.IsNullOrEmpty(view.Extra)?terms:view.Extra,Quiet,p.Sanction103>0?13:14);
            Help(access,help);
            if(Command(45,447,372,38,L.F(q.Counter?"B049":"B050"),q.Allowed)){
                var order=new Order{Action=Act.AskFund,Amount=q.Amount,Exclusive=detailed};
                if(SubmitOrder(p,order)){
                    ChangeSheet();GUI.FocusControl(null);fundMode=2;pendingFund119=order;
                    return;
                }
            }
            Help(new Rect(45,447,372,38),help);
            if(view.Suggested118!=""){
                if(Command(441,447,405,38,view.Suggested118)){
                    request=view.Montant135.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    GUI.FocusControl(null);gesture.Cancel();message="";
                }
                Help(new Rect(441,447,405,38),Conseil135.Aide(view.Suggested118,view.Horizon135,detailed));
            }
            if(q.NeedsMember && p.Quota==0 && Command(548,447,304,38,L.F("FundJoin94")))FundPage(0);
        }
    }
}
