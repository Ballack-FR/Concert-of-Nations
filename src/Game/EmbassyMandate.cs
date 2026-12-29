using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using HarmonyLib;

namespace Concert {
    sealed partial class Native {
        static class Embassy {
            internal static readonly FieldInfo offer=Field(Relation,"CurrentConsulatAgreementProposition"),
                agreements=Field(Relation,"ConsulatAgreementInfosPerAgreement");
            internal static readonly AccessTools.FieldRef<object,ConsulatAgreementInfo[]> read=
                AccessTools.FieldRefAccess<ConsulatAgreementInfo[]>(Relation,agreements.Name);
            internal static readonly MethodInfo dirty=Method(SimType("DiplomaticConsulatHelper"),"Dirty"),
                industry=Method(Ground.works,"SetEmpireAvailableConstructionsDirty");
        }

        // The list is published by the council in UpdateTrade, on the sandbox thread.
        // Only the native cancellation in EndEmbassyAgreements changes signatures.
        internal static bool AgreementHeld(int a,int b){
            var box=Restrictions.Owner;
            return embargoPairs.Length!=0 && Plugin.EmbassyActive && box!=null && Restrictions.List.Length!=0 &&
                OnThread(box) && ReferenceEquals(box,Current) &&
                !Online(box) && ConventionHold.Applies(Restrictions.List,Turn(box),a,b);
        }
        internal static FieldInfo AgreementsField=>Embassy.agreements;
        // Some callers synchronize a city cursor or AI view. Publish an immutable
        // set of actual relation references. Never dereference a simulation agency
        // or a mutable journal on a presentation/worker thread.
        sealed class EmbargoPair {
            internal readonly int A,B;
            internal readonly object Forward,Reverse;
            internal EmbargoPair(Native n,int a,int b){
                A=a;B=b;Forward=n.RelationAt(a,b);Reverse=n.RelationAt(b,a);
            }
            internal bool Matches(int a,int b)=>(a==A && b==B) || (a==B && b==A);
        }
        static volatile EmbargoPair[] embargoPairs=Array.Empty<EmbargoPair>();
        [ThreadStatic] static ConsulatAgreementInfo[] agreementView;
        internal static void ClearEmbassies()=>embargoPairs=Array.Empty<EmbargoPair>();
        internal static ConsulatAgreementInfo[] ReadAgreements(object relation,int card){
            var original=Embassy.read(relation);
            if(original==null || card>=original.Length || original[card].State!=ConsulatAgreementState.Accepted ||
               !Plugin.EmbassyActive)return original;
            foreach(var pair in embargoPairs){
                if(!ReferenceEquals(relation,pair.Forward) && !ReferenceEquals(relation,pair.Reverse))continue;
                var box=Restrictions.Owner;
                if(box==null || Online(box) || OnThread(box) && !AgreementHeld(pair.A,pair.B))return original;
                // Each consumer immediately reads a single state. No reference is
                // retained by the game. Keep the scratch array local to that thread.
                var copy=agreementView;
                if(copy==null || copy.Length!=original.Length)agreementView=copy=new ConsulatAgreementInfo[original.Length];
                Array.Copy(original,copy,original.Length);
                copy[card].State=(ConsulatAgreementState)AgreementGate.Effective(true,card,(int)original[card].State);
                return copy;
            }
            return original;
        }
        internal static void EmbassyFlags(object me,object other,DiplomaticConsulatAgreement kind,
            ConsulatAgreementAction action,ref ConsulatActionFailureFlags flags){
            if(!Plugin.EmbassyActive || Restrictions.Owner==null || !OnThread(Restrictions.Owner) ||
                !ReferenceEquals(Restrictions.Owner,Current) || Online(Restrictions.Owner) ||
                !Major.IsInstanceOfType(me) || !Major.IsInstanceOfType(other))return;
            int a=(int)index.GetValue(me),b=(int)index.GetValue(other);
            // Accept and counter also use the outstanding proposal, even if a stale
            // order names another card. Never obstruct refusal or cancellation.
            int pending=-1;
            if(action==ConsulatAgreementAction.Accept || action==ConsulatAgreementAction.Counter){
                var relation=((Array)relations.GetValue(me)).GetValue(b);
                if(relation==null)return;
                var proposal=(ConsulatAgreementPropositionInfo)Embassy.offer.GetValue(relation);
                pending=(int)proposal.AgreementType;
                var cards=Embassy.read(relation);
                int entry=(int)kind;
                if(cards==null || entry<0 || entry>=cards.Length || proposal.EmpireIndexWhoNeedToSign!=a ||
                   !AgreementGate.CanAnswer(entry,pending,(int)proposal.Status,(int)cards[entry].State))
                    flags|=ConsulatActionFailureFlags.NoAgreementInProposition;
            }
            if(AgreementHeld(a,b) && AgreementGate.Locked(true,(int)kind,(int)action,pending))
                flags|=ConsulatActionFailureFlags.ActionLocked;
        }

