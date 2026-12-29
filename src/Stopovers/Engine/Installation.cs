using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Sandbox;
using Amplitude.Mercury.Simulation;
using Concert;
using Vol=Amplitude.Mercury.Interop.OrderFlyTo;

namespace ConcertStopovers.Natif {
    internal static partial class Liaison {
        static bool installe;
        static Harmony liaison;
        static HarmonyMethod Crochet(string nom)=>new HarmonyMethod(typeof(Liaison),nom);
        static MethodInfo Exiger(Type t,string nom,Type retour,params Type[] args){
            var m=AccessTools.Method(t,nom,args);
            if(m==null || m.ReturnType!=retour)throw new MissingMethodException(t.FullName,nom);
            return m;
        }
        internal static void Installer(){
            if(installe)return;
            var h=new Harmony("local.concert.nations.stopovers");
            try{
                var transport=Native.SimType("DepartmentOfTransportation");
                var defense=Native.SimType("DepartmentOfDefense");
                var combat=Native.SimType("DepartmentOfBattles");
                var escadrille=Native.SimType("Squadron");
                var categorie=defense.GetNestedType("SquadronType",BindingFlags.Public|BindingFlags.NonPublic);
                if(categorie==null || Convert.ToInt32(Enum.Parse(categorie,"Aircraft"))!=2)
                    throw new MissingMemberException("SquadronType.Aircraft");
                idGroupe=AccessTools.Field(escadrille,"GUID") ?? throw new MissingFieldException("Squadron.GUID");
                typeGroupe=Exiger(defense,"GetSquadronType",categorie,escadrille);
                var motif=typeof(string).MakeByRefType();
                verifierPiste=Exiger(defense,"CanSquadronUseDistrictAt",typeof(bool),categorie,typeof(int),typeof(int),motif);
                var usage=Exiger(defense,"CanSquadronUseDistrictAt",typeof(bool),escadrille,typeof(int),motif);
                verifier=Exiger(transport,"ValidateOrderFlyTo",typeof(bool),typeof(Vol));
                var traitement=Exiger(transport,"ProcessOrderFlyTo",typeof(void),typeof(Vol));
                if(!usage.IsStatic || !verifierPiste.IsStatic || !typeGroupe.IsStatic || verifier.IsStatic || traitement.IsStatic)
                    throw new InvalidOperationException("Signature de transport incompatible");
                h.Patch(usage,postfix:Crochet(nameof(AccesLocal)));
                h.Patch(verifier,prefix:Crochet(nameof(AvantValidation)),finalizer:Crochet(nameof(FinContexte)));
                h.Patch(traitement,prefix:Crochet(nameof(AvantVol)),postfix:Crochet(nameof(ApresVol)),
                    finalizer:Crochet(nameof(FinContexte)));
                foreach(var t in new[]{typeof(OrderCreateAirStrike),typeof(OrderToggleUnitsPatrol),
                    typeof(OrderSplitAndFlyTo),typeof(OrderFlyToAndMerge),typeof(OrderAddUnitToSquadron),
                    typeof(OrderDisbandSquadron),typeof(OrderSpawnSquadron),typeof(OrderDisbandUnits),
                    typeof(OrderUpgradeUnits),typeof(OrderTransferUnits),typeof(OrderMissileStrike),typeof(OrderNuclearStrike)}){
                    var service=t==typeof(OrderCreateAirStrike)?combat:defense;
                    h.Patch(Exiger(service,"Validate"+t.Name,typeof(bool),t),prefix:Crochet(nameof(Filtrer)));
                    h.Patch(Exiger(service,"Process"+t.Name,typeof(void),t),prefix:Crochet(nameof(Filtrer)));
                }
                Production.Installer(h);
                h.Patch(Exiger(typeof(Plugin),"OnDestroy",typeof(void)),postfix:Crochet(nameof(Liberer)));
                liaison=h;installe=true;
            }catch{h.UnpatchSelf();throw;}
        }
        static void Liberer(){
            Effacer();cadre=null;installe=false;liaison?.UnpatchSelf();liaison=null;
        }
    }
}
