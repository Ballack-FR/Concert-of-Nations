using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using Amplitude.Mercury.UI;
using Amplitude.UI;
using Amplitude.UI.Windows;
using Amplitude.UI.Interactables;
using Amplitude.UI.Renderers;
using UnityEngine;
using UiGame=Amplitude.Mercury.Interop.Snapshots;
namespace Concert {
    public sealed partial class Plugin {
        static readonly FieldInfo infoHelper=typeof(ResourceDepositPin).Assembly.GetType("Amplitude.Mercury.UI.Utils")?.GetField("GameUtils",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public);
        bool Introduced(int i){
            try{
                var helper=infoHelper?.GetValue(null) as Amplitude.Mercury.UI.Helpers.GameUtils;
                return helper!=null && helper.IsMajorEmpireKnownByLocalEmpire(i);
            }catch{return false;}
        }
        static string PlayerName(Amplitude.Mercury.Interop.EmpireInfo info)=>
            EmpireLabels.Player(info.IsControlledByHuman,info.UserName,info.PersonaName);
        string Person(Panel p,int i){
            string missing=L.F("EmpireNo",i+1);
            try{
                var data=UiGame.GameSnapshot.PresentationData;
                var list=data.EmpireInfo;
                if(!EmpireLabels.Visible(p,data.LocalEmpireInfo.EmpireIndex,i,list.Length,Introduced) ||
                    list[i].EmpireIndex!=i || list[p.Who].EmpireIndex!=p.Who)return missing;
                return Dispatches.Label(i,id=>PlayerName(list[id]),p.Links.Where(x=>Introduced(x.Empire)).Select(x=>x.Empire));
            }catch{return missing;}
        }
        string HistoryPerson103(Panel p,int id){
            try{
                var data=UiGame.GameSnapshot.PresentationData;
                var list=data.EmpireInfo;
                return EmpireLabels.History103(p,data.LocalEmpireInfo.EmpireIndex,id,list.Length,
                    i=>list[p.Who].EmpireIndex==p.Who && list[i].EmpireIndex==i && Introduced(i),
                    i=>PlayerName(list[i]));
            }catch{return L.F("EmpireNo",id+1);}
        }
        void HistoryName103(Panel p,Rect cell,int id,Color ink){
            if(Event.current.type!=EventType.Repaint)return;
            if(!p.Archived103(id)){RegisterName(cell,id,ink);return;}
            // Use the journal clock instead of the active diplomatic portrait.
            string title=L.F("HistoryGone103",HistoryPerson103(p,id));
            int turn=p.ArchiveTurns103[id];
            Help(cell,Tip16.Card(turn<0?title:title+"    "+L.F("Turn",turn),L.F("HistoryTip103")));
            Icon(17,new Rect(cell.x,cell.center.y-10,20,20),Quiet);
            cell.xMin+=25;
            SingleLine(cell,title,plain??regular,Quiet,13.2f);
        }
        string ReceiptTitle(Panel p,Receipt r)=>r.Id.StartsWith("militaire-",System.StringComparison.Ordinal)?ProjetTexte29.Titre:FlowTitle(ReceiptIndex.Kind(p,r));
        UIWindow[] mapWindows;
        NotificationBanner mailRail;
        UIToggle mailFold;
        NativePress noticePress;
        readonly Inbox inbox=new Inbox();
        readonly LetterPress mailPress=new LetterPress();
        readonly MailAnchor mailAnchor=new MailAnchor();
        readonly List<Access.Box> blockers=new List<Access.Box>(320);
        readonly List<string> blockerKinds=new List<string>(320);
        readonly List<UIComponent> watchHud=new List<UIComponent>(512);
        readonly List<UIWindow> hudHosts=new List<UIWindow>(32);
        int layoutFrame=-1;
        long renewHud,mailRetry,bindMailAfter;
        bool mailReported;
        bool atMap,pinFailed,pinsSeeded,mailReady,mailButton;
        readonly MailTrace mailTrace=new MailTrace(),cardTrace=new MailTrace();
        string mapPause;
        string MailKey{
            get{string key=EffectiveShortcut;return string.IsNullOrEmpty(key)?"ESC":key;}
        }
        Panel mailPanel;
        LetterTicket mailTicket;
        Rect bannerRect;
        Access.Box mailCardBox;
        struct Deposit { internal Lease Lease;internal Access.Box Bounds; }
        Panel pinPanel;
        readonly Dictionary<int,Lease> production=new Dictionary<int,Lease>();
        readonly List<Deposit> deposits=new List<Deposit>();
        static readonly FieldInfo[] pinParts={
            typeof(ResourceDepositPin).GetField("empireBackground",BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance),
            typeof(ResourceDepositPin).GetField("compagnon",BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance),
            typeof(ResourceDepositPin).GetField("purchaseButton",BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)
        };
        readonly HashSet<ResourceDepositPin> minePins=new HashSet<ResourceDepositPin>();
        static readonly FieldInfo pinTile=HarmonyLib.AccessTools.Field(typeof(ResourceDepositPin),"resourceDepositTileIndex"),
            pinOwner=HarmonyLib.AccessTools.Field(typeof(ResourceDepositPin),"ownerEmpireIndex");
        static void RememberPin(ResourceDepositPin __instance){
            var plugin=live;
            if(!ReferenceEquals(plugin,null) && plugin.HudSolo144() && __instance!=null && plugin.minePins.Count<4096)plugin.minePins.Add(__instance);
        }
        // The stamp belongs to our own envelope, not to the diplomatic banner.
        // Destroying/rebinding the button also destroys the passive stamp.
        NativeFrame.Medallion mailMedal;
        bool mailMedalFailed;
        void HideMailMedal()=>mailMedal?.Hide();
        void ReleaseEnvelope(){
            mailMedal=null;mailMedalFailed=false;
            noticePress?.Dispose();noticePress=null;
        }
        void ClearMail(){
            if(!ready || permit==null || permit.Generation!=hudGeneration)mailAnchor.Reset();else mailAnchor.Hide();
            ReleaseEnvelope();atMap=mailButton=mailReady=false;mailRail=null;mailFold=null;
            mailPanel=null;mailTicket=null;
            // Rebuilding a missing HUD host in the same game is not new mail.
            if(!ready || permit==null || permit.Generation!=hudGeneration)inbox.Sync(null);
            else inbox.Presented(0,false);
            mailTrace.Clear();cardTrace.Clear();mailReported=false;mapPause=null;bindMailAfter=mailRetry=renewHud=0;mailPress.Cancel();
            pinPanel=null;production.Clear();deposits.Clear();mailCardBox=default;
            minePins.Clear();mapWindows=null;pinFailed=pinsSeeded=false;
            layoutFrame=-1;watchHud.Clear();hudHosts.Clear();blockers.Clear();blockerKinds.Clear();
        }
        void DismissMail(bool settling=false){
            if(!settling)mailAnchor.Hide();
            HideMailMedal();
            mailReady=mailButton=false;mailPress.Cancel();
            noticePress?.Hide();
            inbox.Presented(0,false);
        }
        void TraceMail(string status,bool geometry=false){
            var info=mailTrace.Event(clock.ElapsedMilliseconds,status,inbox.Count,inbox.Urgent,geometry);
            if(info!=null)Logger.LogInfo("CONCERT MAIL • "+info);
        }
        void TraceCard(string status,bool geometry=false){
            var info=cardTrace.Event(clock.ElapsedMilliseconds,status,inbox.Count,inbox.Urgent,geometry);
            if(info!=null)Logger.LogInfo("CONCERT MAIL • aperçu • "+info);
        }
        void MailFault(Exception error){
            mailRetry=clock.ElapsedMilliseconds+2500;
            DismissMail();
            TraceMail("repli • "+error.GetType().Name);
        }
        void MailDown(IUIControl source,Vector2 point){
            mailPress.Cancel();
            if(open || !mailButton || !atMap || mailTicket==null || noticePress==null ||
               !noticePress.Valid || !ReferenceEquals(source,noticePress.Press))return;
            if(ReferenceEquals(mailPanel,panel) && noticePress.Area.VisibleGlobally && noticePress.Area.InteractiveGlobally &&
                Matches(noticePress.Area.GlobalRect,bannerRect))mailPress.Down(mailTicket,ToBox(bannerRect));
        }
        void MailClick(IUIButton source){
            // The native button owns this click. Never post an order or replay it to the map.
            var p=panel;var ticket=mailTicket;
            if(open || !mailButton || !atMap || ticket==null || noticePress==null || !noticePress.Valid ||
               !ReferenceEquals(source,noticePress.Press) || !noticePress.Area.VisibleGlobally ||
               !noticePress.Area.InteractiveGlobally || !Matches(noticePress.Area.GlobalRect,bannerRect)){mailPress.Cancel();return;}
            try{
                var item=mailPress.Release(p,ticket,ToBox(bannerRect));
                if(item==null)return;
                CheckWindows();
                if(open || !atMap || !mailButton || permit==null || !permit.Shows(p) || p!=panel || ticket!=mailTicket)return;
                var view=UIHierarchyManager.Instance?.MainFullscreenView;
                if(view==null || !mailAnchor.Matches(ToBox(view.StandardizedRect),Screen.width,Screen.height)){
                    DismissMail();return;
                }
                MeasureHud(ToBox(view.StandardizedRect),true);
                if(!FreeHud(MailSpace.Signal(ToBox(bannerRect)))){DismissMail();return;}
                // This path goes straight to one dossier, bypassing the full inbox.
                Reveal();
                if(open && !viaDiplomacy){
                    var current=panel;
                    // Re-resolve the exact letter after Reveal, even on a fresh projection.
                    if(!OpenQuestion(current,ticket.Resolve(current,true),false)){
                        open=false;ResetVisit();
                        Logger.LogInfo("CONCERT COURRIER • demande actualisée, clic annulé");
                    }
                }
            }catch(Exception e){MailFault(e);}
        }
        // Inventory of actual leaves, shared by the badge and all visible wells. A new
        // window or a click forces a new inventory. Live geometry is sampled every frame.
        void MeasureHud(Access.Box screen,bool force=false){
            int frame=Time.frameCount;
            if(!force && frame==layoutFrame)return;
            layoutFrame=frame;
            long now=clock.ElapsedMilliseconds;
            int n=0;
            foreach(var w in mapWindows)if(Visible(w)){
                if(n>=hudHosts.Count || hudHosts[n]!=w)force=true;
                n++;
            }
            if(force || n!=hudHosts.Count || now>=renewHud){
                watchHud.Clear();hudHosts.Clear();renewHud=now+180;
                foreach(var w in mapWindows){
                    if(!Visible(w))continue;
                    hudHosts.Add(w);components.Clear();
                    w.GetComponentsInChildren<UIComponent>(false,components);
                    foreach(var c in components)if(c is UIControl || c is UITooltip || c is UIButtonWidget ||
                        c is UIToggleWidget || c is UIAbstractImage || c is UILabel)watchHud.Add(c);
                }
            }
            blockers.Clear();blockerKinds.Clear();
            var rail=MailSpace.Rail(screen,
                Active(mailFold)?ToBox(mailFold.UITransform.GlobalRect):default,
                Visible(mailRail)?ToBox(mailRail.UITransform.GlobalRect):default);
            if(rail.Valid){blockers.Add(rail);blockerKinds.Add("ruban");}
            foreach(var c in watchHud){
                if(!Active(c))continue;
                if(noticePress!=null && noticePress.Valid && c.transform.IsChildOf(noticePress.Area.transform))continue;
                if(c is UILabel label && String.IsNullOrEmpty(label.Text))continue;
                var b=ToBox(c.UITransform.GlobalRect);
                if(!b.Valid)continue;
                if(c is UIAbstractImage image && (image.Color.a<=.001f ||
                    (b.Contains(screen) && !c.UITransform.InteractiveGlobally)))continue;
                // Only reached on the unobstructed map. Modal windows and GUI Tools
                // have their own veto. Keep every localized control and all actual buttons.
                if(b.Contains(screen) && MailSpace.MapSurface(screen,b,
                    c is UITooltip || c.GetType()==typeof(UIControl) || c is UIDragArea || c is UIScrollView))continue;
                blockers.Add(b);
                blockerKinds.Add(c is UILabel?"libellé":c is UIAbstractImage?"image":c is UITooltip?"infobulle":
                    c is UIButtonWidget || c is UIToggleWidget?"bouton":c.GetType().Name);
            }
        }
        bool FreeHud(Access.Box rect)=>FreeMail(rect,null);
        bool ClearEnvelope(Access.Box rect)=>FreeMail(MailSpace.Signal(rect),mailTrace);
        bool ClearCard(Access.Box rect)=>FreeMail(rect,cardTrace);
        bool FreeMail(Access.Box rect,MailTrace trace){
            if(mapWindows==null || !rect.Valid)return false;
            for(int i=0;i<blockers.Count;i++)if(rect.Conflicts(blockers[i])){
                trace?.Occupied(rect,blockers[i],i<blockerKinds.Count?blockerKinds[i]:"carte");
                return false;
            }
            if(!ToolsCover(rect,out var tool))return true;
            trace?.Occupied(rect,tool,"GUI Tools");
            return false;
        }
        void ReadInbox(Panel p){
            if(p==null || p.Revision<0)return;
            inbox.Sync(p);
            // Acknowledge only drawn rows or a successfully opened dossier.
            mailPanel=null;mailTicket=null;DismissMail();
        }
        bool BindMail(UITransform parent,Rect target){
            if(compactModel==null || parent==null || !parent.InteractiveGlobally ||
               !parent.VisibleGlobally || clock.ElapsedMilliseconds<bindMailAfter)return false;
            try{
                if(noticePress!=null && (!noticePress.Valid || noticePress.Area.Parent!=parent)){
                    mailPress.Cancel();ReleaseEnvelope();
                }
                if(noticePress==null){
                    noticePress=NativePress.Create(compactModel,parent,"Concert_Depêches",MailClick,MailDown);
                    noticePress.Label.Text="";
                }
                var area=noticePress.Area;
                SetLocalRect(area,LocalTo(parent,target));
                if(!area.VisibleSelf)area.VisibleSelf=true;
                if(!area.InteractiveSelf)area.InteractiveSelf=true;
                noticePress.Bind();
                return noticePress.Current!=null && Matches(area.GlobalRect,target) && area.VisibleGlobally && area.InteractiveGlobally;
            }catch(Exception e){
                if(bindMailAfter==0)Logger.LogWarning("CONCERT MAIL • bouton indisponible • "+e.GetType().Name);
                bindMailAfter=clock.ElapsedMilliseconds+12000;
                ReleaseEnvelope();return false;
            }
        }
        void ShowMail(){
            if(!ready || open || permit==null || fault!=null){DismissMail();return;}
            var p=panel;
            if(!permit.Shows(p) || p.Revision<0){DismissMail();return;}
            if(!ReferenceEquals(p,mailPanel)){
                inbox.Sync(p);mailPanel=p;mailTicket=null;
            }
            if(inbox.Count==0){DismissMail();mailTrace.Clear();cardTrace.Clear();return;}
            if(mailTicket==null && inbox.First!=null)mailTicket=new LetterTicket(p,inbox.First);
            if(!atMap){DismissMail();TraceMail(mapPause??"carte indisponible");return;}
            if(mapWindows==null){DismissMail();TraceMail("fenêtres indisponibles");return;}
            if(clock.ElapsedMilliseconds<mailRetry){DismissMail();return;}
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(view==null){DismissMail();TraceMail("vue indisponible");return;}
            var screen=ToBox(view.StandardizedRect);
            MeasureHud(screen);
            var fold=Active(mailFold)?ToBox(mailFold.UITransform.GlobalRect):default;
            var strip=Visible(banner)?ToBox(banner.UITransform.GlobalRect):default;
            mailTrace.ResetArea();
            var slot=mailAnchor.Locate(screen,Screen.width,Screen.height,fold,strip,ClearEnvelope,clock.ElapsedMilliseconds);
            if(!slot.Valid){DismissMail(true);TraceMail("différé",true);return;}
            var target=ToRect(slot);
            // Sibling of the HUD, never a child of the sliding or clipped portrait strip.
            var parent=Visible(endTurn)?endTurn.UITransform.Parent:
                Visible(mailRail)?mailRail.UITransform.Parent:banner?.UITransform?.Parent;
            bool interactive=BindMail(parent,target);
            if(!interactive){mailPress.Cancel();noticePress?.Hide();}
            mailButton=interactive;bannerRect=target;mailReady=true;
            TraceMail(interactive?"enveloppe":"raccourci");
            if(interactive && !mailReported){
                mailReported=true;Logger.LogInfo("CONCERT COURRIER • commande native "+target);
            }
        }

