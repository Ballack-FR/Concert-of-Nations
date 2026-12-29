using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using CrisisInfo=Amplitude.Mercury.Simulation.CrisisInfo;
using CrisisVote=Amplitude.Mercury.Interop.InternationalCrisisVoteInfo;

namespace Concert {
    sealed partial class Native {
        // Keep optional bindings out of Native's initializer, including in base campaigns.
        static class RulingPool {
            internal static readonly FieldInfo service=Field(Sandbox,"InternationalAncillary"),
                unlocked=Field(service.FieldType,"IsCrisisVoteUnlocked"),
                votes=Field(service.FieldType,"CrisisVoteInfos"),entries=Field(votes.FieldType,"container");
        }
        static class RulingRelation {
            static readonly Type embassy=SimType("DiplomaticAmbassy");
            internal static readonly FieldInfo diplomacy=Field(Sandbox,"DiplomaticAncillary"),
                crisis=Field(Affairs.live.FieldType,"Crisis"),enforced=Field(Relation,"EmpireWhoNeedToAnswerEnforcedDemand"),
                attached=Field(Affairs.live.FieldType,"DiplomaticRelation"),
                left=Field(Relation,"LeftEmpireIndex"),right=Field(Relation,"RightEmpireIndex"),
                leftSide=Field(Relation,"LeftEmpire"),rightSide=Field(Relation,"RightEmpire"),
                link=Field(embassy,"DiplomaticRelation"),agency=Field(Affairs.foreign.FieldType,"Empire"),
                owner=Field(embassy,"MyEmpire"),peer=Field(embassy,"OtherEmpire"),opposite=Field(embassy,"OtherAmbassy"),
                ongoing=Field(embassy,"OnGoingDemands"),pool=Field(Affairs.foreign.FieldType,"DemandsAllocator"),
                demands=Field(pool.FieldType,"container"),religion=Field(Empire,"Religion"),faith=Field(SimType("Religion"),"Index");
            internal static readonly MethodInfo get=Method(diplomacy.FieldType,"GetRelationFor",typeof(int),typeof(int)),
                office=Method(Relation,"GetEmpireEmbassy",typeof(int)),
                ally=Method(SimType("DiplomaticGrievanceHelper"),"GetDiplomaticActionValidity",typeof(int),typeof(int),
                    typeof(DemandGain).MakeByRefType(),typeof(int).MakeByRefType()),
                valid=Method(SimType("DiplomaticGrievanceHelper"),"FillDiplomaticTermValidityArray",typeof(bool),
                    typeof(DemandGainType),typeof(DemandGain).MakeByRefType(),typeof(int),typeof(int),typeof(int).MakeByRefType());
        }

