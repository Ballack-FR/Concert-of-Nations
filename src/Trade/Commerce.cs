namespace Concert {
    static class Commerce136 {
        // Le prix omis (-1) conserve la licence du dossier. Zéro la retire.
        internal static bool Modifie(Lease a,int fee,int share,int price)=>
            fee!=a.Fee || share!=a.Share || price>=0 && price!=a.Price;

        internal static string Modifier=>LibelleGarantie31.Choix(
            "Modifiez au moins une condition de l’offre.",
            "Change at least one term of the offer.",
            "Ändere mindestens eine Bedingung des Angebots.",
            "Cambia al menos una condición de la oferta.",
            "Modifica almeno una condizione dell’offerta.",
            "Altere pelo menos uma condição da oferta.",
            "Zmień co najmniej jeden warunek oferty.",
            "Измените хотя бы одно условие предложения.",
            "Teklifin en az bir koşulunu değiştirin.",
            "제안 조건을 하나 이상 변경하세요.",
            "请至少修改一项提议条件。","請至少修改一項提議條件。");

        internal static string Inchangee=>LibelleGarantie31.Choix(
            "Offre inchangée. Aucun envoi.","Offer unchanged. Nothing to send.",
            "Angebot unverändert. Kein Versand.","Oferta sin cambios. No se enviará.",
            "Offerta invariata. Nessun invio.","Oferta sem alterações. Não será enviada.",
            "Oferta bez zmian. Nie zostanie wysłana.","Предложение не изменено и не будет отправлено.",
            "Teklif değişmedi. Gönderilmeyecek.","변경되지 않은 제안은 보내지 않습니다.",
            "提议未变，不会发送。","提議未變，不會傳送。");

        internal static string Selection=>LibelleGarantie31.Choix(
            "Seules les offres modifiées seront envoyées.",
            "Only changed offers will be sent.",
            "Nur geänderte Angebote werden gesendet.",
            "Solo se enviarán las ofertas modificadas.",
            "Verranno inviate solo le offerte modificate.",
            "Somente as ofertas alteradas serão enviadas.",
            "Tylko zmienione oferty zostaną wysłane.",
            "Будут отправлены только изменённые предложения.",
            "Yalnızca değiştirilen teklifler gönderilecek.",
            "변경된 제안만 보냅니다.","仅发送已修改的提议。","僅傳送已修改的提議。");
    }
}
