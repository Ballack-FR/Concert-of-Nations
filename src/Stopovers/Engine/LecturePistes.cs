using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;

namespace ConcertStopovers.Natif
{
    internal sealed class Site122
    {
        internal int Case;
        internal ulong Piste, Groupe;
        internal bool? Nationale35;
        internal string Nom;
    }

    // Lecture sur le fil de simulation, avant un vol ou une fois le rattachement terminé.
    // Aucun objet du jeu ne quitte cette classe.
    internal static class LecturePistes
    {
        const BindingFlags Acces = BindingFlags.Public | BindingFlags.NonPublic |
                                   BindingFlags.Static | BindingFlags.Instance;

        static Type Interne(string nom) => typeof(WorldPosition).Assembly.GetType("Amplitude.Mercury." + nom, true);

        // Squadron, District, Sandbox et leurs membres sont internes. Les champs privés
        // hérités doivent être cherchés sur leur classe de déclaration.
        static T Champ<T>(object source, string nom)
        {
            Type type = source as Type ?? source.GetType();
            for (Type t = type; t != null; t = t.BaseType)
            {
                var champ = t.GetField(nom, Acces | BindingFlags.DeclaredOnly);
                if (champ != null) return (T)champ.GetValue(champ.IsStatic ? null : source);
            }
            throw new MissingFieldException(type.FullName, nom);
        }

        static T Propriete<T>(object source, string nom) =>
            (T)source.GetType().GetProperty(nom, Acces).GetValue(source, null);

        static object Lien(object source, string nom) => Propriete<object>(Champ<object>(source, nom), "Entity");
        static ulong Id(object entite) => Champ<SimulationEntityGUID>(entite, "GUID");
        static int Case(object entite) => Champ<WorldPosition>(entite, "WorldPosition").ToTileIndex();

        static bool Trouver(object registre, SimulationEntityGUID cle, out object entite)
        {
            object[] args = { cle, null };
            Type[] signature = { typeof(SimulationEntityGUID), Interne("Simulation.ISimulationEntity").MakeByRefType() };
            var chercher = registre.GetType().GetMethod("TryGetSimulationEntity", Acces, null, signature, null);
            bool trouve = (bool)chercher.Invoke(registre, args);
            entite = args[1];
            return trouve;
        }

        static object Entite(object registre, SimulationEntityGUID cle, Type attendu) =>
            cle.IsValid && Trouver(registre, cle, out var entite) && attendu.IsInstanceOfType(entite)
                && Id(entite) == (ulong)cle ? entite : null;

        static bool Appartient(object empire, string collection, object sujet)
        {
            object liste = Champ<object>(empire, collection);
            return (bool)liste.GetType().GetMethod("Contains", new[] { sujet.GetType() })
                .Invoke(liste, new[] { sujet });
        }

        static bool EnService(object monde, object batailles, object piste, int position)
        {
            if (Champ<DistrictTypes>(piste, "DistrictType") != DistrictTypes.Extension
                || !(Champ<object>(piste, "DistrictDefinition") is ExtensionDistrictDefinition definition)
                || definition is AirportDefinition || definition.UnitSpawnType != UnitSpawnType.Air
                || Champ<DistrictStatus>(piste, "DistrictStatus") != DistrictStatus.None
                || Champ<DistrictInactiveFlags>(piste, "InactiveFlags") != DistrictInactiveFlags.None) return false;
            int chantier = Champ<int[]>(monde, "ConstructionInfoMap")[position];
            if (chantier >= 0 && Champ<PoolAllocator<ConstructionInfo>>(monde, "ConstructionInfo")[chantier].IsInQueue)
                return false;
            Type[] signature = { typeof(WorldPosition), Interne("Simulation.Battle").MakeByRefType() };
            var verifier = batailles.GetType().GetMethod("TryGetBattleAt", Acces, null, signature, null);
            // Cette surcharge exclut déjà les batailles terminées. Refus dès l'initialisation.
            return !(bool)verifier.Invoke(batailles, new object[] { Champ<WorldPosition>(piste, "WorldPosition"), null });
        }

