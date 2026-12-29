using System;
namespace Concert {
    // Presentation only. This never updates diplomatic clout, contract terms or AI choices.
    // Read only the local seat's projected rights, not the underlying global registry.
    readonly struct Stake94 {
        internal readonly long Owed,Held,Paid,Received,RentOut,RentIn;
        internal readonly int Away,Home;
        internal bool HasTransit=>Away+Home>0;
        internal Stake94(Panel p,int other){
            Owed=Held=Paid=Received=RentOut=RentIn=Away=Home=0;
            if(other<0 || other==p.Who || other==p.Institution)return;
            foreach(var loan in p.Loans){
                if(!loan.Outstanding || loan.Program!=0)continue;
                if(loan.Debtor==p.Who && loan.Creditor==other)Owed+=loan.Balance;
                if(loan.Creditor==p.Who && loan.Debtor==other)Held+=loan.Balance;
            }
            foreach(var site in p.Leases){
                if(!Dispatches.Producing(site,p.Turn))continue;
                if(site.Operator==p.Who && site.Host==other)Paid+=site.Fee;
                if(site.Host==p.Who && site.Operator==other)Received+=site.Fee;
            }
            if(!p.AirRead)return;
            foreach(var right in p.AccessDeals){
                if(!right.Available || right.Start<0 || right.Start>p.Turn || !right.Current(p.Turn))continue;
                int rent=right.Paid>0 && right.Last==p.Turn?right.Rent:0;
                if(right.Guest==p.Who && right.Host==other){Away++;RentOut+=rent;}
                if(right.Host==p.Who && right.Guest==other){Home++;RentIn+=rent;}
            }
        }
        // Only a draft held by the local sponsor has a fresh, visible distance.
        // Count alternatives that can be requested, never every airfield on the map.
        internal static string Route(Panel p,AirPlot plot){
            if(!p.AirRead || plot==null || !plot.Visible || !plot.Valid || plot.Guest!=p.Who || plot.Host==p.Who)return "";
            if(!p.HasHome)return L.F("AirHome151");
            string distance=plot.Distance>0?L.F("AirRange94",Layout.Integer(plot.Distance)):"";
            int available=0;
            foreach(var site in p.Airfields)if(site.Host==plot.Host && site.Ready && site.Tile!=plot.Tile)available++;
            string route=available==0?distance:distance+(distance.Length==0?"":"\n")+L.F("AirCompare94",Layout.Integer(available));
            string note=plot.ShortFuel?"AirFuel95":plot.GeneralAccess?"AirGeneral95":
                plot.Distance>0 && plot.Distance<8?"AirClose95":null;
            return note==null?route:route+(route.Length==0?"":"\n")+L.F(note);
        }
        // Monetary part per contracted turn. No fictitious price for population, influence or fuel.
        internal static decimal? Average(int price,int turns)=>price>0 && turns>=2 && turns<=30?(decimal)price/turns:(decimal?)null;
        internal static string AverageText(decimal average)=>average.ToString("0.##",L.Culture);
        internal static string AirHint(int price,int turns){
            var rate=Average(price,turns);
            if(!rate.HasValue)return "";
            string math=Layout.Integer(price)+" / "+Layout.Integer(turns)+"    "+Tip16.Strong(AverageText(rate.Value));
            return Tip16.Card(L.F("AirAverage94"),math+"\n"+L.F("AirAverageTip94"),L.F("A012"),L.F("AirPower94"));
        }
        static string Line(string key,long n)=>L.F(key)+"    "+Tip16.Strong(Layout.Integer(n));
        internal string CreditLines()=>Line("LoanToPay",Owed)+"\n"+Line("LoanGraph",Held);
        internal string MineLines()=>Line("VGive",Paid)+"\n"+Line("VReceive",Received);
        internal bool HasPayments=>Paid+Received+RentIn+RentOut>0;
        internal string FundingHint()=>Tip16.Card(null,null,L.F("Flows95"),
            Line("VGive",Paid+RentOut)+"\n"+Line("VReceive",Received+RentIn));
        internal string CreditHint()=>Tip16.Card(L.F("VBalance"),CreditLines(),
            L.F("A073"),L.F("CreditRisk94"));
        internal string MineHint()=>Tip16.Card(null,null,L.F("MineFee16"),MineLines(),
            L.F("A073"),L.F("MineRisk94"));
        internal string TransitHint(string name)=>Tip16.Card(L.F("TransitRights94"),
            L.F("TransitHere94",name,Tip16.Strong(Layout.Integer(Away)))+"\n"+
            L.F("TransitThere94",name,Tip16.Strong(Layout.Integer(Home))),
            L.F("A012"),L.F("AirPower94"),L.F("TooltipTerms16"),L.F("AirScope94"));
    }
}
