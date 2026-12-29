namespace Concert {
    internal static class ConventionHold {
        internal static bool Applies(Rule[] rules,int turn,int a,int b){
            if(rules==null || a<0 || b<0 || a==b)return false;
            foreach(var r in rules){
                // CollectiveTrade reserves negative IDs. Only level III covers both categories.
                if(r==null || r.Id>=0 || r.Mask!=3 || !r.Effective(turn))continue;
                if(r.Kind!=Measure.Boycott && r.Kind!=Measure.Withhold)continue;
                if(r.Issuer==a && r.Target==b || r.Issuer==b && r.Target==a)return true;
            }
            return false;
        }
    }
}
