using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    static class Invite139d {
        static string Lire(params string[] formes)=>formes[Math.Max(0,Array.IndexOf(L.Languages,L.Code))];
        internal static string Suite=>Lire(
            "Une fois la mesure en vigueur, vous pourrez inviter d’autres empires à l’appliquer.",
            "Once the measure is in effect, you can invite other empires to apply it.",
            "Sobald die Maßnahme gilt, könnt Ihr andere Reiche einladen, sich anzuschließen.",
            "Cuando entre en vigor, podrás invitar a otros imperios a aplicar la medida.",
            "Una volta in vigore, potrai invitare altri imperi ad applicare la misura.",
            "Quando a medida entrar em vigor, você poderá convidar outros impérios a adotá-la.",
            "Gdy ograniczenie wejdzie w życie, możesz zaprosić inne imperia do jego stosowania.",
            "Когда мера вступит в силу, вы сможете предложить другим империям присоединиться.",
            "Tedbir yürürlüğe girince diğer imparatorlukları da bu tedbiri uygulamaya davet edebilirsiniz.",
            "조치가 발효되면 다른 제국에도 동참을 요청할 수 있습니다.",
            "措施生效后，你可以邀请其他帝国一同执行。",
            "措施生效後，你可以邀請其他帝國一同執行。");
        internal static string Choisir=>Lire(
            "Choisir un invité",
            "Choose an invitee",
            "Gast auswählen",
            "Elegir un invitado",
            "Scegli chi invitare",
            "Escolher convidado",
            "Wybierz zapraszane imperium",
            "Выбрать адресата",
            "Davet edilecek devleti seç",
            "초대할 제국 선택",
            "选择邀请对象",
            "選擇邀請對象");
        internal static string Preparer=>Lire(
            "Préparer l’invitation",
            "Prepare invitation",
            "Einladung vorbereiten",
            "Preparar invitación",
            "Prepara l’invito",
            "Preparar convite",
            "Przygotuj zaproszenie",
            "Подготовить приглашение",
            "Daveti hazırla",
            "초대 준비",
            "准备邀请",
            "準備邀請");
        internal static string Envoyer=>Lire(
            "Envoyer l’invitation",
            "Send invitation",
            "Einladung senden",
            "Enviar invitación",
            "Invia l’invito",
            "Enviar convite",
            "Wyślij zaproszenie",
            "Отправить приглашение",
            "Daveti gönder",
            "초대 보내기",
            "发送邀请",
            "傳送邀請");
        internal static string Envoyee=>Lire(
            "Invitation envoyée",
            "Invitation sent",
            "Einladung gesendet",
            "Invitación enviada",
            "Invito inviato",
            "Convite enviado",
            "Wysłano zaproszenie",
            "Приглашение отправлено",
            "Davet gönderildi",
            "초대 전송 완료",
            "邀请已发送",
            "邀請已傳送");
        internal static string Invite=>Lire(
            "Destinataire",
            "Recipient",
            "Empfänger",
            "Destinatario",
            "Destinatario",
            "Destinatário",
            "Adresat",
            "Адресат",
            "Alıcı",
            "수신자",
            "收件方",
            "收件方");
        internal static string Auteur=>Lire(
            "Seul l’empire à l’origine de la mesure peut inviter d’autres empires.",
            "Only the empire that started this measure can invite others.",
            "Nur das Reich, das die Maßnahme eingeleitet hat, kann andere einladen.",
            "Solo el imperio que inició la medida puede invitar a otros.",
            "Solo l’impero che ha avviato la misura può invitarne altri.",
            "Só o império que iniciou a medida pode convidar outros.",
            "Tylko imperium, które wprowadziło to ograniczenie, może zapraszać inne imperia.",
            "Приглашать других может только империя, первой принявшая эту меру.",
            "Yalnızca tedbiri başlatan imparatorluk diğerlerini davet edebilir.",
            "조치를 처음 시행한 제국만 다른 제국을 초대할 수 있습니다.",
            "只有发起这项措施的帝国才能邀请其他帝国。",
            "只有發起這項措施的帝國才能邀請其他帝國。");
        internal static string Aucun=>Lire(
            "Aucun autre empire à inviter pour cette mesure.",
            "No other empire to invite to join this measure.",
            "Kein weiteres Reich kann zu dieser Maßnahme eingeladen werden.",
            "No hay más imperios a los que invitar a sumarse a esta medida.",
            "Nessun altro impero da invitare ad aderire a questa misura.",
            "Não há outro império a convidar para esta medida.",
            "Nie można zaprosić kolejnych imperiów do stosowania tego ograniczenia.",
            "Больше некому предложить присоединиться к этой мере.",
            "Bu tedbire davet edilebilecek başka imparatorluk yok.",
            "이 조치에 초대할 다른 제국이 없습니다.",
            "没有其他可邀请参与这项措施的帝国。",
            "沒有其他可邀請參與這項措施的帝國。");
        internal static string Delai=>Lire(
            "L’empire invité peut répondre jusqu’au tour {0} inclus.",
            "The invited empire can reply through turn {0}.",
            "Das eingeladene Reich kann bis einschließlich Runde {0} antworten.",
            "El imperio invitado puede responder hasta el turno {0} inclusive.",
            "L’impero invitato può rispondere fino al turno {0} incluso.",
            "O império convidado pode responder até o fim do turno {0}.",
            "Zaproszone imperium może odpowiedzieć do końca tury {0}.",
            "Приглашённая империя может ответить до конца хода {0}.",
            "Davet edilen imparatorluk {0}. turun sonuna kadar yanıt verebilir.",
            "초대받은 제국은 {0}턴이 끝날 때까지 응답할 수 있습니다.",
            "受邀帝国可以在第{0}回合结束前回复。",
            "受邀帝國可以在第{0}回合結束前回覆。");
    }
    public sealed partial class Plugin {
        int ruleMode,measure,section,material,invited,accessPage;
        int tradeId109;
        bool tradeInvitation109;
        string restrictionLength="6";
        string Sector(Panel p,int mask,int item){
            if(item>=0){
                var product=p.Goods.FirstOrDefault(g=>g.Id==item);
                return product==null?L.F("ResourceNo",item+1):TradeProduct99(product);
            }
            return mask==1?L.T("Produits de luxe"):mask==2?L.T("Ressources stratégiques"):L.T("Toutes les ressources");
        }
        void EmptyCommerce(int icon,string label,string tip,bool illustrated=false){
            if(Event.current.type!=EventType.Repaint)return;
            if(!illustrated)Icon(icon,new Rect(425,269,50,50),Gold);
            var face=roman??medium??regular;
            float width=Math.Min(770,RunWidth(face,label,18,.42f)+4);
            var box=new Rect(450-(width+29)/2,illustrated?384:332,width,60);
            Legend(box,label,face,White,18,.42f,TextAnchor.MiddleCenter,15.5f);
            Cue(box.xMax+10,box.center.y-9.5f,tip);
        }
        // Même intersection que Council.Overlaps, sur les seules mesures personnelles visibles.
        static Rule Recoupement40(Panel p,int target,Measure kind,int mask,int product)=>
            p.Embargoes.FirstOrDefault(r=>r.Recoupe139c(p.Who,target,kind,mask,product,p.Turn));
        string Mesure40(Panel p,Rule r)=>L.F("I053",r.Id)+"    "+L.T(Council.RuleLabel(r.Kind))+"    "+Sector(p,r.Mask,r.Product)+"    "+L.F("H145",r.Until-1);

        void OuvrirMesure139d(Panel p,int id){
            ChangeSheet();ruleMode=1;tradeId109=id;tradeInvitation109=false;
            page=new Trade109(p,viaDiplomacy?visit.Target:-1).Resolve(p,id,false);
            invited=0;GUI.FocusControl(null);
        }
        // Un simple classement par date ne garantit pas la bonne cible. Attendre
        // le reçu de cet ordre puis chercher la mesure dans la projection active.
        bool AttendreMesure139d(Panel p){
            var o=feedbackOrder;
            bool memeTour=p.Who==o.Who && p.Generation==o.Generation && p.Turn==o.Turn;
            if(memeTour && p.Revision==o.Revision){
                Text(56,196,790,80,L.T("Examen de la proposition…"),Quiet,17);return true;
            }
            var resultat=lastDecision;feedbackOrder=null;
            var mesure=memeTour && resultat!=null && ReferenceEquals(resultat.Command,o) && resultat.Accepted?
                p.Embargoes.FirstOrDefault(r=>r.Parent==0 && r.Issuer==o.Who && r.Target==o.Other &&
                    r.Issued==o.Turn && r.Until==o.Turn+o.Periods && r.Kind==(Measure)o.Rate &&
                    r.Mask==o.Amount && r.Product==o.Resource && r.Effective(p.Turn)):null;
            if(mesure!=null)OuvrirMesure139d(p,mesure.Id);
            return false;
        }
        Order invitation139d;
        // Un refus concernant les contacts ou les mesures d’un tiers reste privé.
        int[] Candidats139d(Panel p,Rule r)=>p.Links
            .Where(l=>p.CanInvite(r,l.Empire) && LiveContact(p,l.Empire)).Select(l=>l.Empire).ToArray();
        bool PreparerInvitation139d(Panel p,Rule r){
            var candidats=Candidats139d(p,r);
            if(candidats.Length==0){
                SingleLine(new Rect(42,374,812,41),r.Parent!=0?Invite139d.Auteur:Invite139d.Aucun,regular,Quiet,15);
                return false;
            }
            Stepper(42,380,162,candidats.Length,ref invited);
            int autre=candidats[invited];
            TwinName(autre,219,368,343,Invite139d.Invite);
            if(!Command(575,375,279,38,Invite139d.Preparer))return false;
            if(!DecisionAllowed(p) || viaDiplomacy && !RequestVisit(p,autre))return true;
            ChangeSheet();sideId=r.Id;sideParty=autre;
            invitation139d=new Order{Action=Act.AskBoycott,Id=r.Id,Other=autre,Third=r.Target,
                Generation=p.Generation,Turn=p.Turn,Who=p.Who,Revision=p.Revision};
            GUI.FocusControl(null);return true;
        }

        void Invitation139d(Panel p){
            var o=invitation139d;
            if(o==null || o.Id!=sideId || o.Other!=sideParty || p.Who!=o.Who || p.Generation!=o.Generation ||
                viaDiplomacy && visit.Target!=sideParty || !LiveContact(p,sideParty) || !LiveContact(p,o.Third)){
                Choose(p,3);return;
            }
            bilateral=sideParty;
            if(BackAt108(45,127,NameOf(o.Third))){
                if(!viaDiplomacy || RequestVisit(p,o.Third)){
                    OuvrirMesure139d(p,o.Id);
                    if(page>=0)invited=Math.Max(0,Array.IndexOf(Candidats139d(p,p.Embargoes[page]),o.Other));
                }
                return;
            }
            SingleLine(new Rect(91,124,755,41),L.F("I053",o.Id),roman??medium??regular,White,19);
            PaintedStrip107(17,new Rect(20,174,864,62));
            TwinName(sideParty,45,245,391,Invite139d.Invite);
            TwinName(o.Third,462,245,391,L.F("Target16"),true);
            Rule(300);
            var r=p.Embargoes.FirstOrDefault(x=>x.Id==o.Id && x.Target==o.Third && x.Issuer==o.Who &&
                x.Parent==0 && x.Effective(p.Turn));
            if(r==null || o.Turn!=p.Turn){
                Text(45,324,807,57,L.F("F088"),Quiet,16);return;
            }
            SingleLine(new Rect(45,309,401,36),L.T(Council.RuleLabel(r.Kind)),plain??regular,White,16);
            SingleLine(new Rect(455,309,397,36),Sector(p,r.Mask,r.Product),plain??regular,White,16);
            SingleLine(new Rect(45,349,807,36),L.F("OilRange",r.Issued,r.Until-1),plain??regular,Quiet,15);
            var envoi=r.Partners.FirstOrDefault(i=>i.Who==sideParty);
            int limite=(envoi??new Invitation{Since=p.Turn}).DernierTour136(r.Until);
            if(envoi==null || envoi.Answer==0)
                SingleLine(new Rect(45,390,807,36),String.Format(L.Culture,Invite139d.Delai,limite),plain??regular,Gold,15);
            if(envoi!=null){
                SingleLine(new Rect(45,448,807,41),Invite139d.Envoyee,plain??regular,Gold,16);
                return;
            }
            if(ReferenceEquals(feedbackOrder,o) && p.Revision==o.Revision){
                SingleLine(new Rect(45,448,807,41),L.T("Examen de la proposition…"),regular,Quiet,15);return;
            }
            bool pret=p.Revision==o.Revision && p.CanInvite(r,sideParty);
            if(Command(45,448,324,41,Invite139d.Envoyer,pret) && SubmitOrder(p,o))feedbackOrder=o;
            if(!pret)SingleLine(new Rect(390,448,462,41),L.F("InviteUnavailable104"),regular,Rust,14);
        }

        void Sanctions(Panel p){
            if(viaDiplomacy && !EmbassyVisit.Known(p,visit.Target))return;
            if(ruleMode==3 && !viaDiplomacy && p.Congress && !Rules109.Enabled(Modules109.Trade)){
                AssemblyDesk(p);return;
            }
            if(feedbackOrder?.Action==Act.Impose && AttendreMesure139d(p))return;
            int supplier=viaDiplomacy?visit.Target:selected;
            if(!viaDiplomacy && p.Links.Length>0){
                if(ruleMode==0 && page>=0 && page<p.Links.Length)supplier=p.Links[page].Empire;
                else if(!EmbassyVisit.Known(p,supplier))supplier=p.Links[0].Empire;
            }
            var imports=new TradeImports99(p,supplier);
            var view=new Trade109(p,viaDiplomacy?visit.Target:-1);
            int count=TabHelp96.TradeCount+(view.Invitations.Length>0?1:0);
            if((!p.Congress || viaDiplomacy) && ruleMode==3){ChangeSheet();ruleMode=0;page=0;}
            if(ruleMode==1 && tradeId109>0){
                RevoirPage136(view.Resolve(p,tradeId109,tradeInvitation109));
            }
            bool invitation=ruleMode==1 && view.Invitations.Contains(page);
            if(FinancePage(0,L.T("Nouvelle mesure"),ruleMode==0,tip:Tip16.Card(L.F("OwnBan16"),Aides128.Chiffres(Guide128.Livre(Sujet128.Sanctions)[0].Accroche),L.F("TooltipEffect16"),L.F("OwnKeep16")+"\n"+Invite139d.Suite),commerce:count)){
                ChangeSheet();ruleMode=0;page=Math.Max(0,Array.FindIndex(p.Links,l=>l.Empire==supplier));
            }
            string rules=L.F("Rules",view.Active.Length);
            string hintRules=L.F("NavActive96")+(p.Congress && !viaDiplomacy?"\n"+L.F("TradeRules99"):"");
            if(FinancePage(1,rules,ruleMode==1 && !invitation,tip:Tip16.Card(rules,hintRules),commerce:count)){
                ChangeSheet();ruleMode=1;page=view.Active.Length>0?view.Active[0]:-1;return;
            }
            if(FinancePage(2,L.F("Imports",imports.Rows.Length),ruleMode==2,commerce:count))OpenImports99(supplier);
            if(view.Invitations.Length>0 && FinancePage(3,L.F("Tasks15",view.Invitations.Length),invitation,news:!invitation,
                tip:Tip16.Card(L.T("Rejoindre"),L.F("C071"),L.F("TooltipEffect16"),L.F("OwnKeep16")),commerce:count)){
                ruleMode=1;TurnQuestion(ref page,view.Invitations[0],true);return;
            }
            // A ballot or ruling can still be opened directly from a dispatch.
            if(ruleMode==3){AssemblyDesk(p);return;}
            if(ruleMode==2){ImportDesk(p,supplier,imports);return;}
            if(ruleMode==1 && tradeId109>0 && page<0){ChangedFile109();return;}
            if(ruleMode==1){RulesDesk(p,hintRules,invitation?view.Invitations:view.Active,invitation);return;}
            if(p.Links.Length==0 || p.Goods.Length==0){
                FriseMarchande134(17,53,446,false);
                SingleLine(new Rect(42,178,400,46),L.T("Aucune relation commerciale disponible."),regular,Quiet,15);return;}
            FriseMarchande134(17,53,467,!viaDiplomacy);
            if(viaDiplomacy){
                page=Array.FindIndex(p.Links,l=>l.Empire==visit.Target);
                if(page<0)return;
            }else Stepper(664,184,188,p.Links.Length,ref page,true);
            int target=p.Links[page].Empire;if(!Bilateral(p,target))return;
            if(!viaDiplomacy)selected=target;
            TwinName(target,42,177,247,L.F("Target16"));
            SiteLine115(new Rect(301,181,164,39),L.F("OwnBan16"),plain??regular,Gold,15,12);
            Rule(229);
            string partner=NameOf(target);
            TradeCaption(4,236,L.F("F012"));
            string[] kinds={L.T("Refuser les achats"),L.T("Suspendre les ventes"),L.T("Bloquer le transit")};
            for(int j=0;j<3;j++){
                string hint=TradePreview.Effect((Measure)j,partner)+"\n"+L.F("OwnKeep16");
                if(j==(int)Measure.Transit && target>=0 && target<p.Routes.Length)hint+="\n"+L.F("RouteCount",p.Routes[target]);
                if(TradeChoice(206+216*j,236,216,kinds[j],measure==j,hint))measure=j;
            }
            TradeCaption(18,280,L.F("X048"));
            string[] sectors={L.T("Tout"),L.T("Luxe"),L.T("Stratégique"),L.T("Un produit")};
            for(int j=0;j<4;j++){
                string hint=j==3?L.F("C065"):Sector(p,j==0?3:j,-1);
                if(TradeChoice(206+162*j,280,162,sectors[j],section==j,hint))section=j;
            }
            TradeCaption(17,325,L.F("C062"));
            restrictionLength=FieldText(206,327,68,restrictionLength,2);
            Help(new Rect(42,325,233,37),Aides128.Duree());
            Cue(287,334,Aides128.Duree());
            if(section==3){
                Stepper(542,328,150,p.Goods.Length,ref material);
                SingleLine(new Rect(704,325,150,37),TradeProduct99(p.Goods[material]),plain??regular,Gold,15);
            }
            var preview=new TradePreview(p,target,(Measure)measure,section,material,restrictionLength);
            bool valid=preview.Command!=null;
            string dates=valid?L.F("OilRange",p.Turn,preview.LastTurn.Value):L.F("A091");
            SingleLine(new Rect(320,325,section==3?215:534,37),dates,plain??regular,valid?White:Rust,14);
            Rule(373);
            string effect=TradePreview.Effect((Measure)measure,partner);
            string scope=section==3?TradeProduct99(p.Goods[material]):Sector(p,section==0?3:section,-1);
            SingleLine(new Rect(42,374,812,26),effect,plain??regular,White,16);
            string keep=L.F("OwnKeep16")+(section==3?"    "+L.F("C065"):"");
            var conflit40=valid?Recoupement40(p,target,(Measure)measure,preview.Command.Amount,preview.Command.Resource):null;
            string motif40=conflit40==null?"":Mesure40(p,conflit40);
            SingleLine(new Rect(42,400,812,24),conflit40==null?keep:motif40,regular,conflit40==null?Quiet:Rust,14);
            if(valid)SingleLine(new Rect(42,424,812,25),conflit40!=null && conflit40.Parent!=0?
                Invite139d.Auteur:conflit40!=null?L.F("NavActive96"):Invite139d.Suite,plain??regular,Gold,14);
            if(preview.PossibleRoutes.HasValue){
                int routes=preview.PossibleRoutes.Value;
                SingleLine(new Rect(42,453,444,40),L.F("OwnEstimate16",routes),plain??regular,Gold,14);
                Help(new Rect(42,453,444,40),L.F("RouteCount",routes));
                Cue(493,464,L.F("RouteCount",routes));
            }else SingleLine(new Rect(42,453,471,40),scope,plain??regular,Gold,15);
            if(conflit40!=null){
                bool accueil=conflit40.Parent==0 && p.Links.Any(l=>p.CanInvite(conflit40,l.Empire));
                if(Command(530,453,324,40,accueil?Invite139d.Choisir:L.T("Ouvrir le dossier"))){
                    OuvrirMesure139d(p,conflit40.Id);return;
                }
            }else if(Command(530,453,324,40,L.T("Appliquer la mesure"),valid) && SubmitOrder(p,preview.Command)){
                feedbackOrder=preview.Command;return;
            }
            Help(new Rect(530,453,324,40),conflit40!=null?Tip16.Card(motif40,L.F("NavActive96"),L.F("TooltipEffect16"),keep):valid?Tip16.Card(L.F("OwnBan16"),Tip16.Strong(partner),L.F("TooltipEffect16"),effect+"\n"+keep,L.F("TooltipTerms16"),scope+"\n"+Tip16.Strong(dates)):L.F("C067"));
        }
        void TradeCaption(int icon,int y,string text){
            Icon(icon,new Rect(42,y+7,23,23),Gold);
            SingleLine(new Rect(76,y,124,37),text,plain??regular,Quiet,14);
        }
        bool TradeChoice(int x,int y,int width,string label,bool active,string hint){
            var area=new Rect(x,y,width,37);
            bool hit=Tap(area,label);
            if(Event.current.type!=EventType.Repaint)return hit;
            bool hover=area.Contains(Event.current.mousePosition);
            if(x>206)Tile(new Rect(x,y+11,1,15),new Color32(200,215,230,65),0);
            if(hover)Tile(area,new Color32(128,157,184,30),2);
            if(active)Tile(new Rect(x+10,y+34,width-20,2),Gold,0,thread);
            Legend(new Rect(x+6,y,width-12,35),label,plain??regular,active?Gold:White,14,.32f,TextAnchor.MiddleCenter,11.5f);
            if(hover)Help(area,hint);
            return hit;
        }
        void RulesDesk(Panel p,string hint,int[] indices,bool invitation){
            if(indices.Length==0){PaintedStrip107(17,new Rect(20,174,864,78));EmptyCommerce(4,L.F("C068"),hint);return;}
            int first=Math.Max(0,Array.IndexOf(indices,page)),cursor=first;
            Stepper(671,186,182,indices.Length,ref cursor);
            if(cursor!=first){TurnQuestion(ref page,indices[cursor],true);return;}
            page=indices[cursor];
            var r=p.Embargoes[page];
            tradeId109=r.Id;tradeInvitation109=invitation;
            if(!Bilateral(p,r.Issuer==p.Who?r.Target:r.Issuer))return;
            string action=L.T(Council.RuleLabel(r.Kind));
            SingleLine(new Rect(42,179,446,42),action,roman??medium??regular,White,19);
            SingleLine(new Rect(496,179,indices.Length>1?165:357,42),L.F(invitation?"I060":"I053",r.Id),regular,invitation?Gold:Quiet,14);
            Rule(222);
            PaintedStrip107(17,new Rect(20,223,842,45),362);
            People(42,225,552,43,Mark(r.Issuer)+"    →    "+Mark(r.Target),Gold,16,true);
            var scope=new Rect(42,269,488,39);
            SingleLine(scope,Sector(p,r.Mask,r.Product),plain??regular,White,15);
            string effect=L.F("C064")+(r.Product>=0?"\n"+L.F("C065"):"");
            var regle=Aides128.Mesure(L.F("OilRange",r.Issued,r.Until-1),effect);
            Help(scope,regle);
            Cue(535,279,regle);
            SingleLine(new Rect(575,269,279,39),L.F("OilRange",r.Issued,r.Until-1),plain??regular,Quiet,14);
            Rule(313);
            if(r.Issuer!=p.Who){
                var demande=r.Partners.FirstOrDefault(v=>v.Who==p.Who && v.Answer==0);
                if(demande!=null && p.Turn<=demande.DernierTour136(r.Until)){
                    string reponse=L.F("VLast",demande.DernierTour136(r.Until));
                    var conflit40=Recoupement40(p,r.Target,r.Kind,r.Mask,r.Product);
                    Text(42,318,810,58,L.F("C071"),Quiet,15);
                    SingleLine(new Rect(42,377,810,32),reponse,plain??regular,Gold,15);
                    if(conflit40!=null){
                        string motif40=Mesure40(p,conflit40);
                        SingleLine(new Rect(42,410,810,32),motif40,plain??regular,Rust,14);
                        Help(new Rect(42,444,324,41),Tip16.Card(motif40,L.F("NavActive96")+"\n"+Tip16.Strong(reponse)));
                    }
                    if(conflit40==null)Help(new Rect(42,444,324,41),Tip16.Card(L.T("Rejoindre"),Tip16.Strong(reponse),L.F("TooltipEffect16"),L.F("C071")+"\n"+L.F("H145",r.Until-1)));
                    if(Command(42,444,324,41,L.T("Rejoindre"),conflit40==null))SubmitOrder(p,new Order{Action=Act.JoinBoycott,Id=r.Id,Other=r.Issuer,Third=r.Target});
                    Help(new Rect(381,444,255,41),Tip16.Card(L.T("Refuser"),Tip16.Strong(reponse)));
                    if(Command(381,444,255,41,L.T("Refuser")))SubmitOrder(p,new Order{Action=Act.DeclineBoycott,Id=r.Id,Other=r.Issuer,Third=r.Target});
                }else Text(42,339,812,77,L.T("Les importations déjà payées et les voies qui évitent le territoire fermé restent disponibles selon les règles de commerce du jeu."),Quiet,15);
                return;
            }
            Text(42,316,812,49,L.F("Partners",r.Partners.Count(v=>v.Answer==1),r.Partners.Count)+
                (r.Kind==Measure.Boycott? "    "+L.F("Loss",r.GivenUp,r.Lost):""),Quiet);
            if(PreparerInvitation139d(p,r))return;
            if(Command(42,448,326,41,L.T("Lever la mesure")))SubmitOrder(p,new Order{Action=Act.Rescind,Id=r.Id});
            if(r.Kind==Measure.Boycott && Command(384,448,363,41,L.T("Examiner les achats existants")))OpenImports99(r.Target);
        }
        void OpenImports99(int supplier){
            ChangeSheet();ruleMode=2;page=accessPage=0;
            if(!viaDiplomacy)selected=supplier;
        }
    }
}
