using System;
using System.Reflection;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Helpers;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using HarmonyLib;
using UnityEngine;
using Box=Concert.Access.Box;

namespace Concert {
    public sealed partial class Plugin {
        // Keep the five measured tabs, the original title and the game's close button.
        // No changes to the native modes, list of panels, votes or listener collection.
        static readonly FieldInfo mode98=AccessTools.Field(typeof(InternationalScreen),"currentMode");
        static readonly FieldInfo entryMode98=AccessTools.Field(typeof(InternationalScreen_TabItem),"tabMode");
        static readonly FieldInfo toggle98=AccessTools.Field(typeof(InternationalScreen_TabItem),"toggle");
        static readonly MethodInfo select98=AccessTools.Method(typeof(InternationalScreen),"TabItem_Switch",new[]{typeof(InternationalScreenMode)});
        static readonly MethodInfo refresh98=AccessTools.Method(typeof(InternationalScreen),"RefreshTabs",Type.EmptyTypes);
        readonly AgendaPress98 railPress=new AgendaPress98();
        readonly UIToggle[] originalTabs98=new UIToggle[3];
        readonly int[] modes98=new int[3];
        bool inPane98,paneFault98;
        int previousMode98;
        InternationalScreen_TabItem[] rowItems98;
        AgendaPane98 pane98;
        int navigation98=-1;
        Panel pendingPanel98;
        object pendingControl98;
        Box pendingRect98;
        bool WantsAgenda98=>open && insideCongress && atCongress && (tab==7 || tab==9) && fault==null &&
            panel!=null && panel.Congress && panel.Revision>=0 && !paneFault98;

