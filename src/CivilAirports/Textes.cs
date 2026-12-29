using static Concert.LibelleGarantie31;

namespace Concert {
    static partial class Civil128 {
        internal static string Louer=>Choix("Location civile","Civil lease","Zivile Nutzung","Alquiler civil",
            "Affitto civile","Aluguel civil","Najem cywilny","Гражданская аренда","Sivil kiralama","민간 임대","民用租赁","民用租賃");
        internal static string Carte=>Choix(
            "La carte est inaccessible depuis cette vue.","The map is unavailable in this view.",
            "Die Karte ist in dieser Ansicht nicht verfügbar.","El mapa no está disponible en esta vista.",
            "La mappa non è accessibile da questa schermata.","O mapa está indisponível nesta tela.",
            "Mapa jest niedostępna w tym widoku.","В этом режиме карта недоступна.",
            "Bu görünümde haritaya erişilemiyor.","이 화면에서는 지도를 열 수 없습니다.",
            "当前界面无法打开地图。","目前畫面無法開啟地圖。");
        internal static string Terrain=>Choix(
            "Impossible de confirmer que la piste est libre de toute occupation militaire.",
            "It is unclear whether the runway is free of military occupation.",
            "Es ist unklar, ob die Landebahn frei von militärischer Besetzung ist.",
            "No se puede confirmar que la pista esté libre de ocupación militar.",
            "Impossibile confermare che la pista sia libera da occupazione militare.",
            "Não é possível confirmar que a pista esteja livre de ocupação militar.",
            "Nie można potwierdzić, że pas jest wolny od okupacji wojskowej.",
            "Нельзя подтвердить, что полоса свободна от военной оккупации.",
            "Pistin askerî işgal altında olmadığı doğrulanamadı.",
            "활주로가 군사 점령 상태가 아닌지 확인할 수 없습니다.",
            "无法确认跑道未被军事占领。","無法確認跑道未被軍事佔領。");
        internal static string Duree=>Choix("2 à 30 tours","2 to 30 turns","2 bis 30 Runden","De 2 a 30 turnos",
            "Da 2 a 30 turni","De 2 a 30 turnos","Od 2 do 30 tur","От 2 до 30 ходов","2 ila 30 tur","2~30턴","2至30回合","2 至 30 回合");
        static string Entre=>Choix(" à "," to "," bis "," a "," a "," a "," do "," до "," ila ","~","至"," 至 ");
        internal static string PlageLoyer=>L.F("Rent15")+"  0"+Entre+Layout.Integer(100000);
        static string Chantier=>Choix(
            "Choisissez une ville et un terrain visibles. L’hôte doit être en paix avec vous et accepter les travaux.",
            "Choose a visible city and building site in an empire at peace with you. The host must agree.",
            "Wählt eine sichtbare Stadt und einen sichtbaren Bauplatz bei einem Partner im Frieden. Er muss zustimmen.",
            "Elige una ciudad y una casilla edificable visibles en un imperio en paz contigo. Debe aceptar.",
            "Scegli una città e una casella edificabile visibili in un impero in pace con te. Serve il suo consenso.",
            "Escolha uma cidade e um terreno edificável visíveis num império em paz com você. É preciso obter seu consentimento.",
            "Wskaż widoczne miasto i pole pod budowę w państwie, z którym masz pokój. Gospodarz musi się zgodzić.",
            "Выберите видимые город и участок под застройку в империи, с которой вы в мире. Нужно её согласие.",
            "Barış hâlinde olduğunuz bir ülkede görünür bir şehir ve inşa alanı seçin. Ev sahibinin onayı gerekir.",
            "평화 관계인 상대국에서 보이는 도시와 건설 가능한 타일을 선택하세요. 상대국의 동의가 필요합니다.",
            "选择与您和平相处的帝国中可见的城市及可建地块。须征得对方同意。","選擇與您和平相處的帝國中可見的城市及可建地塊。須徵得對方同意。");
        static string Sanctions=>Choix(
            "Les sanctions II ou III bloquent l’accord.","Level II or III sanctions block the agreement.",
            "Sanktionen der Stufe II oder III verhindern das Abkommen.","Las sanciones de nivel II o III impiden el acuerdo.",
            "Le sanzioni di livello II o III bloccano l’accordo.","Sanções de nível II ou III impedem o acordo.",
            "Sankcje II lub III stopnia blokują umowę.","Санкции II или III уровня блокируют соглашение.",
            "II veya III düzeyinde yaptırımlar anlaşmayı engeller.","II 또는 III단계 제재 시 협정을 맺을 수 없습니다.",
            "II级或III级制裁会阻止协议。","II 級或 III 級制裁會阻止協議。");
        static string Paiement=>Choix(
            "Chacun paie sa part en une fois. Le constructeur fournit la population, l’influence et les ressources nécessaires.",
            "Each side pays its share once. The builder supplies any required population, influence and resources.",
            "Jede Seite zahlt ihren Anteil einmal. Der Bauherr stellt nötige Bevölkerung, Einfluss und Ressourcen.",
            "Cada parte paga su cuota una vez. El constructor aporta la población, la influencia y los recursos necesarios.",
            "Ciascuno paga la propria quota una volta. Il costruttore fornisce popolazione, influenza e risorse richieste.",
            "Cada parte paga sua cota uma única vez. O construtor fornece a população, a influência e os recursos necessários.",
            "Każda strona płaci raz. Budowniczy zapewnia wymaganą ludność, wpływy i zasoby.",
            "Каждая сторона платит свою долю один раз. Строитель предоставляет население, влияние и ресурсы.",
            "Her taraf payını bir defada öder. İnşaatçı gereken nüfusu, nüfuzu ve kaynakları sağlar.",
            "각자 분담금을 한 번만 냅니다. 필요한 인구, 영향력 및 자원은 건설국이 제공합니다.",
            "双方一次性付清各自份额。建造方提供所需人口、影响力和资源。","雙方一次付清各自份額。建造方提供所需人口、影響力與資源。");
        static string Ouverture=>Choix(
            "Dès l’ouverture, le constructeur peut emprunter la piste. L’hôte garde l’aéroport sans acquérir la technologie.",
            "The builder gets transit at this airport when it opens. The host keeps the airport without gaining the technology.",
            "Der Bauherr erhält ab Eröffnung den Transit für diesen Flughafen. Der Gastgeber behält ihn ohne Technologietransfer.",
            "El constructor obtiene tránsito por esta pista al abrirse. El anfitrión conserva el aeropuerto sin recibir la tecnología.",
            "Il costruttore ottiene il transito su questa pista all’apertura. L’ospitante mantiene l’aeroporto senza acquisire la tecnologia.",
            "O construtor ganha trânsito nesta pista na abertura. O anfitrião mantém o aeroporto sem receber a tecnologia.",
            "Od otwarcia budowniczy ma prawo tranzytu na tym lotnisku. Gospodarz zachowuje lotnisko bez przejęcia technologii.",
            "С открытия строитель получает транзит через этот аэропорт. Хозяин сохраняет аэропорт без передачи технологии.",
            "İnşaatçı bu pist açıldığında geçiş hakkı kazanır. Havalimanı ev sahibinde kalır, teknoloji aktarılmaz.",
            "건설국은 개항 즉시 이 공항을 통행할 수 있습니다. 유치국은 공항을 소유하지만 기술은 이전되지 않습니다.",
            "启用后建造方即可经此机场通行。东道国保留机场，但不会获得科技。","啟用後建造方即可經此機場通行。地主國保留機場，但不會獲得科技。");
        static string Tarif=>Choix(
            "Le visiteur paie l’hôte chaque tour dès la signature. Les deux empires peuvent convenir d’un accès gratuit.",
            "If the host agrees, the visitor pays the host each turn from signing. Zero rent means free access.",
            "Stimmt der Gastgeber zu, zahlt ihm der Gast ab Unterzeichnung jede Runde Miete. Bei null ist der Zugang kostenlos.",
            "Si el anfitrión acepta, el visitante le paga cada turno desde la firma. Con alquiler cero, el acceso es gratuito.",
            "Se l’ospitante accetta, il visitatore lo paga ogni turno dalla firma. Canone zero per l’accesso gratuito.",
            "Se o anfitrião aceitar, o visitante paga a ele a cada turno desde a assinatura. Aluguel zero dá acesso grátis.",
            "Za zgodą gospodarza odwiedzający płaci mu co turę od podpisania umowy. Zerowy czynsz oznacza darmowy dostęp.",
            "При согласии хозяина гость платит ему каждый ход с подписания. При нулевой аренде доступ бесплатный.",
            "Ev sahibi kabul ederse ziyaretçi imzadan itibaren her tur kira öder. Kira sıfırsa erişim ücretsizdir.",
            "유치국이 동의하면 방문국이 서명한 턴부터 매 턴 유치국에 임대료를 냅니다. 임대료가 0이면 무료입니다.",
            "东道国同意后，来访方从签署当回合起每回合支付租金。租金为零即免费通行。","地主國同意後，訪客自簽署當回合起每回合支付租金。租金為零即可免費通行。");
    }
}
