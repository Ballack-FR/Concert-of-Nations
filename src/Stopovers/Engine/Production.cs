using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Amplitude;
using Amplitude.Framework;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;
using HarmonyLib;

namespace ConcertStopovers.Natif {
    internal static class Production {
        static Type Sim(string name) => typeof(ConstructionFailureFlags).Assembly.GetType("Amplitude.Mercury.Simulation."+name,true);
        static FieldInfo Field(Type t,string name) => AccessTools.Field(t,name) ?? throw new MissingFieldException(t.FullName,name);
        static PropertyInfo Prop(Type t,string name) => AccessTools.Property(t,name) ?? throw new MissingMemberException(t.FullName,name);
        static MethodInfo Method(Type t,string name,params Type[] args) =>
            AccessTools.Method(t,name,args) ?? throw new MissingMethodException(t.FullName,name);
        static readonly Type industry=Sim("DepartmentOfIndustry"), queue=Sim("ConstructionQueue"), job=Sim("Construction");
        static readonly MethodInfo getQueue=Method(industry,"GetQueueFor",typeof(SimulationEntityGUID));
        static readonly PropertyInfo settlement=Prop(queue,"Settlement"), entity=Prop(settlement.PropertyType,"Entity");
        static readonly FieldInfo points=Field(Sim("Settlement"),"UnitSpawnPositions"),
            database=Field(industry,"constructibleDefinitionDatabase"), jobs=Field(queue,"Constructions"),
            data=Field(jobs.FieldType,"Data"), length=Field(jobs.FieldType,"Length"),
            guid=Field(job,"ConstructionGUID"), definition=Field(job,"ConstructibleDefinition");

        static object City(object q) => entity.GetValue(settlement.GetValue(q,null),null);
        static bool Reserved(object city) {
            // BuildUnitAt lit la piste active de la ville, même pour un achat sans case dans l'ordre.
            var positions=(WorldPosition[])points.GetValue(city);
            int air=(int)UnitSpawnType.Air;
            return positions!=null && positions.Length>air && positions[air].IsWorldPositionValid() && Liaison.Reserve(positions[air].ToTileIndex());
        }
        static bool Aircraft(ConstructibleDefinition d) {
            var u=d as UnitDefinition;
            if(d is RaiseArmyDefinition group)
                u=group.UnitToBuild.GetDatatableElement<UnitDefinition,ConstructibleDefinition>();
            return !ReferenceEquals(u,null) && u.SpawnType==UnitSpawnType.Air;
        }
        static bool Allowed(object office,object order) {
            if(!Liaison.Active || order==null)return true;
            var t=order.GetType();
            var q=getQueue.Invoke(office,new[]{Field(t,"SettlementGUID").GetValue(order)});
            if(q==null || !Reserved(City(q)))return true;
            var name=t.GetField("ConstructibleName");
            if(name!=null) {
                var db=(IDatabase<ConstructibleDefinition>)database.GetValue(null);
                return !Aircraft(db.GetValue((StaticString)name.GetValue(order)));
            }
            var list=jobs.GetValue(q);
            var entries=(Array)data.GetValue(list);
            int n=(int)length.GetValue(list);
            var index=t.GetField("ConstructionIndex");
            if(index!=null) {
                int i=(int)index.GetValue(order);
                return i>=0 && i<n && !Aircraft((ConstructibleDefinition)definition.GetValue(entries.GetValue(i)));
            }
            var id=(ConstructionGUID)Field(t,"ConstructionGUID").GetValue(order);
            for(int i=0;i<n;i++) {
                var entry=entries.GetValue(i);
                if((ConstructionGUID)guid.GetValue(entry)==id)
                    return !Aircraft((ConstructibleDefinition)definition.GetValue(entry));
            }
            return false;
        }
        static void Validate(object __instance,object __0,ref bool __result) {
            if(__result) __result=Allowed(__instance,__0);
        }
        // Une réservation peut intervenir entre validation et débit.
        static bool Process(object __instance,object __0) => Allowed(__instance,__0);

