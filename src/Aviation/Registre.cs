using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        bool registreCivil39;
        static string Civil39=>Civil126.Titre;
        static string Location39=>Civil128.Louer;
        static string Type39(PortDeal a)=>Contrat39.Transit(a)?L.F("AirTransit16"):Location39;
        static string Payeur40=>Civil126.Payeur;
        void RolesProjet40(Panel p,AirProject a,int y){
            string Nom(int id)=>id==p.Who?L.T("Vous"):Person(p,id);
            SiteLine115(new Rect(47,y,230,25),L.F("AirBuilder116")+"   "+Nom(a.Guest),plain??regular,White,15,12);
            SiteLine115(new Rect(47,y+25,230,24),L.F("OilHost")+"   "+Nom(a.Host),regular,Quiet,14,12);
        }
        AirProject Livre40(Panel p,PortDeal a)=>System.Array.Find(p.AirDelivered,
            v=>v.Id==a.Project && v.Guest==a.Guest && v.Host==a.Host && v.Tile==a.Tile);
        string AideAccord40(Panel p,PortDeal a){
            string hote=Person(p,a.Host),visiteur=Person(p,a.Guest),lieu=Place108(p,a.Host,a.Tile);
            if(a.Project<=0){
                string raison=Civil129.Motif(a.Obstacle129);
                return Civil128.Bail(visiteur,hote,lieu,a.Rent,a.Duration,a.Credit,a,raison);
            }
            var v=Livre40(p,a);
            return Civil128.Devis(visiteur,hote,lieu,new AirTerms116(v?.Cost??0,v?.HostPercent??0,a.Duration),
                AirExtras(v?.Supply??default),p.Turn,accord:a);
        }
        void LigneCivile39(Panel p,PortDeal a,string lieu,int y){
            int autre=a.Partner(p.Who);
            bool badge=Medal(autre,new Rect(47,y+9,33,33));
            int x=badge?90:47;
            var nom=new Rect(x,y,278-x,25);
            SiteLine115(nom,NameOf(autre),plain??regular,White,16,12);
            PlayerHover(nom,autre);
            SiteLine115(new Rect(x,y+25,278-x,24),Civil126.Role(a,p.Who),regular,Quiet,14,11);
            SiteLine115(new Rect(290,y,239,25),Type39(a),plain??regular,Gold,15,12);
            SiteLine115(new Rect(290,y+25,239,24),lieu,regular,White,14,12);
            string prix=Primaire126(p,a);
            SiteLine115(new Rect(566,y,242,25),prix,plain??regular,White,15,12);
            string duree=a.Start<0?L.F("RelRates",a.Duration):L.F("TurnShort",a.Until-1);
            SiteLine115(new Rect(566,y+25,242,24),AccessClock(p,a)+"    "+duree,regular,Quiet,13,11);
        }
        string Primaire126(Panel p,PortDeal a){
            if(a.Project==0)return a.Rent>0?Civil126.Loyer(a,p.Who):PortTariff(a);
            var projet=Livre40(p,a);
            return projet==null?L.F("AirEnd16",a.Until-1):L.F("AirCost16",
                Units(a.Guest==p.Who?projet.GuestCost:projet.HostCost));
        }
        bool Visible39(Panel p,Contrat39 c)=>c.Actuel(p) && LiveContact(p,c.Autre(p.Who)) &&
            VisibleTerritory108(p,c.Hote,c.Case,out _,out _);
        void Localiser39(Panel p,Contrat39 c,int x=45){
            int autre=c.Autre(p.Who);
            bool ok=Visible39(p,c) && SiteCameraAvailable(autre);
            var zone=new Rect(x,454,251,37);
            if(!ok && Event.current.type==EventType.Repaint && zone.Contains(Event.current.mousePosition))
                Help(zone,Tip16.Card(L.F("VLocate"),null,L.F("I064"),!c.Actuel(p)?L.F("TermsChanged16"):!Visible39(p,c)?LibelleGarantie31.Choix(
                    "La piste doit être visible et son propriétaire confirmé.","The runway must be visible and its owner confirmed.",
                    "Die Piste muss sichtbar und ihr Besitzer bestätigt sein.","La pista debe estar visible y su propietario confirmado.",
                    "La pista deve essere visibile e il proprietario confermato.","A pista deve estar visível e o proprietário confirmado.",
                    "Pas musi być widoczny, a właściciel potwierdzony.","Полоса должна быть видна, а владелец подтверждён.",
                    "Pist görünür olmalı ve sahibi doğrulanmalıdır.","활주로가 보이고 소유자가 확인되어야 합니다.",
                    "必须能看到跑道并确认其所有者。","必須能看到跑道並確認其所有者。"):Civil128.Carte));
            if(!Command(x,454,251,37,L.F("VLocate"),ok) || !ok || airPick!=null || leaseLocator!=null ||
                !DecisionAllowed(p) || p!=panel || !Visible39(p,c))return;
            var vue=new AirPick(p,c,permit,tab,page,selected,viaDiplomacy,clock.ElapsedMilliseconds);
            if(!vue.Current(p,null))return;
            airPick=vue;
            gesture.Cancel();listKeys.Clear();confirmKey="";reviewUntil=0;GUI.FocusControl(null);
        }
    }
}
