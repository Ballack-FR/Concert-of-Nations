using System;
using System.Collections.Generic;
using System.Reflection;
using Amplitude.Mercury.Interop;
using HarmonyLib;

namespace Concert {
    sealed partial class Native {
        internal static partial class Capture32 {
            enum Etape { Ouverture, Effets, Crise, Creation, Nommage, Nomme, Cree, Confirme, Refus }
            sealed class Portee {
                internal Etape Etape;
                internal object Monde, Action, Ville, Createur, Faction, Armee;
                internal Mission31 Mission;
                internal Dossier31 Dossier;
                internal SettlementCrisisInfo Info;
                internal HashSet<ulong> Avant;
                internal int Tour, Effectif;
            }
            [ThreadStatic] static Portee courante;
            static volatile bool active;
            static Harmony proprietaire;
            static MethodInfo[] cibles;
            internal static bool Active => active;
            internal static void Desactiver() {
                active=false;
                courante=null;
                if(proprietaire==null)return;
                // HarmonyX 2.9 retire le préfixe avant le finalizer avec UnpatchSelf.
                // Les retirer ensemble pour que __runOriginal reste défini jusqu'au bout.
                foreach(var m in cibles) {
                    try { proprietaire.Unpatch(m,HarmonyPatchType.All,proprietaire.Id); } catch(Exception) { }
                }
                proprietaire=null;
                cibles=null;
            }

            static MethodInfo Cible(Type type,string nom,bool statique,Type retour,params Type[] args) {
                var m=type.GetMethod(nom,Declared,null,args,null);
                if(m==null || m.IsStatic!=statique || m.ReturnType!=retour || m.ContainsGenericParameters)
                    throw new MissingMethodException(type.FullName,nom);
                return m;
            }
            static HarmonyMethod Crochet(string nom) => new HarmonyMethod(typeof(Capture32),nom);
            internal static void Installer(Harmony h) {
                if(Active)return;
                var effets=Cible(Lecture.manipulation,"ApplyInfiltrationEffects",false,typeof(bool));
                var crise=Cible(Lecture.spawner,"TrySpawnCrisisArmyAndEmpireIfNecessary",false,typeof(bool),
                    typeof(SettlementCrisisInfo).MakeByRefType(),Lecture.ville);
                var creation=Cible(Lecture.spawner,"TrySpawnCrisisArmy",false,typeof(bool),
                    Lecture.ville,Lecture.mineur,typeof(int).MakeByRefType());
                var nom=Cible(Lecture.spawner,"SetCrisisArmyNameParameters",true,typeof(void),
                    Lecture.ville,Empire,Training.army);
                if(crise.GetParameters()[0].IsOut || !creation.GetParameters()[2].IsOut)
                    throw new InvalidOperationException("Paramètres de crise incompatibles");
                cibles=new[]{effets,crise,creation,nom};
                proprietaire=h;
                try {
                    // L'entrée de la portée s'installe en dernier. Aucun rappel avant le succès des quatre.
                    h.Patch(nom,prefix:Crochet(nameof(AvantNom32)),finalizer:Crochet(nameof(FinNom32)));
                    h.Patch(creation,prefix:Crochet(nameof(AvantCreation32)),finalizer:Crochet(nameof(FinCreation32)));
                    h.Patch(crise,prefix:Crochet(nameof(AvantCrise32)),finalizer:Crochet(nameof(FinCrise32)));
                    h.Patch(effets,prefix:Crochet(nameof(AvantEffets32)),finalizer:Crochet(nameof(FinEffets32)));
                    active=true;
                } catch {
                    Desactiver();
                    throw;
                }
            }

