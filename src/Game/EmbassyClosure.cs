using System;
using System.Reflection;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Data.Simulation;

namespace Concert {
    sealed partial class Native {
        static class Termination {
            internal static readonly FieldInfo left=Field(Relation,"LeftAmbassy"),right=Field(Relation,"RightAmbassy");
            internal static readonly MethodInfo execute=Method(SimType("DiplomaticConsulatHelper"),
                "ExecuteConsulatAgreementAction",Major,Major,typeof(DiplomaticConsulatAgreement),typeof(ConsulatAgreementAction));
        }

        // A lost consulate has already removed all the effects of a frozen card.
        // Cancel still has to remove both signatures, publish the event and notify both sides.
        sealed class ClosingCard {
            internal object From,To;
            internal DiplomaticConsulatAgreement Kind;
            internal bool AlreadyRemoved,Consumed;
        }
        [ThreadStatic] static ClosingCard closingCard;
        internal static bool RemoveOnce(object from,object to,DiplomaticConsulatAgreement kind){
            var card=closingCard;
            if(card==null || !card.AlreadyRemoved || card.Consumed || card.Kind!=kind ||
                !ReferenceEquals(card.From,from) || !ReferenceEquals(card.To,to))return true;
            card.Consumed=true;
            return false;
        }

        internal int EndEmbassyAgreements(Records records){
            if(embargoPairs.Length==0 || !Plugin.EmbassyActive)return 0;
            if(closingCard!=null || records.Cash.Frozen || !ReferenceEquals(sandbox,Current) ||
                !MainTurn(sandbox) || Online(sandbox) || records.Turn!=Turn(sandbox))return 0;
            int closed=0;
            foreach(var pair in embargoPairs){
                if(!AgreementHeld(pair.A,pair.B))continue;
                object rel=RelationAt(pair.A,pair.B);
                if(rel==null || !ReferenceEquals(rel,pair.Forward) || !ReferenceEquals(rel,RelationAt(pair.B,pair.A)))
                    throw new InvalidOperationException("Relation d’ambassade incohérente");
                var cards=Embassy.read(rel);
                if(cards==null || cards.Length==0)continue;
                if(cards.Length!=AgreementGate.Count)throw new InvalidOperationException("Liste d’accords incompatible");
                for(int i=0;i<cards.Length;i++){
                    var proposal=(ConsulatAgreementPropositionInfo)Embassy.offer.GetValue(rel);
                    var state=cards[i].State;
                    int op=AgreementGate.Close(true,i,(int)state,(int)proposal.AgreementType,(int)proposal.Status);
                    if(op<0)continue;
                    bool refuse=op==(int)ConsulatAgreementAction.Refuse;
                    int actor=refuse?proposal.EmpireIndexWhoNeedToSign:pair.A;
                    if((actor!=pair.A && actor!=pair.B) || (int)cards[i].AgreementType!=i ||
                       (refuse && proposal.TurnWhenProposed<0) || !ReferenceEquals(cards,Embassy.read(rel)) ||
                       !ReferenceEquals(sandbox,Current) || !MainTurn(sandbox) || !AgreementHeld(pair.A,pair.B) ||
                       Entity(Termination.left.GetValue(rel))==null || Entity(Termination.right.GetValue(rel))==null)
                        throw new InvalidOperationException("Accord d’ambassade non vérifiable");
                    var item=new ClosingCard{From=At(actor),To=At(actor==pair.A?pair.B:pair.A),
                        Kind=(DiplomaticConsulatAgreement)i,AlreadyRemoved=state==ConsulatAgreementState.Frozen};
                    // Use the journal's generation guard to reject a save crossing a native change.
                    records.BeginPayment();
                    try{
                        closingCard=item;
                        Changed=true;
                        Termination.execute.Invoke(null,new object[]{item.From,item.To,item.Kind,(ConsulatAgreementAction)op});
                        if(cards[i].State!=ConsulatAgreementState.None || item.AlreadyRemoved!=item.Consumed ||
                           refuse && ((ConsulatAgreementPropositionInfo)Embassy.offer.GetValue(rel)).Status!=TreatyStatus.Refused)
                            throw new InvalidOperationException("Fin d’accord non confirmée");
                        if(!refuse)records.ConfirmCancellation(pair.A,pair.B,i,(int)state);
                        closed++;
                    }catch{
                        records.Cash.Frozen=true;
                        throw;
                    }finally{
                        closingCard=null;records.EndPayment();
                    }
                }
            }
            return closed;
        }
    }

    public sealed partial class Plugin {
        static bool RemoveEmbassyEffects(object __0,object __1,DiplomaticConsulatAgreement __2)=>
            Native.RemoveOnce(__0,__1,__2);
    }
}
