using System;
using System.Collections.Generic;
using System.Linq;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;
using HarmonyLib;

namespace Concert {
    sealed partial class Native {
        internal static ConstructionFailureFlags TrainingFlags(ConstructionFailureFlags flags,int provider,
            ConstructibleDefinition definition,object empire){
            if(flags!=ConstructionFailureFlags.None || TrainingAllowed(true,provider,definition,empire))return flags;
            return ConstructionFailureFlags.ConstructionDisrupted;
        }
        internal static bool TrainingAllowed(bool native,int provider,ConstructibleDefinition definition,object empire){
            if(!native || provider<0 || empire==null)return native;
            return EmbassyQueue16.Allowed(native,definition is UnitDefinition,(int)index.GetValue(empire),provider,AgreementHeld);
        }
    }

    public sealed partial class Plugin {
        void HookEmbassyQueue(){
            var industry=Native.SimType("DepartmentOfIndustry");
            var queue=Native.SimType("ConstructionQueue");
            var job=Native.SimType("Construction");
            var pause=new HarmonyMethod(typeof(Plugin),nameof(ReadTrainingFlags));
            harmony.Patch(Native.Method(industry,"InvestProductionFor",queue),transpiler:pause);
            harmony.Patch(Native.Method(industry,"NotifyEndedConstruction",queue,typeof(int),job.MakeByRefType()),transpiler:pause);

            var order=new HarmonyMethod(typeof(Plugin),nameof(CheckTrainingOrder));
            foreach(var type in new[]{typeof(OrderBuyoutConstructionAt),typeof(OrderBuyoutConstructionByGuid),
                typeof(OrderBuyoutConstructionWithPopulationAt),typeof(OrderBuyoutConstructionWithPopulationByGuid),
                typeof(OrderCompleteConstructionAt)})
                harmony.Patch(Native.Method(industry,"Validate"+type.Name,type),transpiler:order);
        }

        // Read the same queue item as the engine. Clone only the loads, never
        // the labels. Nothing is written to the queue, the AI view or the save.
        static void InsertTrainingCheck(List<CodeInstruction> code,int after,CodeInstruction item,string check){
            var job=Native.SimType("Construction");
            var office=code.First(x=>x.IsLdarg(0));
            code.InsertRange(after+1,new[]{
                item.Clone(),CodeInstruction.LoadField(job,"ProvidedByOtherEmpireIndex"),
                item.Clone(),CodeInstruction.LoadField(job,"ConstructibleDefinition"),
                office.Clone(),CodeInstruction.LoadField(Native.SimType("DepartmentOfIndustry"),"majorEmpire"),
                CodeInstruction.Call(typeof(Native),check)
            });
        }

        // A temporary failure on the stack skips this entry and leaves the
        // remaining production available to the following orders in the queue.
        static IEnumerable<CodeInstruction> ReadTrainingFlags(IEnumerable<CodeInstruction> instructions){
            var code=instructions.ToList();
            var flags=AccessTools.Field(Native.SimType("Construction"),"FailureFlags");
            int at=code.FindIndex(x=>x.LoadsField(flags));
            if(at<1 || code.FindLastIndex(x=>x.LoadsField(flags))!=at)
                throw new MissingMemberException("Lecture des conditions de production");
            InsertTrainingCheck(code,at,code[at-1],nameof(Native.TrainingFlags));
            return code;
        }

        // In the verified build these five validators have one successful exit.
        // Narrow that exit only, before a buyout can spend money or population.
        static IEnumerable<CodeInstruction> CheckTrainingOrder(IEnumerable<CodeInstruction> instructions){
            var code=instructions.ToList();
            var definition=AccessTools.Field(Native.SimType("Construction"),"ConstructibleDefinition");
            int at=code.FindIndex(x=>x.LoadsField(definition));
            int success=code.Count-2;
            if(at<1 || at>=success || !code[success].LoadsConstant(1L))
                throw new MissingMemberException("Validation du rachat d’une unité");
            InsertTrainingCheck(code,success,code[at-1],nameof(Native.TrainingAllowed));
            return code;
        }
    }
}
