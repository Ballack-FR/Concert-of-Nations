namespace Concert {
    // Match the projected destination, never the translated label or a changing counter.
    // Live hints supplied by the dossier take precedence over Finance's fallback.
    internal static class TabHelp96 {
        static readonly string[] groups={
            "NavRelations96","NavGrants96","NavDefence96","NavTrade96","NavRecords96"
        };
        static readonly string[] pages={
            "NavGrants96","NavAid96","NavReceipts96","NavJournal96","NavMandates96","NavInfluence96",
            "NavLoans96","NavFund96","NavDefence96","NavMeasures96","NavLeases96","NavTalk96"
        };
        static readonly string[] credit={"NavProposal96","NavPortfolio96","NavSchedule96"};
        static readonly string[] portfolio={"NavCurrent96","NavOffers96","NavArchive96","NavDebts96"};
        static readonly string[] fund={"PoolEquity","PoolJoin","FundTrack94"};
        static readonly string[] support={"C030","C013"};
        static readonly string[] trade={"C064","NavActive96","NavImports96"};
        internal static int TradeCount=>trade.Length;
        static readonly string[] leases={"NavSites96","NavContracts96","AirScope94","NavTasks96"};

        internal static string Card(string title,string key)=>
            string.IsNullOrEmpty(key) || string.IsNullOrEmpty(title)?"":Tip16.Card(title,L.F(key));
        static string PageKey(int k){
            if(k==6)return Rules109.Enabled(Modules109.Credit)?"NavProposal96":"NavPortfolio96";
            if(k==12)return "LbAirHint"; if(k==10){
                
                return "LbMinesHint";
            }
            return pages[k];
        }
        internal static string Group(int i){
            if(i<0 || i>=groups.Length || !System.Array.Exists(Lobbies.Groups[i],VisiblePages109.Tab))return "";
            string title=L.T(Lobbies.Names[i]);
            if(i==1 || i==3 || i==4)return Aides128.Groupe(i,title);
            return Card(title,groups[i]);
        }
        internal static string Page(int k)=>!VisiblePages109.Tab(k)?"":
            k==10?Aides128.Gisement(L.F("A017")):
            k==0?Tip16.Card(L.F("A007"),L.F("NavGrants96"),L.F("TooltipTerms16"),L.F("A096")):
            k==6 && Rules109.Enabled(Modules109.Credit)?Tip16.Card(L.F("A013"),L.F("NavProposal96"),L.F("TooltipTerms16"),Aides128.Regle("F053")):
            k==9?Tip16.Card(L.F("A016"),L.F("NavMeasures96"),L.F("C062"),Aides128.Regle("C067")):
            k==12?Civil128.Rubrique:Card(L.T(Lobbies.Pages[k]),PageKey(k));
        internal static string Defence(int j)=>j==0?Guide128.Aide(Sujet128.Coalition,1,1):
            j==1?Aides128.Pacte(L.F("RelGroup")):"";
        internal static string Agenda(int i)=>i==0?Aides128.Congres(false):
            i==1?Tip16.Card(L.F("B032"),L.F("NavFund96"),L.F("VVoice"),L.F("VWeights")):"";
        internal static string Finance(int tab,int index,bool list,string title){
            if(index<0 || list && tab!=6)return "";
            if(tab==8 && index==0)return Guide128.Aide(Sujet128.Coalition,1,1);
            string[] keys;
            switch(tab){
                case 6:keys=list?portfolio:credit;break;
                case 7:keys=fund;break;
                case 8:keys=support;break;
                case 9:keys=trade;break;
                case 10:keys=leases;break;
                default:return "";
            }
            return index<keys.Length?Card(title,keys[index]):"";
        }
        internal static string Flow(string key,string title){
            switch(key){
                case "type":return Card(title,"NavTypes96");
                case "name":return Card(title,"NavPartners96");
                case "list":return Card(title,"NavList96");
                case "chart":return Card(title,"NavChart96");
                case "running":return Card(title,"NavRunning96");
                case "daily":return Card(title,"NavDaily96");
                default:return "";
            }
        }
    }
}
