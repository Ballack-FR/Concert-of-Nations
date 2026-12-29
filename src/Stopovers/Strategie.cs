using Concert;

namespace ConcertStopovers.Natif {
    internal static class Strategie122 {
        static bool Allies(Council c,int a,int b){
            return c.W.Friends(a,b) && c.W.Friends(b,a) ||
                c.S.Pacts.Exists(p=>p.Contains(a) && p.Contains(b));
        }

        static bool FrontIncompatible(Council c,int pays,int partenaire,int tiers,bool guerre){
            // Une guerre signalée sans initiateur fiable interdit même l’accueil de courtoisie.
            if(!guerre)return c.W.Relation[pays,tiers]==7 || c.W.Relation[tiers,pays]==7;
            return c.W.Fronts[pays,tiers].First==pays || Allies(c,partenaire,tiers);
        }

        // Avis consultatif uniquement. La liaison vérifie les droits, les pistes et les pilotes.
        // Le choix des candidats et le délai entre deux offres appartiennent à la boucle du tour.
        internal static int Interet(Council c,int visiteur,int hote,bool avisHote){
            if(c==null || !c.W.AtPeace(visiteur,hote) || !Allies(c,visiteur,hote) ||
                c.Sanction(visiteur,hote)>0)return 0;
            var w=c.W;
            int moi=avisHote?hote:visiteur,autre=avisHote?visiteur:hote;
            // Gov() crée parfois un nouveau mandat. Une évaluation ne doit rien enregistrer.
            var mandat=c.S.Cabinets?[moi];
            if(w.Countries[moi].Revolution || mandat?.Interim==true || mandat?.Crisis==true ||
                (!avisHote && w.Air?.ShortFuel[moi]==true))return 0;

            bool menace=false,partenaireMenace=false,commun=false;
            for(int tiers=0;tiers<w.Count;tiers++){
                if(tiers==autre || !w.Met(moi,tiers))continue;
                bool ici=c.ConfirmedWar(moi,tiers),ailleurs=c.ConfirmedWar(autre,tiers);
                // Refuser une offensive connue ou un conflit contre un autre allié.
                if(FrontIncompatible(c,moi,autre,tiers,ici) ||
                   FrontIncompatible(c,autre,moi,tiers,ailleurs))return 0;
                menace|=ici;
                partenaireMenace|=ailleurs;
                commun|=ici && ailleurs;
            }

            int confiance=c.Trust(moi,autre);
            var doctrine=mandat?.Policy;
            if(!menace && doctrine==Doctrine.Neutrality)return 0;
            if(!menace && !partenaireMenace){
                // Un hôte peut consentir à une visite de courtoisie entre alliés éprouvés.
                // Aucun visiteur autonome ne sollicite le créneau en temps calme.
                return avisHote && confiance>=20 && c.Trust(autre,moi)>=20?1:0;
            }
            // La présence ne procure aucune puissance de combat. Le score classe les
            // engagements défensifs et privilégie un même agresseur sur les deux fronts.
            int score=(menace?12:0)+(partenaireMenace?8:0)+(commun?8:0);
            if(doctrine==Doctrine.Solidarity || doctrine==Doctrine.Coalition ||
                doctrine==Doctrine.Loyalty)score+=3;
            return score+confiance;
        }

        internal static int Duree(int score)=>score<=0?0:score<12?4:8;

        // Zéro signifie refus. Seul l’hôte peut proposer une autre durée.
        internal static int Reponse(int score,int tours,bool avisHote){
            if(score<=0 || tours<2 || tours>30)return 0;
            if(avisHote)return tours>6?6:tours;
            return tours<=6 || tours<=Duree(score)?tours:0;
        }

        internal static bool Retrait(Council c,int visiteur,int hote,bool avisHote){
            return Interet(c,visiteur,hote,avisHote)<=0;
        }
    }
}
