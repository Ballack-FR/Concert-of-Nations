using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury.Interop;
using HarmonyLib;

namespace Concert {
    sealed partial class Native {
        internal static FieldInfo AuraStock102=>Field(Major,"SwayStock");
        internal int AuraBase102(int who)=>(int)((Property)AuraStock102.GetValue(At(who))).Value;
    }
    public sealed partial class Plugin {
        volatile Aura102 aura102;
        bool auraReady102;
        void HookAura102(){
            try{
                var service=Native.SimType("InternationalAncillary");
                harmony.Patch(Native.Method(service,"SetActiveCivicVoteMajorEmpireChoice",typeof(int),typeof(int)),
                    transpiler:new HarmonyMethod(typeof(Plugin),nameof(LawWeight102)));
                harmony.Patch(Native.Method(service,"SetCrisisVoteMajorEmpireSide",typeof(int),typeof(int),typeof(bool)),
                    transpiler:new HarmonyMethod(typeof(Plugin),nameof(CrisisWeight102)));
                HookAuraRows102();
                auraReady102=true;
                Logger.LogInfo("CONCERT AURA • Lois et crises • calcul et affichage raccordés");
            }catch(Exception e){
                Logger.LogWarning("CONCERT AURA • poids natif conservé • "+e.GetBaseException().Message);
            }
        }
        static IEnumerable<CodeInstruction> LawWeight102(IEnumerable<CodeInstruction> instructions)=>
            Weight102(instructions,typeof(InternationalCivicVoteInfo),1);
        static IEnumerable<CodeInstruction> CrisisWeight102(IEnumerable<CodeInstruction> instructions)=>
            Weight102(instructions,typeof(InternationalCrisisVoteInfo),2);

        // Reuse the read of the current vote, never re-run the method advancing a vote.
        // The build checks both read sequences and all branch targets against the game.
        static IEnumerable<CodeInstruction> Weight102(IEnumerable<CodeInstruction> instructions,Type info,int voter){
            var code=instructions.ToList();
            var ballots=AccessTools.Field(info,"MajorEmpireBallots");
            var vote=AccessTools.Method(ballots.FieldType.GetElementType(),"Vote",new[]{typeof(int),typeof(FixedPoint)});
            var stock=Native.AuraStock102;
            var read=AccessTools.PropertyGetter(stock.FieldType,"Value");
            int entry=code.FindIndex(x=>x.LoadsField(ballots)),end=code.FindIndex(x=>x.Calls(vote));
            if(entry<9 || end!=entry+7 || entry!=code.FindLastIndex(x=>x.LoadsField(ballots)) ||
               end!=code.FindLastIndex(x=>x.Calls(vote)) || !code[end-2].LoadsField(stock,true) ||
               !code[end-1].Calls(read) || read.ReturnType!=typeof(FixedPoint) || !code[entry+1].IsLdarg(voter))
                throw new MissingMemberException(info.Name+" • bulletin incompatible");
            var args=new List<CodeInstruction>{code[entry+1].Clone()};
            if(voter==1){
                // Read the same civic vote at the already computed session index.
                if(!code[entry-9].IsLdarg(0) || !(code[entry-8].operand is FieldInfo civic) || civic.Name!="CivicVoteInfos" ||
                   !code[entry-8].LoadsField(civic,true) || !(code[entry-7].operand is FieldInfo data) ||
                   !code[entry-7].LoadsField(data) || data.FieldType!=info.MakeArrayType() || !Equals(code[entry-5].operand,info))
                    throw new MissingMemberException("Lecture du scrutin de loi");
                for(int i=entry-9;i<=entry-5;i++)args.Add(code[i].Clone());
            }else args.Add(code[entry-1].Clone()); // current crisis reference
            args.Add(CodeInstruction.LoadField(info,"TurnBegin"));
            args.Add(CodeInstruction.Call(typeof(Plugin),nameof(AuraVote102)));
            code.InsertRange(end,args);
            return code;
        }
        static FixedPoint AuraVote102(FixedPoint stock,int empire,int opened){
            var p=live;
            if(ReferenceEquals(p,null) || !p.ready || !p.auraReady102 || p.fault!=null)return stock;
            try{
                var book=p.aura102;
                var box=p.owner;
                if(book==null || !Native.OnThread(box) || !ReferenceEquals(Native.Current,box) || Native.Online(box) ||
                   p.state==null || p.state.Cash.Frozen || opened>Native.Turn(box))return stock;
                int extra=book.Extra((int)stock,empire,opened);
                if(extra<=0 || stock.Raw+1000L*extra>int.MaxValue)return stock;
                var weight=stock+(FixedPoint)extra;
                p.Logger.LogInfo("CONCERT AURA • T"+opened+" • empire "+empire+" • "+stock+" + "+extra+" = "+weight);
                return weight;
            }catch(Exception){return stock;}
        }
        static int AuraRow102(int stock,int empire,int opened){
            var p=live;
            if(ReferenceEquals(p,null) || !p.ready || !p.auraReady102 || p.fault!=null)return stock;
            var ticket=p.permit;
            var book=p.aura102;
            if(ticket==null || !p.HudSolo144() || !ticket.Shows(p.panel) || book==null || opened>ticket.Turn)return stock;
            return stock+book.Extra(stock,empire,opened);
        }
        void PublishAura102(Panel report,Native bank,bool changed){
            if(!auraReady102 || report.Chamber!=CongressPhase.Open && report.Chamber!=CongressPhase.Waiting){
                aura102=null;
                return;
            }
            if(state.AuraSince<0)state.AuraSince=state.Turn;
            if(changed || aura102==null)aura102=new Aura102(state);
            if(report.Chamber!=CongressPhase.Open)return;
            report.AuraBase=bank.AuraBase102(report.Who);
            report.AuraBonus=aura102.Extra(report.AuraBase,report.Who,report.Turn+1);
        }
    }
}
