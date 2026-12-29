using System;
using System.Linq;
using Amplitude.Mercury.UI;
using Amplitude.UI;
using Amplitude.UI.Windows;
using Amplitude.UI.Interactables;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        readonly NativePress[] onAgenda=new NativePress[2];
        readonly Access.Gesture agendaPress=new Access.Gesture();
        UITransform internationalTabs;
        static readonly System.Reflection.FieldInfo agendaItems=HarmonyLib.AccessTools.Field(typeof(InternationalScreen),"allTabs");
        UIAbstractShowable internationalPopup;
        UIButton internationalClose;
        bool agendaVisible;
        int agendaStyle,agendaShownFrame;
        long retryAgenda;
        string agendaStatus,agendaObstacle;
        static readonly string[] agendaModels={"onglets du Congrès","onglets diplomatiques","boutons compacts","boutons du menu"};
        void ReadAgenda(){
            internationalPopup=PartOf<UIAbstractShowable>(congressScreen,"bribePopup");
            internationalTabs=PartOf<UITransform>(congressScreen,"tabsTable");
            internationalClose=PartOf<UIButton>(congressScreen,"closeButton");
            agendaStyle=0;retryAgenda=0;agendaStatus=null;
        }
        void HideAgenda(bool restore=true){
            LeavePane98();
            if(restore)congressStrip.Restore();
            else congressStrip.ReleaseCongress101();
            agendaPress.Cancel();
            foreach(var item in onAgenda)item?.Hide();
            agendaVisible=false;
        }
        void DropAgenda(bool restore=true){
            HideAgenda(restore);
            for(int i=0;i<onAgenda.Length;i++){onAgenda[i]?.Dispose();onAgenda[i]=null;}
        }
        bool OwnAgenda(UIComponent item){
            foreach(var button in onAgenda)
                if(button!=null && button.Valid && item.transform.IsChildOf(button.Area.transform))return true;
            return false;
        }
        string AgendaUnavailable(Panel p){
            if((open && !WantsAgenda98) || !atCongress || !ReadyWindow(congressScreen))return "écran en transition";
            if(!ready || afterMenu.Pending || fault!=null)return "Concert indisponible";
            if(Showing(internationalPopup))return "dialogue du Congrès ouvert";
            if(!shortcut)return "pause, modale, outils ou vue concurrente";
            if(permit==null || permit.Generation!=hudGeneration || p==null || !permit.Shows(p) ||
                !p.Congress || p.Revision<0)return "dossier en attente";
            return congressScreen.UITransform.InteractiveGlobally?null:"écran non interactif";
        }
        Access.Box FindAgenda(out Transform left,out Transform right,bool checkOnly=false,bool allowRow=true){
            left=right=null;
            agendaObstacle=null;
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(view==null || !view.ReceiveInputEvents){agendaObstacle="vue sans entrée";return default;}
            var bounds=ToBox(view.StandardizedRect);
            var items=agendaItems?.GetValue(congressScreen) as InternationalScreen_TabItem[];
            ReadEntryComponents(congressScreen);
            if(allowRow && agendaStyle<2 && congressStrip.Join(this,congressScreen,items,bounds,bounds,checkOnly)){
                left=items[1].transform;right=items[2].transform;
                return congressStrip.Row.Extension;
            }
            if(checkOnly && congressStrip.Row.Valid)return default;
            var tabs=internationalTabs!=null && internationalTabs.VisibleGlobally?ToBox(internationalTabs.GlobalRect):default;
            var close=Active(internationalClose)?ToBox(internationalClose.UITransform.GlobalRect):default;
            // BindTabs creates three controls. Neither the sample nor the array
            // has to exist for the independent fallback buttons to work.
            Access.Box first=default,last=default;
            if(items!=null)foreach(var item in items){
                if(!Active(item))continue;
                var b=ToBox(item.UITransform.GlobalRect);
                if(!bounds.Contains(b))continue;
                if(!first.Valid || b.X<first.X){first=b;left=item.transform;}
                if(!last.Valid || b.Right>last.Right){last=b;right=item.transform;}
            }
            if(first.Valid && last.Valid && Mathf.Abs(first.Y-last.Y)<=1 && Mathf.Abs(first.H-last.H)<=1)
                tabs=new Access.Box(first.X,first.Y,last.Right-first.X,last.H);
            for(int i=0;i<Agenda16.Slots;i++){
                var box=Agenda16.Entry(bounds,tabs,close,i,i==1?first.W:last.W);
                if(ClearCell(congressScreen,box,null,bounds))return box;
                if(box.Valid && agendaObstacle==null)agendaObstacle="outils ou infobulle";
            }
            return default;
        }
        Access.Box AgendaCell(Access.Box area,int index)=>!area.Valid || !Agenda16.Enabled(Agenda16.Page(index))?default:
            congressStrip.Row.Valid?congressStrip.Row.Tab(Agenda16.Both?index:0):Agenda16.Button(area,index);
        NativePress CreateAgendaTab(int index,Transform model,UITransform host){
            string name=index==0?"Concert_Sanctions":"Concert_Fonds";
            if(agendaStyle==1){
                if(gameTabs!=null && gameTabs.Length>0 && index==0 && gameTabs[0]!=null)
                    model=gameTabs[0].transform;
                else model=DiplomaticTabModel();
            }
            if(agendaStyle<2)return model==null?null:NativePress.CreateTab(model,host,name,EnterAgenda,AgendaDown);
            var button=agendaStyle==2?compactModel:menuModel;
            return button==null?null:NativePress.CreateTabButton(button,host,name,EnterAgenda,AgendaDown);
        }
        void AgendaStatus(string status){
            if(agendaStatus==status)return;
            agendaStatus=status;
            Logger.LogInfo("CONCERT ACCES • congrès • "+status);
        }
        // Never patch the international screen's tab collection or trigger one of its votes.
        void ShowAgendaEntry(){
            try{
                var reason=AgendaUnavailable(panel);
                if(reason!=null){HideAgenda();AgendaStatus(reason);return;}
                if(clock.ElapsedMilliseconds<retryAgenda){HideAgenda();return;}
                var area=FindAgenda(out var left,out var right);
                if(!area.Valid){
                    HideAgenda();retryAgenda=clock.ElapsedMilliseconds+250;
                    AgendaStatus("aucune place libre • "+(agendaObstacle??"géométrie de la vue"));return;
                }
                if(congressStrip.Deferred){HideAgenda(false);return;}
                var host=congressScreen.UITransform;
                // Both entries must work together. If a skin or one of its
                // renderers is unavailable, release the pair before trying another.
                string problem=null;
                for(;agendaStyle<agendaModels.Length;agendaStyle++){
                    bool shown=true;
                    try{
                        for(int i=0;i<onAgenda.Length;i++){
                            if(!Agenda16.Enabled(Agenda16.Page(i))){onAgenda[i]?.Hide();continue;}
                            if(onAgenda[i]==null)onAgenda[i]=CreateAgendaTab(i,i==0?left:right,host);
                            var item=onAgenda[i];
                            var wanted=ToRect(AgendaCell(area,i));
                            if(item==null || !item.Valid){shown=false;break;}
                            if(agendaVisible && !Matches(item.Area.GlobalRect,wanted))agendaPress.Cancel();
                            bool joined=congressStrip.Row.Valid;
                            if(!item.ShowEntry(host,wanted,Agenda16.Caption(i),joinedCongress:joined)){shown=false;break;}
                            float radius=joined?congressStrip.Radius:wanted.height*.5f;
                            item.Shape(!joined && (!Agenda16.Both || i==0)?radius:0,!Agenda16.Both || i==1?radius:0);
                            if(agendaVisible && Time.frameCount!=agendaShownFrame && !item.CanClick){
                                shown=false;
                                problem="onglet non interactif";
                                break;
                            }
                        }
                        if(shown && congressStrip.Row.Valid)
                            shown=congressStrip.JoinCongress101(Agenda16.Enabled(9)?onAgenda[0].Area:null,Agenda16.Enabled(7)?onAgenda[1].Area:null);
                    }catch(Exception e){
                        shown=false;
                        problem=e.GetType().Name;
                    }
                    if(!shown){
                        bool reposition=congressStrip.Row.Valid && agendaStyle==1;
                        DropAgenda(agendaStyle>=1);
                        if(reposition){
                            area=FindAgenda(out left,out right,allowRow:false);
                            if(!area.Valid)break;
                        }
                        continue;
                    }
                    if(!agendaVisible)agendaShownFrame=Time.frameCount;
                    else if(Time.frameCount!=agendaShownFrame)AgendaStatus((Agenda16.Both?"Sanctions et Fonds":Agenda16.Enabled(9)?"Sanctions":"Fonds")+" • "+agendaModels[agendaStyle]+(congressStrip.Row.Valid?" • ":" • repli • ")+congressStrip.Trace+" • "+ToRect(area));
                    agendaVisible=true;return;
                }
                agendaStyle=0;retryAgenda=clock.ElapsedMilliseconds+2000;
                AgendaStatus("modèles indisponibles • "+(problem??"rendu ou liaison"));
            }catch(Exception e){AgendaError(e);}
        }
        void AgendaError(Exception e){
            DropAgenda();agendaStyle=0;retryAgenda=clock.ElapsedMilliseconds+1000;
            AgendaStatus("accès suspendus • "+e.GetType().Name);
        }
        // Keep the copied gradient, side strokes and native hover. At the
        // panel edge only, replace the full-width double rule seen in TestAccord.
        void PaintAgendaTab100(){
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(view==null || !agendaVisible || !congressStrip.Row.Valid || (tab!=9 && tab!=7))return;
            var button=onAgenda[tab==9?0:1];
            if(button==null || !button.Valid || !button.Label.Loaded)return;
            var label=button.Label;
            float width;
            try{width=label.TextWidthWithMargins-label.Margins.Left-label.Margins.Right;}
            catch(Exception){return;}
            var fit=AgendaTab100.Fit(ToBox(view.StandardizedRect),ToBox(button.Area.GlobalRect),
                width,Screen.width,Screen.height,pane98.Top);
            if(!fit.Join.Valid)return;
            Fill(fit.Join.X,fit.Join.Y,fit.Join.W,fit.Join.H,new Color32(22,37,65,255));
            Fill(fit.Line.X,fit.Line.Y,fit.Line.W,fit.Line.H,Color.white);
        }
        int AgendaIndex(IUIControl source){
            if(agendaVisible)for(int i=0;i<onAgenda.Length;i++)
                if(onAgenda[i]!=null && onAgenda[i].CanClick && ReferenceEquals(source,onAgenda[i].Press))return i;
            return -1;
        }
        void AgendaDown(IUIControl source,Vector2 point){
            try{
                agendaPress.Cancel();
                int index=AgendaIndex(source);
                var p=panel;
                if(index<0 || AgendaUnavailable(p)!=null)return;
                var item=onAgenda[index];
                var box=item.Area.GlobalRect;
                if(!box.Contains(point))return;
                agendaPress.Begin(p.Generation,p.Turn,Agenda16.Page(index),0,p.Who,
                    Mathf.RoundToInt(box.x),Mathf.RoundToInt(box.y),item.Label.Text);
            }catch(Exception e){AgendaError(e);}
        }
        void EnterAgenda(IUIButton button){
            try{
                if(!agendaPress.Active)return;
                CheckWindows();
                int index=AgendaIndex(button);
                var ticket=ReadPermit();
                var p=panel;
                if(index<0 || AgendaUnavailable(p)!=null || ticket==null || !ticket.SameSeat(permit) || !ticket.Shows(p))return;
                var area=FindAgenda(out _,out _,true);
                var box=AgendaCell(area,index);
                var item=onAgenda[index];
                var actual=item.Area.GlobalRect;
                if(!box.Valid || !Matches(actual,ToRect(box)))return;
                int id=Agenda16.Page(index);
                if(agendaPress.End(p.Generation,p.Turn,id,0,p.Who,Mathf.RoundToInt(actual.x),Mathf.RoundToInt(actual.y),
                    item.Label.Text))Reveal(id);
            }catch(Exception e){AgendaError(e);}
            finally{agendaPress.Cancel();}
        }
        Selection126 retourFonds131;
        Permit siegeFonds131;
        void OublierScrutin131(){
            retourFonds131=null;
            siegeFonds131=null;
        }
        void GarderScrutin131(Panel p){
            if(tab!=7)return;
            OublierScrutin131();
            if(fundMode!=2 || scrutin126==null || permit==null || !permit.Shows(p))return;
            int index=scrutin126.Find(p);
            if(index<0)return;
            // Une sélection neuve ne transporte ni ordre ni effet de confirmation.
            retourFonds131=new Selection126(p,p.Dockets[index]);
            siegeFonds131=permit;
        }
        void ChooseAgenda(Panel p,int id,bool inGui=true){
            if(!Agenda16.Enabled(id))return;
            if(open && id!=tab)GarderScrutin131(p);
            Choose(p,id,inGui,true);
            if(id==9)ruleMode=3;
            page=0;
            if(id==7){
                // Dossier126 recherche à nouveau la position et signale une disparition.
                if(pendingAgenda116==null && retourFonds131!=null &&
                    siegeFonds131.SameSeat(permit) && permit.Shows(p)){
                    fundMode=2;
                    scrutin126=retourFonds131;
                }
                OublierScrutin131();
            }
            Logger.LogInfo("CONCERT CONGRÈS • "+(id==9?"sanctions":"fonds")+" • T"+p.Turn);
        }
        void AgendaTabs(Panel p){
            if(!NativeTabs)Fill(0,90,Width,1.2f,Brass);
            // The banner and both badges share the same decisions. Bilateral
            // embargo invitations also use tab 9 but belong to Commerce.
            var decisions=Dispatches.For(p);
            int congress=decisions.Count(q=>q.Institutional && q.Tab==9);
            int fund=decisions.Count(q=>q.Tab==7);
            for(int i=0;i<2;i++){
                int id=i==0?9:7;
                if(!Agenda16.Enabled(id))continue;
                var area=Agenda16.Both?new Rect(202+250*i,61,250,30):new Rect(202,61,500,30);
                string label=L.F(i==0?"A016":"B032");
                bool active=tab==id,over=area.Contains(Event.current.mousePosition);
                if(Tap(area,label,navigation:id==9?"sanctions":"fund") && !active)ChooseAgenda(p,id);
                if(!ShowTab(i,active,over,area,label)){
                    int left=!Agenda16.Both || i==0?15:0,right=!Agenda16.Both || i==1?15:0;
                    Plate(area,active?new Color32(41,63,90,255):new Color32(61,81,108,231),left,right,0,0);
                    Plate(area,Brass,left,right,0,0,null,1);
                    Legend(area,label,roman??medium??regular,active || over?White:Gold,15.4f,.42f,TextAnchor.MiddleCenter,12.4f);
                }
                if(!active && (i==0?congress:fund)>0)Alert(area.xMax-9,62,"!");
                Help(area,TabHelp96.Agenda(i));
            }
            AgendaSummary98(p,tab==9?congress:fund);
        }
        string AgendaStatus108(Panel p)=>tab==9?L.F("Dockets",p.Sessions.Length+p.Rulings.Length):
            p.Era<5?Aides128.Seuil:p.Leaving?L.F("B037"):L.F("FundEquity")+"    "+Units(p.Capital);
        string AgendaHint108(Panel p)=>tab==9?Tip16.Card(L.F("A016"),L.F("CallHint151")):
            Tip16.Card(L.F("FundEquity"),L.F("PoolEquity"),L.F("F057"),L.F("FundLimits103"));
        void AgendaSummary98(Panel p,int pending){
            var sub=ToRect(Tribune100.WindowBanner);
            PaintedStrip107(tab==7?6:7,sub);
            string summary=AgendaStatus108(p);
            Icon(tab==9?4:5,new Rect(47,108,23,23),Gold);
            SingleLine(new Rect(82,pending>0?96:100,350,pending>0?24:40),summary,plain??regular,White,14);

            if(pending>0)SingleLine(new Rect(82,120,350,24),L.F("VPending")+"   "+pending,plain??regular,Gold,14);
            if(sub.Contains(Event.current.mousePosition))Help(sub,AgendaHint108(p));
        }
    }
}
