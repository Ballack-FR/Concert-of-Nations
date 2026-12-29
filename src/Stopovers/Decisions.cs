using System;
using Concert;
using System.Collections.Generic;
using System.Linq;
using ConcertStopovers.Natif;
using Etape122=ConcertStopovers.Natif.Phase;

namespace Concert {
    sealed partial class Panel {
        internal VueEscale122 Escale122,Carte122;
        internal VueEscale122[] Escales122=Array.Empty<VueEscale122>();
    }
    sealed partial class Order {
        internal Demande Escale122;
        internal Choix Geste122;
    }
    // Instantané de présentation. Aucun objet du moteur ne traverse les deux fils.
    internal sealed class VueEscale122 {
        internal readonly Dictionary<int,string> Noms=new Dictionary<int,string>();
        internal Demande[] Trajets=Array.Empty<Demande>();
        internal Demande Offre;
        internal Etape122 Phase;
        internal bool ContreOffre;
        internal int Repondant=>ContreOffre?Offre.Visiteur:Offre.Hote;
        internal bool Refusee,Signable,AttentePiste,Compatible=true;
        internal int Numero,Cible;
        internal string Lieu(int site)=>Noms.TryGetValue(site,out var nom)?nom:"";
    }
    public sealed partial class Plugin {
        internal bool TraiterEscale122(Council c,Order cmd,int session,int courant){
            var d=cmd?.Escale122;
            if(d==null || cmd.Action!=Act.Escale122 || cmd.Generation!=session || cmd.Revision!=courant ||
               cmd.Turn!=c.W.Turn || cmd.Turn!=c.S.Turn || cmd.Who!=c.W.User || !c.W.Active(cmd.Who) ||
               !c.W.Countries[cmd.Who].Human || cmd.Other!=FicheEscale122.Autre(d,cmd.Who) ||
               !c.W.Met(cmd.Who,cmd.Other) || !c.S.Unchanged(c.S.CashSequence) ||
               (cmd.Geste122!=Choix.Proposer && !Liaison.Tous.Any(x=>x.Numero==cmd.Id && x.D.Visiteur==d.Visiteur && x.D.Hote==d.Hote && x.D.Origine==d.Origine && x.D.Accueil==d.Accueil && x.D.Groupe==d.Groupe && x.Phase!=Etape122.Fini)))return false;
            return Liaison.Decider(c,cmd.Who,d,cmd.Geste122);
        }
    }
}

namespace ConcertStopovers.Natif {
    internal static partial class Liaison {
        internal static void Publier(Council c,Panel p,int cible){
            if(p==null || !Rules109.Enabled(Modules109.Airports) || !ReferenceEquals(c.S,registre) ||
               !Session() || c.W.User!=p.Who || p.Turn!=c.W.Turn)return;
            int me=p.Who;
            var vues=new List<VueEscale122>();
            var liste=new VueEscale122{Cible=cible};
            foreach(var accord in Tous){
                var d=accord.D;
                int autre=FicheEscale122.Autre(d,me);
                if(autre<0 || accord.Phase==Phase.Fini && accord.DernierTour!=p.Turn)continue;
                var vue=new VueEscale122{Cible=cible,Offre=d.Copie(),Phase=accord.Phase,Numero=accord.Numero,
                    Refusee=accord.Refusee,ContreOffre=accord.ContreOffre,AttentePiste=accord.AttentePiste,
                    Compatible=Compatibilite122.Autorise(d.Visiteur,d.Hote)};
                vue.Signable=Perimetre125.Escales && vue.Compatible && !Reprise(accord) && vue.Phase==Phase.Offre && me==vue.Repondant &&
                    p.Turn<d.Fin && Negociable34(c,d) && LecturePistes.Lire(d,out var e) && accord.Signable(e);
                vues.Add(vue);
            }
            // Les dépêches restent accessibles même quand une ambassade différente est ouverte.
            p.Escales122=vues.OrderByDescending(x=>x.Signable).ThenBy(x=>x.Phase==Phase.Fini).ThenByDescending(x=>x.Numero).ToArray();
            p.Carte122=liste;
            p.Escale122=p.Escales122.FirstOrDefault(x=>FicheEscale122.Visible(p,x,cible))??liste;
            if(!Perimetre125.Escales || cible< -1 || c.W.Rules.Peaceful || !LecturePistes.Inventaire(me,out var departs) || departs==null)return;
            p.Escadrille35=EscadrilleLocale35(departs);
            if(!departs.Any(s=>s.Groupe!=0))return;
            p.Trajet39=Motif39.Partenaire;var routes=new List<Demande>();
            bool examine=false,valide=false;
            foreach(var lien in p.Links){
                int h=lien.Empire;
                if((cible>=0 && h!=cible) || !c.W.AtPeace(me,h))continue;
                examine=true;
                if(!Compatibilite122.Autorise(me,h))continue;
                valide=true;
                if(Negociable34(c,new Demande{Partie=c.S.Game,Visiteur=me,Hote=h}))
                    routes.AddRange(Lignes(c,me,h,liste.Noms,departs,p).Where(Libre));
            }
            liste.Compatible=!examine || valide;
            liste.Trajets=routes.ToArray();
            if(routes.Count>0)p.Escadrille35=true;
            foreach(var vue in vues.Where(x=>FicheEscale122.Visible(p,x,cible))){
                foreach(var nom in liste.Noms)vue.Noms[nom.Key]=nom.Value;
            }
        }
    }
}
