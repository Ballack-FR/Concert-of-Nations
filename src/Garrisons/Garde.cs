using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Amplitude.Mercury;
using Amplitude.Mercury.Simulation;

namespace ConcertStopovers.Natif
{
    // Aucun avis n'autorise l'envoi. La jonction standard prête l'armée au chef.
    internal enum AvisGarde31 { Incoherent, RefusNatif, MauvaisCamp, PretImpose }
    internal static class Garde31
    {
        const BindingFlags Acces = BindingFlags.Public | BindingFlags.NonPublic |
                                   BindingFlags.Static | BindingFlags.Instance;

        static Type TypeJeu(string nom) =>
            typeof(WorldPosition).Assembly.GetType("Amplitude.Mercury." + nom, true);

        static object Champ(object source, string nom)
        {
            Type type = source as Type ?? source.GetType();
            for (Type t = type; t != null; t = t.BaseType)
            {
                var f = t.GetField(nom, Acces | BindingFlags.DeclaredOnly);
                if (f != null) return f.GetValue(f.IsStatic ? null : source);
            }
            throw new MissingFieldException(type.FullName, nom);
        }

        static object Lire(object source, string nom) =>
            source.GetType().GetProperty(nom, Acces).GetValue(source, null);
        static object Lien(object source, string nom) => Lire(Champ(source, nom), "Entity");
        static ulong Id(object entite) => (SimulationEntityGUID)Champ(entite, "GUID");

        static object Chercher(object registre, ulong id, Type type)
        {
            SimulationEntityGUID cle = id;
            object[] args = { cle, null };
            Type[] signature = { typeof(SimulationEntityGUID), TypeJeu("Simulation.ISimulationEntity").MakeByRefType() };
            var trouver = registre.GetType().GetMethod("TryGetSimulationEntity", Acces, null, signature, null);
            return (bool)trouver.Invoke(registre, args) && type.IsInstanceOfType(args[1])
                && Id(args[1]) == id ? args[1] : null;
        }

        static bool MemeEffectif(object force, ulong[] effectif)
        {
            object unites = Champ(force, "Units");
            if ((int)Lire(unites, "Count") != effectif.Length) return false;
            var attendus = new HashSet<ulong>(effectif);
            if (attendus.Count != effectif.Length || attendus.Contains(0)) return false;
            var item = unites.GetType().GetProperty("Item", new[] { typeof(int) });
            for (int i = 0; i < effectif.Length; i++)
            {
                var unite = item.GetValue(unites, new object[] { i });
                if (unite == null || !ReferenceEquals(Lien(unite, "UnitCollection"), force)
                    || !attendus.Remove(Id(unite))) return false;
            }
            return attendus.Count == 0;
        }

        // Appel ponctuel sur le fil de simulation avec les identités du mandat déjà vérifié.
        // -1 indique que le contrôle natif n'a pas rendu de réponse.
        internal static AvisGarde31 Diagnostiquer(int garant, int hote, int agresseur, ulong ville,
            ulong armee, ulong[] effectif, out int refusNatif)
        {
            refusNatif = -1;
            if (garant < 0 || hote < 0 || agresseur < 0 || garant == hote || garant == agresseur ||
                hote == agresseur || ville == 0 || armee == 0 || ville == armee ||
                effectif == null || effectif.Length == 0) return AvisGarde31.Incoherent;
            try
            {
                var monde = TypeJeu("Sandbox.Sandbox");
                if ((int)Champ(monde, "ThreadId") != Thread.CurrentThread.ManagedThreadId)
                    return AvisGarde31.Incoherent;
                int majeurs = (int)Champ(monde, "NumberOfMajorEmpires");
                if (garant >= majeurs || hote >= majeurs || agresseur >= majeurs)
                    return AvisGarde31.Incoherent;
                object registre = Champ(monde, "SimulationEntityRepository");
                object cite = Chercher(registre, ville, TypeJeu("Simulation.Settlement"));
                Type typeArmee = TypeJeu("Simulation.Army");
                object force = Chercher(registre, armee, typeArmee);
                if (cite == null || force == null || (int)Lire(force, "EmpireIndex") != garant ||
                    (int)Champ(force, "MercenaryIndex") != -1 || (bool)Lire(force, "AtSea") ||
                    (bool)Lire(force, "IsLockedByBattle") || Champ(force, "State").ToString() != "Idle" ||
                    Lien(force, "DependentSquadron") != null || !MemeEffectif(force, effectif))
                    return AvisGarde31.Incoherent;

                var siege = Lien(cite, "Siege");
                if (siege == null || Champ(siege, "SiegeState").ToString() != "Assault" ||
                    !ReferenceEquals(Lien(siege, "BesiegedCity"), cite) ||
                    !ReferenceEquals(Lien(siege, "MainDefender"), Lien(cite, "Empire")) ||
                    (int)Champ(Lien(cite, "Empire"), "Index") != hote ||
                    (int)Champ(Lien(siege, "MainBesieger"), "Index") != agresseur)
                    return AvisGarde31.Incoherent;

                var bataille = Champ(siege, "Battle");
                if (bataille == null || !ReferenceEquals(Champ(bataille, "Siege"), siege) ||
                    (bool)Champ(bataille, "IsFinished") || Champ(bataille, "BattleState").ToString() != "Confirmation" ||
                    (int)Champ(Champ(bataille, "AttackerGroup"), "LeaderEmpireIndex") != agresseur)
                    return AvisGarde31.Incoherent;
                var defense = Champ(bataille, "DefenderGroup");
                if ((int)Champ(defense, "LeaderEmpireIndex") != hote) return AvisGarde31.Incoherent;

                var typeBataille = TypeJeu("Simulation.Battle");
                var examiner = TypeJeu("Simulation.DepartmentOfBattles").GetMethod(
                    "GetBattleReinforcementFailureFlag", Acces, null,
                    new[] { typeBataille, typeArmee, typeof(WorldPosition) }, null);
                refusNatif = Convert.ToInt32(examiner.Invoke(null, new[] { bataille, force, Champ(force, "WorldPosition") }));
                if (refusNatif != 0) return AvisGarde31.RefusNatif;
                var groupe = typeBataille.GetMethod("GetJoinableBattleGroup", Acces, null, new[] { typeof(int) }, null);
                return ReferenceEquals(groupe.Invoke(bataille, new object[] { garant }), defense)
                    ? AvisGarde31.PretImpose : AvisGarde31.MauvaisCamp;
            }
            catch (Exception)
            {
                // Lecture incomplète ou signature inconnue. Aucun ordre de secours.
                refusNatif = -1;
                return AvisGarde31.Incoherent;
            }
        }
    }
}