        void CancelRail98(){
            railPress.Cancel();pendingPanel98=null;pendingControl98=null;navigation98=-1;
        }
        void LeavePane98(){
            CancelRail98();
            if(!inPane98)return;
            inPane98=false;
            position=Rect.zero;
            Array.Clear(footer100,0,footer100.Length);
            gesture.Cancel();
            // The State setter changes appearance only. Refresh from the game's
            // actual mode to recover after escape, seat changes and native transitions.
            try{
                RestoreBody100();
                if(ReadyWindow(congressScreen) && ReferenceEquals(rowItems98,agendaItems.GetValue(congressScreen)))
                    refresh98.Invoke(congressScreen,null);
                foreach(var item in onAgenda)if(item!=null && item.CanClick)
                    item.Area.OnReactivityChanged(item.Press.ReactivityState,item.Area,true);
            }catch(Exception e){Logger.LogWarning("CONCERT CONGRÈS • restauration • "+e.GetBaseException().GetType().Name);}
            finally{rowItems98=null;Array.Clear(originalTabs98,0,3);}
        }
        bool CanBind98(){
            if(!WantsAgenda98 || !agendaVisible || agendaStyle>=2 || congressStrip.Deferred || !congressStrip.Row.Valid ||
               !shortcut || !CongressReady() || Showing(internationalPopup) || !Active(internationalClose) ||
               select98==null || refresh98==null || entryMode98==null || toggle98==null || mode98==null)return false;
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(view==null || !view.ReceiveInputEvents)return false;
            pane98=AgendaPane98.Fit(Screen.width,Screen.height,ToBox(view.StandardizedRect),congressStrip.Row.Full);
            var items=agendaItems.GetValue(congressScreen) as InternationalScreen_TabItem[];
            if(!pane98.Valid || items==null || items.Length!=3 || Agenda16.Enabled(9) && onAgenda[0]?.CanClick!=true || Agenda16.Enabled(7) && onAgenda[1]?.CanClick!=true)return false;
            int current=(int)(InternationalScreenMode)mode98.GetValue(congressScreen);
            if(!CanCover100(current))return false;
            if(!inPane98)ReadFooter100(footerHost100);
            var bounds=ToBox(view.StandardizedRect);
            room100=Tribune100.Fit(pane98,Screen.width,Screen.height,bounds,FooterTop100(bounds),
                tab==7 && fundMode==0 && panel.MembersList.Length>0 && (panel.Era>=5 || panel.Quota>0));
            if(!room100.Valid)return false;
            if(inPane98){
                if(previousMode98!=current || !ReferenceEquals(rowItems98,items))return false;
                for(int i=0;i<3;i++)if(!Active(items[i]) || !Active(originalTabs98[i]) ||
                    !ReferenceEquals(originalTabs98[i],toggle98.GetValue(items[i])) ||
                    (int)(InternationalScreenMode)entryMode98.GetValue(items[i])!=modes98[i])return false;
                return true;
            }
            int mask=0;bool active=false;
            for(int i=0;i<3;i++){
                var item=items[i];
                if(!Active(item))return false;
                int mode=(int)(InternationalScreenMode)entryMode98.GetValue(item);
                var toggle=toggle98.GetValue(item) as UIToggle;
                if(!AgendaPane98.Stock(mode) || (mask&(1<<mode))!=0 || !Active(toggle) || !NativePress.Bound(toggle))return false;
                mask|=1<<mode;active|=AgendaPane98.Current(current,mode);
                originalTabs98[i]=toggle;modes98[i]=mode;
            }
            if(!active)return false;
            previousMode98=current;rowItems98=items;
            return true;
        }
        void PaneProblem98(Exception e){
            paneFault98=true;
            LeavePane98();open=false;
            Logger.LogWarning("CONCERT CONGRÈS • page intégrée indisponible • "+e.GetBaseException().GetType().Name);
        }
        void SyncPane98(){
            try{
                if(!CanBind98()){
                    if(inPane98){LeavePane98();open=false;}
                    return;
                }
                if(!inPane98){
                    HideFrame();inPane98=true;agendaPress.Cancel();CoverBody100();
                    Logger.LogInfo("CONCERT CONGRÈS • page intégrée • "+ToRect(congressStrip.Row.Full));
                }
                for(int i=0;i<3;i++)if(originalTabs98[i].State)originalTabs98[i].State=false;
                for(int i=0;i<2;i++){
                    if(!Agenda16.Enabled(Agenda16.Page(i)))continue;
                    var b=onAgenda[i];
                    var state=b.Press.ReactivityState;
                    if(tab==Agenda16.Page(i))state.Add(UIReactivityState.Key.On);
                    b.Area.OnReactivityChanged(state,b.Area,true);
                }
            }catch(Exception e){PaneProblem98(e);}
        }
        // Only a release on the same live control can request navigation. The
        // normal input filter remains in place throughout, including MouseUp.
        bool HeaderTarget98(int id,out object control,out Box box){
            control=null;box=default;
            if(!inPane98 || !WantsAgenda98 || !shortcut || !Application.isFocused || ModifiedKey() ||
               !CongressReady() || Showing(internationalPopup) || toolOverview ||
               !ReferenceEquals(rowItems98,agendaItems.GetValue(congressScreen)) ||
               (int)(InternationalScreenMode)mode98.GetValue(congressScreen)!=previousMode98)return false;
            if(id==0){
                if(!Active(internationalClose) || !internationalClose.IsInteractive)return false;
                control=internationalClose;box=ToBox(internationalClose.UITransform.GlobalRect);
            }else if(id==9 || id==7){
                var item=onAgenda[id==9?0:1];
                if(!Agenda16.Enabled(id) || !agendaVisible || item==null || !item.CanClick)return false;
                control=item.Press;box=ToBox(item.Area.GlobalRect);
            }else{
                int i=Array.IndexOf(modes98,id);
                if(i<0 || !AgendaPane98.Stock(id))return false;
                var t=originalTabs98[i];var host=rowItems98[i];
                if(!Active(host) || !host.UITransform.InteractiveGlobally || !Active(t) || !t.IsInteractive ||
                    (int)(InternationalScreenMode)entryMode98.GetValue(host)!=id || !ReferenceEquals(t,toggle98.GetValue(host)))return false;
                control=t;box=ToBox(host.UITransform.GlobalRect);
            }
            return box.Valid && !ToolsCover(box);
        }
        void ApplyNavigation98(){
            int id=navigation98;
            if(id<0)return;
            try{
                var p=panel;
                if(!AgendaPress98.SamePage(pendingPanel98,p) || !HeaderTarget98(id,out var control,out var box) ||
                   !ReferenceEquals(pendingControl98,control) || !Matches(ToRect(pendingRect98),ToRect(box)) ||
                   Input.GetKeyDown(KeyCode.Escape))return;
                var fresh=ReadPermit();
                if(fresh==null || !fresh.SameSeat(permit) || !fresh.Shows(p) || !CanBind98())return;
                if(id==7 || id==9){
                    if(id!=tab)ChooseAgenda(p,id,false);
                    return;
                }
                if(id==0)OublierScrutin131();
                else GarderScrutin131(p);
                int saved=previousMode98;
                LeavePane98();open=false;
                if(id==0)WindowsUtils.HideWindow(congressScreen,false);
                else if(!AgendaPane98.Current(saved,id)){
                    int i=Array.IndexOf(modes98,id);
                    var items=agendaItems.GetValue(congressScreen) as InternationalScreen_TabItem[];
                    if(i>=0 && items!=null && i<items.Length && Active(items[i]) && items[i].UITransform.InteractiveGlobally &&
                        ReferenceEquals(control,toggle98.GetValue(items[i])) && ((UIToggle)control).IsInteractive &&
                        !Showing(internationalPopup) && CongressReady())
                        select98.Invoke(congressScreen,new object[]{(InternationalScreenMode)id});
                }
            }catch(Exception e){PaneProblem98(e);}
            finally{CancelRail98();}
        }
        bool HeaderEvent98(Panel p,Event ev){
            if(ev.type!=EventType.MouseDown && ev.type!=EventType.MouseUp && ev.type!=EventType.MouseDrag)return false;
            if(ev.button!=0)return false;
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(view==null || !view.ReceiveInputEvents){railPress.Cancel();return false;}
            var screen=view.StandardizedRect;
            var point=new Vector2(screen.x+ev.mousePosition.x*screen.width/Screen.width,
                                  screen.y+ev.mousePosition.y*screen.height/Screen.height);
            bool start=ev.type==EventType.MouseDown;
            if(start)railPress.Cancel();
            for(int i=0;i<6;i++){
                int id=i<3?modes98[i]:i<5?Agenda16.Page(i-3):0;
                if(!HeaderTarget98(id,out var control,out var box) || !ToRect(box).Contains(point))continue;
                if(start && GUIUtility.hotControl==0 && !gesture.Active && navigation98<0)railPress.Begin(p,control,box,id);
                if(ev.type==EventType.MouseDrag && !railPress.Holds(p,control,box,id))railPress.Cancel();
                if(ev.type==EventType.MouseUp && railPress.Take(p,control,box,id)){
                    pendingPanel98=p;pendingControl98=control;pendingRect98=box;navigation98=id;
                    GUI.FocusControl(null);gesture.Cancel();
                    ev.Use();return true;
                }
                // A gesture begun inside the body still needs its own release.
                if(railPress.Holds(p,control,box,id)){ev.Use();return true;}
                return false;
            }
            railPress.Cancel();return false;
        }
        void DrawPane98(Panel p){
            var ev=Event.current;
            int depth=GUI.depth;
            var old=GUI.matrix;
            bool release=ev.rawType==EventType.MouseUp && ev.button==0;
            try{
                GUI.depth=-200;
                if(HeaderEvent98(p,ev))return;
                float scale=room100.Scale;
                if(ev.type==EventType.Repaint)PaintAgendaTab100();
                position=new Rect(room100.Left/scale,room100.Top/scale-AgendaPane98.First,room100.Width,Height);
                deskScale=scale;
                GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
                GUI.BeginGroup(position);
                try{
                    offsetY=0;marge139=null;helpText=emblemTip=null;overControl=false;
                    TribunePage100(p);
                    bool wide=WideVote115(p);
                    GUI.BeginGroup(new Rect(wide?0:room100.Article,0,wide?room100.Width:Width,Height));
                    try{PanelContent();}finally{GUI.EndGroup();}
                    if(ev.type==EventType.Repaint && !LectureActive128(p))TribuneHint108(p);
                }finally{GUI.EndGroup();}
                PeindreMarge139();
                GUI.matrix=old;
                if(ev.type==EventType.Repaint)PaintEntryHint96();
            }catch(Exception e){PaneProblem98(e);}
            finally{if(release)gesture.Cancel();GUI.matrix=old;GUI.depth=depth;}
        }
    }
}
