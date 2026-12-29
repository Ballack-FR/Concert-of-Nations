using System;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury.Interop;
using Math=System.Math;

namespace Concert {
    sealed partial class Native {
        static class Claims {
            static readonly Type embassy=SimType("DiplomaticAmbassy");
            static readonly MethodInfo get=Method(Relation,"GetEmpireEmbassy",typeof(int)),
                mutual=Method(Relation,"HasDemandsAgainstMe",typeof(int));
            static readonly FieldInfo collection=Field(embassy,"OnGoingDemands"),
                number=Field(collection.FieldType,"DemandIndexesCount"),indices=Field(collection.FieldType,"DemandIndexes"),
                pool=Field(Affairs.foreign.FieldType,"DemandsAllocator"),entries=Field(pool.FieldType,"container"),
                score=Field(embassy,"EmpireMoral"),support=Field(score.FieldType,"Moral"),
                required=Field(embassy,"DeclareFormalWarMoralThreshold");
            static Stake TypeOf(DiplomaticDemandInfo info){
                if(info.DemandGainType==DemandGainType.Territory || info.Category==DiplomaticGrievanceCategory.Border)return Stake.Territory;
                if(info.Category==DiplomaticGrievanceCategory.Aggression)return Stake.Security;
                if(info.Category==DiplomaticGrievanceCategory.Intervention)return Stake.Ally;
                if(info.Category==DiplomaticGrievanceCategory.Ideological || info.Category==DiplomaticGrievanceCategory.Religious)return Stake.Principle;
                return Stake.Reparation;
            }
            internal static Dispute Read(object e,object row,int actor,int other){
                if(row==null || Convert.ToInt32(stance.GetValue(row))!=2)return null;
                object[] seat={actor};
                var chamber=get.Invoke(row,seat);
                if(chamber==null)throw new InvalidOperationException("Ambassade indisponible");
                object list=collection.GetValue(chamber);
                int n=(int)number.GetValue(list);
                if(n==0)return null;
                if(n<0)throw new InvalidOperationException("Décompte des demandes");
                int[] keys=(int[])indices.GetValue(list);
                var items=(DiplomaticDemandInfo[])entries.GetValue(pool.GetValue(Affairs.foreign.GetValue(e)));
                if(keys==null || items==null || n>keys.Length)throw new InvalidOperationException("Demandes indisponibles");
                // The pool is reused. Pair each slot with its creation turn and both owners.
                int best=-1;
                for(int k=0;k<n;k++){
                    int id=keys[k];
                    if(id<0 || id>=items.Length)throw new InvalidOperationException("Demande introuvable");
                    var value=items[id];
                    if(value.PoolAllocationIndex!=id || value.MyEmpireIndex!=actor || value.OtherEmpireIndex!=other ||
                       value.CreationTurn<0 || value.GrievanceCount<=0)throw new InvalidOperationException("Demande incohérente");
                    if(best<0 || value.CreationTurn<items[best].CreationTurn ||
                       value.CreationTurn==items[best].CreationTurn && id<best)best=id;
                }
                var issue=items[best];
                var floor=((Property)required.GetValue(chamber)).Value.Raw;
                return new Dispute{Id=best,Created=issue.CreationTurn,Kind=TypeOf(issue),Claims=n,
                    Support=((FixedPoint)support.GetValue(score.GetValue(chamber))).Raw/1000,
                    Minimum=(int)Math.Ceiling(floor/1000m),Mutual=(bool)mutual.Invoke(row,seat)};
            }
        }
        internal string ReadError;
        object RelationAt(int actor,int other)=>((Array)relations.GetValue(At(actor))).GetValue(other);
        Dispute Demand(int i,int j)=>Claims.Read(At(i),RelationAt(i,j),i,j);
        bool Pending(int i,int j)=>Arbitration.Active(RelationAt(i,j));
        void ObserveDiplomacy(Frame w){
            w.Rules=ReadSession();
            int unreadable=w.ReadClaims(Demand,Pending);
            if(unreadable>0)ReadError="Revendications indisponibles • "+unreadable;
        }
        bool CheckClaim(Tension t){
            if(t==null || !MainTurn(sandbox) || !ReferenceEquals(sandbox,Current) || Online(sandbox) ||
               Local(sandbox)==t.Actor || t.Actor==t.Target || t.Actor<0 || t.Target<0 || t.Actor>=Count || t.Target>=Count)return false;
            object e=At(t.Actor),peer=At(t.Target);
            if((bool)human.GetValue(e,null) || !(bool)alive.GetValue(e) || !(bool)alive.GetValue(peer))return false;
            if(Convert.ToInt32(stance.GetValue(((Array)relations.GetValue(peer)).GetValue(t.Actor)))!=2)return false;
            try{
                var rules=ReadSession();
                if(rules.Peaceful)return false;
                var issue=rules.Check(Demand(t.Actor,t.Target),t.Actor,t.Target,Pending);
                return t.Same(issue) && issue.Actionable(Turn(sandbox));
            }catch(Exception){return false;}
        }
    }
}
