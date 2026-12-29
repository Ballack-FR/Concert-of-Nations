using System;
using System.Collections.Generic;
using Amplitude.Mercury.UI;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Renderers;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Concert {
    public sealed partial class Plugin {
        static string LobbySummary109(Modules109 options){
            var labels=new List<string>();
            for(int i=0;i<Salon110.Flags.Length;i++)
                if((options&Salon110.Flags[i])!=0)labels.Add(Choix125.Label(i));
            return labels.Count==0?L.F("LbInactive"):String.Join(Choix125.Separator,labels);
        }

        // Capture the empty original before its PostLoad coroutine creates the
        // difficulty cards. Keep our copy unbound to the game's option service.
        sealed class LobbyPanel110 {
            internal LobbyScreen_GameOptionsPanel Panel;
            readonly GameOptionCard[] cards=new GameOptionCard[3];
            readonly LobbyRows110 rows=new LobbyRows110();
            UILabel title;
            Action change;
            object language;
            internal Salon110 Draft {get;private set;}
            internal void Capture(LobbyScreen screen){
                var donor=PartOf<LobbyScreen_GameOptionsPanel>(screen,"difficultyOptionsPanel");
                if(donor==null)throw new InvalidOperationException("Modèle de difficulté absent");
                Panel=Object.Instantiate(donor,donor.transform.parent);
                Panel.name="Concert_Options";
                Panel.LoadIfNecessary();
                if(Panel.Loaded)Panel.UpdateVisibility(false,true);
            }
            internal bool HasRows=>rows.Ready;
            internal void Build(LobbyScreen screen,Action onChange){
                if(change==null)BuildCards(screen,onChange);
                if(rows.Ready)return;
                try{
                    var group=PartOf<GameOptionsGroup>(Panel,"gameOptionsGroup");
                    var table=PartOf<UITransform>(group,"optionItemsTable");
                    if(table!=null && !table.transform.IsChildOf(Panel.transform))
                        throw new InvalidOperationException("Table extérieure au panneau Concert");
                    rows.Build(group,Set,screen);
                }catch(Exception e){
                    live.ReportSalon110(e);
                }
                cards[1].UITransform.InteractiveSelf=rows.Ready;
            }
            void BuildCards(LobbyScreen screen,Action onChange){
                Panel.LoadIfNecessary();
                if(Panel.Loaded)Panel.UpdateVisibility(false,true);
                var table=PartOf<UITransform>(Panel,"optionCardsTable");
                var sample=PartOf<Transform>(Panel,"optionCardSample");
                var group=PartOf<GameOptionsGroup>(Panel,"gameOptionsGroup");
                title=PartOf<UILabel>(Panel,"selectedOptionStateTitle");
                if(!Panel.Loaded || group==null || title==null || table==null || sample==null ||
                    !table.transform.IsChildOf(Panel.transform) || !group.transform.IsChildOf(Panel.transform) ||
                    table.GetComponentsInChildren<GameOptionCard>(true).Length!=0)
                    throw new InvalidOperationException("Modèle du salon incomplet ou déjà rempli");
                Panel.PostLoad(screen);
                table.LoadIfNecessary();
                table.InteractiveSelf=true;
                table.ReserveChildren(cards.Length,sample,"Concert_Profile");
                var made=table.GetComponentsInChildren<GameOptionCard>(true);
                if(made.Length!=cards.Length)throw new InvalidOperationException("Trois cartes attendues");
                for(int i=0;i<cards.Length;i++){
                    var card=cards[i]=made[i];
                    card.LoadIfNecessary();
                    if(!card.Loaded || !NativePress.Bound(card.Toggle))throw new InvalidOperationException("Carte indisponible");
                    card.UITransform.VisibleSelf=true;
                    card.UITransform.InteractiveSelf=true;
                    card.Toggle.ClickDoesntSwitchOff=true;
                    card.Selection+=Pick;
                }
                change=onChange;
            }
            // Read only the original artwork, never the chosen difficulty or its
            // option binding. The game retains ownership and handles theme reloads.
            internal bool AwaitingArt {get;private set;}
            internal void Illustrate(GameOptionCard[] originals){
                AwaitingArt=false;
                int count=originals?.Length??0;
                for(int i=0;i<cards.Length;i++){
                    var art=PartOf<UIImage>(cards[i],"artwork");
                    if(art==null){AwaitingArt=true;continue;}
                    int source=i==0?count-1:i==1?count/2:0;
                    var texture=UITexture.None;
                    for(int offset=0;offset<count;offset++){
                        var donor=PartOf<UIImage>(originals[(source+offset)%count],"artwork");
                        if(donor==null || !donor.TextureRef.IsDefined || donor.TextureRef==UITexture.White)continue;
                        texture=donor.TextureRef;
                        if(offset!=0)AwaitingArt=true;
                        break;
                    }
                    // A missing theme image must never lock a player out of setup.
                    if(!texture.IsDefined)AwaitingArt=true;
                    art.enabled=texture.IsDefined;
                    if(texture.IsDefined)art.Texture=texture;
                }
            }
            internal void Begin(){
                Draft=new Salon110();
                language=null;
            }
            void Pick(GameOptionCard card){
                if(Draft==null)return;
                int index=Array.IndexOf(cards,card);
                if(index<0 || index==1 && !rows.Ready)return;
                rows.Close();
                Draft.Select(index);
                change();
            }
            void Set(int row,bool active){
                if(Draft==null)return;
                Draft.Set(row,active);
                change();
            }
            internal bool NeedsTranslation=>!ReferenceEquals(language,L.Identity) || rows.NeedsBinding;
            internal void Sync(){
                bool translate=NeedsTranslation;
                for(int i=0;i<cards.Length;i++){
                    var card=cards[i];
                    if(translate){
                        PartOf<UILabel>(card,"title").Text=L.F(Salon110.Names[i]);
                    }
                    PartOf<UITooltip>(card,"tooltip").Message=L.F(Salon110.Names[i]+"Help")+
                        (Draft.WarnCard(i)?"\n"+L.F("RulingIntro15"):"");
                    card.Toggle.State=Draft.Explicit && i==Draft.Preset;
                }
                title.Text=Draft.Explicit?L.F(Salon110.Names[Draft.Preset]):Choix125.Instruction;
                rows.Sync(Draft.Value);
                language=L.Identity;
            }
            internal void Switched(){if(Panel!=null && !Panel.Shown)rows.Close();}
            internal void End(){
                Draft=null;
                rows.Close();
                if(Panel!=null && Panel.Loaded)Panel.UpdateVisibility(false,true);
            }
            internal void Dispose(){
                Draft=null;
                change=null;
                if(Panel==null)return;
                try{
                    foreach(var card in cards)if(card!=null)card.Selection-=Pick;
                    rows.Dispose();
                    Panel.PreUnload();
                }finally{
                    Panel.gameObject.SetActive(false);
                    Object.Destroy(Panel.gameObject);
                    Panel=null;
                }
            }
        }
    }
}
