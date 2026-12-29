using UnityEngine;
using Lib=Concert.LibelleVolet32;

namespace Concert {
    public sealed partial class Plugin {
        int choixIncident33;
        internal void OuvrirIncident33(int id){
            pactMode=3;choixIncident33=id;
        }
        bool Volet32(Panel p,int cible){
            var fiche=FicheVolet32.Lire(p,cible,choixIncident33);
            if(fiche==null)return false;
            if(!Bilateral(p,cible))return true;
            PaintedStrip107(fiche.Incident==null?20:21,new Rect(20,114,864,58));
            Icon(19,new Rect(41,131,27,27),Gold);
            SingleLine(new Rect(80,124,284,40),fiche.Incident==null?Lib.Titre:Lib.Dossier34,roman??medium??regular,White,17);
            People(370,122,258,43,Mark(cible),White,16,true);
            var incident=fiche.Incident;
            bool actifs=(incident==null || fiche.Historique) && fiche.Actifs.Length>0;
            bool archives=!fiche.Historique && fiche.Archives.Length>0;
            int largeur=818-(incident!=null?176:0)-(actifs?210:0)-(archives?210:0);
            Tile(new Rect(40,181,largeur,48),new Color32(115,142,171,47),3);
            Text(51,182,largeur-22,46,incident==null?Lib.Etat(fiche.Dernier):Lib.Etat33(incident),Gold,15,true);
            if(actifs && Button(48+largeur,181,202,48,Lib.Actifs34(fiche.Actifs.Length,fiche.Decisions),fiche.Decisions>0))
                return Naviguer34(fiche.Ouvrir);
            if(archives && Button(48+largeur+(actifs?210:0),181,202,48,Lib.Archives34(fiche.Archives.Length)))
                return Naviguer34(fiche.Archives[0].Id);
            if(incident!=null && Button(690,181,168,48,Lib.Mandat33))return Naviguer34(-1);
            if(incident!=null){
                Suites33(p,fiche);
                return true;
            }
            LigneMandat39(234,Mandat39.Mission,Mandat39.Agent,Mandat39.AideMission);
            LigneMandat39(289,Mandat39.MissionUnique,L.F("RelRates",12),Mandat39.AideDuree);
            LigneMandat39(344,Mandat39.Paiement,null,Mandat39.AidePrix);
            Text(43,402,810,33,Mandat39.Risque,Gold,14,true);
            var ordre=fiche.Commande;
            if(ordre==null)Text(43,438,810,68,fiche.Dernier?.Etat==EtatMandat32.Ouvert?Lib.Attente:!p.Manipulation32?Lib.Verrouille32:p.Manque33>0?Lib.Reserve33(p.Manque33):Lib.Indisponible,Quiet,14);
            else if(Button(254,449,396,43,ordre.Action==Act.Annuler32?Lib.Annuler:Lib.Autoriser,true))
                SubmitOrder(p,ordre);
            return true;
        }
        void LigneMandat39(int y,string titre,string valeur,string aide){
            Text(43,y,506,52,titre,White,16);
            if(valeur==null)KindCost(y+10,20);
            else Legend(new Rect(671,y+10,176,32),valeur,plain??regular,White,15,.34f,TextAnchor.MiddleRight,12);
            Help(new Rect(43,y,810,52),aide);
            Help(new Rect(588,y+15,22,22),aide,true);
            Rule(y+53);
        }
        bool Naviguer34(int choix){
            var origine40=return117;
            ChangeSheet();return117=origine40;choixIncident33=choix;GUI.FocusControl(null);return true;
        }
        void Suites33(Panel p,FicheVolet32 fiche){
            var incident=fiche.Incident;
            int rang=System.Array.IndexOf(fiche.Dossiers,incident),avant=rang;
            if(fiche.Dossiers.Length>1)Stepper(680,245,172,fiche.Dossiers.Length,ref rang);
            if(rang!=avant){
                Naviguer34(fiche.Dossiers[rang].Id);return;
            }
            Text(43,237,604,52,L.F("Turn",incident.Ouverture)+"    ·    "+Lib.Contexte33(p.Who==incident.Victime),White,15);
            Rule(294);
            bool decouverte=incident.Etat==EtatIncident33.Decouverte;
            if(!decouverte && incident.Etat!=EtatIncident33.Protestation){
                if(incident.Etat==EtatIncident33.Refuse || incident.Etat==EtatIncident33.Expire){
                    Text(43,302,810,50,Lib.Sanction33,Quiet,15);
                    Text(43,354,810,46,Lib.Fin34(incident,p.Turn),Gold,15,true);
                }
                Text(43,430,810,46,Lib.Archives34(fiche.Archives.Length),Quiet,14,true);
                return;
            }
            Text(43,298,810,46,decouverte?Lib.Demande33:Lib.Reponse33,White,15);
            Text(43,346,810,46,Lib.Risque33,Quiet,15);
            if(fiche.Ecarter==null)return;
            if(fiche.Accepter==null)Text(43,394,810,46,Lib.Blocage33,Gold,15);
            Rule(442);
            if(Button(43,449,396,43,decouverte?Lib.Protester33:Lib.Reparer33,true,fiche.Accepter!=null)){
                choixIncident33=incident.Id;SubmitOrder(p,fiche.Accepter);
            }else if(Button(457,449,396,43,decouverte?Lib.Classer33:Lib.Refuser33)){
                choixIncident33=incident.Id;SubmitOrder(p,fiche.Ecarter);
            }
        }
    }
}
