using static Concert.LibelleGarantie31;
namespace Concert {
    // Presentation only. The projected ceiling and every order remain under Council control.
    internal readonly struct FundView96 {
        internal readonly string Treasury,Threshold,Ceiling,Headline,Extra,Guide;
        internal readonly string Suggested118,Bounds118;
        internal readonly int Montant135,Horizon135;
        static string Number118(int n)=>n.ToString("N0",L.Culture);
        readonly string thresholdText;
        internal string CashDetails=>L.F("FundCash16",thresholdText,Treasury);
        internal readonly bool CashBlocked;
        internal FundView96(Panel p,FundAccess16 q,bool recovery){
            Treasury=(p.Raw/1000m).ToString("#,0.###",L.Culture);
            thresholdText=p.FundThreshold.ToString("#,0",L.Culture);
            Threshold="< "+thresholdText;
            Ceiling=q.Limit.ToString("#,0",L.Culture);
            Headline=q.Reason;Extra=q.Details;Guide="";
            CashBlocked=false;
            Suggested118=Bounds118="";
            // Le plafond dépend du mode. Le texte en cours de saisie peut être vide.
            int montant=recovery?p.Programme135:p.UrgentNeed118;
            int horizon=recovery?p.HorizonProgramme135:p.HorizonUrgent135;
            Montant135=Horizon135=0;
            if(!p.FundUnavailable && !p.Leaving && p.Sanction103==0 && !q.NeedsMember &&
                horizon>0 && montant>=FundRule16.Minimum(recovery) &&
                montant<=q.Limit && montant<=FundRule16.MaxRequest){
                Montant135=montant;Horizon135=horizon;
                Suggested118=Aides128.Fonds("FundSuggested118",Number118(montant));
            }
            if(!recovery && q.Limit>0 && p.UrgentPercent118>0){
                string capital=Aides128.Fonds("FundCapital118",p.UrgentPercent118,Number118(p.UrgentCapital118));
                string Bound(int n)=>n==q.Limit?Tip16.Gold(Number118(n)):Number118(n);
                Bounds118=Aides128.Fonds("FundBounds118",Bound(p.Free),Bound(p.Quota*2),
                    Bound(p.UrgentAbility118),Bound(Urgency118.Maximum))+"\n"+
                    Aides128.Fonds("FundCapital118",p.UrgentPercent118,Bound(p.UrgentCapital118));
                if(q.Allowed){
                    Headline=Aides128.Fonds("FundCompare118",Number118(q.Amount),Ceiling,Number118(System.Math.Min(q.Amount,q.Limit)));
                    int split=capital.IndexOf('\n');
                    Extra=split<0?capital:capital.Substring(0,split);
                }
            }
            if(q.Limit>0 || p.Sanction103>0 || p.FundUnavailable || p.Leaving || p.Era<5)return;
            CashBlocked=p.FundThreshold>0 && p.Raw/1000>=p.FundThreshold;
            // Do not suggest that one contribution alone unlocks a relief loan.
            // A strict threshold remains a barrier even for a member with a high rating.
            if(recovery && p.Era<6 || q.NeedsMember && p.FundWait){
                Headline=recovery && p.Era<6?L.F("H089"):L.F("FundWaiting16");
                Extra=q.NeedsMember?L.F("FundMember16"):"";
                if(CashBlocked)Guide=L.F("FundRich96");
            }else if(p.Electors<2 && (recovery || !p.Pair117) &&
                q.Reason==L.F(recovery?"H090":"FundVoters118")){
                // Même priorité que FundCapacity. À deux, seule l'urgence peut passer.
                Headline=System.String.Format(L.Culture,Choix(
                    "Votants admis pour cette demande   {0}/2","Eligible voters for this request   {0}/2",
                    "Stimmberechtigte für diesen Antrag   {0}/2","Votantes habilitados para esta solicitud   {0}/2",
                    "Votanti ammessi per questa richiesta   {0}/2","Votantes aptos para este pedido   {0}/2",
                    "Uprawnieni do głosowania nad wnioskiem   {0}/2","Допущено к голосованию по заявке   {0}/2",
                    "Bu talep için oy kullanabilenler   {0}/2","이 신청에 투표할 수 있는 회원   {0}/2",
                    "可为本次申请投票的成员   {0}/2","可為本次申請投票的成員   {0}/2"),p.Electors);
                Extra=Choix("Vous devez connaître deux autres membres actifs ayant le droit de vote.",
                    "You must know two other active members eligible to vote.",
                    "Ihr müsst zwei weitere aktive Mitglieder mit Stimmrecht kennen.",
                    "Debes conocer a otros dos miembros activos con derecho a voto.",
                    "Devi conoscere altri due membri attivi con diritto di voto.",
                    "Você precisa conhecer dois outros membros ativos com direito a voto.",
                    "Musisz znać dwóch innych aktywnych członków z prawem głosu.",
                    "Вы должны знать двух других активных участников с правом голоса.",
                    "Oy hakkı olan iki başka etkin üyeyi tanımalısınız.",
                    "투표권이 있는 다른 활동 회원 둘과 접촉해야 합니다.",
                    "您必须与另外两名具有投票权的活跃成员接触。","您必須與另外兩名具有投票權的活躍成員接觸。");
                if(recovery && p.Pair117)Guide=Aides128.Fonds("FundPair117");
            }else if(CashBlocked){
                Headline=L.F("FundRich96");
                Extra=q.Reason==L.F("H093")?"":q.Reason;
                Guide=Rules109.Enabled(Modules109.Credit)?L.F("FundPath96"):CashDetails;
            }
        }
        internal string SummaryWithCash=>Summary+(CashBlocked && Guide!=CashDetails?"\n"+CashDetails:"");
        internal string Summary=>Headline+(string.IsNullOrEmpty(Extra)?"":"\n"+Extra)+
            (string.IsNullOrEmpty(Guide)?"":"\n"+Guide);
    }
}
