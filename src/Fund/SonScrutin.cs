using System;
using Amplitude.Mercury.UI;
using AudioEvent = Amplitude.UI.Audio.AudioEvent;
using Amplitude.UI.Interactables;

namespace Concert {
    public sealed partial class Plugin {
        // Appel unique après confirmation du bulletin local, sur le fil de présentation.
        void SonScrutin131(){
            try {
                if(congressScreen==null)return;
                var panel=PartOf<InternationalScreen_CrisisVotePanel>(congressScreen,"crisisVotePanel");
                if(panel==null)return;
                // Le même modèle sert aux deux camps, même si aucune crise n'est ouverte.
                var side=PartOf<InternationalScreen_CrisisVoteSide>(panel,"crisisSideSample");
                if(side==null)return;
                var button=PartOf<UIButton>(side,"button");
                if(button!=null)button.TryTriggerAudioEvent(AudioEvent.Interactivity.LeftClick);
            } catch(Exception){
                // Une défaillance de présentation ne doit jamais interrompre ni répéter un vote.
            }
        }
    }
}
