namespace Concert {
    static class MineView108 {
        internal static string ProductTitle(string name,string result){
            if(!string.IsNullOrWhiteSpace(result)){
                result=result.Trim();
                if(result[0]!='%' && !result.EndsWith("Title",System.StringComparison.OrdinalIgnoreCase) && !TradeTitle99.Technical(result))return result;
            }
            string tag=name.Replace("_","").Replace(" ","");
            string[] strategic={L.T("Chevaux"),L.T("Cuivre"),L.T("Fer"),L.T("Charbon"),L.T("Salpêtre"),L.T("Pétrole"),L.T("Aluminium"),L.T("Uranium")};
            for(int i=1;i<=8;i++)if(tag.EndsWith("Strategic0"+i,System.StringComparison.OrdinalIgnoreCase))return strategic[i-1];
            if(name.StartsWith("%") || TradeTitle99.Technical(name))return L.T("Ressource");
            return name.Replace("Resource",L.T("Ressource")+" ").Replace('_',' ');
        }
        internal static int Selected(Panel p,DepositList book,int mode,int page,DepositChoice choice,bool pinned)=>
            choice!=null?choice.Find(p,book,mode):pinned?book.Resolve(mode,page,true):-1;

        // The last author is the partner of the respondent, including host-initiated offers.
        internal static string Offer(Lease a,int who,System.Func<int,string> name){
            if(a.Respondent!=who)return L.F(a.Countered?"MineReply108":"AirOffer16");
            // H099 expects a sum of money in several languages.
            string author=name(a.Party(who));
            return a.Countered?L.F("A054")+"   ·   "+author:L.F("MineOffer108",author);
        }
    }
}
