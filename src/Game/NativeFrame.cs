using System.Linq;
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
        // Attach only leaf renderers to a private view. No game window, tab controller,
        // trade action, or pause command is ever copied onto the desk.
        sealed partial class NativeFrame {
            internal UITransform Root;
            UITransform blur,shade,shadow,head,tail,left,right,title,main,aside,band,asideBand;
            UILabel heading;
            readonly List<NativePress> buttons=new List<NativePress>(24);
            readonly TabFace[] tabs=new TabFace[5];
            UIButton pattern;
            float sx,sy;
            int used;
            bool sheet;
            internal bool HasTabs,HasButtons;
            internal int Count=>used;
            internal int VisibleButtons{
                get{
                    int count=0;
                    for(int i=0;i<used;i++){
                        var button=buttons[i];
                        if(button.Valid && button.Area.VisibleGlobally && button.Label.UITransform.VisibleGlobally)count++;
                    }
                    return count;
                }
            }
            internal int VisibleTabs{
                get{
                    if(!HasTabs)return 0;
                    int count=0;
                    foreach(var item in tabs)if(item.Root.VisibleGlobally && item.Title.UITransform.VisibleGlobally)count++;
                    return count;
                }
            }
            internal bool Alive=>Root!=null && Root.Parent!=null && blur!=null && shade!=null && head!=null;
            internal bool Drawn=>Alive && Root.VisibleGlobally && blur.VisibleGlobally && shade.VisibleGlobally;

            internal static UITransform Layer(UITransform parent,string name){
                if(parent==null)throw new InvalidOperationException("Groupe de présentation absent");
                var go=new GameObject(name);
                try{
                    go.transform.SetParent(parent.transform,false);
                    var t=go.AddComponent<UITransform>();
                    t.LoadIfNecessary();
                    if(t.Parent!=parent)throw new InvalidOperationException("Liaison de la fenêtre absente");
                    Detach(t);
                    return t;
                }catch{go.SetActive(false);Object.Destroy(go);throw;}
            }
            static UITransform Piece(Transform source,string path,UITransform host,string name,bool anchored=false){
                var donor=source?.Find(path);
                if(donor==null || donor.GetComponent<UITransform>()==null)throw new InvalidOperationException("Élément absent • "+path);
                foreach(var c in donor.GetComponentsInChildren<MonoBehaviour>(true)){
                    if(c==null || c is UITransform || c is UIRenderer || c is UIBlur ||
                        c is SquircleBackgroundWidget || c is UITooltip)continue;
                    throw new InvalidOperationException("Élément interactif refusé • "+path+" • "+c.GetType().Name);
                }
                var copy=Object.Instantiate(donor.gameObject,host.transform);
                try{
                    copy.name="Concert_"+name;
                    foreach(var tip in copy.GetComponentsInChildren<UITooltip>(true))tip.enabled=false;
                    copy.SetActive(true);
                    var ui=copy.GetComponent<UITransform>();
                    ui.LoadIfNecessary();
                    if(ui.Parent!=host)throw new InvalidOperationException("Rattachement absent • "+name);
                    if(ui.LayerIdentifierSelf>=0 && ui.LayerIdentifierGlobally!=host.LayerIdentifierGlobally)ui.LayerIdentifierSelf=-1;
                    if(!anchored)Detach(ui);
                    ui.VisibleSelf=true;
                    return ui;
                }catch{copy.SetActive(false);Object.Destroy(copy);throw;}
            }
            static void Display(UITransform t,bool value){
                if(t!=null && t.VisibleSelf!=value)t.VisibleSelf=value;
            }
            internal void Build(UITransform parent,Transform modal,Transform top,UIButton sample){
                Root=Layer(parent,"Concert_Cadre");
                Root.VisibleSelf=false;
                pattern=sample;
                HasButtons=pattern!=null;
                blur=Piece(modal,"MessageBox/Blur",Root,"Flou");
                if(blur.GetComponent<UIBlur>()==null)throw new InvalidOperationException("Flou de fenêtre absent");
                shadow=Piece(modal,"MessageBox/DropShadow",Root,"Ombre");
                shade=Piece(modal,"MessageBox/Background",Root,"Fond");
                head=Piece(top,"TopGroup",Root,"Entete");
                tail=Piece(top,"TopGroup",Root,"Pied");
                main=PanelPiece(top,"Contenu",new Color32(45,65,88,122));
                aside=PanelPiece(top,"Pays",new Color32(22,46,74,132));
                band=PanelPiece(top,"Rubrique",new Color32(25,49,76,165));
                asideBand=PanelPiece(top,"Liste",new Color32(25,49,76,162));
            }
            UITransform PanelPiece(Transform top,string name,Color tone){
                var layer=Piece(top,"TopGroup",Root,name);
                var image=layer.GetComponent<UISquircleImage>();
                if(image!=null)image.Color=tone;
                return layer;
            }
            internal void CreateTitle(Transform top){
                title=Piece(top,"StateGroup",Root,"Titre");
                heading=title.GetComponent<UILabel>();
                if(heading==null)throw new InvalidOperationException("Titre absent");
                heading.AutoAdjustWidth=false;heading.AutoAdjustHeight=false;
                heading.Alignment=Amplitude.UI.Alignment.CenterCenter;heading.Margins=default;
                heading.AutoAdjustFontSizeMin=14;heading.WordWrap=false;heading.AutoTruncate=true;
            }
            static UIReactivityState MakeState(bool active,bool hover,bool pressed,bool locked){
                UIReactivityState s=default;
                if(locked)s.Add(UIReactivityState.Key.Disabled);
                else{
                    if(active)s.Add(UIReactivityState.Key.On);
                    if(hover)s.Add(UIReactivityState.Key.Hover);
                    if(pressed)s.Add(UIReactivityState.Key.Pressed);
                }
                return s;
            }
            static readonly UIReactivityState[] states=PrepareStates();
            static UIReactivityState[] PrepareStates(){
                var result=new UIReactivityState[16];
                for(int i=0;i<result.Length;i++)result[i]=MakeState((i&1)!=0,(i&2)!=0,(i&4)!=0,(i&8)!=0);
                return result;
            }
            static int PhaseOf(bool active,bool hover,bool enabled,bool pressed){
                if(!enabled)return 8;
                return (active?1:0)+(hover?2:0)+(hover && pressed?4:0);
            }
            // Share only the three visual children. The game's toggle, notification
            // markers and vote/diplomacy listeners stay on its original tab.
            internal sealed class TabSkin {
                internal readonly UILabel Title;
                readonly UITransform background,line;
                readonly float thickness;
                internal TabSkin(Transform source,UITransform root,bool anchored){
                    background=Piece(source,"Background",root,"Bord",anchored);
                    var label=Piece(source,"Label",root,"Texte",anchored);
                    Title=label.GetComponent<UILabel>();
                    if(Title==null)throw new InvalidOperationException("Libellé de l’onglet absent");
                    Title.WordWrap=false;Title.AutoTruncate=true;
                    Title.AutoAdjustFontSizeMin=13;
                    line=Piece(source,"Bottom",root,"Filet",anchored);
                    if(anchored)return;
                    thickness=Mathf.Clamp(line.Height,1,3);
                    Title.AutoAdjustWidth=false;Title.AutoAdjustHeight=false;
                    Title.Alignment=Amplitude.UI.Alignment.CenterCenter;Title.Margins=default;
                    Title.InterpreteRichText=false;Title.InterpreteSymbols=false;
                }
                // Constrain the decorations too, including a donor label sized
                // for a longer title or an outer stroke with a negative anchor.
                internal void Fit(float width,float height,bool joinedCongress){
                    SetLocalRect(background,new Rect(0,0,width,height));
                    SetLocalRect(Title.UITransform,new Rect(3,joinedCongress?2:0,width-6,height-thickness));
                    SetLocalRect(line,new Rect(0,height-thickness,width,thickness));
                }
            }
            sealed class TabFace {
                internal UITransform Root;
                internal UIToggle Toggle;
                internal UILabel Title;
                int phase=-1;
                internal void Create(Transform source,UITransform host,int slot){
                    Root=Layer(host,"Concert_Onglet_"+slot);
                    Toggle=Root.gameObject.AddComponent<UIToggle>();
                    Toggle.LoadIfNecessary();
                    Title=new TabSkin(source,Root,true).Title;
                }
                internal void Set(Rect area,string caption,bool active,bool hover,bool pressed){
                    SetLocalRect(Root,area);
                    bool revealing=!Root.VisibleSelf;
                    if(revealing)Display(Root,true);
                    if(Title.AutoAdjustWidth && Title.AutoAdjustWidthMax!=area.width-22)Title.AutoAdjustWidthMax=area.width-22;
                    if(Title.Text!=caption)Title.Text=caption;
                    if(Toggle.State!=active && NativePress.Bound(Toggle))Toggle.State=active;
                    int next=PhaseOf(active,hover,true,pressed);
                    if(phase!=next || revealing){
                        Root.OnReactivityChanged(states[next],Root,true);
                        phase=next;
                    }
                }
            }
            internal void CreateTabs(Transform top,DiplomaticScreen_TabItem[] sources){
                if(sources==null || sources.Length!=5)return;
                left=Piece(top,"TabsTable/Left",Root,"LigneGauche");
                right=Piece(top,"TabsTable/Right",Root,"LigneDroite");
                for(int i=0;i<tabs.Length;i++){
                    tabs[i]=new TabFace();
                    tabs[i].Create(sources[i].transform,Root,i);
                }
                HasTabs=true;
            }
            internal void HideTabs(){
                HasTabs=false;
                Display(left,false);Display(right,false);
                foreach(var tab in tabs)if(tab!=null)Display(tab.Root,false);
            }
            Rect Place(float x,float y,float w,float h){
                float x0=Mathf.Round(x*sx),y0=Mathf.Round(y*sy);
                return new Rect(x0,y0,Mathf.Round((x+w)*sx)-x0,Mathf.Round((y+h)*sy)-y0);
            }
            internal void Begin(Rect rect,float width,float height,int section,bool agenda){
                if(!Alive || !Root.Parent.VisibleGlobally)throw new InvalidOperationException("Groupe de jeu masqué");
                sx=rect.width/width;sy=rect.height/height;
                sheet=width==Width;
                used=medalCount=0;
                SetLocalRect(Root,LocalTo(Root.Parent,rect));
                var area=new Rect(0,0,rect.width,rect.height);
                SetLocalRect(blur,area);
                SetLocalRect(shade,area);
                Display(shadow,!sheet);
                if(!sheet)SetLocalRect(shadow,new Rect(-20,-20,area.width+40,area.height+40));
                Display(head,sheet || width==700);
                SetLocalRect(head,Place(0,0,width,sheet?91:60));
                Display(tail,sheet);
                if(sheet)SetLocalRect(tail,Place(0,568,Width,52));
                bool split=sheet && (section==0 || section==4 || section==5 || section==11);
                Display(main,sheet);Display(aside,split);Display(asideBand,split);
                Display(band,split || sheet && section>=6 && section<=10);
                if(sheet){
                    SetLocalRect(main,split?Place(288,154,596,404):Place(20,154,864,404));
                    SetLocalRect(band,split?Place(288,154,596,49):Place(20,154,864,58));
                    if(split){
                        SetLocalRect(aside,Place(20,154,260,404));
                        SetLocalRect(asideBand,Place(20,154,260,36));
                    }
                }
                Display(title,heading!=null && (sheet || width==700));
                if(heading!=null){
                    var box=PaperHead.Title;
                    SetLocalRect(title,sheet?Place(box.X,box.Y,box.W,box.H):Place(22,10,655,40));
                    string name=agenda?L.F("Agenda16"):L.T("Concert des nations");
                    if(heading.Text!=name)heading.Text=name;
                }
                Display(left,sheet && HasTabs);
                Display(right,sheet && HasTabs);
                if(sheet && HasTabs){
                    int margin=agenda?202:88;
                    SetLocalRect(left,Place(0,89.5f,margin,1.5f));
                    SetLocalRect(right,Place(Width-margin,89.5f,margin,1.5f));
                    for(int i=0;i<tabs.Length;i++){
                        if(agenda?i>0 && i<4 || !Agenda16.Enabled(i==0?9:7):!Lobbies.Groups[i].Any(EnabledTab))Display(tabs[i].Root,false);
                    }
                }
                if(!sheet && HasTabs)foreach(var t in tabs)Display(t.Root,false);
                Display(Root,true);
                if(!Matches(Root.GlobalRect,rect) || !Drawn)throw new InvalidOperationException("Mesure du cadre incohérente");
            }
            internal bool HasTitle=>heading!=null && title!=null && title.VisibleGlobally;
            internal void ShowTab(int id,string caption,bool active,bool hover,bool agenda,bool pressed,Rect area){
                if(agenda){
                    tabs[id==0?0:4].Set(Place(area.x,62.5f,area.width,28.5f),caption,active,hover,pressed);
                    return;
                }
                tabs[id].Set(Place(area.x,62.5f,area.width+.5f,28.5f),caption,active,hover,pressed);
            }
            // Use an actual UIButton and its own label. The modal input filter is kept:
            // a single pointer gesture in Tap() handles each command, never two handlers.
            internal void ShowButton(Rect rect,string text,bool active,bool hover,bool enabled,bool pressed){
                if(used>=36)throw new InvalidOperationException("Nombre de boutons inattendu");
                if(used==buttons.Count){
                    var next=NativePress.Create(pattern,Root,"Concert_Commande_"+used,null);
                    buttons.Add(next);
                }
                var b=buttons[used++];
                if(!b.Valid)throw new InvalidOperationException("Commande libérée");
                var box=Place(rect.x,rect.y,rect.width,rect.height);
                SetLocalRect(b.Area,box);
                if(b.Label.Text!=text)b.Label.Text=text;
                if(b.Area.InteractiveSelf!=enabled)b.Area.InteractiveSelf=enabled;
                int phase=PhaseOf(active,hover,enabled,pressed);
                if(b.Phase!=phase || !b.Area.VisibleSelf){
                    Display(b.Area,true);
                    b.Area.OnReactivityChanged(states[phase],b.Area,true);
                    b.Phase=phase;
                }
            }
            internal void HideButtons(){
                HasButtons=false;
                foreach(var b in buttons)b.Hide();
                used=0;
            }
            internal void End(){
                HideMedals(medalCount);
                for(int i=used;i<buttons.Count;i++)buttons[i].Hide();
            }
            internal void Hide(){
                Display(Root,false);
                HideMedals(0);medalCount=0;
                foreach(var b in buttons)b.Hide();
                foreach(var t in tabs)if(t!=null)Display(t.Root,false);
            }
            internal void Dispose(){
                if(Root!=null){
                    Root.gameObject.SetActive(false);
                    Object.Destroy(Root.gameObject);
                }
                Root=null;buttons.Clear();medals.Clear();
            }
        }

        NativeFrame nativeFrame;
        Transform messageSkin;
        bool frameDisabled,framePending,framePaint;
        int loggedSections;
        int offsetY;
        bool NativeDraw=>framePaint && !framePending && nativeFrame!=null;
        bool NativeTitle=>NativeDraw && nativeFrame.HasTitle;
        bool NativeTabs=>NativeDraw && nativeFrame.HasTabs;
        void FrameProblem(string part,Exception e){
            Logger.LogWarning("CONCERT CADRE • "+part+" • "+e);
        }
        void ClearFrame(){
            nativeFrame?.Dispose();nativeFrame=null;messageSkin=null;
            framePaint=framePending=frameDisabled=false;emblemWarning=false;loggedSections=0;
            offsetY=0;gesture.Cancel();
        }
        void HideFrame(){
            if(nativeFrame!=null && nativeFrame.Root!=null && nativeFrame.Root.VisibleSelf)nativeFrame.Hide();
            framePaint=framePending=false;gesture.Cancel();
        }
        void StartFrame(Rect position,float scale){
            offsetY=0;
            framePaint=false;
            if(Event.current.type!=EventType.Repaint || frameDisabled || pauseMenu==null ||
                header==null || messageSkin==null)return;
            try{
                var view=UIHierarchyManager.Instance?.MainFullscreenView;
                if(view==null){HideFrame();return;}
                var rect=view.ScreenRectToStandardizedRect(new Rect(position.x*scale,position.y*scale,position.width*scale,position.height*scale));
                if(!ToBox(rect).Valid){HideFrame();return;}
                if(nativeFrame==null){
                    nativeFrame=new NativeFrame();
                    nativeFrame.Build(pauseMenu.UITransform.Parent,messageSkin,header.transform,compactModel);
                    try{nativeFrame.CreateTitle(header.transform);}
                    catch(Exception e){FrameProblem("titre",e);}
                    try{nativeFrame.CreateTabs(header.transform,gameTabs);}
                    catch(Exception e){nativeFrame.HideTabs();FrameProblem("onglets",e);}
                }
                // During the first repaint the native renderer may already have finished.
                // Keep the readable fallback for this single frame while the view is staged.
                framePending=!nativeFrame.Drawn;
                nativeFrame.Begin(rect,position.width,position.height,mailView.Section(tab),atCongress && position.width==Width);
                framePaint=true;
            }catch(Exception e){
                frameDisabled=true;
                nativeFrame?.Dispose();nativeFrame=null;
                FrameProblem("fenêtre",e);
            }
        }
        void FinishFrame(){
            if(!framePaint || nativeFrame==null)return;
            nativeFrame.End();
            framePaint=false;
            int id=position.width==Width?tab:position.width==810?12:13;
            if(framePending || (loggedSections & (1<<id))!=0)return;
            loggedSections|=1<<id;
            Logger.LogInfo("CONCERT CADRE • "+nativeFrame.Root.GlobalRect+" • page "+id+
                " • titre "+nativeFrame.HasTitle+" • onglets "+nativeFrame.VisibleTabs+
                " • boutons "+nativeFrame.VisibleButtons+"/"+nativeFrame.Count+
                " • emblèmes "+nativeFrame.Emblems+" • couche "+nativeFrame.Root.LayerIdentifierGlobally);
        }
        bool ShowTab(int i,bool active,bool hover,Rect area,string key){
            if(!framePaint || nativeFrame==null || !nativeFrame.HasTabs)return false;
            try{
                nativeFrame.ShowTab(i,atCongress?L.F(i==0?"A016":"B032"):L.T(Lobbies.Names[i]),active,hover,atCongress,hover && PressedHere(area,key),area);
                return NativeTabs;
            }catch(Exception e){
                nativeFrame.HideTabs();FrameProblem("onglet",e);return false;
            }
        }
        bool ShowButton(Rect box,string label,bool active,bool hover,bool enabled,bool pressed){
            if(!framePaint || nativeFrame==null || !nativeFrame.HasButtons)return false;
            try{
                box.y+=offsetY;
                nativeFrame.ShowButton(box,label,active,hover,enabled,pressed);
                return NativeDraw;
            }catch(Exception e){
                nativeFrame.HideButtons();FrameProblem("boutons",e);return false;
            }
        }
    }
}
