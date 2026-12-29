using static Concert.LibelleGarantie31;

namespace Concert {
    static class Conseil135 {
        internal static string Aide(string titre,int horizon,bool programme){
            string calcul=string.Format(L.Culture,Choix(
                "Le Fonds projette votre solde sur {0} tours en tenant compte des échéances et d’une marge de sécurité.",
                "The Fund projects your balance over {0} turns, allowing for payments due and a safety margin.",
                "Der Fonds schätzt euren Kontostand für {0} Runden unter Berücksichtigung fälliger Zahlungen und einer Sicherheitsreserve.",
                "El Fondo proyecta tu saldo a {0} turnos teniendo en cuenta los vencimientos y un margen de seguridad.",
                "Il Fondo stima il saldo su {0} turni, tenendo conto delle scadenze e di un margine di sicurezza.",
                "O Fundo projeta seu saldo por {0} turnos, considerando os vencimentos e uma margem de segurança.",
                "Fundusz prognozuje saldo na {0} tur, uwzględniając należne płatności i margines bezpieczeństwa.",
                "Фонд прогнозирует ваш баланс на {0} ходов с учётом предстоящих платежей и запаса средств.",
                "Fon, vadesi gelen ödemeleri ve güvenlik payını dikkate alarak {0} turluk bakiye tahmini yapar.",
                "기금은 납부 기한과 안전 여유분을 반영해 향후 {0}턴의 잔액을 예측합니다.",
                "基金会考虑到期款项和安全余量，预测您未来{0}回合的余额。",
                "基金會考量到期款項及安全餘額，預估您未來{0}回合的餘額。"),horizon);
            string total=programme?Choix(
                "Ce montant couvre les 3 tranches du programme.",
                "This is the total for all 3 programme instalments.",
                "Dieser Betrag umfasst alle 3 Tranchen des Programms.",
                "Es el total de los 3 tramos del programa.",
                "È il totale delle 3 tranche del programma.",
                "É o total das 3 parcelas do programa.",
                "To łączna kwota 3 transz programu.",
                "Это общая сумма 3 траншей программы.",
                "Bu tutar programın 3 diliminin toplamıdır.",
                "프로그램의 3회 지급액을 합한 금액입니다.",
                "此金额是计划中3笔拨款的总额。","此金額為計畫中3筆撥款的總額。"):null;
            string effet=Choix(
                "Un clic remplit le champ sans envoi. Vous pouvez modifier le montant.",
                "Click to fill in the amount. You can edit it before sending.",
                "Ein Klick trägt den Betrag ein. Ihr könnt ihn vor dem Senden ändern.",
                "Haz clic para rellenar el importe. Puedes cambiarlo antes de enviarlo.",
                "Fai clic per inserire la cifra. Puoi modificarla prima dell’invio.",
                "Clique para preencher o valor. Você pode alterá-lo antes de enviar.",
                "Kliknij, aby wpisać kwotę. Możesz ją zmienić przed wysłaniem.",
                "Нажмите, чтобы ввести сумму. До отправки её можно изменить.",
                "Tutarı girmek için tıklayın. Göndermeden önce değiştirebilirsiniz.",
                "클릭하면 금액이 입력됩니다. 보내기 전에 수정할 수 있습니다.",
                "点击即可填入金额，提交前仍可修改。","點選即可填入金額，送出前仍可修改。");
            return Tip16.Card(titre,calcul,null,total,L.F("TooltipEffect16"),effet);
        }
    }
}
