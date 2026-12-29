namespace Concert {
    static class ProjetTexte29 {
        static string Lire(string[] textes)=>textes[EscaleTexte122.Langue(L.Code)];
        internal static string Titre=>Lire(titres);
        internal static string Note=>Lire(notes);
        internal static string Aide=>Titre+"\n"+Note+"\n"+Lire(regles)+"\n"+Lire(partage);
        internal static string Aucun=>Lire(vides);
        internal static string Livre=>Lire(livres);
        static readonly string[] titres={
            "Financer un aérodrome militaire","Fund a military airfield","Militärflugplatz finanzieren",
            "Financiar un aeródromo militar","Finanzia un aeroporto militare","Financiar um aeródromo militar",
            "Sfinansuj lotnisko wojskowe","Построить военный аэродром","Askerî havaalanını finanse et",
            "군용 비행장 건설 지원","资助军用机场","資助軍用機場"
        };
        static readonly string[] notes={
            "La piste reste à l’hôte. L’escale se négocie à part.","The host owns the airfield. Negotiate stopovers separately.",
            "Der Platz gehört dem Gastgeber. Stationierung separat vereinbaren.",
            "La pista es del anfitrión. La escala se negocia aparte.","La pista è del paese ospitante. Scalo da concordare a parte.",
            "A pista é do anfitrião. A escala é negociada à parte.","Lotnisko należy do gospodarza. Postój wymaga osobnej umowy.",
            "Аэродром получит хозяин. Стоянка по отдельному договору.","Pist ev sahibinindir. Konuşlanma ayrı görüşülür.",
            "비행장은 유치국 소유이며 주둔은 별도 협정이 필요합니다.","机场归东道国所有，驻扎需另行协商。","機場歸地主國所有，駐紮需另行協商。"
        };
        static readonly string[] regles={
            "Les deux pays doivent maîtriser la technologie. L’hôte a trois tours pour accepter le devis.",
            "Both sides need the technology. The host has three turns to accept the quote.",
            "Beide Seiten brauchen die Technologie. Der Gastgeber hat drei Runden Zeit zur Annahme.",
            "Ambos necesitan la tecnología. El anfitrión tiene tres turnos para aceptar el presupuesto.",
            "La tecnologia serve a entrambi. Il paese ospitante ha tre turni per accettare il preventivo.",
            "Ambos precisam da tecnologia. O anfitrião tem três turnos para aceitar o orçamento.",
            "Obie strony muszą znać technologię. Gospodarz ma trzy tury na przyjęcie oferty.",
            "Технология нужна обеим сторонам. У хозяина три хода на принятие сметы.",
            "İki taraf da teknolojiye sahip olmalı. Ev sahibinin teklifi kabul etmek için üç turu var.",
            "양국 모두 기술이 필요합니다. 유치국은 3턴 안에 견적을 승인해야 합니다.",
            "两国均需掌握技术。东道国须在三回合内接受报价。","兩國均需掌握技術。地主國須在三回合內接受報價。"
        };
        static readonly string[] partage={
            "Seul le prix en argent se partage. Le constructeur fournit la population et l’influence éventuelles.",
            "Only the money cost is shared. The builder provides any population and influence required.",
            "Nur die Geldkosten werden geteilt. Der Bauherr stellt bei Bedarf Bevölkerung und Einfluss.",
            "Solo se reparte el precio en dinero. El constructor aporta la población y la influencia necesarias.",
            "Si divide solo il costo in denaro. Il costruttore fornisce la popolazione e l’influenza necessarie.",
            "Apenas o custo em dinheiro é dividido. O construtor fornece a população e a influência necessárias.",
            "Dzielone są tylko koszty pieniężne. Wymaganą ludność i wpływy zapewnia budowniczy.",
            "Делятся только денежные расходы. Население и влияние при необходимости даёт застройщик.",
            "Yalnızca para maliyeti paylaşılır. Gerekli nüfusu ve nüfuzu inşaatı üstlenen taraf sağlar.",
            "자금만 분담합니다. 필요한 인구와 영향력은 건설국이 부담합니다.",
            "双方仅分摊资金，所需人口和影响力由建设方提供。","雙方僅分攤資金，所需人口和影響力由建設方提供。"
        };
        static readonly string[] vides={
            "Aucun site militaire visible et constructible","No visible, eligible military sites","Kein sichtbarer, geeigneter Bauplatz",
            "No hay terrenos militares aptos a la vista","Nessun sito militare visibile e idoneo","Nenhum local militar visível e apto",
            "Brak widocznych terenów pod lotnisko","Нет видимых подходящих участков","Görünür ve uygun askerî saha yok",
            "건설 가능한 군사 부지가 보이지 않습니다","没有可见且可建设的军事用地","沒有可見且可建設的軍事用地"
        };
        static readonly string[] livres={
            "Aérodrome livré","Airfield delivered","Flugplatz übergeben","Aeródromo entregado","Aeroporto consegnato",
            "Aeródromo entregue","Lotnisko oddane","Аэродром построен","Havaalanı teslim edildi","비행장 완공","机场已交付","機場已交付"
        };
    }
}
