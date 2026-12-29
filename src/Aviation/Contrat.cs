using System.Linq;
using Etape122=ConcertStopovers.Natif.Phase;

namespace Concert {
    // Une destination garde le type du dossier, son identité et les deux rôles.
    sealed class Contrat39 {
        internal readonly int Hote,Visiteur,Case;
        readonly int id,projet;
        readonly bool piste,demande;
        internal Contrat39(AirSite site,int moi){
            Hote=site.Host;Visiteur=moi;Case=site.Tile;cle=site.Key;piste=true;
        }
        readonly ulong cle;
        internal readonly bool Escale,Chantier;
        internal static bool Transit(PortDeal a)=>a.Project>0;
        internal static int Civils(AirportList liste)=>liste.Deals.Length+liste.Projects.Length;
        internal Contrat39(PortDeal a){
            Hote=a.Host;Visiteur=a.Guest;Case=a.Tile;id=a.Id;cle=a.Key;projet=a.Project;demande=a.Start<0;
        }
        internal Contrat39(AirProject a){
            Hote=a.Host;Visiteur=a.Guest;Case=a.Tile;id=a.Id;cle=a.Key;Chantier=true;
        }
        internal Contrat39(VueEscale122 v){
            var d=v.Offre;
            Hote=d.Hote;Visiteur=d.Visiteur;Case=d.Accueil;id=v.Numero;cle=d.Groupe;Escale=true;
        }
        internal int Autre(int moi)=>moi==Visiteur?Hote:moi==Hote?Visiteur:-1;
        internal bool Actuel(Panel p){
            if(p==null || Autre(p.Who)<0 || Hote==Visiteur || Case<0 || cle==0)return false;
            if(piste)return p.Who==Visiteur && p.AirRead && p.HasHome && p.Airfields.Any(f=>
                f.Host==Hote && f.Tile==Case && f.Key==cle && f.Ready);
            if(id<=0)return false;
            if(Escale)return p.Escales122.Any(v=>v.Numero==id && v.Phase!=Etape122.Fini && v.Phase!=Etape122.Offre &&
                v.Offre?.Hote==Hote && v.Offre.Visiteur==Visiteur && v.Offre.Accueil==Case && v.Offre.Groupe==cle);
            if(Chantier)return p.Projets29.Any(a=>a.Id==id && a.Host==Hote && a.Guest==Visiteur && a.Tile==Case &&
                a.Signed>=0 && a.Signed<=p.Turn && a.End<0 && a.Key==cle);
            return p.AccessDeals.Any(a=>a.Id==id && a.Host==Hote && a.Guest==Visiteur && a.Tile==Case && a.Key==cle &&
                (a.Start<0)==demande && a.Start<=p.Turn && a.Current(p.Turn) && a.Project==projet);
        }
    }
    sealed partial class AirPick {
        internal readonly Contrat39 Contrat;
        internal AirPick(Panel p,Contrat39 cible,Permit siege,int section,int page,int selection,bool audience,long debut)
            :this(p,siege,section,page,selection,audience,debut){
            Contrat=cible;Inspecting=true;Partner=cible.Autre(p.Who);
            Site=new AirPlot{Host=cible.Hote,Guest=cible.Visiteur,Tile=cible.Case};
        }
    }
}