        // Le lien d'une piste peut être écrasé par une autre arrivée. Contrôler aussi
        // les positions et les liens inverses dans le registre commun à tous les empires.
        static bool Occupation(object registre, Type escadrille, object origine, object accueil, EtatPistes e)
        {
            object depart = Lien(origine, "DependentSquadron"), arrivee = Lien(accueil, "DependentSquadron");
            int a = Case(origine), b = Case(accueil);
            bool vuA = false, vuB = false;
            foreach (object autre in Propriete<IEnumerable>(registre, "SimulationEntities"))
            {
                if (!escadrille.IsInstanceOfType(autre)) continue;
                int position = Case(autre);
                object piste = Lien(autre, "AirfieldDistrict");
                if (position == a || ReferenceEquals(piste, origine))
                {
                    if (vuA || position != a || !ReferenceEquals(piste, origine) || !ReferenceEquals(autre, depart))
                        return false;
                    vuA = true;
                }
                if (position == b || ReferenceEquals(piste, accueil))
                {
                    if (vuB || position != b || !ReferenceEquals(piste, accueil) || !ReferenceEquals(autre, arrivee))
                        return false;
                    vuB = true;
                }
            }
            e.OccupantOrigine = vuA ? Id(depart) : 0;
            e.OccupantAccueil = vuB ? Id(arrivee) : 0;
            return vuA == (depart != null) && vuB == (arrivee != null)
                && vuA == (e.OccupantOrigine != 0) && vuB == (e.OccupantAccueil != 0);
        }

        static bool Appareils(object registre, object empire, object groupe, EtatPistes e)
        {
            var unites = Champ<BaseReference>(groupe, "Units");
            int nombre = unites.Count;
            if (nombre <= 0) return false;
            var item = unites.GetType().GetProperty("Item", new[] { typeof(int) });
            Type unite = Interne("Simulation.Unit"), defense = Interne("Simulation.DepartmentOfDefense");
            var statut = Interne("Simulation.SimulationEntity").GetMethod("HasStatus", Acces, null,
                new[] { typeof(StaticString) }, null);
            var etat = defense.GetMethod("GetSquadronUnitState", Acces, null, new[] { unite }, null);
            var patrouille = Champ<StaticString>(defense, "PatrollingStatus");
            e.Unites = new ulong[nombre];
            var mouvementGroupe = Champ<Property>(groupe, "MovementRatio").Value;
            e.Mobile = mouvementGroupe == FixedPoint.One;
            e.MouvementEpuise = mouvementGroupe == FixedPoint.Zero;
            e.Libre = !Propriete<bool>(groupe, "IsLockedByBattle")
                && Champ<SquadronState>(groupe, "State") == SquadronState.Idle
                && Champ<HashSet<ulong>>(groupe, "UnitToPatrolEndTurn").Count == 0;
            for (int i = 0; i < nombre; i++)
            {
                object u = item.GetValue(unites, new object[] { i });
                if (!unite.IsInstanceOfType(u) || !ReferenceEquals(Lien(u, "UnitCollection"), groupe)
                    || !ReferenceEquals(Entite(registre, Id(u), unite), u) || !Appartient(empire, "Units", u))
                    return false;
                bool[] tags = Champ<bool[]>(u, "TagAsAbilities");
                if (tags[(int)UnitTagAsAbility.MissileStrike] || tags[(int)UnitTagAsAbility.NuclearStrike]
                    || !(tags[(int)UnitTagAsAbility.AirStrike] || tags[(int)UnitTagAsAbility.Interceptor])) return false;
                var vie = Champ<EditableProperty>(u, "HealthRatio").Value;
                if (vie <= FixedPoint.Zero || vie > FixedPoint.One) return false;
                e.Unites[i] = Id(u);
                var mouvement = Champ<EditableProperty>(u, "MovementRatio").Value;
                e.Mobile &= mouvement == FixedPoint.One;
                e.MouvementEpuise &= mouvement == FixedPoint.Zero;
                e.Libre &= !(bool)statut.Invoke(u, new object[] { patrouille })
                    && (SquadronState)etat.Invoke(null, new[] { u }) == SquadronState.Idle;
            }
            Array.Sort(e.Unites);
            for (int i = 1; i < nombre; i++)
                if (e.Unites[i] == e.Unites[i-1]) return false;
            return true;
        }

