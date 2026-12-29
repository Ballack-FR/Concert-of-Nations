using System;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Renderers;
using Agreement=Amplitude.Mercury.Data.Simulation.DiplomaticConsulatAgreement;
using AgreementItem=Amplitude.Mercury.UI.DiplomaticConsulatPanel_AgreementItem;

namespace Concert {
    public sealed partial class Plugin {
        void HookEmbassyPanel(){
            Hook(typeof(AgreementItem),"ComputeAgreementState",new[]{
                typeof(ConsulatAgreementInfo).MakeByRefType(),typeof(ConsulatAgreementPropositionInfo).MakeByRefType(),
                typeof(ConsulatActionFailureFlags),typeof(bool).MakeByRefType()},null,nameof(EmbassyCardState));
            Hook(typeof(DiplomaticConsulatPanel),"RefreshNow",Type.EmptyTypes,null,nameof(EmbassyControls));
        }

        bool EmbassySuspended(ConsulatCursorSnapshot.Data view){
            var p=panel;
            var seat=permit;
            if(!ready || fault!=null || !HudSolo144() || view==null || !EmbassyPanel16.Suspended(p,seat,view.OtherEmpireIndex))return false;
            var game=Snapshots.GameSnapshot?.PresentationData;
            var pair=Snapshots.DiplomaticCursorSnapshot?.PresentationData;
            // ConsulatCursorSnapshot.Synchronize copies the partner but not the local seat.
            return game!=null && game.GameID==seat.Id && game.CurrentTurn==p.Turn &&
                game.LocalEmpireInfo.EmpireIndex==p.Who && pair!=null && pair.MyEmpireIndex==p.Who &&
                pair.OtherEmpireIndex==view.OtherEmpireIndex && LiveContact(p,pair.OtherEmpireIndex);
        }

        // Change only the style returned for this item. Both Active and Frozen
        // keep the native interaction rules, including the option to cancel.
        static void EmbassyCardState(AgreementItem __instance,ref AgreementItem.AgreementState __result){
            var plugin=live;
            if(plugin==null || __result!=AgreementItem.AgreementState.Active)return;
            int kind=(int)__instance.AgreementType;
            if(AgreementGate.Effective(true,kind,AgreementGate.Accepted)==AgreementGate.Frozen &&
                plugin.EmbassySuspended(Snapshots.ConsulatCursorSnapshot?.PresentationData))
                __result=AgreementItem.AgreementState.Frozen;
        }

        // RefreshNow restores the native label and all four buttons after every
        // selection. Never edit the shared proposal flags or the other cards.
        static void EmbassyControls(Agreement ___selectedAgreement,UIButton ___proposeAgreementButton,
            UIButton ___acceptAgreementButton,UILabel ___agreementDetailLabel){
            var plugin=live;
            if(plugin==null || !AgreementGate.Locked(true,(int)___selectedAgreement,(int)ConsulatAgreementAction.Propose,-1))return;
            var view=Snapshots.ConsulatCursorSnapshot?.PresentationData;
            if(!plugin.EmbassySuspended(view))return;
            if(view.PropositionState==Amplitude.Mercury.Data.Simulation.DiplomaticConsulatAgreementPropositionState.OtherHasMadeProposal &&
                view.CurrentProposition.AgreementType!=___selectedAgreement)return;
            ___agreementDetailLabel.Text=L.F("Mandate16");
            ___proposeAgreementButton.UITransform.VisibleSelf=false;
            ___acceptAgreementButton.UITransform.VisibleSelf=false;
        }
    }
}
