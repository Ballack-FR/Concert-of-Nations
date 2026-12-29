using System;
using Amplitude.Framework;
using Amplitude.Framework.Localization;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.Mercury.UI;
using HarmonyLib;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        string lastLocale;
        bool warnedLocale;
        long nextLanguage;
        // Update polls the selected in-game language even while the menu is open.
        // Changes never touch a campaign, a submitted order or the user's typed text.
        void CheckLanguage(){
            if(clock.ElapsedMilliseconds<nextLanguage)return;
            nextLanguage=clock.ElapsedMilliseconds+450;
            try{
                var service=Services.GetService<ILocalizationService>();
                string raw=service?.CurrentLanguage;
                if(String.IsNullOrWhiteSpace(raw) || raw==lastLocale)return;
                bool changed=L.Select(raw);
                lastLocale=raw;
                if(changed){
                    productNames.Clear();examplesFor=null;example=0;ClearPreview();
                    confirmKey="";confirmTurn=confirmRev=-1;
                    textStyle=entryStyle=null;ClearSkin();
                }
                Logger.LogInfo("CONCERT LANGUE • "+L.Code+" • "+L.Count);
            }catch(Exception e){
                if(!warnedLocale){Logger.LogWarning("CONCERT LANGUE • "+e.Message);warnedLocale=true;}
            }
        }
        // Concert owns the arrows while visiting a partner. The game now handles
        // its own close button unless the native input bridge is unavailable.
        static readonly System.Reflection.FieldInfo closeControl=AccessTools.Field(typeof(DiplomaticScreen),"closeButton"),
            previousControl=AccessTools.Field(typeof(DiplomaticScreen),"previousEmpireButton"),
            nextControl=AccessTools.Field(typeof(DiplomaticScreen),"nextEmpireButton");
        static readonly System.Reflection.MethodInfo nativeNeighbour=AccessTools.Method(typeof(DiplomaticScreen),
            "TryGetNextValidEmpireIndex",new[]{typeof(int),typeof(bool),typeof(int).MakeByRefType()});
        bool embassyProblem;
        readonly Access.Arrow117 arrow117=new Access.Arrow117();
        void RejectArrow117(string reason){
            arrow117.Cancel();
            Logger.LogInfo("CONCERT AUDIENCE • flèche refusée • "+reason);
        }
        void BindEmbassyClose(Rect window,float scale){
            var ev=Event.current;
            bool down=ev.type==EventType.MouseDown && ev.button==0;
            bool up=ev.type==EventType.MouseUp && ev.button==0;
            if(down || !viaDiplomacy || relations==null)arrow117.Cancel();
            if(!viaDiplomacy || relations==null)return;
            try{
                var view=UIHierarchyManager.Instance?.MainFullscreenView;
                if(view==null)return;
                Rect overlay=new Rect(window.x*scale,window.y*scale,window.width*scale,window.height*scale);
                bool Pressed(System.Reflection.FieldInfo field,string key){
                    var button=field?.GetValue(relations) as UIButton;
                    if(button==null || button.UITransform==null || !button.UITransform.VisibleGlobally ||
                       !button.UITransform.InteractiveGlobally)return false;
                    Rect box=view.StandardizedRectToScreenRect(button.UITransform.GlobalRect);
                    if(box.width<6 || box.height<6 || box.width>Screen.width*.12f || box.height>Screen.height*.2f ||
                        box.x<0 || box.y<0 || box.xMax>Screen.width+1 || box.yMax>Screen.height+1)return false;
                    if(toolMode && box.Contains(ev.mousePosition) &&
                       Obstacle42(view.ScreenPositionToStandardizedPosition(ev.mousePosition)))return false;
                    if(key=="close")return !box.Overlaps(overlay) && Tap(box,key);
                    if(!box.Contains(ev.mousePosition) || !Active(button) || !button.Loaded ||
                       !button.IsInteractive || !InterfaceContext(drawing))return false;
                    // Même bord opaque que pour le HUD, ici en pixels écran.
                    var mouse=ev.mousePosition;
                    if(!OutsidePress99.Hit(new Access.Box(0,0,Screen.width,Screen.height),
                        new Access.Box(overlay.x,overlay.y,overlay.width,overlay.height),
                        mouse.x,mouse.y,true,false))return false;
                    if(ev.type==EventType.Repaint){overControl=true;RowLight(box,key);}
                    return true;
                }
                if(!outsidePress.Held && (!outsideBound || !turnSubscribed || !InterfaceContext(drawing)) && Pressed(closeControl,"close")){open=false;return;}
                if(!down && !up && ev.type!=EventType.Repaint)return;
                bool previous=Pressed(previousControl,"prev");
                if(!previous && !Pressed(nextControl,"next"))return;
                if(!down && !(up && arrow117.Active))return;
                if(GUIUtility.hotControl!=0){RejectArrow117("autre commande active");return;}
                ev.Use();
                if(visit.Waiting){RejectArrow117("transition en cours");return;}
                if(nativeNeighbour==null){RejectArrow117("navigation native indisponible");return;}
                if(visit.Target<0 || drawing==null || drawing.Revision<0 || !Presentable(drawing)){
                    RejectArrow117("portrait non confirmé");return;
                }
                var args=new object[]{visit.Target,!previous,-1};
                if(!(bool)nativeNeighbour.Invoke(relations,args)){RejectArrow117("aucun voisin");return;}
                int neighbour=(int)args[2];
                var seatPermit=ReadPermit();
                string reason=down?arrow117.Begin(seatPermit,drawing,visit.Target,previous,neighbour):
                    arrow117.Take(seatPermit,drawing,visit.Target,previous,neighbour);
                if(reason!=null){RejectArrow117(reason);return;}
                if(down)return;
                if(!RequestVisit(drawing,neighbour)){RejectArrow117("audience indisponible");return;}
                SelectNeighbour(drawing,neighbour);
                Logger.LogInfo("CONCERT AUDIENCE • destination "+neighbour+" • rubrique "+tab);
            }catch(System.Exception ex){
                arrow117.Cancel();
                if(!embassyProblem)Logger.LogWarning("CONCERT AUDIENCE • navigation • "+ex.GetType().Name);
                embassyProblem=true;
            }finally{
                if(ev.rawType==EventType.MouseUp && ev.button==0 && arrow117.Active)
                    RejectArrow117("relâchement hors flèche ou commande indisponible");
            }
        }
    }
}
