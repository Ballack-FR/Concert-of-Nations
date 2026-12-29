using System;
using System.Linq;
using UnityEngine;
using ConcertStopovers.Natif;
using Etape122=ConcertStopovers.Natif.Phase;
using Mot=Concert.EscaleTexte122;

namespace Concert {
    public sealed partial class Plugin {
        FicheEscale122 escale122;

        void OuvrirEscale122(Panel p){
            int premier=portFirst;
            var origine=return117;
            ChangeSheet();
            return117=origine;
            portFirst=premier;
            airPlanning=true;
            escale122=new FicheEscale122(p){Premier=premier};
        }
        bool BandeAir122(Rect bande,int art,string cle,bool actif,string titre,string note,string aide,bool informatif=false){
            if(actif && Tap(bande,cle,false))return true;
            if(Event.current.type!=EventType.Repaint)return false;
            PaintedStrip107(art,bande,0);
            bool survol=bande.Contains(Event.current.mousePosition);
            if(survol && !actif)Help(bande,aide);
            if(survol && actif){
                Tile(bande,PressedHere(bande,cle)?new Color32(16,33,52,80):new Color32(109,138,169,48),0);
                Tile(bande,Brass,0,null,1);
                Help(bande,aide);
            }
            float y=bande.y+bande.height/2;
            SiteLine115(new Rect(45,y-34,486,36),titre,roman??medium??regular,actif && survol?Gold:actif || informatif?White:Quiet,21,15);
            SiteLine115(new Rect(45,y+2,530,32),note,plain??regular,actif || informatif?Gold:Rust,15,12);
            if(actif){
                var fleche=new Rect(820,y-17,34,34);
                Tile(fleche,new Color32(23,43,65,215),17);
                Legend(fleche,"›",plain??regular,survol?White:Gold,25,0);
            }
            Rule((int)(bande.y+bande.height)-1,20,864);
            return false;
        }
        void BandeauEscale122(string note){
            PaintedStrip107(18,new Rect(20,174,864,81),0);
            SiteLine115(new Rect(45,178,415,36),Mot.Titre,roman??medium??regular,White,21,16);
            SiteLine115(new Rect(45,213,415,34),note,plain??regular,Gold,15,13);
            Cue(828,204,Civil126.Arret);
            Rule(254,20,864);
        }
        string TerrainEscale122(Panel p,VueEscale122 vue,int pays,int terrain){
            string Lieu(int site){
                string nom=vue.Lieu(site);
                return String.IsNullOrWhiteSpace(nom)?Place108(p,pays,site):nom;
            }
            string lieu=Lieu(terrain);
            var vols=vue.Trajets.Concat(p.Escales122.Select(x=>x.Offre)).ToArray();
            if(vols.Length<2)return lieu;
            var uniques=new System.Collections.Generic.SortedSet<int>();
            foreach(var vol in vols){
                if(vol==null || (pays!=vol.Hote && pays!=vol.Visiteur))continue;
                int site=pays==vol.Hote?vol.Accueil:vol.Origine;
                if(Lieu(site)==lieu)uniques.Add(site);
            }
            // Rang local des homonymes, jamais l’indice de la carte.
            if(uniques.Count>1){
                int rang=0;
                foreach(int site in uniques){rang++;if(terrain==site)return lieu+"  ·  "+rang;}
            }
            return lieu;
        }
        void BureauEscale122(Panel p,int cible){
            if(Back108(suivi126?Civil126.Suivi:Destination117(p))){ReturnAirport117(p);return;}
            var fiche=escale122;
            var courant=p.Escales122.FirstOrDefault(x=>x.Numero==fiche.Ouvert &&
                x.Phase!=Etape122.Fini && FicheEscale122.Visible(p,x,cible));
            if(!fiche.Actuelle(p) || courant==null){ReturnAirport117(p);return;}
            var d=courant.Offre;
            int autre=FicheEscale122.Autre(d,p.Who);
            if(autre<0 || cible>=0 && autre!=cible || !LiveContact(p,autre)){
                BandeauEscale122(L.F("F030"));return;
            }
            if(!Bilateral(p,autre))return;
            BandeauEscale122(Mot.Etat(courant,p.Who));
            ConditionsEscale122(p,courant,d,cible);
        }
        void EnvoyerEscale122(Panel p,Demande offre,Choix geste){
            if(offre==null || !DecisionAllowed(p) || !CommanderEscale(p,offre.Copie(),geste)){
                ReviewAgain();
                return;
            }
            gesture.Cancel();
            GUI.FocusControl(null);
        }
        void ConditionsEscale122(Panel p,VueEscale122 vue,Demande d,int cible){
            TwinName(d.Visiteur,45,264,376,Mot.Depart);
            TwinName(d.Hote,466,264,387,Mot.Accueil);
            SiteLine115(new Rect(45,313,376,36),TerrainEscale122(p,vue,d.Visiteur,d.Origine),plain??regular,White,17,13);
            Text(427,313,31,36,"→",Quiet,15);
            SiteLine115(new Rect(466,313,387,36),TerrainEscale122(p,vue,d.Hote,d.Accueil),plain??regular,Gold,17,13);
            Rule(350);
            Rule(435);
            if(vue.Phase!=Etape122.Offre && vue.Phase!=Etape122.Fini)Localiser39(p,new Contrat39(vue));
            var gestes=FicheEscale122.Actions(p,vue,cible);
            Help(new Rect(45,357,808,37),Contenu36.Escale(Person(p,d.Visiteur),Person(p,d.Hote),d));
            SiteLine115(new Rect(45,357,376,35),L.F("RelRates",d.Fin-d.Debut+1),plain??regular,White,15,13);
            SiteLine115(new Rect(466,357,387,35),L.F("OilRange",d.Debut,d.Fin),plain??regular,Gold,15,13);
            string note=vue.Phase==Etape122.Offre?Civil126.Arret:Mot.Regle;
            SiteLine115(new Rect(45,394,808,37),note,plain??regular,note==Mot.Regle?Quiet:Gold,14,12);
            if((gestes&Geste122.Refuser)!=0){
                if(Command(652,454,201,37,L.F("A053")))EnvoyerEscale122(p,d,Choix.Rappeler);
            }else if(gestes==Geste122.Annuler && Command(549,454,304,37,L.F("B018"))){
                EnvoyerEscale122(p,d,Choix.Rappeler);
            }else if(gestes==Geste122.Rappeler && Confirm(p,"escale/"+d.Groupe+"/"+d.Accueil+"/"+d.Debut,549,454,304,37,Mot.Rappel)){
                EnvoyerEscale122(p,d,Choix.Rappeler);
            }
        }
    }
}
