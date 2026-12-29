using System;
using Amplitude.Framework;
using Amplitude.Framework.Session;
using Amplitude.Mercury.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Windows;
using HarmonyLib;

namespace Concert {
    public sealed partial class Plugin {
        readonly LobbyChoice109 lobbyChoice109=new LobbyChoice109();
        LobbyScreen salonScreen;
        LobbyPanel110 salonPanel;
        LobbyTab110 salonTab;
        UIToggle salonButton;
        Action<IUIToggle,bool> salonSwitch;
        object salonSession;
        bool salonOpen,salonHooks,salonFailed;

        void HookLobby110(){
            try{
                var screen=typeof(LobbyScreen);
                var args=new[]{typeof(bool)};
                Hook(screen,"Load",Type.EmptyTypes,null,nameof(CaptureSalon110));
                Hook(screen,"PreUnload",Type.EmptyTypes,nameof(ReleaseSalon110),null);
                Hook(screen,"OnEndShow",args,null,nameof(ShowSalon110));
                Hook(screen,"OnBeginHide",args,nameof(HideSalon110),null);
                Hook(screen,"Refresh",Type.EmptyTypes,null,nameof(RefreshSalon110));
                Hook(screen,"SetLocalPlayerReady",args,null,nameof(ReadySalon110));
                salonHooks=true;
            }catch(Exception e){Logger.LogWarning("CONCERT • Nouvelle partie indisponible • "+e.Message);}
        }
        static void CaptureSalon110(LobbyScreen __instance){
            var p=live;
            if(p==null || !p.salonHooks || p.salonScreen==__instance)return;
            p.UnloadSalon110();
            p.salonScreen=__instance;
            try{
                p.salonPanel=new LobbyPanel110();
                p.salonPanel.Capture(__instance);
            }catch(Exception e){p.ReportSalon110(e);p.UnloadSalon110();}
        }
        static void ReleaseSalon110(LobbyScreen __instance){
            var p=live;
            if(p!=null && p.salonScreen==__instance)p.UnloadSalon110();
        }
        static void ShowSalon110(LobbyScreen __instance){
            var p=live;
            if(p==null || !p.salonHooks)return;
            if(p.salonScreen!=__instance)return;
            if(!p.salonOpen)p.ForgetLobby109();
            p.salonOpen=true;
            p.salonFailed=false;
            RefreshSalon110(__instance);
        }
        static void HideSalon110(LobbyScreen __instance){
            var p=live;
            if(p==null || p.salonScreen!=__instance)return;
            p.salonOpen=false;
            p.DetachSalon110();
        }
        // Only native confirmation arms the first save, even when the game
        // displays an additional warning before accepting a new session.
        static void ReadySalon110(LobbyScreen __instance,bool __0,bool __result){
            var p=live;
            if(p!=null && p.salonScreen==__instance)
                p.lobbyChoice109.Ready(p.salonSession,__0 && __result);
        }
        void ForgetLobby109()=>lobbyChoice109.Clear();

