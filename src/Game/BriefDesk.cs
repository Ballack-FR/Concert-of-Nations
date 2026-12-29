using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        readonly RevisionDraft revisionForm=new RevisionDraft();
        static string Units(long n)=>Layout.Integer(n);
        static string Signed(long n)=>n==0?"0":(n>0?"+":"−")+Units(Math.Abs(n));
        static string Stock(long value)=>Layout.StockText(value);
        static string Change(long value)=>value>0 && value<1000?"<1":value<0 && value> -1000?">−1":Signed(Layout.Whole(value));
        static string LastTurn(Panel p,int last)=>last==p.Turn?L.F("VUrgent"):L.F("VLast",last);
        static Rule Invitation139(Panel p,DispatchItem item){
            if(item.Tab!=9 || item.Mode!=1 || item.Index<0 || item.Index>=p.Embargoes.Length)return null;
            var r=p.Embargoes[item.Index];
            return r.Id==item.Id && r.Issuer==item.Other && EmbassyVisit.Known(p,r.Issuer) &&
                EmbassyVisit.Known(p,r.Target)?r:null;
        }
        string Subject(Panel p,DispatchItem item){if(item.IsIncident33)return LibelleVolet32.Depeche33(p.Incidents33.Any(x=>x.Id==item.Id && x.Victime==p.Who));if(item.IsProjet29)return ProjetTexte29.Titre;if(item.IsEscale122)return DestinationEscale122(p,item.Id);
            if(item.IsPactWar)return Person(p,item.War.Target);
            if(item.IsRuling)return RulingText.Status(p.Rulings[item.Index]);
            var vote=item.Ballot(p);
            if(vote!=null)return VoteReading.Byline(vote,id=>Person(p,id));
            if(item.IsProject){
                var project=p.AirProjects[item.Index];
                return Units(project.Host==p.Who?project.HostCost:project.GuestCost);
            }
            if(item.IsAirport)return PortTariff(p.AccessDeals[item.Index]);
            if(item.Tab==1){
                var a=p.Aids[item.Index];
                return Signed(a.To==p.Who?a.Amount:-a.Amount)+" × "+a.Periods;
            }
            if(item.Tab==6 && !p.Loans[item.Index].WantsGrace){
                var l=p.Loans[item.Index];return l.Replaces==0?Signed(l.Creditor==p.Who?-l.Amount:l.Amount):Units(l.Amount);
            }
            if(item.Tab==8 && item.Mode==0){
                var t=p.Treaties.First(a=>a.Id==item.Id);
                return t.Yes.Length+"/"+t.Voters.Length;
            }
            return Invitation139(p,item)==null?"":L.F("I053",item.Id);
        }
        static string GrantHint(Aid a){
            if(a.Purpose==GrantPurpose.Appeal && a.By==a.To)return L.F("F002");
            return L.T(GrantPlan.Label(a.Purpose));
        }
        string ReadingHint(Panel p,DispatchItem item){if(item.IsIncident33)return LibelleVolet32.Contexte33(p.Incidents33.Any(x=>x.Id==item.Id && x.Victime==p.Who))+"\n"+NoticeLine(p,item);if(item.IsProjet29)return ProjetTexte29.Aide;if(item.IsEscale122)return AideEscale122(p,item.Id);
            if(item.IsPactWar)return Person(p,item.Other)+"\n"+Subject(p,item)+"\n"+
                L.F("FrontStart",item.War.Since,Person(p,item.War.First))+"\n"+L.F(item.RequiresAction?"C013":"RelNo");
            if(item.IsRuling)return RulingHint(p,p.Rulings[item.Index]);
            switch(item.Tab){
                case 1:
                    var a=p.Aids[item.Index];var quote=Brief.Of(p,a);
                    if(quote.Sanction129)return L.F("AidTotal",Units(quote.Total))+"\n"+Demandes129.Sanctions;
                    return L.F("AidTotal",Units(quote.Total))+"   "+
                        (a.Purpose!=GrantPurpose.None?GrantHint(a)+"\n":"")+
                        (quote.Stops>0?L.F("VBreak",Units(quote.Forgone)):a.Exclusive?L.T("Exclusif"):L.F("VGift"));
                case 6:
                    var l=p.Loans[item.Index];
                    return l.WantsGrace?L.F("GraceSummary",l.Id):L.F("LoanTerms",l.Amount,l.Percent,l.Length,l.Projected());
                case 8:if(item.Mode==0)return L.F("VUnanimous")+"\n"+L.F("VProtect");
                    return AidSummary(p.Appeals[item.Index]);
                case 9:
                    var h=item.Ballot(p);
                    if(h!=null)return MotionHint(p,h);
                    var mesure139=Invitation139(p,item);
                    if(mesure139!=null)return Tip16.Card(L.F("I060",mesure139.Id),Tip16.Gold(LastTurn(p,item.Last)),
                        L.F("Target16"),Tip16.Strong(Person(p,mesure139.Target)),L.T(Council.RuleLabel(mesure139.Kind)),
                        Sector(p,mesure139.Mask,mesure139.Product)+"\n"+L.F("H145",mesure139.Until-1));
                    break;
                case 10:
                    if(item.IsProject)return AirProjectHint(p,p.AirProjects[item.Index]);
                    if(item.IsAirport){
                        var deal=p.AccessDeals[item.Index];
                        return AideAccord40(p,deal);
                    }
                    var mine=p.Leases[item.Index];
                    if(item.Mode==3)return MineReading(mine);
                    return L.F("LeaseTerms",mine.Cost,mine.Fee,mine.Duration,mine.Share,100-mine.Share);
            }
            return L.T("Ouvrir le dossier")+"\n"+LastTurn(p,item.Last);
        }
        string NoticeLine(Panel p,DispatchItem item){if(item.IsIncident33)return item.RequiresAction?Subject(p,item):LibelleVolet32.Etat33(p.Incidents33.First(x=>x.Id==item.Id));
            if(item.IsPactWar)return Subject(p,item);
            if(item.RequiresAction)return "";
            if(item.IsRuling && RulingText.Active(p.Rulings[item.Index]))return L.F("AwaitReply116",Person(p,item.Other));
            if(item.Tab==10 && item.Mode==3)return L.F("AutoEnd120",item.Last,item.Last+1);
            return "";
        }
        void Letters(Panel p){
            var items=Dispatches.Mail(p,Peer109);
            PaintedStrip107(8,new Rect(20,114,864,56));
            Icon(9,new Rect(47,131,24,24),Gold);
            int actions=items.Count(q=>q.RequiresAction);
            SingleLine(new Rect(82,116,291,28),L.F("VMail"),roman??medium??regular,White,19);
            SingleLine(new Rect(82,144,291,22),L.F("Action120")+"  "+actions+"     "+
                L.F("Info120")+"  "+(items.Length-actions),plain??regular,Quiet,12);
            if(clock.ElapsedMilliseconds<retryUntil119){
                var retry=new Rect(386,119,467,46);
                string info=L.F("AudienceRetry119");
                Legend(retry,info,plain??regular,Gold,15,.28f,TextAnchor.MiddleRight,11);
                Help(retry,info);
            }
            int page=mailView.First=ScrollRows(mailView.First,items.Length,5,new Rect(30,171,850,331));
            if(Event.current.type==EventType.Repaint){
                var visible=items.Skip(page).Take(5).ToArray();
                if(inbox.Preview || inbox.Signal121)inbox.ReadVisible(visible);
                embassyLight121.Read(p,visible);
            }
            if(items.Length==0){Text(63,215,728,56,Peer109>=0?L.F("NoPeerMail119"):L.T("Aucune réponse attendue"),White,17);return;}
            for(int j=0;j<5 && page+j<items.Length;j++){
                var q=items[page+j];int y=177+j*65;
                var row=new Rect(40,y,822,60);
                bool hover=row.Contains(Event.current.mousePosition),urgent=q.RequiresAction && q.Last==p.Turn;
                string key=q.Key+"#"+q.Other;
                if(Tap(row,key,navigation:key)){OpenQuestion(p,q);return;}
                if(hover)Tile(row,new Color32(109,138,169,74),4);
                if(j>0)Tile(new Rect(44,y-3,812,1),Color.white,0,thread);
                var cell=new Rect(101,y+12,201,36);
                if(!Medal(q.Other,new Rect(49,y+7,46,46)))Icon(q.Tab==7?0:9,new Rect(57,y+14,31,31),Gold);
                if(urgent)Alert(89,y+12,"!",7.5f);
                int kind=q.Tab==1?9:q.Tab==6?2:q.Tab==8?3:q.Tab==10?7:q.Tab==9?4:0;
                var vote=q.Ballot(p);
                string notice=NoticeLine(p,q);
                if(vote!=null){
                    MotionRow(p,vote,new Rect(106,y+3,563,54));
                }else{
                    var mesure139=Invitation139(p,q);
                    if(mesure139!=null){
                        SiteLine115(new Rect(101,y+3,201,25),NameOf(q.Other),roman??medium??regular,White,17,12);
                        string numero139=L.F("I053",mesure139.Id);
                        if(Event.current.type==EventType.Repaint && RunWidth(plain??regular,numero139,11,.32f)>198)
                            numero139=L.F("F012")+"    "+Units(mesure139.Id);
                        SiteLine115(new Rect(101,y+28,201,25),numero139,plain??regular,Quiet,14,11);
                    }else SingleLine(cell,NameOf(q.Other),roman??medium,White,17);
                    PlayerHover(cell,q.Other);
                    Icon(kind,new Rect(308,y+20,21,21),Silk);
                    if(mesure139!=null){
                        SiteLine115(new Rect(340,y+3,334,25),L.T(Council.RuleLabel(mesure139.Kind)),plain??regular,White,15,12);
                        SiteLine115(new Rect(340,y+28,334,25),L.F("Target16")+"    "+Person(p,mesure139.Target),plain??regular,Quiet,14,11);
                    }else if(q.Tab==10 && q.Mode==1 && q.Index>=0 && q.Index<p.Leases.Length && p.Leases[q.Index].Id==q.Id){
                        var mine=p.Leases[q.Index];
                        SiteLine115(new Rect(340,y+3,334,25),Product(mine.Product)+"    "+L.F("H020",mine.Id),plain??regular,White,15,12);
                        SiteLine115(new Rect(340,y+28,334,25),mine.Countered?L.F("A054"):MineOfferLabel108(p,mine),plain??regular,Quiet,14,11);
                    }else if(notice.Length!=0){
                        Legend(new Rect(340,y+3,334,25),ReplyTitle(p,q),plain??regular,White,15,.26f,TextAnchor.MiddleLeft,12);
                        Legend(new Rect(340,y+28,334,25),notice,plain??regular,Quiet,14,.26f,TextAnchor.MiddleLeft,11);
                    }else{
                        Text(340,y+6,179,48,ReplyTitle(p,q),White,15);
                        Legend(new Rect(522,y+6,152,48),Subject(p,q),plain??regular,Gold,15,.26f,TextAnchor.MiddleRight,12);
                    }
                }
                string due=q.IsPactWar?L.F("RelStarted",q.War.Since):q.IsRuling?RulingText.When(p.Rulings[q.Index],p.Turn):
                    q.Tab==10 && q.Mode==3?MineClock(p.Leases[q.Index],p.Turn):urgent?L.F("VUrgent"):L.F("Turn",q.Last);
                string role=L.F(q.RequiresAction?"Action120":"Info120");
                Legend(new Rect(680,y+2,143,23),role,medium??regular,q.RequiresAction?Gold:Silk,13,.28f,TextAnchor.MiddleRight,11);
                Legend(new Rect(680,y+25,143,34),due,plain??regular,
                    urgent?Gold:Quiet,13,.28f,TextAnchor.MiddleRight,11);
                Legend(new Rect(830,y+7,23,46),"›",plain??regular,hover?White:Gold,22,0);
                if(hover && (vote==null || String.IsNullOrEmpty(emblemTip))){
                    string texte=ReadingHint(p,q);
                    Help(row,Tip16.Titled(texte)?texte:role+"\n"+texte);
                }
            }
        }
        void SentAid109(Panel p,Order cmd){
            ChangeSheet();feedbackOrder=cmd;tab=1;mailView.Show(false);page=-1;
        }
        int aidId109;
        void ChangedFile109(){
            string destination="changed/"+tab+"/"+(tab==1?aidId109:tradeId109);
            Text(56,212,790,86,L.F("F088"),Quiet,17);
            if(Button(310,313,280,38,L.T("Retour"),navigation:destination)){ChangeSheet();page=-1;}
        }
        void AidCard(Panel p){
            if(feedbackOrder!=null && (feedbackOrder.Action==Act.Offer || feedbackOrder.Action==Act.Request)){
                var order=feedbackOrder;
                if(p.Revision<=order.Revision && p.Turn==order.Turn && p.Generation==order.Generation){
                    BandeRegistre134(15,114,68,L.T(Lobbies.Pages[1]));Text(56,196,790,80,L.T("Examen de la proposition…"),Quiet,17);return;
                }
                page=AidPages109.Sent(p,Peer109,order,lastDecision);
                feedbackOrder=null;
                if(page<0){
                    // Closed or refused immediately. Do not select a neighbouring live agreement.
                    ChangeSheet();tab=3;page=0;return;
                }
                filed=new ReplyNote(order,p.Aids[page].Id,1,"","");
            }
            if(aidId109>0){
                RevoirPage136(AidPages109.Resolve(p,Peer109,aidId109));
                if(page<0){BandeRegistre134(15,114,68,L.T(Lobbies.Pages[1]));ChangedFile109();return;}
            }
            int[] pages=AidPages109.For(p,Peer109);
            if(pages.Length==0){ListPage(p);return;}
            int local=Array.IndexOf(pages,page);
            if(local<0){ChangeSheet();local=0;page=pages[local];}
            Stepper(685,127,172,pages.Length,ref local);
            if(page!=pages[local]){TurnQuestion(ref page,pages[local],true);return;}
            var a=p.Aids[page];bool incoming=a.To==p.Who,answer=a.Status==Phase.Waiting && a.Respondent==p.Who;
            aidId109=a.Id;
            int other=incoming?a.From:a.To;
            if(!Bilateral(p,other))return;
            People(47,124,573,38,Mark(other)+"     "+L.F(a.By==a.From?"F048":"F002"),White,19,true);
            PaintedStrip107(15,new Rect(42,173,810,82),480);
            const int x=56;var q=Brief.Of(p,a);
            string label=L.F(incoming?"VReceive":"VGive");
            Caps(new Rect(x,184,394,26),label+(a.Exclusive?"    "+L.T("Exclusif"):""),Quiet,10.6f,TextAnchor.MiddleLeft);
            Icon(2,new Rect(x,220,28,28),Gold);
            Legend(new Rect(x+39,211,424,44),Signed(q.Now)+"  ×  "+a.Periods,roman??medium,Gold,26,.36f,TextAnchor.MiddleLeft,19);
            var link=p.Links.FirstOrDefault(l=>l.Empire==other);
            string hint=L.F("DealNumber",a.Id)+"\n"+L.F("VPer")+"\n"+L.F("VGift");
            if(a.Periods>1)hint+="\n"+Demandes129.FinAide139i;
            if(a.Purpose!=GrantPurpose.None)hint=GrantHint(a)+"\n"+hint;
            if(link!=null)hint+="\n"+L.F(incoming?"AidNeed":"AidPower",incoming?link.Dependent:link.Power);
            Help(new Rect(x,182,397,76),hint);
            Cue(632,134,hint);
            var figure=new Rect(x,211,438,44);
            if(a.Purpose!=GrantPurpose.None && figure.Contains(Event.current.mousePosition))
                NameTip(figure,GrantHint(a));
            if(q.CanCounter129 && revisionForm.Open(p,a.Id)){AidRevision(p,a,other);return;}
            Text(x,257,780,31,L.F("VAidTotal")+"    "+Units(q.Total),White,16,true);
            Tile(new Rect(x,297,780,1),Color.white,1,thread);
            if(answer){
                string note=q.Stops>0?L.F("VBreak",Units(q.Forgone)):a.Exclusive?L.T("L’accord remplace les autres aides reçues."):L.F("VGift");
                if(q.Sanction129)note=Demandes129.Sanctions;
                else if(q.Motif139!=null)note=L.F(q.Motif139);
                else if(q.Blocked && !incoming && p.Raw<a.Amount*1000L)note=L.F("VNoCash");
                Text(x,310,743,46,note,q.Stops>0 || q.Blocked?Gold:Quiet,15,q.Stops>0);
                if(q.Stops>0 && incoming && !q.Sanction129){
                    string losses=LostAid119.Detail(p,a,viaDiplomacy,NameOf,Units);
                    if(viaDiplomacy)losses+="\n"+L.F("AidNames119");
                    Help(new Rect(x,310,743,46),losses);
                    Cue(809,324,losses);
                }
                Text(x,365,780,36,LastTurn(p,q.Last),q.Last==p.Turn?Gold:White,15);
                if(Command(x,440,134,34,L.T("Accepter"),!q.Blocked))Submit(p,Act.Accept,other,a.Id);
                if(Button(201,440,130,34,L.T("Refuser")))Submit(p,Act.Decline,other,a.Id);
                if(a.Parent==0 && Command(649,440,187,34,L.T("Contre-offre"),q.CanCounter129)){
                    revisionForm.Edit(p,a);confirmKey="";message="";GUI.FocusControl(null);
                }
            }else{
                Text(x,315,780,45,a.Status==Phase.Current?L.F("VPaid")+"     "+Units(a.Paid*(long)a.Amount)+"        "+L.F("B003")+"    "+a.Paid+"/"+a.Periods:L.T("En attente"),White,16,true);
                if(q.Sanction129)Text(x,365,780,56,a.Status==Phase.Current?Demandes129.Suspension:Demandes129.Sanctions,Gold,15);
                if(a.Status==Phase.Current)Help(new Rect(x,313,780,49),L.T("Chacun peut interrompre les prochains versements."));
                if(a.Status==Phase.Current?Confirm(p,"withdraw-"+a.Id,x,440,199,34,L.T("Résilier")):
                    Command(x,440,199,34,L.T("Retirer")))Submit(p,Act.End,other,a.Id);
            }
        }
        void AidRevision(Panel p,Aid a,int other){
            var f=revisionForm;
            Text(56,263,376,30,L.T("Montant par tour"),White,14);
            Text(460,263,376,30,L.T("Durée en tours"),White,14);
            f.Amount=FieldText(56,296,376,f.Amount,7);f.Count=FieldText(460,296,376,f.Count,2);
            int n,d;int.TryParse(f.Amount,out n);int.TryParse(f.Count,out d);
            if(d==1)f.Exclusive=false;
            if(Button(56,337,780,31,f.Exclusive?L.T("Exclusivité demandée • changer"):L.T("Aide cumulable • changer"),false,d>1)){
                f.Exclusive=!f.Exclusive;confirmKey="";
            }
            bool valid=n>0 && n<=Ledger.Limit && d>0 && d<=30 && (!f.Exclusive || d>1) && (p.Who!=a.From || p.Raw>=n*1000L);
            Text(56,377,780,45,valid?L.F("VAidTotal")+"   "+Units(n*(long)d):p.Who==a.From && p.Raw<n*1000L?
                L.F("VNoCash"):L.T("Saisissez des montants et une durée valides."),valid?Gold:Rust,15);
            if(Command(56,440,214,34,L.T("Contre-offre"),valid))
                SubmitOrder(p,new Order{Action=Act.Counter,Other=other,Id=a.Id,Amount=n,Periods=d,Exclusive=f.Exclusive});
            if(Button(290,440,135,34,L.F("Cancel108"))){f.Cancel();confirmKey="";message="";GUI.FocusControl(null);}
        }
        void LoanProposal(Panel p,Loan l,bool owe,int other,Action<Act> invoke){
            var q=Brief.Of(p,l);
            bool mine=l.Respondent==p.Who,war=Terms.Interrupted(p,l);
            if(q.CanCounter129 && !war && revisionForm.Open(p,l.Id)){
                ReviseCredit(p,l,other);return;
            }
            PaintedStrip107(ContractPicture105.Credit(l,p.Institution),new Rect(20,220,864,92),l.Previous>0?590:146);
            Caps(new Rect(58,226,255,25),L.F("VAtOnce"),White,10.6f,TextAnchor.MiddleLeft);
            Icon(2,new Rect(57,264,27,27),Gold);
            Legend(new Rect(99,252,214,48),Signed(q.Now),roman??medium,Gold,25,.4f,TextAnchor.MiddleLeft,19);
            var previous=l.Previous>0?p.Loans.FirstOrDefault(v=>v.Id==l.Previous):null;
            if(l.Previous>0){
                Caps(new Rect(327,226,274,25),L.T("Contre-offre")+"    "+L.F("B001"),White,10.6f,TextAnchor.MiddleLeft);
                Legend(new Rect(327,252,274,48),CreditUI31.Capital(previous,l),roman??medium,Gold,23,.4f,TextAnchor.MiddleLeft,17);
            }
            string detail=l.Replaces>0?L.F("VBuyout"):L.F("LoanTerms",l.Amount,l.Percent,l.Length,q.Total);
            detail+="\n"+CreditUI31.Pic(l.Amount,l.Length,l.Percent);
            if(l.Driver!=RateDriver.None)detail+="\n"+L.T(CreditReading.Label(l.Driver));
            if(previous!=null)detail+="\n"+L.F("LoanTerms",previous.Amount,previous.Percent,previous.Length,previous.Projected());
            Help(new Rect(830,418,20,20),detail,true);
            Help(new Rect(48,253,265,47),Tip16.Card(L.F("VAtOnce"),detail,L.F("A073"),L.F("CreditRisk94")));
            string rates=previous!=null && previous.Percent!=l.Percent?previous.Percent+" → "+l.Percent:l.Percent.ToString();
            Figure(48,L.F("B002"),rates+" %",false);
            var rateBox=new Rect(48,315,252,62);
            if(l.Driver!=RateDriver.None && rateBox.Contains(Event.current.mousePosition))
                NameTip(rateBox,L.T(CreditReading.Label(l.Driver)));
            Figure(322,L.F("B003"),CreditUI31.Duree(previous,l),previous!=null && previous.Length!=l.Length);
            Figure(597,L.F(owe?"VPayTotal":"VGainTotal"),Units(q.Total),true);
            Help(new Rect(44,315,812,62),Aides128.Prevision(Signed(q.Next),Units(q.Total-l.Amount)));
            Tile(new Rect(46,377,806,1),Color.white,1,thread);
            string hint=war?L.T("Accord impossible tant que le conflit se poursuit."):
                q.Motif139!=null?L.F(q.Motif139):mine && q.Blocked && p.Turn<=q.Last?L.F("VNoCash"):l.Replaces>0?L.F("VBuyout"):L.F("VNext")+"    "+Signed(q.Next);
            Text(47,382,435,32,hint,war || q.Blocked?Gold:Quiet,15);
            Text(47,415,773,26,Prets34.Pic(previous,l),Gold,14,true);
            Text(489,382,361,32,mine?LastTurn(p,q.Last):L.T("En attente"),q.Last==p.Turn?Gold:White,15,false,TextAnchor.MiddleRight);
            if(!mine){
                if(Button(47,453,213,34,L.T("Retirer l’offre")))invoke(Act.RecallLoan);
                return;
            }
            if(Command(47,453,154,34,L.T("Accepter"),!q.Blocked && !war))invoke(Act.AcceptLoan);
            if(Button(215,453,151,34,L.T("Décliner")))invoke(Act.DeclineLoan);
            if(q.CanCounter129 && !war && Button(647,453,203,34,L.T("Contre-offre"))){
                revisionForm.Edit(p,l);confirmKey="";message="";GUI.FocusControl(null);
            }
        }
        void ReviseCredit(Panel p,Loan l,int other){
            var f=revisionForm;
            PaintedStrip107(ContractPicture105.Credit(l,p.Institution),new Rect(20,220,864,60),585);
            Text(42,222,555,56,L.F("LoanTerms",l.Amount,l.Percent,l.Length,l.Projected()),Quiet,14);
            Loan terms;bool valid=LoanFields(42,288,816,out terms,f,l.Replaces>0?l.Amount:0);
            if(l.Replaces>0 && terms.Amount!=l.Amount)valid=false;
            bool covered=l.Creditor!=p.Who || p.Raw>=terms.Amount*1000L;
            string line=!valid?L.T("Capital entre le nombre d’échéances et 1 000 000. Taux de 0 à 12 %. Durée de 2 à 40 tours."):
                !covered?L.F("VNoCash"):L.F("LoanRevised",Units(terms.Projected()));
            Text(43,363,809,46,line,valid && covered?White:Gold,15);
            if(valid)Text(43,409,809,29,CreditUI31.Pic(terms.Amount,terms.Length,terms.Percent),Gold,15,true);
            if(Command(43,452,199,34,L.T("Contre-offre"),valid && covered))
                SubmitOrder(p,new Order{Action=Act.ReviseLoan,Other=other,Id=l.Id,Amount=terms.Amount,Rate=terms.Percent,Periods=terms.Length});
            if(Button(260,452,141,34,L.F("Cancel108"))){f.Cancel();confirmKey="";message="";GUI.FocusControl(null);}
        }
        void PactSeals(Panel p,Pact t){
            var people=t.Voting?t.Voters:t.Members;
            int n=people.Length;
            int step=Math.Min(219,788/Math.Max(n,1)),start=(Width-step*n)/2;
            float size=Math.Min(64,step-12);
            for(int j=0;j<n;j++){
                int id=people[j],cx=start+step*j+step/2;
                bool signed=!t.Voting || t.Yes.Contains(id);
                var emblem=new Rect(cx-size/2,251,size,size);
                if(j>0)Tile(new Rect(cx-step+size/2+6,282,step-size-12,1),signed?Gold:Silk,1,thread);
                if(!Medal(id,emblem))Icon(3,new Rect(cx-20,259,40,40),signed?Gold:Silk);
                var box=new Rect(cx+size/2-13,249,21,21);
                if(signed){
                    Tile(box,new Color32(35,59,82,255),11);
                    Tile(box,Gold,11,null,1);
                    Icon(6,new Rect(box.x+3,box.y+3,15,15),Gold);
                }else if(id==p.Who)Alert(box.center.x,box.center.y,"!",9);
                var label=new Rect(cx-step/2+3,323,step-6,32);
                Legend(label,NameOf(id),plain??regular,signed?Gold:White,14,.32f,TextAnchor.MiddleCenter,11);
                if(label.Contains(Event.current.mousePosition) || emblem.Contains(Event.current.mousePosition))NameTip(emblem.Contains(Event.current.mousePosition)?emblem:label,NameOf(id)+"\n"+(signed?L.F("H107"):L.T("En attente")));
            }
            Tile(new Rect(47,365,809,1),Color.white,1,thread);
        }
        void Ballot(Panel p,Pact t,bool tableau137){
            var people=t.Voters;int n=people.Length;
            bool asked=t.Asked(p.Who);
            if(!Medal(t.Proposer,new Rect(48,188,34,34)))Icon(3,new Rect(48,188,34,34),Gold);
            string signatures=L.F("VSign")+"    "+(n-Brief.Needed(t))+"/"+n;
            int fin137=tableau137?533:798;
            var nom137=new Rect(98,181,tableau137?245:425,31);
            SiteLine115(nom137,NameOf(t.Proposer),roman??medium??regular,White,18,14);
            PlayerHover(nom137,t.Proposer);
            SingleLine(new Rect(98,212,nom137.width,25),L.T("Ratification"),plain??regular,Quiet,13);
            Legend(new Rect(tableau137?350:533,182,tableau137?183:fin137-533,40),
                signatures,medium??regular,Gold,15,.3f,TextAnchor.MiddleRight,12);
            PactSeals(p,t);
            Text(48,375,392,31,L.F("VUnanimous"),White,15,true);
            Text(451,375,398,31,asked?LastTurn(p,t.Due-1):L.F("Turn",t.Due-1),Gold,15,true,TextAnchor.MiddleRight);
            bool canLeave=!viaDiplomacy && Brief.CanLeave(t,p.Who);
            bool warn=canLeave && t.Members.Length==3 && (confirmKey=="exit-"+t.Id ||
                new Rect(585,456,261,34).Contains(Event.current.mousePosition));
            Text(48,406,750,31,warn?L.T("Votre départ entraînera la dissolution du pacte."):L.F("VProtect"),warn?Rust:Quiet,15);
            Help(new Rect(822,410,19,19),L.T("Une contribution peut prendre la forme d’une aide financière, d’une mission ou d’une entrée en guerre. Un refus défensif entame la confiance."),true);
            if(canLeave && Confirm(p,"exit-"+t.Id,585,456,261,34,L.T("Quitter le pacte"))){
                SubmitOrder(p,new Order{Action=Act.LeavePact,Id=t.Id});return;
            }
            if(!asked)return;
            if(Button(48,456,159,34,L.T("Ratifier"),true,p.Turn<t.Due))
                SubmitOrder(p,new Order{Action=Act.SignPact,Id=t.Id,Other=t.Proposer,Third=t.Applicant});
            if(Button(223,456,150,34,L.T("Refuser")))SubmitOrder(p,new Order{Action=Act.DenyPact,Id=t.Id,Other=t.Proposer,Third=t.Applicant});
        }
        void ReceiptLine(Panel p,int index,int y,bool compare=true){
            var r=p.Receipts[index];int delta=Brief.Movement(p,r);
            SingleLine(new Rect(44,y,86,49),L.F("Turn",r.Turn),regular,Quiet,13);
            Fill(133,y+9,1,31,new Color32(220,227,235,49));
            HistoryName103(p,new Rect(143,y,164,49),r.From,White);
            Legend(new Rect(309,y,25,49),"→",plain??regular,Quiet,15,0);
            string expense=Dispatches.ExpenseTitle(r);
            var destination=new Rect(339,y,165,49);
            if(expense==null)HistoryName103(p,destination,r.To,White);
            else{
                var face=plain??regular;
                string caption=Rows.Fit(expense,162,s=>RunWidth(face,s,12,.3f));
                Legend(destination,caption,face,White,12,.3f,TextAnchor.MiddleLeft,12);
            }
            Fill(511,y+9,1,31,new Color32(220,227,235,49));
            SingleLine(new Rect(523,y,144,49),ReceiptTitle(p,r),regular,Quiet,13);
            Icon(2,new Rect(674,y+15,19,19),Gold);
            Legend(new Rect(702,y,151,49),Signed(delta),plain??regular,delta<0?Gold:White,16,.33f,TextAnchor.MiddleRight,12);
            var box=new Rect(42,y,812,49);
            if(!box.Contains(Event.current.mousePosition) || !String.IsNullOrEmpty(helpText))return;
            string hint=L.T("Trésor")+"    "+Stock(Brief.Before(p,r).Value)+"   →   "+Stock(Brief.After(p,r).Value);
            if(expense!=null)hint=expense+"\n"+hint;
            if(compare && index+1<p.Receipts.Length){
                long? gap=Brief.Between(p,r,p.Receipts[index+1]);
                if(gap.HasValue && gap.Value!=0)hint+="\n"+L.F("VGap",Change(gap.Value));
            }
            Help(box,hint);
        }
    }
}