        internal RulingView[] ReadRulings(){
            try{
                if(!MainTurn(sandbox) || !ReferenceEquals(Current,sandbox) || Online(sandbox))return null;
                var phase=ReadSession().Congress;
                if(phase==CongressPhase.Unknown)return null;
                if(phase!=CongressPhase.Open)return new RulingView[0];
                var service=RulingPool.service.GetValue(null);
                if(!(bool)RulingPool.unlocked.GetValue(service))return new RulingView[0];
                var votes=(CrisisVote[])RulingPool.entries.GetValue(RulingPool.votes.GetValue(service));
                var result=new List<RulingView>();
                int now=Turn(sandbox);
                var seen=new bool[Count,Count];
                for(int slot=0;slot<votes.Length;slot++){
                    var vote=votes[slot];
                    if(!vote.IsValid())continue;
                    int a=vote.DeclaratorEmpireIndex,b=vote.TargetedEmpireIndex;
                    // The native consequence uses the first allocated vote for this pair,
                    // even if another matching slot is active, cancelled or answered.
                    if(vote.PoolAllocationIndex!=slot || a<0 || a>=Count || b<0 || b>=Count || a==b || seen[a,b])return null;
                    seen[a,b]=seen[b,a]=true;
                    switch(vote.CurrentState){
                        case CrisisVote.State.Active:
                        case CrisisVote.State.CancelledByDeclarator:
                        case CrisisVote.State.CancelledByTargeted:
                        case CrisisVote.State.CancelledByVassalizationChanged:continue;
                        case CrisisVote.State.EndedByAllEmpireVotes:
                        case CrisisVote.State.EndedByForce:
                        case CrisisVote.State.EndedByTimeout:break;
                        default:return null;
                    }
                    if(vote.TurnBegin<0 || vote.TurnBegin>now || vote.TurnEnd<vote.TurnBegin ||
                       vote.CurrentState==CrisisVote.State.EndedByTimeout && vote.TurnEnd>now ||
                       vote.MajorEmpireBallots==null || vote.MajorEmpireBallots.Length!=Count)return null;
                    foreach(var ballot in vote.MajorEmpireBallots)
                        if(ballot.SideWithEmpireIndex!=-1 && !vote.IsSide(ballot.SideWithEmpireIndex))return null;
                    int winner,loser;
                    vote.ComputeVoteResults(out winner,out loser);
                    if(!vote.IsBetweenEmpires(winner,loser) || !Enum.IsDefined(typeof(CrisisVote.LoserAction),vote.LoserActionChosen))return null;
                    var view=new RulingView{Pool=slot,Opened=vote.TurnBegin,Winner=winner,Loser=loser,Terms="",Block="",
                        Answered=vote.LoserActionChosen!=CrisisVote.LoserAction.None,
                        Accepted=vote.LoserActionChosen==CrisisVote.LoserAction.AcceptDemands};
                    // InternationalScreen_VoteDetail displays the voting empires on each side.
                    for(int i=0;i<Count;i++)
                        if(!vote.IsSide(i) && vote.MajorEmpireBallots[i].SideWithEmpireIndex==winner)view.Supporters|=1u<<i;
                    // Acceptance frees the demands. Never resolve their old indexes after a response.
                    if(!view.Answered){
                        if(!vote.IsWaitingForResultFromEmpire(loser) || vote.IsWaitingForResultFromEmpire(winner))return null;
                        if(!(bool)alive.GetValue(At(winner)) || !(bool)alive.GetValue(At(loser)))continue;
                        var row=RelationAt(loser,winner);
                        if(row!=null && (DiplomaticStateType)stance.GetValue(row)==DiplomaticStateType.War)continue;
                        try{view.Block=CheckRuling(vote,view,row);}
                        catch(Exception){view.Block="Dossier illisible";}
                        view.Ready=view.Block.Length==0 && view.Terms.Length!=0;
                    }
                    result.Add(view);
                }
                return result.ToArray();
            }catch(Exception){return null;}
        }

