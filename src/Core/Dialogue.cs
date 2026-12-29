using System;
using System.Linq;
namespace Concert {
    sealed partial class Order {
        public int Letter=0,ExpectedTile=-1,ExpectedResource=-1,ExpectedQuantity=-1;
    }
    sealed class Draft {
        public readonly string Heading,Body;
        public readonly int Tab;
        readonly string raw;
        readonly object language=L.Identity;
        readonly Intent suggested;
        readonly Order order;
        readonly bool embassy;
        readonly Func<int,string> display;
        readonly Func<string,string> product;
        readonly Func<Panel,int,int,string> place;
        bool sent;
        public bool Ready {get{return order!=null && !sent;}}
        public Draft(string title,string body,int tab=11,string request=null,Order cmd=null,Intent hint=Intent.Unknown,
            bool audience=false,Func<int,string> display=null,Func<string,string> product=null,Func<Panel,int,int,string> place=null){
            Heading=title;Body=body;Tab=tab;raw=request;order=cmd;suggested=hint;
            embassy=audience;this.display=display;this.product=product;this.place=place;
        }
        public bool Current(Panel p,int other,string request){
            return Ready && ReferenceEquals(language,L.Identity) && p!=null && order.Generation==p.Generation && order.Turn==p.Turn && order.Who==p.Who &&
                p.Revision==order.Revision && order.Other==other && request==raw;
        }
        // Repeat the financial and contextual preview. The final authority remains Council.Execute.
        public Order Confirm(Panel p,int other,string request,bool audience=false){
            if(embassy!=audience || !Current(p,other,request))return null;
            var fresh=Dialogue.Read(p,other,request,suggested,product,audience,display,place);
            if(!fresh.Ready || fresh.Heading!=Heading || fresh.Body!=Body || fresh.order.Id!=order.Id ||
               !order.Front139c(fresh.order.ConflictTurn,fresh.order.Aggressor) ||
               fresh.order.Action!=order.Action || fresh.order.Third!=order.Third || fresh.order.ExpectedTile!=order.ExpectedTile ||
               fresh.order.Estimate!=order.Estimate || fresh.order.Amount!=order.Amount ||
               fresh.order.ExpectedResource!=order.ExpectedResource || fresh.order.ExpectedQuantity!=order.ExpectedQuantity)return null;
            sent=true;
            return order;
        }
    }
    static class Dialogue {
        internal static Draft Refuse(string why,int tab=11){return new Draft(L.T("Demande à préciser"),why,tab);}
        internal static bool Available(Intent what,bool audience){
            switch(what){
                case Intent.Give:case Intent.Ask:return Rules109.Enabled(Modules109.Aid);
                case Intent.Loan:case Intent.Borrow:return Rules109.Enabled(Modules109.Credit);
                case Intent.Grace:return Rules109.Enabled(Modules109.Credit|Modules109.Bonds);
                case Intent.Balance:return Rules109.Enabled(Modules109.Aid|Modules109.Credit|Modules109.Bonds);
                case Intent.Mine:return Rules109.Enabled(Modules109.Mines);
                case Intent.Boycott:return Rules109.Enabled(Modules109.Trade);
                case Intent.Pact:return !audience && Rules109.Enabled(Modules109.Support);
                case Intent.Call:case Intent.Funds:case Intent.Lessons:case Intent.Research:
                    return Rules109.Enabled(Modules109.Support);
                default:return true;
            }
        }
        internal static Draft Read(Panel p,int other,string raw,Intent hint=Intent.Unknown,Func<string,string> product=null,bool audience=false,
            Func<int,string> display=null,Func<Panel,int,int,string> place=null){
            if(p==null || p.Revision<0 || p.Who==other)return Refuse(L.T("Sélectionnez un empire déjà rencontré."));
            var link=p.Links.FirstOrDefault(l=>l.Empire==other);
            if(link==null)return Refuse(L.T("Contact indisponible."));
            string s=French.Clean(Audience.Command(p,raw,display));
            var what=French.Classify(s);
            var n=French.Numbers(s);
            if(what==Intent.Unknown || n==null)return Refuse(L.T("Utilisez un seul sujet et des chiffres entiers. Feuilletez les exemples puis adaptez les montants."));
            if(!Available(what,audience))return Refuse(L.F("I064"));
            int me=p.Who;
            bool met=link.Relation>=2 && link.Relation<=7;
            bool war=link.Relation==7;
            if(!met)return Refuse(L.T("Les échanges attendent l’ouverture des relations."));
            switch(what){
                case Intent.Influence:return new Draft(L.T("Rapport de force"),L.F("PowerBalance",link.Influence,link.Resistance,link.Dependent),5);
                case Intent.Doctrine:
                    var g=link.Leadership;
                    return g==null?Refuse(L.T("Mandat inconnu.")):new Draft(L.T(Government.Label(g.Policy)),L.T(Government.Aim(g.Policy))+(g.Interim?" "+L.T("Le gouvernement est provisoire."):g.Crisis && g.Direction!=Government.Aim(g.Policy)?" "+L.Report(g.Direction):""),4);
                case Intent.Balance:
                    int aids=p.Aids.Count(a=>a.Status==Phase.Current && (a.From==me && a.To==other || a.From==other && a.To==me));
                    if(!Available(Intent.Grace,audience))return new Draft(L.F("A008"),L.F("TalkAid115",aids),1);
                    long owed=p.Loans.Where(l=>l.Outstanding && l.Creditor==other && l.Debtor==me).Sum(l=>(long)l.Balance);
                    long due=p.Loans.Where(l=>l.Outstanding && l.Debtor==other && l.Creditor==me).Sum(l=>(long)l.Balance);
                    return new Draft(L.T("Engagements bilatéraux"),Available(Intent.Give,audience)?
                        L.F("TwoDebts",owed,due,aids):L.F("TalkDebt115",owed,due),6);
                case Intent.Reasons:
                    var e=p.Events.FirstOrDefault(v=>v.A==me && v.B==other || v.B==me && v.A==other);
                    return new Draft(L.T("Dernier échange"),e==null?L.T("Aucune décision bilatérale consignée."):L.F("TurnShort",e.Turn)+"    •    "+L.Report(e.Message,product),3);
                case Intent.Welcome:
                    var topics=Audience.Examples(p,other,audience,display).Select(x=>x.Name).Take(7);
                    return new Draft(L.T("Audience"),L.F("F091")+"\n"+String.Join(" · ",topics));
            }
            if(war && what!=Intent.Boycott)return Refuse(L.T("Nos empires sont en guerre. Un accord direct exige la paix."),5);
            var o=new Order{Generation=p.Generation,Turn=p.Turn,Revision=p.Revision,Who=me,Other=other};
            Func<string,string,int,Draft> preview=(title,body,tab)=>new Draft(title,body,tab,raw,o,hint,audience,display,product,place);
            Func<int,bool> solvent=x=>x>=1 && x<=Ledger.Limit && p.Raw>=x*1000L;
            switch(what){
                case Intent.Give:case Intent.Ask:{
                    bool give=what==Intent.Give;
                    if(link.AidSanction129)return Refuse(Demandes129.Sanctions,0);
                    if(give && p.OpposedGift(other))return Refuse(L.F("OpposedSupport115"),0);
                    if(n.Length!=2 || n[0]<1 || n[0]>Ledger.Limit || n[1]<1 || n[1]>30)
                        return Refuse(L.T("Précisez une aide positive sur 1 à 30 tours."),0);
                    if(give && !solvent(n[0]))return Refuse(L.T("Le premier versement dépasse votre trésor."),0);
                    string aide136=p.Aide136(link,give);
                    if(aide136!=null)return Refuse(aide136,1);
                    o.Action=give?Act.Offer:Act.Request;o.Amount=n[0];o.Periods=n[1];o.Exclusive=s.Contains("exclusi");
                    if(o.Exclusive && o.Periods<2)return Refuse(L.T("L’exclusivité exige au moins deux tours."),0);
                    return preview(give?L.T("Offre d’aide"):L.T("Demande d’aide"),L.F(give?"GiveSummary":"AskSummary",n[0],n[1],n[0]*n[1])+" "+(o.Exclusive?L.T("Remplace les autres aides du bénéficiaire."):L.T("Aide cumulable.")),1);
                }
                case Intent.Loan:case Intent.Borrow:{
                    bool give=what==Intent.Loan;
                    if(n.Length!=3 || n[0]<n[2] || n[0]>1000000 || n[1]>12 || n[2]<2 || n[2]>40)
                        return Refuse(L.T("Taux de 0 à 12 % par tour, 2 à 40 échéances. Le capital doit couvrir au moins une unité par échéance."),6);
                    if(give && !solvent(n[0]))return Refuse(L.T("Le capital à verser dépasse votre trésor."),6);
                    string pret136=p.Pret136(other,give);
                    if(pret136!=null)return Refuse(pret136,6);
                    o.Action=give?Act.Lend:Act.Borrow;o.Amount=n[0];o.Rate=n[1];o.Periods=n[2];
                    int total=new Loan{Amount=o.Amount,Percent=o.Rate,Length=o.Periods}.Projected();
                    return preview(give?L.T("Offre de prêt"):L.T("Demande d’emprunt"),L.F(give?"LendSummary":"BorrowSummary",n[0],n[1],n[2],total,total-n[0]),6);
                }
                case Intent.Grace:{
                    if(n.Length!=1 || !p.Loans.Any(l=>l.Id==n[0] && l.Debtor==me && l.Creditor==other && l.Outstanding && l.Program==0 && !l.GraceUsed && l.GraceRequest<0))
                        return Refuse(L.T("Indiquez le numéro d’un prêt bilatéral dont vous êtes débiteur et qui autorise encore un report."),6);
                    o.Action=Act.RequestGrace;o.Id=n[0];
                    return preview(L.T("Demande de report"),L.F("GraceSummary",n[0]),6);
                }
                case Intent.Mine:{
                    if(n.Length!=4 || n[1]>100000 || n[2]<2 || n[2]>60 || n[3]<25 || n[3]>100 || n[3]%25!=0)
                        return Refuse(L.T("Indiquez la tuile, la redevance, 2 à 60 tours puis votre part de 25, 50, 75 ou 100 %."),10);
                    var f=p.Sites.FirstOrDefault(x=>x.Host==other && x.Operator==me && x.Tile==n[0] && (x.Eligible() || x.Reusable()));
                    if(f==null)return Refuse(L.T("Aucun gisement exploitable sur cette tuile chez cet hôte. Vérifiez l’exploration, votre technologie et les droits en cours."),10);
                    if(!solvent(f.Cost+n[1]))return Refuse(L.T("Le chantier et la première redevance dépassent le trésor."),10);
                    o.Action=Act.ProposeMine;o.Id=f.Pool;o.Estimate=f.Cost;o.ExpectedTile=f.Tile;o.ExpectedResource=f.Resource;o.ExpectedQuantity=f.Quantity;
                    o.Amount=n[1];o.Periods=n[2];o.Share=n[3];
                    string host=Audience.Name(p,other,display);
                    if(host.Length==0)return Refuse(L.F("F030"));
                    string region=place?.Invoke(p,other,f.Tile);
                    string title=(product==null?L.T(f.Product):product(f.Product))+
                        (String.IsNullOrEmpty(region) || region==host?"":" · "+region);
                    string terms=f.Built?L.F("OilCarry")+"\n"+L.F("LeaseTerms",0,n[1],n[2],n[3],100-n[3]):
                        L.F("MineSummary",f.Cost,n[1],n[2],n[3],f.Cost+n[1]*n[2]);
                    return preview(title,L.F("MineTo108",host)+"\n"+terms,10);
                }
                case Intent.Pact:case Intent.Call:{
                    string third=n.Length==1?Audience.Name(p,n[0]-1,display):"";
                    if(third.Length==0 || n[0]-1==other)return Refuse(L.T("Il faut un troisième empire déjà rencontré."),8);
                    o.Third=n[0]-1;
                    if(what==Intent.Pact){
                        if(p.Treaties.Any(t=>t.Live || t.Voting) || p.Links.Any(x=>x.Empire==o.Third && x.Relation==7))
                            return Refuse(L.T("Pacte déjà ouvert ou guerre avec un participant."),8);
                        string attente=p.Fondation39(other,o.Third);
                        if(attente.Length>0)return Refuse(attente,8);
                        
                        o.Action=Act.FoundPact;
                        return preview(L.T("Pacte défensif"),L.F("TalkPact115",third)+"\n"+L.F("C008"),8);
                    }
                    var appel=p.Theatres.FirstOrDefault(f=>f.Client==me && f.Target==o.Third && f.Helpers.Contains(other));
                    if(appel==null)return Refuse(L.T("Aucun appel possible à ce partenaire sur ce front."),8);
                    o.Action=Act.InviteWar;o.ConflictTurn=appel.Since;o.Aggressor=appel.First;
                    return preview(L.T("Appel à un allié"),L.F("TalkCall115",third)+"\n"+L.F("C032"),8);
                }
                case Intent.Funds:case Intent.Lessons:case Intent.Research:{
                    if(n.Length!=2 || !solvent(n[0]))return Refuse(L.T("Indiquez un budget disponible puis le numéro de l’adversaire."),8);
                    int enemy=n[1]-1;
                    string target=Audience.Name(p,enemy,display);
                    if(target.Length==0 || enemy==other)return Refuse(L.F("C029"),8);
                    var front=p.Theatres.FirstOrDefault(f=>f.Target==enemy && f.Client==other);
                    if(front==null){
                        if(p.RefusAppui136.TryGetValue((other,enemy),out var blocage))return Refuse(blocage.Refus136,8);
                        var active=p.Appeals.FirstOrDefault(a=>a.Helper==p.Who && a.Client==other &&
                            a.Target==enemy && SupportTabs.CurrentRun(a));
                        if(active!=null)return Refuse(active.Support.Blocked?active.Support.Refus136:L.F("RelNo")+"\n"+L.F("I047",active.Id),8);
                        return Refuse(p.SansMandat136.Contains((other,enemy))?Soutien136.SansMandat:L.F("C029"),8);
                    }
                    if(front.Support.Blocked)return Refuse(front.Support.Refus136,8);
                    if(!front.Indirect)return Refuse(L.F("RelNo"),8);
                    Effort mode=what==Intent.Funds?Effort.Funds:what==Intent.Lessons?Effort.Lessons:Effort.Science;
                    int price=Mission.Price(mode),limit=mode==Effort.Funds?Ledger.Limit:mode==Effort.Science?front.Science:front.Training;
                    if(limit<price && mode!=Effort.Funds)return Refuse(L.F(mode==Effort.Science?"RelNoStudy":"RelNoLesson"),8);
                    limit=Math.Min(limit,Mission.Cap(mode)*price);
                    if(n[0]>limit || n[0]%price!=0)return Refuse(L.F("BudgetLimit",price,limit),8);
                    o.Action=Act.OfferProxy;o.Rate=(int)mode;o.Amount=n[0];o.Third=front.Target;o.ConflictTurn=front.Since;o.Aggressor=front.First;
                    string kind=mode==Effort.Funds?L.T("Financement"):mode==Effort.Science?L.T("Appui scientifique"):L.T("Instructeurs");
                    string summary=L.F(mode==Effort.Funds?"TalkFunds115":mode==Effort.Science?"TalkResearch115":"TalkLessons115",n[0],target);
                    if(mode!=Effort.Funds)summary+="\n"+L.F(mode==Effort.Science?"C019":"C024")+" +"+n[0]/price;
                    return preview(kind,summary+"\n"+Soutien136.Accord,8);
                }
                case Intent.Boycott:{
                    if(n.Length!=1 || n[0]<1 || n[0]>30 || p.Goods.Length==0)return Refuse(L.T("Il faut un accès au commerce et une durée de 1 à 30 tours."),9);
                    int mask=s.Contains("luxe")?1:s.Contains("strategiques")?2:3;
                    if(p.Embargoes.Any(r=>r.Issuer==me && r.Target==other && (r.Mask&mask)!=0 && r.Kind==Measure.Boycott))return Refuse(L.T("Une mesure couvre déjà ces achats."),9);
                    o.Action=Act.Impose;o.Amount=mask;o.Periods=n[0];o.Rate=(int)Measure.Boycott;
                    return preview(L.T("Boycott unilatéral"),L.F("BoycottSummary",(mask==1?L.T("Produits de luxe"):mask==2?L.T("Ressources stratégiques"):L.T("Toutes les ressources")).ToLower(L.Culture),n[0]),9);
                }
                default:return Refuse(L.T("Aucun acte proposé."));
            }
        }
    }
}