        static bool Contexte(Type simulation, int indice, out object empire, out SimulationEntityGUID[] carte)
        {
            empire = null;
            carte = null;
            if (indice < 0 || Champ<int>(simulation, "ThreadId") != Thread.CurrentThread.ManagedThreadId
                || Champ<object>(Interne("Sandbox.SandboxManager"), "Sandbox") == null) return false;
            var empires = Champ<Array>(simulation, "Empires");
            if (indice >= empires.Length) return false;
            empire = empires.GetValue(indice);
            if (!Interne("Simulation.MajorEmpire").IsInstanceOfType(empire)
                || Champ<int>(empire, "Index") != indice) return false;
            carte = Champ<SimulationEntityGUID[]>(Interne("Simulation.World+Maps"), "DistrictMap");
            return carte != null;
        }

        static bool DansVue(Type simulation, object empire, int site)
        {
            if (Champ<int>(empire, "Bits") == 0) return false;
            object vue = Champ<object>(simulation, "VisibilityController");
            var visible = vue.GetType().GetMethod("IsWorldPositionVisibleFor", new[] { typeof(int), typeof(int) });
            return (bool)visible.Invoke(vue, new object[] { site, Champ<int>(empire, "Index") });
        }

        internal static bool Visible(int observateur, int site)
        {
            try
            {
                Type simulation = Interne("Sandbox.Sandbox");
                return site >= 0 && Contexte(simulation, observateur, out var empire, out var carte)
                    && site < carte.Length && DansVue(simulation, empire, site);
            }
            catch (Exception) { return false; }
        }

        // Une carte vide ne suffit pas si le registre conserve encore la piste.
        // Un occupant, même étranger, n'est pas à lui seul une perte du terrain.
        internal static bool Indisponible(int proprietaire, int site, ulong piste)
        {
            try
            {
                Type simulation = Interne("Sandbox.Sandbox");
                if (site < 0 || piste == 0 || !Contexte(simulation, proprietaire, out var empire, out var carte)
                    || site >= carte.Length) return false;
                object registre = Champ<object>(simulation, "SimulationEntityRepository");
                if (!carte[site].IsValid) return !Trouver(registre, piste, out _);
                object actuel = Entite(registre, carte[site], Interne("Simulation.District"));
                if (actuel == null || Case(actuel) != site) return false;
                if (Id(actuel) != piste) return !Trouver(registre, piste, out _);
                object maitre = Propriete<object>(actuel, "Empire");
                if (maitre == null) return false;
                if (!ReferenceEquals(maitre, empire))
                {
                    int indice = Champ<int>(maitre, "Index");
                    return indice != proprietaire && ReferenceEquals(Champ<Array>(simulation, "Empires").GetValue(indice), maitre);
                }
                return Appartient(empire, "Airports", actuel) || (Champ<object>(actuel, "DistrictDefinition") != null
                    && !EnService(Champ<object>(simulation, "World"), Champ<object>(simulation, "BattleRepository"), actuel, site));
            }
            catch (Exception) { return false; }
        }

        static string Libelle(string valeur)
        {
            string nom = (valeur ?? "").Trim();
            if (nom.StartsWith("%", StringComparison.Ordinal)) return "";
            bool texte = false;
            foreach (char c in nom)
            {
                if (char.IsControl(c) || c == '<' || c == '>') return "";
                texte |= char.IsLetter(c);
            }
            return texte ? nom : "";
        }