        static void RefreshSalon110(LobbyScreen __instance){
            var p=live;
            if(p==null || !p.salonOpen || p.salonFailed || p.salonScreen!=__instance)return;
            try{p.AttachSalon110();}
            catch(Exception e){
                p.salonFailed=true;
                p.ReportSalon110(e);
                p.DetachSalon110();
            }
        }
        void ReportSalon110(Exception e)=>Logger.LogWarning("CONCERT • Nouvelle partie • "+e);
        void AttachSalon110(){
            var session=Services.GetService<ISessionService>()?.Session;
            if(session==null || !session.IsOpened || session.SessionMode!=SessionMode.Offline ||
                salonScreen.IsMultiplayerSave || !ReferenceEquals(session,PartOf<object>(salonScreen,"session"))){
                // A final refresh can lose the session before OnBeginHide.
                // Close preserves the confirmed choice until the first save or Step.
                if(salonSession!=null)DetachSalon110();
                return;
            }
            CheckLanguage();
            if(ReferenceEquals(salonSession,session)){
                if(salonPanel.AwaitingArt)RefreshArt110();
                salonTab.Layout();
                if(salonPanel.NeedsTranslation)ApplySalon110();
                return;
            }
            if(salonSession!=null)DetachSalon110();
            var tabs=PartOf<IUIToggle[]>(salonScreen,"leftTabToggles");
            var panels=PartOf<UIPanel[]>(salonScreen,"centerPanels");
            int index=Array.IndexOf(tabs,PartOf<UIToggle>(salonScreen,"dlcTabToggle"));
            if(index<0 || tabs.Length!=panels.Length)
                throw new InvalidOperationException("Navigation native incohérente");

            salonPanel.Build(salonScreen,ApplySalon110);
            RefreshArt110();
            salonTab=new LobbyTab110();
            salonButton=salonTab.Create(salonScreen);
            salonSwitch=(Action<IUIToggle,bool>)Delegate.CreateDelegate(typeof(Action<IUIToggle,bool>),salonScreen,
                AccessTools.Method(typeof(LobbyScreen),"LeftTabToggle_Switch",new[]{typeof(IUIToggle),typeof(bool)}));
            salonButton.Switch+=salonSwitch;
            salonScreen.CenterPanelSwitch+=salonPanel.Switched;
            // Keep each toggle paired with its own panel, including other mods.
            AccessTools.Field(typeof(LobbyScreen),"leftTabToggles").SetValue(salonScreen,
                Salon110.Insert<IUIToggle>(tabs,index,salonButton));
            AccessTools.Field(typeof(LobbyScreen),"centerPanels").SetValue(salonScreen,
                Salon110.Insert<UIPanel>(panels,index,salonPanel.Panel));
            salonSession=session;
            lobbyChoice109.Enter(session);
            salonPanel.Begin();
            ApplySalon110();
            salonTab.Layout();
            var area=salonButton.UITransform;
            Logger.LogInfo("CONCERT COLONNE • "+area.GlobalRect+" • visible "+area.VisibleGlobally+" • parent "+salonButton.transform.parent.name);
            Logger.LogInfo("CONCERT SALON • rubrique avant Contenu • 3 profils • "+(salonPanel.HasRows?Salon110.Flags.Length:0)+" options • "+L.Code);
        }
        void RefreshArt110(){
            var donor=PartOf<LobbyScreen_GameOptionsPanel>(salonScreen,"difficultyOptionsPanel");
            salonPanel.Illustrate(PartOf<GameOptionCard[]>(donor,"allOptionCards"));
        }
        void ApplySalon110(){
            var draft=salonPanel.Draft;
            if(draft==null)return;
            salonPanel.Sync();
            lobbyChoice109.Apply(salonSession,draft.Value,draft.Explicit && salonPanel.HasRows);
            salonTab.Title("Concert",draft.Explicit?L.F(Salon110.Names[draft.Preset]):Choix125.Pending,draft.ColumnHint);
        }
        void DetachSalon110(){
            salonSession=null;
            lobbyChoice109.Close();
            try{
                if(salonScreen!=null && salonTab!=null){
                    var tabs=PartOf<IUIToggle[]>(salonScreen,"leftTabToggles");
                    var panels=PartOf<UIPanel[]>(salonScreen,"centerPanels");
                    if(tabs!=null && !ReferenceEquals(salonButton,null))
                        AccessTools.Field(typeof(LobbyScreen),"leftTabToggles").SetValue(salonScreen,
                            Salon110.Remove<IUIToggle>(tabs,salonButton));
                    if(panels!=null)
                        AccessTools.Field(typeof(LobbyScreen),"centerPanels").SetValue(salonScreen,
                            Salon110.Remove<UIPanel>(panels,salonPanel.Panel));
                    salonScreen.CenterPanelSwitch-=salonPanel.Switched;
                    if(salonButton!=null && salonSwitch!=null)salonButton.Switch-=salonSwitch;
                }
                salonPanel?.End();
            }catch(Exception e){ReportSalon110(e);}
            try{salonTab?.Dispose();}catch(Exception e){ReportSalon110(e);}
            salonButton=null;
            salonSwitch=null;
            salonTab=null;
        }
        void UnloadSalon110(){
            salonOpen=false;
            DetachSalon110();
            try{salonPanel?.Dispose();}catch(Exception e){ReportSalon110(e);}
            salonScreen=null;
            salonPanel=null;
        }
    }
}
