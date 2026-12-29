using System;
using UnityEngine;
using static Concert.LibelleGarantie31;

namespace Concert {
    public sealed partial class Plugin {
        static string Place139i=>Choix(
            "Rejoindre le Fonds","Join the Fund","Fonds beitreten","Unirse al Fondo",
            "Aderisci al Fondo","Entrar no Fundo","Dołącz do Funduszu","Вступить в Фонд",
            "Fona katıl","기금 가입","加入基金","加入基金");
        static string Relance139i=>Choix(
            "Le Fonds vous attribue une part de 10 sans versement. Vous ne pouvez pas retirer ces 10.",
            "The Fund grants you a share of 10 at no cost. You cannot withdraw those 10.",
            "Der Fonds gewährt Euch einen kostenlosen Anteil von 10. Diese 10 könnt Ihr nicht abheben.",
            "El Fondo te concede una parte de 10 sin coste. No puedes retirar esos 10.",
            "Il Fondo ti assegna una quota di 10 senza spese. Non puoi ritirare questi 10.",
            "O Fundo concede uma cota de 10 sem custo. Esses 10 não podem ser sacados.",
            "Fundusz przyznaje ci bezpłatny udział w wysokości 10. Tych 10 nie można wypłacić.",
            "Фонд бесплатно выделяет вам долю в размере 10. Снять эти 10 нельзя.",
            "Fon sana ücretsiz 10 pay verir. Bu 10 payı çekemezsin.",
            "기금이 납입 없이 지분 10을 제공합니다. 이 10은 인출할 수 없습니다.",
            "基金免费授予您价值10的份额。这10无法提取。",
            "基金免費授予您價值10的份額。這10無法提取。");
        static string AuraCongres130=>Choix(
            "Votre aura au Congrès","Your Congress sway","Eure Aura im Kongress","Tu influencia en el Congreso",
            "La tua influenza al Congresso","Sua influência no Congresso","Twoje wpływy w Kongresie","Ваше влияние в Конгрессе",
            "Kongredeki nüfuzunuz","나의 의회 영향력","您的大会影响力","您的大會影響力");
        static string Estimation130(FundDisplay108 view){
            if(!view.Weight.HasValue)return L.F("FundIdle101");
            string format=Choix(
                "{0} dont {1} du Fonds","{0} including {1} from the Fund","{0}, davon {1} vom Fonds",
                "{0} con {1} del Fondo","{0} di cui {1} dal Fondo","{0} com {1} do Fundo",
                "{0}, w tym {1} z Funduszu","{0}, из них {1} от Фонда","{0} toplam, {1} fondan",
                "총 {0} 중 기금 효과 {1}","共{0}，含基金加成{1}","共{0}，含基金加成{1}");
            return String.Format(L.Culture,format,view.Weight.Value.ToString("N0",L.Culture),view.Bonus.Value.ToString("N0",L.Culture));
        }
        static string ApresVersement130=>Choix(
            "Estimation après versement","Estimate after payment","Schätzung nach Einzahlung",
            "Estimación tras aportar","Stima dopo il versamento","Estimativa após o depósito",
            "Szacunek po wpłacie","Оценка после взноса","Ödeme sonrası tahmin","납부 후 예상치","缴款后估算","繳款後估算");
        // La colonne de droite reste celle du joueur, quelle que soit la part
        // examinée. Les mêmes contrôles et les mêmes ordres servent aux deux formats.
        void FundMembers(Panel p){
            bool grand=GrandeTribune128 && p.Capital>0;
            bool member=p.Quota>0;
            bool edit=!member || !p.FundPaid && !p.FundUnavailable && !p.Leaving && FundRule16.DepositLimit(p)>=FundRule16.MinShare;
            int champ=grand?384:49,largeur=grand?145:member?126:166,y=grand?398:445;
            bool reprise=p.ReprisePossible139i && !p.FundUnavailable;
            if(edit && !reprise)commitment=FieldText(champ,y+2,largeur,commitment,7);
            var order=FundAccess16.Join(p,commitment);
            var view=new FundDisplay108(p,order);
            FundCapital108(p,view);
            if(!grand)Rule(344);
            if(reprise){
                var zone=grand?new Rect(384,261,462,92):new Rect(49,349,795,84);
                Legend(zone,Relance139i,plain??regular,Gold,15,.14f,TextAnchor.MiddleLeft,12);
                int gauche=grand?548:232;
                if(Command(gauche,y,292,37,Place139i,true))
                    SubmitOrder(p,new Order{Action=Act.JoinFund,Amount=0});
                Help(new Rect(gauche,y,292,37),Tip16.Card(Place139i,Relance139i,L.F("TooltipTerms16"),Aides128.Regle("FundEffect101")));
                return;
            }
            if(p.Leaving){
                int gap=p.ExitRoom104;
                string status=gap>0?p.RoomHint104(gap):L.F("B042");
                var motif=grand?new Rect(384,261,462,92):new Rect(49,352,796,67);
                var retrait=grand?new Rect(384,355,462,121):new Rect(49,420,796,88);
                Legend(motif,status,plain??regular,gap>0?Rust:Gold,15,.1f,TextAnchor.MiddleLeft);
                Legend(retrait,p.PartDotee139i && p.ExitValue103==0?Relance139i:p.ExitHint103,plain??regular,Quiet,14,.1f,TextAnchor.MiddleLeft);
                Help(new Rect(motif.x,motif.y,motif.width,retrait.y+retrait.height-motif.y),
                    Tip16.Card(L.F("B037"),(gap>0?status:L.F("B039"))+"\n"+p.ExitHint103,L.F("VLoans"),p.Risk103));
                return;
            }
            string range=L.F("FundRange108",FundRule16.MinShare,order.Limit.ToString("N0",L.Culture));
            string aura=p.AuraPreview(order.Allowed?order.Amount:0);
            string shares="";
            if(p.Exiting>0 && view.Weight.HasValue && p.Sanction103<3){
                int active=p.Capital-p.Exiting;
                if(active>0)shares="\n"+Units(p.Quota)+"/"+Units(active);
                if(order.Allowed)shares+=(active>0?"   →   ":"\n")+Units(p.Quota+order.Amount)+"/"+Units(active+order.Amount);
            }
            string effet=Aides128.Regle("FundEffect101")+(p.Sanction103>0?"\n"+L.F("FundFreeze103"):"");
            string aideAura=view.Weight.HasValue
                ?Tip16.Card(AuraCongres130,Estimation130(view),order.Allowed?ApresVersement130:L.F("FundAura108"),aura+shares+"\n"+effet)
                :Tip16.Card(AuraCongres130,aura,L.F("TooltipTerms16"),effet);
            string terms=Tip16.Card(L.F("FundMembers94"),Aides128.Regle("FundTerms101")+"\n"+L.F("PoolOwn"),
                AuraCongres130,Estimation130(view));
            if(order.Allowed){
                string cash=view.AfterCash.ToString("#,0.###",L.Culture);
                string share=Anneau126.Part(p.Quota+order.Amount,p.Capital+order.Amount,L.Culture);
                string avant=Anneau126.Part(p.Quota,p.Capital,L.Culture);
                string detail=Tip16.Card(L.F("FundAfterCash108"),Tip16.Strong(cash)+"\n"+L.F("A029")+"   "+(p.Raw/1000m).ToString("#,0.###",L.Culture)+"    "+Signed(-order.Amount),
                    L.F("FundAfterPart108"),L.F("Quota",Units(p.Quota+order.Amount))+"    "+Tip16.Gold(share)+"\n"+Aides128.Regle("FundTerms101"));
                detail+="\n"+L.F("FundEquity")+"    "+Units(p.Capital)+"  →  "+Units(p.Capital+order.Amount);
                string delta=view.Gain.HasValue?Signed(view.Gain.Value):
                    !view.Weight.HasValue?L.F("FundIdle101"):p.Sanction103>=3?L.F("B062"):L.F("FundSolo115");
                string projection=view.Weight.HasValue?Tip16.Card(L.F("FundDelta115"),delta+"\n"+L.F("FundDeltaHint115"),
                    AuraCongres130,aura+shares):aideAura;
                string freeze=p.Sanction103>0?L.F("FundFreeze103")+"\n":"";
                Projection128(grand,view,cash,avant+"  →  "+share,delta,detail,
                    view.Weight.HasValue?freeze+projection:projection,aideAura);
                terms=Tip16.Card(L.F(member?"C027":"B041"),freeze+Signed(-order.Amount)+"    "+L.F("FundAfterPart108")+"    "+share,
                    L.F("FundDelta115"),delta+"\n"+Aides128.Regle("FundTerms101"));
            }else{
                // Le motif dispose de plusieurs lignes. Les règles générales
                // restent dans l'aide et n'écrasent pas le motif d'un refus.
                var motif=grand?new Rect(384,edit?258:268,462,edit?51:76):new Rect(49,349,509,edit?54:84);
                Legend(motif,p.PartDotee139i && !edit?Relance139i:order.Reason,plain??regular,edit?Rust:Gold,grand?15:14,.14f,
                    grand?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft);
                Help(motif,Tip16.Card(L.F(member?"C027":"B041"),Tip16.Gold(order.Reason),L.F("TooltipTerms16"),Aides128.Regle("FundTerms101")));
                int x=grand?384:578,top=grand?(edit?310:352):(edit?348:362),w=grand?462:269;
                Caps(new Rect(x,top,w,21),AuraCongres130,Quiet,10.4f,TextAnchor.MiddleCenter,.65f);
                Legend(new Rect(x,top+21,w,32),Estimation130(view),plain??regular,White,16,.22f,TextAnchor.MiddleCenter,11);
                Help(new Rect(x,top,w,53),aideAura);
            }
            if(edit){
                if(!p.FundWait && !p.FundUnavailable && order.Limit>=FundRule16.MinShare && (order.Allowed || order.Reason==L.F("H010"))){
                    var intervalle=grand?new Rect(384,363,462,33):new Rect(49,405,795,33);
                    Legend(intervalle,range,plain??regular,White,14,.15f,TextAnchor.MiddleLeft);
                    Help(intervalle,terms);
                }
                int x=grand?548:member?185:232,w=grand?298:member?173:292;
                if(Command(x,y,w,37,L.F(member?"C027":"B041"),order.Allowed))
                    SubmitOrder(p,new Order{Action=Act.JoinFund,Amount=order.Amount});
                string depot40=!order.Allowed && order.Reason==L.F("H010") && order.Amount>=FundRule16.MinShare && p.Raw<order.Amount*1000L?
                    Tresor40(p,order.Amount,L.F(member?"C027":"B041")):order.Reason;
                if(!order.Allowed && !Tip16.Titled(depot40))
                    depot40=Tip16.Card(L.F(member?"C027":"B041"),Tip16.Gold(depot40),L.F("TooltipTerms16"),Aides128.Regle("FundTerms101"));
                Help(new Rect(x,y,w,37),order.Allowed?terms:depot40);
                Help(new Rect(champ,y+2,largeur,35),order.Allowed?Tip16.Card(L.F("FundAmount94"),Tip16.Strong(range),L.F("TooltipTerms16"),Aides128.Regle("FundTerms101")):depot40);
            }
            if(member)FundMemberActions108(p);
            else{
                string alert=p.Sanction103>0?L.F("FundBlocked103"):order.Allowed && p.FundThreshold>0 && view.AfterCash>=p.FundThreshold?order.Details:"";
                if(!string.IsNullOrEmpty(alert)){
                    var ligne=grand?new Rect(384,438,462,78):new Rect(49,483,795,35);
                    Legend(ligne,alert,plain??regular,Gold,13,.1f,TextAnchor.MiddleLeft);
                    Help(ligne,alert+"\n"+L.F("PoolJoin"));
                }
            }
        }

