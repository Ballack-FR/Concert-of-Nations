using System;
using static Concert.LibelleGarantie31;

namespace Concert {
    // Motifs publics du formulaire et du dialogue. La simulation revalide chaque ordre.
    sealed partial class Panel {
        internal string Aide136(Link contact,bool proposer){
            int payeur=proposer?Who:contact.Empire,destinataire=proposer?contact.Empire:Who;
            var dossier=Array.Find(Aids,a=>a.From==payeur && a.To==destinataire && a.Live);
            if(dossier!=null)return String.Format(L.Culture,Choix(
                "Aide n° {0} déjà ouverte","Aid file {0} already open",
                "Hilfsvorgang {0} bereits offen","Ayuda n.º {0} ya abierta",
                "Aiuto n. {0} già aperto","Ajuda nº {0} já aberta",
                "Sprawa pomocy nr {0} w toku","Дело о помощи № {0} открыто",
                "{0} numaralı yardım açık","지원 안건 {0} 진행 중",
                "援助案{0}尚未结束","援助案{0}尚未結束"),dossier.Id);
            if(!(proposer?contact.Vers136:contact.Depuis136))return null;
            return Choix("Nouvelle aide au prochain tour","New aid next turn",
                "Neue Hilfe ab nächster Runde","Nueva ayuda el próximo turno",
                "Nuovo aiuto dal prossimo turno","Nova ajuda no próximo turno",
                "Nowa pomoc w następnej turze","Новая помощь со следующего хода",
                "Yeni yardım gelecek turda","다음 턴부터 새 지원 가능",
                "下回合可再议援助","下回合可再議援助");
        }

        internal int PretBloque139=-1,EmpruntBloque139=-1;
        internal string Pret136(int autre,bool proposer){
            int preteur=proposer?Who:autre,emprunteur=proposer?autre:Who;
            // Une dette inverse créerait une boucle. Une simple offre inverse ne suffit pas.
            var dossier=Array.Find(Loans,l=>l.Program==0 && (
                l.Creditor==preteur && l.Debtor==emprunteur && (l.Status==Phase.Waiting || l.Outstanding) ||
                l.Creditor==emprunteur && l.Debtor==preteur && l.Outstanding));
            if(dossier==null){
                if(Array.Exists(Links,x=>x.Empire==autre && x.AidSanction129))return L.F("A016");
                return (proposer?PretBloque139:EmpruntBloque139)==autre?Finances136.Circuit139:null;
            }
            return String.Format(L.Culture,Choix(
                "Prêt n° {0} déjà ouvert","Loan file {0} already open",
                "Kreditakte {0} bereits offen","Préstamo n.º {0} ya abierto",
                "Prestito n. {0} già aperto","Empréstimo nº {0} já aberto",
                "Sprawa pożyczki nr {0} w toku","Кредитное дело № {0} открыто",
                "{0} numaralı kredi dosyası açık","대출 안건 {0} 진행 중",
                "贷款案{0}尚未结束","貸款案{0}尚未結束"),dossier.Id);
        }
    }

    static class Finances136 {
        internal static string Circuit139=>Choix(
            "Prêt circulaire","Circular loan","Kreditkreislauf",
            "Préstamo circular","Prestito circolare","Empréstimo circular",
            "Pętla zadłużenia","Круговой заём","Borç döngüsü",
            "순환 채무","形成债务闭环","形成債務閉環");
        // Le journal conserve le motif français. La traduction intervient à la lecture.
        internal const string MotifDuo="Le seul autre membre ne peut plus voter.";
        internal static string Duo=>Choix(
            "Le seul autre membre ne peut plus voter.","The only other member can no longer vote.",
            "Das einzige andere Mitglied kann nicht mehr abstimmen.","El único miembro restante ya no puede votar.",
            "L’unico altro membro non può più votare.","O único outro membro não pode mais votar.",
            "Jedyny pozostały członek nie może już głosować.","Единственный другой участник больше не может голосовать.",
            "Diğer tek üye artık oy kullanamıyor.","유일한 다른 회원이 더 이상 투표할 수 없습니다.",
            "唯一的另一名成员已无法投票。","唯一的另一名成員已無法投票。");

        internal static string Capital(int rachat){
            if(rachat>0)return Tip16.Card(L.F("B001"),L.F("VBuyout"),rachat.ToString("N0",L.Culture),Choix(
                "Le montant du rachat est fixe.","The buyout amount is fixed.",
                "Der Ablösebetrag steht fest.","El importe de la recompra es fijo.",
                "L’importo del riscatto è fisso.","O valor da recompra é fixo.",
                "Kwota wykupu jest stała.","Сумма выкупа фиксирована.",
                "Devir tutarı sabittir.","인수 금액은 고정되어 있습니다.",
                "买断金额固定。","買斷金額固定。"));
            string texte=Choix(
                "C’est la somme que le prêteur verse à l’emprunteur, hors intérêts.",
                "The lender pays this amount to the borrower. It excludes interest.",
                "Der Kreditgeber zahlt dem Kreditnehmer diesen Betrag ohne Zinsen aus.",
                "Es la suma que el prestamista entrega al prestatario, sin intereses.",
                "È la somma che il creditore versa al debitore, esclusi gli interessi.",
                "É a quantia que o credor entrega ao devedor, sem juros.",
                "To kwota, którą pożyczkodawca wypłaca pożyczkobiorcy, bez odsetek.",
                "Кредитор передаёт эту сумму заёмщику. Проценты в неё не входят.",
                "Borç verenin borç alana ödediği tutardır. Faiz dahil değildir.",
                "대출자가 차입자에게 지급하는 금액으로, 이자는 포함되지 않습니다.",
                "这是贷款方向借款方支付的金额，不含利息。","這是貸款方向借款方支付的金額，不含利息。");
            string bornes=String.Format(L.Culture,Choix(
                "Prévoyez au moins 1 unité par échéance, sans dépasser {0} au total.",
                "Allow at least 1 unit per instalment, up to {0} in total.",
                "Mindestens 1 Einheit pro Rate, insgesamt höchstens {0}.",
                "Al menos 1 unidad por cuota y un máximo de {0} en total.",
                "Almeno 1 unità per rata, fino a un totale di {0}.",
                "Reserve ao menos 1 unidade por parcela, até {0} no total.",
                "Co najmniej 1 jednostka na ratę, łącznie do {0}.",
                "Минимум 1 единица на платёж, всего не более {0}.",
                "Taksit başına en az 1 birim, toplamda en fazla {0}.",
                "회차당 최소 1단위이며 총액은 {0}을 넘을 수 없습니다.",
                "每期至少1单位，总额不超过{0}。","每期至少1單位，總額不超過{0}。"),1000000.ToString("N0",L.Culture));
            return Tip16.Card(L.F("B001"),texte,L.F("TooltipTerms16"),Aides128.Chiffres(bornes));
        }
    }
}
