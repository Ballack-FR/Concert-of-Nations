using static Concert.LibelleGarantie31;
using Lib=Concert.LibelleVolet32;
namespace Concert {
    static class Mandat39 {
        internal static string Mission=>Choix("Manipuler une ville","Manipulate a city","Stadt manipulieren","Manipular una ciudad","Manipolare una città","Manipular uma cidade","Manipulacja w mieście","Манипуляция в городе","Şehri manipüle et","도시 조작","操纵城市","操縱城市");
        internal static string Agent=>Choix("1 agent","1 agent","1 Agent","1 agente","1 agente","1 agente","1 agent","1 агент","1 ajan","요원 1명","1 名间谍","1 名間諜");
        internal static string MissionUnique=>Choix("Prochaine mission admissible","Next eligible mission","Nächste zulässige Mission","Próxima misión válida","Prossima missione valida","Próxima missão válida","Następna kwalifikująca się misja","Следующая подходящая миссия","Sonraki uygun görev","다음 유효 임무","下一次符合条件的任务","下一次符合條件的任務");
        internal static string Paiement=>Choix("Paiement si une recrue gagne un grade","Pay if a recruit gains a rank","Zahlung bei Beförderung eines Rekruten","Pago si asciende un recluta","Pagamento se una recluta sale di grado","Pague se um recruta subir de patente","Zapłata za awans rekruta","Оплата при повышении новобранца","Acemi terfi ederse ödeme","신병 승급 시 지불","新兵晋升后付款","新兵晉升後付款");
        internal static string Risque=>Choix("Un agent repéré peut révéler votre soutien.","A detected agent can expose your support.","Ein entdeckter Agent kann deine Hilfe verraten.","Un agente descubierto puede revelar tu apoyo.","Un agente scoperto può rivelare il tuo aiuto.","Um agente detectado pode revelar seu apoio.","Wykryty agent może ujawnić twoją pomoc.","Обнаружение агента может раскрыть поддержку.","Yakalanan ajan desteğini açığa çıkarabilir.","요원 발각 시 지원이 드러날 수 있습니다.","间谍被发现可能暴露援助。","間諜被發現可能暴露援助。");
        internal static string AideMission=>Tip16.Card(Mission,Lib.Mission);
        internal static string AideDuree=>Tip16.Card(Lib.Mandat33,Lib.Portee.Replace("12",Tip16.Strong("12")));
        internal static string AidePrix=>Tip16.Card(L.F("TooltipCost16"),Lib.Prix.Replace("20",Tip16.Gold("20")));
    }
}