        // Filtrer la valeur sur la pile. L'entrée, sa progression et ses échecs restent intacts.
        static ConstructionFailureFlags Pause(ConstructionFailureFlags flags,ConstructibleDefinition d,object q) =>
            Liaison.Active && flags==ConstructionFailureFlags.None && Aircraft(d) && Reserved(City(q))
                ? ConstructionFailureFlags.SettlementSpawnLocationIsOccupied : flags;
        static bool SkipStart(bool started,ConstructibleDefinition d,object q) =>
            started || (Liaison.Active && Aircraft(d) && Reserved(City(q)));
        static ConstructionFailureFlags PauseAuto(ConstructionFailureFlags flags,ConstructibleDefinition d,object city) =>
            Liaison.Active && flags==ConstructionFailureFlags.None && Aircraft(d) && Reserved(city)
                ? ConstructionFailureFlags.SettlementSpawnLocationIsOccupied : flags;

        static IEnumerable<CodeInstruction> Filter(IEnumerable<CodeInstruction> instructions,MethodBase __originalMethod) {
            var code=instructions.ToList();
            bool auto=__originalMethod.Name=="TurnEndedPass_UpdateAutoBuilders";
            bool start=__originalMethod.Name=="NotifyStartedConstruction";
            Type item=auto ? Sim("AutoBuilder") : job;
            var flag=Field(item,start ? "IsStarted" : "FailureFlags");
            int i=code.FindIndex(x=>x.LoadsField(flag));
            // Dans la passe automatique, seule la première lecture précède à la fois
            // l'investissement d'un tour et la livraison directe par AutoBuild.
            if(i<1 || code.Count(x=>x.LoadsField(flag))!=(auto ? 2 : 1)
                || (auto && __originalMethod.GetMethodBody().LocalVariables[3].LocalType!=Sim("Settlement")))
                throw new MissingMemberException(__originalMethod.Name+" / "+flag.Name);
            code.InsertRange(i+1,new[]{
                code[i-1].Clone(),
                new CodeInstruction(OpCodes.Ldfld,auto ? Field(item,"Definition") : definition),
                new CodeInstruction(auto ? OpCodes.Ldloc_3 : OpCodes.Ldarg_1),
                CodeInstruction.Call(typeof(Production),auto ? nameof(PauseAuto) : start ? nameof(SkipStart) : nameof(Pause))
            });
            return code;
        }
        internal static void Installer(Harmony h) {
            var check=new HarmonyMethod(typeof(Production),nameof(Validate));
            var process=new HarmonyMethod(typeof(Production),nameof(Process));
            foreach(var t in new[]{
                typeof(OrderEnqueueConstructible),typeof(OrderMinorBuildConstructible),
                typeof(OrderCompleteAvailableConstruction),typeof(OrderCompleteConstructionAt),
                typeof(OrderBuyoutAvailableConstruction),typeof(OrderBuyoutAvailableConstructionWithPopulation),
                typeof(OrderBuyoutConstructionAt),typeof(OrderBuyoutConstructionByGuid),
                typeof(OrderBuyoutConstructionWithPopulationAt),typeof(OrderBuyoutConstructionWithPopulationByGuid)
            }) {
                Field(t,"SettlementGUID");
                if(t.GetField("ConstructibleName")==null && t.GetField("ConstructionIndex")==null)
                    Field(t,"ConstructionGUID");
                h.Patch(Method(industry,"Validate"+t.Name,t),postfix:check);
                h.Patch(Method(industry,"Process"+t.Name,t),prefix:process);
            }
            var pause=new HarmonyMethod(typeof(Production),nameof(Filter));
            h.Patch(Method(industry,"InvestProductionFor",queue),transpiler:pause);
            h.Patch(Method(industry,"NotifyStartedConstruction",queue),transpiler:pause);
            h.Patch(Method(industry,"NotifyEndedConstruction",queue,typeof(int),job.MakeByRefType()),transpiler:pause);
            h.Patch(Method(Sim("DepartmentOfAutomation"),"TurnEndedPass_UpdateAutoBuilders",
                Sim("SimulationPasses+PassContext"),typeof(string)),transpiler:pause);
        }
    }
}
