namespace ConcertStopovers.Natif {
    internal static class Permis {
        // Appelé seulement à l'intérieur du contrôle du billet ou de son traitement.
        internal static bool Detour(Dossier d,ulong groupe,int caseIndex,int type,int proprietaire)=>
            d!=null && d.Phase==Phase.Aller && d.Ticket!=0 && !d.Applique && type==2 &&
            d.D.Groupe==groupe && d.D.Accueil==caseIndex && d.D.Hote==proprietaire;
        internal static bool Conflit(Dossier d,ulong groupe,int caseIndex,ulong cible)=>
            d!=null && d.Protege && (d.D.Groupe==groupe || d.D.Groupe==cible || d.Reserve(caseIndex));
    }
}
