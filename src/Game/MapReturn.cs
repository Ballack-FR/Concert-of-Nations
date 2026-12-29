using System;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Presentation;
using UnityEngine;
using Scene=Amplitude.Mercury.Presentation.Presentation;
namespace Concert {
    public sealed partial class Plugin {
        MapReturn119 mapReturn119;
        long retryUntil119;
        void RequestMap119(Panel p,Return117 origin,bool retry,int register=-1){
            if(mapReturn119!=null || !open || p!=panel || atCongress || register<0 && origin?.GlobalMail!=true)return;
            mapReturn119=new MapReturn119(p,origin,register,retry,clock.ElapsedMilliseconds);
            gesture.Cancel();confirmKey="";sendVisit=false;
        }
        void FollowMap119(Panel p,Permit token){
            var route=mapReturn119;
            try{
                var fresh=ReadPermit();
                if(!route.Current(p,clock.ElapsedMilliseconds) || fresh==null || !fresh.SameSeat(token) ||
                   !fresh.Shows(p) || atCongress){open=false;return;}
                var cursor=Scene.PresentationCursorController;
                if(cursor==null){open=false;return;}
                if(!route.Sent){
                    route.Sent=true;
                    if(viaDiplomacy || Showing(relations) || !(cursor.CurrentCursor is DefaultCursor))cursor.ChangeToDefaultCursor(true);
                    return;
                }
                if(!atMap || viaDiplomacy || Showing(relations) || !(cursor.CurrentCursor is DefaultCursor))return;
                ResetVisit();fromPartner=-1;position=Rect.zero;
                Choose(p,route.Tab<0?5:route.Tab,false);
                if(route.Origin?.Tasks==true && (route.Tab==Air31.Bureau || route.Tab==10)){
                    bool air=route.Tab==Air31.Bureau;
                    if(Air31.Travail(p,-1,air).Length>0){
                        mineMode=air?Air31.Taches:3;
                        mineFirst=route.Origin.First;
                    }
                }
                if(route.Tab<0){
                    ShowMail115(p,true);mailView.First=route.Origin.First;
                    if(route.Retry)retryUntil119=clock.ElapsedMilliseconds+8000;
                }
            }catch(Exception e){
                Logger.LogWarning("CONCERT • retour à la carte interrompu • "+e.GetType().Name);open=false;
            }finally{if(!open)ResetVisit();}
        }
    }
}