            // Un seul enchaînement possible. Une réentrée ou une deuxième vague invalide toute la portée.
            static bool Attendu(Portee p,Etape etape) {
                if(p==null)return false;
                if(Active && ReferenceEquals(courante,p) && p.Etape==etape)return true;
                p.Etape=Etape.Refus;
                return false;
            }
            static void AvantEffets32(object __instance,bool __runOriginal,out Portee __state) {
                __state=null;
                if(!Active)return;
                if(courante!=null){courante.Etape=Etape.Refus;return;}
                if(!__runOriginal)return;
                try {
                    var monde=Current;
                    if(!Lecture.Locale(monde))return;
                    var p=new Portee{Monde=monde,Action=__instance,Tour=Turn(monde)};
                    __state=courante=p;
                    p.Mission=Lecture.Lire(p.Action,monde,p.Tour,out p.Ville);
                    if(p.Mission.Action==0 || !Attendu(p,Etape.Ouverture))return;
                    p.Dossier=Conseiller32(p.Mission);
                    if(p.Dossier!=null && p.Dossier.Etat==Etat31.Intention && p.Dossier.Mission.Equals(p.Mission) &&
                       Attendu(p,Etape.Ouverture))p.Etape=Etape.Effets;
                } catch(Exception) { if(__state!=null)__state.Etape=Etape.Refus; }
            }
            static void AvantCrise32(object __instance,SettlementCrisisInfo __0,object __1,out Portee __state) {
                var p=__state=courante;
                if(!Attendu(p,Etape.Effets))return;
                try {
                    p.Createur=__instance;
                    p.Info=__0;
                    p.Etape=ReferenceEquals(p.Ville,__1) && Lecture.MemeCrise(p,__0) ? Etape.Crise : Etape.Refus;
                } catch(Exception) { p.Etape=Etape.Refus; }
            }
            static void AvantCreation32(object __instance,object __0,object __1,out Portee __state) {
                var p=__state=courante;
                if(!Attendu(p,Etape.Crise))return;
                try {
                    p.Faction=__1;
                    if(!ReferenceEquals(p.Createur,__instance) || !ReferenceEquals(p.Ville,__0) ||
                       (p.Info.MinorEmpireIndex!=-1 && p.Info.MinorEmpireIndex!=(int)index.GetValue(__1)) ||
                       (p.Avant=Rebelles31.Inventaire(__1))==null) {
                        p.Etape=Etape.Refus;
                        return;
                    }
                    p.Etape=Etape.Creation;
                } catch(Exception) { p.Etape=Etape.Refus; }
            }
            static void AvantNom32(object __0,object __1,object __2,out Portee __state) {
                var p=__state=courante;
                if(!Attendu(p,Etape.Creation))return;
                p.Armee=__2;
                p.Etape=ReferenceEquals(p.Ville,__0) && ReferenceEquals(p.Faction,__1) && __2!=null ?
                    Etape.Nommage : Etape.Refus;
            }

            // Les arguments ref et out sont relus par valeur. Un finalizer void laisse passer l'exception native.
            static void FinNom32(Portee __state,Exception __exception,bool __runOriginal) {
                if(Attendu(__state,Etape.Nommage))
                    __state.Etape=__exception==null && __runOriginal ? Etape.Nomme : Etape.Refus;
            }
            static void FinCreation32(Portee __state,Exception __exception,bool __runOriginal,bool __result,int __2) {
                if(!Attendu(__state,Etape.Nomme))return;
                __state.Effectif=__2;
                __state.Etape=__exception==null && __runOriginal && __result && __2>0 ? Etape.Cree : Etape.Refus;
            }
            static void FinCrise32(Portee __state,Exception __exception,bool __runOriginal,bool __result,SettlementCrisisInfo __0) {
                var p=__state;
                if(!Attendu(p,Etape.Cree))return;
                try {
                    p.Etape=__exception==null && __runOriginal && __result && Lecture.MemeCrise(p,__0) &&
                        p.Info.PoolAllocationIndex==__0.PoolAllocationIndex && (int)index.GetValue(p.Faction)==__0.MinorEmpireIndex ?
                        Etape.Confirme : Etape.Refus;
                    p.Info=__0;
                } catch(Exception) { p.Etape=Etape.Refus; }
            }
            static void FinEffets32(Portee __state,Exception __exception,bool __runOriginal,bool __result) {
                var p=__state;
                if(p==null || !ReferenceEquals(courante,p))return;
                try {
                    if(__exception!=null || !__runOriginal || !__result || !Attendu(p,Etape.Confirme))return;
                    var mission=Lecture.Lire(p.Action,p.Monde,p.Tour,out var ville);
                    if(mission.Equals(p.Mission) && ReferenceEquals(ville,p.Ville) && Lecture.MemeCrise(p,p.Info) &&
                       Rebelles31.Clore(p.Dossier,mission,p.Tour,ville,p.Faction,p.Armee,p.Avant,p.Info,p.Effectif,1,true) &&
                       Attendu(p,Etape.Confirme))Regler32(p.Dossier);
                } catch(Exception) { p.Etape=Etape.Refus; }
                finally { courante=null; }
            }
        }
    }
}
