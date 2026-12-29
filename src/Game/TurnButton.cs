using System;
using System.Threading;
using Amplitude.Framework;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Windows;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        readonly TurnPress turnPress=new TurnPress();
        bool turnBound;
        void BindTurnButton(){
            try{
                Hook(typeof(EndTurnWindow),"EndTurnButton_LeftClick",new[]{typeof(IUIButton)},nameof(CheckTurnClick),null);
                Hook(typeof(MandatoryBanner_Item),"Button_LeftClick",new[]{typeof(IUIButton)},nameof(CheckMandatoryClick42),null);
                turnBound=true;
            }catch(Exception e){Logger.LogWarning("Bouton de fin de tour indisponible • "+e.Message);}
            if(turnBound)BindOutside99();
        }

        bool InterfaceContext(Panel p){
            bool room=RoomReady100();
            if(!ready || !open || fault!=null || p==null || p.Revision<0 || !UnityEngine.Application.isFocused ||
               !shortcut || (!atMap && !viaDiplomacy && !room) || atCongress && !room || afterMenu.Pending || visit.Waiting ||
               sendVisit || requestedRuling!=null || airPick!=null || leaseLocator!=null || toolOverview ||
               toolBusy || toolError || gesture.Active || dragButton>=0 || GUIUtility.hotControl!=0 ||
               Volatile.Read(ref queued)!=null || Volatile.Read(ref activation)>=0 ||
               ModifiedKey() || !Presentable(p) || !room && (inPane98 || insideCongress) || Showing(internationalPopup))return false;
            var windows=Services.GetService<IWindowsService>();
            if(windows==null || windows.IsGamePaused || windows.AnyVideoWindowOpened || windows.IsHelpLayerScreenOpened ||
               !viaDiplomacy && !room && windows.AnyInGameFullScreenOpened || Showing(pauseMenu) || Showing(historyPopup) ||
               blocking==null || !ToolsPermit(false))return false;
            foreach(var modal in blocking)if(Showing(modal))return false;
            var fresh=ReadPermit();
            return fresh!=null && fresh.SameSeat(permit) && fresh.Shows(p);
        }
        bool TurnContext(Panel p){
            VerifierConfirmation136(p);
            return (ReadyWindow(endTurn) || ReadyWindow(obligations101)) &&
                String.IsNullOrEmpty(confirmKey) && answering==null && pendingCredit==null && InterfaceContext(p);
        }

    }
}
