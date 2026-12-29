using System;
using System.Linq;
using System.Reflection;
using Amplitude.Framework;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Windows;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Windows;
using HarmonyLib;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // Only Unity's presentation thread owns these references. One inventory per presentation.
        int hudGeneration=-1,fromPartner=-1;
        long lastInventory;
        bool viaDiplomacy,showEntry,shortcut,entryFailed;
        bool embassyAllowed,menuAllowed;
        PauseMenuModalWindow pauseMenu;
        readonly Access.Return afterMenu=new Access.Return();
        UIAbstractShowable historyPopup;
        Rect entry;
        DiplomaticScreen relations;
        UIWindow congressScreen;
        bool atCongress;
        Amplitude.Mercury.UI.Tooltips.MercuryTooltipWindow tooltip;
        MethodInfo dismissTooltip;
        void HideTooltipOverDesk(){
            if(!open || dismissTooltip==null || !Visible(tooltip))return;
            try{if(NativeHelp42())return;}catch(Exception){return;}
            try{dismissTooltip.Invoke(tooltip,new object[]{true});}
            catch{dismissTooltip=null;}
        }
        DiplomaticBanner banner;
        EndTurnWindow endTurn;
        UIWindow[] blocking;
        static readonly FieldInfo partnerIndex=AccessTools.Field(typeof(DiplomaticScreen),"lastOtherEmpireIndex");
        static bool Visible(UIWindow w){
            return w!=null && w.Shown && w.UITransform!=null && w.UITransform.VisibleGlobally;
        }
        void EntryError(Exception e){
            open=false;ResetVisit();menuAllowed=embassyAllowed=false;
            HideEntries();afterMenu.Cancel();
            if(entryFailed)return;
            Logger.LogWarning("CONCERT ACCES • "+e);
            entryFailed=true;
        }
        void CheckWindows(){
            atCongress=atMap=shortcut=menuAllowed=embassyAllowed=false;mapPause="carte indisponible";
            try{InspectWindows(permit);}
            catch(Exception e){EntryError(e);}
            if(!atCongress || siegeFonds131!=null && !siegeFonds131.SameSeat(permit))
                OublierScrutin131();
        }
        static bool ReadyWindow(UIWindow w){
            return Visible(w) && w.Visibility==UIAbstractShowable.VisibilityState.Visible;
        }
        static bool Showing(UIAbstractShowable w){
            return w!=null && w.UITransform!=null && w.UITransform.VisibleGlobally && w.Visibility!=UIAbstractShowable.VisibilityState.Invisible;
        }
        void InspectWindows(Permit local){
            if(local==null){
                toolOverview=false;
                open=false;afterMenu.Cancel();
                if(hudGeneration!=-1){ReleaseInput();DropEntries();hudGeneration=-1;}
                return;
            }
            var service=Services.GetService<IWindowsService>();
            if(service==null){toolOverview=false;open=false;afterMenu.Cancel();ReleaseInput();HideEntries();return;}
            if(local.Generation!=hudGeneration){open=false;ReleaseInput();}
            if(local.Generation!=hudGeneration || (!open && clock.ElapsedMilliseconds-lastInventory>3000 &&
                (pauseMenu==null || relations==null || endTurn==null || panel?.Congress==true && congressScreen==null))){
                DropEntries();afterMenu.Cancel();
                lastInventory=clock.ElapsedMilliseconds;
                hudGeneration=local.Generation;
                var all=Resources.FindObjectsOfTypeAll<UIWindow>().Where(x=>x!=null && x.gameObject.scene.IsValid())
                    .OrderByDescending(x=>x.Shown).ToArray();
                tooltip=all.OfType<Amplitude.Mercury.UI.Tooltips.MercuryTooltipWindow>().FirstOrDefault();
                dismissTooltip=tooltip==null?null:AccessTools.Method(tooltip.GetType(),"HideTooltip",new[]{typeof(bool)});
                pauseMenu=all.OfType<PauseMenuModalWindow>().FirstOrDefault();
                banner=all.OfType<DiplomaticBanner>().FirstOrDefault();
                mailRail=all.OfType<NotificationBanner>().FirstOrDefault();
                mailFold=PartOf<UIToggle>(mailRail,"expandToggle");
                endTurn=all.OfType<EndTurnWindow>().FirstOrDefault();
                footerHost100=all.OfType<ControlBanner>().FirstOrDefault();
                management101=all.OfType<ManagementBanner>().FirstOrDefault();
                menu101=all.OfType<MenuBanner>().FirstOrDefault();
                obligations101=all.OfType<MandatoryBanner>().FirstOrDefault();
                relations=all.OfType<DiplomaticScreen>().FirstOrDefault();
                congressScreen=all.OfType<InternationalScreen>().FirstOrDefault();
                historyPopup=relations==null?null:relations.GetComponentInChildren<DiplomaticScreen_HistoryPanel>(true);
                blocking=all.Where(x=>!(x is PauseMenuModalWindow) && (x is MessageModalWindow || x is NotificationImmersiveWindow ||
                    x is LoadSavesScreen || x is BattleScreen || x is BattleArmyScreen ||
                    x.GetType().Name.EndsWith("ModalWindow",StringComparison.Ordinal) ||
                    x.GetType().Name=="SystemSettingsScreen" || x.GetType().Name=="InGameOptionsWindow" ||
                    x.GetType().Name=="TutorialVideosScreen")).ToArray();
                messageSkin=all.OfType<MessageModalWindow>().FirstOrDefault()?.transform;
                ReadHosts();
                mapWindows=all;ProbeWindows(all);
            }
            if(open)RevoirCadres43(false);
            viaDiplomacy=ReadyWindow(relations);
            bool busy=Showing(historyPopup) || Showing(internationalPopup);
            if(!busy && blocking!=null)foreach(var window in blocking)if(Showing(window)){busy=true;break;}
            bool paused=service.IsGamePaused || Showing(pauseMenu) || busy;
            bool map=Visible(endTurn) || Visible(mailRail) || Visible(banner);
            bool full=service.AnyInGameFullScreenOpened;
            bool toolsAvailable=ToolsPermit(Showing(pauseMenu));
            bool video=service.AnyVideoWindowOpened,help=service.IsHelpLayerScreenOpened;
            bool hidden=video || help || !toolsAvailable;
            bool changing=Showing(relations) && (!viaDiplomacy || SwitchingPartner());
            atCongress=CongressAccess.InRoom(ReadyWindow(congressScreen),panel?.Congress==true,viaDiplomacy);
            if(open && insideCongress!=atCongress){open=false;ResetVisit();}
            if(!atCongress)insideCongress=false;
            shortcut=!changing && Access.CanShortcut(true,viaDiplomacy || atCongress,paused,full,hidden);
            embassyAllowed=!changing && Access.CanShow(true,map,viaDiplomacy,paused,full,hidden);
            menuAllowed=Access.CanMenu(true,ReadyWindow(pauseMenu),MenuReady(),busy || hidden || changing,full,viaDiplomacy);
            mapPause=MailTrace.Cause(map,changing,viaDiplomacy,busy,paused,full,video,help,toolsAvailable);
            atMap=!atCongress && mapPause==null && shortcut;
            ProbeState(busy,full,hidden,map);
            if(airPick==null && leaseLocator==null || paused || hidden)FollowVisit(local,paused || hidden);
            if(requestedRuling!=null)FollowRuling(panel);
            if(afterMenu.Pending && afterMenu.Take(local.Generation,local.Turn,clock.ElapsedMilliseconds,
                shortcut && pauseMenu!=null && pauseMenu.Hidden))Reveal();
            if(open)HideTooltipOverDesk();
            if(fault!=null && shortcut && (map || viaDiplomacy) && warnedGeneration!=local.Generation){
                if(!open)Reveal();
                if(open)warnedGeneration=local.Generation;
            }
            TraceHud(map,paused,full);
        }
        partial void ProbeWindows(UIWindow[] all);
        partial void ProbeState(bool busy,bool full,bool hidden,bool map);
        partial void TraceHud(bool map,bool paused,bool full);
        bool insideCongress;
        void Reveal(int agendaTab=-1,int attendu35=-1){
            if(attendu35>=0 && (!viaDiplomacy || PairNow(panel)!=attendu35))return;
            if(atCongress && (!shortcut || !CongressReady()))return;
            if(agendaTab!=-1 && (!atCongress || !shortcut || panel==null || panel.Revision<0 || !panel.Congress || (agendaTab!=7 && agendaTab!=9)))return;
            var fresh=ReadPermit();
            var seat=permit;
            if(fresh==null || !fresh.SameSeat(seat) || fresh.Turn!=seat.Turn || !ToolsPermit(false) || !Capture() || open)return;
            afterMenu.Cancel();
            if(!atCongress || !agendaVisible)HideEntries();
            ResetVisit();fromPartner=-1;
            accueilAudience127=attendu35<0 && Accueil127(fresh,panel);
            if(viaDiplomacy && !accueilAudience127){
                var p=panel;
                fromPartner=PairNow(p);
                if(!fresh.Shows(p) || attendu35>=0 && fromPartner!=attendu35 || !visit.Attach(p,fromPartner))return;
            }
            insideCongress=atCongress;
            OpenDesk();
            if(atCongress && panel!=null && panel.Revision>=0)ChooseAgenda(panel,agendaTab<0?Agenda16.First(panel):agendaTab,false);
            open=true;HideTooltipOverDesk();
            if(viaDiplomacy && fromPartner>=0 && fault==null){
                var p=panel;
                if(fresh.Shows(p) && PairNow(p)==fromPartner)
                    embassyLight121.Read(p,Lobbies.LocalQuestions(Dispatches.For(p,fromPartner)));
            }
        }
    }
}
