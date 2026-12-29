using System;
using System.Collections.Generic;
using System.Reflection;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Helpers;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Renderers;
using Amplitude.UI.Windows;
using HarmonyLib;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Concert {
    public sealed partial class Plugin {
        // Read component references once per presentation. Leave game actions and data intact.
        static T PartOf<T>(object source,string key) where T:class {
            if(source==null)return null;
            return AccessTools.Field(source.GetType(),key)?.GetValue(source) as T;
        }
        UIButton menuModel,menuLast,menuFooter,compactModel;
        UITransform menuGroup,embassySheet;
        UIImage myBacking,theirBacking;
        Transform menuBackground,headerBackground;
        DiplomaticScreen_NegociationGroup header;
        DiplomaticScreen_TabItem[] gameTabs;
        FieldInfo menuMoving,changingEmpire;
        void ReadHosts(){
            ReadAgenda();
            myBacking=PartOf<UIImage>(relations,"myAvatarBackground");
            theirBacking=PartOf<UIImage>(relations,"theirAvatarBackground");
            localPortrait=PartOf<AvatarPortraitPanel>(relations,"myAvatarPortrait");
            otherPortrait=PartOf<AvatarPortraitPanel>(relations,"theirAvatarPortrait");
            menuModel=PartOf<UIButton>(pauseMenu,"settingsButton");
            menuLast=PartOf<UIButton>(pauseMenu,"reportBugButton");
            menuFooter=PartOf<UIButton>(pauseMenu,"quitToMainMenuButton");
            menuGroup=PartOf<UITransform>(pauseMenu,"buttonsGroup");
            menuMoving=AccessTools.Field(typeof(PauseMenuModalWindow),"isTransitioning");
            changingEmpire=AccessTools.Field(typeof(DiplomaticScreen),"isSwitchingOtherEmpire");
            header=PartOf<DiplomaticScreen_NegociationGroup>(relations,"negociationGroup");
            embassySheet=PartOf<UITransform>(relations,"panelBackground");
            menuBackground=pauseMenu==null?null:pauseMenu.transform.Find("Background");
            headerBackground=header==null?null:header.transform.Find("TopGroup");
            gameTabs=relations==null?null:relations.GetComponentsInChildren<DiplomaticScreen_TabItem>(true);
            compactModel=null;
            if(relations!=null)foreach(var button in relations.GetComponentsInChildren<UIButton>(true)){
                // This small component has no attached game action or controller.
                if(button.name!="PlusButton" || button.transform.childCount!=0 ||
                    button.GetComponent<UILabel>()==null || button.GetComponent<SquircleBackgroundWidget>()==null)continue;
                compactModel=button;
                break;
            }
        }
        static bool Active(UIComponent item){
            return item!=null && item.UITransform!=null && item.UITransform.VisibleGlobally && item.isActiveAndEnabled;
        }
        bool MenuReady(){
            return ReadyWindow(pauseMenu) && Active(menuModel) && Active(menuLast) && Active(menuFooter) && menuGroup!=null &&
                menuGroup.InteractiveGlobally && menuModel.UITransform.InteractiveGlobally &&
                (menuMoving==null || !(bool)menuMoving.GetValue(pauseMenu));
        }
        static Access.Box ToBox(Rect r)=>new Access.Box(r.x,r.y,r.width,r.height);
        static Rect ToRect(Access.Box b)=>new Rect(b.X,b.Y,b.W,b.H);
        static void SetLocalRect(UITransform item,Rect r){
            if(item.Pivot!=Vector2.zero)item.Pivot=Vector2.zero;
            if(item.Width!=r.width)item.Width=r.width;
            if(item.Height!=r.height)item.Height=r.height;
            if(item.X!=r.x)item.X=r.x;
            if(item.Y!=r.y)item.Y=r.y;
        }
        static void Detach(UITransform ui){
            // The layout setter requires an attached UITransform. No pre-activation call.
            if(ui.Parent!=null && !ui.IgnoreLayout)ui.IgnoreLayout=true;
            ui.LeftAnchor=ui.LeftAnchor.SetAttach(false);
            ui.RightAnchor=ui.RightAnchor.SetAttach(false);
            ui.TopAnchor=ui.TopAnchor.SetAttach(false);
            ui.BottomAnchor=ui.BottomAnchor.SetAttach(false);
            ui.PivotXAnchor=ui.PivotXAnchor.SetAttach(false);
            ui.PivotYAnchor=ui.PivotYAnchor.SetAttach(false);
        }
        static bool Matches(Rect measured,Rect target){
            return Mathf.Abs(measured.x-target.x)<.75f && Mathf.Abs(measured.y-target.y)<.75f &&
                Mathf.Abs(measured.width-target.width)<.75f && Mathf.Abs(measured.height-target.height)<.75f;
        }
        static Rect LocalTo(UITransform parent,Rect global){
            var bounds=parent.GlobalRect;
            return new Rect(global.x-bounds.x,global.y-bounds.y,global.width,global.height);
        }
        // Unity does not copy an event subscription when instantiating a component. Only the
        // new button gets our listener. No call is made to a command on the source button.
        sealed class NativePress {
            internal UITransform Area;
            internal int Phase=-1;
            internal UIButton Press;
            internal UILabel Label;
            internal Action<IUIButton> Handler;
            internal Action<IUIControl,Vector2> Down;
            static readonly FieldInfo ResponderField=AccessTools.Field(typeof(UIInteractable),"responder");
            internal static bool Bound(UIInteractable control)=>control!=null && ResponderField?.GetValue(control)!=null;
            internal object Current=>Press==null?null:ResponderField?.GetValue(Press);
            object responder;
            NativeFrame.TabSkin skin;
            Corners corners;
            Color originalInk121,warmInk121;
            bool tinted121;
            internal void Light121(bool lit){
                if(Label==null)return;
                var ink=Label.Color;
                if(tinted121 && ink!=warmInk121)tinted121=false;
                if(lit && !tinted121){
                    originalInk121=ink;
                    warmInk121=Color.Lerp(ink,new Color(1f,.83f,.48f,ink.a),.68f);
                    Label.Color=warmInk121;
                }else if(!lit && tinted121)Label.Color=originalInk121;
                tinted121=lit;
            }
            internal void Shape(float left,float right){
                if(skin==null)return;
                if(corners==null)corners=new Corners(Area.transform.Find("Concert_Bord"));
                corners.Shape(left,right);
            }
            bool tabEntry;
            const UIEventBlockingMask TabEvents=UIEventBlockingMask.MouseHover |
                UIEventBlockingMask.LeftMouseDown | UIEventBlockingMask.LeftMouseUp;
            // IsInteractive also requires a current sorting range, which may
            // only be assigned after the first frame with the tab visible.
            internal bool CanClick=>Valid && Current!=null && Area.VisibleGlobally && Area.InteractiveGlobally &&
                (!tabEntry || Active(Press) && Press.Loaded && Press.IsInteractive &&
                 !Press.HandleOnMouseDown && Press.BlockedEvents==TabEvents);
            internal static NativePress CreateTab(Transform source,UITransform host,string name,Action<IUIButton> handler,
                Action<IUIControl,Vector2> down=null){
                var root=NativeFrame.Layer(host,name);
                try{
                    root.VisibleSelf=false;root.InteractiveSelf=false;
                    // This independent button propagates the native Hover, Pressed and
                    // Disabled states to the tab art. No game toggle is added or selected.
                    var press=root.gameObject.AddComponent<UIButton>();
                    press.HandleOnMouseDown=false;press.HandleDoubleClicks=false;
                    press.LoadIfNecessary();
                    // UIControl defaults to All. Leave other buttons, keys and scrolling alone.
                    press.BlockedEvents=TabEvents;
                    var skin=new NativeFrame.TabSkin(source,root,false);
                    var result=new NativePress{Area=root,Label=skin.Title,Press=press,Handler=handler,Down=down,skin=skin,tabEntry=true};
                    result.Bind();
                    return result;
                }catch{
                    root.gameObject.SetActive(false);Object.Destroy(root.gameObject);
                    throw;
                }
            }
            internal static NativePress CreateTabButton(UIButton model,UITransform host,string name,
                Action<IUIButton> handler,Action<IUIControl,Vector2> down){
                var button=Create(model,host,name,handler,down);
                button.tabEntry=true;
                button.Press.BlockedEvents=TabEvents;
                button.Label.AutoAdjustFontSizeMin=13;
                return button;
            }
            internal bool ShowEntry(UITransform host,Rect wanted,string caption,float artHeight=0,bool joinedCongress=false){
                Bind();
                SetLocalRect(Area,LocalTo(host,wanted));
                skin?.Fit(wanted.width,Mathf.Max(wanted.height,artHeight),joinedCongress);
                if(Label.Text!=caption)Label.Text=caption;
                if(!Matches(Area.GlobalRect,wanted) || Current==null)return false;
                if(tabEntry && Press.BlockedEvents!=TabEvents)Press.BlockedEvents=TabEvents;
                bool reveal=!Area.VisibleSelf;
                if(reveal)Area.VisibleSelf=true;
                if(!Area.InteractiveSelf)Area.InteractiveSelf=true;
                if(reveal && skin!=null)Area.OnReactivityChanged(Press.ReactivityState,Area,true);
                return Area.VisibleGlobally && Area.InteractiveGlobally && (!tabEntry || Label.UITransform.VisibleGlobally);
            }
            internal static NativePress Create(UIButton model,UITransform host,string name,Action<IUIButton> handler,Action<IUIControl,Vector2> down=null){
                var temp=new GameObject("Concert_Preparation");
                temp.SetActive(false);
                GameObject copy=null;
                try{
                    copy=Object.Instantiate(model.gameObject,temp.transform);
                    copy.name=name;
                    var root=copy.GetComponent<UITransform>();
                    var presses=copy.GetComponentsInChildren<UIButton>(true);
                    var labels=copy.GetComponentsInChildren<UILabel>(true);
                    if(root==null || presses.Length!=1 || labels.Length!=1 || copy.GetComponentsInChildren<UIControl>(true).Length!=1)
                        throw new InvalidOperationException("Structure du bouton indisponible");
                    foreach(var tip in copy.GetComponentsInChildren<UITooltip>(true))tip.enabled=false;
                    var result=new NativePress{Area=root,Label=labels[0],Press=presses[0],Handler=handler,Down=down};
                    root.VisibleSelf=false;
                    root.InteractiveSelf=false;
                    copy.transform.SetParent(host.transform,false);
                    copy.SetActive(true);
                    root.LoadIfNecessary();
                    if(root.Parent!=host)throw new InvalidOperationException("Parent du bouton absent");
                    Detach(root);
                    root.VisibleSelf=false;root.InteractiveSelf=false;
                    if(result.Press.Stamp.IsLoaded)result.Press.Stamp.ClearTags();
                    if(model.name=="PlusButton"){
                        var surface=copy.GetComponent<SquircleBackgroundWidget>();
                        surface.StyleController.SetStyleNames(new[]{"SquircleBackground_Button"});
                        result.Label.StyleController.SetStyleNames(new[]{"LabelCategory","SquircleBackground_Text"});
                    }
                    result.Label.AutoAdjustWidth=false;
                    result.Label.AutoAdjustHeight=false;
                    result.Label.AutoTruncate=true;
                    result.Label.WordWrap=false;
                    result.Label.AutoAdjustFontSizeMin=10;
                    result.Label.InterpreteRichText=false;
                    result.Label.InterpreteSymbols=false;
                    if(down!=null){result.Press.HandleOnMouseDown=false;result.Press.HandleDoubleClicks=false;}
                    result.Bind();
                    return result;
                }catch{
                    if(copy!=null){copy.SetActive(false);Object.Destroy(copy);}
                    throw;
                }finally{Object.Destroy(temp);}
            }
            internal bool Valid=>Area!=null && Press!=null && Label!=null;
            internal void Bind(){
                if(!Valid || Current==null || ReferenceEquals(responder,Current))return;
                responder=Current;
                if(Down!=null){Press.LeftMouseDown-=Down;Press.LeftMouseDown+=Down;}
                if(Handler!=null){
                    Press.LeftClick-=Handler;
                    Press.LeftClick+=Handler;
                }
            }
            internal void Hide(){
                if(Area==null)return;
                if(tinted121)Light121(false);
                Phase=-1;
                if(Area.InteractiveSelf)Area.InteractiveSelf=false;
                if(Area.VisibleSelf)Area.VisibleSelf=false;
            }
            internal void Dispose(){
                Hide();
                if(Press!=null && Current!=null){
                    if(Down!=null)Press.LeftMouseDown-=Down;
                    if(Handler!=null)Press.LeftClick-=Handler;
                }
                if(Area!=null){Area.gameObject.SetActive(false);Object.Destroy(Area.gameObject);}
                Handler=null;Down=null;responder=null;
            }
        }
        NativePress onMenu,onEmbassy;
        readonly EmbassyLight121 embassyLight121=new EmbassyLight121();
        NativePress displayed;
        readonly List<UIComponent> components=new List<UIComponent>(512);
        readonly List<UIComponent> tipComponents=new List<UIComponent>(32);
        bool attemptMenu,attemptEmbassy;
        int previousCount=-1;
        string previousCaption,previousLanguage,previousShortcut;
        bool previousMode;
        void HideEntries(){
            AnnulerAcces35();
            embassyStrip.Restore();
            HideAgenda();
            displayed=null;showEntry=false;entry=Rect.zero;
            onMenu?.Hide();onEmbassy?.Hide();
        }
        void DropEntries(){
            ResetVisit();localPortrait=otherPortrait=null;myBacking=theirBacking=null;ClearMail();
            ClearFrame();
            HideEntries();
            onMenu?.Dispose();onMenu=null;
            onEmbassy?.Dispose();onEmbassy=null;
            DropAgenda();internationalPopup=null;internationalTabs=null;internationalClose=null;
            previousCaption=previousLanguage=null;
            attemptMenu=attemptEmbassy=entryFailed=false;
            components.Clear();tipComponents.Clear();afterMenu.Cancel();
        }
        bool SwitchingPartner(){
            return relations!=null && changingEmpire!=null && (bool)changingEmpire.GetValue(relations);
        }
        Transform DiplomaticTabModel(){
            if(gameTabs!=null)for(int i=gameTabs.Length-1;i>=0;i--)
                if(gameTabs[i]!=null)return gameTabs[i].transform;
            return null;
        }
        Access.Box FreePlace(bool menu,bool checkOnly=false){
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(view==null)return default;
            var bounds=ToBox(view.StandardizedRect);
            if(menu){
                if(!MenuReady())return default;
                var cell=Access.Menu(bounds,ToBox(menuLast.UITransform.GlobalRect),ToBox(menuFooter.UITransform.GlobalRect));
                if(!cell.Valid)return default;
                ReadEntryComponents(pauseMenu);
                return ClearCell(pauseMenu,cell,onMenu)?cell:default;
            }
            if(!ReadyWindow(relations) || gameTabs==null || !Active(header) || Showing(historyPopup) || SwitchingPartner())return default;
            var frame=ToBox(header.UITransform.GlobalRect);
            ReadEntryComponents(relations);
            if(embassyStrip.Join(this,relations,gameTabs,bounds,frame,checkOnly))return embassyStrip.HitArea;
            if(checkOnly && embassyStrip.Row.Valid)return default;
            // A failed attempt can have restored the old row since the first read.
            Access.Box last=default;
            foreach(var item in gameTabs)if(Active(item)){
                var candidate=ToBox(item.UITransform.GlobalRect);
                if(candidate.Valid && candidate.Right>last.Right)last=candidate;
            }
            var full=Access.Embassy(bounds,frame,last,true);
            var compact=Access.Embassy(bounds,frame,last);
            if(!full.Valid && !compact.Valid)return default;
            if(ClearCell(relations,full,onEmbassy))return full;
            return ClearCell(relations,compact,onEmbassy)?compact:default;
        }
        // Share one fresh inventory across all candidate positions. A click
        // reads it again so a newly displayed badge or tooltip always wins.
        void ReadEntryComponents(UIWindow host){
            components.Clear();
            host.GetComponentsInChildren<UIComponent>(false,components);
            tipComponents.Clear();
            if(Visible(tooltip))tooltip.GetComponentsInChildren<UIComponent>(false,tipComponents);
        }
        bool ClearCell(UIWindow host,Access.Box cell,NativePress self,Access.Box agendaView=default){
            return cell.Valid && ReadyWindow(host) && !ToolsCover(cell) &&
                FreeComponents(host,cell,self,components,agendaView) &&
                FreeComponents(tooltip,cell,null,tipComponents,passiveTip:host==relations || host==congressScreen);
        }
        string tipKind119;
        Access.Box tipBounds119;
        bool FreeComponents(UIWindow host,Access.Box cell,NativePress self,List<UIComponent> items,Access.Box agendaView=default,bool passiveTip=false){
            foreach(var c in items){
                bool input=c is UIControl || c is UITooltip || c is UIButtonWidget || c is UIToggleWidget;
                bool mark=c is UIAbstractImage || c is UILabel;
                if(!input && !mark || !Active(c))continue;
                var b=ToBox(c.UITransform.GlobalRect);
                if(!cell.Conflicts(b))continue;
                if(self!=null && self.Valid && c.transform.IsChildOf(self.Area.transform))continue;
                if(passiveTip && !input){
                    // Skip only empty paint. A control on the same transform has
                    // its own iteration and keeps the full safety clearance.
                    if(c is UIAbstractImage picture119 && picture119.Color.a<=.001f)continue;
                    if(c is UILabel text119)b=LabelInk96(text119,b);
                    if(!cell.Intersects(b))continue;
                }else if(c is UILabel label && !input){
                    if(String.IsNullOrEmpty(label.Text))continue;
                    if((host==relations || host==congressScreen) && !cell.Conflicts(LabelInk96(label,b)))continue;
                }
                if(agendaView.Valid && host==congressScreen && (OwnAgenda(c) ||
                    c is UIAbstractImage picture && Agenda16.Backdrop(agendaView,cell,b,picture.Color.a)))continue;
                // Only the identified background of this host can underlay the new control.
                // Even a very large card, tooltip or button is an obstacle.
                if(c is UIAbstractImage && b.Contains(cell) &&
                    (host==pauseMenu && c.transform==menuBackground ||
                     host==relations && c.transform==headerBackground))continue;
                if(agendaView.Valid && agendaObstacle==null)agendaObstacle=c.GetType().Name;
                if(passiveTip){tipKind119=c.GetType().Name;tipBounds119=b;}
                ProbeCollision(c,cell);
                return false;
            }
            return true;
        }
        partial void ProbeCollision(UIComponent item,Access.Box cell);
        partial void ProbeHost(bool menu,Access.Box cell);
        partial void ProbeCopy(NativePress copy,Rect wanted);
        string Caption(bool menu){
            int count=menu?Lobbies.Questions(panel,EnabledTab):0;
            string key=menu?EffectiveShortcut:"";
            if(previousCaption==null || previousCount!=count || previousLanguage!=L.Code || previousMode!=menu || previousShortcut!=key){
                previousCount=count;previousLanguage=L.Code;previousMode=menu;
                previousShortcut=key;
                previousCaption=Access.EntryName(menu,count,key);
            }
            return previousCaption;
        }
        void DisplayEntry(){
            if(atCongress || menuAllowed)embassyStrip.Restore();
            if(atCongress && (!open || WantsAgenda98) && !menuAllowed){
                onMenu?.Hide();onEmbassy?.Hide();displayed=null;showEntry=false;entry=Rect.zero;
                ShowAgendaEntry();return;
            }
            if(!atCongress && agendaStyle>0 && !ReadyWindow(congressScreen)){
                DropAgenda();agendaStyle=0;retryAgenda=0;
            }else if(agendaVisible || congressStrip.Row.Valid)HideAgenda();
            if(!open && !atCongress && ReadyWindow(congressScreen))
                AgendaStatus(viaDiplomacy?"diplomatie encore ouverte":"Congrès absent du dossier");
            var seat=permit;
            if(open || !ready || seat==null || seat.Generation!=hudGeneration || afterMenu.Pending ||
               !menuAllowed && !embassyAllowed || panel==null && fault==null){HideEntries();return;}
            bool menu=menuAllowed;
            var host=menu?(UIWindow)pauseMenu:relations;
            var button=menu?onMenu:onEmbassy;
            if(menu)onEmbassy?.Hide();else onMenu?.Hide();
            var cell=FreePlace(menu);
            ProbeHost(menu,cell);
            if(!cell.Valid){HideEntries();return;}
            if(!menu && embassyStrip.Deferred){
                onEmbassy?.Hide();displayed=null;showEntry=false;entry=Rect.zero;
                return;
            }
            if(button==null || !button.Valid){
                if(menu?attemptMenu:attemptEmbassy){HideEntries();return;}
                if(menu)attemptMenu=true;else attemptEmbassy=true;
                button=menu?NativePress.Create(menuModel,host.UITransform,"Concert_Menu",EntryClick):
                    NativePress.CreateTab(DiplomaticTabModel(),host.UITransform,"Concert_Ambassade",EntryClick,Appui35);
                if(menu)onMenu=button;else onEmbassy=button;
            }
            var wanted=ToRect(cell);
            if(!button.ShowEntry(host.UITransform,wanted,Caption(menu),menu?0:embassyStrip.Row.Extension.H)){HideEntries();return;}
            if(!menu){
                button.Shape(0,embassyStrip.Row.Valid?embassyStrip.Radius:wanted.height*.5f);
                var p=panel;
                button.Light121(fault==null && p!=null && p.Revision>=0 && embassyLight121.Lit(p,PairNow(p)));
            }
            ProbeCopy(button,wanted);
            bool changed=!ReferenceEquals(displayed,button) || !showEntry || !Matches(entry,wanted);
            showEntry=true;displayed=button;entry=wanted;
            if(changed)Logger.LogInfo("CONCERT BOUTON • "+(menu?"menu":"diplomatie • "+(embassyStrip.Row.Valid?"":"marge • ")+embassyStrip.Trace)+" • "+wanted);
        }
        void EntryClick(IUIButton source){
            try{
                var selectedEntry=displayed;
                if(selectedEntry==null || !selectedEntry.CanClick || !ReferenceEquals(source,selectedEntry.Press) ||
                   !ready || !showEntry || open)return;
                bool menu=ReferenceEquals(selectedEntry,onMenu);
                var seatPermit=ReadPermit();
                var seat=permit;
                if(seatPermit==null || seatPermit.Generation!=hudGeneration || !seatPermit.SameSeat(seat) || seatPermit.Turn!=seat.Turn)return;
                CheckWindows();
                if(!(menu?menuAllowed:embassyAllowed))return;
                var cell=FreePlace(menu,true);
                if(!cell.Valid || !Matches(selectedEntry.Area.GlobalRect,ToRect(cell)))return;
                if(menu){
                    afterMenu.Begin(seatPermit.Generation,seatPermit.Turn,clock.ElapsedMilliseconds);
                    HideEntries();
                    WindowsUtils.HideWindow(pauseMenu,false);
                }else if(Accueil127(seatPermit,panel)){AnnulerAcces35();Reveal();}else Clic35(seatPermit);
            }catch(Exception e){EntryError(e);}
        }
    }
}
