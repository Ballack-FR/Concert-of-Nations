using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.UI;
using HarmonyLib;

namespace Concert {
    public sealed partial class Plugin {
        void HookAuraRows102(){
            var civic=AuraPanel102(typeof(InternationalScreen_CivicVotePanel),typeof(InternationalSnapshot.Data),
                typeof(InternationalCivicVoteInfo).MakeByRefType());
            var crisis=AuraPanel102(typeof(InternationalScreen_CrisisVotePanel),
                typeof(InternationalCrisisVoteInfo).MakeByRefType(),typeof(ArrayWithFrame<Amplitude.FixedPoint>).MakeByRefType());
            harmony.Patch(civic,transpiler:new HarmonyMethod(typeof(Plugin),nameof(AuraCivicRows102)));
            harmony.Patch(crisis,transpiler:new HarmonyMethod(typeof(Plugin),nameof(AuraCrisisRows102)));
        }
        static MethodInfo AuraPanel102(Type panel,params Type[] args){
            var method=AccessTools.DeclaredMethod(panel,"RefreshMemberItems",args);
            if(method==null || method.IsStatic || method.ReturnType!=typeof(void) ||
               !method.GetParameters().Select(p=>p.ParameterType).SequenceEqual(args))
                throw new MissingMethodException(panel.FullName,"RefreshMemberItems");
            return method;
        }
        static IEnumerable<CodeInstruction> AuraCivicRows102(IEnumerable<CodeInstruction> instructions)=>
            AuraRows102(instructions,typeof(InternationalCivicVoteInfo),2,8,nameof(CivicRow102));
        static IEnumerable<CodeInstruction> AuraCrisisRows102(IEnumerable<CodeInstruction> instructions)=>
            AuraRows102(instructions,typeof(InternationalCrisisVoteInfo),1,6,nameof(CrisisRow102));

        static Amplitude.FixedPoint CivicRow102(ref EmpireInfo info,int empire,ref InternationalCivicVoteInfo vote)=>
            vote.IsActive()?AuraRow102(info.SwayStock,empire,vote.TurnBegin):info.SwayStock;
        static Amplitude.FixedPoint CrisisRow102(ref EmpireInfo info,int empire,ref InternationalCrisisVoteInfo vote)=>
            vote.IsActive()?AuraRow102(info.SwayStock,empire,vote.TurnBegin):info.SwayStock;

        // Both existing panels load the member address, stock and conversion. Replace
        // just the last two reads with a shorter expression returning the same FixedPoint.
        // Clone the actual empire index (laws are sorted) and the existing vote argument.
        static IEnumerable<CodeInstruction> AuraRows102(IEnumerable<CodeInstruction> instructions,Type vote,int arg,int index,string reader){
            var code=instructions.ToList();
            var stock=AccessTools.Field(typeof(EmpireInfo),"SwayStock");
            var ballots=AccessTools.Field(vote,"MajorEmpireBallots");
            int read=code.FindIndex(x=>x.LoadsField(stock));
            int array=code.FindIndex(x=>Equals(x.operand,typeof(EmpireInfo)));
            if(array<1 || array!=code.FindLastIndex(x=>Equals(x.operand,typeof(EmpireInfo))) ||
               read<=array+5 || read+1>=code.Count || read!=code.FindLastIndex(x=>x.LoadsField(stock)) ||
               !code[read-5].IsLdarg(arg) || !code[read-4].LoadsField(ballots) ||
               (code[array-1].operand is LocalVariableInfo member?member.LocalIndex:Convert.ToInt32(code[array-1].operand))!=index ||
               !(code[read+1].operand is MethodInfo convert) || convert.DeclaringType!=typeof(Amplitude.FixedPoint) ||
               convert.Name!="op_Implicit" || convert.ReturnType!=typeof(Amplitude.FixedPoint) ||
               !convert.GetParameters().Select(p=>p.ParameterType).SequenceEqual(new[]{typeof(int)}))
                throw new InvalidOperationException("Lecture du poids de vote incompatible • "+vote.Name);
            code[read]=code[array-1].Clone().MoveLabelsFrom(code[read]).MoveBlocksFrom(code[read]);
            code[read+1]=CodeInstruction.Call(typeof(Plugin),reader).MoveLabelsFrom(code[read+1]).MoveBlocksFrom(code[read+1]);
            code.Insert(read+1,code[read-5].Clone());
            return code;
        }
    }
}