        string CheckRuling(CrisisVote vote,RulingView view,object row){
            int winner=view.Winner,loser=view.Loser;
            if(row==null || !ReferenceEquals(row,RelationAt(winner,loser)) ||
               !ReferenceEquals(row,RulingRelation.get.Invoke(RulingRelation.diplomacy.GetValue(null),new object[]{loser,winner})))
                return "Relation incertaine";
            int left=(int)RulingRelation.left.GetValue(row),right=(int)RulingRelation.right.GetValue(row);
            if(!vote.IsBetweenEmpires(left,right) || !ReferenceEquals(Entity(RulingRelation.leftSide.GetValue(row)),At(left)) ||
               !ReferenceEquals(Entity(RulingRelation.rightSide.GetValue(row)),At(right)))return "Parties incohérentes";
            var state=(DiplomaticStateType)stance.GetValue(row);
            object live=Affairs.live.GetValue(row);
            if(live==null || Affairs.war.IsInstanceOfType(live) || !ReferenceEquals(RulingRelation.attached.GetValue(live),row))
                return "État de la relation non confirmé";
            if(state!=DiplomaticStateType.Peace && state!=DiplomaticStateType.Alliance){
                view.Cause=RulingCause.Law;
                return "Statut de la relation • "+state;
            }
            // A consular ultimatum records a recipient, not a second list of claims.
            // Accept it only for the same loser and still verify BOTH embassies below.
            view.Enforced=(int)RulingRelation.enforced.GetValue(row);
            if(!view.SameRecipient){
                view.Cause=RulingCause.Other;
                return "Autre destinataire de la sommation";
            }
            var crisis=(CrisisInfo)RulingRelation.crisis.GetValue(live);
            if(crisis.InternationalCrisisWinnerEmpireIndex!=winner ||
               !crisis.HasWonInternationalCrisisVote(winner) || !crisis.HasLostInternationalCrisisVote(loser))
                return "Verdict non confirmé";

            var source=RulingRelation.office.Invoke(row,new object[]{winner});
            var target=RulingRelation.office.Invoke(row,new object[]{loser});
            if(!MatchesEmbassy(row,source,target,winner,loser) || !MatchesEmbassy(row,target,source,loser,winner))
                return "Ambassades incohérentes";
            // ProposeInternationalCrisisCompliance has already dismissed the loser's
            // claims. AcceptDemands would also dismiss any NEW ones and execute ALL
            // current demands of the winner, in embassy order.
            if(((OnGoingDemandCollection)RulingRelation.ongoing.GetValue(target)).DemandIndexesCount!=0){
                view.Cause=RulingCause.Other;
                return "Contre-demandes présentes";
            }
            view.Cause=RulingCause.Claims;
            var frozen=winner==vote.DeclaratorEmpireIndex?vote.DeclaratorOnGoingDemands:vote.TargetedOnGoingDemands;
            var current=(OnGoingDemandCollection)RulingRelation.ongoing.GetValue(source);
            int count=frozen.DemandIndexesCount;
            if(count<=0 || count!=current.DemandIndexesCount || frozen.DemandIndexes==null || current.DemandIndexes==null ||
               count>frozen.DemandIndexes.Length || count>current.DemandIndexes.Length)return "Exigences différentes";
            var pool=RulingRelation.pool.GetValue(Affairs.foreign.GetValue(At(winner)));
            var demands=(DiplomaticDemandInfo[])RulingRelation.demands.GetValue(pool);
            var used=new HashSet<int>();
            using(var bytes=new MemoryStream())
            using(var writer=new BinaryWriter(bytes)){
                writer.Write(vote.DeclaratorEmpireIndex);
                writer.Write(vote.TargetedEmpireIndex);
                writer.Write(vote.TurnEnd);
                writer.Write((int)vote.CurrentState);
                writer.Write(count);
                int territories=0;
                for(int i=0;i<count;i++){
                    int id=frozen.DemandIndexes[i];
                    if(id!=current.DemandIndexes[i] || id<0 || id>=demands.Length || !used.Add(id))return "Liste modifiée";
                    var d=demands[id];
                    if(d.PoolAllocationIndex!=id || d.MyEmpireIndex!=winner || d.OtherEmpireIndex!=loser ||
                       d.CreationTurn<0 || d.CreationTurn>view.Opened || d.GrievanceCount<=0)return "Exigence remplacée";
                    if(!ReadTerm(d,writer,ref territories,view,i))return "Exigence non applicable • "+d.DemandGainType;
                }
                writer.Flush();
                using(var sha=SHA256.Create())view.Terms=BitConverter.ToString(sha.ComputeHash(bytes.ToArray())).Replace("-","");
            }
            var flags=(DiplomaticActionFailureFlags)Affairs.flags.Invoke(Affairs.foreign.GetValue(At(loser)),
                new object[]{winner,DiplomaticAction.AcceptDemands});
            if(flags==DiplomaticActionFailureFlags.None){view.Cause=RulingCause.None;return "";}
            var reply=DiplomaticActionFailureFlags.AnswerPropositionFirst|DiplomaticActionFailureFlags.AnswerAgreementFirst|
                DiplomaticActionFailureFlags.AnswerConsulatAgreementFirst;
            view.Cause=(flags&reply)!=0?RulingCause.Other:RulingCause.Law;
            return "Acceptation indisponible • "+flags;
        }

