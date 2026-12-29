using static Concert.LibelleGarantie31;

namespace Concert {
    static class Libelle125 {
        internal static string Pacte=>Choix("Pacte de défense","Defence pact","Verteidigungspakt","Pacto de defensa","Patto di difesa","Pacto de defesa","Pakt obronny","Оборонительный пакт","Savunma paktı","방위 조약","防御条约","防禦條約");
        internal static string Suspendue=>Choix("Garantie suspendue","Guarantee suspended","Garantie ausgesetzt","Garantía suspendida","Garanzia sospesa","Garantia suspensa","Gwarancja zawieszona","Гарантия приостановлена","Garanti askıda","보장 중단","保障暂停","保障暫停");
        internal static string Accords=>Choix("Accords de défense","Defence agreements","Verteidigungsabkommen","Acuerdos de defensa","Accordi di difesa","Acordos de defesa","Układy obronne","Оборонные соглашения","Savunma anlaşmaları","방위 협정","防务协议","防務協議");
        internal static string Garant=>Choix("Garant","Guarantor","Garant","Garante","Garante","Garantidor","Gwarant","Гарант","Garantör","보증국","保障方","保障方");
        internal static string Declarer=>Choix("Garantir l’indépendance","Guarantee independence","Unabhängigkeit garantieren","Garantizar independencia","Garantisci indipendenza","Garantir independência","Zagwarantuj niepodległość","Гарантировать независимость","Bağımsızlığı garanti et","독립 보장","保障独立","保障獨立");
        internal static string Statut=>Choix("Déclaration unilatérale","Unilateral declaration","Einseitige Erklärung","Declaración unilateral","Dichiarazione unilaterale","Declaração unilateral","Jednostronna deklaracja","Односторонняя гарантия","Tek taraflı beyan","일방적 선언","单方面声明","單方面聲明");
        internal static string Effet=>Choix("Le garant agit seul. Aucune acceptation requise, aucune entrée en guerre automatique.",
            "Only the guarantor commits. No acceptance or automatic entry into war.",
            "Nur der Garant verpflichtet sich. Keine Zustimmung nötig, kein automatischer Kriegseintritt.",
            "Solo se compromete el garante. No requiere aceptación ni implica entrar en guerra automáticamente.",
            "Si impegna solo il garante. Nessuna accettazione o entrata in guerra automatica.",
            "Só o garantidor se compromete. Sem aceite ou entrada automática em guerra.",
            "Zobowiązuje się tylko gwarant. Bez zgody drugiej strony ani automatycznego udziału w wojnie.",
            "Отвечает только гарант. Согласие не нужно. Автоматического вступления в войну нет.",
            "Yalnız garantör yükümlülük alır. Onay gerekmez, otomatik olarak savaşa girilmez.",
            "보증국만 약속합니다. 수락할 필요가 없으며 자동으로 참전하지 않습니다.",
            "仅保障方承担义务。无需对方接受，不会自动参战。","僅保障方承擔義務。無需對方接受，不會自動參戰。");
        internal static string Motif(Motif125 cause){
            switch(cause){
                case Motif125.Libre:return "";
                case Motif125.Pacte:return Choix("Votre pacte commun couvre déjà les nouvelles agressions.","Your shared pact already covers new attacks.","Der gemeinsame Pakt deckt neue Angriffe bereits ab.","El pacto común ya cubre nuevas agresiones.","Il patto comune copre già le nuove aggressioni.","O pacto comum já cobre novos ataques.","Wspólny pakt już obejmuje nowe ataki.","Общий пакт уже защищает от новых атак.","Ortak paktınız yeni saldırıları zaten kapsıyor.","공동 조약으로 새 공격이 이미 보장됩니다.","共同条约已涵盖新的侵略。","共同條約已涵蓋新的侵略。");
                case Motif125.Occupé:return Choix("Vous garantissez déjà un autre empire.","You already guarantee another empire.","Ihr schützt bereits ein anderes Reich.","Ya proteges a otro imperio.","Proteggi già un altro impero.","Você já protege outro império.","Już chronisz inne imperium.","Вы уже защищаете другую империю.","Zaten başka bir imparatorluğu koruyorsunuz.","이미 다른 제국을 보호하고 있습니다.","你已为其他帝国提供保障。","你已為其他帝國提供保障。");
                case Motif125.Paix:return Choix("La paix entre les deux empires est requise.","The two empires must be at peace.","Die Reiche müssen in Frieden leben.","Los imperios deben estar en paz.","I due imperi devono essere in pace.","Os impérios precisam estar em paz.","Oba imperia muszą żyć w pokoju.","Между империями нужен мир.","İki imparatorluk barış içinde olmalı.","두 제국이 평화 상태여야 합니다.","两个帝国必须处于和平状态。","兩個帝國必須處於和平狀態。");
                case Motif125.Litige:return Choix("Un litige bilatéral reste ouvert.","A bilateral dispute is unresolved.","Ein bilateraler Streit ist offen.","Hay una disputa bilateral pendiente.","Controversia bilaterale in corso.","Disputa bilateral em andamento.","Trwa spór dwustronny.","Идёт двусторонний спор.","İkili anlaşmazlık sürüyor.","양국 간 분쟁 진행 중.","双方争端尚未解决。","雙方爭端尚未解決。");
                case Motif125.Tension:return Choix("Tensions diplomatiques entre les deux empires.","Diplomatic tensions between the two empires.","Diplomatische Spannungen zwischen den Reichen.","Tensiones diplomáticas entre los imperios.","Tensioni diplomatiche fra gli imperi.","Tensões diplomáticas entre os impérios.","Napięcia dyplomatyczne między imperiami.","Дипломатический конфликт между империями.","İki imparatorluk arasında diplomatik gerilim.","두 제국 간 외교 갈등.","两个帝国之间存在外交冲突。","兩個帝國之間存在外交衝突。");
                case Motif125.Sanction:return Choix("Des sanctions du Congrès bloquent la garantie.","Congress sanctions block the guarantee.","Kongresssanktionen verhindern die Garantie.","Las sanciones del Congreso bloquean la garantía.","Le sanzioni del Congresso bloccano la garanzia.","Sanções do Congresso bloqueiam a garantia.","Sankcje Kongresu blokują gwarancję.","Санкции Конгресса блокируют гарантию.","Kongre yaptırımları garantiyi engelliyor.","의회 제재로 보장할 수 없습니다.","议会制裁阻止了保障。","議會制裁阻止了保障。");
                default:return Choix("Déclaration indisponible ce tour.","Declaration unavailable this turn.","Diese Runde nicht verfügbar.","Declaración no disponible este turno.","Dichiarazione non disponibile in questo turno.","Declaração indisponível neste turno.","Deklaracja niedostępna w tej turze.","Объявление недоступно в этом ходу.","Bu tur beyan yapılamaz.","이번 턴에는 선언할 수 없습니다.","本回合无法声明。","本回合無法聲明。");
            }
        }
    }
}
