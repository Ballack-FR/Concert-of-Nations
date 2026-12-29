using System;

namespace Concert {
    static class PoidsScrutin140 {
        static readonly string[] regle={
            "L’emprunteur ne vote pas. Le calcul utilise les parts des électeurs à l’ouverture du scrutin.",
            "The borrower has no vote. The calculation uses voters’ shares when the ballot opened.",
            "Der Kreditnehmer stimmt nicht ab. Es zählen die Anteile der Stimmberechtigten bei Beginn der Abstimmung.",
            "El solicitante no vota. Se usan las participaciones de los electores al abrirse la votación.",
            "Il richiedente non vota. Contano le quote degli elettori all’apertura del voto.",
            "Quem pede o empréstimo não vota. Valem as cotas dos eleitores no início da votação.",
            "Pożyczkobiorca nie głosuje. Liczą się udziały uprawnionych z chwili rozpoczęcia głosowania.",
            "Заёмщик не голосует. Учитываются доли голосующих на момент начала голосования.",
            "Borç alan oy kullanamaz. Oy hakkı olanların oylama başındaki payları esas alınır.",
            "대출 신청국은 투표할 수 없습니다. 투표 시작 시점에 각 투표권 보유국이 보유한 지분을 기준으로 계산합니다.",
            "借款国不参与投票。按投票开始时各投票国持有的份额计算。",
            "借款國不參與投票。按投票開始時各投票國持有的份額計算。"};
        static readonly string[] conditions={
            "Pour voter, il faut être membre actif du Fonds et connaître l’emprunteur. Celui-ci ne vote pas.\nUne sanction de niveau III du Congrès bloque les nouveaux votes de l’empire visé. Tout bulletin déjà déposé reste acquis.",
            "Only active Fund members who know the borrower may vote. The borrower has no vote.\nLevel III Congress sanctions bar the targeted empire from casting new votes. Votes already cast still count.",
            "Nur aktive Fondsmitglieder, die den Kreditnehmer kennen, dürfen abstimmen. Er selbst stimmt nicht ab.\nKongresssanktionen der Stufe III sperren neue Stimmen des betroffenen Reiches. Bereits abgegebene Stimmen zählen weiter.",
            "Solo votan los miembros activos del Fondo que conocen al solicitante. El solicitante no vota.\nLas sanciones de nivel III del Congreso impiden que el imperio afectado emita nuevos votos. Los votos ya emitidos cuentan.",
            "Votano solo i membri attivi del Fondo che conoscono il richiedente. Il richiedente non vota.\nLe sanzioni di livello III del Congresso impediscono all’impero colpito di votare. I voti già espressi restano validi.",
            "Só votam os membros ativos do Fundo que conhecem o solicitante. O solicitante não vota.\nAs sanções de nível III do Congresso impedem novos votos do império atingido. Os votos já dados continuam válidos.",
            "Głosują tylko aktywni członkowie Funduszu, którzy znają wnioskodawcę. Sam wnioskodawca nie głosuje.\nSankcje Kongresu III poziomu uniemożliwiają ukaranemu imperium oddawanie nowych głosów. Oddane głosy zachowują ważność.",
            "Голосуют только активные участники Фонда, знакомые с заёмщиком. Сам заёмщик не голосует.\nСанкции Конгресса III уровня не дают империи голосовать. Уже поданные голоса учитываются.",
            "Yalnızca borç alanı tanıyan etkin Fon üyeleri oy kullanabilir. Borç alan oy kullanamaz.\nKongrenin III. düzey yaptırımları hedef imparatorluğun yeni oy vermesini engeller. Verilmiş oylar geçerlidir.",
            "신청국을 아는 기금의 활동 회원국만 투표할 수 있습니다. 신청국에는 투표권이 없습니다.\n의회의 III단계 제재를 받는 제국은 새로 투표할 수 없습니다. 이미 행사한 표는 유효합니다.",
            "只有与申请国建立联系的基金活跃成员国可以投票。申请国没有投票权。\n大会的III级制裁会阻止受制裁帝国继续投票。已投的票仍然有效。",
            "只有與申請國建立聯繫的基金活躍成員國可以投票。申請國沒有投票權。\n大會的III級制裁會阻止受制裁帝國繼續投票。已投的票仍然有效。"};
        static readonly string[] arrondis={
            "Le total est calculé avant arrondi.","The total is calculated before rounding.",
            "Die Summe wird vor dem Runden berechnet.","El total se calcula antes de redondear.",
            "Il totale è calcolato prima degli arrotondamenti.","O total é calculado antes do arredondamento.",
            "Suma jest obliczana przed zaokrągleniem.","Сумма вычисляется до округления.",
            "Toplam, yuvarlamadan önce hesaplanır.","합계는 반올림하기 전에 계산합니다.",
            "先求和，再四舍五入。","先加總，再四捨五入。"};
        static int Langue=>Math.Max(0,Array.IndexOf(L.Languages,L.Code));
        internal static string Quorum(Docket d){
            string voix=L.F("VotesCount",d.Voted,d.Eligible);
            return Tip16.Card(L.F("I061"),Tip16.Strong(voix)+"\n"+L.F("VQuorum")+"    "+Tip16.Gold(d.Quorum.ToString(L.Culture)),
                L.F("TooltipTerms16"),conditions[Langue]);
        }
        static readonly string[] egalite={
            "À parts égales","Equal shares","Gleiche Anteile","A partes iguales","In parti uguali","Em partes iguais",
            "Równy podział","Поровну","Eşit paylar","균등 배분","平均分配","平均分配"};
        static readonly string[] apports={
            "Parts des électeurs","Voters’ shares","Anteile","Participaciones","Quote degli elettori","Cotas dos eleitores",
            "Udziały wyborców","Доли участников","Oy verenlerin payları","투표권 보유국의 지분","投票国份额","投票國份額"};
        static readonly string[] electeurs={
            "Électeurs habilités","Eligible voters","Stimmberechtigte","Con derecho a voto","Aventi diritto","Com direito a voto",
            "Uprawnieni do głosu","С правом голоса","Oy hakkı olanlar","투표권 보유국","有投票权的国家","有投票權的國家"};

