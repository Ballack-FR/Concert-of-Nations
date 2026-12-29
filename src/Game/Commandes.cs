using System.Linq;
using ConcertStopovers.Natif;
namespace Concert {
    public sealed partial class Plugin {
        // -2 : aucune demande de vue, -1 : carte, autres valeurs : audience bilatérale.
        volatile int lecteur122=-2;
        bool LectureEscaleDemandee122()=>open && (projet29 && panel?.Projets29Lus!=true || lecteur122>=-1 &&
            Rules109.Enabled(Modules109.Airports) && panel?.Escale122?.Cible!=lecteur122);
        VueEscale122 VueEscale(Panel p){
            int cible=viaDiplomacy?visit.Target:-1;
            lecteur122=cible;
            var vue=p.Carte122??p.Escale122;
            if(vue==null || vue.Cible!=cible)return null;
            if(vue.Offre!=null && !FicheEscale122.Visible(p,vue,cible))
                return new VueEscale122{Cible=cible};
            return vue;
        }
        bool CommanderEscale(Panel p,Demande offre,Choix decision){
            var vue=decision==Choix.Proposer?VueEscale(p):p.Escales122.FirstOrDefault(x=>x.Numero==escale122.Ouvert)??(p.Carte122==null?p.Escale122:null);
            if(vue==null || offre==null || !Rules109.Enabled(Modules109.Airports))return false;
            return QueueDecision(p,new Order{Action=Act.Escale122,Generation=p.Generation,Turn=p.Turn,
                Revision=p.Revision,Who=p.Who,Other=FicheEscale122.Autre(offre,p.Who),Id=vue.Numero,
                Escale122=offre.Copie(),Geste122=decision});
        }
        string DestinationEscale122(Panel p,int id){
            var v=p.Escales122.FirstOrDefault(x=>x.Numero==id);
            if(v==null)return "";
            var d=v.Offre;
            return TerrainEscale122(p,v,d.Visiteur,d.Origine)+" → "+TerrainEscale122(p,v,d.Hote,d.Accueil);
        }
        string AideEscale122(Panel p,int id){
            var v=p.Escales122.FirstOrDefault(x=>x.Numero==id);
            if(v==null)return "";
            return EscaleTexte122.Titre+"    "+DestinationEscale122(p,id)+"\n"+
                EscaleTexte122.Etat(v,p.Who)+"    "+L.F("RelRates",v.Offre.Fin-v.Offre.Debut+1)+"\n"+LastTurn(p,v.Offre.Fin-1);
        }
    }
}
