using System;
using System.Collections.Generic;
using System.Linq;
using Concert;
using Newtonsoft.Json;

namespace Concert {
    sealed partial class Records {
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
        internal int[] Initiatives122;
        [JsonProperty(DefaultValueHandling=DefaultValueHandling.Ignore)]
        internal int NumeroEscale122;
    }
}

namespace ConcertStopovers.Natif {
    internal static partial class Liaison {
        static int consultation=-1;
        static IEnumerable<Demande> Lignes(Council c,int visiteur,int hote,Dictionary<int,string> noms,Site122[] departs=null,Panel bilan=null){
            if(!c.W.AtPeace(visiteur,hote) || c.W.Turn>int.MaxValue-30 ||
               departs==null && !LecturePistes.Inventaire(visiteur,out departs) ||
               !departs.Any(s=>s.Groupe!=0))yield break;
            if(!LecturePistes.Inventaire(hote,out var arrivees)){Pistes39.Retenir(bilan,Motif39.Controle);yield break;}
            var visibles=arrivees.Where(x=>x.Groupe==0 && LecturePistes.Visible(visiteur,x.Case)).ToArray();
            if(visibles.Length==0)Pistes39.Retenir(bilan,Motif39.Visible);
            foreach(var a in departs){
                if(a.Groupe==0)continue;
                foreach(var b in visibles){
                    var offre=new Demande{Partie=c.S.Game,Visiteur=visiteur,Hote=hote,Debut=c.W.Turn,
                        Fin=c.W.Turn+3,Groupe=a.Groupe,Origine=a.Case,Accueil=b.Case};
                    if(!Libre(offre)){
                        if(a.Nationale35==true)Pistes39.Retenir(bilan,Motif39.Reserve);
                        continue;
                    }
                    if(!LecturePistes.Lire(offre,out var e) || e.Origine!=a.Piste || e.Accueil!=b.Piste ||
                       Dossier.Proposer(offre,visiteur,e,true)==null){
                        if(bilan!=null && a.Nationale35==true)Pistes39.Retenir(bilan,Pistes39.Refus(e));
                        continue;
                    }
                    if(noms!=null){noms[a.Case]=a.Nom;noms[b.Case]=b.Nom;}
                    yield return offre;
                }
            }
        }
        // La stratégie ne reçoit aucun droit d'ordre natif. Elle présente la même demande
        // explicite que le bureau et chaque réponse passe par la même validation.
        static bool Automate(Council c,int acteur,Demande offre,Choix choix)=>
            c.W.Active(acteur) && !c.W.Countries[acteur].Human && acteur!=c.W.User &&
            Decider(c,acteur,offre,choix);

        internal static void Piloter(Council c){
            if(!Session() || !ReferenceEquals(registre,c.S) || c.S.Cash.Frozen ||
               !Rules109.Enabled(Modules109.Airports))return;
            var w=c.W;
            foreach(var dossier in Tous.ToArray()){
                if(Reprise(dossier) || dossier.Phase==Phase.Fini)continue;
                var d=dossier.D;
                int a=d.Visiteur,b=d.Hote;
                if(Perimetre125.Escales && dossier.Phase==Phase.Offre){
                    int siege=dossier.Repondant;
                    if(!w.Active(siege) || w.Countries[siege].Human || siege==w.User)continue;
                    bool hote=siege==b;
                    int score=Strategie122.Interet(c,a,b,hote);
                    int tours=d.Fin-d.Debut+1;
                    int accord=Strategie122.Reponse(score,tours,hote);
                    if(accord==tours && Automate(c,siege,d,Choix.Accepter))continue;
                    if(accord>0 && accord!=tours){
                        var contre=d.Copie();contre.Fin=d.Debut+(accord-1);
                        if(Automate(c,siege,contre,Choix.Contrer))continue;
                    }
                    Automate(c,siege,d,Choix.Rappeler);
                }else if(dossier.Phase==Phase.Stationne && w.Turn>d.Debut){
                    if(!w.Countries[a].Human && Strategie122.Retrait(c,a,b,false))Automate(c,a,d,Choix.Rappeler);
                    else if(!w.Countries[b].Human && Strategie122.Retrait(c,a,b,true))Automate(c,b,d,Choix.Rappeler);
                }
            }
            if(!Perimetre125.Escales || consultation==w.Turn || !w.MilitaryInitiatives)return;
            consultation=w.Turn;
            int[] repos=c.S.Initiatives122;
            // Après rechargement, le repos enregistre déjà l’initiative de ce tour.
            if(repos!=null && repos.Any(fin=>fin==(long)w.Turn+8))return;
            bool Disponible(int i)=>w.Active(i) && (repos==null || repos.Length==w.Count && repos[i]<=w.Turn);
            int Rang(int i)=>(i+w.Count-w.Turn%w.Count)%w.Count;
            var priorites=from a in Enumerable.Range(0,w.Count)
                          where Disponible(a) && !w.Countries[a].Human && a!=w.User
                          from b in Enumerable.Range(0,w.Count)
                          where Disponible(b) && w.AtPeace(a,b)
                          let score=Strategie122.Interet(c,a,b,false)
                          where score>0
                          orderby score descending, Rang(a), Rang(b)
                          select new{a,b,score};
            foreach(var paire in priorites){
                int a=paire.a,b=paire.b;
                if(!Negociable34(c,new Demande{Partie=c.S.Game,Visiteur=a,Hote=b}))continue;
                var offre=Lignes(c,a,b,null).FirstOrDefault(Libre);
                if(offre==null)continue;
                offre.Fin=offre.Debut+Strategie122.Duree(paire.score)-1;
                if(!Automate(c,a,offre,Choix.Proposer))continue;
                if(repos==null)c.S.Initiatives122=repos=new int[w.Count];
                repos[a]=repos[b]=w.Turn+8;
                return;
            }
        }
    }
}