        internal static string Taux(decimal valeur){
            if(valeur>0 && valeur<.005m)return "< 0"+L.Culture.NumberFormat.NumberDecimalSeparator+"01 %";
            decimal arrondi=decimal.Round(valeur,2,MidpointRounding.AwayFromZero);
            string limite=arrondi==50 && valeur!=50?(valeur>50?"> ":"< "):arrondi==100 && valeur<100?"< ":"";
            return limite+arrondi.ToString("0.00",L.Culture)+" %";
        }

        // Le dénominateur est celui du dossier, y compris les sièges inconnus du lecteur.
        // Calculer le total avant tout arrondi, même si les deux lignes divergent de 0,01.
        internal static string Fiche(Docket d, FundReading v){
            if(!v.OwnWeight.HasValue || d.Seats.Length!=1 || d.Seats[0].Empire==d.Borrower)
                return Tip16.Card(L.F("VVoice"),L.F("VWeights"));
            int i=Langue;
            int total=d.Power/(2*d.Eligible), part=d.Seats[0].Quota;
            string premier=electeurs[i]+"    "+Tip16.Strong(d.Eligible.ToString(L.Culture));
            string second=part.ToString("N0",L.Culture)+" / "+total.ToString("N0",L.Culture);
            return Tip16.Card(L.F("VVoice")+"    "+Taux(v.OwnWeight.Value),regle[i]+"\n"+arrondis[i],
                egalite[i],premier+"\n50 % ÷ "+d.Eligible.ToString(L.Culture)+"    "+Tip16.Gold(Taux(50m/d.Eligible)),
                apports[i],L.F("VQuota")+"    "+Tip16.Strong(Taux(100m*part/total))+"\n"+
                "50 % × ("+second+")    "+Tip16.Gold(Taux(50m*part/total)));
        }
    }
}
