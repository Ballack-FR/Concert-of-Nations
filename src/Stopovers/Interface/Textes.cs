using System;
using Etape122=ConcertStopovers.Natif.Phase;

namespace Concert {
    // L.Languages : français, anglais, allemand, espagnol, italien, portugais, polonais,
    // russe, turc, coréen, chinois simplifié et traditionnel. Les textes partagés restent dans L.
    static class EscaleTexte122 {
        internal static int Langue(string code){
            int rang=Array.IndexOf(L.Languages,code);
            return rang<0 || rang>=12?1:rang;
        }
        static string Lire(string[] textes)=>textes[Langue(L.Code)];
        internal static string Etat(VueEscale122 vue,int who){
            if(vue?.Offre==null)return L.F("AirRead151");
            if(vue.Phase==Etape122.Fini)return vue.Refusee?Refusee:Fini;
            if(vue.AttentePiste)return Attente;
            switch(vue.Phase){
                case Etape122.Offre:return vue.Repondant==who?(vue.ContreOffre?L.F("A054"):Repondre):L.F("H019");
                case Etape122.Reserve:return Reserve;
                case Etape122.Aller:return Aller;
                case Etape122.Stationne:return Stationne;
                case Etape122.Repli:return Repli;
                case Etape122.Retour:return Retour;
                default:return Gel;
            }
        }
        internal static string Civil=>Lire(Civil122);
        static readonly string[] Civil122={
            "Financer un aéroport civil","Fund a civilian airport","Zivilflughafen finanzieren",
            "Financiar un aeropuerto civil","Finanzia un aeroporto civile","Financiar um aeroporto civil",
            "Sfinansuj lotnisko cywilne","Построить гражданский аэропорт","Sivil havalimanını finanse et",
            "민간 공항 건설 지원","资助民用机场","資助民用機場"
        };
        internal static string Existant=>Lire(Existant122);
        static readonly string[] Existant122={
            "Stationner sur un aérodrome existant","Station at an existing airfield","Auf vorhandenem Flugplatz stationieren",
            "Usar un aeródromo existente","Usa un aeroporto militare esistente","Usar um aeródromo existente",
            "Stacjonuj na istniejącym lotnisku","Разместить на действующем аэродроме","Mevcut hava üssüne konuşlan",
            "기존 비행장에 주둔","驻扎在现有军用机场","駐紮在現有軍用機場"
        };
        internal static string Titre=>Lire(Titre122);
        static readonly string[] Titre122={
            "Escale militaire","Military stopover","Militärischer Zwischenstopp",
            "Escala militar","Scalo militare","Escala militar",
            "Postój wojskowy","Военная стоянка","Askerî mola",
            "군용기 기착","军机经停","軍機經停"
        };
        internal static string Pistes=>Lire(Pistes122);
        static readonly string[] Pistes122={
            "Choisir les pistes","Choose airfields","Flugplätze auswählen",
            "Elegir aeródromos","Scegli gli aeroporti","Escolher aeródromos",
            "Wybierz lotniska","Выберите аэродромы","Havaalanlarını seç",
            "비행장 선택","选择机场","選擇機場"
        };
        internal static string Depart=>Lire(Depart122);
        static readonly string[] Depart122={
            "Départ","Departure","Abflug",
            "Salida","Partenza","Partida",
            "Odlot","Вылет","Kalkış",
            "출발지","出发地","出發地"
        };
        internal static string Accueil=>Lire(Accueil122);
        static readonly string[] Accueil122={
            "Accueil","Destination","Ziel",
            "Destino","Destinazione","Destino",
            "Cel","Прибытие","Varış",
            "도착지","目的地","目的地"
        };
        internal static string Aucun=>Lire(Aucun122);
        static readonly string[] Aucun122={
            "Aucune piste d’accueil disponible","No host airfield available","Kein Zielflugplatz verfügbar",
            "No hay aeródromos de destino disponibles","Nessun aeroporto di destinazione disponibile","Nenhum aeródromo de destino disponível",
            "Brak dostępnych lotnisk docelowych","Нет доступных аэродромов для приёма","Uygun bir varış havaalanı yok",
            "이용 가능한 도착 비행장 없음","暂无可用的接待机场","暫無可用的接待機場"
        };
        internal static string Besoin=>Lire(Besoin122);
        static readonly string[] Besoin122={
            "Il faut une escadrille mobile et une piste militaire libre, visible et à portée chez un empire en paix.","You need a mobile squadron and a free, visible airfield in range in an empire at peace with you.","Nötig sind eine mobile Staffel und ein freier, sichtbarer Flugplatz in Reichweite bei Frieden.",
            "Necesitas una escuadrilla móvil y una pista militar libre, visible y a tu alcance en un imperio en paz.","Servono una squadriglia mobile e una pista libera, visibile e a portata in un impero in pace.","É preciso um esquadrão móvel e uma pista militar livre, visível e ao alcance em um império em paz.",
            "Potrzebujesz mobilnej eskadry i wolnego, widocznego lotniska w zasięgu w pokojowym imperium.","Нужна готовая к вылету эскадрилья и видимый свободный аэродром в радиусе полёта в мирной державе.","Hareketli bir filo ve barış hâlindeki bir devlette menzil içinde görünür, boş bir pist gerekir.",
            "이동 가능한 비행대와 평화 관계인 제국 내 비행 거리 안에 보이는 빈 군용 활주로가 필요합니다.","需要一支可移动的飞行中队，以及与我方和平相处的帝国境内一条在航程内、可见且空闲的军用跑道。","需要一支可移動的飛行中隊，以及與我方和平相處的帝國境內一條在航程內、可見且空閒的軍用跑道。"
        };
        internal static string Regle=>Lire(Regle122);
        static readonly string[] Regle122={
            "Toute l’escadrille se déplace. Les deux pistes restent réservées jusqu’au retour.","The entire squadron moves. Both airfields remain reserved until it returns.","Die ganze Staffel verlegt. Beide Flugplätze bleiben bis zur Rückkehr reserviert.",
            "Se traslada la escuadrilla entera. Ambas pistas quedan reservadas hasta su regreso.","Si sposta l’intera squadriglia. Entrambe le piste restano riservate fino al rientro.","O esquadrão inteiro se desloca. As duas pistas ficam reservadas até o retorno.",
            "Leci cała eskadra. Oba lotniska pozostaną zarezerwowane do jej powrotu.","Вылетает вся эскадрилья. Оба аэродрома заняты до её возвращения.","Tüm filo uçar. Her iki pist de dönüşe kadar ayrılır.",
            "비행대 전체가 이동하며 복귀할 때까지 두 활주로가 모두 예약됩니다.","整个飞行中队一同转场。两条跑道都将保留至中队返回。","整個飛行中隊一同轉場。兩條跑道都將保留至中隊返回。"
        };
        internal static string Limites=>Lire(Limites122);
        static readonly string[] Limites122={
            "Les avions restent au visiteur. Ni frappe ni patrouille. Si la piste de départ est perdue, l’escadrille attend une piste nationale libre à portée.",
            "The visitor keeps control. No strikes or patrols. If the home airfield is lost, the squadron waits for a free domestic airfield in range.",
            "Die Flugzeuge bleiben beim Gast. Keine Angriffe oder Patrouillen. Bei Verlust des Heimatflugplatzes wartet die Staffel auf einen freien eigenen Platz in Reichweite.",
            "Los aviones siguen siendo del visitante. Sin ataques ni patrullas. Si se pierde la base de origen, la escuadrilla espera una base propia libre a su alcance.",
            "Gli aerei restano al visitatore. Niente attacchi o pattuglie. Se perde la base, la squadriglia attende una base nazionale libera nel suo raggio.",
            "Os aviões continuam com o visitante. Sem ataques ou patrulhas. Se perder a base de origem, o esquadrão aguarda uma base nacional livre ao alcance.",
            "Samoloty pozostają u gościa. Bez ataków i patroli. Po utracie bazy eskadra czeka na wolne własne lotnisko w zasięgu.",
            "Самолёты остаются у гостя. Удары и патрулирование запрещены. Если база потеряна, эскадрилья ждёт свободного аэродрома своей державы в пределах дальности полёта.",
            "Uçaklar konuğa aittir. Saldırı ve devriye yapılamaz. Ana üs kaybedilirse filo menzil içinde kendi ülkesine ait boş bir pist bekler.",
            "항공기의 소유권은 방문 제국에 있습니다. 공습과 순찰은 불가합니다. 출발 비행장 상실 시 비행대는 항속 거리 내 자국 비행장에 자리가 날 때까지 대기합니다.",
            "飞机仍归来访帝国所有。不能进行空袭或巡逻。若失去出发机场，中队将等待航程内有空位的本国机场。",
            "飛機仍歸來訪帝國所有。不能進行空襲或巡邏。若失去出發機場，中隊將等待航程內有空位的本國機場。"
        };
        internal static string Incompatible=>Lire(Incompatible122);
        static readonly string[] Incompatible122={
            "Cette sauvegarde ne permet pas de nouvelles escales.","New stopovers are unavailable in this save.","Dieser Spielstand lässt keine neuen Zwischenstopps zu.",
            "Esta partida guardada no permite nuevas escalas.","Questo salvataggio non consente nuovi scali.","Esta partida salva não permite novas escalas.",
            "Ten zapis nie pozwala na nowe postoje.","В этом сохранении нельзя согласовать новые стоянки.","Bu kayıt yeni molalara izin vermiyor.",
            "이 저장 파일에서는 새 기착을 요청할 수 없습니다.","此存档不支持新的军机经停。","此存檔不支援新的軍機經停。"
        };
        internal static string DureeIA=>Lire(DureeIA122);
        static readonly string[] DureeIA122={
            "L’hôte peut proposer une autre durée. Une seule contre-offre est possible.",
            "The host may suggest a different duration. Only one counteroffer is allowed.",
            "Der Gastgeber kann einmal eine andere Dauer vorschlagen.",
            "El anfitrión puede proponer otra duración una sola vez.",
            "L’ospite può proporre una durata diversa una sola volta.",
            "O anfitrião pode propor outra duração uma única vez.",
            "Gospodarz może raz zaproponować inny czas pobytu.",
            "Принимающая сторона может один раз предложить другой срок.",
            "Ev sahibi bir kez farklı bir süre önerebilir.",
            "주둔을 허용하는 측이 한 번만 다른 기간을 제안할 수 있습니다.",
            "东道国可以提出一次不同的驻扎期限。","地主國可以提出一次不同的駐紮期限。"
        };
        internal static string Rappel=>Lire(Rappel122);
        static readonly string[] Rappel122={
            "Demander le retour","Request return","Rückkehr anfordern",
            "Solicitar el regreso","Richiedi il rientro","Solicitar retorno",
            "Poproś o powrót","Запросить возврат","Dönüş iste",
            "복귀 요청","请求返航","請求返航"
        };
        internal static string Repondre=>Lire(Repondre122);
        static readonly string[] Repondre122={
            "Réponse attendue","Your reply is due","Antwort ausstehend",
            "Se espera tu respuesta","Risposta richiesta","Aguardando sua resposta",
            "Oczekiwanie na odpowiedź","Требуется ваш ответ","Yanıtın bekleniyor",
            "답변 필요","等待你的答复","等待你的答覆"
        };
        internal static string Reserve=>Lire(Reserve122);
        static readonly string[] Reserve122={
            "Pistes réservées","Airfields reserved","Flugplätze reserviert",
            "Pistas reservadas","Piste riservate","Pistas reservadas",
            "Lotniska zarezerwowane","Аэродромы зарезервированы","Pistler ayrıldı",
            "활주로 예약됨","跑道已预留","跑道已預留"
        };
        internal static string Aller=>Lire(Aller122);
        static readonly string[] Aller122={
            "Vol aller en cours","Outbound flight","Hinflug",
            "Vuelo de ida","Volo di andata","Voo de ida",
            "Lot do celu","Перелёт в пункт назначения","Gidiş uçuşu",
            "목적지로 비행 중","正在飞往目的地","正在飛往目的地"
        };
        internal static string Stationne=>Lire(Stationne122);
        static readonly string[] Stationne122={
            "Escadrille sur place","Squadron stationed","Staffel vor Ort",
            "Escuadrilla en destino","Squadriglia sul posto","Esquadrão no destino",
            "Eskadra na miejscu","Эскадрилья на месте","Filo varış noktasında",
            "비행대 주둔 중","飞行中队已进驻","飛行中隊已進駐"
        };
        internal static string Repli=>Lire(Repli122);
        static readonly string[] Repli122={
            "Retour demandé","Return requested","Rückkehr angefordert",
            "Regreso solicitado","Rientro richiesto","Retorno solicitado",
            "Poproszono o powrót","Запрошено возвращение","Dönüş istendi",
            "복귀 요청됨","已请求返航","已請求返航"
        };
        internal static string Attente=>Lire(Attente122);
        static readonly string[] Attente122={
            "En attente d’une piste de retour","Awaiting a return airfield","Warten auf einen Rückflugplatz",
            "Se espera una pista de regreso","In attesa di una pista di rientro","Aguardando pista de retorno",
            "Oczekiwanie na lotnisko powrotne","Ожидание аэродрома для возврата","Dönüş pisti bekleniyor",
            "복귀 활주로 대기 중","等待返航跑道","等待返航跑道"
        };
        internal static string Retour=>Lire(Retour122);
        static readonly string[] Retour122={
            "Vol de retour en cours","Return flight","Rückflug",
            "Vuelo de regreso","Volo di ritorno","Voo de retorno",
            "Lot powrotny","Обратный перелёт","Dönüş uçuşu",
            "복귀 비행 중","正在返航","正在返航"
        };
        internal static string Fini=>Lire(Fini122);
        static readonly string[] Fini122={
            "Escale terminée","Stopover ended","Zwischenstopp beendet",
            "Escala finalizada","Scalo concluso","Escala encerrada",
            "Postój zakończony","Стоянка завершена","Mola bitti",
            "기착 종료","经停已结束","經停已結束"
        };
        internal static string Refusee=>Lire(Refusee122);
        static readonly string[] Refusee122={
            "Escale refusée","Stopover refused","Zwischenstopp abgelehnt",
            "Escala rechazada","Scalo rifiutato","Escala recusada",
            "Odmowa postoju","Отказ в стоянке","Mola reddedildi",
            "기착 거절됨","经停申请被拒","經停申請遭拒"
        };
        internal static string Gel=>Lire(Gel122);
        static readonly string[] Gel122={
            "Vol suspendu","Flight suspended","Flug ausgesetzt",
            "Vuelo suspendido","Volo sospeso","Voo suspenso",
            "Lot zawieszony","Полёт приостановлен","Uçuş askıda",
            "비행 중단","飞行暂停","飛行暫停"
        };
    }
}
