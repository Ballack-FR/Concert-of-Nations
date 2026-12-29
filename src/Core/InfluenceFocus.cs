using System;
using System.Linq;
namespace Concert {
    enum InfluencePart { None, Estimate, Weight, Both, Mine, Partner }
    readonly struct InfluenceFocus {
        internal const int Left=300,Right=857,Table=255,First=285,Step=33;
        const int Mine=460,Partner=655;
        static readonly string[] topics={"A076","A077","A078","A079"};
        static readonly string[] reasons={"InfAid93","InfCredit93","InfGuard93","InfSupply93"};
        internal static string Topic(int row)=>L.F(topics[row]);
        internal static string Percent(int value)=>(value/100m).ToString("P0",L.Culture);
        internal readonly InfluencePart Part;
        internal readonly int Row;
        internal readonly Access.Box Bounds;
        InfluenceFocus(InfluencePart part,int row,Access.Box bounds){
            Part=part;Row=row;Bounds=bounds;
        }
        internal static InfluenceFocus At(float x,float y){
            if(x<Left || x>=Right || y<169 || y>=First+4*Step)
                return new InfluenceFocus(InfluencePart.None,-1,default);
            if(y<210)return new InfluenceFocus(InfluencePart.Estimate,-1,new Access.Box(Left,169,Right-Left,41));
            if(y<Table)return new InfluenceFocus(InfluencePart.Weight,-1,new Access.Box(Left,210,Right-Left,Table-210));
            int row=y<First?-1:(int)(y-First)/Step;
            int left=x<Mine?Left:x<Partner?Mine:Partner;
            int right=x<Mine?Mine:x<Partner?Partner:Right;
            var box=new Access.Box(left,row<0?Table:First+Step*row,right-left,row<0?First-Table:Step);
            return new InfluenceFocus(x<Mine?InfluencePart.Both:x<Partner?InfluencePart.Mine:InfluencePart.Partner,row,box);
        }
        static string Figure(string label,int value)=>label+"    "+Tip16.Strong(Percent(value));
        static string Estimate(Link link,string name){
            // Rounded rankings may tie. Never infer a unique cause or recompute the total.
            int high=link.PartnerNeed.Max();
            string title=L.F("InfEstimated16"),result=Figure(name,link.Influence);
            if(high==0)return Tip16.Card(title,result);
            var causes=Enumerable.Range(0,topics.Length).Where(i=>link.PartnerNeed[i]==high).Select(Topic);
            return Tip16.Card(title,result,L.F("InfSource16"),String.Join("\n",causes));
        }
        internal string Hint(Link link,string name){
            if(Part==InfluencePart.None)return null;
            if(link.Relation==7)return Tip16.Card(L.F("A012"),name,"",Tip16.Gold(L.F("A084")));
            if(Part==InfluencePart.Estimate)return Estimate(link,name);
            if(Part==InfluencePart.Weight){
                var policy=link.Leadership.Policy;
                string doctrine=Tip16.Strong(L.T(Government.Label(policy)))+"\n"+L.T(Government.Aim(policy));
                return Tip16.Card(L.F("F009"),L.F("InfWeight93"),name,doctrine,"",
                    Figure(L.F("InfEstimated16"),link.Influence)+"\n"+Figure(L.F("InfAdjusted16"),link.Resistance));
            }
            if(Row<0){
                if(Part==InfluencePart.Both)return Tip16.Card(L.F("A073"),L.F("InfBase93"),L.F("A075"),L.F("InfBand93"));
                bool mine=Part==InfluencePart.Mine;
                var values=mine?link.Need:link.PartnerNeed;
                string lines=String.Join("\n",values.Select((value,i)=>Figure(Topic(i),value)));
                return Tip16.Card(L.F("A073"),name,L.F(mine?"A074":"A075"),lines);
            }
            string amounts=Part==InfluencePart.Partner?"":Figure(L.F("A074"),link.Need[Row]);
            if(Part==InfluencePart.Both)amounts+="\n";
            if(Part!=InfluencePart.Mine)amounts+=Figure(L.F("A075"),link.PartnerNeed[Row]);
            return Tip16.Card(Topic(Row),L.F(reasons[Row]),L.F("A073"),name+"\n"+amounts);
        }
        internal string Advice(Panel p,Link link,Stake94 position=default){
            if(link.Relation==7)return L.F("A084");
            int row=Row<0?Array.IndexOf(link.Need,link.Need.Max()):Row;
            if(link.Need[row]==0)return L.F(Row<0?"A085":"InfNone93");
            switch(row){
                case 0:return L.F(position.Received+position.RentIn>0?"HostAdvice95":"A080");
                case 1:
                    var loan=p.Loans.FirstOrDefault(q=>q.Debtor==p.Who && q.Creditor==link.Empire && q.Outstanding);
                    if(loan==null || loan.Program>0 || loan.Replaces!=0)return L.F("InfCredit93");
                    return L.F(loan.GraceUsed || loan.WantsGrace?"Dipl22":"A081");
                case 2:return L.F(p.Treaties.Any(t=>t.Contains(p.Who) && t.Contains(link.Empire))?"A082":"InfGuard93");
                default:return L.F(link.AirSupply?"AirAdvice95":"A083");
            }
        }
    }
}
