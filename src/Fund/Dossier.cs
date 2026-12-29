using System;
using System.Linq;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        Selection126 scrutin126;

        Docket Dossier126(Panel p,string cases){
            if(fundLetter116!=null || scrutin126!=null){
                int current=fundLetter116!=null?fundLetter116.FundIndex(p):scrutin126.Find(p);
                if(current<0){
                    Text(48,306,805,72,L.F("F088"),Quiet,16);
                    if(Button(262,418,380,36,cases))FundPage(2);
                    return null;
                }
                if(page!=current){page=current;gesture.Cancel();confirmKey="";}
                if(fundLetter116!=null){
                    scrutin126=new Selection126(p,p.Dockets[current]);fundLetter116=null;
                }
            }
            int previous=page;
            Stepper(690,177,164,p.Dockets.Length,ref page,true);
            var d=p.Dockets[page];
            if(scrutin126==null || page!=previous)scrutin126=new Selection126(p,d);
            if(Event.current.type==EventType.Repaint &&
                scrutin126.Confirm(p,d,lastDecision,clock.ElapsedMilliseconds))SonScrutin131();
            return d;
        }

        void Repondre126(Panel p,Docket d,Act action){
            var o=new Order{Action=action,Id=d.Id};
            if(!SubmitOrder(p,o))return;
            reading=null;
            scrutin126.Send(o,d);
        }

        void ShowDocket(Panel p,Docket d){
            var v=FundReading.Of(d);
            var me=d.Seats.Length==1 && d.Seats[0].Empire==p.Who?d.Seats[0]:null;
            bool counter=d.Stage==Decision.Revision && d.Borrower==p.Who && p.Turn<=v.Last;
            bool vote=me!=null && p.Sanction103<3 && v.CanVote(d,p.Turn,p.Leaving);
            bool live=d.Stage==Decision.Ballot || d.Stage==Decision.Revision;
            string terms=d.LongTerm?L.F("Programme",d.Target):L.F("B057");
            string facts=L.F("CaseAmount",d.Requested,d.Granted,d.Drawn,d.Score);
            string title=L.F("DealNumber",d.Id)+"     "+L.T(d.LongTerm?"Redressement":"Urgence");
            string history=d.PriorLoss104>0?L.F("FundHistory104",d.PriorLoss104.ToString("N0",L.Culture),d.LastLoss104):"";
            string tip=Tip16.Card(title,facts+"\n"+d.Conclusion139i,L.F("TooltipTerms16"),terms+(history==""?"":"\n"+history));
            if(Event.current.type==EventType.Repaint){
                bool ballot=FundView16.ShowBallot(d);
                if(p.Archived103(d.Borrower)){
                    int width=ballot?251:352;
                    HistoryName103(p,new Rect(45,169,width,26),d.Borrower,Quiet);
                    SingleLine(new Rect(45,195,width,21),title,plain??regular,Gold,13);
                }else TwinName(d.Borrower,45,169,ballot?251:352,title,false,42,true);
                int amount=ballot?573:425;
                Icon(2,new Rect(amount,178,24,24),Gold);
                Legend(new Rect(amount+29,169,ballot?79:185,44),Units(d.Granted),plain??regular,Gold,22,.21f,TextAnchor.MiddleLeft,14);
                Help(new Rect(amount,170,ballot?110:214,45),tip);
                Cue(ballot?301:650,181,tip);
                if(ballot){
                    Tribune126(p,d,v);
                }else{
                    Rule(218);
                    // Une contre-offre ne doit pas inventer d'électorat ni de majorité.
                    Legend(new Rect(46,235,808,50),d.Conclusion139i,roman??medium??regular,
                        live?Gold:Rust,21,.3f,TextAnchor.MiddleCenter,14);
                    Legend(new Rect(46,288,808,45),facts,plain??regular,White,16,.22f,TextAnchor.MiddleCenter,12);
                    Legend(new Rect(83,337,734,77),terms,regular,Quiet,15,.2f,TextAnchor.MiddleCenter,12);
                    Help(new Rect(45,235,808,178),tip);
                }
                Rule(437);
            }
            if(scrutin126.Waiting){
                Text(45,445,808,44,L.F("A045"),Gold,16,true,TextAnchor.MiddleCenter);return;
            }
            if(p.FundUnavailable && (vote || counter)){
                Text(45,445,808,44,L.F("FundInactive16"),Rust);return;
            }
            if(counter || vote){
                if(Command(45,448,227,36,counter?L.T("Accepter l’enveloppe"):L.T("Voter pour"),!d.RevisionBloquee139)){
                    Repondre126(p,d,counter?Act.AcceptFund:Act.SupportFund);return;
                }
                if(Button(286,448,197,36,counter?L.T("Décliner"):L.T("Voter contre"))){
                    Repondre126(p,d,counter?Act.DeclineFund:Act.OpposeFund);return;
                }
                Help(new Rect(45,448,438,36),tip);
                var warning=new Rect(498,440,355,51);
                string info=d.RevisionBloquee139?L.F("H104"):scrutin126.Refused?Aides128.Rejet:history!=""?history:LastTurn(p,v.Last);
                Legend(warning,info,plain??regular,scrutin126.Refused || history!=""?Rust:Gold,14,.2f,TextAnchor.MiddleRight,12);
                Help(warning,scrutin126.Refused?Tip16.Card(info,d.Conclusion139i,L.F("TooltipTerms16"),terms):tip);return;
            }
            if(Event.current.type!=EventType.Repaint)return;
            if(scrutin126.Progress(clock.ElapsedMilliseconds)<1)return;
            if(!live){
                string status=d.Conclusion139i;
                if(d.Drawn>0)status=L.F("VPaid")+"   "+Units(d.Drawn)+"     "+status;
                string due=Echeances126.Lire(p,d,out string payments);
                var half=new Rect(45,439,due==""?767:519,55);
                Legend(half,status,plain??regular,d.Stage==Decision.Denied || d.Stage==Decision.Hold ||
                    d.Stage==Decision.Stopped?Rust:White,15,.2f,due==""?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,12);
                if(due!="")Legend(new Rect(573,439,242,55),due,plain??regular,Gold,15,.2f,TextAnchor.MiddleRight,12);
                Cue(829,454,Tip16.Card(title,status+"\n"+facts,L.F("TooltipTerms16"),payments==""?terms:payments));
                return;
            }
            string line=p.Turn>v.Last?"":
                me==null?(p.Who==d.Borrower?L.T("Votre empire ne vote pas sur son dossier."):""):
                me.Vote==0?L.T("Droit de vote suspendu."):L.F("B063");
            Legend(new Rect(45,443,543,45),line,plain??regular,White,15,.2f,TextAnchor.MiddleLeft,12);
            Legend(new Rect(590,443,225,45),L.F("BMCloses",d.Close),plain??regular,Gold,15,.2f,TextAnchor.MiddleRight,12);
            Cue(829,454,p.Sanction103>=3?L.F("FundFreeze103"):tip);
        }

    }

    // Les versements publics restent distincts des échéances du seul emprunteur.
    static class Echeances126 {
        internal static string Lire(Panel p,Docket d,out string detail){
            detail="";
            if(p.Who!=d.Borrower || d.Drawn==0)return "";
            var loans=p.Loans.Where(l=>l.Program==d.Id && l.Debtor==p.Who && l.Outstanding)
                .OrderBy(l=>l.Next).ToArray();
            if(loans.Length==0)return "";
            detail=string.Join("\n",loans.Select(l=>L.F("DealNumber",l.Id)+"    "+Terms.Payment(p,l)).ToArray());
            if(loans.Any(l=>l.Curve==null))return loans.Length==1?Terms.Payment(p,loans[0]):L.F("VLoans")+"   "+loans.Length;
            var dates=loans.SelectMany(l=>l.Curve.Points.Where(t=>!t.Historical))
                .GroupBy(t=>t.Turn).OrderBy(g=>g.Key).Select(g=>L.F("NextPayment",g.Key,g.Sum(t=>t.Value))).ToArray();
            if(dates.Length==0)return "";
            detail=string.Join("\n",dates);
            return dates[0];
        }
    }
}
