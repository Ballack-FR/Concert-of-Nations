using System;
using System.Reflection;
using Amplitude.Mercury.UI;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Windows;
using HarmonyLib;
using UnityEngine;
using Box=Concert.Access.Box;

namespace Concert {
    public sealed partial class Plugin {
        static readonly FieldInfo bodies100=AccessTools.Field(typeof(InternationalScreen),"allPanels");
        UIPanel hidden100;
        UIWindow host100;
        ControlBanner footerHost100;
        UIControl[] footer100=Array.Empty<UIControl>();
        Tribune100 room100;

        void ReadFooter100(ControlBanner banner){
            UIToggle Main(string key)=>PartOf<ControlBannerToggle>(banner,key)?.Toggle;
            UIToggle Layer(string key)=>PartOf<ControlBannerLayerToggle>(banner,key)?.Toggle;
            UIToggle Menu(string key)=>PartOf<UIToggle>(menu101,key);
            footer100=new UIControl[]{
                Main("societyButton"),Main("religionButton"),Main("internationalButton"),
                Layer("pollutionToggle"),Layer("stealthToggle"),Layer("tradeToggle"),
                PartOf<ControlBannerToggle>(management101,"technologyToggle")?.Toggle,
                PartOf<UIButton>(menu101,"pauseMenuButton"),Menu("helpLayerToggle"),
                Menu("terrainGridToggle"),Menu("terrainResourcesToggle"),Menu("iconicHexagonsToggle"),Menu("chatToggle"),
                mailFold,PartOf<UIToggle>(mailRail,"clockToggle"),
                PartOf<UIToggle>(PartOf<UIToggleWithSlider>(mailRail,"autoFocusToggle"),"toggle"),
                PartOf<UIToggle>(obligations101,"openExtrasToggle")
            };
        }
        float FooterTop100(Box view){
            float bottom=view.Bottom;
            void Include(UIComponent part){
                if(!Active(part))return;
                var r=ToBox(part.UITransform.GlobalRect);
                if(r.Valid && r.Y>view.Y+view.H*.65f)bottom=Math.Min(bottom,r.Y);
            }
            foreach(var t in footer100)Include(t);
            if(Visible(obligations101))foreach(var item in Obligations101())Include(PartOf<UIButton>(item,"button"));
            if(Visible(endTurn))Include(PartOf<UIButton>(endTurn,"endTurnButton"));
            return bottom;
        }
        UIControl Navigation100(Box view,Vector2 point,out int? mandatory,bool hover=false){
            mandatory=null;
            bool Hit(UIControl t){
                if(!Active(t) || !t.IsInteractive || !t.Loaded || !t.UITransform.InteractiveGlobally || hover && !t.Hovered)return false;
                var b=ToBox(t.UITransform.GlobalRect);
                return Tribune100.Allows(view,b,point.x,point.y) && t.Contains(point) && !ToolsCover(b);
            }
            foreach(var t in footer100)if(Hit(t))return t;
            if(ReadyWindow(obligations101))foreach(var item in Obligations101()){
                if(item==null || item.MandatoryType==null || item.Visibility!=UIAbstractShowable.VisibilityState.Visible)continue;
                var button=PartOf<UIButton>(item,"button");
                if(!Hit(button) || !(mandatoryId101?.GetValue(item) is int id))continue;
                mandatory=id;
                return button;
            }
            return null;
        }
        bool OverFooter100(){
            if(!inPane98 || !open)return false;
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(view==null || !view.ReceiveInputEvents)return false;
            var p=view.ScreenPositionToStandardizedPosition(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y));
            if(Navigation100(ToBox(view.StandardizedRect),p,out _)!=null)return true;
            var end=PartOf<UIButton>(endTurn,"endTurnButton");
            return Active(end) && end.Contains(p);
        }

        // Do not call Hide on a vote or a crisis. That changes the native selection.
        UIPanel CurrentBody100(int mode){
            var panels=bodies100?.GetValue(congressScreen) as Array;
            return panels!=null && mode>=1 && mode<=4 && mode<panels.Length?panels.GetValue(mode) as UIPanel:null;
        }
        bool CanCover100(int mode){
            var body=CurrentBody100(mode);
            if(body==null || body.UITransform==null || body.Visibility!=UIAbstractShowable.VisibilityState.Visible)return false;
            if(inPane98)return host100==congressScreen && hidden100==body && !body.UITransform.VisibleSelf;
            return body.UITransform.VisibleSelf && body.UITransform.VisibleGlobally &&
                (internationalTabs==null || !internationalTabs.transform.IsChildOf(body.transform)) && !internationalClose.transform.IsChildOf(body.transform);
        }
        void CoverBody100(){
            hidden100=CurrentBody100(previousMode98);
            host100=congressScreen;
            hidden100.UITransform.VisibleSelf=false;
        }
        void RestoreBody100(){
            var body=hidden100;
            var host=host100;
            hidden100=null;host100=null;
            if(body==null || host==null || body.UITransform==null ||
               body.Visibility!=UIAbstractShowable.VisibilityState.Visible || body.UITransform.VisibleSelf)return;
            var panels=bodies100?.GetValue(host) as Array;
            if(panels!=null && previousMode98<panels.Length && ReferenceEquals(panels.GetValue(previousMode98),body) &&
               (int)(InternationalScreenMode)mode98.GetValue(host)==previousMode98)
                body.UITransform.VisibleSelf=true;
        }
        bool RoomReady100()=>inPane98 && atCongress && insideCongress && WantsAgenda98 && CongressReady() &&
            !Showing(internationalPopup) && hidden100!=null && hidden100.UITransform!=null &&
            !hidden100.UITransform.VisibleSelf && CanCover100((int)(InternationalScreenMode)mode98.GetValue(congressScreen));
    }
}