        // EntityNameInfo.ToString peut appeler les services graphiques. Lire uniquement
        // les noms déjà disponibles, sans localisation à la demande sur ce fil.
        static string NomSite(object monde, object empire, object piste, int site)
        {
            var nom = Champ<EntityNameInfo>(Lien(piste, "Settlement"), "EntityName");
            string ville = Libelle(string.IsNullOrEmpty(nom.VerifiedUserDefinedName)
                ? nom.UserDefinedName : nom.VerifiedUserDefinedName);
            if (ville.Length == 0) ville = Libelle(Champ<string>(nom, "cachedLocalizedName"));
            if (ville.Length != 0) return ville;
            var cases = Champ<ArrayWithFrame<TileInfo>>(empire, "TileInfo").Data;
            var regions = Champ<ArrayWithFrame<TerritoryInfo>>(monde, "TerritoryInfo").Data;
            if (cases == null || site >= cases.Length || regions == null) return "";
            int i = cases[site].TerritoryIndex;
            return i >= 0 && i < regions.Length && regions[i].TerritoryIndex == i
                && regions[i].EmpireIndex == Champ<int>(empire, "Index") ? Libelle(regions[i].LocalizedName) : "";
        }

        static bool? Nationale35(object groupe,object empire){
            if(groupe==null)return false;
            try{return ReferenceEquals(Lien(groupe,"Empire"),empire) && Appartient(empire,"Squadrons",groupe);}
            catch(Exception){return null;}
        }

        internal static bool Inventaire(int proprietaire, out Site122[] sites)
        {
            sites = null;
            try
            {
                Type simulation = Interne("Sandbox.Sandbox");
                if (!Contexte(simulation, proprietaire, out var empire, out var carte)) return false;
                object partie = Champ<object>(Interne("Sandbox.SandboxManager"), "Sandbox");
                int tour = Propriete<int>(partie, "Turn");
                object registre = Champ<object>(simulation, "SimulationEntityRepository");
                object monde = Champ<object>(simulation, "World"), batailles = Champ<object>(simulation, "BattleRepository");
                Type district = Interne("Simulation.District"), escadrille = Interne("Simulation.Squadron");
                var terrains = Champ<BaseReference>(empire, "Airfields");
                var item = terrains.GetType().GetProperty("Item", new[] { typeof(int) });
                var pistes = new SortedDictionary<int, object>();
                for (int i = 0; i < terrains.Count; ++i)
                {
                    object piste = item.GetValue(terrains, new object[] { i });
                    if (!district.IsInstanceOfType(piste)) continue;
                    int site = Case(piste);
                    if (site < 0 || site >= carte.Length || pistes.ContainsKey(site)
                        || !ReferenceEquals(Entite(registre, carte[site], district), piste)
                        || !ReferenceEquals(Propriete<object>(piste, "Empire"), empire)
                        || Appartient(empire, "Airports", piste) || !EnService(monde, batailles, piste, site)) continue;
                    pistes.Add(site, piste);
                }
                // Un seul parcours du registre. Un lien rompu écarte les deux cases
                // concernées, sans faire passer l'une d'elles pour une piste libre.
                var occupes = new HashSet<int>();
                var exclus = new HashSet<int>();
                if (pistes.Count != 0)
                {
                    foreach (object groupe in Propriete<IEnumerable>(registre, "SimulationEntities"))
                    {
                        if (!escadrille.IsInstanceOfType(groupe)) continue;
                        int position = Case(groupe);
                        object lien = Lien(groupe, "AirfieldDistrict");
                        if (pistes.TryGetValue(position, out object piste) && ReferenceEquals(piste, lien)
                            && ReferenceEquals(Lien(piste, "DependentSquadron"), groupe)
                            && Lien(groupe, "AircraftCarrierArmy") == null
                            && ReferenceEquals(Entite(registre, Id(groupe), escadrille), groupe)
                            && occupes.Add(position)) continue;
                        exclus.Add(position);
                        if (lien != null) exclus.Add(Case(lien));
                    }
                }
                var resultat = new List<Site122>();
                foreach (var terrain in pistes)
                {
                    int site = terrain.Key;
                    object piste = terrain.Value, groupe = Lien(piste, "DependentSquadron");
                    if (exclus.Contains(site) || (groupe != null) != occupes.Contains(site)) continue;
                    resultat.Add(new Site122 { Case = site, Piste = Id(piste),
                        Nationale35 = Nationale35(groupe,empire), Groupe = groupe == null ? 0 : Id(groupe), Nom = NomSite(monde, empire, piste, site) });
                }
                if (Propriete<int>(partie, "Turn") != tour) return false;
                sites = resultat.ToArray();
                return true;
            }
            catch (Exception) { return false; }
        }

