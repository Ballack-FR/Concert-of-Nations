using System;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Helpers;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Windows;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        // Ces préfixes ne lancent aucune action. Le destinataire natif vérifie
        // lui-même les règles et décide de l'effet de son clic.
        static bool CheckTurnClick(EndTurnWindow __instance,IUIButton __0)=>ValidClick42(__instance,__0);
        static bool CheckMandatoryClick42(MandatoryBanner_Item __instance,IUIButton __0)=>ValidClick42(__instance,__0);
        static bool ValidClick42(object owner,IUIButton button){
            var plugin=live;
            if(ReferenceEquals(plugin,null) || !plugin.InputSolo144())return true;
            if(plugin.outsidePress.Held)return false;
            if(!plugin.turnPress.Held)return true;
            bool ok=plugin.turnPress.Confirm(plugin.TurnHit(),owner,button,clock.ElapsedMilliseconds);
            plugin.Trace43(owner,ok?"commande transmise":"geste écarté");
            return ok;
        }

        bool interrupted42;
        void OnApplicationFocus(bool focused){
            if(focused)return;
            interrupted42=true;
            ResetToolPress139d();
            gesture.Cancel();dragButton=-1;
            arrow117.Cancel();railPress.Cancel();mapPan.Reset();
            agendaPress.Cancel();mailPress.Cancel();pression130=-1;
            listKeys.Clear();
            // Après relâchement, attendre le portrait demandé reste légitime.
            if(!acces35.Attente)acces35.Annuler();
            turnPress.RequestDetach();
            outsidePress.RequestDetach();
        }

        // Hors focus, le système peut ne jamais livrer le relâchement.
        // Un nouvel appui doit repartir de zéro, même après fermeture de F8.
        void Resume42(int id,int key){
            if(!interrupted42 || key!=0)return;
            if(id==34)interrupted42=false;
            if(id!=33 || !Application.isFocused)return;
            // Effacer uniquement l'appui natif que Concert avait laissé
            // commencer avant l'interruption. Ne jamais fabriquer de MouseUp.
            try{turnPress.Bound?.ResetState();}
            catch(Exception){return;}
            interrupted42=false;
            turnPress.Clear();outsidePress.Clear();
        }

        // Une fenêtre des outils peut aussi couvrir le HUD pendant la lecture.
        bool Obstacle42(Vector2 point)=>ToolsCover(new Access.Box(point.x,point.y,1,1));

        bool Reserved42(Vector2 point){
            bool Inside(UIButton button)=>Active(button) && button.Contains(point);
            if(ReadyWindow(endTurn) && Inside(PartOf<UIButton>(endTurn,"endTurnButton")))return true;
            if(ReadyWindow(obligations101))foreach(var item in Obligations101())
                if(item.Visibility==UIAbstractShowable.VisibilityState.Visible && Inside(PartOf<UIButton>(item,"button")))return true;
            return false;
        }

        bool Surface42(bool update,int x,int y,out Access.Box desk,out Vector2 point,out Vector2 dispatch){
            desk=default;point=dispatch=default;
            var ui=UIInteractivityManager.Instance;
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(deskScale<=0 || ui==null || !ui.Loaded || view==null || !view.ReceiveInputEvents)return false;
            var mouse=update?new Vector2(x,y):(Vector2)Input.mousePosition;
            point=view.ScreenPositionToStandardizedPosition(new Vector2(mouse.x,Screen.height-mouse.y));
            dispatch=update?point:ui.GetMousePosition(view);
            var overlay=ToBox(view.ScreenRectToStandardizedRect(new Rect(position.x*deskScale,position.y*deskScale,
                position.width*deskScale,position.height*deskScale)));
            desk=overlay;
            var bounds=ToBox(view.RenderedRect);
            bool Exposed(Vector2 pt)=>OutsidePress99.Hit(bounds,overlay,pt.x,pt.y,true,Obstacle42(pt));
            return Exposed(point) && (update || Exposed(dispatch) && (point-dispatch).sqrMagnitude<=4);
        }

        // Laisser le jeu expliquer une commande désactivée. Cette vérification
        // géométrique ne permet jamais de l'activer.
        bool NativeHelp42(bool update=false,int x=0,int y=0){
            try{
                return InterfaceContext(panel) && Surface42(update,x,y,out _,out var pt,out var actual) &&
                       (Reserved42(pt) && (update || Reserved42(actual)) || !update && OverFooter100());
            }catch(Exception){return false;}
        }

        Cible42 TurnHit(bool update=false,int x=0,int y=0,UIControlResponder responder=null){
            try{
                var p=panel;
                etape43="interface";
                if(!TurnContext(p))return default;
                etape43="pointeur";
                if(!Surface42(update,x,y,out var desk,out var point,out var dispatch))return default;
                etape43="cible native";
                responder=responder??turnPress.Bound;
                Cible42 Hit(UIControl button,MandatoryBanner_Item item,bool other=false){
                    if(!Active(button) || !button.Loaded || !button.IsInteractive || !button.UITransform.InteractiveGlobally ||
                       !button.Contains(point) || !button.Contains(dispatch))return default;
                    var actual=responder101?.GetValue(button) as UIControlResponder;
                    if(actual==null || responder!=null && !ReferenceEquals(responder,actual))return default;
                    int id=-1;
                    Mandatory obligation=null;
                    object owner=other?(object)button:endTurn;
                    if(item!=null){
                        if(item.MandatoryType==null || !(mandatoryId101?.GetValue(item) is int number) || number<0)return default;
                        obligation=WindowsUtils.MandatoriesController?.FindMandatory(number);
                        if(obligation==null || !obligation.IsActive || obligation.GetType()!=item.MandatoryType)return default;
                        id=number;owner=item;
                    }
                    var area=Empreinte43(button.UITransform);
                    var zone=new TurnTarget(p,button,visit.Target,tab,page,selected,area,desk,point.x,point.y,true,
                        endTurn?.CurrentEndTurnOverride,EndTurnWindow.IgnoreMandatories,
                        Snapshots.GameSnapshot.PresentationData.LocalEmpireInfo.CanEndTurn,EnRotation43(item));
                    return new Cible42(zone,owner,actual,button is UIButton press && press.HandleOnMouseDown,obligation,id);
                }
                if(ReadyWindow(obligations101))foreach(var item in Obligations101()){
                    if(item.Visibility!=UIAbstractShowable.VisibilityState.Visible)continue;
                    var hit=Hit(PartOf<UIButton>(item,"button"),item);
                    if(hit.Button!=null)return hit;
                }
                if(ReadyWindow(endTurn)){
                    var main=Hit(PartOf<UIButton>(endTurn,"endTurnButton"),null);
                    if(main.Button!=null)return main;
                }
                // Une autre commande du HUD peut réellement passer devant le
                // cercle. Seul le répondant que le jeu présente en premier
                // peut l'acquérir. Le Congrès garde sa liste de commandes.
                if(!inPane98 && responder!=null){
                    var top=TurnPress.Control42(responder);
                    if(OtherControl42(top))return Hit(top,null,true);
                }
                return default;
            }catch(Exception){return default;}
        }

        // En secours, SpecificUpdate distribue lui-même le véritable MouseUp.
        // Observer ce passage uniquement lorsqu'un appui a déjà été transmis.
        // Aucun événement n'est réémis vers le jeu.
        static readonly System.Reflection.FieldInfo buttons42=HarmonyLib.AccessTools.Field(typeof(UIInteractivityManager),"mouseButtonDowns");
        bool[] held42;
        bool specific42,direct42;
        static void BeforeSpecific42(){
            var p=live;
            if(ReferenceEquals(p,null) || !p.InputSolo144())return;
            p.specific42=p.turnSubscribed && (p.turnPress.Held || p.outsidePress.Held);
            p.direct42=false;
            p.held42=null;
            if(p.specific42 && UIInteractivityManager.Instance!=null &&
               buttons42?.GetValue(UIInteractivityManager.Instance) is bool[] flags && flags.Length>0 && flags[0])
                p.held42=flags;
        }
        void DirectUp42(){
            if(!specific42 || direct42)return;
            direct42=true;
            if(turnPress.Held)turnPress.Release42(TurnHit());
            else if(outsidePress.Held){
                bool hit=OutsideHit99(false,0,0,out var point,out var footer,out var mandatory);
                outsidePress.Before(34,0,point.x,point.y,hit,footer,mandatory);
            }
        }
        static void AfterSpecific42(){
            var p=live;
            if(ReferenceEquals(p,null) || !p.InputSolo144())return;
            // Si le dernier répondant a été retiré, le passage de vrai à
            // faux dans le tableau natif est la seule trace du relâchement.
            // Dans ce cas libérer le geste sans valider de commande.
            if(!p.direct42 && p.held42!=null && !p.held42[0]){
                p.turnPress.RequestDetach();p.outsidePress.RequestDetach();
                p.DirectUp42();
            }
            p.held42=null;
            p.specific42=false;
            if(!p.direct42)return;
            p.direct42=false;
            p.FinishNative42(34,0);
        }
        bool FinishNative42(int id,int key){
            bool leave=outsidePress.LeaveDesk || turnPress.LeaveDesk42;
            bool routed=turnPress.After(id,key) || outsidePress.After(id,key);
            if(routed && leave && id==34){open=false;ResetVisit();}
            if(id==34 && key==0 && releaseAfterTurn && !turnPress.Held && !outsidePress.Held)ReleaseInput();
            return routed;
        }

        bool OtherControl42(UIControl control){
            if(!(control is UIButton || control is UIToggle) ||
               (control.BlockedEvents&UIEventBlockingMask.LeftMouseDown)==0 ||
               ReferenceEquals(control,PartOf<UIButton>(endTurn,"endTurnButton")))return false;
            if(viaDiplomacy && (ReferenceEquals(control,previousControl?.GetValue(relations)) ||
               ReferenceEquals(control,nextControl?.GetValue(relations))))return false;
            foreach(var item in Obligations101())
                if(ReferenceEquals(control,PartOf<UIButton>(item,"button")))return false;
            return true;
        }

        // S'exécute dans l'ordre natif des répondants. Refuser l'activation
        // ne modifie ni Catched ni le masque qui protège les niveaux inférieurs.
        static void CheckOutsideDown101(UIControlResponder __instance,ref Amplitude.UI.InputEvent __0,bool __1,ref bool __2){
            var p=live;
            if(ReferenceEquals(p,null) || (int)__0.Button!=0 || !p.InputSolo144() || !__1 || !__2 || __0.Catched)return;
            if(p.turnPress.Down){
                if(p.turnPress.Bound!=null || !p.turnPress.Bind(p.TurnHit(responder:__instance),clock.ElapsedMilliseconds))__2=false;
            }else if(p.outsidePress.BlockOtherDown(__instance))__2=false;
        }
        static void CheckOutsideRelease99(UIControlResponder __instance,ref Amplitude.UI.InputEvent __0,ref bool __1,bool __2){
            var p=live;
            if(ReferenceEquals(p,null) || (int)__0.Button!=0 || !p.InputSolo144())return;
            p.DirectUp42();
            // Une sortie réinitialise l'appui dans OnMouseUp sans appeler LeftClick.
            if(__1 && p.turnPress.Miss(__instance,__2,__0.Catched) || p.outsidePress.Received(__1,__2,__instance))__1=false;
        }
    }
}
