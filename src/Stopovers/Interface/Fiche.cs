using System;
using System.Linq;
using System.Globalization;
using ConcertStopovers.Natif;
using Etape122=ConcertStopovers.Natif.Phase;

namespace Concert {
    [Flags] enum Geste122 { Aucun=0, Accepter=1, Refuser=2, Annuler=4, Rappeler=8 }

    // Le brouillon appartient au siège qui l'a ouvert. Après reclassement, seule une
    // correspondance des deux pistes et du groupe permet encore de faire une offre.
    sealed class FicheEscale122 {
        readonly int generation,siege;
        internal int Premier,Ouvert;
        internal string Contre="4";
        internal static bool Meme(Demande a,Demande b)=>a!=null && b!=null && a.Partie==b.Partie &&
            a.Visiteur==b.Visiteur && a.Hote==b.Hote && a.Groupe==b.Groupe &&
            a.Origine==b.Origine && a.Accueil==b.Accueil;
        internal Demande Reviser(Panel p,VueEscale122 v,int cible){
            if(!Actuelle(p) || v==null || v.ContreOffre || (Actions(p,v,cible)&Geste122.Accepter)==0 ||
               String.IsNullOrEmpty(Contre) || Contre.Length>2 ||
               !int.TryParse(Contre,NumberStyles.None,CultureInfo.InvariantCulture,out int n) || n<2 || n>30 ||
               v.Offre.Debut>Int32.MaxValue-(n-1))return null;
            var d=v.Offre.Copie();d.Fin=d.Debut+n-1;
            return d.Fin==v.Offre.Fin || d.Fin<=p.Turn?null:d;
        }
        int dernierDossier;
        internal string Duree="4";
        internal Demande Selection {get;private set;}
        internal FicheEscale122(Panel p){generation=p.Generation;siege=p.Who;}
        internal bool Actuelle(Panel p)=>p!=null && p.Generation==generation && p.Who==siege;
        internal void Choisir(Demande d,int numero=0){
            Selection=d?.Copie();dernierDossier=numero;Duree="4";
        }
        // Une réponse immédiate peut clore le nouveau dossier avant la première image de l’offre.
        // Conserver un nouveau brouillon si la même clôture reste affichée pendant ce tour.
        internal bool Remplacee(VueEscale122 vue)=>Selection!=null && vue?.Offre!=null &&
            (vue.Phase!=Etape122.Fini || vue.Numero!=dernierDossier);

        internal static int Autre(Demande d,int who)=>d.Visiteur==who?d.Hote:d.Hote==who?d.Visiteur:-1;
        internal static bool Visible(Panel p,VueEscale122 vue,int cible){
            if(p==null || vue?.Offre==null)return false;
            int autre=Autre(vue.Offre,p.Who);
            return autre>=0 && autre!=p.Who && (cible<0 || cible==autre);
        }
        internal static Geste122 Actions(Panel p,VueEscale122 vue,int cible){
            if(!Visible(p,vue,cible))return Geste122.Aucun;
            switch(vue.Phase){
                case Etape122.Offre:
                    var d=vue.Offre;
                    if(p.Who!=vue.Repondant)return Geste122.Annuler;
                    return vue.Compatible && vue.Signable && p.Turn>=d.Debut && p.Turn<d.Fin?
                        Geste122.Refuser|Geste122.Accepter:Geste122.Refuser;
                case Etape122.Reserve:
                case Etape122.Aller:
                case Etape122.Stationne:
                    return Geste122.Rappeler;
                default:return Geste122.Aucun;
            }
        }
        internal Demande[] Trajets(Panel p,VueEscale122 vue,int cible){
            if(!Actuelle(p) || vue?.Trajets==null || !vue.Compatible ||
                vue.Offre!=null && vue.Phase!=Etape122.Fini)return Array.Empty<Demande>();
            return vue.Trajets.Where(d=>d!=null && d.Visiteur==siege && d.Debut==p.Turn &&
                d.Hote>=0 && d.Hote!=siege && (cible<0 || d.Hote==cible)).ToArray();
        }
        internal Demande Proposition(Panel p,VueEscale122 vue,int cible){
            var choix=Selection;
            if(choix==null || String.IsNullOrEmpty(Duree) || Duree.Length>2 ||
                !int.TryParse(Duree,NumberStyles.None,CultureInfo.InvariantCulture,out int tours) ||
                tours<2 || tours>30 || choix.Debut>Int32.MaxValue-(tours-1))return null;
            var trajet=Trajets(p,vue,cible).FirstOrDefault(d=>d.Partie==choix.Partie &&
                d.Visiteur==choix.Visiteur && d.Hote==choix.Hote && d.Debut==choix.Debut &&
                d.Origine==choix.Origine && d.Accueil==choix.Accueil && d.Groupe==choix.Groupe);
            if(trajet==null)return null;
            var offre=trajet.Copie();
            offre.Fin=offre.Debut+tours-1;
            return offre;
        }
    }
}
