using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        bool airPlanning;
        int projectId,airShare,airCounter;
        AirportDraft airDraft;
        void PickedAirPlot(AirPlot plot){airDraft?.Pick(plot);}
        string AirTerms(int guest)=>L.F("AirRules116",Person(drawing,guest));
        string AirPayer(Panel p,int guest){
            var project=Array.Find(p.AirProjects,x=>x.Id==projectId && x.Guest==guest);
            return project==null?L.F("AirBuilder116")+"    "+Person(p,guest):AirSplitLine(project.Cost,project.HostPercent);
        }
        static string AirSplitLine(int cost,int percent){
            int host=AirProject.Share(cost,percent);
            return L.F("AirBuilder116")+"    "+Units(cost-host)+"    "+L.F("OilHost")+"    "+Units(host);
        }
        static string AirExtras(AirContribution supply){
            // Stock rounds to whole units. A quote must retain all three decimals.
            string value=supply.Population>0?L.F("AirPop16",Units(supply.Population)):"";
            if(supply.InfluenceRaw>0)value+=(value==""?"":"    ")+
                L.F("AirInf16",(supply.InfluenceRaw/1000m).ToString("0.###",L.Culture));
            if(supply.Strategic)value+=(value==""?"":"    ")+L.F("AirStrat16");
            return value;
        }
        static string AirCostsHint(int cost,AirContribution supply){
            var extra=AirExtras(supply);
            return L.F("AirCost16",Units(cost))+(extra==""?"":"\n"+extra);
        }
        string AirProjectLocation(Panel p,AirProject a){
            if(a.Pending(p.Turn) && !AirOfferVisible(p,a))return L.F("AirInvalid16");
            string city=AirCity(p,a.Host,a.City,a.Center);
            return String.IsNullOrEmpty(city)?Place108(p,a.Host,a.Tile):city;
        }
        string AirProjectHint(Panel p,AirProject a){
            string lieu=AirProjectLocation(p,a);
            string raison=!AirOfferVisible(p,a)?L.F("AirInvalid16"):Civil129.Motif(a.Obstacle129);
            if(raison==null && a.Respondent==p.Who && !AirportList.CanPayRent(p,p.Who==a.Guest?a.GuestCost:a.HostCost))
                raison=L.F("H010");
            return Civil128.Devis(Person(p,a.Guest),Person(p,a.Host),lieu,
                new AirTerms116(a.Cost,a.HostPercent,a.Duration),AirExtras(a.Supply),p.Turn,
                a.Opened+2,Person(p,a.Respondent),titre:a.Countered?L.F("A054"):null,motif:raison);
        }
        // Use two lines only when a long name would collide with the cost or the action.
        bool LongAirRow115(int partner,string place,int y,int right,float citySize,string kind=""){
            var font=plain??regular;
            string name=NameOf(partner);
            if(RunWidth(font,name,13.2f,.32f)<=165 && RunWidth(font,place,citySize,.32f)<=right-297)return false;
            bool medal=Medal(partner,new Rect(47,y+9,32,32));
            int x=medal?90:47;
            SiteLine115(new Rect(x,y,right-x,26),place,font,Gold,16,12);
            var bottom=new Rect(x,y+26,right-x,24);
            SiteLine115(bottom,kind==""?name:name+"    "+kind,font,White,13,11.5f);
            if(kind=="" || String.IsNullOrEmpty(helpText))PlayerHover(bottom,partner);
            return true;
        }
        bool ProjectRow(Panel p,AirProject a,int y,int index){
            var row=new Rect(40,y,822,51);
            if(Tap(row,"air-project#"+a.Id)){
                AirSheet117();projectId=a.Id;return true;
            }
            if(Event.current.type!=EventType.Repaint)return false;
            bool hover=row.Contains(Event.current.mousePosition),reply=a.Pending(p.Turn) && a.Respondent==p.Who;
            if(hover)Tile(row,new Color32(109,138,169,74),4);
            if(index>0)Rule(y-2);
            string place=AirProjectLocation(p,a);string title=L.F(a.Countered?"A054":"AirProject16");
            {
                RolesProjet40(p,a,y);
                SiteLine115(new Rect(294,y,232,26),title,plain??regular,Gold,15,12);
                SiteLine115(new Rect(294,y+26,232,23),place,regular,Quiet,12,11);
            }
            if(reply)Alert(545,y+25,"!",7);
            SiteLine115(new Rect(566,y,242,25),reply?LastTurn(p,a.Opened+2):a.Signed>=0?
                L.F("AirWorks16"):L.F("H145",a.Opened+2),plain??regular,White,14,12);
            SiteLine115(new Rect(566,y+25,242,24),L.F("AirCost16",Units(a.Cost)),regular,Quiet,13,11);
            Text(822,y,28,51,"›",Gold,21);
            if(hover && String.IsNullOrEmpty(helpText))Help(row,AirProjectHint(p,a));
            return false;
        }
        void PlanAirport(Panel p,int target){
            if(Back108(airDraft==null?Civil39:L.F("AirTown108"))){
                if(airDraft==null)ReturnAirport117(p);
                else{draft117=null;airDraft=null;airShare=0;portLength="6";gesture.Cancel();}
                GUI.FocusControl(null);return;
            }
            var plots=new AirChoices(p,target,a=>AirShown(p,a),airDraft?.Selected);
            if(airDraft!=null){
                if(RecuChantier133(p,plots))return;
                var choice=plots.Current(airDraft.Selected);
                if(choice==null){EmptyCommerce(7,L.F("AirInvalid16"),L.F("AirNone16"));return;}
                if(!Bilateral(p,choice.Host))return;
                AirDraftCard(p,plots,choice);return;
            }
            var lignes=Inventaire133(p,target,plots.Cities);
            var board=new AirBoard108(lignes.Length);
            string motif=plots.Cities.Length>0?null:Civil128.Motif(p,target,AccesAir35.Civil(p,target,x=>AirShown(p,x)));
            BandeAir122(new Rect(20,174,864,board.BannerHeight),3,"air-town",false,L.F("AirTown108"),
                motif??Civil128.Sites133,Civil128.Financement(target<0?null:Person(p,target),motif,L.F("AirTown108")),informatif:true);
            if(board.Visible==0)return;
            cityFirst117=ScrollRows(cityFirst117,lignes.Length,board.Visible,new Rect(35,board.Top,840,board.Height));
            for(int i=0;i<board.Visible && i+cityFirst117<lignes.Length;i++){
                if(LigneVille139d(p,lignes[i+cityFirst117],plots,board.Row(i),i))return;
            }
        }
        void AirHeading(Panel p,int host,string city,int guest,AirTerms116 terms,AirContribution supply,string aide){
            PaintedStrip107(3,new Rect(20,174,864,72),74);
            RuleVerticale134(287,185,49);
            void Party(int x,int who,string role,int percent,int amount){
                int inset=MedalLeader132(who,new Rect(x,179,36,36))?46:0;
                var name=new Rect(x+inset,176,234-inset,25);
                SiteLine115(name,NameOf(who),roman??medium??regular,White,18,13);
                PlayerHover(name,who);
                var label=new Rect(x+inset,201,234-inset,20);
                SiteLine115(label,L.F(role),plain??regular,Gold,14,12);
                if(terms.Cost<=0)return;
                Legend(new Rect(x,221,49,22),percent+" %",plain??regular,White,14,.3f,TextAnchor.MiddleLeft,12);
                Icon(2,new Rect(x+54,224,16,16),Gold);
                SiteLine115(new Rect(x+76,221,158,22),Units(amount),plain??regular,Gold,15,11);
                Help(label,aide);
                Help(new Rect(x,221,234,22),aide);
            }
            Party(42,guest,"AirBuilder116",100-terms.HostPercent,terms.GuestCost);
            Party(298,host,"OilHost",terms.HostPercent,terms.HostCost);
            Cue(828,250,aide);
            Rule(245,20,864);
            var cityBox=new Rect(45,247,374,25);
            SiteLine115(cityBox,city,plain??regular,White,17,13);
            Help(cityBox,aide);
            if(terms.Cost>0){
                Icon(2,new Rect(436,249,20,20),Gold);
                var total=new Rect(465,247,350,25);
                SiteLine115(total,L.F("AirCost16",Units(terms.Cost)),plain??regular,White,16,12);
                Help(total,aide);
                string extras=AirExtras(supply);
                if(extras!=""){
                    var line=new Rect(45,272,808,22);
                    SiteLine115(line,L.F("AirBuilder116")+"    "+extras,plain??regular,Gold,14,11);
                    Help(line,aide);
                }
            }
        }
        void AirDate(Panel p,AirTerms116 terms,string aide,PortDeal deal=null){
            int last=deal!=null?deal.Until-1:terms.Last(p.Turn);
            if(last<0)return;
            var line=new Rect(45,294,808,24);
            SiteLine115(line,L.F(deal!=null?"AirEnd16":"AirDate116",last),plain??regular,Gold,15,12);
            Help(line,aide);
        }
        void AirAverage(Panel p,int host,AirTerms116 terms){
            if(Event.current.type!=EventType.Repaint)return;
            int part=p.Who==host?terms.HostCost:terms.GuestCost;
            decimal? average=Stake94.Average(part,terms.Duration);
            if(!average.HasValue)return;
            var area=new Rect(43,406,810,27);
            SiteLine115(new Rect(45,406,618,27),L.F("VQuota")+"    "+L.F("AirAverage94"),plain??regular,Quiet,14,11);
            Legend(new Rect(666,406,181,27),Stake94.AverageText(average.Value),plain??regular,Gold,15,.3f,TextAnchor.MiddleRight,12);
            if(area.Contains(Event.current.mousePosition))Help(area,Stake94.AirHint(part,terms.Duration));
        }
        AirTerms116 AirEdit(int cost){
            SiteLine115(new Rect(45,366,254,36),Civil128.Duree,plain??regular,Quiet,15,12);
            portLength=FieldText(306,366,100,portLength,2);
            int.TryParse(portLength,out int n);
            var label=new Rect(435,366,239,36);
            SiteLine115(label,L.F("AirShare116"),plain??regular,Quiet,15,12);
            if(Command(678,366,43,35,"−",airShare>0)){airShare-=10;GUI.FocusControl(null);}
            if(Command(810,366,43,35,"+",airShare<90)){airShare+=10;GUI.FocusControl(null);}
            Legend(new Rect(722,366,87,35),airShare+" %",plain??regular,Gold,17,.3f,TextAnchor.MiddleCenter,12);
            Help(new Rect(435,366,418,36),Tip16.Card(L.F("AirShare116"),AirSplitLine(cost,airShare),L.F("TooltipTerms16"),L.F("AirSplit116")));
            var termes36=new AirTerms116(cost,airShare,n);
            int fin=termes36.Last(drawing.Turn);
            Help(new Rect(45,366,361,36),Tip16.Card(L.F("AirTransit16"),null,
                L.F("B026"),fin<0?Tip16.Gold(Civil128.Duree):Tip16.Strong(L.F("RelRates",n)),
                L.F("TooltipEffect16"),fin<0?L.F("AirScope94"):L.F("AirDate116",fin)));
            return termes36;
        }
        void AirDraftCard(Panel p,AirChoices plots,AirPlot choice){
            string city=AirCity(p,choice.Host,choice.City,choice.Center);
            if(String.IsNullOrEmpty(city)){EmptyCommerce(7,L.F("AirInvalid16"),L.F("AirNone16"));return;}
            var terms=AirEdit(choice.Cost);
            var order=airDraft.Offer(p,plots,terms.Duration,terms.HostPercent);
            string motif=order!=null?null:terms.Last(p.Turn)<0?Civil128.Duree:
                !AirProject.Terms(terms.Cost,terms.HostPercent,terms.Duration)?L.F("AirShare116"):L.F("H010");
            string aide=Civil128.Devis(Person(p,choice.Guest),Person(p,choice.Host),city,terms,
                AirExtras(choice.Supply),p.Turn,motif:motif,trajet:Civil128.Trajet(p,choice));
            AirHeading(p,choice.Host,city,choice.Guest,terms,choice.Supply,aide);
            AirDate(p,terms,aide);
            bool carte=SiteCameraAvailable(choice.Host);
            if(!carte)Help(new Rect(45,321,361,35),Tip16.Card(L.F("AirPick16"),null,L.F("I064"),Civil128.Carte));
            if(Command(45,321,361,35,L.F("AirPick16"),carte)){
                GUI.FocusControl(null);BeginAirPick(p,choice);return;
            }
            var suggested=plots.Cities.First(a=>AirportDraft.SameCity(a,choice));
            if(Command(425,321,428,35,L.F("AirSuggest16"),suggested.Tile!=choice.Tile)){
                airDraft.Pick(suggested);GUI.FocusControl(null);return;
            }
            var propriete=new Rect(45,406,808,27);
            SiteLine115(propriete,Civil126.Propriete,plain??regular,White,15,12);
            Help(propriete,Stake94.AirHint(terms.GuestCost,terms.Duration));
            Rule(435);
            string status=motif??(L.F("AirTransit16")+"    "+L.F("RelRates",terms.Duration));
            Help(new Rect(45,452,472,41),aide);
            if(order==null)Help(new Rect(537,454,316,37),aide);
            SiteLine115(new Rect(45,452,472,41),status,plain??regular,order==null?Rust:Quiet,14,11);
            if(Command(537,454,316,37,L.F("C028"),order!=null)){
                if(!SubmitDraft117(p,order) && draft117==null)airDraft.Dossier133=EnvoiImpossible133;
                gesture.Cancel();GUI.FocusControl(null);
            }
        }
        void AirProjectCard(Panel p,AirProject a,PortDeal deal){
            int guest=deal?.Guest??a.Guest;
            int host=deal?.Host??a.Host;
            string city=a==null?Place108(p,host,deal.Tile):AirProjectLocation(p,a);
            bool pending=deal==null && a.Pending(p.Turn);
            bool received=pending && a.Respondent==p.Who;
            bool known=!pending || (AirOfferVisible(p,a) && !String.IsNullOrEmpty(AirCity(p,host,a.City,a.Center)) && a.Supply.Valid);
            string obstacle=pending?Civil129.Motif(a.Obstacle129):null;
            bool negociable=known && obstacle==null;
            bool editing=received && !a.Countered && airCounter==a.Id;
            if(!editing)airCounter=0;
            var terms=editing?AirEdit(a.Cost):new AirTerms116(a?.Cost??0,a?.HostPercent??0,deal?.Duration??a.Duration);
            bool shortFunds=received && !terms.CanPay(p,host);
            string motif=!known?L.F("AirInvalid16"):obstacle!=null?obstacle:terms.Last(p.Turn)<0?Civil128.Duree:
                shortFunds?L.F("H010"):editing && a.Duration==terms.Duration && a.HostPercent==terms.HostPercent?L.F("RelEdit"):null;
            string aide=deal!=null?AideAccord40(p,deal):Civil128.Devis(Person(p,guest),Person(p,host),city,terms,
                AirExtras(a.Supply),p.Turn,a.Opened+2,Person(p,a.Respondent),
                titre:editing || a.Countered?L.F("A054"):null,motif:motif);
            AirHeading(p,host,city,guest,terms,a?.Supply??default,aide);
            AirDate(p,terms,aide,deal);
            AirAverage(p,host,terms);
            Rule(435);
            if(editing){
                var counter=negociable?terms.Reply(p,a,Act.CounterAirport):null;
                string original=L.F("OilHost")+"    "+a.HostPercent+" %    "+Units(a.HostCost)+"    "+L.F("RelRates",a.Duration);
                SiteLine115(new Rect(45,318,808,40),L.F("A054")+"    "+original,plain??regular,White,16,12);
                string status=motif??(counter==null?L.F("RelEdit"):LastTurn(p,a.Opened+2));
                if(counter==null)Help(new Rect(556,454,297,37),aide);
                if(Event.current.type==EventType.Repaint){
                    var zoneEtat139c=new Rect(45,449,337,43);
                    var policeEtat139c=plain??regular;
                    Legend(zoneEtat139c,status,policeEtat139c,counter==null?Rust:Quiet,14,.32f,TextAnchor.MiddleLeft,11);
                    if(RunWidth(policeEtat139c,status,11,.32f)>zoneEtat139c.width-3)Help(zoneEtat139c,status);
                }
                if(Command(395,454,149,37,L.F("Cancel108"))){airCounter=0;GUI.FocusControl(null);return;}
                if(Command(556,454,297,37,L.F("D037"),counter!=null) && SubmitOrder(p,counter)){
                    airCounter=0;GUI.FocusControl(null);
                }
                return;
            }
            string state=deal!=null?AccessClock(p,deal):a.Signed>=0?L.F("AirWorks16"):
                received?LastTurn(p,a.Opened+2):L.F("H145",a.Opened+2);
            string label=received && a.Countered?L.F("A054"):L.F("AirTransit16");
            SiteLine115(new Rect(45,317,372,35),label+"    "+L.F("RelRates",terms.Duration),plain??regular,Gold,16,12);
            SiteLine115(new Rect(425,317,428,35),state,plain??regular,White,16,12);
            Text(45,353,808,51,motif??AirTerms(guest),motif!=null?Rust:Quiet,14);
            Help(new Rect(45,317,808,87),aide);
            if(deal!=null){
                Localiser39(p,new Contrat39(deal),602);
                SiteLine115(new Rect(45,449,535,46),L.F("OilRange",deal.Start,deal.Until-1),plain??regular,Gold,16,12);
                return;
            }
            if(!pending)return;
            bool voir=known && SiteCameraAvailable(a.Partner(p.Who));
            if(!voir)Help(new Rect(45,454,211,37),known?Tip16.Card(L.F("AirView16"),null,L.F("I064"),Civil128.Carte):aide);
            if(received){
                if(Command(45,454,211,37,L.F("AirView16"),voir)){ViewAirOffer(p,a);return;}
                if(!a.Countered && !negociable)Help(new Rect(267,454,205,37),aide);
                if(!a.Countered && Command(267,454,205,37,L.F("A054"),negociable)){
                    airCounter=a.Id;airShare=a.HostPercent;portLength=a.Duration.ToString();GUI.FocusControl(null);return;
                }
                var agree=negociable?terms.Reply(p,a,Act.AcceptAirport):null;
                if(agree==null)Help(new Rect(484,454,177,37),aide);
                if(Command(484,454,177,37,L.T("Accepter"),agree!=null)){SubmitOrder(p,agree);return;}
                var decline=terms.Reply(p,a,Act.RefuseAirport);
                if(Command(673,454,180,37,L.T("Refuser"),decline!=null))SubmitOrder(p,decline);
            }else{
                if(Command(45,454,211,37,L.F("AirView16"),voir)){ViewAirOffer(p,a);return;}
                var pull=terms.Reply(p,a,Act.WithdrawAirport);
                if(Command(549,454,304,37,L.T("Retirer l’offre"),pull!=null))SubmitOrder(p,pull);
            }
        }
    }
}
