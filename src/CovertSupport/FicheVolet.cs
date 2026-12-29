using System;
using System.Linq;

namespace Concert {
    sealed class FicheVolet32 {
        internal readonly Mandat32 Dernier;
        internal readonly Order Commande;
        internal readonly Incident33[] Actifs,Archives;
        internal readonly bool Historique;
        internal Incident33[] Dossiers=>Historique?Archives:Actifs;
        internal readonly int Decisions;
        internal readonly Incident33 Incident;
        internal readonly int Ouvrir;
        internal readonly Order Accepter,Ecarter;
        static bool Visible(Panel p,int cible)=>VisiblePages109.Tab(8) && EmbassyVisit.Known(p,cible) && p.Clandestin32;
        static bool Decision(Panel p,Incident33 i)=>i.Attend(p.Who) && p.Turn<=i.Limite;
        internal static bool EnAttente(Panel p,int cible)=>Visible(p,cible) &&
            p.Incidents33.Any(i=>i.Autre(p.Who)==cible && Decision(p,i));
        internal static int[] Rubriques(Panel p,int cible){
            if(!VisiblePages109.Tab(8))return Array.Empty<int>();
            bool suivi=Visible(p,cible) && (p.Mandats32.Any(m=>m.Auteur==p.Who && m.Cible==cible && m.Etat==EtatMandat32.Ouvert) ||
                p.Incidents33.Any(i=>i.Autre(p.Who)==cible && i.Resolution<0));
            return suivi?new[]{0,1,3}:new[]{0,1};
        }
        internal static FicheVolet32 Lire(Panel p,int cible,int choix=0)=>Visible(p,cible)?new FicheVolet32(p,cible,choix):null;
        FicheVolet32(Panel p,int cible,int choix){
            // La projection est déjà privée. Ne conserver que le dernier mandat du portrait courant.
            foreach(var m in p.Mandats32)
                if(m.Auteur==p.Who && m.Cible==cible && (Dernier==null || m.Id>Dernier.Id))Dernier=m;
            if(Dernier?.Etat==EtatMandat32.Ouvert){
                // La projection privée conserve le tour de résolution, jamais les identités de la mission.
                if(Dernier.Resolution<0)Commande=new Order{Action=Act.Annuler32,Other=cible,Id=Dernier.Id};
            }
            // 0 choisit l’urgence, -1 maintient le mandat et un identifiant ouvre une dépêche précise.
            var paire=p.Incidents33.Where(i=>(i.Victime==p.Who || i.Parrain==p.Who) && i.Autre(p.Who)==cible);
            Actifs=paire.Where(i=>i.Resolution<0).OrderByDescending(i=>Decision(p,i))
                .ThenByDescending(i=>p.Turn<=i.Limite).ThenBy(i=>i.Limite).ThenBy(i=>i.Id).ToArray();
            Archives=paire.Where(i=>i.Resolution>=0).OrderByDescending(i=>i.Resolution).ThenByDescending(i=>i.Id).ToArray();
            Decisions=Actifs.Count(i=>Decision(p,i));
            var priorite=Actifs.FirstOrDefault();
            Ouvrir=priorite?.Id??-1;
            if(choix<0)return;
            // Une dépêche ou une archive ouverte reste attachée à son identifiant, même si une décision arrive.
            Incident=choix==0?priorite:paire.FirstOrDefault(i=>i.Id==choix)??priorite;
            Historique=Incident!=null && Incident.Resolution>=0;
            if(Incident==null || !Decision(p,Incident))return;
            bool victime=p.Who==Incident.Victime;
            if(victime || (p.Solvable33 && Incident.PaiementPossible))
                Accepter=new Order{Action=victime?Act.Protester33:Act.Reparer33,Other=cible,Id=Incident.Id};
            Ecarter=new Order{Action=victime?Act.Classer33:Act.Refuser33,Other=cible,Id=Incident.Id};
        }
    }
}