        void RefreshEmbassies(Rule[] rules){
            var next=new List<EmbargoPair>();
            int turnNow=Turn(sandbox);
            foreach(var rule in rules){
                int a=rule.Issuer,b=rule.Target;
                if(rule.Id>=0 || rule.Mask!=3 || !ConventionHold.Applies(rules,turnNow,a,b) ||
                   next.Any(x=>x.Matches(a,b)))continue;
                next.Add(new EmbargoPair(this,a,b));
            }
            var previous=embargoPairs;
            if(previous.Length==next.Count && previous.All(x=>next.Any(y=>
                x.Matches(y.A,y.B) && ReferenceEquals(x.Forward,y.Forward) && ReferenceEquals(x.Reverse,y.Reverse))))return;
            embargoPairs=next.ToArray();
            var touched=new HashSet<int>();
            foreach(var pair in previous.Concat(next)){touched.Add(pair.A);touched.Add(pair.B);}
            foreach(int i in touched){
                if(i<0 || i>=Count || !(bool)alive.GetValue(At(i)))continue;
                var office=Ground.industry.GetValue(At(i));
                if(office!=null)Embassy.industry.Invoke(office,null);
            }
            Embassy.dirty.Invoke(null,null);
        }
    }

    public sealed partial class Plugin {
        internal static bool EmbassyActive {
            get{
                var p=live;
                return !ReferenceEquals(p,null) && p.ready && p.fault==null;
            }
        }
        void HookEmbassy(){
            var major=Native.SimType("MajorEmpire");
            if(!MatchingEmbassyEnums())throw new InvalidOperationException("Identifiants des accords d’ambassade");
            Hook(Native.SimType("DiplomaticConsulatHelper"),"RemoveConsulatAgreementEffects",
                new[]{major,major,typeof(DiplomaticConsulatAgreement)},nameof(RemoveEmbassyEffects),null);
            Hook(Native.SimType("DiplomaticConsulatHelper"),"GetConsulatAgreementFailureFlags",
                new[]{major,major,typeof(DiplomaticConsulatAgreement),typeof(ConsulatAgreementAction)},null,nameof(GuardEmbassy));
            var arms=Native.Method(Native.SimType("ConstructibleHelper"),"CheckProvidedByOtherEmpire",
                typeof(ConstructibleDefinition),Native.SimType("Empire"),typeof(int).MakeByRefType());
            var cooperation=Native.Method(Native.SimType("SimulationEventEffect_AddOrRemoveLeverage"),"Apply",
                Native.SimType("ISimulationEventProcessor"),typeof(bool),typeof(object));
            harmony.Patch(arms,transpiler:new HarmonyMethod(typeof(Plugin),nameof(ReadArmsAgreement)));
            harmony.Patch(cooperation,transpiler:new HarmonyMethod(typeof(Plugin),nameof(ReadDiplomaticAgreement)));
        }
        static bool MatchingEmbassyEnums()=>
            (int)DiplomaticConsulatAgreement.BuildOtherEmblematicUnit==AgreementGate.Arms &&
            (int)DiplomaticConsulatAgreement.ShareDiplomatVision==AgreementGate.Cooperation &&
            (int)ConsulatAgreementState.Accepted==AgreementGate.Accepted && (int)ConsulatAgreementState.Frozen==AgreementGate.Frozen &&
            (int)ConsulatAgreementAction.Propose==0 && (int)ConsulatAgreementAction.Accept==1 &&
            (int)ConsulatAgreementAction.Counter==2 && (int)ConsulatAgreementAction.Refuse==3 && (int)ConsulatAgreementAction.Cancel==4;
        static void GuardEmbassy(object __0,object __1,DiplomaticConsulatAgreement __2,ConsulatAgreementAction __3,
            ref ConsulatActionFailureFlags __result)=>Native.EmbassyFlags(__0,__1,__2,__3,ref __result);

        static ConsulatAgreementInfo[] ArmsAgreements(object relation)=>Native.ReadAgreements(relation,AgreementGate.Arms);
        static ConsulatAgreementInfo[] CooperationAgreements(object relation)=>Native.ReadAgreements(relation,AgreementGate.Cooperation);
        static IEnumerable<CodeInstruction> ReadArmsAgreement(IEnumerable<CodeInstruction> instructions)=>
            FilterAgreementRead(instructions,AgreementGate.Arms,nameof(ArmsAgreements));
        static IEnumerable<CodeInstruction> ReadDiplomaticAgreement(IEnumerable<CodeInstruction> instructions)=>
            FilterAgreementRead(instructions,AgreementGate.Cooperation,nameof(CooperationAgreements));

        // Replace a single read with another read of the same type. The original loop,
        // comparison, all prerequisites and iteration over other suppliers are preserved.
        static IEnumerable<CodeInstruction> FilterAgreementRead(IEnumerable<CodeInstruction> instructions,
            int card,string reader){
            var code=instructions.ToList();
            var state=AccessTools.Field(typeof(ConsulatAgreementInfo),"State");
            int found=-1;
            for(int i=0;i+4<code.Count;i++){
                if(!code[i].LoadsField(Native.AgreementsField) || !code[i+1].LoadsConstant((long)card) ||
                   !Equals(code[i+2].operand,typeof(ConsulatAgreementInfo)) || !code[i+3].LoadsField(state) ||
                   !code[i+4].LoadsConstant((long)ConsulatAgreementState.Accepted))continue;
                if(found>=0)throw new InvalidOperationException("Lecture d’accord ambiguë • "+reader);
                found=i;
            }
            if(found<0)throw new MissingMemberException("Lecture d’accord absente • "+reader);
            var call=CodeInstruction.Call(typeof(Plugin),reader);
            code[found]=call.MoveLabelsFrom(code[found]).MoveBlocksFrom(code[found]);
            return code;
        }
    }
}
