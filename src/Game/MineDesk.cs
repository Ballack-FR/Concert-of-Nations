using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Concert {
    static class MotifMine139 {
        internal static string Solde=>LibelleGarantie31.Choix(
            "Trésor insuffisant après déduction des engagements.","Insufficient treasury after commitments.","Nach Abzug der Verpflichtungen fehlt Geld.","No queda dinero suficiente tras los compromisos.","Fondi insufficienti al netto degli impegni.","Saldo insuficiente após os compromissos.","Po odjęciu zobowiązań brakuje środków.","После вычета обязательств средств не хватает.","Taahhütlerden sonra bakiye yetersiz.","약정 금액을 제외하면 자금이 부족합니다.","扣除已承诺的款项后余额不足。","扣除已承諾的款項後餘額不足。");
        internal static string Budget(long brut,long engagements,long cout){
            long manque=cout+engagements-brut/1000L+(brut<0 && brut%1000L!=0?1:0);
            if(manque<=0)return Solde;
            return String.Format(L.Culture,LibelleGarantie31.Choix(
                "Il manque {0} après déduction des engagements.","You need {0} more after commitments.","Nach Abzug der Verpflichtungen fehlen {0}.","Faltan {0} tras descontar los compromisos.","Mancano {0} al netto degli impegni.","Faltam {0} após os compromissos.","Po odjęciu zobowiązań brakuje {0}.","После вычета обязательств не хватает {0}.","Taahhütler düşüldüğünde {0} eksik.","약정 금액을 제외하면 {0} 부족합니다.","扣除已承诺的款项后还差{0}。","扣除已承諾的款項後還差{0}。"),manque.ToString("N0",L.Culture));
        }

        internal static string Texte(BlocageMine139 motif){
            switch(motif){
                case BlocageMine139.Aucun:return "";
                case BlocageMine139.Releve:return LibelleGarantie31.Choix(
                    "Le contrôle du gisement reste à confirmer.","Control of the deposit is unconfirmed.","Die Kontrolle der Lagerstätte ist ungeklärt.","Falta confirmar quién controla el yacimiento.","Il controllo del giacimento è da confermare.","O controle da jazida ainda é incerto.","Nie ustalono, kto kontroluje złoże.","Неясно, кто контролирует месторождение.","Yatağın kimde olduğu doğrulanmadı.","매장지의 통제권이 확인되지 않았습니다.","尚未确认矿藏的控制权。","尚未確認礦藏的控制權。");
                case BlocageMine139.Site:return L.F("TermsChanged16");
                case BlocageMine139.Relations:return LibelleGarantie31.Choix(
                    "Les relations entre les deux empires empêchent l’accord.","Relations between the empires prevent an agreement.","Die Beziehungen der Reiche verhindern ein Abkommen.","Las relaciones entre los imperios impiden el acuerdo.","I rapporti tra gli imperi impediscono l’accordo.","As relações entre os impérios impedem o acordo.","Stosunki między imperiami uniemożliwiają umowę.","Отношения между империями мешают заключить договор.","İmparatorluklar arasındaki ilişkiler anlaşmayı engelliyor.","두 제국의 관계로 인해 협정을 맺을 수 없습니다.","两国关系不允许签署协议。","兩國關係不允許簽署協議。");
                case BlocageMine139.Licence:return LibelleGarantie31.Choix(
                    "Le transfert prévu est impossible.","The agreed transfer is unavailable.","Die geplante Übertragung ist nicht möglich.","No se puede efectuar la transferencia prevista.","Il trasferimento previsto è impossibile.","A transferência prevista é inviável.","Uzgodnione przekazanie nie jest możliwe.","Согласованная передача невозможна.","Planlanan devir mümkün değil.","예정된 이전이 불가능합니다.","无法进行约定的转让。","無法進行約定的轉讓。");
                case BlocageMine139.Fonds:return Solde;
                case BlocageMine139.Indisponible:return LibelleGarantie31.Choix(
                    "La signature est momentanément impossible.","Signing is temporarily unavailable.","Die Unterzeichnung ist derzeit nicht möglich.","No se puede firmar en este momento.","Al momento non è possibile firmare.","Não é possível assinar no momento.","Obecnie nie można podpisać umowy.","Сейчас нельзя подписать соглашение.","Şu anda imza atılamıyor.","지금은 협정에 서명할 수 없습니다.","暂时无法签署协议。","暫時無法簽署協議。");
                case BlocageMine139.Paiement:return LibelleGarantie31.Choix(
                    "Paiement non confirmé. Consultez les reçus.","Payment unconfirmed. Check receipts.","Zahlung unbestätigt. Belege prüfen.","Pago sin confirmar. Consulta los recibos.","Pagamento non confermato. Consulta le ricevute.","Pagamento não confirmado. Confira os recibos.","Płatność niepotwierdzona. Sprawdź pokwitowania.","Платёж не подтверждён. Проверьте квитанции.","Ödeme doğrulanmadı. Makbuzları kontrol et.","결제가 확인되지 않았습니다. 영수증을 확인하세요.","付款未确认。请查看收据。","付款未確認。請查看收據。");
                case BlocageMine139.Chantier:return LibelleGarantie31.Choix(
                    "Les travaux ne peuvent pas démarrer sur ce gisement.","Work cannot start on this deposit.","Der Bau an dieser Lagerstätte ist nicht möglich.","No se pueden iniciar obras en este yacimiento.","Impossibile avviare i lavori sul giacimento.","Não é possível iniciar obras nesta jazida.","Nie można rozpocząć prac na tym złożu.","Начать работы на месторождении нельзя.","Bu yatakta inşaata başlanamıyor.","이 매장지에서는 공사를 시작할 수 없습니다.","无法在此矿藏开工。","無法在此礦藏開工。");
                default:return L.F("F088");
            }
        }
        internal static string Retour(Order o,Panel p){
            if(o==null || o.Action!=Act.AcceptMine && o.Action!=Act.CounterMine && o.Action!=Act.DeclineMine && o.Action!=Act.BuildMine)return null;
            var a=Array.Find(p.Leases,x=>x.Id==o.Id && x.Party(p.Who)==o.Other);
            var raison=o.Blocage139;
            if(raison==BlocageMine139.Aucun && a!=null && o.Action==Act.AcceptMine)raison=a.Blocage139;
            if(raison==BlocageMine139.Aucun || raison==BlocageMine139.Site && (a==null || a.Status!=Phase.Waiting))raison=BlocageMine139.Perime;
            return L.F("H020",o.Id)+"    "+Texte(raison);
        }
    }

    public sealed partial class Plugin {
        int mineMode,mineShare=75;
        string mineFee="5",mineLength="12";
        readonly Dictionary<string,string> productNames=new Dictionary<string,string>();
        string productLocale;
        string Product(string name){
            if(productLocale!=L.Code){productNames.Clear();productLocale=L.Code;}
            if(String.IsNullOrEmpty(name))return L.T("Gisement");
            string result;
            if(productNames.TryGetValue(name,out result))return result;
            result=L.ResourceFallback(name);
            if(result!=null)return productNames[name]=result;
            try{
                var helper=HarmonyLib.AccessTools.Field(typeof(Amplitude.Mercury.Utils),"TextUtils")?.GetValue(null) as Amplitude.Mercury.UI.Helpers.TextUtils;
                result=helper?.Localize("%"+name+"Title",false);
            }catch{}
            return productNames[name]=MineView108.ProductTitle(name,result);
        }
        void Stepper(int x,int y,int width,int total,ref int cursor,bool record=false){
            cursor=Mathf.Clamp(cursor,0,Math.Max(0,total-1));if(total<=1)return;
            if(Button(x,y,38,31,"‹",false,cursor>0))TurnQuestion(ref cursor,cursor-1,record);
            Text(x+38,y,width-76,31,(total==0?0:cursor+1)+" / "+total,Quiet,14,true,TextAnchor.MiddleCenter);
            if(Button(x+width-38,y,38,31,"›",false,cursor+1<total))TurnQuestion(ref cursor,cursor+1,record);
        }
        void CallMine(Panel p,Lease a,Act action,int n=0,int share=0,int price=-1){
            SubmitOrder(p,new Order{Other=a.Operator==p.Who?a.Host:a.Operator,Id=a.Id,Action=action,Share=share,Amount=n,Price=price<0?a.Price:price});
        }
        int mineFirst;
        bool archives34;
        DepositChoice mineChoice;
        void MineList(int mode,bool keepPosition=false){
            ChangeSheet();GUI.FocusControl(null);
            if(!keepPosition)mineFirst=0;
            if(mode==2 || mode==Air31.Taches)audienceHost115=-1;
            if(!keepPosition)archives34=false;
            mineChoice=null;mineMode=mode;page=0;message="";
        }
        void OfferMoney(int x,int width,string label,int amount,string tip){
            var box=new Rect(x,272,width,59);
            if(box.Contains(Event.current.mousePosition))Tile(box,new Color32(109,138,169,74),4);
            SingleLine(new Rect(x+8,273,width-16,25),label,regular,Quiet,14);
            Icon(2,new Rect(x+8,303,19,19),Gold);
            SingleLine(new Rect(x+36,297,width-42,31),Signed(amount),plain??regular,amount<0?Gold:White,17);
            Help(box,Tip16.Card(label,Tip16.Strong(Signed(amount)),L.F("TooltipTerms16"),tip));
        }
        string MineOfferLabel108(Panel p,Lease a){
            if(a.Countered && a.Respondent==p.Who)return L.F("A054")+"   "+L.F("H020",a.Id);
            return MineView108.Offer(a,p.Who,id=>Person(p,id));
        }
        void MineOfferHeader107(Panel p,int resource,string product,int operatorId,int host,int tile,int quantity,string subtitle,string tip){
            if(Event.current.type!=EventType.Repaint)return;
            PaintedStrip107(ContractPicture105.Mine(resource,product),new Rect(20,174,864,96),64);
            TwinName(operatorId,38,174,192,L.F("OilOperator"));
            TwinName(host,38,222,192,L.F("OilHost"));
            string title=Product(product)+"    "+L.F("MineYield108",Units(quantity));
            string place=Place108(p,host,tile);
            SiteLine115(new Rect(245,176,295,31),title,roman??medium??regular,Gold,18,14);
            SiteLine115(new Rect(245,208,295,28),place,plain??regular,White,14,12);
            SiteLine115(new Rect(245,236,295,28),subtitle,plain??regular,White,14,12);
            Help(new Rect(245,176,295,88),title+"\n"+place+"\n"+subtitle+"\n"+tip);
            Rule(269,20,864);
        }
        bool OfferReading(Panel p,Lease a){
            var q=new MineOffer16(a,p.Who);
            string owners=MineParties(a);
            string terms=MineOffer16.Conditions(a);
            MineOfferHeader107(p,a.Resource,a.Product,a.Operator,a.Host,a.Tile,a.Quantity,MineOfferLabel108(p,a),
                L.F("H020",a.Id)+"\n"+terms);
            if(a.Reopened){
                SingleLine(new Rect(50,273,242,25),L.F("MineBuild16"),regular,Quiet,14);
                SingleLine(new Rect(50,297,242,31),L.F("MineBuilt108"),plain??regular,White,16);
                Help(new Rect(42,272,258,59),owners+"\n"+L.F("OilCarry"));
            }else OfferMoney(42,258,L.F("MineBuild16"),q.Capital,L.F("VAtOnce")+"\n"+owners+"\n"+L.F("D038"));
            string total=L.F("VAidTotal")+"    "+Signed(q.Limit)+"    ("+L.F("RelRates",a.Duration)+")";
            OfferMoney(307,308,L.F("MineFee16"),q.Royalty,L.F("D022")+"\n"+L.F("VExpected")+"\n"+total+
                (a.Price>0?"\n"+TransferTip(a):""));
            var quota=new Rect(622,272,228,59);
            if(quota.Contains(Event.current.mousePosition))Tile(quota,new Color32(109,138,169,74),4);
            SingleLine(new Rect(630,273,212,25),L.F("VQuota"),regular,Quiet,14);
            SingleLine(new Rect(630,297,212,31),q.Share+" %",plain??regular,White,17);
            Help(quota,Tip16.Card(L.F("VQuota"),Tip16.Strong(Product(a.Product)+" × "+Units(q.Units)),L.F("VExpected"),terms));
            string date=a.Respondent==p.Who?L.F("VLast",a.Opened+2):L.F("H145",a.Opened+2);
            SingleLine(new Rect(42,334,544,35),L.F("RelRates",a.Duration)+"    "+date,plain??regular,Gold,14);
            return LocateLease(p,a,603,333,246);
        }
        string MineParties(Lease a)=>L.F("LeaseParties",NameOf(a.Operator),NameOf(a.Host));
        const int DepositRows108=5, DepositStep108=66;
        void MineRows(Panel p,int[] choices,DispatchItem[] work){
            int visible=BatchRows117(p,choices);
            mineFirst=ScrollRows(mineFirst,choices.Length,visible,new Rect(20,176,864,visible*DepositStep108));
            for(int i=0;i<visible && i+mineFirst<choices.Length;i++){
                int k=choices[i+mineFirst],y=178+i*DepositStep108;
                var site=mineMode==0?p.Sites[k]:null;
                var lease=mineMode==1?p.Leases[k]:null;
                int partner=site!=null?site.Host:lease.Party(p.Who);
                int host=site!=null?site.Host:lease.Host;
                int tile=site!=null?site.Tile:lease.Tile;
                var row=new Rect(20,y,848,62);
                bool hover=row.Contains(Event.current.mousePosition);
                if(BatchRow117(row,k,"deposit#"+mineMode+"#"+partner+"#"+tile+"#"+(site!=null?site.Pool:lease.Id))){
                    ChangeSheet();GUI.FocusControl(null);
                    page=k;mineChoice=new DepositChoice(p,mineMode,k);
                    return;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                int picture=site!=null?ContractPicture105.Mine(site.Resource,site.Product):ContractPicture105.Mine(lease);
                PaintedStrip107(picture,row,56,true);
                if(hover)Tile(row,new Color32(109,138,169,74),4);
                if(i>0)Rule(y-2,20,848);
                TwinName(partner,37,y+7,177,L.F(partner==host?"OilHost":"OilOperator"),false,32);
                string resource=Product(site!=null?site.Product:lease.Product);
                string place=Place108(p,host,tile);
                string rate=L.F("MineYield108",Units(site!=null?site.Quantity:lease.Quantity));
                SiteLine115(new Rect(228,y+3,210,28),resource+"   ·   "+rate,plain??regular,Gold,15,12);
                SiteLine115(new Rect(228,y+31,210,25),place,regular,White,13,11.5f);
                if(site!=null){
                    if(!site.Built){
                        Icon(2,new Rect(451,y+9,19,19),Gold);
                        SingleLine(new Rect(480,y+3,158,29),Units(site.Cost),plain??regular,White,15);
                    }
                    SingleLine(new Rect(451,y+(site.Built?0:31),189,site.Built?62:25),
                        L.F(site.Built?"MineBuilt108":"MinePlan108"),plain??regular,White,14);
                    if(hover && String.IsNullOrEmpty(helpText))Help(row,Tip16.Card(resource,L.F("MineTo108",Person(p,site.Host))+"\n"+place,L.F("TooltipCost16"),
                        site.Built?L.F("OilCarry"):L.F("Building",Tip16.Strong(Units(site.Cost)),site.Quantity)));
                }else{
                    var due=work.FirstOrDefault(q=>!q.IsAirport && q.Id==lease.Id);
                    string state=due!=null && due.Mode==TradeWork.Build?L.F("Build15"):
                        lease.Status==Phase.Waiting?MineOfferLabel108(p,lease):lease.Built?MineClock(lease,p.Turn):
                        lease.Active?L.F("MinePlan108"):L.T("Clôturée");
                    string date=due!=null?ConcessionTabs.Due(p,due):
                        lease.Status==Phase.Waiting?L.F("H145",lease.Opened+2):
                        lease.Start>=0 && (lease.Active || lease.Status==Phase.Expired && lease.Through<p.Turn)?
                            L.F("H145",lease.Through):"";
                    if(due!=null)Alert(451,y+30,"!",7);
                    int left=due!=null?466:451;
                    SiteLine115(new Rect(left,y+(date==""?0:3),661-left,date==""?62:28),state,plain??regular,due!=null?Gold:White,14,11.5f);
                    if(date!="")SingleLine(new Rect(left,y+31,661-left,25),date,regular,White,13);
                    if(hover && String.IsNullOrEmpty(helpText))Help(row,lease.Reason==Council.MineTrade?L.F("MineTrade16"):
                        lease.Active?Contenu36.Mine(Person(p,lease.Operator),Person(p,lease.Host),lease.Cost,lease.Fee,lease.Quantity,lease.Duration,lease.Share):
                        state+"\n"+MineOffer16.Conditions(lease));
                    if(!lease.Active)Tile(row,new Color32(19,37,59,(byte)(hover?32:99)),0);
                }
                BatchCheck117(k,y);
                Tile(new Rect(829,y+17,28,28),new Color32(14,32,55,195),14);
                Legend(new Rect(831,y,24,62),"›",plain??regular,hover?White:Gold,22,0);
            }
        }
        // The list and the badge use the same audience and original item indices.
        void WorkRows(Panel p,DispatchItem[] work){
            int visible=BatchRows117(p,work.Where(q=>!q.IsAirport).Select(q=>q.Index).Distinct().ToArray());
            mineFirst=ScrollRows(mineFirst,work.Length,visible,new Rect(20,176,864,visible*DepositStep108));
            for(int j=0;j<visible && j+mineFirst<work.Length;j++){
                var item=work[j+mineFirst];int y=178+DepositStep108*j;
                var row=new Rect(20,y,848,62);
                int k=item.IsAirport?-1:item.Index;
                if(BatchRow117(row,k,"work#"+item.Key+"#"+item.Other)){OpenWork(p,item);return;}
                if(Event.current.type!=EventType.Repaint)continue;
                bool build=item.Mode==TradeWork.Build;
                var a=item.IsAirport?null:p.Leases[item.Index];
                PaintedStrip107(a==null?3:ContractPicture105.Mine(a),row,56,true);
                bool hover=row.Contains(Event.current.mousePosition);
                if(hover)Tile(row,new Color32(109,138,169,74),4);
                if(j>0)Rule(y-2,20,848);
                if(a==null)RegisterName(new Rect(37,y,177,62),item.Other,White);
                else TwinName(item.Other,37,y+7,177,L.F(item.Other==a.Host?"OilHost":"OilOperator"),false,32);
                string name=a==null?ReplyTitle(p,item):Product(a.Product)+"   ·   "+L.F("MineYield108",Units(a.Quantity));
                string place=item.IsProjet29?ProjetTexte29.Note:item.IsEscale122?DestinationEscale122(p,item.Id):item.IsProject?AirProjectLocation(p,p.AirProjects[item.Index]):a!=null?Place108(p,a.Host,a.Tile):
                    Place108(p,p.AccessDeals[item.Index].Host,p.AccessDeals[item.Index].Tile);
                SiteLine115(new Rect(228,y+3,210,28),name,plain??regular,White,15,12);
                SiteLine115(new Rect(228,y+31,210,25),place,regular,White,13,11.5f);
                string task=build?L.F("Build15"):a==null?L.F("H048"):item.Mode==3?MineClock(a,p.Turn):MineOfferLabel108(p,a);
                string due=ConcessionTabs.Due(p,item);
                SingleLine(new Rect(451,y+3,210,29),task,plain??regular,Gold,14);
                SingleLine(new Rect(451,y+31,210,25),due,regular,item.Last==p.Turn?Gold:White,13);
                BatchCheck117(k,y);
                Tile(new Rect(829,y+17,28,28),new Color32(14,32,55,195),14);
                Legend(new Rect(831,y,24,62),"›",plain??regular,hover?White:Gold,22,0);
                if(hover && String.IsNullOrEmpty(helpText)){
                    string details=build?L.F("BuildFee",a.Cost,a.Fee):ReadingHint(p,item);
                    string date=ConcessionTabs.ContractEnd(item)?L.F("H145",item.Last):LastTurn(p,item.Last);
                    Help(row,due.Length==0 || Tip16.Titled(details)?details:date+"\n"+details);
                }
            }
        }
        void Mines(Panel p){
            if(viaDiplomacy && visit.Target<0)return;
            int host=Air31.Page(tab,mineMode)==Air31.Bureau?Peer109:Mines34.Paire(Peer109,audienceHost115);
            var book=new DepositList(p,host);
            var registre=new Mines34(p,book);
            var menu=new ConcessionTabs(p,host,Air31.Page(tab,mineMode)==Air31.Bureau);
            var work=menu.Work;
            bool mines=menu.Mines,air=menu.Airports;
            if(!mines && !air)return;
            int taskMode=air?Air31.Taches:3; if(mineMode==taskMode && work.Length==0)
                MineList(!mines?2:book.Sites.Length>0?0:1);
            int tasks=menu.TasksIndex,tabs=Math.Max(2,menu.Count);
            bool back=mineMode==2?(portSite!=0 || portId!=0 || reading!=null || airPlanning || projectId!=0 || archiveId134!=0):
                mineMode!=3 && (reading!=null || filed!=null || mineChoice!=null);
            back|=batchReview117;
            if(mines){
                if(!back && !viaDiplomacy && host>=0){
                    if(Back108(L.F("Partners15"))){audienceHost115=-1;MineList(mineMode);return;}
                    back=true;
                }
                tabs++;
            }
            if(mines && FinancePage(0,L.F("Sites",book.Sites.Length),mineMode==0,tip:Aides128.Gisement(L.F("Sites",book.Sites.Length)),commerce:tabs,back:back))MineList(0);
            if(mines && FinancePage(1,L.F("MySites",registre.EnCours.Length),mineMode==1 && !archives34,tip:Tip16.Card(L.F("MySites",registre.EnCours.Length),L.F("D022"),L.F("TooltipEffect16"),L.F("MineRisk94")),commerce:tabs,back:back)){MineList(1);return;}
            if(mines && FinancePage(tabs-1,L.F("IssuePast109")+" ("+registre.Archives.Length+")",mineMode==1 && archives34,tip:Tip16.Card(L.F("IssuePast109")+" ("+registre.Archives.Length+")",L.F("OilTerm")+"\n"+L.F("OilClosed")),commerce:tabs,back:back)){MineList(1);archives34=true;return;}
            if(air){
                bool suivi=Anciens126(p,host);
                tabs=3+(work.Length>0?1:0)+(suivi?1:0);
                tasks=3;
                var ports=new AirportList(p,host);
                if(FinancePage(0,L.F("Dockets",Contrat39.Civils(ports)),mineMode==2 && !registreCivil39 && !suivi126 && !historique134,
                    tip:Civil128.Dossiers(Contrat39.Civils(ports)),commerce:tabs,back:back)){MineList(2);return;}
                if(FinancePage(1,Location39+"  ("+ports.Sites.Length+")",mineMode==2 && registreCivil39,
                    tip:Civil128.Location(host<0?null:Person(p,host),Civil128.MotifLocation(p,host,ports.Sites.Length)),commerce:tabs,back:back)){MineList(2);registreCivil39=true;return;}
                if(FinancePage(2,HistoriqueAir134.Titre,historique134,tip:HistoriqueAir134.Aide,commerce:tabs,back:back)){
                    MineList(2);historique134=true;return;
                }
                if(suivi && FinancePage(tabs-1,Civil126.Suivi,suivi126,tip:Civil126.Arret,commerce:tabs,back:back)){
                    MineList(2);suivi126=true;return;
                }
            }
            if(work.Length>0 && FinancePage(tasks,L.F("Tasks15",work.Length),mineMode==taskMode,news:mineMode!=taskMode,
                tip:L.F("NavTasks96"),commerce:tabs,back:back))MineList(taskMode);
            if(batchReview117){BatchReview117(p,book,work);return;}
            if(mineMode==taskMode){WorkRows(p,work);return;}
            if(mineMode==2){PortsDesk(p);return;}
            var choices=mineMode==0?book.Sites:archives34?registre.Archives:registre.EnCours;
            bool pinned=reading!=null || filed!=null;
            int current=MineView108.Selected(p,book,mineMode,page,mineChoice,pinned);
            if(current<0 && (pinned || mineChoice!=null)){
                ReturnMine117(p);return;
            }
            if(choices.Length==0 && current<0){
                PaintedStrip107(mineMode==0?14:13,new Rect(20,174,864,96),64);
                SingleLine(new Rect(42,180,405,43),mineMode==0?L.F("D012"):L.T("Aucune convention à gérer"),roman??medium??regular,Gold,19);
                if(viaDiplomacy)RegisterName(new Rect(42,222,357,39),visit.Target,White);
                if(mineMode==0)Cue(424,192,Tip16.Card(L.F("D012"),L.F("F064"),L.F("TooltipTerms16"),Aides128.Chiffres(Guide128.Livre(Sujet128.Gisements)[0].Details[1])));
                return;
            }
            if(current<0){MineRows(p,choices,work);return;}
            page=current;
            bool child=mineMode==1 && (minePane==1 || revisionForm.Open(p,p.Leases[page].Id));
            if(Back108(child?L.F("H020",p.Leases[page].Id):return117!=null?Destination117(p):archives34?L.F("IssuePast109"):L.F(mineMode==0?"Sites":"MySites",choices.Length))){
                if(child){
                    revisionForm.Cancel();ResetLeaseView();confirmKey="";message="";GUI.FocusControl(null);
                }else ReturnMine117(p);
                return;
            }
            if(mineMode==0){
                var s=p.Sites[page];if(!Bilateral(p,s.Host))return;
                string detail=s.Built?L.F("OilCarry"):L.F("Building",Units(s.Cost),s.Quantity);
                string know=s.HostTech?L.T("Les deux parties maîtrisent l’extraction."):L.T("Vous apportez le savoir-faire qui manque à l’hôte.");
                string state=L.F(s.Built?"MineBuilt108":"MinePlan108");
                string proposal=L.F("MineTo108",Person(p,s.Host));
                MineOfferHeader107(p,s.Resource,s.Product,s.Operator,s.Host,s.Tile,s.Quantity,proposal,state+"\n"+detail+"\n"+know);
                if(s.Built)SingleLine(new Rect(42,272,520,39),L.F("OilHold"),plain??regular,White,14);
                else{
                    Icon(2,new Rect(42,281,20,20),Gold);
                    SingleLine(new Rect(74,272,488,39),L.F("F024")+"    "+Units(s.Cost),plain??regular,White,15);
                }
                Cue(568,282,Tip16.Card(Guide128.Livre(Sujet128.Gisements)[1].Titre,detail,L.F("TooltipTerms16"),know));
                if(LocateSite108(p,s,603,274,246))return;
                Text(42,311,260,28,L.T("Redevance par tour produit"),Gold,14,true);
                Text(320,311,208,28,L.T("Durée en tours"),Gold,14,true);
                Text(556,311,288,28,L.T("Part de l’exploitant"),Gold,14,true);
                mineFee=FieldText(42,339,252,mineFee,6);
                mineLength=FieldText(320,339,209,mineLength,2);
                if(Button(556,339,296,33,L.F("ChangeShare",mineShare)))mineShare=mineShare%100+25;
                int fee,n;
                int.TryParse(mineLength,out n);
                bool saisie=int.TryParse(mineFee,out fee) && fee>=0 && fee<=100000 && n>=2 && n<=60;
                int licence;
                saisie&=OptionLine(378,2*s.Pool+1,s.Transfer,0,s.Cost,out licence);
                long engagements=p.Pledged+p.MinePledged117();
                bool ok=saisie && p.Raw/1000L>=s.Cost+(long)fee+engagements;
                string cost=ok?Terms.Cost(s.Cost,fee,n):saisie?MotifMine139.Budget(p.Raw,engagements,s.Cost+(long)fee):L.F("D023");
                string split=ok?Terms.Production(s.Quantity,n,mineShare):"";
                string terms=ok?cost+"\n"+split+"\n"+L.F("D022"):cost;
                if(!s.Transfer && ok)SingleLine(new Rect(42,377,806,30),split,regular,White,14);
                SingleLine(new Rect(42,408,769,34),cost,regular,ok?Quiet:Rust,14);
                string hint=ok?Contenu36.Mine(Person(p,s.Operator),Person(p,s.Host),s.Cost,fee,s.Quantity,n,mineShare):terms;
                Help(new Rect(42,311,810,61),hint);
                if(!s.Transfer && ok)Help(new Rect(42,377,806,30),hint);
                Cue(826,416,hint);
                Help(new Rect(42,408,769,34),hint);
                int retry=ok?p.MineRetry(s,fee,n,mineShare,licence):p.Turn;
                if(Button(42,451,363,43,L.T("Soumettre la convention"),false,ok && retry<=p.Turn)){
                    SubmitDraft117(p,new Order{Other=s.Host,Id=s.Pool,Amount=fee,Periods=n,Share=mineShare,Price=licence,Action=Act.ProposeMine,Estimate=s.Cost,ExpectedTile=s.Tile,ExpectedResource=s.Resource,ExpectedQuantity=s.Quantity});
                }
                if(retry>p.Turn){
                    string wait=L.F("RetryMine16",retry);
                    Text(429,444,426,55,wait,Gold,13);
                    Help(new Rect(42,451,363,43),wait);
                }else Help(new Rect(42,451,363,43),ok?Tip16.Card(L.T("Soumettre la convention"),s.Built?L.F("OilCarry"):L.F("D025"),L.F("TooltipCost16"),Tip16.Strong(cost),L.F("TooltipEffect16"),L.F("D022")):Tip16.Card(L.T("Soumettre la convention"),Tip16.Gold(terms)));
                return;
            }
            var a=p.Leases[page];
            if(!Bilateral(p,a.Party(p.Who)))return;
            if(a.Built){LeaseCard(p,a);return;}
            bool offer=MineOffer16.Fresh(a);
            if(offer){
                if(OfferReading(p,a))return;
            }else{
                MineOfferHeader107(p,a.Resource,a.Product,a.Operator,a.Host,a.Tile,a.Quantity,
                    a.Active?L.F("MinePlan108"):L.T("Clôturée"),L.F("H020",a.Id));
                if(!a.Active || a.Origin!=0){
                    bool traded=a.Reason==Council.MineTrade || a.Active && a.Origin!=0;
                    string status=traded?L.F("MineTrade16"):a.Status==Phase.Expired && a.Start<0 && a.Reason=="Fin des droits"?L.F("H008"):L.Report(a.Reason);
                    Text(42,278,810,70,status,Quiet,15);
                    return;
                }
                Text(42,272,812,50,MineOffer16.Conditions(a),Quiet);
                SingleLine(new Rect(42,322,530,43),L.F("H145",a.Through),regular,Gold,14);
                if(LocateLease(p,a,588,325,225))return;
                Cue(830,333,TransferTip(a));
            }
            int remaining=a.Start<0?a.Duration:Math.Max(0,a.Start+a.Duration-p.Turn);
            string Forecast(int share)=>Terms.Production(a.Quantity,remaining,share);
            string forecast=Forecast(a.Share);
            var obstacle139=a.Blocage139==BlocageMine139.Site && !offer?BlocageMine139.Chantier:a.Blocage139;
            string motif139=obstacle139==BlocageMine139.Fonds && a.Operator==p.Who?
                MotifMine139.Budget(p.Raw,p.Pledged+p.MinePledged117(a.Id),a.Cost+(long)a.Fee):MotifMine139.Texte(obstacle139);
            bool canReply=offer && !a.TermsChanged && p.Turn<=a.Opened+2;
            bool editing=canReply && a.Respondent==p.Who && !a.Countered && revisionForm.Open(p,a.Id);
            if(offer && !editing && a.Respondent==p.Who && motif139!=""){
                Text(42,373,812,66,motif139,Gold,15);
                Help(new Rect(42,373,812,66),Tip16.Card(L.F("H020",a.Id),motif139,L.F("TooltipEffect16"),forecast));
            }else if(offer && a.TermsChanged){
                Text(42,373,812,66,L.F("TermsChanged16"),Gold,15);
            }else if(offer && !editing){
                SingleLine(new Rect(42,373,812,34),forecast,regular,White,14);
                Help(new Rect(42,373,812,34),Contenu36.Mine(Person(p,a.Operator),Person(p,a.Host),a.Cost,a.Fee,a.Quantity,a.Duration,a.Share));
                if(a.Price>0){
                    SingleLine(new Rect(42,407,812,32),L.F("OilCost",Units(a.Price)),regular,Gold,14);
                    Help(new Rect(42,407,812,32),TransferTip(a));
                }
            }
            if(offer && a.Respondent==p.Who){
                if(editing){
                    var f=revisionForm;
                    Text(42,374,284,35,L.T("Redevance par tour produit"),Quiet,14);
                    f.Amount=FieldText(332,374,133,f.Amount,6);
                    if(Button(482,374,270,33,L.F("OperatorShare",f.Share))){
                        f.Share=f.Share%100+25;confirmKey="";
                    }
                    int fee;
                    bool valid=int.TryParse(f.Amount,out fee) && fee>=0 && fee<=100000 && p.Turn<=a.Opened+2;
                    int price;
                    valid&=OptionLine(410,a.Id*2,a.Transfer,a.Price,a.Cost,out price);
                    Help(new Rect(42,374,710,35),valid?Contenu36.Mine(Person(p,a.Operator),Person(p,a.Host),a.Cost,fee,a.Quantity,a.Duration,f.Share):L.F("D023"));
                    if(!a.Transfer && a.Price==0)Text(42,410,810,34,valid?Forecast(f.Share):L.T("Saisissez des montants et une durée valides."),valid?Gold:Rust,13);
                    else Cue(768,380,Forecast(f.Share));
                    bool change=Commerce136.Modifie(a,fee,f.Share,price);
                    if(valid && !change){
                        SiteLine115(new Rect(307,450,546,34),Commerce136.Modifier,plain??regular,Gold,14,12);
                        Help(new Rect(42,450,250,34),Commerce136.Modifier);
                    }
                    if(Command(42,450,250,34,L.T("Contre-offre"),valid && change))
                        CallMine(p,a,Act.CounterMine,fee,f.Share,price);
                    return;
                }
                bool funds=a.Operator!=p.Who || p.Raw/1000L>=a.Cost+(long)a.Fee+p.Pledged+p.MinePledged117(a.Id);
                if(!funds || motif139!="")Help(new Rect(42,450,178,34),motif139!=""?motif139:MotifMine139.Budget(p.Raw,p.Pledged+p.MinePledged117(a.Id),a.Cost+(long)a.Fee));
                if(Button(42,450,178,34,L.T("Accepter"),false,canReply && funds && motif139==""))
                    CallMine(p,a,Act.AcceptMine);
                if(Button(232,450,148,34,L.T("Refuser")))CallMine(p,a,Act.DeclineMine);
                if(!a.Countered && Button(399,450,215,34,L.T("Contre-offre"),false,canReply)){
                    ResetLeaseView();revisionForm.Edit(p,a);confirmKey="";message="";GUI.FocusControl(null);
                }
                return;
            }
            if(!offer)Text(42,366,811,77,motif139!=""?motif139:forecast+"\n"+Terms.Cost(a.Cost,a.Fee,remaining)+"\n"+L.T("L’hôte garde l’ouvrage. Le premier tour de production est facturé dès la mise en service."),Quiet,14);
            if(TradeWork.Construction(p,a)){
                    if(Button(42,449,400,42,L.F("BuildFee",a.Cost,a.Fee),false,motif139=="" && p.Raw/1000L>=a.Cost+(long)a.Fee+p.Pledged+p.MinePledged117()))CallMine(p,a,Act.BuildMine);
            }
            if(a.Status==Phase.Waiting?Command(587,449,266,35,L.T("Retirer l’offre")):
                Confirm(p,"lease-"+a.Id,587,449,266,35,L.T("Résilier la convention")))CallMine(p,a,Act.EndMine);
        }
    }
}