        bool MatchesEmbassy(object row,object office,object opposite,int owner,int other){
            var empire=At(owner);
            return office!=null && ReferenceEquals(Entity(RulingRelation.link.GetValue(office)),row) &&
                ReferenceEquals(RulingRelation.agency.GetValue(Affairs.foreign.GetValue(empire)),empire) &&
                ReferenceEquals(Entity(RulingRelation.owner.GetValue(office)),empire) &&
                ReferenceEquals(Entity(RulingRelation.peer.GetValue(office)),At(other)) &&
                ReferenceEquals(Entity(RulingRelation.opposite.GetValue(office)),opposite);
        }

        bool ReadTerm(DiplomaticDemandInfo d,BinaryWriter writer,ref int territories,RulingView view,int position){
            int beneficiary=d.MyEmpireIndex,religion=-1;
            var gain=d.DemandGain;
            switch(d.DemandGainType){
                case DemandGainType.Money:
                case DemandGainType.Territory:
                case DemandGainType.ForceCivic:
                    if(d.OriginalVictimIndex>=0){
                        beneficiary=d.OriginalVictimIndex;
                        if(beneficiary>=Count || beneficiary==d.OtherEmpireIndex || !(bool)alive.GetValue(At(beneficiary)))return false;
                    }
                    break;
                case DemandGainType.ForceReligion:
                    // This obligation follows the beneficiary's current religion.
                    religion=(int)RulingRelation.faith.GetValue(Entity(RulingRelation.religion.GetValue(At(beneficiary))));
                    if(religion<0)return false;
                    break;
                case DemandGainType.DiplomaticAction:
                    // A nested action must neither declare war nor accept another set of demands.
                    var action=(DiplomaticAction)gain.GainParam;
                    if(!Enum.IsDefined(typeof(DiplomaticAction),action) || action==DiplomaticAction.Count ||
                       action==DiplomaticAction.DeclareForcedWar || action==DiplomaticAction.DeclareFormalWar ||
                       action==DiplomaticAction.DeclareSurpriseWar || action==DiplomaticAction.AcceptDemands)return false;
                    break;
                default:return false;
            }
            // The UI's Validity and ConversionValidityGain are projections. For the
            // ally clause only, mirror ApplyDiplomaticAction's predicate, including its
            // out parameter. No target, no acceptance. OtherAcceptMyDemands owns any
            // compensation, exactly as with the standard button. Never pay it here.
            if(!d.IsAllocated)return false;
            if(d.DemandGainType==DemandGainType.DiplomaticAction &&
               (DiplomaticAction)gain.GainParam==DiplomaticAction.AllowToForceOtherToSurrenderToAlly){
                if(d.GrievanceType!=DiplomaticGrievanceType.AtWarWithAlly ||
                   d.Category!=DiplomaticGrievanceCategory.Intervention || position>=32)return false;
                object[] test={beneficiary,d.OtherEmpireIndex,gain,-1};
                bool applicable=(bool)RulingRelation.ally.Invoke(null,test);
                int third=(int)test[3];
                if(!RulingView.ResolvedAlly(view.Winner,view.Loser,third,Count,
                    third>=0 && third<Count && (bool)alive.GetValue(At(third))))return false;
                if(!applicable)view.Compensation|=1u<<position;
            }else{
                object[] args={d.IsAllocated,d.DemandGainType,gain,beneficiary,d.OtherEmpireIndex,territories};
                if(!(bool)RulingRelation.valid.Invoke(null,args))return false;
                territories=(int)args[5];
            }
            writer.Write(d.PoolAllocationIndex);writer.Write(d.CreationTurn);
            writer.Write(d.MyEmpireIndex);writer.Write(d.OtherEmpireIndex);
            writer.Write(d.OriginalOffenderIndex);writer.Write(d.OriginalVictimIndex);
            writer.Write((int)d.GrievanceType);writer.Write((int)d.Category);writer.Write(d.GrievanceCount);
            writer.Write((int)d.DemandGainType);writer.Write(gain.GainGuid);writer.Write(gain.GainParam);
            writer.Write(gain.GainParamName.ToString());writer.Write(religion);
            writer.Write(d.OverrideTitleKey!=null);
            if(d.OverrideTitleKey!=null)writer.Write(d.OverrideTitleKey);
            writer.Write(d.Validity);writer.Write(d.ConversionValidityGain.Raw);
            return true;
        }
    }
}
