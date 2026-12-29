using System;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Helpers;
using UnityEngine;
using UiGame=Amplitude.Mercury.Interop.Snapshots;
namespace Concert {
    public sealed partial class Plugin {
        AgendaLetter116 pendingAgenda116,fundLetter116;
        Permit agendaSeat116;
        long agendaUntil116;
        bool agendaSent116;
        int agendaFirst40;

        bool RequestAgenda116(Panel p,DispatchItem item){
            if(item==null || !item.Institutional || !p.Congress || !atMap || viaDiplomacy ||
                permit==null || !permit.Shows(p) || pendingAgenda116!=null)return false;
            retourCourrier136=null;
            agendaFirst40=mailView.Active?mailView.First:0;
            pendingAgenda116=new AgendaLetter116(p,item);
            agendaSeat116=permit;agendaUntil116=clock.ElapsedMilliseconds+4000;agendaSent116=false;
            // A native transition must never render the Concert trade page underneath.
            open=false;ResetVisit();
            return true;
        }
        void ReturnToMail116(Panel p){
            retourCourrier136=agendaSeat116;
            pendingAgenda116=null;agendaSeat116=null;
            if(open || !atMap || !shortcut || p!=panel)return;
            Reveal();
        }
        void Arrived116(Panel p,DispatchItem item){
            pendingAgenda116=null;agendaSeat116=null;
            // End only this preview. The item still counts until a real order succeeds.
            if(item!=null){inbox.Sync(p);inbox.ReadVisible(new[]{item});embassyLight121.Read(p,new[]{item});}
        }
        // Run only from Update after InspectWindows. A native window is requested
        // once. During the animation there is no shortcut and no usable tab yet.
        void FollowAgenda116(){
            var link=pendingAgenda116;
            if(link==null){ConserverCourrier136(panel);return;}
            var p=panel;
            try{
                if(open || viaDiplomacy || fault!=null || Input.GetKeyDown(KeyCode.Escape) ||
                    !Application.isFocused || !agendaSeat116.SameSeat(permit) || !agendaSeat116.Shows(p) ||
                    permit.Turn!=p.Turn || !Agenda16.Enabled(link.Tab)){
                    pendingAgenda116=null;agendaSeat116=null;return;
                }
                if(clock.ElapsedMilliseconds>=agendaUntil116 || !p.Congress){ReturnToMail116(p);return;}
                if(agendaSent116 && (!CongressReady() || !shortcut || Showing(internationalPopup)))return;
                var fresh=ReadPermit();
                if(!agendaSeat116.SameSeat(fresh) || !fresh.Shows(p) || p!=panel)return;
                var item=link.Resolve(p);
                if(!agendaSent116){
                    if(item==null || !atMap || !shortcut || !OpenAgendaWindow116(p,item)){
                        ReturnToMail116(p);return;
                    }
                    agendaSent116=true;
                    return;
                }
                // Native replies stay entirely in the game's own crisis panel.
                if(link.NativeReply){
                    // The native window has already been asked for this crisis.
                    // Never put Sanctions on top if its verdict changes during opening.
                    if(item==null || !NativeCrisis116(p,p.Rulings[item.Index],true)){
                        Arrived116(p,null);return;
                    }
                    if(mode98!=null && (InternationalScreenMode)mode98.GetValue(congressScreen)!=InternationalScreenMode.Crisis)return;
                    Arrived116(p,item);return;
                }
                Reveal(link.Tab);
                if(!open || !insideCongress)return;
                if(p!=panel){open=false;return;}
                if(link.Tab==7){
                    fundMode=2;fundLetter116=link;
                }else if(item!=null){
                    if(item.IsRuling)caseRuling=item.Id;
                    else SelectHearing(item.Ballot(p));
                }
                Arrived116(p,item);
            }catch(Exception e){
                Logger.LogWarning("CONCERT COURRIER • ouverture du Congrès • "+e.GetType().Name);
                ReturnToMail116(p);
            }
        }
        bool OpenAgendaWindow116(Panel p,DispatchItem item){
            var screen=congressScreen as InternationalScreen;
            var data=UiGame.InternationalSnapshot?.PresentationData;
            if(screen==null || !screen.Hidden || data==null || data.LocalEmpireIndex!=p.Who ||
                !data.IsInternationalUnlocked || !WindowsUtils.CanOpenWindowFromShortcut(screen))return false;
            if(pendingAgenda116.NativeReply){
                var r=p.Rulings[item.Index];
                if(!NativeCrisis116(p,r,true))return false;
                screen.SetNextOpenMode(InternationalScreenMode.Crisis,r.Pool);
            }
            WindowsUtils.ShowWindow(screen,false);
            return true;
        }
    }
}
