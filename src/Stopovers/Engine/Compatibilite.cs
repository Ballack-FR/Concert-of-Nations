using System;
using System.Reflection;
using System.Threading;
using Amplitude.Mercury;
using Amplitude.Serialization;

namespace ConcertStopovers.Natif
{
    // Admission de l'aller uniquement. Aucune intervention sur Load ou sur un retour.
    internal static class Compatibilite122
    {
        const int DLC5 = 5, UpdateSquadronAttach = 128;
        const BindingFlags Statique = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        static Type Interne(string nom) => typeof(WorldPosition).Assembly.GetType("Amplitude.Mercury." + nom, true);

        static bool EcritureCourante(Type defense)
        {
            // Même collecte de métadonnées que les auteurs binaire et XML, y compris
            // avant la première sauvegarde. Aucun appel de sérialisation.
            var collecte = typeof(Serializer).GetMethod("CollectRevisions", Statique, null, Type.EmptyTypes, null);
            var table = (Tuple<Type, AbstractRevisionAttribute>[])collecte.Invoke(null, null);
            if (table == null) return false;
            var declaration = (AbstractRevisionAttribute)Attribute.GetCustomAttribute(defense,
                typeof(AbstractRevisionAttribute), false);
            if (string.IsNullOrEmpty(declaration?.Path)) return false;
            bool trouve = false;
            foreach (var ligne in table)
            {
                if (ligne.Item1 != defense) continue;
                var revisions = ligne.Item2?.RevisionArray;
                if (trouve || revisions == null || revisions.Length <= DLC5 || revisions[DLC5] < 1
                    || ligne.Item2.Path != declaration.Path) return false;
                trouve = true;
            }
            return trouve;
        }

        static bool SansMigration(Array empires, int index, Type defense)
        {
            if (index >= empires.Length) return false;
            var empire = empires.GetValue(index);
            if (!Interne("Simulation.MajorEmpire").IsInstanceOfType(empire)) return false;
            var type = Interne("Simulation.Empire");
            if ((int)type.GetField("Index", Instance).GetValue(empire) != index) return false;
            var service = type.GetField("DepartmentOfDefense", Instance).GetValue(empire);
            if (!defense.IsInstanceOfType(service) || !ReferenceEquals(empire,
                Interne("Simulation.Agency").GetField("Empire", Instance).GetValue(service))) return false;
            var champ = defense.GetField("backwardCompatibilityFlags", Instance);
            return champ.FieldType.IsEnum && (Convert.ToInt32(champ.GetValue(service)) & UpdateSquadronAttach) == 0;
        }

        internal static bool Autorise(int visiteur, int hote)
        {
            if (visiteur < 0 || hote < 0 || visiteur == hote) return false;
            try
            {
                var simulation = Interne("Sandbox.Sandbox");
                if ((int)simulation.GetField("ThreadId", Statique).GetValue(null) != Thread.CurrentThread.ManagedThreadId)
                    return false;
                var empires = (Array)simulation.GetField("Empires", Statique).GetValue(null);
                var defense = Interne("Simulation.DepartmentOfDefense");
                return empires != null && SansMigration(empires, visiteur, defense)
                    && SansMigration(empires, hote, defense) && EcritureCourante(defense);
            }
            catch (Exception) { return false; }
        }
    }
}
