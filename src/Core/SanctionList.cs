using System;
namespace Concert {
    // All screens read the same ordered effects. The last two are the additions
    // of the selected level. The check marks describe results, not choices.
    static class SanctionList118 {
        static readonly string[] effects={
            "StopAid118","StopFund118","StopRes118","StopTransit118","StopTrade118","StopEmbassy118"
        };
        internal static string[] Rows(int level){
            if(level<1 || level>3)return Array.Empty<string>();
            var rows=new string[level*2];
            for(int i=0;i<rows.Length;i++)rows[i]=L.F(effects[i]);
            return rows;
        }
        internal static string Context119(VoteView115 v)=>L.F(v.CanRefer?"Preview119":v.Open?"VoteLower115":"Ceiling15");
        internal static string Describe119(int level,VoteView115 v,string precision="")=>Details(level,Context119(v),precision);
        internal static string Hint(int level)=>Details(level,L.F("Ceiling15"));
        static string Details(int level,string context,string precision=""){
            if(level<1 || level>3)return VoteReading.Hint(0);
            // Une rubrique par niveau inclus. Les obligations restantes sont lues en dernier.
            string a=Tip16.Strong(L.F("StopAid118"))+"\n"+L.F("FreezeDraw118")+"\n"+L.F("Offensive119");
            string b=level<2?"":Tip16.Strong(L.F("StopRes118"))+"\n"+L.F("StopTransit118");
            string c=level<3?"":L.F("MandateHint16")+"\n"+L.F("StopVote118");
            return Tip16.Card((precision==""?L.F("A016")+" ":"")+new[]{"","I","II","III"}[level]+precision,context,
                "I",a,"II",b,"III",c,L.F("Kept118"),L.F("KeptDetail118"));
        }
    }
}