        // Native control for hit testing, presentation-only artwork in the same pass as the desk.
        void PaintSignal121(Rect r){
            // Only ornaments move. NativePress, the icon, counter and hit test all keep bannerRect.
            if(!inbox.Signal121)return;
            if(inbox.Urgent>0){
                if(!inbox.Shine121)return;
                float light=.6f-.4f*Mathf.Cos((clock.ElapsedMilliseconds%2400)*Mathf.PI/1200f);
                for(int i=4;i>=0;i--){
                    var edge=new Rect(r.x-i,r.y-i,r.width+2*i,r.height+2*i);
                    Tile(edge,new Color(1f,.84f,.48f,light*(i==0?.93f:.07f*(5-i))),4+i,null,1);
                }
                Tile(new Rect(r.x+3,r.y-1,r.width*.65f,3),new Color(1,1,.87f,light),1,thread);
            }else{
                var mark=new Rect(r.x+9,r.y-9-inbox.Lift121,18,18);
                Tile(mark,new Color32(233,196,119,255),9);
                Tile(mark,new Color32(255,230,174,255),9,null,1);
                Legend(mark,"!",medium??plain??regular,White,15,0);
            }
        }
        void PaintMail(Panel p){
            mailCardBox=default;
            if(Event.current.type!=EventType.Repaint)return;
            if(!mailReady || !atMap || open || !ReferenceEquals(p,mailPanel) || inbox.First==null || mapWindows==null){
                HideMailMedal();return;
            }
            var view=UIHierarchyManager.Instance?.MainFullscreenView;
            if(view==null || !mailAnchor.Matches(ToBox(view.StandardizedRect),Screen.width,Screen.height)){
                DismissMail();return;
            }
            var screen=view.StandardizedRect;
            if(screen.width<=0 || screen.height<=0){HideMailMedal();return;}
            var before=GUI.matrix;int depth=GUI.depth;
            try{
                GUI.depth=-120;
                var scale=Matrix4x4.Scale(new Vector3(Screen.width/screen.width,Screen.height/screen.height,1));
                GUI.matrix=scale*Matrix4x4.Translate(new Vector3(-screen.x,-screen.y,0));
                var r=bannerRect;
                bool hover=r.Contains(Event.current.mousePosition);
                var count=inbox.Count.ToString(L.Culture);
                Skin();Ramps();
                // A missing input template gives a keyboard hint only, without an invisible hit area.
                if(mailButton){
                    PaintSignal121(r);
                    Icon(9,new Rect(r.x+6,r.y+6,30,30),hover?White:Gold);
                    if(inbox.Urgent>0)Alert(r.xMax-13,r.y+13,count,11);
                    else Legend(new Rect(r.xMax-25,r.y+4,24,30),count,medium,White,14,0);
                }else{
                    Icon(9,new Rect(r.x+2,r.y+3,24,24),Gold);
                    Legend(new Rect(r.x+24,r.y+2,30,24),count,medium,Gold,15,0);
                    Caps(new Rect(r.x,r.y+23,r.width,17),MailKey,White,11);
                }
                bool painted=false;
                if(hover || inbox.Preview){
                    cardTrace.ResetArea();
                    var card=MailSpace.Card(ToBox(screen),ToBox(r),ClearCard);
                    if(card.Valid && !ToRect(card).Contains(Event.current.mousePosition)){
                        PaintDispatch(p,inbox.First,ToRect(card));
                        mailCardBox=card;painted=true;
                    }
                    TraceCard(painted?"affiché":card.Valid?"pointeur":"différé",!card.Valid);
                }
                if(!painted)HideMailMedal();
                var seen=inbox.First;
                inbox.Presented(clock.ElapsedMilliseconds,painted);
                if(!ReferenceEquals(seen,inbox.First)){
                    mailPress.Cancel();mailTicket=null;
                }
            }finally{GUI.matrix=before;GUI.depth=depth;}
        }
        bool ShowMailMedal(Emblem e,Rect stamp){
            if(e.Valid && mailButton && !mailMedalFailed && noticePress!=null && noticePress.Valid){
                try{
                    var host=noticePress.Area;
                    if(mailMedal==null)mailMedal=new NativeFrame.Medallion(host,0,e);
                    mailMedal.Show(LocalTo(host,stamp),e);
                    if(mailMedal.OnScreen(stamp))return true;
                }catch(Exception error){mailMedalFailed=true;ReportEmblem(error);}
            }
            HideMailMedal();
            return false;
        }
        void PaintDispatch(Panel p,DispatchItem item,Rect r){
            var x=r.x;var y=r.y;
            // Keep the native medal outside the opaque part of the IMGUI card.
            // Drawing the raw atlas here produced a black square on the T48 map.
            var stamp=new Rect(x+2,y+5,48,48);
            bool stamped=ShowMailMedal(ResolveEmblem(p,item.Other),stamp);
            if(stamped)r.xMin=x+54;
            Tile(r,new Color32(23,43,65,247),5);
            Tile(r,Color.white,5,shade);
            Tile(r,Brass,5,null,1);
            if(!stamped)Icon(9,new Rect(x+17,y+18,31,31),Gold);
            var name=item.Other==p.Institution?L.T("Fonds"):Person(p,item.Other);
            var ballot=item.Ballot(p);
            bool vote=ballot!=null;
            Legend(new Rect(x+66,y+5,230,25),vote?L.F("MotionUnknown16",Person(p,ballot.Target)):name,roman??medium,White,
                vote?16:19,.4f,TextAnchor.MiddleLeft,vote?11:13);
            string subject=Subject(p,item),title,deadline;
            if(item.IsRuling){
                var ruling=p.Rulings[item.Index];
                title=RulingText.Active(ruling)?L.F("Assembly15")+" · "+
                    (ruling.MustReply && ruling.Last==p.Turn?L.F("VUrgent"):L.F("H145",ruling.Last)):ReplyTitle(p,item);
                deadline=subject;
            }else if(item.IsPactWar){
                title=ReplyTitle(p,item);deadline=subject;
            }else if(vote){
                title=subject;
                deadline=LastTurn(p,item.Last);
            }else{
                title=ReplyTitle(p,item)+(subject.Length>0?"    "+subject:"");
                if(item.Tab==9 && item.Mode==1 && subject.Length>0 && RunWidth(plain??regular,title,11,.2f)>229)
                    title=L.F("F012")+"    "+Units(item.Id);
                deadline=LastTurn(p,item.Last);
            }
            Legend(new Rect(x+66,y+29,230,25),title,plain??regular,White,14,.2f,TextAnchor.MiddleLeft,11);
            Tile(new Rect(r.x+10,y+58,r.width-20,1),Color.white,1,thread);
            Legend(new Rect(r.x+12,y+60,r.width-68,24),deadline,plain??regular,Gold,13,.1f,TextAnchor.MiddleLeft,10);
            Caps(new Rect(x+239,y+61,53,22),MailKey,White,11,TextAnchor.MiddleRight);
        }
        static Access.Box DepositBounds(ResourceDepositPin pin,Access.Box view){
            var bounds=ToBox(pin.UITransform.GlobalRect);
            if(!view.Contains(bounds) || bounds.W>210 || bounds.H>210)bounds=default;
            foreach(var field in pinParts){
                var part=field?.GetValue(pin) as UIComponent;
                if(!Active(part))continue;
                var r=ToBox(part.UITransform.GlobalRect);
                if(!view.Contains(r) || r.W>210 || r.H>210)continue;
                bounds=OperatorPin.Join(bounds,r);
            }
            return bounds;
        }
        void ProductionTip(Panel p,Lease a,Rect r){
            float x=r.x,y=r.y;
            HintBackground(r);
            var ink=PaintTint(DiplomacyTheme.HintText);
            Plate(new Rect(x,y,r.width,30),PaintTint(DiplomacyTheme.HintTitle),4,4,0,0);
            Caps(new Rect(x+9,y,288,30),Product(a.Product)+"    "+L.F("VProducing"),PaintTint(DiplomacyTheme.HintHead),14);
            string names=Person(p,a.Operator)+"    "+a.Due+"     /     "+Person(p,a.Host)+"    "+(a.Quantity-a.Due);
            Legend(new Rect(x+10,y+31,286,24),names,HintFace,ink,14,.2f,TextAnchor.MiddleLeft,11);
            Legend(new Rect(x+10,y+57,286,25),L.F("D019")+"   "+Units(a.Fee),HintFace,Gold,13,.1f,TextAnchor.MiddleLeft,10);
        }
        void MarkConcessions(Panel p){
            if(Event.current.type!=EventType.Repaint || !atMap || p==null || p.Leases.Length==0 ||
               pinTile==null || pinOwner==null || mapWindows==null)return;
            if(!ReferenceEquals(pinPanel,p)){
                production.Clear();
                foreach(var a in p.Leases)
                    if(OperatorPin.Visible(p,a,a.Tile,a.Host))production[a.Tile]=a;
                pinPanel=p;
            }
            if(production.Count==0)return;
            var view=UIHierarchyManager.Instance?.MainFullscreenView;if(view==null)return;
            var screen=view.StandardizedRect;var area=ToBox(screen);
            if(!area.Valid)return;
            if(!pinsSeeded){
                pinsSeeded=true;
                foreach(var loaded in Resources.FindObjectsOfTypeAll<ResourceDepositPin>())
                    if(loaded!=null && loaded.gameObject.scene.IsValid())RememberPin(loaded);
            }
            // Never intercept input on a resource. Preserve the existing ownership seal and trade button.
            MeasureHud(area);
            int keep=blockers.Count,depth=GUI.depth;
            var before=GUI.matrix;
            try{
                GUI.depth=-110;
                var scale=Matrix4x4.Scale(new Vector3(Screen.width/screen.width,Screen.height/screen.height,1));
                GUI.matrix=scale*Matrix4x4.Translate(new Vector3(-screen.x,-screen.y,0));
                deposits.Clear();
                foreach(var pin in minePins){
                    if(pin==null || !pin.gameObject.activeInHierarchy || !pin.Shown || !Active(pin))continue;
                    var r=pin.UITransform.GlobalRect;
                    if(!screen.Contains(r.center))continue;
                    if(r.width>0 && r.height>0 && r.width<=210 && r.height<=210)blockers.Add(ToBox(r));
                    int tile=(int)pinTile.GetValue(pin);
                    if(!production.TryGetValue(tile,out var a) || !OperatorPin.Visible(p,a,tile,(int)pinOwner.GetValue(pin)))continue;
                    var bounds=DepositBounds(pin,area);
                    if(!bounds.Valid || bounds.W<10 || bounds.H<10 || !area.Contains(bounds))continue;
                    blockers.Add(bounds);
                    deposits.Add(new Deposit{Lease=a,Bounds=bounds});
                }
                if(deposits.Count==0)return;
                if(mailReady)blockers.Add(MailSpace.Signal(ToBox(bannerRect)));
                if(mailCardBox.Valid)blockers.Add(mailCardBox);
                Skin();Ramps();
                foreach(var deposit in deposits){
                    var spot=MailSpace.Site(area,deposit.Bounds,FreeHud);
                    if(!spot.Valid)continue;
                    blockers.Add(spot);
                    var cell=ToRect(spot);var a=deposit.Lease;
                    Tile(cell,new Color32(48,100,158,246),cell.width/2);
                    Tile(cell,Brass,cell.width/2,null,1);
                    var face=ResolveEmblem(p,a.Operator);
                    if(!face.Valid || !FallbackMedal(face,new Rect(cell.x+2,cell.y+2,cell.width-4,cell.height-4)))
                        Icon(a.Product!=null && a.Product.EndsWith("Strategic06")?10:4,new Rect(cell.x+3,cell.y+3,cell.width-6,cell.height-6),White);
                    if(!cell.Contains(Event.current.mousePosition))continue;
                    var card=MailSpace.Card(area,spot,FreeHud);
                    if(!card.Valid)continue;
                    blockers.Add(card);
                    ProductionTip(p,a,ToRect(card));
                }
            }finally{
                GUI.matrix=before;GUI.depth=depth;
                if(blockers.Count>keep)blockers.RemoveRange(keep,blockers.Count-keep);
            }
        }
    }
}
