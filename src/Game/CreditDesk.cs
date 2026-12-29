using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        string principal="100",coupon="2",tenor="5",confirmKey="";
        int creditMode,third,confirmTurn=-1,confirmRev=-1;
        // Reserve this second gesture for high-risk actions such as war, default and terminating agreements.
        // Offers, subscriptions, counteroffers and their responses use Command followed by QueueDecision.
        bool Confirm(Panel p,string key,int x,int y,int w,int h,string label,bool valid=true){
            bool same=confirmKey==key && confirmTurn==p.Turn && confirmRev==p.Revision;
            if(same && !valid){AnnulerConfirmation136();same=false;}
            if(same)confirmationVue139=true;
            if(!Button(x,y,w,h,same?L.T("Confirmer"):label,same,valid))return false;
            if(same){confirmKey="";return true;}
            confirmKey=key;confirmTurn=p.Turn;confirmRev=p.Revision;
            message="Cliquez à nouveau sur Confirmer pour valider cette décision.";
            return false;
        }
        bool confirmationVue139;
        string CreditValueTip(Panel p,Loan a,string fallback){
            if(!DealValue95.Interest(a,p.Who,out int planned,out decimal share))return fallback;
            return Tip16.Card(L.F("VInterest"),L.F("CreditPaid95",Tip16.Strong(Units(a.InterestPaid)),
                DealValue95.Number(share,L.Culture))+"\n"+L.F("CreditPlan95",Units(planned)),
                L.F("B001"),Units(a.Amount)+"\n"+fallback);
        }
        bool LoanFields(int x,int y,int width,out Loan offer,RevisionDraft form=null,int rachat136=0){
            int part=width/3;
            Text(x,y,part,24,L.T("Capital"),Gold,14,true);
            Text(x+part,y,part,24,L.T("Taux par tour (%)"),Gold,14,true);
            Text(x+part*2,y,part,24,L.T("Échéances"),Gold,14,true);
            var capital=FieldText(x,y+26,part-12,form==null?principal:form.Amount,7);
            var rate=FieldText(x+part,y+26,part-12,form==null?coupon:form.Rate,2);
            var count=FieldText(x+part*2,y+26,part-8,form==null?tenor:form.Count,2);
            string capital136=Finances136.Capital(rachat136);
            Help(new Rect(x,y-3,part-48,28),capital136);
            Help(new Rect(x,y+26,part-12,33),capital136);
            Cue(x+part-48,y+2,capital136);
            if(form==null){principal=capital;coupon=rate;tenor=count;}
            else{form.Amount=capital;form.Rate=rate;form.Count=count;}
            int a,b,d;int.TryParse(capital,out a);int.TryParse(count,out d);
            bool ok=int.TryParse(rate,out b) && b>=0 && b<=12 && d>=2 && d<=40 && a>=d && a<=1000000;
            offer=ok?new Loan{Amount=a,Percent=b,Length=d}:new Loan{Length=1};
            return ok;
        }
        static string Tresor40(Panel p,int montant,string titre){
            string solde=(p.Raw/1000m).ToString("#,0.###",L.Culture);
            return Tip16.Card(titre,L.F("VNoCash"),L.F("A029"),Tip16.Strong(solde)+"   <   "+Units(montant));
        }
        int CreditSeat(Panel p){
            if(creditMode!=0)return 0;
            return Math.Max(0,Array.FindIndex(p.Links.Where(l=>l.Relation!=7).ToArray(),l=>l.Empire==selected));
        }
        void Credits(Panel p){
            int portrait=viaDiplomacy?visit.Target:-1;
            var book=p.LoanBook109(portrait);
            bool direct=Rules109.Enabled(Modules109.Credit),bonds=p.Engagements125(portrait);
            if(creditMode==0 && !direct || creditMode==2 && !bonds)PortfolioList(p);
            if(direct && FinancePage(0,L.T("Nouvelle offre"),creditMode==0) && creditMode!=0){
                ChangeSheet();GUI.FocusControl(null);creditMode=0;page=CreditSeat(p);message="";
            }
            string title=L.F("MyLoans",book.Active.Length);
            if(FinancePage(direct?1:0,title,creditMode==1,false,false,TabHelp96.Finance(6,1,false,title))
                && (creditMode!=1 || !portfolio))ReturnToLoans(p,book);
            if(bonds){
                string market=L.F("BMSovereign");
                if(FinancePage(direct?2:1,market,creditMode==2,false,creditMode!=2 && p.MarketNewsFor(portrait),
                    Tip16.Card(market,L.F("LoanSplit"))) && creditMode!=2){
                    ChangeSheet();GUI.FocusControl(null);creditMode=2;page=0;message="";ResetMarket();
                }
            }
            if(creditMode==1 && !portfolio && pendingCredit==null && (loanPick>0 || reading!=null || filed!=null || details)
                && Back108(details?title:origineEmission127>0?L.F("BMSovereign"):return117?.Mail==true?Destination117(p):L.F("List15"))){
                if(details){details=false;confirmKey="";gesture.Cancel();}
                else if(return117?.Mail==true){ReturnDecision117(p);return;}else if(!RetourEmission127(p))ReturnToLoans(p,book);
            }
            if(creditMode==2){MarketDesk(p);return;}
            if(creditMode==0 && LoupeGuide128(p,false))return;
            if(creditMode==0){
                PaintedStrip107(1,new Rect(20,172,864,56),427);
                var contacts=p.Links.Where(row=>row.Relation!=7).ToArray();
                if(contacts.Length==0){Text(42,238,800,55,L.F(p.Links.Length==0?"A063":"B007"),Quiet);return;}
                if(viaDiplomacy){
                    page=Array.FindIndex(contacts,r=>r.Empire==visit.Target);
                    if(page<0){Text(42,238,792,58,L.T("La guerre interrompt les paiements directs entre vos deux empires."),Quiet);return;}
                }else Stepper(668,127,185,contacts.Length,ref page,true);
                var contact=contacts[page];if(!Bilateral(p,contact.Empire))return;
                People(42,180,405,40,Mark(contact.Empire),White,20,true);
                Loan terms;bool valid=LoanFields(42,235,816,out terms);
                Text(42,306,806,49,valid?L.F("LoanQuote",terms.Projected(),terms.Projected()-terms.Amount):L.T("Capital entre le nombre d’échéances et 1 000 000. Taux de 0 à 12 %. Durée de 2 à 40 tours."),valid?Quiet:Rust,15);
                if(valid)Text(42,355,806,26,CreditUI31.Pic(terms.Amount,terms.Length,terms.Percent),Gold,15,true);
                Help(new Rect(320,232,210,28),Aides128.Interets());
                Help(new Rect(598,232,214,28),Tip16.Card(L.F("B003"),Aides128.Regle("F053")));
                if(valid && Event.current.type==EventType.Repaint){
                    var quote=new Rect(42,306,806,75);
                    if(quote.Contains(Event.current.mousePosition))Help(quote,new Stake94(p,contact.Empire).CreditHint());
                }
                Help(new Rect(42,383,325,37),Guide128.NotePersonnelle(p));
                Help(new Rect(446,383,356,37),Tip16.Card(L.F("LoanService",Units(book.Service)),L.F("LoanSplit")));
                Cue(543,237,Aides128.Interets());Cue(826,237,Tip16.Card(L.F("B003"),Aides128.Regle("F053")));
                Text(42,383,326,37,L.F("LoanRating",p.Rating),Gold,14,true);
                Cue(374,391,Guide128.NotePersonnelle(p));
                Text(446,383,360,37,L.F("LoanService",Units(book.Service)),White,14,true);
                Cue(814,391,Tip16.Card(L.F("LoanService",Units(book.Service)),L.F("LoanSplit")));
                string offre136=p.Pret136(contact.Empire,true),demande136=p.Pret136(contact.Empire,false);
                bool lend=Button(42,451,226,35,L.T("Proposer un prêt"),false,offre136==null && valid && p.Raw>=terms.Amount*1000L);
                bool ask=Button(283,451,249,35,L.T("Demander à emprunter"),false,demande136==null && valid);
                if(demande136!=null)Obstacle136(283,420,249,451,35,demande136,title);
                if(offre136!=null)Obstacle136(42,420,226,451,35,offre136,title);
                else if(valid && p.Raw<terms.Amount*1000L){
                    if(demande136==null)SingleLine(new Rect(42,419,805,30),L.F("F054"),plain??regular,Rust,14);
                    else SiteLine115(new Rect(42,420,226,30),L.F("VNoCash"),plain??regular,Rust,14,11);
                    Help(new Rect(42,451,226,35),Tresor40(p,terms.Amount,L.T("Proposer un prêt")));
                }
                if(lend || ask){
                    var instruction=new Order{Action=lend?Act.Lend:Act.Borrow,Other=contact.Empire,Amount=terms.Amount,Periods=terms.Length,Rate=terms.Percent};
                    if(!SubmitOrder(p,instruction))return;
                    ResetCreditView();pendingCredit=instruction;creditMode=1;page=0;
                }
                return;
            }
            if(pendingCredit!=null){
                // Wait for the simulation snapshot that contains this click.
                // A stale or refused command must never open the first unrelated loan.
                if(p.Revision<=pendingCredit.Revision && pendingCredit.Generation==p.Generation &&
                    p.Who==pendingCredit.Who && p.Turn==pendingCredit.Turn){
                    PaintedStrip107(1,new Rect(20,172,864,72),302);
                    Text(42,251,785,58,L.T("Examen de la proposition…"),Quiet,16);return;
                }
                loanPick=lastDecision?.LoanFor(p,pendingCredit)??-1;
                pendingCredit=null;portfolio=loanPick<1;
            }
            if(reading==null && filed==null){
                if(loanPick<=0 && details)loanPick=detailId;
                if(loanPick>0)page=book.Find(loanPick);
                if(loanPick<=0)portfolio=true;
            }
            if(!portfolio && (!book.Contains(page) || creditReturn!=null && (!creditReturn.Matches(book) || creditReturn.Closed(book) ||
                loanPick>0 && loanPick!=creditReturn.Id && book.Archive.Contains(page))))
                ReturnToLoans(p,book);
            if(portfolio){
                NoteEntete128(p);
                if(LoupeGuide128(p,!direct && Rules109.Enabled(Modules109.Fund)))return;
                LoanRows(p,book);return;
            }
            var l=p.Loans[page];
            loanPick=l.Id;
            NoteEntete128(p);
            if(LoupeGuide128(p,l.Program>0,l.Loss>0 || l.Misses>=3?(l.Program>0?6:2):l.Misses>0?(l.Program>0?5:1):0))return;
            if(creditReturn==null)creditReturn=new LoanReturn109(book,LoanBook109.Group(l),0,l.Id);
            if(detailId!=l.Id)details=false;
            bool owe=l.Debtor==p.Who;
            int other=owe?l.Creditor:l.Debtor;
            bool archived=p.Archived103(other);
            if(!archived && other!=p.Institution && !Bilateral(p,other))return;
            Action<Act> invoke=action=>SubmitOrder(p,new Order{Action=action,Other=other,Id=l.Id});
            if(!details && !l.WantsGrace && l.Curve!=null){LoanCard(p,l,owe,other);return;}
            if(l.Status!=Phase.Waiting)PaintedStrip107(ContractPicture105.Credit(l,p.Institution),new Rect(20,169,864,54),l.Issue>0?702:585);
            if(archived)HistoryName103(p,new Rect(42,176,555,39),other,Quiet);
            else People(42,176,555,39,Mark(l.Creditor)+"   →   "+Mark(l.Debtor),White,18,true);
            if(l.Status==Phase.Waiting){LoanProposal(p,l,owe,other,invoke);return;}
            Text(42,224,811,28,L.F("LoanTerms",l.Amount,l.Percent,l.Length,l.Projected()),Quiet);
            bool frozen=l.Status==Phase.Missed;
            int gap=p.LoanRoom104(l);
            string state=!l.Outstanding?LoanBook109.Result(l,p.Who):gap>0?p.RoomHint104(gap):frozen?p.RecoveryLine103(l):L.Report(l.Reason);
            if(l.Issue>0)state=L.F("Tranche109")+" · "+state;
            SingleLine(new Rect(42,252,777,35),state,plain??regular,gap>0 || frozen || l.Loss>0?Rust:Gold,15);
            Help(new Rect(42,252,777,35),frozen?Tip16.Card(state,(gap>0?p.RecoveryLine103(l)+"\n":"")+L.F("RecoveryTip103"),L.F("TooltipTerms16"),Guide128.RegleRetard(l)):state+Guide128.Retard(l));
            var conseil34=Prets34.Conseil(l);
            if(conseil34!=null){
                Text(42,291,809,55,conseil34,White,15);
                Text(42,351,809,32,Prets34.Pic(null,l),Gold,15,true);
                return;
            }
            var suite34=archived?null:Prets34.Suite(l,p.Loans,p.Who,p.Turn);
            if(suite34!=null){
                Text(42,291,809,38,Prets34.Pic(l,suite34),Gold,15,true);
                if(Command(42,342,360,38,L.T("Contre-offre")+"  ›"))SelectCredit(p,suite34,creditReturn);
                return;
            }
            Text(42,291,809,55,L.F("LoanDetails",l.Balance,l.InterestDue,l.Arrears,l.PrincipalPaid+l.InterestPaid)+
                    (l.Outstanding?"    •    "+L.Expanded(Terms.Payment(p,l)):""),White);
            Cue(831,261,l.Program>0?Guide128.FicheFonds(l):Guide128.FichePret(l));
            Help(new Rect(42,287,802,60),CreditValueTip(p,l,L.F("LoanCost")));
            if(archived || !l.Outstanding || Terms.Interrupted(p,l))return;
            if(!owe){
                if(l.GraceRequest>=0){
                    Help(new Rect(42,358,446,42),Guide128.Report());
                    Help(new Rect(501,358,198,42),Guide128.Report());
                    if(Button(42,358,446,42,L.T("Accorder 2 tours sans nouvel intérêt"),true))invoke(Act.GrantGrace);
                    if(Button(501,358,198,42,L.T("Refuser")))invoke(Act.DenyGrace);
                }
                return;
            }
            if(l.Program==0 && !l.GraceUsed && l.GraceRequest<0)
                Help(new Rect(42,357,279,38),Guide128.Report());
            if(l.Status==Phase.Current && !l.Standstill)
                Help(new Rect(340,357,362,38),Guide128.Suspension(l));
            if(l.Program==0 && !l.GraceUsed && l.GraceRequest<0 && Button(42,357,279,38,L.T("Demander un report")))invoke(Act.RequestGrace);
            if(l.Status==Phase.Missed){
                if(l.Payoff()*1000L>p.Raw){
                    SingleLine(new Rect(650,357,204,38),L.F("VNoCash"),plain??regular,Rust,14);
                    Help(new Rect(340,357,300,38),Tresor40(p,l.Payoff(),L.F("Payoff",l.Payoff())));
                }
                if(Button(340,357,300,38,L.F("Payoff",l.Payoff()),true,l.Payoff()*1000L<=p.Raw))invoke(Act.CureLoan);
            }else if(!l.Standstill && Confirm(p,"suspend-"+l.Id,340,357,362,38,L.T("Suspendre au risque d’un défaut")))invoke(Act.FreezeLoan);
            if(viaDiplomacy || l.Program>0 || l.Replaces!=0 || !direct)return;
            var options=p.Links.Where(x=>x.Empire!=other && x.Relation!=7).ToArray();
            if(options.Length==0)return;
            Stepper(42,414,139,options.Length,ref third);
            var buy=options[third];
            People(200,409,275,40,L.F("Buyout",Mark(buy.Empire)),Quiet);
            Refinance(p,l,buy.Empire,true,false);
        }
        void Refinance(Panel p,Loan l,int lender,bool available,bool separate){
            Text(480,410,66,34,L.T("Taux %"),Quiet);
            coupon=FieldText(547,411,58,coupon,2);
            Text(620,410,76,34,L.T("Durée"),Quiet);
            tenor=FieldText(696,411,66,tenor,2);
            int rt,tm;int.TryParse(tenor,out tm);
            bool eligible=int.TryParse(coupon,out rt) && rt>=0 && rt<=12 && tm>=2 && tm<=40 && l.Payoff()>=tm;
            string doublon136=available?p.Pret136(lender,false):null;
            if(Button(42,separate?451:460,387,34,L.F("Refinance",l.Payoff()),true,available && eligible && doublon136==null)){
                SubmitOrder(p,new Order{Action=Act.Buyout,Other=l.Creditor,Third=lender,Id=l.Id,Amount=l.Payoff(),Rate=rt,Periods=tm});
                if(separate){Choose(p,3);return;}
            }
            if(doublon136!=null){
                SiteLine115(new Rect(449,separate?451:448,400,separate?34:24),doublon136,plain??regular,Rust,13,11);
                Help(new Rect(42,separate?451:460,387,34),Tip16.Card(L.F("Refinance",l.Payoff()),doublon136));
            }else if(!eligible || !available){
                int max40=Math.Min(40,l.Payoff());
                string bornes40=L.F("B002")+"   0–12    ·    "+L.F("B003")+"   2–"+max40;
                string motif40=!available?L.F("B015"):max40<2?L.F("F053"):bornes40;
                SingleLine(new Rect(449,separate?451:448,400,separate?34:24),motif40,plain??regular,Rust,13);
                Help(new Rect(42,separate?451:460,387,34),Tip16.Card(L.F("Refinance",l.Payoff()),motif40,L.F("TooltipTerms16"),max40<2?"":L.F("F053")));
            }else Text(449,separate?451:448,400,separate?34:24,CreditUI31.Pic(l.Payoff(),tm,rt),Gold,14,true);
            if(!separate)Text(449,472,400,32,L.T("Le repreneur paie l’ancien prêteur, intérêts compris."),Quiet,13);
        }
    }
}
