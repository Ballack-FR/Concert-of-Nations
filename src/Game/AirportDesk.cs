using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        ulong portSite;
        int portId,portFirst,portLoan,cityFirst117;
        void AirSheet117(){
            int first=portFirst;bool garder=registreCivil39,garderHistorique=historique134;
            ChangeSheet();portFirst=first;registreCivil39=garder;historique134=garderHistorique;GUI.FocusControl(null);
        }
        void ReturnAirport117(Panel p){
            if(retourVilles139d){
                int rang=cityFirst117;
                AirSheet117();airPlanning=true;cityFirst117=rang;return;
            }
            if(return117!=null)ReturnDecision117(p);
            else if(suivi126){AirSheet117();suivi126=true;}
            else AirSheet117();
        }
        string portRent="0",portLength="6";
        void ResetPort(){
            retourVilles139d=false;archiveId134=premiereArchive134=0;historique134=suivi126=registreCivil39=false;CancelAirPick();airPlanning=false;projet29=false;escale122=null;airDraft=null;projectId=airShare=airCounter=0;
            portSite=0;portId=portFirst=cityFirst117=portLoan=0;portRent="0";portLength="6";
        }
        static string AccessClock(Panel p,PortDeal a){
            if(a.Start<0)return a.Host==p.Who?LastTurn(p,a.Until-1):L.F("H145",a.Until-1);
            if(!a.Available)return L.F("H047");
            return a.Until-p.Turn==1?L.F("OilLast"):L.F("OilRemain",a.Until-p.Turn);
        }
        static string PortTariff(PortDeal a)=>a.Project>0?L.F("AirTransit16"):
            a.Credit>0?L.F("H049",a.Credit):L.F("Rent15")+"   "+Units(a.Rent);
        static Order PortAnswer(PortDeal a,int who,Act action)=>new Order{Action=action,Other=a.Partner(who),
            Id=a.Id,AirKey=a.Key,ExpectedTile=a.Tile};
        readonly HashSet<int> airTraceTargets=new HashSet<int>();
        int airTraceGeneration,airTraceTurn,airTraceSeat;
        void TraceAirList(Panel p,int target){
            if(Event.current.type!=EventType.Repaint || p!=panel || permit==null || !permit.Shows(p))return;
            if(airTraceGeneration!=p.Generation || airTraceTurn!=p.Turn || airTraceSeat!=p.Who){
                airTraceGeneration=p.Generation;airTraceTurn=p.Turn;airTraceSeat=p.Who;
                airTraceTargets.Clear();
            }
            if(!airTraceTargets.Add(target))return;
            int proposed=0,shown=0;
            foreach(var plot in p.AirPlots){
                if(target>=0 && plot.Host!=target)continue;
                proposed++;
                if(AirShown(p,plot))shown++;
            }
            Logger.LogInfo("CONCERT PISTES • tour "+p.Turn+" • "+(target<0?"carte":"audience")+
                " • cases simulation "+proposed+" • cases affichables "+shown);
        }
        void PortsDesk(Panel p){
            int target=viaDiplomacy?visit.Target:-1;
            if(historique134){BureauArchives134(p,target);return;}
            if(suivi126 && !airPlanning){AnciensBureau126(p,target);return;}
            if(airPlanning){if(projet29)BureauProjet29(p,target);else if(escale122!=null)BureauEscale122(p,target);else PlanAirport(p,target);return;}
            var ports=new AirportList(p,target);
            if(reading!=null){
                var letter=reading.Resolve(p,false);
                if(letter==null || !letter.IsAirport){ReturnAirport117(p);return;}
                if(letter.IsProject)projectId=letter.Id;else portId=letter.Id;
            }
            if(projectId>0){
                var ferme=Array.Find(ports.Clotures133,d=>d.Id==projectId);
                if(ferme!=null){
                    if(Back108(retourVilles139d?L.F("AirTown108"):Destination117(p))){ReturnAirport117(p);return;}
                    int partenaire=ferme.Partner(p.Who);
                    if(!ArchiveLisible139i(p,partenaire)){ReturnAirport117(p);return;}
                    if(p.Archived103(partenaire) || Bilateral(p,partenaire))ArchiveCivile133(p,ferme);
                    return;
                }
                var project=ports.Projects.FirstOrDefault(x=>x.Id==projectId);
                if(project==null){ReturnAirport117(p);return;}
                if(Back108(airCounter==project.Id?L.F("AirProject16"):retourVilles139d?L.F("AirTown108"):registreCivil39?Civil39:Destination117(p))){
                    if(airCounter==project.Id){airCounter=0;gesture.Cancel();GUI.FocusControl(null);}
                    else ReturnAirport117(p);
                    return;
                }
                if(Bilateral(p,project.Partner(p.Who)))AirProjectCard(p,project,null);
                return;
            }
            var deal=portId>0?ports.Deals.FirstOrDefault(x=>x.Id==portId):null;
            var site=portSite!=0?ports.Sites.FirstOrDefault(x=>x.Key==portSite && x.Host==hote126 && x.Tile==case126):null;
            if(deal==null && site==null){
                if(portId!=0 || portSite!=0){ReturnAirport117(p);return;}
                var deals=ports.Deals;
                var sites=ports.Sites;
                var projects=ports.Projects;
                int count=registreCivil39?sites.Length:Contrat39.Civils(ports);
                var board=new AirBoard108(count);
                var bande=new Rect(20,174,864,board.BannerHeight);
                string hote=target<0?null:Person(p,target);
                if(registreCivil39){
                    string motif=Civil128.Pause139d(p,target)??Civil128.MotifLocation(p,target,count);
                    BandeAir122(bande,3,"air-rent",false,Location39,motif??Civil128.Duree,Civil128.Location(hote,motif),informatif:true);
                    if(count==0){Text(45,318,808,95,L.F("PortNeed15"),Quiet,15);return;}
                }else{
                    lecteur122=target;
                    var civil=AccesAir35.Civil(p,target,x=>AirShown(p,x));
                    string motif=Civil128.Motif(p,target,civil);
                    TraceAirList(p,target);
                    bool consulter=civil.Actif || p.AirRead && p.Civil35==true && p.AirSkilled &&
                        p.Links.Any(x=>(target<0 || x.Empire==target) && LiveContact(p,x.Empire));
                    string note=consulter?Civil128.Sites133:motif??civil.Note;
                    if(BandeAir122(bande,3,"air-new39",consulter,EscaleTexte122.Civil,note,Civil128.Financement(hote,motif))){
                        AirSheet117();airPlanning=true;return;
                    }
                    if(count==0){
                        Text(45,318,808,64,Civil126.Vide,White,17);
                        return;
                    }
                }
                portFirst=ScrollRows(portFirst,count,board.Visible,new Rect(35,board.Top,840,board.Height));
                for(int i=0;i<board.Visible && i+portFirst<count;i++){
                    int k=portFirst+i,y=board.Row(i);
                    if(!registreCivil39 && k<projects.Length){
                        if(ProjectRow(p,projects[k],y,i))return;
                        continue;
                    }
                    k-=registreCivil39?0:projects.Length;
                    var a=registreCivil39?null:deals[k];var f=registreCivil39?sites[k]:null;
                    int partner=a==null?f.Host:a.Partner(p.Who),tile=a==null?f.Tile:a.Tile;
                    var row=new Rect(40,y,822,51);
                    if(Tap(row,"air#"+(a==null?f.Key.ToString():"c"+a.Id))){
                        AirSheet117();
                        if(a!=null)portId=a.Id;else{portSite=f.Key;hote126=f.Host;case126=f.Tile;}
                        return;
                    }
                    if(Event.current.type!=EventType.Repaint)continue;
                    bool hover=row.Contains(Event.current.mousePosition);
                    if(hover)Tile(row,new Color32(109,138,169,74),4);
                    if(i>0)Rule(y-2);
                    string territory=Place108(p,a?.Host??f.Host,tile);
                    if(a!=null)LigneCivile39(p,a,territory,y);
                    else if(!LongAirRow115(partner,territory,y,537,15)){
                        RegisterName(new Rect(47,y,222,51),partner,White);
                        SingleLine(new Rect(294,y,243,51),territory,plain??regular,Gold,15);
                    }
                    if(a!=null && a.Host==p.Who && a.Start<0)Alert(545,y+25,"!",7);
                    if(a==null)SiteLine115(new Rect(566,y,242,51),L.F("VFree"),plain??regular,White,14,12);
                    Text(822,y,28,51,"›",Gold,21);
                    if(hover && String.IsNullOrEmpty(helpText))Help(row,a==null?Civil128.Location(Person(p,partner),null,territory):AideAccord40(p,a));
                }
                return;
            }
            if(Back108(retourVilles139d?L.F("AirTown108"):registreCivil39?Location39:Destination117(p))){ReturnAirport117(p);return;}
            int other=deal==null?site.Host:deal.Partner(p.Who);
            if(!Bilateral(p,other))return;
            if(deal!=null && deal.Project>0){
                AirProjectCard(p,Livre40(p,deal),deal);
                return;
            }
            int location=deal==null?site.Tile:deal.Tile;
            string place=Place108(p,deal?.Host??site.Host,location);
            PaintedStrip107(3,new Rect(20,174,864,74),74);
            TwinName(other,44,187,382,place,congres133:true);
            string aide=deal==null?Civil128.Location(Person(p,other),null,place):AideAccord40(p,deal);
            if(deal!=null)Cue(828,280,aide);
            Rule(248);
            if(deal!=null){
                var a=deal;
                string status=Location39+"   "+AccessClock(p,a);
                Localiser39(p,new Contrat39(a));
                SingleLine(new Rect(45,268,440,48),status,roman??medium??regular,Gold,19);
                Text(495,267,318,47,a.Start<0?L.F("RelRates",a.Duration):L.F("OilRange",a.Start,a.Until-1),White,15,true,TextAnchor.MiddleRight);
                Icon(2,new Rect(47,339,23,23),Gold);
                SingleLine(new Rect(82,328,750,44),PortTariff(a)+"      "+(a.Credit==0?
                    L.F("Cap15",Units((long)a.Rent*a.Duration)):L.F("OnLoan15")),plain??regular,White,15);
                SiteLine115(new Rect(45,383,798,35),(a.Rent>0?Payeur40:L.F("RelPower"))+"  "+Person(p,a.Guest)+
                    "      "+L.F("OilHost")+"  "+Person(p,a.Host),plain??regular,Quiet,15,12);
                Help(new Rect(45,267,806,151),aide);
                Rule(446);
                if(a.Start<0 && a.Host==p.Who)Help(new Rect(443,454,194,37),aide);
                else Help(new Rect(549,454,304,37),aide);
                string motif=Civil129.Motif(a.Obstacle129);
                if(motif!=null)SiteLine115(new Rect(45,418,808,25),motif,plain??regular,Rust,14,11);
                if(a.Start<0 && a.Host==p.Who){
                    if(Command(443,454,194,37,L.T("Accepter"),motif==null))SubmitOrder(p,PortAnswer(a,p.Who,Act.SignPort));
                    if(Command(652,454,201,37,L.T("Refuser")))SubmitOrder(p,PortAnswer(a,p.Who,Act.RefusePort));
                }else if(a.Start<0?Command(549,454,304,37,L.T("Retirer l’offre")):
                    Confirm(p,"port-"+a.Id,549,454,304,37,L.T("Résilier la convention"))){
                    if(SubmitOrder(p,PortAnswer(a,p.Who,Act.EndPort)))ReturnAirport117(p);
                }
                return;
            }
            var loans=p.Loans.Where(l=>l.Debtor==other && l.Creditor==p.Who && p.PortLoans.Contains(l.Id)).ToArray();
            // A paid-off loan must never turn a stale draft into a free offer.
            if(portLoan!=0 && !loans.Any(l=>l.Id==portLoan)){ReturnAirport117(p);GUI.FocusControl(null);return;}
            Text(44,263,266,31,Civil128.Duree,Quiet,14);
            Text(334,263,272,31,L.F("Rent15"),Quiet,14);
            portLength=FieldText(44,301,245,portLength,2);
            if(portLoan==0)portRent=FieldText(334,301,236,portRent,6);
            else Text(334,301,233,34,"0",Quiet,16);
            Icon(2,new Rect(583,307,21,21),Gold);
            if(loans.Length>0){
                string tag=portLoan==0?L.F("OnLoan15"):L.F("H049",portLoan);
                if(Command(618,300,234,35,tag)){
                    int next=Array.FindIndex(loans,l=>l.Id==portLoan)+1;
                    portLoan=next>=loans.Length?0:loans[next].Id;GUI.FocusControl(null);return;
                }
                Help(new Rect(618,300,234,35),Tip16.Card(tag,null,L.F("TooltipEffect16"),L.F("PortLoan15")));
            }
            int rent=0,n;
            bool rentValid=portLoan>0 || int.TryParse(portRent,out rent) && rent>=0 && rent<=100000;
            bool terms=int.TryParse(portLength,out n) && n>=2 && n<=30 && rentValid;
            var cible=new Contrat39(site,p.Who);
            bool visible=Visible39(p,cible);
            bool valid=terms && visible && AirportList.CanPayRent(p,rent);
            string raison=!visible?L.F("AirInvalid16"):!terms?n<2 || n>30?Civil128.Duree:Civil128.PlageLoyer:
                !valid?L.F("H010")+(p.Pledged>0?"   "+L.F("Committed",Units(p.Pledged)):""):null;
            string cost=portLoan>0?L.F("OnLoan15")+"    "+L.F("H049",portLoan):L.F("Cap15",Units((long)rent*n));
            string sens=Civil128.Role(portLoan,rent);
            SiteLine115(new Rect(44,343,808,29),sens+"  "+L.T("Vous")+"      "+L.F("OilHost")+"  "+Person(p,other),plain??regular,White,15,12);
            SingleLine(new Rect(44,374,782,45),raison??cost,plain??regular,valid?Gold:Rust,15);
            string location36=Civil128.Bail(Person(p,p.Who),Person(p,other),place,rent,n,portLoan,blocage:raison,saisieValide:terms);
            Cue(829,380,location36);
            Help(new Rect(44,263,564,73),location36);
            Help(new Rect(44,343,782,76),location36);
            Localiser39(p,cible);
            Help(new Rect(549,454,304,37),location36);
            Rule(435);
            if(Command(549,454,304,37,L.F("C028"),valid)){
                var offer=new Order{Action=Act.RequestPort,Other=site.Host,ExpectedTile=location,AirKey=site.Key,RelatedLoan=portLoan,
                    Amount=rent,Periods=n};
                SubmitDraft117(p,offer);
            }
        }
    }
}
