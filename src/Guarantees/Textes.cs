namespace Concert {
    static class LibelleGarantie31 {
        internal static string Beneficiaire33=>Choix("Bénéficiaire","Beneficiary","Begünstigter","Beneficiario","Beneficiario","Beneficiário","Beneficjent","Получатель гарантии","Yararlanan","보장 대상","受保障方","受保障方");
        internal static string Aide34=>Choix(
                "Si les relations le permettent, une nouvelle agression confirmée ouvre un appel. Le garant a trois tours pour choisir sa réponse. Le bénéficiaire ne s’engage pas en retour.",
                "If relations allow, a confirmed new attack gives the guarantor three turns to respond. The beneficiary owes no protection in return.",
                "Bei einem bestätigten neuen Angriff hat der Garant drei Runden für die Antwort, sofern die Beziehungen es erlauben. Der Schutz ist einseitig.",
                "Si las relaciones lo permiten, una nueva agresión confirmada da al garante tres turnos para responder. El beneficiario no asume compromisos.",
                "Se i rapporti lo consentono, una nuova aggressione confermata dà al garante tre turni per rispondere. Il beneficiario non assume impegni.",
                "Se as relações permitirem, uma nova agressão confirmada dá ao garantidor três turnos para responder. O beneficiário não assume obrigações.",
                "Jeśli stosunki na to pozwalają, po potwierdzonym ataku gwarant ma trzy tury na odpowiedź. Chronione państwo nie ma wzajemnych zobowiązań.",
                "Если отношения позволяют, при новом подтверждённом нападении у гаранта есть три хода на ответ. Получатель гарантии не берёт на себя обязательств.",
                "İlişkiler izin veriyorsa doğrulanan yeni bir saldırıda garantörün yanıt için üç turu vardır. Korunan devlet karşılık vermek zorunda değildir.",
                "외교 관계가 허용되면 새로운 공격이 확인된 후 보증국은 3턴 안에 응답해야 합니다. 보호받는 국가는 상호 의무를 지지 않습니다.",
                "若外交关系允许，新攻击得到确认后，保障方有3回合时间回应。受保障方无需作出对等承诺。",
                "若外交關係允許，新攻擊得到確認後，保障方有3回合時間回應。受保障方無需作出對等承諾。");
        internal static string Titre=>Choix("Garantie d’indépendance","Independence guarantee","Unabhängigkeitsgarantie","Garantía de independencia","Garanzia di indipendenza","Garantia de independência","Gwarancja niepodległości","Гарантия независимости","Bağımsızlık garantisi","독립 보장","独立保障","獨立保障");
        internal static string Echue=>Choix("Garantie échue","Guarantee expired","Garantie abgelaufen","Garantía vencida","Garanzia scaduta","Garantia expirada","Gwarancja wygasła","Гарантия истекла","Garantinin süresi doldu","보장 만료","保障到期","保障到期");
        internal static string Precedente=>Choix("Garantie précédente","Previous guarantee","Frühere Garantie","Garantía anterior","Garanzia precedente","Garantia anterior","Poprzednia gwarancja","Предыдущая гарантия","Önceki garanti","이전 보장","此前的保障","先前的保障");
        internal static string Choix(params string[] lignes){
            int index=System.Array.IndexOf(L.Languages,L.Code);
            return lignes[index<0 || index>=lignes.Length?1:index];
        }
    }
}
