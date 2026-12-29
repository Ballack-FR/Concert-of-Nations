using static Concert.LibelleGarantie31;

namespace Concert {
    static class LibelleVolet32 {
        internal static string Onglet=>Choix("Clandestin","Covert aid","Geheimhilfe","Ayuda secreta",
            "Aiuto segreto","Apoio secreto","Tajna pomoc","Тайная помощь","Gizli destek","비밀 지원","秘密援助","秘密援助");
        internal static string Dossier34=>Choix("Incident diplomatique","Diplomatic incident","Diplomatischer Vorfall","Incidente diplomático",
            "Incidente diplomatico","Incidente diplomático","Incydent dyplomatyczny","Дипломатический инцидент","Diplomatik olay","외교 사건","外交事件","外交事件");
        internal static string Titre=>Choix("Soutien clandestin","Covert support","Geheime Unterstützung","Apoyo clandestino",
            "Sostegno clandestino","Apoio clandestino","Tajne wsparcie","Тайная поддержка","Gizli destek","비밀 지원","秘密支援","秘密支援");
        internal static string Autoriser=>Choix("Autoriser le soutien","Authorize support","Unterstützung genehmigen","Autorizar apoyo",
            "Autorizza il sostegno","Autorizar apoio","Zezwól na wsparcie","Разрешить поддержку","Desteği onayla","지원 승인","授权支援","授權支援");
        internal static string Annuler=>Choix("Annuler sans frais","Cancel at no cost","Kostenlos widerrufen","Cancelar sin coste",
            "Annulla senza costi","Cancelar sem custo","Anuluj bez opłat","Отменить бесплатно","Ücretsiz iptal et","무료 취소","免费取消","免費取消");
        internal static string Mission=>Choix(
            "Avec un seul agent, manipulez une ville de cet empire. Visez un quartier qui n’est ni administratif ni scientifique. La rébellion reste incertaine.",
            "Use one agent to manipulate a city in this empire. Avoid administrative and research districts. A rebellion is not guaranteed.",
            "Manipuliere mit einem Agenten eine Stadt dieses Reichs. Meide Verwaltungs- und Forschungsviertel. Eine Rebellion ist ungewiss.",
            "Usa un solo agente para manipular una ciudad de este imperio. Evita distritos administrativos y científicos. La rebelión no está garantizada.",
            "Usa un solo agente per manipolare una città dell’impero. Evita i distretti amministrativi e scientifici. La rivolta non è garantita.",
            "Use um só agente para manipular uma cidade deste império. Evite distritos administrativos e científicos. A rebelião não é garantida.",
            "Użyj jednego agenta, by manipulować miastem imperium. Unikaj dzielnic administracyjnych i naukowych. Bunt nie jest gwarantowany.",
            "Отправьте одного агента для манипуляции городом этой державы. Избегайте административных и научных районов. Мятеж не гарантирован.",
            "Bu imparatorluğun bir şehrini tek ajanla manipüle et. İdari bölgelerden ve bilim bölgelerinden kaçın. İsyan garanti edilmez.",
            "요원 한 명으로 이 제국의 도시를 조종하세요. 행정 구역과 연구 구역을 피하세요. 반란이 반드시 일어나지는 않습니다.",
            "派一名特工操纵该帝国的一座城市。避开行政区和科研区。任务不一定会引发叛乱。",
            "派一名特工操縱該帝國的一座城市。避開行政區和科研區。任務不一定會引發叛亂。");
        internal static string Portee=>Choix(
            "Le soutien couvre la prochaine manipulation admissible résolue dans les 12 tours suivant votre accord. Vous pouvez l’annuler sans frais avant sa résolution.",
            "Only the first eligible manipulation resolved in the 12 turns after authorization is covered. Cancel for free before it resolves.",
            "Die Genehmigung gilt nur für die erste zulässige Manipulation, die in den folgenden 12 Runden endet. Bis dahin ist der Widerruf kostenlos.",
            "Solo se cubre la primera manipulación válida que se resuelva en los 12 turnos posteriores a la autorización. Puedes cancelar gratis antes de la resolución.",
            "Il sostegno vale solo per la prima manipolazione idonea risolta nei 12 turni successivi all’autorizzazione. Puoi annullare gratis prima dell’esito.",
            "O apoio vale só para a primeira manipulação válida resolvida nos 12 turnos após a autorização. Cancele sem custo antes do resultado.",
            "Wsparcie obejmuje tylko pierwszą uprawnioną manipulację rozstrzygniętą w ciągu 12 tur po wydaniu zgody. Do tego czasu można ją bezpłatnie wycofać.",
            "Поддержка действует лишь для первой подходящей манипуляции, завершённой за 12 ходов после одобрения. До её завершения отмена бесплатна.",
            "Onaydan sonraki 12 turda sonuçlanan ilk uygun manipülasyon desteklenir. Sonuçlanmadan önce ücretsiz iptal edilebilir.",
            "승인 후 12턴 동안 처음으로 완료되는 적격 조작 임무 하나에만 적용됩니다. 결과가 나오기 전까지 무료로 취소할 수 있습니다.",
            "仅支援授权后12回合内最先结算的一次合格操纵任务。结算前可免费取消。",
            "僅支援授權後12回合內最先結算的一次合格操縱任務。結算前可免費取消。");
        internal static string Prix=>Choix(
            "Coût de 20 seulement si la mission crée une armée rebelle et qu’une recrue gagne un grade. Un agent repéré peut révéler le paiement.",
            "You pay 20 only if a rebel army forms and one recruit gains a rank. A detected agent can expose your payment.",
            "Nur wenn eine Rebellenarmee entsteht und ein Rekrut aufsteigt, zahlst du 20. Ein entdeckter Agent kann die Zahlung verraten.",
            "Pagas 20 solo si surge un ejército rebelde y un recluta sube de rango. Si descubren al agente, el pago puede salir a la luz.",
            "Paghi 20 solo se nasce un esercito ribelle e una recluta sale di grado. Un agente scoperto può rivelare il pagamento.",
            "Você paga 20 só se surgir um exército rebelde e um recruta subir de patente. Um agente descoberto pode revelar o pagamento.",
            "Zapłacisz 20, tylko jeśli powstanie armia buntowników i jeden rekrut awansuje. Wykrycie agenta może ujawnić wpłatę.",
            "Вы платите 20, только если возникнет армия мятежников и один новобранец получит ранг. Раскрытие агента может выдать платёж.",
            "Yalnızca isyancı ordusu kurulur ve bir acemi rütbe kazanırsa 20 ödersin. Ajan yakalanırsa ödeme ortaya çıkabilir.",
            "반란군이 창설되고 신병 한 명이 한 계급 승급해야 20을 지불합니다. 요원이 발각되면 자금 지원이 드러날 수 있습니다.",
            "只有任务产生叛军，且一名新兵额外晋升一级时，才会扣除20。特工一旦被发现，资助可能曝光。",
            "只有任務產生叛軍，且一名新兵額外晉升一級時，才會扣除20。特工一旦被發現，資助可能曝光。");
        internal static string Attente=>Choix("Mission en cours de résolution","Mission resolving","Mission wird ausgewertet",
            "Misión en resolución","Missione in fase di risoluzione","Missão em resolução","Trwa rozstrzyganie misji",
            "Определяется результат миссии","Görev sonuçlanıyor","임무 처리 중","任务结算中","任務結算中");
        internal static string Verrouille32=>Choix(
            "Votre empire doit d’abord débloquer la manipulation de ville.",
            "Your empire must first unlock city manipulation.",
            "Dein Reich muss zuerst die Stadtmanipulation freischalten.",
            "Tu imperio debe desbloquear primero la manipulación de ciudades.",
            "Il tuo impero deve prima sbloccare la manipolazione delle città.",
            "Seu império precisa desbloquear a manipulação de cidades primeiro.",
            "Twoje imperium musi najpierw odblokować manipulację miastem.",
            "Сначала ваша держава должна открыть возможность манипулирования городом.",
            "Önce imparatorluğun şehir manipülasyonunu açmalı.",
            "먼저 제국의 도시 조종 능력을 잠금 해제하세요.",
            "你的帝国必须先解锁操纵城市的能力。","你的帝國必須先解鎖操縱城市的能力。");
        internal static string Reserve33(long manque)=>Choix(
            "Trésorerie manquante pour financer la mission et préserver votre réserve",
            "Additional funds needed to pay for training and maintain your reserve",
            "Fehlender Betrag für Ausbildung und Rücklage",
            "Dinero necesario para pagar la formación y mantener la reserva",
            "Denaro mancante per la formazione e la riserva",
            "Valor em falta para pagar o treino e manter a reserva",
            "Brakująca kwota na szkolenie i zachowanie rezerwy",
            "Не хватает на обучение с сохранением резерва",
            "Eğitim ve rezerv için eksik tutar","훈련과 예비금 유지에 부족한 금액","培训并保留储备所缺资金","訓練並保留儲備所缺資金")+"    "+manque;
        internal static string Indisponible=>Choix(
            "Soutien indisponible. Vérifiez vos alliances, coalitions et garanties, vos emprunts d’État et votre réserve de trésorerie.",
            "Support unavailable. Check your alliances, coalitions, guarantees, government loans and cash reserve.",
            "Unterstützung nicht verfügbar. Prüfe Allianzen, Koalitionen, Garantien, Staatsanleihen und Geldreserven.",
            "Apoyo no disponible. Revisa alianzas, coaliciones, garantías, deuda pública y reservas de tesorería.",
            "Sostegno non disponibile. Controlla alleanze, coalizioni, garanzie, prestiti di Stato e riserve di cassa.",
            "Apoio indisponível. Verifique alianças, coalizões, garantias, empréstimos do Estado e reservas de caixa.",
            "Wsparcie niedostępne. Sprawdź sojusze, koalicje, gwarancje, pożyczki państwowe i rezerwę skarbu.",
            "Поддержка недоступна. Проверьте союзы, коалиции, гарантии, государственные займы и резерв казны.",
            "Destek kullanılamıyor. İttifakları, koalisyonları, garantileri, devlet borçlarını ve hazine rezervini kontrol et.",
            "지원할 수 없습니다. 동맹, 연합, 독립 보장, 국채 및 보유 자금을 확인하세요.",
            "无法提供支援。请检查同盟、联盟、独立保障、国债及国库储备。",
            "無法提供支援。請檢查同盟、聯盟、獨立保障、國債及國庫儲備。");

