using System;
using System.Linq;
using System.Threading;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        string incoming="";
        KeyCode shortcutKey=KeyCode.F8;
        string hotkey="F8";
        int orderNumber,correspondent=-1,example,shownLetter;
        volatile ReplyNote reply;
        Draft draft;
        Example[] models=new Example[0];
        Panel examplesFor;
        int audienceHost115=-1;
        bool examplesEmbassy;
        object examplesLanguage;
        Modules109 examplesOptions;
        void Preferences(){
            string key=Config.Bind("Interface","Touche","F8","Ouvrir ou fermer Concert. Valeurs admises F6, F7, F8, F9, F10 et Aucun.").Value.Trim();
            if(key.Equals("Aucun",StringComparison.OrdinalIgnoreCase)){
                shortcutKey=KeyCode.None;hotkey="";
            }else if(new[]{"F6","F7","F8","F9","F10"}.Contains(key.ToUpperInvariant())){
                hotkey=key.ToUpperInvariant();shortcutKey=(KeyCode)Enum.Parse(typeof(KeyCode),hotkey);
            }
        }
        partial void ResetConversation(){
            correspondent=-1;example=0;shownLetter=0;
            incoming="";draft=null;examplesFor=null;
        }
        void ClearPreview(){
            draft=null;shownLetter=0;message="";
        }
        void OpenRecord(Panel p,ReplyNote note){
            int mode;
            int k=note.Page(p,out mode);
            if(k<0 || !EnabledTab(note.Tab)){Choose(p,3);return;}
            Choose(p,note.Tab);
            filed=note;page=k;
            switch(note.Tab){
                case 6:creditMode=mode;break;
                case 8:pactMode=mode;supportPick=mode==2?p.Appeals[k].Id:-1;frontList=false;break;
                case 9:ruleMode=mode;break;
                case 10:mineMode=mode;break;
            }
        }
        void ConversationBody(Panel p,Link link){
            int who=link.Empire;
            if(correspondent!=who || examplesEmbassy!=viaDiplomacy || !ReferenceEquals(examplesLanguage,L.Identity) ||
                examplesOptions!=Rules109.Active){
                correspondent=who;incoming="";example=0;ClearPreview();examplesFor=null;
                examplesEmbassy=viaDiplomacy;examplesLanguage=L.Identity;examplesOptions=Rules109.Active;
            }
            if(!ReferenceEquals(p,examplesFor)){
                models=Audience.Examples(p,who,viaDiplomacy,NameOf);examplesFor=p;
                if(example>=models.Length)example=0;
            }
            if(draft!=null && draft.Ready && !draft.Current(p,who,incoming))
                draft=Dialogue.Refuse(L.T("La situation a changé. Examinez à nouveau la proposition avant tout envoi."));
            var note=reply;
            bool waiting=shownLetter!=0 && (note==null || !note.Matches(p,who,shownLetter));
            bool sending=Volatile.Read(ref queued)!=null || waiting;
            BandeauRelation134(21,who,NameOf(who),link);
            if(models.Length==0)return;
            int previous=example;
            if(Button(305,174,34,32,"‹"))example=(example+models.Length-1)%models.Length;
            if(Button(627,174,34,32,"›"))example=(example+1)%models.Length;
            var modelEntry=models[example];
            Text(340,173,285,34,modelEntry.Name+"    "+(example+1)+" / "+models.Length,Gold,15,true,TextAnchor.MiddleCenter);
            Help(new Rect(341,174,284,32),Tip16.Card(modelEntry.Name,modelEntry.Text));
            Help(new Rect(670,173,187,34),Tip16.Card(modelEntry.Name,modelEntry.Text));
            if(Button(670,173,187,34,modelEntry.Sites?modelEntry.Name:L.T("Utiliser l’exemple"),false,!sending)){
                if(modelEntry.Sites){
                    if(!EnabledTab(10) || !LiveContact(p,who))return;
                    ClearPreview();incoming="";GUI.FocusControl(null);
                    Choose(p,10);MineList(0);
                    if(!viaDiplomacy)audienceHost115=who;
                    return;
                }
                ClearPreview();incoming=modelEntry.Text;GUI.FocusControl(null);
            }
            if(previous!=example && !modelEntry.Sites && incoming==models[previous].Text && draft==null && !sending){
                ClearPreview();incoming=modelEntry.Text;GUI.FocusControl(null);
            }
            Text(307,211,545,29,L.T("Votre message"),White,14,true);
            Text(659,211,196,29,incoming.Length+" / "+French.Maximum,Quiet,12,false,TextAnchor.MiddleRight);
            string after=FieldText(307,241,548,incoming,French.Maximum);
            if(after!=incoming){incoming=after;ClearPreview();}
            if(incoming.Length==0 && GUI.GetNameOfFocusedControl()!="f307.241")
                Text(316,241,525,33,L.T("Écrivez ici ou choisissez un exemple ci-dessus."),Quiet,13);
            bool words=!String.IsNullOrWhiteSpace(incoming);
            if(Button(307,282,172,35,L.T("Examiner"),true,words && !sending)){
                ClearPreview();draft=Dialogue.Read(p,who,incoming,Intent.Unknown,Product,viaDiplomacy,NameOf,Place108);GUI.FocusControl(null);
            }
            if(Button(488,282,114,35,L.T("Effacer"),false,words && !sending)){ClearPreview();incoming="";GUI.FocusControl(null);}
            Caps(new Rect(609,282,245,35),L.T("Hors connexion"),Quiet,9.9f,TextAnchor.MiddleRight);
            Fill(307,325,547,1,Raised);
            if(waiting){
                Text(308,350,527,72,L.T("Votre proposition est en cours d’examen."),Gold,15);return;
            }
            if(shownLetter!=0 && note!=null && note.Matches(p,who,shownLetter)){
                Text(307,330,544,40,note.Heading,Teal,18,true);
                Text(307,367,542,73,L.F("TurnShort",note.Turn)+"    •    "+note.Body,White,14);
                if(Button(307,457,236,36,L.T("Nouvel échange"))){ClearPreview();incoming="";GUI.FocusControl(null);}
                if(Button(557,457,297,36,L.T("Ouvrir le dossier"),true))OpenRecord(p,note);
                return;
            }
            if(draft==null){
                Text(307,333,543,35,L.T(Government.Label(link.Leadership.Policy)),Gold,17,true);
                Text(307,371,542,60,L.T(Government.Aim(link.Leadership.Policy))+(L.Cjk?"。":"."),White,15);
                string hint=L.Code!="fr-FR"?L.T("Modifiez les chiffres de l’exemple. Examinez la proposition puis confirmez pour l’envoyer."):L.T("Examiner prépare une proposition. Seule votre confirmation permet l’envoi.");
                Text(307,434,543,65,hint,Quiet,14);
                return;
            }
            Text(307,330,544,36,draft.Heading,draft.Ready?Gold:Teal,18,true);
            Text(307,363,545,81,draft.Body,White,14);
            Help(new Rect(307,330,545,114),Tip16.Card(draft.Heading,draft.Body));
            if(draft.Ready){
                Text(307,448,263,55,L.F("PendingLetter",p.Turn),Quiet,13);
                string send=draft.Tab==9?L.T("Confirmer le boycott"):L.T("Confirmer l’envoi");
                if(Button(579,453,274,40,send,true,!sending)){
                    if(!DecisionAllowed(p))return;
                    var cmd=draft.Confirm(p,who,incoming,viaDiplomacy);
                    if(cmd==null){draft=Dialogue.Refuse(L.T("Le projet a expiré. Vérifiez le coût et les relations."));return;}
                    if(!NamedOrder(p,cmd))return;
                    cmd.Letter=++orderNumber;
                    if(Interlocked.CompareExchange(ref queued,cmd,null)==null){
                        shownLetter=cmd.Letter;draft=null;message="Décision en cours…";
                    }else draft=Dialogue.Refuse(L.T("Une décision est en cours. Reprenez l’examen."));
                }
            }else if(draft.Tab!=11 && EnabledTab(draft.Tab) &&
                Button(554,454,299,38,L.F("SeeTab",L.T(Lobbies.Pages[draft.Tab]))))Choose(p,draft.Tab);
        }
        partial void Conversation(Panel p){
            var link=Countries(p,false);
            if(link!=null && (!viaDiplomacy || link.Empire==visit.Target))ConversationBody(p,link);
        }
    }
}
