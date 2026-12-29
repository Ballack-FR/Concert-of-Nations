namespace ConcertStopovers.Natif {
    // Carte d’identité du seul vol autorisé. Les deux cases sont distinctes des GUID de districts.
    public sealed class Demande {
        public string Partie;
        public int Visiteur,Hote,Origine,Accueil,Debut,Fin;
        public ulong Groupe;
        internal Demande Copie() => (Demande)MemberwiseClone();
    }
    internal sealed class EtatPistes {
        public int Tour,Position,ProprietaireOrigine,ProprietaireAccueil,EmpireGroupe;
        public ulong Origine,Accueil,Groupe,LienGroupe,OccupantOrigine,OccupantAccueil;
        public ulong[] Unites;
        public bool Mobile,MouvementEpuise,Libre,Portee,Visible,ServiceOrigine,ServiceAccueil;
        internal bool? TerreOrigine36,TerreAccueil36;
        internal bool DepartLibre36=>TerreOrigine36==true && ServiceOrigine;
    }
}
