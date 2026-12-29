namespace Concert {
    public sealed partial class Plugin {
        static readonly string[] notes132={"Notes de crédit","Credit ratings","Kreditnoten","Calificaciones crediticias","Valutazioni del credito","Notas de crédito","Oceny kredytowe","Кредитные рейтинги","Kredi notları","신용 등급","信用评分","信用評分"};
        static readonly string[] capital132={"Capital","Capital","Kapital","Capital","Capitale","Capital","Kapitał","Капитал","Sermaye","자본","资本","資本"};
        static readonly string[] mesure133={"Note relevée","Recorded rating","Erfasste Note","Nota registrada","Voto registrato","Nota registrada","Zapisana ocena","Известный рейтинг","Kayıtlı not","기록된 등급","已记录的评分","已記錄的評分"};
        static readonly string[] lacune133={"Tours sans relevé","Turns with no record","Runden ohne Daten","Turnos sin datos","Turni senza dati","Turnos sem dados","Tury bez danych","Ходы без данных","Kayıt olmayan turlar","기록이 없는 턴","没有记录的回合","沒有紀錄的回合"};
        static readonly string[] absence133={"Sans relevé","No record","Keine Daten","Sin datos","Nessun dato","Sem dados","Brak danych","Нет данных","Kayıt yok","기록 없음","无记录","無紀錄"};
        static readonly string[] derniers133={"Derniers relevés","Latest records","Letzte Werte","Últimos datos","Ultimi dati","Últimos dados","Ostatnie dane","Свежие данные","Son kayıtlar","최근 기록","最新记录","最新紀錄"};
        static readonly string[] reperes132={
            "Vous pouvez suivre votre note à chaque tour. Les dossiers du Fonds qui vous sont ouverts indiquent la note des autres empires à la date de la demande ou de sa révision acceptée. Les pointillés relient deux relevés entre lesquels la note reste inconnue.",
            "You can track your rating each turn. Other empires’ ratings come only from Fund files you can view, on the turn of a request or an accepted revision. Dotted lines link records. Ratings between them are unknown.",
            "Ihr könnt eure Note jede Runde verfolgen. Die Noten anderer Reiche seht ihr nur in zugänglichen Fondsakten für die Runde des Antrags oder der genehmigten Änderung. Gepunktete Linien verbinden die Werte. Dazwischen ist die Note unbekannt.",
            "Puedes seguir tu nota cada turno. Las de otros imperios solo figuran en los expedientes del Fondo que puedes consultar, en el turno de la solicitud o de su revisión aceptada. Las líneas de puntos unen las notas conocidas. Las intermedias se desconocen.",
            "Puoi seguire il tuo voto ogni turno. I voti degli altri imperi provengono solo dai fascicoli del Fondo a cui hai accesso, al turno della domanda o della revisione accettata. Le linee tratteggiate uniscono i voti noti. Quelli intermedi restano ignoti.",
            "Você pode acompanhar sua nota a cada turno. As notas dos outros impérios vêm apenas dos processos do Fundo que você pode consultar, no turno da solicitação ou da revisão aceita. As linhas pontilhadas ligam as notas conhecidas. As intermediárias são desconhecidas.",
            "Swoją ocenę możesz śledzić co turę. Oceny innych imperiów pochodzą tylko z dostępnych ci akt Funduszu z tury złożenia wniosku lub przyjęcia jego zmiany. Linie kropkowane łączą znane oceny. Oceny pomiędzy nimi są nieznane.",
            "Свой рейтинг можно отслеживать каждый ход. Рейтинги других империй известны только из доступных вам дел Фонда на ход подачи заявки или принятия поправки к ней. Пунктир соединяет известные значения. Рейтинг между ними неизвестен.",
            "Kendi notunuzu her tur izleyebilirsiniz. Diğer imparatorlukların notlarını yalnızca görebildiğiniz Fon dosyalarından, başvurunun yapıldığı veya değişikliğin kabul edildiği tur için öğrenirsiniz. Noktalı çizgiler bilinen notları birleştirir. Aradaki notlar bilinmez.",
            "내 신용 등급은 매 턴 확인할 수 있습니다. 다른 제국의 등급은 열람할 수 있는 기금 문서에서 신청한 턴이나 수정안이 승인된 턴에만 알 수 있습니다. 점선은 확인한 등급을 연결합니다. 그 사이의 등급은 알 수 없습니다.",
            "您可以每回合查看自己的信用评分。其他帝国的评分仅来自您可查阅的基金档案，以提出申请或修订获批的回合为准。虚线连接已知评分，其间的评分未知。",
            "您可以每回合查看自己的信用評分。其他帝國的評分僅來自您可查閱的基金檔案，以提出申請或修訂獲准的回合為準。虛線連接已知評分，其間的評分未知。"};
        static string Mot132(string[] choix)=>choix[EscaleTexte122.Langue(L.Code)];
        static string AideGraphique132()=>Tip16.Card(L.F("Chart15"),L.F("PoolBalance"),Mot132(notes132),Mot132(reperes132));
    }
}
