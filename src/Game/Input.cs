using System;
using Amplitude.Framework;
using Amplitude.Framework.Interactions;
namespace Concert {
    public sealed partial class Plugin {
        IInteractionService inputs;
        InteractionID subscription,turnSubscription;
        bool turnSubscribed,releaseAfterTurn,survol39;
        void ReleaseInput(){
            mapPan.Reset();
            // A seat change can occur between down and up. Keep the veto and
            // the trailing filter alive until the native responder lets go.
            releaseAfterTurn=ready && turnSubscribed && InputSolo144() && (!turnPress.RequestDetach() || !outsidePress.RequestDetach());
            if(releaseAfterTurn)return;
            turnPress.Clear();outsidePress.Clear();
            survol39=specific42=direct42=false;held42=null;
            inputEpoch144=null;
            ecoute43=null;
            if(inputs==null)return;
            if(turnSubscribed){
                turnSubscribed=false;
                try{inputs.Unsubscribe(turnSubscription);}catch(Exception e){Logger.LogWarning(e.Message);}
            }
            try{inputs.Unsubscribe(subscription);}catch(Exception e){Logger.LogWarning(e.Message);}
            inputs=null;
        }
        InteractionResponse AfterTurnUI(ref Message data){
            if(!turnSubscribed || !InputSolo144())return InteractionResponse.Continue;
            if(data.ID==40 && survol39){
                survol39=false;
                data.Parameter.UInt16_3|=16;
                return InteractionResponse.Continue;
            }
            return FinishNative42(data.ID,data.Parameter.UInt16_0)?InteractionResponse.Break:InteractionResponse.Continue;
        }
        InteractionResponse Intercept(ref Message data){
            survol39=false;

            if(!turnSubscribed || inputs==null || !InputSolo144())return InteractionResponse.Continue;
            if(open && data.ID==33 && data.Parameter.UInt16_0==0)RevoirCadres43(true);
            bool enabledHere=permit!=null && ready;
            bool overview=toolOverview;
            int mode=InputGate.Response(ToolGate.Captures(enabledHere,open,overview),data.ID,airPick,atMap,overview,leaseLocator);
            if(data.ID==37 && mode==0 && mapPan.Button>=0)gesture.Cancel();
            if(turnSubscribed){
                int id=data.ID,key=data.Parameter.UInt16_0;
                Resume42(id,key);
                if(id==33 && key==0 && !turnPress.Held && !outsidePress.Held && turnPress.Rebound42(clock.ElapsedMilliseconds)){
                    outsidePress.Absorb();
                    return InteractionResponse.Break;
                }
                if(outsidePress.Consume(id,key)){
                    if(id==34 && releaseAfterTurn)ReleaseInput();
                    return InteractionResponse.Break;
                }
                bool down=id==33 && key==0 && mode==1;
                bool follow=id==40 || id==34 && key==0;
                bool check=down && !outsidePress.Held || turnPress.Held && follow;
                var target=check?TurnHit(id==40,key,data.Parameter.UInt16_1):default;
                if(down && target.Button!=null)Trace43(target.Owner,"appui");
                else if(down && check)ExpliquerRefus43();
                if(turnPress.Before(id,key,target,clock.ElapsedMilliseconds))return InteractionResponse.Continue;
                if(id==33 && key==0 && turnPress.Held)return InteractionResponse.Break;
                if(outsideBound && !turnPress.Held && (down || outsidePress.Held && (follow || id==33 && key==0))){
                    bool hit=OutsideHit99(id==40,key,data.Parameter.UInt16_1,out var point,out var footer,out var mandatory);
                    if(outsidePress.Before(id,key,point.x,point.y,hit,footer,mandatory))return InteractionResponse.Continue;
                    if(id==33 && key==0 && outsidePress.Held)return InteractionResponse.Break;
                }
                if(down && !outsidePress.Held && !turnPress.Held)outsidePress.Absorb();
            }
            if(mode==2){
                // Le répondant natif calcule le survol avant le veto de la carte.
                // Un appui né sur le panneau ne peut jamais activer le HUD.
                if(turnSubscribed && data.ID==40 && open && !overview && airPick==null && leaseLocator==null &&
                    (NativeHelp42(true,data.Parameter.UInt16_0,data.Parameter.UInt16_1) ||
                     outsideBound && OutsideHit99(true,data.Parameter.UInt16_0,data.Parameter.UInt16_1,out _,out _,out _)))
                    survol39=true;
                else data.Parameter.UInt16_3|=16;
            }
            return mode==1?InteractionResponse.Break:InteractionResponse.Continue;
        }
    }
}
