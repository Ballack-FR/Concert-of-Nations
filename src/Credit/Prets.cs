using System;

namespace Concert {
    static class Prets34 {
        // Ne lire que les conditions communiquées et le motif enregistré à la décision.
        internal static string Conseil(Loan l){
            if(l.Status!=Phase.Refused || l.Program!=0 || l.Issue!=0 || l.Replaces!=0 ||
                l.Initiator!=l.Creditor)return null;
            int index=Array.IndexOf(L.Languages,L.Code);
            if(index<0)index=1;
            switch(l.Reason){
                case "Aucun besoin de crédit":
                case "Besoin déjà financé":return besoin[index];
                case "Échéances trop lourdes":return charge[index];
                default:return null;
            }
        }
        static readonly string[] besoin={
            "Même à taux nul, le partenaire ne souhaite pas emprunter pour le moment.",
            "The partner does not wish to borrow now, even at zero interest.",
            "Der Partner möchte derzeit auch keinen zinslosen Kredit aufnehmen.",
            "El socio no desea pedir un préstamo ahora, ni siquiera sin intereses.",
            "Il partner al momento non vuole un prestito, nemmeno senza interessi.",
            "O parceiro não quer tomar um empréstimo agora, mesmo sem juros.",
            "Partner nie chce teraz zaciągać nawet nieoprocentowanej pożyczki.",
            "Партнёр пока не хочет брать даже беспроцентный кредит.",
            "Ortak şu an faizsiz bile olsa borç almak istemiyor.",
            "상대국은 지금 무이자로도 대출을 원하지 않습니다.",
            "对方目前无意借款，即使免息也一样。","對方目前無意借款，即使免息也一樣。"
        };
        static readonly string[] charge={
            "Même sans intérêts, les remboursements dépassent la capacité du partenaire.",
            "Even without interest, the payments exceed what the partner can afford.",
            "Auch ohne Zinsen übersteigen die Raten die Zahlungsfähigkeit des Partners.",
            "Incluso sin intereses, las cuotas superan la capacidad de pago del socio.",
            "Anche senza interessi, le rate superano la capacità di pagamento del partner.",
            "Mesmo sem juros, as parcelas superam a capacidade de pagamento do parceiro.",
            "Nawet bez odsetek raty przekraczają możliwości finansowe partnera.",
            "Даже без процентов выплаты превышают возможности партнёра.",
            "Faiz olmasa bile taksitler ortağın ödeme gücünü aşıyor.",
            "이자를 제외해도 상환액이 상대국의 상환 능력을 초과합니다.",
            "即使免息，每期还款额也超出对方的偿还能力。","即使免息，每期還款額也超出對方的償還能力。"
        };

        // Une offre remplacée peut rester consultable après la clôture de la réponse.
        internal static Loan Suite(Loan l,Loan[] offres,int qui,int tour){
            if(l.Status!=Phase.Replaced || l.Start>=0 || l.Id<=0 || l.Initiator!=qui || l.Creditor!=qui ||
                l.Program!=0 || l.Issue!=0 || l.Replaces!=0)return null;
            return Array.Find(offres,x=>x.Previous==l.Id && x.Status==Phase.Waiting &&
                x.Creditor==qui && x.Debtor==l.Debtor && x.Initiator==l.Debtor &&
                x.Opened<=tour && tour<x.Opened+3);
        }

        internal static string Pic(Loan avant,Loan apres){
            if(avant==null || avant.Id!=apres.Previous || avant.Id<=0 ||
                avant.Debtor!=apres.Debtor || avant.Creditor!=apres.Creditor)
                return CreditUI31.Pic(apres.Amount,apres.Length,apres.Percent);
            return CreditUI31.Pic(avant.Amount,avant.Length,avant.Percent)+" → "+
                Layout.Integer(CreditReading.Peak(apres.Amount,apres.Length,apres.Percent));
        }
    }
}
