using UnityEngine;
namespace Concert {
    static partial class Guide128 {
        static Page128 Comptes130(){
            postes130=new[]{
            T128("Les comptes du Fonds","Fund accounts","Fondsbilanz","Cuentas del Fondo","Conti del Fondo","Contas do Fundo","Bilans funduszu","Баланс фонда","Fon hesapları","기금 결산","基金账目","基金帳目"),
            T128("Apports des membres","Member contributions","Mitgliedsbeiträge","Aportaciones","Contributi dei membri","Contribuições","Wpłaty członków","Вклады участников","Üye katkıları","회원 출자액","成员出资","成員出資"),
            T128("Solde des parts clôturées","Retained after exits","Nach Austritten verblieben","Saldo tras las bajas","Residuo dopo le uscite","Saldo após saídas","Pozostałość po odejściach","Остаток после выхода","Ayrılanlardan kalan","탈퇴 후 잔액","退会结余","退會結餘"),
            T128("Intérêts perçus","Interest received","Zinseinnahmen","Intereses cobrados","Interessi ricevuti","Juros recebidos","Otrzymane odsetki","Проценты получены","Alınan faiz","수취 이자","已收利息","已收利息"),
            T128("Pertes cumulées","Cumulative losses","Gesamtverluste","Pérdidas acumuladas","Perdite totali","Perdas acumuladas","Łączne straty","Общие убытки","Toplam kayıp","누적 손실","累计损失","累計損失"),
            T128("Capital encore prêté","Outstanding principal","Offenes Kapital","Capital pendiente","Capitale in prestito","Capital a receber","Pozostały kapitał","Остаток долга","Ödenmemiş anapara","미상환 원금","未还本金","未還本金"),
            T128("En caisse","Cash on hand","Kassenbestand","En caja","In cassa","Em caixa","Środki w kasie","В казне","Kasadaki tutar","보유 현금","现有资金","現有資金"),
            T128("Retraits en attente","Pending withdrawals","Offene Auszahlungen","Retiros pendientes","Prelievi in sospeso","Saques pendentes","Oczekujące wypłaty","К выдаче","Bekleyen çekimler","인출 예정액","待提取金额","待提取金額"),
            T128("Réserve de 20 % du capital actif","Reserve of 20% of active capital","Puffer von 20 % des aktiven Kapitals","Reserva del 20 % del capital activo","Riserva del 20% del capitale attivo","Reserva de 20% do capital ativo","Rezerwa 20% aktywnego kapitału","Резерв в 20 % активного капитала","Aktif sermayenin %20’si yedek akçe","운용 자본의 20%를 예비금으로 확보","储备金为活跃资本的20%","準備金為活躍資本的 20%"),
            T128("Prêts réservés","Earmarked for loans","Für Kredite reserviert","Préstamos reservados","Prestiti riservati","Empréstimos reservados","Na nowe wypłaty","Под выдачу займов","Ayrılan krediler","대출 예정액","贷款预留","貸款預留"),
            T128("Disponible à prêter","Available to lend","Für Kredite verfügbar","Disponible para prestar","Disponibile per prestiti","Disponível para emprestar","Dostępne na pożyczki","Доступно для займов","Krediye hazır","대출 가능액","可供放贷","可供放貸"),
            T128("Dont {0} en défaut, toujours dus.","Includes {0} in default, still owed.","Davon {0} im Ausfall, noch fällig.","Incluye {0} impagados aún exigibles.","Di cui {0} insoluti, ancora dovuti.","Inclui {0} em inadimplência, ainda devidos.","W tym {0} do odzyskania po niewypłacalności.","Из них {0} в дефолте, долг сохраняется.","Bunun {0} kadarı temerrütte ve hâlâ borç.","이 중 채무 불이행액 {0}도 상환 대상입니다.","其中违约本金 {0} 仍须偿还。","其中違約本金 {0} 仍須償還。"),
            T128("Le Fonds garde la part du membre éliminé sans la partager. Le capital radié passe des prêts aux pertes sans nouveau débit.",
                "The Fund keeps the fallen member’s share without distributing it. Written-off principal moves from loans to losses. Cash stays unchanged.",
                "Der Fonds behält den Anteil des ausgeschiedenen Reichs ungeteilt. Abschreibungen werden zu Verlusten. Der Kassenstand bleibt gleich.",
                "El Fondo conserva la cuota del miembro eliminado sin repartirla. El capital incobrable pasa de préstamos a pérdidas sin otro cargo.",
                "Il Fondo trattiene la quota del membro eliminato senza dividerla. Il capitale perso esce dai prestiti senza un altro addebito.",
                "O Fundo mantém a cota do membro eliminado sem distribuí-la. O capital baixado passa de empréstimos a perdas sem novo débito.",
                "Fundusz zatrzymuje udział upadłego członka bez podziału. Spisany kapitał przechodzi z pożyczek do strat bez kolejnej wypłaty.",
                "Доля погибшей империи остаётся в Фонде без раздела. Списанный долг переходит из займов в убытки. Сумма в кассе не меняется.",
                "Fon elenen üyenin payını dağıtmaz. Silinen anapara kredilerden düşülüp zarara yazılır. Kasadan para çıkmaz.",
                "멸망한 회원국의 지분은 분배하지 않고 기금에 남깁니다. 상각한 원금은 대출에서 손실로 옮기며 현금은 줄지 않습니다.",
                "灭亡成员的份额留在基金中，不予分配。核销的本金从贷款转为损失，不再扣款。",
                "滅亡成員的份額留在基金中，不予分配。核銷的本金從貸款轉為損失，不再扣款。")
            };
            return new Page128(postes130[0],L.F("PoolBalance"),postes130[1],postes130[6],
                postes130[5],postes130[11],postes130[9],postes130[10]);
        }
        static string[] postes130;
        internal static string Poste130(int i)=>postes130[i];
    }
    public sealed partial class Plugin {
        void Montant130(int x,int y,int k,long value,bool total=false,bool debit=false){
            var couleur=total?Gold:White;
            if(total)Tile(new Rect(x,y-2,373,1),Brass,0);
            Legend(new Rect(x,y,245,30),Guide128.Poste130(k),total?medium??regular:plain??regular,couleur,14,.2f,TextAnchor.MiddleLeft,11);
            string signe=total || value==0 || k==1 || k==6?"":debit?"− ":"+ ";
            Legend(new Rect(x+247,y,126,30),signe+value.ToString("N0",L.Culture),plain??regular,couleur,total?17:15,.12f,TextAnchor.MiddleRight,10);
        }
        void BilanFonds130(Panel p){
            if(p.Era<5 && p.Quota==0 || p.FundUnavailable){
                Legend(new Rect(70,296,764,116),p.FundUnavailable?L.F("FundInactive16"):L.F("H088"),plain??regular,Gold,15,.25f);
                return;
            }
            Tile(new Rect(452,254,1,206),new Color32(196,208,222,70),0);
            Montant130(55,250,1,p.Capital);
            Montant130(55,282,2,p.Restes130);
            Montant130(55,314,3,p.Interets130);
            Montant130(55,346,4,p.FundLoss103,false,true);
            Montant130(55,378,5,p.FundLoans,false,true);
            if(p.FundFrozen103>0)Legend(new Rect(55,408,373,31),
                string.Format(L.Culture,Guide128.Poste130(11),p.FundFrozen103.ToString("N0",L.Culture)),plain??regular,Quiet,12,.1f,TextAnchor.UpperLeft);
            Montant130(55,441,6,p.Reserve,true);
            Montant130(476,250,6,p.Reserve);
            Montant130(476,282,7,p.Exiting,false,true);
            Montant130(476,314,8,p.Buffer,false,true);
            Montant130(476,346,9,p.Reserved,false,true);
            Legend(new Rect(476,378,373,58),Guide128.Poste130(12),plain??regular,Quiet,12,.1f,TextAnchor.UpperLeft);
            Montant130(476,441,10,p.Free,true);
        }
    }
}
