using static Concert.LibelleGarantie31;

namespace Concert {
    enum BlocageCivil129 { Aucun, Carte, Occupation, Piste, Chantier, Location, Financement, PretClos, Devis, Pret, Indisponible139c }

    static class Civil129 {
        internal static string Motif(BlocageCivil129 motif){
            switch(motif){
                case BlocageCivil129.Aucun:return null;
                case BlocageCivil129.Indisponible139c:return MotifMine139.Texte(BlocageMine139.Indisponible);
                case BlocageCivil129.Carte:return L.F("AirRead151");
                case BlocageCivil129.Devis:return Choix(
                    "Le site ou le devis a changé. Il faut une nouvelle proposition.",
                    "The site or quote has changed. A new offer is required.",
                    "Standort oder Kosten geändert. Ein neues Angebot ist nötig.",
                    "El lugar o el coste ha cambiado. Hace falta otra oferta.",
                    "Sito o preventivo cambiato. Serve una nuova proposta.",
                    "O local ou o custo mudou. É preciso fazer uma nova oferta.",
                    "Zmiana miejsca lub kosztów wymaga nowej oferty.",
                    "Место или смета изменились. Нужно новое предложение.",
                    "Konum veya bedel değişti. Yeni teklif gerekiyor.",
                    "부지나 견적이 변경되어 새 제안이 필요합니다.",
                    "地块或报价已变更，需要重新提议。","地塊或報價已變更，需要重新提議。");
                case BlocageCivil129.Occupation:return Civil128.Terrain;
                case BlocageCivil129.Piste:return Choix(
                    "La piste ne remplit plus les conditions de location.",
                    "The runway no longer qualifies for this lease.",
                    "Die Landebahn erfüllt die Mietbedingungen nicht mehr.",
                    "La pista ya no cumple las condiciones de alquiler.",
                    "La pista non soddisfa più le condizioni per l’affitto.",
                    "A pista não atende mais às condições de aluguel.",
                    "Pas startowy nie spełnia już warunków najmu.",
                    "Полоса больше не соответствует условиям аренды.",
                    "Pist artık kiralama koşullarını karşılamıyor.",
                    "활주로가 더 이상 임대 조건을 충족하지 않습니다.",
                    "跑道已不符合租赁条件。","跑道已不符合租賃條件。");
                case BlocageCivil129.Chantier:return Choix(
                    "Dès le niveau II, les sanctions bloquent le chantier.",
                    "Sanctions at level II or higher block construction.",
                    "Ab Stufe II verhindern Sanktionen den Bau.",
                    "Las sanciones de nivel II o superior impiden la obra.",
                    "Dal livello II le sanzioni bloccano i lavori.",
                    "Sanções de nível II ou superior impedem a obra.",
                    "Sankcje od poziomu II blokują budowę.",
                    "Санкции уровня II и выше запрещают строительство.",
                    "II. seviye ve üstü yaptırımlar inşaatı engeller.",
                    "II단계 이상의 제재로 건설할 수 없습니다.",
                    "II 级及以上制裁禁止施工。","II 級以上的制裁禁止施工。");
                case BlocageCivil129.Location:return Choix(
                    "Dès le niveau II, les sanctions empêchent de louer la piste.",
                    "Sanctions at level II or higher prevent leasing the runway.",
                    "Ab Stufe II verhindern Sanktionen die Miete der Landebahn.",
                    "Las sanciones de nivel II o superior impiden alquilar la pista.",
                    "Dal livello II le sanzioni impediscono di affittare la pista.",
                    "Sanções de nível II ou superior impedem o aluguel da pista.",
                    "Sankcje od poziomu II uniemożliwiają najem pasa.",
                    "Санкции уровня II и выше запрещают аренду полосы.",
                    "II. seviye ve üstü yaptırımlar pist kiralamayı engeller.",
                    "II단계 이상의 제재로 활주로를 임대할 수 없습니다.",
                    "II 级及以上制裁禁止租赁跑道。","II 級以上的制裁禁止租賃跑道。");
                case BlocageCivil129.Financement:return Choix(
                    "Les sanctions de niveau I bloquent la location liée au prêt.",
                    "Level I sanctions block the lease linked to this loan.",
                    "Sanktionen der Stufe I verhindern die an den Kredit gebundene Miete.",
                    "Las sanciones de nivel I impiden el alquiler vinculado al préstamo.",
                    "Le sanzioni di livello I bloccano l’affitto legato al prestito.",
                    "As sanções de nível I impedem o aluguel vinculado ao empréstimo.",
                    "Sankcje poziomu I blokują najem powiązany z pożyczką.",
                    "Санкции уровня I запрещают аренду, связанную с займом.",
                    "I. seviye yaptırımlar krediye bağlı kiralamayı engeller.",
                    "I단계 제재로 대출에 연계된 임대를 체결할 수 없습니다.",
                    "I 级制裁禁止签订与贷款挂钩的租约。","I 級制裁禁止簽訂與貸款掛鉤的租約。");
                case BlocageCivil129.PretClos:return Choix(
                    "Le prêt lié à cette location n’est plus en cours.",
                    "The loan linked to this lease is no longer active.",
                    "Der mit dieser Miete verknüpfte Kredit ist nicht mehr aktiv.",
                    "El préstamo vinculado al alquiler ya no está vigente.",
                    "Il prestito legato all’affitto non è più attivo.",
                    "O empréstimo vinculado ao aluguel não está mais ativo.",
                    "Pożyczka powiązana z najmem nie jest już aktywna.",
                    "Связанный с арендой заём больше не действует.",
                    "Bu kiralamaya bağlı kredi artık etkin değil.",
                    "이 임대에 연계된 대출이 더 이상 유효하지 않습니다.",
                    "与租约挂钩的贷款已失效。","與租約掛鉤的貸款已失效。");
                default:return Choix(
                    "Ce prêt ne peut plus être lié à la location.",
                    "This loan can no longer be linked to the lease.",
                    "Dieser Kredit kann nicht mehr mit der Miete verknüpft werden.",
                    "Este préstamo ya no se puede vincular al alquiler.",
                    "Il prestito non può più essere associato all’affitto.",
                    "Este empréstimo não pode mais ser vinculado ao aluguel.",
                    "Tej pożyczki nie można już powiązać z najmem.",
                    "Этот заём больше нельзя связать с арендой.",
                    "Bu kredi artık kiralamaya bağlanamaz.",
                    "이 대출을 더 이상 임대에 연계할 수 없습니다.",
                    "这笔贷款已无法与租约挂钩。","這筆貸款已無法與租約掛鉤。");
            }
        }
    }
}
