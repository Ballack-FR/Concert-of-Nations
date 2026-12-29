using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Amplitude.UI;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        // This is an optional binding. Concert.dll has no assembly reference to GUI Tools,
        // DevTools, the launcher or the profile preparer.
        const string GuiToolsId="DevTools.Humankind.GUITools";
        const string DevToolsId="Modding.Humankind.DevTools";
        bool toolMode,toolError,toolBusy;
        volatile bool toolOverview,toolRegistered;
        MethodInfo addToolUnload,removeToolUnload;
        Func<int,UnityEngine.Object> toolTerrain;
        PropertyInfo viewMode,hasScenario,canDraw,shouldDraw,hideTools;
        FieldInfo mappedKeys;
        MethodInfo toolObject,toolRect;
        Type floating;
        readonly List<Component> toolWindows=new List<Component>(24);
        void Start(){
            if(!ready)return;
            try{
                var all=Chainloader.PluginInfos;
                if(!all.TryGetValue(GuiToolsId,out var gui) || gui.Instance==null)return;
                if(gui.Metadata.Version.ToString()!=new System.Version(2,3,0,0).ToString() || !all.TryGetValue(DevToolsId,out var dev) ||
                   dev.Instance==null || dev.Metadata.Version.ToString()!=new System.Version(1,7,1,0).ToString()){
                    Logger.LogWarning("CONCERT OUTILS • version non reconnue");
                    return;
                }
                toolMode=true;
                var surface=gui.Instance.GetType().Assembly;
                var core=dev.Instance.GetType().Assembly;
                var controller=surface.GetType(GuiToolsId+".UI.ViewController",true);
                viewMode=Property(controller,"ViewMode");
                hasScenario=Property(surface.GetType(GuiToolsId+".MainTools",true),"IsScenarioEditorWindowEnabled");
                floating=core.GetType(DevToolsId+".DeveloperTools.UI.FloatingToolWindow",true);
                canDraw=Property(floating,"IsVisible");
                shouldDraw=Property(floating,"ShouldBeVisible");
                hideTools=Property(floating,"HideAllGUITools");
                toolObject=AccessTools.Method(core.GetType(DevToolsId+".DevTools",true),"GetGameObject",Type.EmptyTypes);
                toolRect=AccessTools.Method(floating,"GetWindowRect",Type.EmptyTypes);
                mappedKeys=AccessTools.Field(core.GetType(DevToolsId+".Core.ActionManager",true),"_mappedActions");
                if(toolObject==null || toolRect==null || mappedKeys==null)throw new MissingMemberException("GUI Tools");
                var events=core.GetType(DevToolsId+".Core.GameEventController",true);
                addToolUnload=AccessTools.Method(events,"add_OnGameHasUnloaded",new[]{typeof(Action)});
                removeToolUnload=AccessTools.Method(events,"remove_OnGameHasUnloaded",new[]{typeof(Action)});
                if(addToolUnload==null || removeToolUnload==null)throw new MissingMemberException("GUI Tools • session");
                // The optional terrain service lives in an extra game assembly. Resolve its
                // exact type from the installed overlay without coupling the plain build to it.
                var hex=surface.GetType(GuiToolsId+".UI.HexOverlay",true);
                var terrain=Property(hex,"HexDrawingService").PropertyType;
                if(terrain.FullName!="Amplitude.Mercury.Terrain.TerrainDebuggingService")throw new MissingMemberException("GUI Tools • terrain");
                var find=typeof(Amplitude.Graphics.RenderContextAccess).GetMethod("GetInstance",new[]{typeof(int)}).MakeGenericMethod(terrain);
                toolTerrain=(Func<int,UnityEngine.Object>)Delegate.CreateDelegate(typeof(Func<int,UnityEngine.Object>),find);
                Hook(hex,"Draw",Type.EmptyTypes,nameof(ToolTerrainReady),null);
                // Les raccourcis et les fenêtres ont des règles différentes pendant la lecture.
                Hook(core.GetType(DevToolsId+".Core.RuntimeActionMapper",true),"InvokeAction",
                     new[]{typeof(string)},nameof(ToolSurfaceFree),null);
                Hook(floating,"OnGUI",Type.EmptyTypes,nameof(ToolWindow139d),nameof(ToolCapture139d));
                Hook(surface.GetType(GuiToolsId+".UI.BackScreenWindowBase",true),"OnGUI",
                     Type.EmptyTypes,nameof(ToolWindow139d),nameof(ToolCapture139d));
                Logger.LogInfo("CONCERT OUTILS • GUI Tools "+gui.Metadata.Version+" • DevTools "+dev.Metadata.Version);
            }catch(Exception e){ToolProblem(e);}
        }
        static PropertyInfo Property(Type type,string name){
            return AccessTools.Property(type,name)??throw new MissingMemberException(type.Name,name);
        }
        // Un même événement est envoyé à plusieurs fenêtres. Chaque
        // instance doit avoir reçu son propre appui avant le relâchement.
        readonly Dictionary<int,int> toolButton139d=new Dictionary<int,int>();
        int toolControl139d;
        void ResetToolPress139d(){
            if(toolButton139d.Count>0)toolButton139d.Clear();
            toolControl139d=0;
        }
        static bool ToolWindow139d(Component __instance,out bool __state){
            __state=false;
            var p=live;
            if(ReferenceEquals(p,null))return true;
            bool free=ToolSurfaceFree();
            if(free || !Application.isFocused){
                p.ResetToolPress139d();
                if(free)return true;
            }
            var ev=Event.current;
            if(ev==null)return false;
            if(ev.type==EventType.Layout || ev.type==EventType.Repaint)return true;
            int id=__instance.GetInstanceID();
            if(ev.rawType==EventType.MouseDown || ev.rawType==EventType.MouseUp && ev.type!=EventType.MouseUp){
                p.toolButton139d.Remove(id);
                if(p.toolButton139d.Count==0)p.toolControl139d=0;
            }
            if(ev.type!=EventType.MouseMove && ev.type!=EventType.ScrollWheel &&
               ev.type!=EventType.MouseDown && ev.type!=EventType.MouseDrag && ev.type!=EventType.MouseUp)return false;

            // Le Congrès réserve les premières unités à la rangée native. Sa
            // position virtuelle peut donc commencer au-dessus de la barre.
            var r=p.position;
            float scale=p.deskScale,top=r.y+(p.inPane98?AgendaPane98.First:0);
            var point=ev.mousePosition;
            bool outside=Application.isFocused && !p.toolError && !p.toolBusy &&
                scale>0 && r.width>0 && r.height>0 &&
                (point.x<r.x*scale-1 || point.x>(r.x+r.width)*scale+1 ||
                 point.y<top*scale-1 || point.y>(r.y+r.height)*scale+1);
            if(ev.type==EventType.MouseDown){
                if(!outside || GUIUtility.hotControl!=0)return false;
                p.toolButton139d[id]=ev.button;
                p.toolControl139d=0;
                __state=true;
            }else if(ev.type==EventType.MouseDrag || ev.type==EventType.MouseUp){
                if(!p.toolButton139d.TryGetValue(id,out var button) || ev.button!=button)return false;
                if(!outside || ev.type==EventType.MouseUp){
                    p.toolButton139d.Remove(id);
                    // Ne libérer que le contrôle pris par les outils sur cet appui.
                    if(!outside && p.toolControl139d!=0 && GUIUtility.hotControl==p.toolControl139d)
                        GUIUtility.hotControl=0;
                    p.toolControl139d=0;
                }
            }
            return outside;
        }
        static void ToolCapture139d(bool __state){
            if(__state && !ReferenceEquals(live,null))live.toolControl139d=GUIUtility.hotControl;
        }
        static bool ToolSurfaceFree(){
            var p=live;
            return ReferenceEquals(p,null) || !p.HudSolo144() || ToolGate.SurfaceFree(p.ready,p.open,p.permit!=null);
        }
        static bool ToolTerrainReady(){
            var p=live;
            // Presentation may already have released its graphics context on the last repaint.
            return ReferenceEquals(p,null) || !p.ready || p.Session144(p.owner??Native.Current)==null || (Amplitude.Mercury.Presentation.Presentation.IsPresentationRunning &&
                p.toolTerrain(0)!=null);
        }
        // DevTools 1.7.1 unloads the game at the end of the session and again
        // on destruction. The first call clears every one-shot subscription.
        bool quittingTools;
        void OnApplicationQuit(){
            quittingTools=true;
            if(!toolMode || addToolUnload==null || removeToolUnload==null)return;
            try{ListenForToolUnload();}
            catch(Exception e){ToolProblem(e);}
        }
        static void ToolSessionClosed(){
            var p=live;
            if(ReferenceEquals(p,null))return;
            p.ResetToolSession();
        }
        void ResetToolSession(){
            // DevTools clears its one-shot handlers on unload. No Unity APIs on this thread.
            toolOverview=toolRegistered=false;
        }
        void DetachTools(){
            if(quittingTools || !toolRegistered)return;
            try{removeToolUnload.Invoke(null,new object[]{(Action)ToolSessionClosed});}
            catch(Exception e){ToolProblem(e);}
            ResetToolSession();
        }
        void ListenForToolUnload(){
            // Subscribe only our static delegate. Do not retain game objects or
            // interfere with other listeners, even when reloading a module.
            var listener=new object[]{(Action)ToolSessionClosed};
            removeToolUnload.Invoke(null,listener);
            addToolUnload.Invoke(null,listener);
            toolRegistered=true;
        }
        void UpdateToolView(int mode,bool menu){
            if(!toolRegistered)ListenForToolUnload();
            toolOverview=ToolGate.Overview(mode,menu) && Capture();
        }
        void ToolProblem(Exception e){
            toolOverview=false;
            if(toolError)return;
            toolError=true;
            Logger.LogWarning("CONCERT OUTILS • liaison suspendue • "+e);
        }
        bool ToolsPermit(bool menu){
            if(!toolMode)return true;
            if(toolError)return false;
            try{
                int mode=Convert.ToInt32(viewMode.GetValue(null,null));
                bool scenario=(bool)hasScenario.GetValue(null,null);
                UpdateToolView(mode,menu);
                bool allowed=ToolGate.Allows(true,mode,scenario,menu);
                if(toolBusy==allowed){
                    toolBusy=!allowed;
                    Logger.LogInfo("CONCERT OUTILS • vue "+mode+" • accès "+allowed);
                }
                return allowed;
            }catch(Exception e){ToolProblem(e);return false;}
        }
        string EffectiveShortcut=>ReservedByTools()?"":hotkey;
        bool ReservedByTools(bool pressing=false){
            if(!toolMode || shortcutKey==KeyCode.None)return false;
            try{
                var keys=mappedKeys.GetValue(null) as Dictionary<KeyboardShortcut,string>;
                if(keys!=null)foreach(var key in keys.Keys){
                    if(key.MainKey!=shortcutKey)continue;
                    bool chord=key.Modifiers.Any();
                    if(ToolGate.Reserved((int)shortcutKey,(int)key.MainKey,chord,
                       pressing && chord && key.Modifiers.All(k=>Input.GetKey(k))))return true;
                }
                return false;
            }catch(Exception e){ToolProblem(e);return true;}
        }
        bool ShortcutPressed(){
            if(shortcutKey==KeyCode.None || !Input.GetKeyDown(shortcutKey))return false;
            if(!toolMode)return true;
            return !ReservedByTools(true) && !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift)
                && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl)
                && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt);
        }
        bool ToolsCover(Access.Box cell)=>ToolsCover(cell,out _);
        bool ToolsCover(Access.Box cell,out Access.Box obstacle){
            obstacle=default;
            if(!toolMode)return false;
            if(toolError)return true;
            try{
                var view=UIHierarchyManager.Instance?.MainFullscreenView;
                if(view==null)return true;
                if((bool)hideTools.GetValue(null,null))return false;
                var host=toolObject.Invoke(null,null) as GameObject;
                if(host==null)return true;
                toolWindows.Clear();
                host.GetComponents(floating,toolWindows);
                foreach(var window in toolWindows){
                    if(window==null || !window.gameObject.activeInHierarchy ||
                       !(bool)canDraw.GetValue(window,null) || !(bool)shouldDraw.GetValue(window,null))continue;
                    var bounds=(Rect)toolRect.Invoke(window,null);
                    var rect=ToBox(view.ScreenRectToStandardizedRect(bounds));
                    if(cell.Conflicts(rect)){obstacle=rect;return true;}
                }
                return false;
            }catch(Exception e){ToolProblem(e);return true;}
            finally{toolWindows.Clear();}
        }
    }
}
