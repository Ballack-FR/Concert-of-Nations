using System;

namespace Concert {
    static class CreditUI31 {
        // Même calcul que le débiteur, reliquat de la dernière échéance compris.
        // Les champs saisis sont validés par LoanFields ou Refinance avant cet appel.
        internal static string Pic(int capital,int duree,int taux)=>
            L.F("BMPeak")+"    "+Layout.Integer(CreditReading.Peak(capital,duree,taux));

        static string Evolution(int? avant,int apres)=>
            (avant.HasValue && avant.Value!=apres?Layout.Integer(avant.Value)+" → ":"")+Layout.Integer(apres);
        internal static string Capital(Loan avant,Loan apres)=>Evolution(avant?.Amount,apres.Amount);
        internal static string Duree(Loan avant,Loan apres)=>Evolution(avant?.Length,apres.Length);

        // Le premier élément est le motif conservé au journal, les autres suivent L.Languages.
        // Un ancien refus sans explication ne permet pas de déduire le motif aujourd'hui.
        internal static string Motif(string original,string code){
            foreach(var ligne in motifs){
                if(ligne[0]!=original)continue;
                int position=Array.IndexOf(L.Languages,code);
                return ligne[position<0?1:position];
            }
            return null;
        }
        static readonly string[][] motifs={
            new[]{
                "Aucun besoin de crédit","No loan needed","Kein Kreditbedarf",
                "No se necesita crédito","Nessun prestito necessario","Crédito desnecessário",
                "Kredyt nie jest potrzebny","Кредит не нужен","Krediye ihtiyaç yok",
                "대출이 필요하지 않음","无需贷款","無需貸款"
            },
            new[]{
                "Besoin déjà financé","Funding already secured","Finanzierung bereits gesichert",
                "Financiación ya obtenida","Fondi già ottenuti","Financiamento já obtido",
                "Środki już pozyskane","Средства уже получены","Finansman zaten sağlandı",
                "이미 자금 확보","已获得资金","已取得資金"
            },
            new[]{
                "Relations incompatibles","Diplomatic relations rule out a loan","Diplomatische Lage verhindert Kredit",
                "Las relaciones impiden el préstamo","Le relazioni impediscono il prestito","Relações impedem o empréstimo",
                "Stosunki wykluczają pożyczkę","Отношения не позволяют взять кредит","Diplomatik ilişkiler krediye engel",
                "외교 관계상 대출 불가","外交关系不允许贷款","外交關係不允許貸款"
            },
            new[]{
                "Échéances trop lourdes","Payments too high","Raten zu hoch",
                "Cuotas demasiado altas","Rate troppo elevate","Parcelas altas demais",
                "Zbyt wysokie raty","Слишком высокие платежи","Taksitler çok yüksek",
                "회차별 상환액 과다","每期还款额过高","每期還款額過高"
            },
            new[]{
                "Taux refusé","Interest rate rejected","Zinssatz abgelehnt",
                "Interés rechazado","Tasso rifiutato","Taxa de juros recusada",
                "Odrzucone oprocentowanie","Ставка отклонена","Faiz oranı reddedildi",
                "이자율 거부","利率未获接受","利率未獲接受"
            },
            new[]{
                "Conditions de prêt refusées","Loan terms rejected","Kreditbedingungen abgelehnt",
                "Condiciones del préstamo rechazadas","Condizioni del prestito rifiutate","Condições do empréstimo recusadas",
                "Odrzucono warunki pożyczki","Условия кредита отклонены","Kredi koşulları reddedildi",
                "대출 조건 거부","贷款条件未获接受","貸款條件未獲接受"
            }
        };
    }
}