        internal static string Mandat33=>Choix("Mandat","Authorization","Auftrag","Mandato","Mandato","Mandato",
            "Zlecenie","Поручение","Yetki","승인","授权","授權");
        internal static string Archives34(int n)=>Choix("Historique","History","Archiv","Historial","Storico","Histórico",
            "Archiwum","Архив","Arşiv","기록","历史","歷史")+" ("+n+")";
        internal static string Actifs34(int n,int decisions)=>decisions>0?
            Choix("À traiter","To decide","Zu klären","Pendientes","Da decidere","A decidir","Do decyzji","К решению","Karar bekler",
                "결정 필요","待处理","待處理")+" ("+decisions+")":
            Choix("En cours","Open","Offen","En curso","In corso","Em curso","W toku","Открытые","Açık","진행 중","进行中","進行中")+" ("+n+")";
        internal static string Fin34(Incident33 dossier,int tour){
            string etat=dossier.Litige(tour)?
                Choix("Dernier tour de blocage","Last blocked turn","Letzte gesperrte Runde","Último turno de bloqueo",
                    "Ultimo turno di blocco","Último turno de bloqueio","Ostatnia tura blokady","Последний ход запрета",
                    "Son engelli tur","차단 마지막 턴","封锁的最后一回合","封鎖的最後一回合"):
                Choix("Blocage levé après le tour indiqué","Block lifted after this turn","Sperre nach dieser Runde aufgehoben",
                    "Bloqueo levantado tras este turno","Blocco revocato dopo questo turno","Bloqueio suspenso após este turno",
                    "Blokada zniesiona po tej turze","Запрет снят после этого хода","Bu turdan sonra engel kalktı",
                    "이 턴 이후 차단 해제됨","此回合后已解除封锁","此回合後已解除封鎖");
            return etat+"    ·    "+L.F("Turn",dossier.Resolution+11L);
        }
        internal static string Depeche33(bool victime)=>victime?
            Choix("Soutien étranger découvert","Foreign support exposed","Fremde Hilfe aufgedeckt","Ayuda extranjera descubierta",
                "Aiuti esteri scoperti","Apoio externo descoberto","Wykryto obce wsparcie","Вскрыта помощь извне","Dış destek saptandı","외국 지원 발각","发现外来资助","發現外來資助"):
            Choix("Demande de réparation","Reparations demanded","Entschädigung gefordert","Petición de reparación",
                "Richiesta di risarcimento","Pedido de reparação","Żądanie odszkodowania","Требование компенсации","Tazminat talebi","배상 요구","索赔要求","索賠要求");
        internal static string Protester33=>Choix("Réclamer 20","Demand 20","20 fordern","Exigir 20","Richiedi 20","Exigir 20",
            "Zażądaj 20","Потребовать 20","20 talep et","20 요구","索赔20","索賠20");
        internal static string Classer33=>Choix("Classer sans suite","Dismiss the case","Fall abschließen","Archivar el caso","Archivia il caso","Arquivar o caso",
            "Zamknij sprawę","Закрыть дело","Dosyayı kapat","사건 종결","结案","結案");
        internal static string Reparer33=>Choix("Verser 20","Pay 20","20 zahlen","Pagar 20","Paga 20","Pagar 20",
            "Zapłać 20","Заплатить 20","20 öde","20 지불","支付20","支付20");
        internal static string Refuser33=>Choix("Refuser","Refuse","Ablehnen","Rechazar","Rifiuta","Recusar",
            "Odmów","Отказать","Reddet","거부","拒绝","拒絕");
        internal static string Contexte33(bool victime)=>victime?Choix(
            "Cet empire a payé 20 pour former une recrue rebelle sur votre territoire.",
            "This empire paid 20 to train a rebel recruit in your territory.",
            "Dieses Reich hat 20 für die Ausbildung eines Rebellen in deinem Gebiet gezahlt.",
            "Este imperio pagó 20 para entrenar a un rebelde en tu territorio.",
            "Questo impero ha pagato 20 per addestrare un ribelle nel tuo territorio.",
            "Este império pagou 20 para treinar um rebelde em seu território.",
            "To imperium zapłaciło 20 za szkolenie buntownika na twoim terytorium.",
            "Эта держава заплатила 20 за обучение мятежника на вашей территории.",
            "Bu imparatorluk topraklarında bir isyancı eğitmek için 20 ödedi.",
            "이 제국은 귀국 영토에서 반란군 신병을 훈련하는 데 20을 지불했습니다.",
            "该帝国支付了20，在你的领土上训练了一名叛军新兵。","該帝國支付了20，在你的領土上訓練了一名叛軍新兵。"):Choix(
            "Vous avez payé 20 pour former une recrue rebelle. Cet empire l’a découvert.",
            "You paid 20 to train a rebel recruit. This empire found out.",
            "Du hast 20 für die Ausbildung eines Rebellen gezahlt. Dieses Reich erfuhr davon.",
            "Pagaste 20 para entrenar a un rebelde. Este imperio lo descubrió.",
            "Hai pagato 20 per addestrare un ribelle. Questo impero lo ha scoperto.",
            "Você pagou 20 para treinar um rebelde. Este império descobriu.",
            "Opłacono szkolenie buntownika za 20. To imperium odkryło twój udział.",
            "Вы заплатили 20 за обучение мятежника. Эта держава узнала об этом.",
            "Bir isyancı eğitmek için 20 ödedin. Bu imparatorluk bunu öğrendi.",
            "귀국이 반란군 신병 훈련에 20을 지불한 사실을 이 제국이 알아냈습니다.",
            "你支付了20来训练一名叛军新兵。该帝国发现了此事。","你支付了20來訓練一名叛軍新兵。該帝國發現了此事。");
        internal static string Demande33=>Choix(
            "L’empire visé peut réclamer 20 en réparation. Sans demande dans le délai, l’affaire sera classée.",
            "The targeted empire can demand 20 in reparations. With no claim by the deadline, the case closes.",
            "Das betroffene Reich kann 20 als Entschädigung fordern. Ohne fristgerechte Forderung endet der Fall.",
            "El imperio afectado puede exigir 20 de reparación. Sin demanda a tiempo, se archivará el caso.",
            "L’impero colpito può chiedere 20 di risarcimento. Senza richiesta entro il termine, il caso sarà archiviato.",
            "O império atingido pode exigir 20 de reparação. Sem pedido no prazo, o caso será arquivado.",
            "Poszkodowane imperium może zażądać 20 odszkodowania. Po upływie terminu sprawa zostanie zamknięta.",
            "Пострадавшая держава может потребовать 20 в качестве компенсации. Без требования в срок дело закроют.",
            "Hedef imparatorluk 20 tazminat isteyebilir. Süresinde talep gelmezse dosya kapanır.",
            "피해 제국은 배상금 20을 요구할 수 있습니다. 기한 내에 요구하지 않으면 사건이 종결됩니다.",
            "受害帝国可索赔20。逾期未提出要求则结案。","受害帝國可索賠20。逾期未提出要求則結案。");
        internal static string Reponse33=>Choix(
            "La demande de 20 bloque toute nouvelle garantie entre les deux empires. Sans réponse à temps, elle sera refusée.",
            "The claim for 20 blocks new guarantees between these empires. No reply by the deadline counts as refusal.",
            "Die Forderung von 20 sperrt neue Garantien zwischen beiden Reichen. Keine fristgerechte Antwort gilt als Ablehnung.",
            "La demanda de 20 bloquea nuevas garantías entre ambos imperios. El silencio al vencer el plazo equivale a un rechazo.",
            "La richiesta di 20 blocca nuove garanzie fra i due imperi. Il silenzio alla scadenza equivale a un rifiuto.",
            "O pedido de 20 bloqueia novas garantias entre os dois impérios. A falta de resposta no prazo conta como recusa.",
            "Roszczenie o 20 blokuje nowe gwarancje między imperiami. Brak odpowiedzi w terminie oznacza odmowę.",
            "Требование выплатить 20 блокирует новые гарантии между державами. Молчание до конца срока означает отказ.",
            "20 tazminat talebi iki imparatorluk arasında yeni garantileri engeller. Süresinde yanıt verilmezse talep reddedilir.",
            "배상금 20을 요구하여 양국 간 새 독립 보장이 차단됩니다. 기한 내에 답하지 않으면 거부로 간주됩니다.",
            "索赔20期间，两国间无法提供新的独立保障。逾期未答复视为拒绝。","索賠20期間，兩國間無法提供新的獨立保障。逾期未答覆視為拒絕。");
        internal static string Risque33=>Choix(
            "Une demande suspend les garanties et bloque les nouveaux accords aériens militaires. Un refus prolonge le blocage de 12 tours et réduit la confiance.",
            "A claim suspends guarantees and blocks new military air agreements. Refusal extends the block for 12 turns and lowers trust.",
            "Eine Forderung stoppt Garantien und neue Luftwaffenabkommen. Bei Ablehnung bleibt die Sperre 12 Runden und das Vertrauen sinkt.",
            "La petición suspende garantías e impide nuevos acuerdos aéreos militares. Un rechazo prolonga el bloqueo 12 turnos y reduce la confianza.",
            "La richiesta sospende le garanzie e blocca nuovi accordi aerei militari. Un rifiuto prolunga il blocco di 12 turni e riduce la fiducia.",
            "O pedido suspende garantias e bloqueia novos acordos aéreos militares. A recusa prolonga o bloqueio por 12 turnos e reduz a confiança.",
            "Roszczenie zawiesza gwarancje i blokuje nowe umowy lotnictwa wojskowego. Odmowa wydłuża blokadę o 12 tur i obniża zaufanie.",
            "Требование приостанавливает гарантии и новые соглашения о военной авиации. Отказ продлевает запрет на 12 ходов и снижает доверие.",
            "Talep garantileri askıya alır ve yeni askerî hava anlaşmalarını engeller. Ret, engeli 12 tur uzatır ve güveni azaltır.",
            "배상을 요구하면 보장이 중단되고 새 군용 항공 협정이 차단됩니다. 거절하면 차단이 12턴 연장되고 신뢰가 하락합니다.",
            "索赔会暂停保障并阻止签订新的军事航空协议。拒绝赔偿会使限制延长12回合，并降低信任。",
            "索賠會暫停保障並阻止簽訂新的軍事航空協議。拒絕賠償會使限制延長12回合，並降低信任。");
        internal static string Sanction33=>Choix(
            "La confiance a baissé. Le refus a suspendu les garanties et bloqué les nouveaux accords aériens militaires pendant 12 tours.",
            "Trust fell. Refusal suspended guarantees and blocked new military air agreements for 12 turns.",
            "Das Vertrauen sank. Die Ablehnung sperrte Garantien und neue Luftwaffenabkommen für 12 Runden.",
            "Bajó la confianza. El rechazo suspendió las garantías y bloqueó nuevos acuerdos aéreos militares durante 12 turnos.",
            "La fiducia è calata. Il rifiuto ha sospeso le garanzie e bloccato nuovi accordi aerei militari per 12 turni.",
            "A confiança caiu. A recusa suspendeu garantias e bloqueou novos acordos aéreos militares por 12 turnos.",
            "Zaufanie spadło. Odmowa zawiesiła gwarancje i zablokowała nowe umowy lotnictwa wojskowego na 12 tur.",
            "Доверие снизилось. Отказ приостановил гарантии и запретил новые соглашения о военной авиации на 12 ходов.",
            "Güven azaldı. Ret nedeniyle garantiler askıya alındı ve yeni askerî hava anlaşmaları 12 tur engellendi.",
            "거절로 신뢰가 하락하고 12턴 동안 보장이 중단되었으며 새 군용 항공 협정이 차단되었습니다.",
            "信任降低。拒绝赔偿导致保障暂停，12回合内无法签订新的军事航空协议。",
            "信任降低。拒絕賠償導致保障暫停，12回合內無法簽訂新的軍事航空協議。");
        internal static string Blocage33=>Choix(
            "Versement impossible. Vérifiez votre réserve et le plafond du bénéficiaire.",
            "Payment unavailable. Check your reserve and the recipient’s treasury limit.",
            "Zahlung nicht möglich. Prüfe deine Reserve und die Obergrenze des Empfängers.",
            "Pago no disponible. Comprueba tu reserva y el límite del destinatario.",
            "Pagamento impossibile. Verifica la riserva e il limite del destinatario.",
            "Pagamento indisponível. Confira sua reserva e o limite do destinatário.",
            "Nie można zapłacić. Sprawdź rezerwę i limit skarbca odbiorcy.",
            "Платёж невозможен. Проверьте ваш резерв и лимит казны получателя.",
            "Ödeme yapılamıyor. Rezervini ve alıcının hazine sınırını kontrol et.",
            "지불할 수 없습니다. 보유 자금과 수령국 국고 한도를 확인하세요.",
            "无法付款。请检查你的储备和收款方的国库上限。","無法付款。請檢查你的儲備和收款方的國庫上限。");
        internal static string Etat33(Incident33 dossier){
            string issue;
            switch(dossier.Etat){
            case EtatIncident33.Decouverte:
            case EtatIncident33.Protestation:
                return (dossier.Etat==EtatIncident33.Decouverte?
                    Choix("Dernier tour de réclamation","Claim deadline","Forderung bis","Plazo de reclamación","Reclamo entro","Prazo para exigir",
                        "Termin żądania","Срок требования","Talep süresi","요구 기한","索赔期限","索賠期限"):
                    Choix("Dernier tour de réponse","Reply by the end of","Antwort bis","Plazo de respuesta","Risposta entro","Prazo de resposta",
                        "Termin odpowiedzi","Срок ответа","Yanıt süresi","답변 기한","答复期限","答覆期限"))+"    ·    "+L.F("Turn",dossier.Limite);
            case EtatIncident33.Classe:
                issue=Choix("Affaire classée","Case dismissed","Fall abgeschlossen","Caso archivado","Caso archiviato","Caso arquivado",
                    "Sprawa zamknięta","Дело закрыто","Dosya kapandı","사건 종결","已结案","已結案");break;
            case EtatIncident33.Repare:
                issue=Choix("Réparation versée","Reparations paid","Entschädigung gezahlt","Reparación pagada","Risarcimento versato","Reparação paga",
                    "Odszkodowanie wypłacone","Компенсация выплачена","Tazminat ödendi","배상금 지급","已赔偿","已賠償")+"    ·    20";break;
            case EtatIncident33.Refuse:
                issue=Choix("Réparation refusée","Reparations refused","Entschädigung abgelehnt","Reparación rechazada","Risarcimento rifiutato","Reparação recusada",
                    "Odmowa odszkodowania","Отказ в компенсации","Tazminat reddedildi","배상 거부","拒绝赔偿","拒絕賠償");break;
            default:
                issue=Choix("Refus faute de réponse","Refused by silence","Keine Antwort, abgelehnt","Rechazo por falta de respuesta","Rifiuto per mancata risposta",
                    "Recusa por falta de resposta","Odmowa z braku odpowiedzi","Отказ из-за отсутствия ответа","Yanıtsız kaldığı için reddedildi","무응답으로 거부 처리","逾期视为拒绝","逾期視為拒絕");break;
            }
            return L.F("Turn",dossier.Resolution)+"    ·    "+issue;
        }

