namespace Concert {
    // Read only the player's projected panel. The simulation still validates each order.
    sealed class TradePreview {
        internal readonly Order Command;
        internal readonly int? LastTurn,PossibleRoutes;
        internal static string Effect(Measure kind,string partner)=>
            L.F(kind==Measure.Boycott?"OwnBuy16":kind==Measure.Withhold?"OwnSell16":"OwnRoute16",partner);
        internal TradePreview(Panel p,int target,Measure kind,int section,int item,string duration){
            // These are known paths, not a count of lost deliveries or a price.
            if(kind==Measure.Transit && target>=0 && target<p.Routes.Length)PossibleRoutes=p.Routes[target];
            var good=section==3?p.Goods[item]:null;
            int mask=good!=null?good.Category:section==0?3:section;
            int length;
            if(!int.TryParse(duration,out length) || length<1 || length>30)return;
            LastTurn=p.Turn+length-1;
            Command=new Order{Action=Act.Impose,Other=target,Rate=(int)kind,Amount=mask,
                Resource=good?.Id??-1,Periods=length};
        }
    }
}
