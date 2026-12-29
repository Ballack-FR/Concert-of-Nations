using System;
using System.Linq;
using System.Threading;
using UnityEngine;
using UiGame=Amplitude.Mercury.Interop.Snapshots;
namespace Concert {
    public sealed partial class Plugin {
        const int Width=904,Height=620;
        static readonly Color Raised=new Color32(25,49,82,188), Quiet=new Color32(226,232,242,255),
            Gold=PaintTint(DiplomacyTheme.Gold), Teal=PaintTint(DiplomacyTheme.Teal),
            White=PaintTint(DiplomacyTheme.White), Rust=PaintTint(DiplomacyTheme.Rust);
        Rect position;
        float deskScale;
        Panel drawing;
        int selected=-1,tab,page;
        readonly MailView115 mailView=new MailView115();
        void ShowMail115(Panel p,bool visible){
            FermerGuide128();
            mailView.Show(visible);
            listKeys.Clear();dragButton=-1;confirmKey="";gesture.Cancel();
            GUIUtility.keyboardControl=0;
            if(visible){
                if(return117?.Mail==true && return117.Peer==Peer109)mailView.First=return117.First;
                ReadInbox(p);
            }
        }
        string amount="25",periods="3";
        bool exclusive;
        GUIStyle textStyle;
        static void Fill(float x,float y,float width,float height,Color color){
            var old=GUI.color;
            GUI.color=color;
            GUI.DrawTexture(new Rect(x,y,width,height),Texture2D.whiteTexture);
            GUI.color=old;
        }
        void Text(float x,float y,float w,float h,string s,Color color,int size=14,bool bold=false,TextAnchor anchor=TextAnchor.MiddleLeft){
            if(String.IsNullOrEmpty(s) || Event.current.type!=EventType.Repaint)return;
            var area=new Rect(x,y,w,h);
            if(size>=18 && bold){
                Legend(area,s,roman??medium??regular,color,size,.42f,anchor,size*.86f);return;
            }
            if(bold && size<=14 && s.Any(char.IsLetter) && !s.Any(char.IsLower)){
                Caps(area,s,color,size*.81f,anchor,.95f);return;
            }
            Legend(area,s,bold?(plain??medium??regular):regular,color,size*.92f,bold?.40f:.44f,anchor);
        }
        static void FrameLine(float x,float y,float w,float h,Color c){Tile(new Rect(x,y,w,h),c,2,null,.95f);}
        readonly Access.Gesture gesture=new Access.Gesture();
        long reviewUntil,agendaNotice40;
        static string Tous40=>LibelleGarantie31.Choix("Tous les empires","All empires","Alle Reiche","Todos los imperios","Tutti gli imperi","Todos os impérios","Wszystkie imperia","Все империи","Tüm imparatorluklar","모든 제국","全部帝国","所有帝國");
        static string ActionAgenda40=>LibelleGarantie31.Choix(
            "Impossible d’ouvrir ce dossier du Congrès. Consultez les dépêches à jour.",
            "Could not open this Congress case. Check your updated dispatches.",
            "Dieser Kongressfall konnte nicht geöffnet werden. Prüft die aktuellen Depeschen.",
            "No se pudo abrir el expediente del Congreso. Consulta los despachos recientes.",
            "Impossibile aprire il caso del Congresso. Consulta i dispacci aggiornati.",
            "Não foi possível abrir o caso no Congresso. Confira os despachos recentes.",
            "Nie udało się otworzyć sprawy w Kongresie. Sprawdź najnowsze depesze.",
            "Не удалось открыть дело Конгресса. Проверьте последние депеши.",
            "Kongre dosyası açılamadı. Güncel iletileri kontrol edin.",
            "의회 안건을 열 수 없습니다. 최신 전문을 확인하세요.",
            "无法打开此议会议案。请查看最新公文。","無法開啟此議會案件。請查看最新公文。");
        void ReviewAgain(){
            reviewUntil=clock.ElapsedMilliseconds+3800;
            Logger.LogInfo("CONCERT INTERFACE • fiche actualisée pendant le clic • aucun envoi");
        }
        bool Tap(Rect box,string caption,bool accent=true,string navigation=null){
            var ev=Event.current;
            int current=drawing?.Turn??-1,version=drawing?.Revision??-1;
            if(ev.type==EventType.MouseDown && ev.button==0 && box.Contains(ev.mousePosition)){
                reviewUntil=0;
                gesture.Begin(hudGeneration,current,tab,page,selected,(int)box.x,(int)box.y,caption,version,drawing,clock.ElapsedMilliseconds,
                    navigation,navigation==null?null:permit);
            }
            if(ev.type==EventType.Repaint && box.Contains(ev.mousePosition)){
                overControl=true;
                if(accent)RowLight(box,caption);
            }
            if(!GUI.Button(box,GUIContent.none,GUIStyle.none))return false;
            bool pressed=gesture.Active;
            if(gesture.End(hudGeneration,current,tab,page,selected,(int)box.x,(int)box.y,caption,version,drawing,
                navigation,navigation==null?null:ReadPermit()))return true;
            if(pressed)ReviewAgain();
            return false;
        }
        bool Button(int x,int y,int w,int h,string label,bool active=false,bool readyToUse=true,string navigation=null){
            var bounds=new Rect(x,y,w,h);
            bool hover=readyToUse && bounds.Contains(Event.current.mousePosition);
            bool click=readyToUse && Tap(bounds,label,false,navigation);
            if(Event.current.type!=EventType.Repaint)return click;
            bool arrow=label=="‹" || label=="›" || label=="×" || label=="+" || label=="−";
            bool selector=(y>=125 && y<=131 && w>=178) || y==234 && tab==9;
            Rect r=arrow?new Rect(x+(w-24)/2f,y+(h-24)/2f,24,24):new Rect(x,y+2,w,h-4);
            var border=readyToUse?(hover?White:Brass):(Color)new Color32(180,188,200,94);
            var ink=readyToUse?White:(Color)new Color32(191,203,220,155);
            if(!readyToUse && bounds.Contains(Event.current.mousePosition))overControl=true;
            bool down=hover && PressedHere(bounds,label);
            if(ShowButton(r,arrow?"":Layout.Label(label),active,hover,readyToUse,down)){
                if(arrow){
                    if(label=="×")Cross(r,ink);
                    else Legend(r,label,regular,ink,20,0);
                }else if(active && readyToUse && selector)Fill(x+10,y+h-2,w-20,1.3f,White);
                return click;
            }
            if(selector){
                if(active || hover)Tile(r,down?new Color32(16,33,52,224):new Color32(28,50,78,189),3);
                if(active)Fill(x+10,y+h-2,w-20,1.3f,White);
                Caps(new Rect(x+7,y,w-14,h),label,active?White:Gold,10.6f);
                return click;
            }
            Tile(new Rect(r.x,r.y+1.6f,r.width,r.height),new Color32(11,25,48,120));
            if(!readyToUse)Tile(r,new Color32(72,79,91,178));
            else Tile(r,Color.white,DiplomacyTheme.ButtonRadius,hover?copper:blue);
            if(down)Tile(r,new Color32(16,33,52,93));
            if(active && readyToUse && !hover)Tile(r,new Color32(93,132,165,83));
            Tile(r,border,DiplomacyTheme.ButtonRadius,null,active && readyToUse?1.18f:.86f);
            if(arrow){
                if(label=="×")Cross(r,ink);
                else Legend(r,label,regular,ink,20,0);
            }else{
                var inner=new Rect(r.x+5,r.y,r.width-10,r.height);
                if(!label.Any(char.IsLetter))Legend(inner,label,plain??regular,ink,12,.44f);
                else Caps(inner,label,ink,10.25f,TextAnchor.MiddleCenter,.95f);
            }
            return click;
        }
        void Cross(Rect r,Color color){
            Icon(8,new Rect(r.center.x-8.5f,r.center.y-8.5f,17,17),color);
        }
        static string Status(int code){switch(code){
            case 2:return L.T("Paix");case 3:return L.T("Alliance");case 4:return L.T("Lien de vassalité");case 5:return L.T("Même suzerain");
            case 6:return L.T("Relation extérieure");case 7:return L.T("Guerre");default:return L.T("Contact");}}
        string NameOf(int index){
            if(drawing!=null && drawing.Institution==index)return L.T("Fonds");
            if(drawing!=null && drawing.Institution+1==index)return L.T("Mission");
            if(drawing!=null && drawing.Who==index)return L.T("Vous");
            return Person(drawing,index);
        }
        int presentation=-1;
        bool shownWelcome;
        // UI-only reference. A late reply cannot follow us to another offer.
        Order feedbackOrder;
        partial void OpenDesk(){
            FermerGuide128();
            return117=null;draft117=null;ResetMineBatch117();
            feedbackOrder=null;ResetHearing();ResetPort();ResetReceipts();
            listKeys.Clear();gesture.Cancel();reviewUntil=0;
            ClearBackdrop();
            if(tab==11)ClearPreview();
            bool newGame=presentation!=hudGeneration;
            if(newGame){
                presentation=hudGeneration;selected=-1;tab=4;amount="25";periods="3";exclusive=false;
                message="";ResetForms();
            }
            ResetMarket();ResetCreditView();ResetLeaseView();page=countryFirst=mineFirst=0;dragButton=-1;mineChoice=null;stance=-1;confirmKey="";details=false;
            mailView.Show(false);audienceHost115=-1;archives34=false;
            position=Rect.zero;
            if(!atCongress && !EnabledTab(Air31.Page(tab,mineMode)))tab=4;
            if(!atCongress && fromPartner<0 && (tab==7 || tab==9 && ruleMode==3) && panel!=null && panel.Congress)
                Choose(panel,4,false);
            if(!atCongress && panel!=null && panel.Revision>=0 && fault==null &&
                !ReprendreCourrier136(panel) && MailView115.OnOpening(panel,fromPartner))
                ShowMail115(panel,true);
            if(fromPartner>=0){
                selected=fromPartner;
                tab=5;
                var p=panel;
                if(p!=null)countryFirst=Rows.Reveal(0,Array.FindIndex(p.Links,l=>l.Empire==selected),CountryRows);
            }
        }
        partial void ResetConversation();
        void ResetForms(){
            draftParty=-1;revisionForm.Cancel();ResetMarket();ResetLeaseView();
            mineMode=creditMode=fundMode=seatPage=membersFirst100=third=pactMode=secondFlag=fieldAdvisor=0;
            ruleMode=measure=section=material=invited=accessPage=0;
            mineShare=75;mineFee="5";mineLength="12";principal=commitment=request="100";
            coupon="2";tenor="5";confirmKey="";confirmTurn=confirmRev=-1;detailed=false;
            ResetSupport();restrictionLength="6";ResetConversation();
        }
        partial void DrawDesk(Panel p){
            VerifierConfirmation136(p);
            drawing=p;Skin();Ramps();
            if(inPane98 && WantsAgenda98 && p!=null && p==panel){
                DrawPane98(p);return;
            }
            bool welcome=p!=null && p.Revision<0 && fault==null;
            bool notice=p==null || fault!=null;
            int width=notice?700:welcome?810:Width;
            int height=notice?216:welcome?424:Height;
            var lane=PortraitLane();
            float top=toolMode?28f:0f;
            if(viaDiplomacy && lane.Valid)top=Mathf.Max(top,lane.Y);
            float scale=DiplomacyTheme.Limit(Screen.width,Screen.height,width,height,top,lane);
            if(scale<.2f || viaDiplomacy && !lane.Valid){open=false;HideFrame();return;}
            var old=GUI.matrix;int depth=GUI.depth;
            try {
                GUI.depth=-200;
                if(position.width!=width || position.height!=height || welcome!=shownWelcome || viaDiplomacy){
                    position=new Rect((Screen.width/scale-width)/2,(Screen.height/scale-height)*(viaDiplomacy && !notice && !welcome?.06f:.45f),width,height);
                    shownWelcome=welcome;
                }
                position.x=lane.Valid?((lane.X+lane.W*.5f)/scale-width*.5f):Mathf.Clamp(position.x,0f,Screen.width/scale-width);
                position.y=Mathf.Clamp(position.y,top/scale,Screen.height/scale-height);
                deskScale=scale;
                bool covered=nativeFrame!=null && nativeFrame.Drawn;
                if(frameDisabled || pauseMenu==null || header==null || messageSkin==null)PrepareBackground(position,scale);
                BindEmbassyClose(position,scale);
                if(!open || visit.Waiting)return;
                if(!covered)Fill(0,0,Screen.width,Screen.height,welcome || notice?(Color)new Color32(234,242,250,42):(Color)new Color32(13,25,39,(byte)(viaDiplomacy?16:56)));
                GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
                position=GUI.Window(474123,position,Content,GUIContent.none,GUIStyle.none);
                PeindreMarge139();
            }finally{GUI.matrix=old;GUI.depth=depth;}
        }
        void Content(int window){
            // Unity can replay window contents after GUI.Window returns. Keep the
            // entire native render pass within the callback that paints the controls.
            StartFrame(position,deskScale);
            bool release=Event.current.rawType==EventType.MouseUp && Event.current.button==0;
            try{if(Event.current.type==EventType.Repaint)marge139=null;helpText=emblemTip=null;overControl=false;PanelContent();}
            finally{
                // Dropping the pointer outside the original control never calls Gesture.End.
                if(release)gesture.Cancel();
                FinishFrame();
            }
        }
        void PanelContent(){
            var p=drawing;
            if(p==null || fault!=null || p.Revision<0){FermerGuide128();FondDossier130();return;}
            float centre=WideVote115(p)?(room100.Width-Width)*.5f:0;
            if(FiltrerLecture130(p,centre))return;
            FondDossier130();
            if(Event.current.type!=EventType.Repaint || !LectureActive128(p))return;
            GUI.BeginGroup(new Rect(centre,0,Width,Height));
            try{LireGuide128(p);}finally{GUI.EndGroup();}
        }
        void FondDossier130(){
            var p=drawing;
            if(p==null || fault!=null){
                Background(700,216,true);
                if(!NativeDraw)Plate(new Rect(0,0,700,60),new Color32(33,59,93,211),5,5,0,0);
                if(!NativeTitle)Text(22,10,655,40,L.T("Concert des nations"),White,21,true,TextAnchor.MiddleCenter);
                Text(37,71,626,73,fault==null?L.T("En attente de votre tour de jeu…"):invalidSave?Choix125.Incompatible:L.T("Les règlements sont suspendus. Conservez votre sauvegarde précédente et consultez le journal BepInEx."),White,15,false,TextAnchor.MiddleCenter);
                if(Button(271,159,158,33,L.T("Fermer")))open=false;
                return;
            }
            if(p.Revision<0){Welcome(p);return;}
            bilateral=-1;FollowDraft117(p);FollowQuestion(p);
            if(inPane98){
                if(tab!=7 && tab!=9){open=false;return;}
            }else{
                Background(Width,Height,false);
                Frieze(p);
                if(atCongress)AgendaTabs(p);else Tabs(p);
            }
            offsetY=40;
            GUI.BeginGroup(new Rect(0,40,WideVote115(p)?room100.Width:Width,Height-40));
            try {
                confirmationVue139=false;
                bool split=!mailView.Active && (tab==0 || tab==4 || tab==5 || tab==11);
                if(!NativeDraw && split){
                    Plate(new Rect(20,114,260,404),new Color32(23,46,74,119),5,5,4,4);
                    Plate(new Rect(288,114,596,404),new Color32(76,92,118,96),5,5,4,4);
                    Plate(new Rect(20,114,260,36),new Color32(27,52,79,174),5,5,0,0);
                    Plate(new Rect(288,114,596,49),new Color32(28,52,79,176),5,5,0,0);
                }else if(!NativeDraw && !inPane98){
                    Plate(new Rect(20,114,864,404),new Color32(62,80,109,105),5,5,4,4);
                    if(!mailView.Active && tab>=6 && tab<=10)Plate(new Rect(20,114,864,58),new Color32(24,49,77,166),5,5,0,0);
                }
                if(!LectureActive128(p) && AccesGuide128(p))return;
                if(mailView.Active)Letters(p);
                else if(answering!=null)ShowDecision(p);
                else if(sideId>0)ThirdParty(p);
                else if(tab==0)Negotiate(p);
                else if(tab==1)AidCard(p);
                else if(tab<=3)ListPage(p);
                else if(tab==4)Mandates(p);
                else if(tab==5)Spheres(p);
                else if(tab==6)Credits(p);
                else if(tab==7)Fund(p);
                else if(tab==8)Pacts(p);
                else if(tab==9 && atCongress){
                    AssemblyHeader108(p);
                    AssemblyDesk(p);
                }
                else if(tab==9)Sanctions(p);
                else if(tab==10)Mines(p);
                else if(tab==11)Conversation(p);
                // Un devis natif peut changer ou disparaître sans changer la révision.
                // Attendre un dessin complet avant de retirer une confirmation absente.
                if(Event.current.type==EventType.Repaint && !confirmationVue139 && !string.IsNullOrEmpty(confirmKey))
                    AnnulerConfirmation136();
                VerifierConfirmation136(p);
                var caption=message;
                var result=lastDecision;
                bool scoped=result?.Command!=null && result.Command.Action==Act.Support &&
                    !string.IsNullOrEmpty(result.Report) && result.Report==caption;
                bool visible=scoped && answering==null && result.FeedbackFor(p,feedbackOrder,viaDiplomacy?visit.Target:-1) &&
                    (result.Command.Action==Act.Support?tab==8 && pactMode==2 && frontList:
                        tab==10 && mineMode==1 && page>=0 && page<p.Leases.Length && p.Leases[page].Id==result.Command.Id);
                string info=Volatile.Read(ref queued)!=null?L.T("Examen de la proposition…"):
                    scoped?(visible?L.Report(caption):""):L.T(caption);
                DispatchItem building=null;
                int footerWidth=viaDiplomacy || atCongress?552:638;
                if(mailView.Active || result?.Command?.Action==Act.Ballot &&
                    caption=="Décision enregistrée • consultez le journal" && queued==null && ConfirmedVote115(p,result.Command))info="";
                else if(atCongress && (answering!=null || string.IsNullOrEmpty(info) || info.StartsWith("F8",StringComparison.Ordinal)))info="";
                else if(answering!=null || string.IsNullOrEmpty(info) || info.StartsWith("F8",StringComparison.Ordinal)){
                    var mail=Dispatches.For(p,Peer109);
                    var danger=p.Links.FirstOrDefault(l=>(Peer109<0 || l.Empire==Peer109) && l.Warning.HasValue);
                    int next=Lobbies.InternalTask(p,EnabledTab,mail,Peer109);
                    // A domestic building notice belongs to the current resource partner.
                    // It must not read like a requirement for a new airport or another empire.
                    if(next==10 && mail.Length==0 && danger==null && tab==10 && mineMode<=1 &&
                        answering==null && sideId<=0 && reading==null && mineChoice==null)
                        building=TradeWork.For(p,Peer109).FirstOrDefault(q=>q.Mode==TradeWork.Build);
                    info=mail.Length>0?L.F("VPending")+"    "+mail.Length:danger!=null?
                        L.F("Dipl01")+"    ·    "+NameOf(danger.Empire):next==4?
                        L.T(Lobbies.Pages[4])+"    ·    "+L.F("E053"):building!=null?
                        Product(p.Leases[building.Index].Product)+"    ·    "+NameOf(building.Other)+"    ·    "+L.F("H028")+"    ›":"";
                }
                if(viaDiplomacy && !mailView.Active && answering==null && sideId<=0 && queued==null &&
                    (tab==3 || tab==2 && flowParty==-1) && (string.IsNullOrEmpty(info) || info.StartsWith("F8",StringComparison.Ordinal)) && building==null)
                    info=Tous40;
                if(!NativeDraw && !inPane98)Plate(new Rect(0,528,Width,52),new Color32(28,48,74,145),0,0,5,5);
                if(reviewUntil>clock.ElapsedMilliseconds && queued==null)
                    SingleLine(new Rect(30,534,footerWidth,36),mailView.Active && agendaNotice40==reviewUntil?ActionAgenda40:L.F("F088"),plain??regular,Gold,13.4f);
                else if(!mailView.Active && visible && result.SupportPayments!=null && queued==null){
                    var payments=result.SupportPayments;
                    if(payments.Length>0)info+="    "+Signed(payments.Sum(r=>Brief.Movement(p,r)));
                    info+="    ·    "+ReliefSummary(result);
                    SingleLine(new Rect(30,534,footerWidth-37,36),info,plain??regular,White,13.4f);
                    string receipt=ReliefItems(p,result);
                    if(receipt.Length>0)Cue(Math.Min(footerWidth+4,40+RunWidth(plain??regular,info,13.4f,.32f)),542,
                        L.F("RelHelp",NameOf(result.Command.Other))+"\n"+receipt);
                }else if(building!=null){
                    var jump=new Rect(30,534,footerWidth,36);
                    SingleLine(jump,info,plain??regular,Gold,13.4f);
                    if(Tap(jump,"build/"+building.Id,navigation:"build/"+building.Id+"/"+building.Other))OpenWork(p,building);
                }else{
                    int width=inPane98?844:footerWidth;
                    Text(30,534,width,36,info,White,14);
                    if(caption=="Action non confirmée" && info==L.F("A047"))
                        Help(new Rect(30,534,width,36),Tip16.Card(info,L.F("CheckOutcome147")));
                }
                if(!inPane98){
                    string close=atCongress?L.F("RulingBack15"):viaDiplomacy?L.F("E056"):L.T("Fermer");
                    if(Button(atCongress || viaDiplomacy?590:687,537,atCongress || viaDiplomacy?279:182,32,Access.WithShortcut(close,EffectiveShortcut),navigation:"close"))open=false;
                }else if(!String.IsNullOrEmpty(info))Rule(527);
                if(!LectureActive128(p))Hint();
            }finally{
                // A control disabled or removed on refresh receives no GUI.Button release.
                if(Event.current.rawType==EventType.MouseUp && Event.current.button==0 && gesture.Replaced(p))
                    ReviewAgain();
                offsetY=0;GUI.EndGroup();
            }
        }
        partial void Conversation(Panel p);
        string treasuryLabel,treasuryLocale;
        int treasuryMilli;
        int? treasuryRate;
        string NativeBudget(Panel p){
            if(treasuryLabel!=null && treasuryMilli==p.Raw && treasuryRate==p.IncomeRaw &&
                p.IncomeRaw.HasValue && treasuryLocale==L.Code)return treasuryLabel;
            string label=null;
            long units=Layout.Whole(p.Raw);
            // Use the native short label only when the game returns a whole amount.
            if(Math.Abs(units)>=100000){
                try{
                    var helper=HarmonyLib.AccessTools.Field(typeof(Amplitude.Mercury.Utils),"FormatUtils")?.GetValue(null)
                        as Amplitude.Mercury.UI.Helpers.FormatUtils;
                    if(helper!=null){
                        Amplitude.FixedPoint amount=(int)units;
                        var s=helper.FormatAmount(amount,true,(Amplitude.Mercury.UI.Helpers.Rounding)0,false,0,false);
                        if(!string.IsNullOrEmpty(s) && s.Length<18 && !s.StartsWith("%") &&
                            !s.Contains(".") && !s.Contains(",") && !s.Contains("<"))label=s;
                    }
                }catch{ /* The same integer still works during UI initialization. */ }
            }
            treasuryMilli=p.Raw;treasuryRate=p.IncomeRaw;treasuryLocale=L.Code;
            return treasuryLabel=Layout.MoneyLine(p,p.IncomeRaw,label);
        }
        void Frieze(Panel p){
            if(!NativeDraw)Plate(new Rect(0,0,Width,91),new Color32(81,96,123,230),5,5,0,0);
            Caps(new Rect(22,8,198,16),L.T("Trésor"),Silk,10,TextAnchor.MiddleLeft);
            var cash=PaperHead.Cash;var title=PaperHead.Title;
            Text(cash.X,cash.Y,cash.W,cash.H,NativeBudget(p),White,14);
            Help(ToRect(cash),Tip16.Card(L.T("Trésor"),Tip16.Strong(p.Budget)));
            if(!NativeTitle)Text(title.X,title.Y,title.W,title.H,atCongress?L.F("Agenda16"):L.T("Concert des nations"),White,22,true,TextAnchor.MiddleCenter);
            Caps(ToRect(PaperHead.Turn(viaDiplomacy)),L.F("Turn",p.Turn),White,11,TextAnchor.MiddleRight);
            if(DiplomacyTheme.ShowClose(viaDiplomacy) && Button(855,10,34,32,"×",navigation:"close"))open=false;
            if(atCongress){Help(ToRect(title),EntryHelp115.Congress());return;}
            if(ToRect(title).Contains(Event.current.mousePosition))Help(ToRect(title),LobbySummary109(Rules109.Active)+"\n"+Choix125.Scope);
            if(!LectureActive128(p) && !mailView.Active && answering==null && sideId<=0 && return117?.Mail==true &&
                (tab==1 || tab==9 || tab==8 && (pactMode==0 || pactMode==3)) &&
                BackAt108(32,59,L.F("VMail"))){
                ReturnDecision117(p);return;
            }
            var letters=Dispatches.Mail(p,Peer109);
            int pending=letters.Count(q=>q.RequiresAction);
            if(letters.Length>0 || mailView.Active){
                var r=ToRect(PaperHead.Mail);
                if(Tap(r,L.F("VMail"),navigation:mailView.Active?"mail/back":"mail/open"))ShowMail115(p,!mailView.Active);
                if(mailView.Active)Fill(r.center.x-13,r.yMax-2,26,2,White);
                Icon(9,new Rect(r.center.x-12,r.center.y-12,24,24),mailView.Active?White:Gold);
                if(pending>0)Alert(690,16,pending.ToString(),9);
                Help(r,mailView.Active?L.T("Retour")+"    ·    "+Air31.Titre(tab,mineMode):
                    L.F("VMail")+"\n"+L.F("VPending")+"    "+pending+"\n"+L.F("Info120")+"    "+(letters.Length-pending));
            }
            if(!viaDiplomacy)GUI.DragWindow(new Rect(0,0,646,48));
        }
        void Negotiate(Panel p){
            PaintedStrip107(15,new Rect(288,114,596,60),128);
            var current=Countries(p,false);
            if(current==null)return;
            int nom134=MedalLeader132(current.Empire,new Rect(307,126,36,36))?352:309;
            var titre134=new Rect(nom134,116,580-nom134,30);
            PlayerHover(titre134,current.Empire);
            SiteLine115(titre134,NameOf(current.Empire),roman??medium??regular,White,19,14);
            SiteLine115(new Rect(nom134,146,580-nom134,25),Status(current.Relation),plain??regular,current.Relation==7?Rust:Teal,15,12);
            Text(309,174,532,27,L.F("AidPower",current.Power),Quiet);
            Fill(309,201,530,5,Raised);Fill(309,201,530*current.Power/100f,5,Teal);
            Text(309,211,530,30,L.F("AidNeed",current.Dependent),Quiet);
            Help(new Rect(309,174,530,35),Tip16.Card(L.F("A076"),L.F("AidPower",current.Power),L.F("A073"),L.F("InfAid93")));
            Help(new Rect(309,211,530,30),Tip16.Card(L.F("A076"),L.F("AidNeed",current.Dependent),L.F("A073"),L.F("InfAid93")));
            if(current.Relation==7){Text(309,260,514,70,L.T("La guerre interrompt les paiements directs entre vos deux empires."),Rust,16);return;}
            if(current.AidSanction129){Text(309,260,514,70,Demandes129.Sanctions,Gold,16);return;}
            Text(309,249,250,29,L.T("Montant par tour"),White,14,true);
            Text(571,249,270,29,L.T("Nombre de tours  (1 à 30)"),White,14,true);
            amount=FieldText(309,280,240,amount,7);
            periods=FieldText(571,280,268,periods,2);
            int n,d;int.TryParse(amount,out n);int.TryParse(periods,out d);
            if(d==1)exclusive=false;
            if(Button(309,326,530,31,exclusive?L.F("A092"):L.F("A093"),false,d>1))exclusive=!exclusive;
            bool valid=n>0 && n<=Ledger.Limit && d>0 && d<=30;
            bool opposed=p.OpposedGift(current.Empire);
            string offre136=p.Aide136(current,true),demande136=p.Aide136(current,false);
            Text(309,364,539,56,valid?L.F("AidTotal",n*d)+"\n"+(exclusive?L.T("L’accord remplace les autres aides reçues."):L.T("Chacun peut interrompre les prochains versements.")):L.T("Saisissez des montants et une durée valides."),Quiet,14);
            if(valid && Event.current.type==EventType.Repaint){
                Help(new Rect(309,365,530,55),Tip16.Card(L.F("VAidTotal"),Units(n)+" × "+Units(d)+"    "+Tip16.Strong(Units((long)n*d)),
                    L.F("TooltipEffect16"),L.F(exclusive?"F051":"VGift")+(d>1?"\n"+Demandes129.FinAide139i:"")));
                if(offre136==null && !opposed && n*1000L>p.Raw)Help(new Rect(309,449,250,42),L.F("F045"));
            }
            if(Button(309,449,250,42,L.T("Proposer une aide"),true,offre136==null && !opposed && valid && n*1000L<=p.Raw))Submit(p,Act.Offer,current.Empire);
            if(offre136!=null)Obstacle136(309,421,250,449,42,offre136,L.T(Lobbies.Pages[1]));
            else if(opposed)Help(new Rect(309,449,250,42),L.F("OpposedSupport115"));
            if(Button(575,449,264,42,L.T("Demander une aide"),false,demande136==null && valid))Submit(p,Act.Request,current.Empire);
            if(demande136!=null)Obstacle136(575,421,264,449,42,demande136,L.T(Lobbies.Pages[1]));
        }
        void Obstacle136(int x,int y,int largeur,int bouton,int hauteur,string motif,string rubrique){
            SiteLine115(new Rect(x,y,largeur,bouton-y),motif,plain??regular,Rust,14,11);
            Help(new Rect(x,y,largeur,bouton+hauteur-y),Tip16.Card(rubrique,motif));
        }
        GUIStyle entryStyle;
        string FieldText(int x,int y,int width,string value,int max){
            string field="f"+x+"."+y;
            bool editing=GUI.GetNameOfFocusedControl()==field;
            Rect r=new Rect(x,y,width,33);
            float light=ControlLight(r,field);
            Tile(r,Color.Lerp(new Color32(20,41,67,180),new Color32(55,78,110,194),light),3);
            Tile(r,editing?Gold:Color.Lerp(new Color32(213,225,236,140),Silk,light),3,null,editing?1.18f:.85f);
            if(entryStyle==null){
                entryStyle=new GUIStyle(GUIStyle.none){fontSize=14,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(8,8,2,2),clipping=TextClipping.Clip};
                entryStyle.normal.textColor=entryStyle.focused.textColor=entryStyle.active.textColor=entryStyle.hover.textColor=Color.clear;
            }
            GUI.SetNextControlName(field);
            Color oldCursor=GUI.skin.settings.cursorColor,oldSelection=GUI.skin.settings.selectionColor;
            string result;
            try{
                GUI.skin.settings.cursorColor=Color.clear;GUI.skin.settings.selectionColor=Color.clear;
                result=GUI.TextField(new Rect(x+1,y+1,width-2,31),value,max,entryStyle);
            }finally{GUI.skin.settings.cursorColor=oldCursor;GUI.skin.settings.selectionColor=oldSelection;}
            if(Event.current.type==EventType.Repaint){
                var font=plain??regular;
                var edit=editing?GUIUtility.GetStateObject(typeof(TextEditor),GUIUtility.keyboardControl) as TextEditor:null;
                int at=edit==null?0:Mathf.Clamp(edit.cursorIndex,0,result.Length);
                int mark=edit==null?at:Mathf.Clamp(edit.selectIndex,0,result.Length);
                Func<string,float> measure=s=>RunWidth(font,s,14,.32f);
                var part=Layout.Slice(result,at,width-20,measure);
                float left=measure(part.Text.Substring(0,part.Caret));
                if(mark!=at){
                    float right=measure(part.Text.Substring(0,Mathf.Clamp(mark-part.Start,0,part.Text.Length)));
                    Fill(x+9+Mathf.Min(left,right),y+5,Mathf.Abs(right-left),23,new Color32(101,143,194,163));
                }
                Legend(new Rect(x+9,y+1,width-15,31),part.Text,font,White,14,.32f,TextAnchor.MiddleLeft);
                if(editing && (clock.ElapsedMilliseconds%1050)<675)Fill(x+10+left,y+7,1,19,Gold);
            }
            return result;
        }
        void Submit(Panel p,Act action,int other,int id=0){
            if(!DecisionAllowed(p))return;
            int n,d;int.TryParse(amount,out n);int.TryParse(periods,out d);
            var cmd=new Order{Generation=p.Generation,Turn=p.Turn,Who=p.Who,Revision=p.Revision,Other=other,
                Id=id,Amount=n,Periods=d,Exclusive=exclusive,Action=action};
            if(QueueDecision(p,cmd)){
                if(action==Act.Offer || action==Act.Request)SentAid109(p,cmd);
            }
        }
        void ListPage(Panel p){
            if(OrderRecord119(p))return;
            if(tab==1){BandeRegistre134(15,114,68,L.T(Lobbies.Pages[1]));Text(56,196,790,80,L.T("Aucun accord d’aide en cours. Retrouvez les versements dans Reçus."),Quiet,17);return;}
            if(tab==2){ReceiptDesk(p);return;}
            BandeRegistre134(21,114,68,L.T(Lobbies.Pages[3]));
            int count=p.Events.Length;
            page=ScrollRows(page,count,6,new Rect(30,184,850,332));
            if(count==0)Text(56,196,790,80,L.T("Aucun événement diplomatique."),Quiet,17);
            for(int i=0;i<6 && page+i<count;i++){
                int j=page+i,y=188+i*55;
                if(i>0)Fill(42,y-3,815,1,Raised);
                var e=p.Events[j];
                Text(44,y,270,18,L.F("TurnShort",e.Turn),Quiet,13);
                var source=new Rect(44,y+19,251,30);
                if(e.A==e.B)SingleLine(source,Layout.Bulletin(e,p.Who,Mark),plain??regular,Gold,14);
                else HistoryName103(p,source,e.A==p.Who?e.B:e.A,Gold);
                Fill(303,y+3,1,42,new Color32(220,227,235,49));
                string report=L.Report(e.Message,Product);
                Text(321,y,533,48,report,White);
                Help(new Rect(321,y,533,48),report);
            }
        }
    }
}
