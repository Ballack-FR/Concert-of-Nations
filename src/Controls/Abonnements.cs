using System;
using Amplitude.Framework;
using Amplitude.Framework.Interactions;
using Amplitude.Mercury.UI;
using Amplitude.UI.Windows;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        // Un service en cours de démontage peut refuser la désinscription. Ses
        // anciennes fonctions restent alors inertes même si un autre prend le relais.
        object ecoute43;
        bool Capture(){
            if(!turnBound || !outsideBound)return false;
            var service=Services.GetService<IInteractionService>();
            if(service==null)return false;
            if(inputs!=null){
                if(ReferenceEquals(inputs,service) && turnSubscribed && ReferenceEquals(inputEpoch144,saveEpoch144)){releaseAfterTurn=false;return true;}
                ReleaseInput();
                if(inputs!=null)return false;
            }
            var epoch=saveEpoch144;
            var instance=new object();
            InteractionResponse Avant(ref Message m)=>ReferenceEquals(ecoute43,instance)?Intercept(ref m):InteractionResponse.Continue;
            InteractionResponse Apres(ref Message m)=>ReferenceEquals(ecoute43,instance)?AfterTurnUI(ref m):InteractionResponse.Continue;
            bool arriere=false;
            try{
                // L’UI native est à 50/10. Ne rendre actif le filtre d’entrée
                // qu’une fois son correspondant de fin de geste disponible.
                turnSubscription=service.Subscribe("Concert.EndTurn",Apres,50,11);
                arriere=true;
                subscription=service.Subscribe("Concert.F8",Avant,20,90);
            }catch(Exception e){
                if(arriere)try{service.Unsubscribe(turnSubscription);}
                catch(Exception retrait){Logger.LogWarning(retrait.Message);}
                Logger.LogWarning("Ouverture de Concert reportée • "+e.Message);
                return false;
            }
            inputs=service;
            turnSubscribed=true;
            releaseAfterTurn=false;
            inputEpoch144=epoch;
            ecoute43=instance;
            RevoirCadres43(true);
            return true;
        }

        // Diagnostic local limité. Ni nom de joueur, ni coordonnées, ni code
        // d'obligation. La décision et les effets appartiennent au jeu.
        int traces43;
        void Trace43(object source,string etape){
            if(!open || traces43>=96)return;
            try{
                string cible=source is EndTurnWindow?"Tour":source is MandatoryBanner_Item?
                    (ReferenceEquals(source,PartOf<MandatoryBanner_Item>(obligations101,"centerItem"))?"Centre":"Satellite"):null;
                if(cible==null)return;
                traces43++;
                Logger.LogInfo("CONCERT HUD · "+cible+" · "+etape);
            }catch(Exception){/* Le diagnostic ne décide jamais de la commande. */}
        }
        // Lecture seule. Ne pas solliciter une seconde fois les services de
        // jeu ou réémettre le geste pour expliquer pourquoi il a été écarté.
        string etape43;
        void ExpliquerRefus43(){
            if(!open || traces43>=96 || !UnityEngine.Application.isFocused || deskScale<=0)return;
            try{
                var vue=UIHierarchyManager.Instance?.MainFullscreenView;
                if(vue==null)return;
                var souris=(Vector2)Input.mousePosition;
                var ecran=new Vector2(souris.x,Screen.height-souris.y);
                if(new Rect(position.x*deskScale,position.y*deskScale,position.width*deskScale,position.height*deskScale).Contains(ecran))return;
                var pt=vue.ScreenPositionToStandardizedPosition(ecran);
                bool Noter(object source,string champ){
                    var c=PartOf<UIButton>(source,champ);
                    if(c==null || c.UITransform==null || !c.UITransform.VisibleGlobally || !c.Contains(pt))return false;
                    string motif=!c.Loaded || !c.IsInteractive || !c.UITransform.InteractiveGlobally?"commande inactive":
                        !string.IsNullOrEmpty(confirmKey) || answering!=null || pendingCredit!=null?"confirmation":
                        queued!=null || activation>=0?"ordre local":etape43;
                    Trace43(source,"sans appui · "+motif);
                    return true;
                }
                if(ReadyWindow(obligations101))foreach(var item in Obligations101())
                    if(item.Visibility==UIAbstractShowable.VisibilityState.Visible && Noter(item,"button"))return;
                if(ReadyWindow(endTurn))Noter(endTurn,"endTurnButton");
            }catch(Exception){/* Le diagnostic ne décide jamais de la commande. */}
        }
        long inventaire43;
        // La fenêtre Tour et le bandeau des obligations n’apparaissent pas
        // nécessairement ensemble. Ne jamais substituer une cible au relâchement.
        void RevoirCadres43(bool appui){
            if(turnPress.Held || outsidePress.Held)return;
            long maintenant=clock.ElapsedMilliseconds;
            if(!appui && maintenant<inventaire43)return;
            inventaire43=maintenant+900;
            try{
                if(!ReadyWindow(endTurn))endTurn=CadreActif43(endTurn);
                if(!ReadyWindow(obligations101))obligations101=CadreActif43(obligations101);
            }catch(Exception e){Logger.LogWarning("Lecture des commandes de tour • "+e.Message);}
        }
        static T CadreActif43<T>(T ancien) where T:UIWindow {
            foreach(var fenetre in Resources.FindObjectsOfTypeAll<T>()){
                if(fenetre!=null && fenetre.gameObject.scene.IsValid() && ReadyWindow(fenetre))return fenetre;
            }
            return ancien;
        }
    }
}
