using System;
using System.Text;
namespace Concert {
    sealed partial class Panel {
        internal Bilan128 Note128;
    }

    // Projection privée du même calcul que CreditRating. Rien n'est ajouté au journal.
    sealed class Bilan128 {
        internal readonly int[] Lignes;
        internal Bilan128(int good,int bad,int late,int past,int strain,int deficit,int wars){
            Lignes=new[]{85,Math.Min(10,good*3),-strain,-Math.Min(18,deficit*6),-Math.Min(12,wars*6),-14*late,-55*bad,-past};
        }
    }

    static partial class Guide128 {
        static string[] Noms128()=>new[]{
            T128("Note de départ","Starting score","Grundwert","Nota inicial","Punteggio iniziale","Nota inicial","Ocena początkowa","Исходная оценка","Başlangıç puanı","기본 점수","基础评分","基礎評分"),
            T128("Prêts soldés sans incident","Loans repaid on time","Pünktlich getilgte Kredite","Préstamos pagados a tiempo","Prestiti rimborsati in tempo","Empréstimos pagos em dia","Terminowe spłaty","Погашено в срок","Zamanında ödenen krediler","정상 상환","按时还清","按時還清"),
            L.F("B003"),
            T128("Déficit","Deficit","Defizit","Déficit","Deficit","Déficit","Deficyt","Дефицит","Açık","적자","赤字","赤字"),
            T128("Guerres","Wars","Kriege","Guerras","Guerre","Guerras","Wojny","Войны","Savaşlar","전쟁","战争","戰爭"),
            T128("Retards et suspensions","Arrears and suspensions","Rückstände und Aussetzungen","Atrasos y suspensiones","Arretrati e sospensioni","Atrasos e suspensões","Zaległości i zawieszenia","Просрочки и приостановки","Gecikmeler ve askıya almalar","연체 및 지급 중단","逾期与暂停还款","逾期與暫停還款"),
            T128("Défauts en cours","Current defaults","Offene Zahlungsausfälle","Impagos actuales","Insolvenze in corso","Inadimplência atual","Bieżące niewypłacalności","Текущие дефолты","Devam eden temerrütler","현재 채무 불이행","当前违约","目前違約"),
            T128("Incidents passés","Past incidents","Frühere Vorfälle","Incidentes anteriores","Problemi passati","Incidentes anteriores","Wcześniejsze problemy","Прошлые нарушения","Geçmiş sorunlar","과거 상환 문제","过往还款问题","過去還款問題")
        };
        static string[] lignes;
        internal static string NotePersonnelle(Panel p){
            var livre=Pages(true);
            string titre=L.F("LoanRating",p.Rating);
            if(p.Note128==null)return Tip16.Card(titre,livre[2].Accroche);
            var b=new StringBuilder();
            for(int i=0;i<lignes.Length;i++){
                int points=p.Note128.Lignes[i];
                if(points==0)continue;
                if(i!=0)b.Append('\n');
                b.Append(lignes[i]).Append("   ");
                b.Append(points<0?Tip16.Gold("−"+(-points)):Tip16.Strong((i==0?"":"+")+points));
            }
            return Tip16.Card(titre,livre[2].Accroche,livre[3].Titre,b.ToString());
        }

        internal static string Retard(Loan a){
            if(a.Status!=Phase.Current || a.Misses<=0)return "";
            return "\n"+T128("Échéances impayées de suite","Consecutive missed payments","Fehlende Raten in Folge","Impagos consecutivos","Rate insolute consecutive","Atrasos consecutivos","Kolejne zaległe raty","Просрочки подряд","Art arda aksayan ödemeler","연속 미납","连续逾期","連續逾期")+"   "+Tip16.Gold(a.Misses+"/3");
        }
        internal static string Report(){
            var f=Pages(false)[1];
            return Tip16.Card(f.Libelles[0],f.Details[0],L.F("TooltipEffect16"),
                T128("Un refus laisse les échéances en place. L’emprunteur ne pourra plus demander de report sur ce prêt.",
                     "If refused, payments remain due as scheduled. The borrower cannot request another delay on this loan.",
                     "Bei Ablehnung bleiben die Raten fällig. Für diesen Kredit ist kein weiterer Aufschub möglich.",
                     "Si se rechaza, las cuotas no cambian. No se podrá pedir otro aplazamiento para este préstamo.",
                     "Se la richiesta è respinta, le scadenze restano invariate. Non si può chiedere un altro rinvio.",
                     "Em caso de recusa, as parcelas não mudam. Não se pode pedir outro adiamento para este empréstimo.",
                     "Odmowa nie zmienia terminów rat i wyklucza kolejną prośbę o odroczenie tej pożyczki.",
                     "При отказе график выплат не меняется. Повторно запросить отсрочку по этому займу нельзя.",
                     "Ret halinde ödeme tarihleri değişmez. Bu kredi için tekrar erteleme istenemez.",
                     "거절하면 상환 일정은 그대로 유지되며 이 대출의 상환을 다시 연기해 달라고 요청할 수 없습니다.",
                     "拒绝后还款计划不变，借款方无法再为这笔贷款申请延期。",
                     "拒絕後還款計畫不變，借款方無法再為這筆貸款申請延期。"));
        }
        internal static string Suspension(Loan a){
            var f=Pages(false)[1];
            return Tip16.Card(f.Libelles[1],f.Details[1]+Retard(a),L.F("TooltipEffect16"),f.Accroche);
        }
        internal static string RegleRetard(Loan a)=>Pages(a.Program>0)[a.Program>0?5:1].Accroche;
        internal static string Portefeuille()=>Tip16.Card(L.F("B003"),L.F("LoanCost"),
            L.F("LbCredit"),Pages(false)[1].Details[2]);
        static bool Elimination139i(Loan a)=>a.Status==Phase.Ended && a.Loss>0 &&
            a.Reason!=null && a.Reason.StartsWith("Disparition d’un signataire",StringComparison.Ordinal);
        internal static string FicheFonds(Loan a){
            if(Elimination139i(a)){
                var fin=Pages(true)[6];
                return Tip16.Card(fin.Libelles[2],fin.Details[2]);
            }
            var f=Pages(true)[5];
            return Tip16.Card(f.Titre,f.Accroche+Retard(a),f.Libelles[0],f.Details[0],f.Libelles[1],f.Details[1]);
        }
        internal static string FichePret(Loan a){
            if(Elimination139i(a)){
                var fin=Pages(false)[2];
                return Tip16.Card(fin.Libelles[2],fin.Details[2]);
            }
            var f=Pages(false)[1];
            if(a.Status==Phase.Missed)return Tip16.Card(f.Titre,f.Accroche,
                L.F("TooltipEffect16"),L.F("RecoveryTip103"));
            return Tip16.Card(f.Titre,f.Accroche+Retard(a),f.Libelles[0],f.Details[0],
                f.Libelles[2],f.Details[2]);
        }
    }
}