        void Projection128(bool grand,FundDisplay108 view,string cash,string share,string gain,string moneyTip,string gainTip,string auraTip){
            if(Event.current.type!=EventType.Repaint)return;
            void Fact(int i,string key,string figure,Color ink,string tip){
                int x=grand?380+(i%2)*237:42+i*206,y=grand?257+(i/2)*53:346,w=grand?228:196;
                var rect=new Rect(x,y,w,53);
                FundHighlight(rect);
                Legend(new Rect(x+2,y,w-4,21),key,medium??regular,Quiet,12,.12f,TextAnchor.MiddleLeft,10);
                Legend(new Rect(x+4,y+21,w-8,i==1?23:32),figure,plain??regular,ink,16,.14f,TextAnchor.MiddleLeft,11);
                if(i==1){
                    Tile(new Rect(x+4,y+46,w-10,4),Raised,2);
                    Tile(new Rect(x+4,y+46,(w-10)*(float)view.AfterShare,4),Gold,2);
                    Tile(new Rect(x+3+(w-10)*(float)view.BeforeShare,y+43,2,10),White,1);
                }
                Help(rect,tip);
            }
            Fact(0,L.F("FundAfterCash108"),cash,White,moneyTip);
            Fact(1,L.F("FundAfterPart108"),share,Gold,moneyTip);
            Fact(2,AuraCongres130,Estimation130(view),White,auraTip);
            Fact(3,L.F("FundDelta115"),gain,view.Gain>0?Gold:Quiet,gainTip);
        }
    }
}
