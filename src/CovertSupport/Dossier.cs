using System;
using System.Collections.Generic;

namespace Concert {
    internal struct Mission31 {
        internal readonly string Partie;
        internal readonly ulong Action, Agent, Escouade, Cible, Ville;
        internal readonly int Auteur, Victime;
        internal Mission31(string partie, ulong action, ulong agent, ulong escouade, ulong cible, ulong ville, int auteur, int victime) {
            Partie=partie; Action=action; Agent=agent; Escouade=escouade; Cible=cible; Ville=ville;
            Auteur=auteur; Victime=victime;
        }
    }

    // Grade, expérience, seuil et force sont les valeurs brutes FixedPoint.
    internal struct Mesure31 {
        internal readonly ulong Armee, Unite;
        internal readonly int Faction, Grade, Maximum, Experience, Seuil, Force;
        internal readonly bool Libre;
        internal Mesure31(ulong armee, ulong unite, int faction, int grade, int maximum, int experience,
                          int seuil, int force, bool libre) {
            Armee=armee; Unite=unite; Faction=faction; Grade=grade; Maximum=maximum;
            Experience=experience; Seuil=seuil; Force=force; Libre=libre;
        }
    }

    internal enum Etat31 { Intention, Observe, Refuse, EnCours, Gele, Confirme, Regle }

    // Un dossier par action. Ni budget virtuel, ni référence au monde conservée.
    internal sealed class Dossier31 {
        internal const int CoutBrut=20000;
        internal readonly Mission31 Mission;
        readonly int majeurs, reserve;
        internal Etat31 Etat { get; private set; }
        internal ulong Armee { get; private set; }
        internal ulong Unite { get; private set; }
        internal int Faction { get; private set; }
        internal int Crise { get; private set; }
        internal ulong[] Recrues { get; private set; }
        internal int Tour { get; private set; }
        internal int SoldeInitial { get; private set; }
        internal Mesure31 Avant { get; private set; }
        internal Mesure31 Apres { get; private set; }

        Dossier31(Mission31 m, int n, int r) { Mission=m; majeurs=n; reserve=r; }
        internal static Dossier31 Ouvrir(Mission31 m, int n, int solde, int minimum) {
            if(string.IsNullOrWhiteSpace(m.Partie) || m.Action==0 || m.Agent==0 || m.Escouade==0 ||
                m.Cible==0 || m.Ville==0 || n<2 || n>32 || m.Auteur<0 || m.Victime<0 ||
                m.Auteur>=n || m.Victime>=n || m.Auteur==m.Victime || minimum<0 ||
                (long)solde-minimum<CoutBrut) return null;
            return new Dossier31(m,n,minimum);
        }
        internal bool Clore(Mission31 m, int tour, bool succes, bool neuve, ulong ville, int faction,
                            ulong armee, ulong[] unites, int effectif, int observations, int crise=-1) {
            if(Etat!=Etat31.Intention) return false;
            Etat=Etat31.Refuse;
            if(!m.Equals(Mission) || tour<0 || !succes || !neuve || ville!=m.Ville || faction<majeurs ||
                armee==0 || armee==m.Escouade || unites==null || effectif<1 ||
                effectif!=unites.Length || observations!=1) return false;
            ulong premiere=ulong.MaxValue;
            var ids=new HashSet<ulong>();
            foreach(ulong id in unites) {
                if(id==0 || id==m.Agent || !ids.Add(id)) return false;
                if(id<premiere) premiere=id;
            }
            Crise=crise; Recrues=(ulong[])unites.Clone();
            Tour=tour; Faction=faction; Armee=armee; Unite=premiere; Etat=Etat31.Observe;
            return true;
        }

        bool Meme(Mesure31 m) => m.Libre && m.Armee==Armee && m.Unite==Unite && m.Faction==Faction;

        // Toute exception après l'appel natif rend le résultat incertain et interdit une relance.
        internal bool Former(string partie, int tour, Func<int> solde, Func<Mesure31> lire,
                             Action<int> appliquer, Func<bool> autorise) {
            if(Etat!=Etat31.Observe) return false;
            Etat=Etat31.Refuse;
            try {
                if(partie!=Mission.Partie || Tour!=tour || !autorise()) return false;
                Avant=lire();
                if(!Meme(Avant) || Avant.Grade<0 || Avant.Grade%1000!=0 || Avant.Grade/1000>=Avant.Maximum ||
                    Avant.Experience<0 || Avant.Seuil<=Avant.Experience) return false;
                SoldeInitial=solde();
                if((long)SoldeInitial-reserve<CoutBrut || !autorise()) return false;
                Etat=Etat31.EnCours;
                appliquer(Avant.Seuil-Avant.Experience);
                Etat=Etat31.Gele;
                if(!autorise() || solde()!=SoldeInitial) return false;
                Apres=lire();
                if(!Meme(Apres) || Apres.Grade!=Avant.Grade+1000L || Apres.Experience!=0 ||
                    Apres.Maximum!=Avant.Maximum) return false;
                Etat=Etat31.Confirme;
                return true;
            } catch(Exception) {
                if(Etat==Etat31.EnCours) Etat=Etat31.Gele;
                return false;
            }
        }

        // L'appelant fournira le solde relu après paiement sous barrière de sauvegarde.
        internal bool Quittance(int soldeRelu) {
            if(Etat!=Etat31.Confirme) return false;
            Etat=SoldeInitial-soldeRelu*1L==CoutBrut ? Etat31.Regle : Etat31.Gele;
            return Etat==Etat31.Regle;
        }
    }
}