        internal static string Etat(Mandat32 m){
            if(m==null)return Choix("Aucun mandat privé","No private authorization","Keine geheime Genehmigung",
                "Sin autorización privada","Nessuna autorizzazione privata","Sem autorização privada","Brak tajnej zgody",
                "Нет тайного разрешения","Gizli izin yok","비밀 승인 없음","暂无秘密授权","暫無秘密授權");
            string date=L.F("Turn",m.Resolution)+"    ·    ";
            switch(m.Etat){
            case EtatMandat32.Ouvert:
                return Choix("Soutien autorisé","Support authorized","Unterstützung genehmigt","Apoyo autorizado",
                    "Sostegno autorizzato","Apoio autorizado","Zgoda na wsparcie","Поддержка одобрена","Destek onaylandı",
                    "지원 승인됨","已授权支援","已授權支援")+"    ·    "+L.F("Turn",m.Debut)+"   —   "+L.F("Turn",m.Fin);
            case EtatMandat32.Annule:
                return date+Choix("Mandat annulé sans frais","Canceled at no cost","Kostenlos widerrufen","Cancelado sin coste",
                    "Annullato senza costi","Cancelado sem custo","Anulowano bez opłat","Отменено бесплатно",
                    "Ücretsiz iptal edildi","무료로 취소됨","已免费取消","已免費取消");
            case EtatMandat32.Expire:
                return date+Choix("Mandat expiré","Authorization expired","Genehmigung abgelaufen","Autorización caducada",
                    "Autorizzazione scaduta","Autorização expirada","Zgoda wygasła","Срок разрешения истёк","İzin süresi doldu",
                    "승인 만료","授权已过期","授權已過期");
            case EtatMandat32.Suspendu:
                return date+Choix("Conditions modifiées, mandat interrompu sans frais","Conditions changed, authorization ended at no cost",
                    "Bedingungen geändert, Auftrag kostenfrei beendet","Condiciones distintas, autorización cancelada sin coste",
                    "Condizioni cambiate, mandato interrotto senza costi","Condições alteradas, autorização encerrada sem custo",
                    "Zmiana warunków, zgoda cofnięta bez opłat","Условия изменились, поручение отменено без оплаты",
                    "Koşullar değişti, yetki ücretsiz iptal edildi","조건이 달라져 비용 없이 승인이 취소되었습니다","条件已改变，授权终止，未扣费","條件已改變，授權終止，未扣費");
            case EtatMandat32.Forme:
                return date+Choix("Recrue rebelle formée au grade","Rebel recruit trained to rank","Rebell ausgebildet auf Rang",
                    "Recluta rebelde formado hasta el rango","Recluta ribelle addestrata al grado","Recruta rebelde treinado até a patente",
                    "Nowy stopień wyszkolonego buntownika","Новый ранг обученного повстанца","Eğitilen isyancının yeni rütbesi",
                    "훈련받은 반란군 신병의 새 계급","受训叛军新兵的新等级","受訓叛軍新兵的新等級")+" "+m.Grade+"    ·    -20";
            default:
                return date+Choix("Aucune recrue formée, aucun débit","No recruit trained, no charge","Keine Ausbildung, keine Kosten",
                    "Sin formación ni gastos","Nessun addestramento o addebito","Sem treinamento nem cobrança",
                    "Brak szkolenia i opłat","Обучения и списания не было","Eğitim ve ödeme olmadı","훈련 및 지출 없음","未训练新兵，未扣费","未訓練新兵，未扣費");
            }
        }
    }
}
