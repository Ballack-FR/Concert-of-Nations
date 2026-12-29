using System;
using Amplitude.Framework;
using Amplitude.Framework.Session;
using Amplitude.Mercury.Sandbox;
using HarmonyLib;
namespace Concert {
    public sealed partial class Plugin {
        // The simulation owns the campaign. The lobby only hands over a draft
        // once, at whichever arrives first, a normal save or the first Step.
        string settingsGame109;
        bool legacy109,excluded109,template114,confirmed125;

        void ClearSettings109(){
            settingsGame109=null;
            legacy109=excluded109=template114=confirmed125=false;
            Rules109.Active=Modules109.All;
        }

        void RestoreSettings109(string game,Modules109? options){
            settingsGame109=game;
            legacy109=!options.HasValue;
            Rules109.Active=options??Salon110.Public;
        }

        void RestoreScenario114(object box,string game,bool hasJournal,Modules109? stored,
            Modules109? choice,object origin,bool chosen){
            // ThreadStart also loads ordinary saves and community scenarios, both with a stable ID.
            // Only the initial ScenarioStartSettings load precedes a native Guid.NewGuid().
            if(ReferenceEquals(box,Native.Current) &&
                !(bool)AccessTools.Property(Native.Sandbox,"IsInitialized").GetValue(box,null)){
                var start=AccessTools.Property(Native.Sandbox,"SandboxThreadStartSettings").GetValue(null,null);
                if(start is SandboxThreadStartSettings &&
                    AccessTools.Field(typeof(SandboxThreadStartSettings),"Parameter").GetValue(start) is ScenarioStartSettings scenario &&
                    scenario.SessionMode==SessionMode.Offline){
                    object session=origin==null || stored.HasValue?null:Services.GetService<ISessionService>()?.Session;
                    confirmed125=!stored.HasValue && choice.HasValue && chosen && origin!=null && ReferenceEquals(origin,session);
                    stored=Scenario114.Options(hasJournal,stored,choice,origin,session);
                    template114=true;
                }
            }
            RestoreSettings109(game,stored);
        }

        bool BindSettings109(object box){
            var session=Session144(box);
            if(excluded109 || session==null)return false;
            if(owner==null){
                boundSession144=session;
                owner=box;
                var choice=lobbyChoice109.TakeConfirmed(out var origin,out var chosen);
                // No permission crosses an unrelated offline session.
                bool same=origin!=null && ReferenceEquals(origin,session);
                confirmed125=same && chosen;
                RestoreSettings109(Native.Id(box),same || choice==Modules109.None?choice:null);
            }
            if(!ReferenceEquals(owner,box))return false;
            return Scenario114.Bind(ref template114,ref settingsGame109,Native.Id(box));
        }
    }
}