        internal static bool Lire(Demande d, out EtatPistes e)
        {
            e = null;
            if (d == null || d.Groupe == 0 || d.Visiteur < 0 || d.Hote < 0 || d.Hote == d.Visiteur
                || d.Origine < 0 || d.Accueil < 0 || d.Origine == d.Accueil) return false;
            try
            {
                Type simulation = Interne("Sandbox.Sandbox");
                if (!Contexte(simulation, d.Visiteur, out var visiteur, out var carte)
                    || d.Origine >= carte.Length || d.Accueil >= carte.Length) return false;
                object partie = Champ<object>(Interne("Sandbox.SandboxManager"), "Sandbox");
                int tour = Propriete<int>(partie, "Turn");
                var empires = Champ<Array>(simulation, "Empires");
                if (d.Hote >= empires.Length || !Interne("Simulation.MajorEmpire").IsInstanceOfType(empires.GetValue(d.Hote)))
                    return false;
                object registre = Champ<object>(simulation, "SimulationEntityRepository");
                Type district = Interne("Simulation.District"), escadrille = Interne("Simulation.Squadron");
                object origine = Entite(registre, carte[d.Origine], district);
                object accueil = Entite(registre, carte[d.Accueil], district);
                object groupe = Entite(registre, d.Groupe, escadrille);
                if (origine == null || accueil == null || groupe == null
                    || Case(origine) != d.Origine || Case(accueil) != d.Accueil
                    || !ReferenceEquals(Lien(groupe, "Empire"), visiteur)
                    || !Appartient(visiteur, "Squadrons", groupe) || Lien(groupe, "AircraftCarrierArmy") != null)
                    return false;
                int position = Case(groupe);
                if (position != d.Origine && position != d.Accueil) return false;
                bool aller = position == d.Origine;
                object rattachement = Lien(groupe, "AirfieldDistrict");
                if (!ReferenceEquals(rattachement, aller ? origine : accueil)
                    || !ReferenceEquals(Lien(rattachement, "DependentSquadron"), groupe)) return false;

                object a = Propriete<object>(origine, "Empire"), b = Propriete<object>(accueil, "Empire");
                object monde = Champ<object>(simulation, "World"), batailles = Champ<object>(simulation, "BattleRepository");
                int destination = aller ? d.Accueil : d.Origine;
                int distance = WorldPosition.GetTileIndexDistance(position, destination);
                var lu = new EtatPistes {
                    Tour = tour, Position = position, Groupe = Id(groupe), LienGroupe = Id(rattachement),
                    EmpireGroupe = Champ<int>(visiteur, "Index"), Origine = Id(origine), Accueil = Id(accueil),
                    ProprietaireOrigine = a == null ? -1 : Champ<int>(a, "Index"),
                    ProprietaireAccueil = b == null ? -1 : Champ<int>(b, "Index"),
                    TerreOrigine36 = Concert.Native.TerreLibre36(Lien(origine, "Settlement"),a,d.Origine),
                    TerreAccueil36 = Concert.Native.TerreLibre36(Lien(accueil, "Settlement"),b,d.Accueil),
                    ServiceOrigine = a != null && Appartient(a, "Airfields", origine) && !Appartient(a, "Airports", origine)
                        && EnService(monde, batailles, origine, d.Origine),
                    ServiceAccueil = b != null && Appartient(b, "Airfields", accueil) && !Appartient(b, "Airports", accueil)
                        && EnService(monde, batailles, accueil, d.Accueil),
                    Portee = distance > 0 && distance <= (int)Champ<Property>(groupe, "AttackRange").Value,
                    Visible = DansVue(simulation, visiteur, destination)
                };
                if (!Occupation(registre, escadrille, origine, accueil, lu) || !Appareils(registre, visiteur, groupe, lu)
                    || Propriete<int>(partie, "Turn") != tour) return false;
                e = lu;
                return true;
            }
            catch (Exception)
            {
                // Aucune valeur partielle si le contrat natif ou le monde n'est plus lisible.
                return false;
            }
        }
    }
}
