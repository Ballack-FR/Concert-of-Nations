using System;
using System.Linq;
using UnityEngine;
using MotProjet=Concert.ProjetTexte29;

namespace Concert {
    public sealed partial class Plugin {
        volatile bool projet29;
        
        AirProject choixProjet29;

        void OuvrirProjet29(Panel p,int index=-1){
            int premier=portFirst;
            var origine=return117;
            ChangeSheet();return117=origine;portFirst=premier;
            airPlanning=true;
            choixProjet29=index>=0 && index<p.Projets29.Length?p.Projets29[index].Copy():null;
            projet29=true;
        }
        string VilleProjet29(Panel p,AirProject a){
            if(!InspectableAirTile(p,a.Host,a.City,a.Center,a.Tile))return L.F("AirInvalid16");
            string ville=AirCity(p,a.Host,a.City,a.Center);
            return String.IsNullOrEmpty(ville)?Place108(p,a.Host,a.Tile):ville;
        }
        void BureauProjet29(Panel p,int cible){
            var choix=choixProjet29;
            if(choix==null || Back108(suivi126?Civil126.Suivi:Destination117(p))){ReturnAirport117(p);return;}
            if(choix!=null){
                int autre=choix.Partner(p.Who);
                if((cible>=0 && autre!=cible) || !LiveContact(p,autre) ||
                    (choix.Guest!=p.Who && choix.Host!=p.Who)){ReturnAirport117(p);return;}
                if(!Bilateral(p,autre))return;
                var a=p.Projets29.FirstOrDefault(v=>v.Id==choix.Id && v.Host==choix.Host &&
                    v.Guest==choix.Guest && v.Tile==choix.Tile && v.City==choix.City && v.Center==choix.Center &&
                    v.Supply.Same(choix.Supply) && v.Cost==choix.Cost && v.HostPercent==choix.HostPercent);
                if(a==null){ReturnAirport117(p);return;}
                FicheProjet29(p,a);
                return;
            }
        }
        void FicheProjet29(Panel p,AirProject a){
            PaintedStrip107(19,new Rect(20,174,864,75),0);
            SiteLine115(new Rect(45,177,550,34),MotProjet.Titre,roman??medium??regular,White,20,14);
            SiteLine115(new Rect(45,211,530,32),MotProjet.Note,plain??regular,Gold,15,12);
            Cue(828,204,Civil126.Arret);
            TwinName(a.Guest,45,250,375,L.F("AirBuilder116")+"    "+Units(a.GuestCost));
            TwinName(a.Host,466,250,387,L.F("OilHost")+"    "+Units(a.HostCost));
            SiteLine115(new Rect(45,298,376,34),VilleProjet29(p,a),plain??regular,White,16,12);
            SiteLine115(new Rect(466,298,387,34),L.F("AirCost16",Units(a.Cost)),plain??regular,Gold,16,12);
            string extras=AirExtras(a.Supply);
            var devis36=Contenu36.Devis(Person(p,a.Guest),Person(p,a.Host),a.Cost,a.HostPercent,extras,true);
            Help(new Rect(45,298,808,64),devis36);
            Help(new Rect(435,368,418,35),devis36);
            if(extras!="")SiteLine115(new Rect(45,332,808,30),L.F("AirBuilder116")+"    ·    "+extras,plain??regular,Gold,14,11);
            SiteLine115(new Rect(435,368,239,35),L.F("AirShare116"),plain??regular,Quiet,15,12);
            Legend(new Rect(722,368,87,35),a.HostPercent+" %",plain??regular,Gold,17,.3f,TextAnchor.MiddleCenter,12);
            string etat=a.Signed>=0 && a.End<0?MotProjet.Livre:a.End>=0?p.MotifMilitaire34(a.Partner(p.Who))??L.F("AirClosed16"):LastTurn(p,a.Opened+2);
            SiteLine115(new Rect(45,368,376,35),etat,plain??regular,White,15,12);
            Rule(435);
            if(!a.Pending(p.Turn)){if(a.Signed>=0 && a.End<0)Localiser39(p,new Contrat39(a));return;}
            SiteLine115(new Rect(45,442,470,54),Civil126.Arret,plain??regular,Rust,14,11);
            void Envoyer(ChoixProjet29 choix){
                var o=new Order{Action=Act.Projet29,ProjetChoix29=choix,Id=a.Id,Who=p.Who,Other=a.Partner(p.Who),
                    Generation=p.Generation,Turn=p.Turn,Revision=p.Revision,ExpectedTile=a.Tile,AirKey=a.City,
                    CentreProjet29=a.Center,Amount=a.Cost,HostPercent=a.HostPercent,Supply=a.Supply};
                if(!DecisionAllowed(p) || !QueueDecision(p,o)){ReviewAgain();return;}
                choixProjet29=null;gesture.Cancel();GUI.FocusControl(null);
            }
            if(a.Host==p.Who){
                if(Command(652,454,201,37,L.F("A053")))Envoyer(ChoixProjet29.Refuser);
            }else if(Command(549,454,304,37,L.F("B018")))Envoyer(ChoixProjet29.Retirer);
        }
    }
}
