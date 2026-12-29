using System;
using System.Linq;
using System.Reflection;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Sandbox;
using Amplitude.Mercury.Simulation;
using Concert;
using Vol=Amplitude.Mercury.Interop.OrderFlyTo;

namespace ConcertStopovers.Natif {
    internal static partial class Liaison {
        // La portée d'exception n'existe que sur le fil et la pile du billet contrôlé.
        [ThreadStatic] static Dossier cadre;
        static MethodInfo verifier, verifierPiste, typeGroupe;
        static FieldInfo idGroupe;
        static bool Filtrer(object __0){
            foreach(var d in Tous)
                if(d.Protege && !AutoriseOrdre(d,__0))return false;
            return true;
        }
        static bool AutoriseOrdre(Dossier d,object __0){
            var g=d.D.Groupe;
            bool Unite(SimulationEntityGUID[] ids)=>ids!=null && ids.Any(i=>d.Contient(i));
            switch(__0){
                case OrderCreateAirStrike frappe:return (ulong)frappe.AttackerGUID!=g && !Unite(frappe.UnitGUIDs);
                case OrderToggleUnitsPatrol p:return !p.ToggleState || ((ulong)p.SquadronGUID!=g && !Unite(p.UnitGUIDs));
                case OrderFlyToAndMerge f:return !Permis.Conflit(d,f.SquadronGUID,f.DestinationPosition.ToTileIndex(),f.TargetGUID) && !Unite(f.UnitGUIDsToMerge);
                case OrderSplitAndFlyTo s:return !Permis.Conflit(d,s.SquadronGUID,s.DestinationPosition.ToTileIndex(),0) && !Unite(s.UnitGUIDsToSplit);
                case OrderDisbandSquadron x:return (ulong)x.SquadronGuid!=g;
                case OrderAddUnitToSquadron x:return (ulong)x.SquadronGUID!=g;
                case OrderSpawnSquadron x:return !d.Reserve(x.WorldPosition.ToTileIndex());
                case OrderDisbandUnits x:return (ulong)x.UnitCollectionSimulationEntityGUID!=g && !Unite(x.UnitGUIDsToDisband);
                case OrderUpgradeUnits x:return (ulong)x.EntityGUID!=g && !Unite(x.UnitGUIDs);
                case OrderTransferUnits x:return (ulong)x.SourceArmyGUID!=g && (ulong)x.TargetArmyGUID!=g && !Unite(x.UnitGUIDsToSplit);
                case OrderMissileStrike x:return x.SquadronGUID!=g && !d.Contient(x.UnitGUID);
                case OrderNuclearStrike x:return x.SquadronGUID!=g && !d.Contient(x.UnitGUID);
                default:return true;
            }
        }
        static bool Entrer(Vol ordre,out Dossier identifie){
            identifie=null;
            if(ordre==null || !Active)return true;
            int cible=ordre.DestinationPosition.ToTileIndex();
            Dossier d=null;
            foreach(var autre in Tous){
                if(!Permis.Conflit(autre,ordre.SquadronGUID,cible,0))continue;
                if(d!=null)return false; // Le groupe de l'un ne peut viser la piste d'un autre.
                d=autre;
            }
            if(d==null)return true;
            var billet=(IBillet)ordre;
            if(cadre!=null || ordre.GetType()!=typeof(Vol) || !Session() || !billets.ContainsKey(d) ||
               !d.Correspond(billet.TicketNumber,ordre.SquadronGUID,billet.TargetEmpireIndex,cible) ||
               !LecturePistes.Lire(d.Trajet,out var e) || !d.Revalider(e,AutorisationCourante(d)))return false;
            identifie=d;return true;
        }
        static bool AvantValidation(Vol __0,out Dossier __state){
            __state=null;
            try{
                if(!Entrer(__0,out __state))return false;
                if(__state!=null)cadre=__state;
                return true;
            }catch(Exception e){Noter("validation refusée • "+e.GetBaseException().Message);return false;}
        }
        static bool AvantVol(object __instance,Vol __0,out Dossier __state){
            __state=null;
            try{
                if(!Entrer(__0,out var d))return false;
                if(d==null)return true;
                // La file peut avoir changé depuis le premier contrôle du jeu.
                if(!(bool)verifier.Invoke(__instance,new object[]{__0}))return d.Geler();
                __state=cadre=d;return true;
            }catch(Exception e){Noter("traitement refusé • "+e.GetBaseException().Message);return false;}
        }
        static void AccesLocal(object __0,int __1,ref string __2,ref bool __result){
            var d=cadre;
            if(d==null || __result || !d.Protege || !Tous.Contains(d) || !billets.ContainsKey(d) || __1!=d.D.Accueil ||
                string.IsNullOrEmpty(__2) || !__2.EndsWith("is not owned by the right empire.",StringComparison.Ordinal))return;
            var id=(ulong)(SimulationEntityGUID)idGroupe.GetValue(__0);
            var cat=typeGroupe.Invoke(null,new[]{__0});
            if(!Permis.Detour(d,id,__1,Convert.ToInt32(cat),d.D.Hote))return;
            // Relire la validation complète avec le propriétaire convenu, jamais de changement du district.
            object[] args={cat,d.D.Hote,__1,null};
            if((bool)verifierPiste.Invoke(null,args)){
                __result=true;__2=string.Empty;
            }
        }
        static void ApresVol(Dossier __state){
            if(__state==null)return;
            cadre=null;
            if(!LecturePistes.Lire(__state.Trajet,out var e) || !__state.Traite(e)){
                __state.Geler();Noter("rattachement non confirmé");
            }
        }
        static Exception FinContexte(Exception __exception,Dossier __state){
            if(__state!=null){
                cadre=null;
                if(__exception!=null)__state.Geler();
            }
            return __exception;
        }
    }
}
