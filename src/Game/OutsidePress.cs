using System;
using System.Reflection;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using HarmonyLib;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        readonly OutsidePress99 outsidePress=new OutsidePress99();
        static readonly FieldInfo responder101=AccessTools.Field(typeof(UIInteractable),"responder");
        bool outsideBound;
        void BindOutside99(){
            try{
                Hook(typeof(UIControlResponder),"CatchMouseUpEvent",
                    new[]{typeof(Amplitude.UI.InputEvent).MakeByRefType(),typeof(bool),typeof(bool)},nameof(CheckOutsideRelease99),null);
                Hook(typeof(UIControlResponder),"CatchMouseDownEvent",
                    new[]{typeof(Amplitude.UI.InputEvent).MakeByRefType(),typeof(bool),typeof(bool)},nameof(CheckOutsideDown101),null);
                Hook(typeof(UIInteractivityManager),"SpecificUpdate",Type.EmptyTypes,nameof(BeforeSpecific42),nameof(AfterSpecific42));
                outsideBound=true;
            }catch(Exception e){Logger.LogWarning("Accès aux boutons du jeu indisponible • "+e.Message);}
        }

        bool OutsideHit99(bool update,int x,int y,out Vector2 pixel,out object footer,out int? mandatory){
            pixel=default;footer=null;mandatory=null;
            try{
                if(deskScale<=0 || !InterfaceContext(panel))return false;
                var ui=UIInteractivityManager.Instance;
                var view=UIHierarchyManager.Instance?.MainFullscreenView;
                if(ui==null || !ui.Loaded || view==null || !view.ReceiveInputEvents)return false;
                Vector2 mouse=update?new Vector2(x,y):(Vector2)Input.mousePosition;
                pixel=new Vector2(mouse.x,Screen.height-mouse.y);
                var point=view.ScreenPositionToStandardizedPosition(pixel);
                var desk=ToBox(view.ScreenRectToStandardizedRect(new Rect(position.x*deskScale,position.y*deskScale,
                    position.width*deskScale,position.height*deskScale)));
                var bounds=ToBox(view.RenderedRect);
                bool Arrow(FieldInfo field,Vector2 pt){
                    var b=field?.GetValue(relations) as UIButton;
                    return Active(b) && b.UITransform.GlobalRect.Contains(pt);
                }
                bool Reserved(Vector2 pt){
                    return Reserved42(pt) || viaDiplomacy && (Arrow(previousControl,pt) || Arrow(nextControl,pt)) ||
                        Obstacle42(pt);
                }
                // MouseUpdate reaches us before the native hover test. Down
                // and up must also match the actual point used for dispatch.
                bool Hit(Vector2 pt)=>OutsidePress99.Hit(bounds,desk,pt.x,pt.y,
                    update || UIInteractivityManager.IsMouseCovered,Reserved(pt));
                if(!Hit(point))return false;
                if(inPane98){
                    var viewport=ToBox(view.StandardizedRect);
                    var button=Navigation100(viewport,point,out mandatory,!update);
                    if(button==null)return false;
                    footer=responder101?.GetValue(button) as UIControlResponder;
                    if(footer==null)return false;
                    if(update)return true;
                    var actual=ui.GetMousePosition(view);
                    return (point-actual).sqrMagnitude<=4 && Hit(actual) &&
                        ReferenceEquals(button,Navigation100(viewport,actual,out var id,true)) && id==mandatory;
                }
                if(update)return true;
                var dispatch=ui.GetMousePosition(view);
                return (point-dispatch).sqrMagnitude<=4 && Hit(dispatch);
            }catch(Exception){return false;}
        }
    }
}
