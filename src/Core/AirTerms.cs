namespace Concert {
    // One projection for the banner, the map and the reply. Never infer the
    // partner's balance from a quote. Only the local seat's budget is public.
    readonly struct AirTerms116 {
        internal readonly int Cost,HostPercent,Duration;
        internal AirTerms116(int cost,int hostPercent,int duration){
            Cost=cost;HostPercent=hostPercent;Duration=duration;
        }
        internal int HostCost=>AirProject.Share(Cost,HostPercent);
        internal int GuestCost=>Cost-HostCost;
        internal int Last(int start)=>start>=0 && Duration>=2 && Duration<=30 &&
            start<=int.MaxValue-(Duration-1)?start+Duration-1:-1;
        internal bool CanPay(Panel p,int host)=>AirportList.CanPayRent(p,p.Who==host?HostCost:GuestCost);
        internal Order Reply(Panel p,AirProject a,Act act){
            if(!a.Pending(p.Turn) || Cost!=a.Cost || Last(p.Turn)<0 || !AirProject.Terms(Cost,HostPercent,Duration) ||
                (p.Who!=a.Host && p.Who!=a.Guest))return null;
            bool received=a.Respondent==p.Who;
            if((act==Act.AcceptAirport || act==Act.CounterAirport) && a.Obstacle129!=BlocageCivil129.Aucun)return null;
            bool changed=a.HostPercent!=HostPercent || a.Duration!=Duration;
            if(act==Act.CounterAirport){
                if(!received || a.Countered || !changed || !CanPay(p,a.Host))return null;
            }else{
                if(changed || (act!=Act.WithdrawAirport && act!=Act.AcceptAirport && act!=Act.RefuseAirport) ||
                    received==(act==Act.WithdrawAirport) || (act==Act.AcceptAirport && !CanPay(p,a.Host)))return null;
            }
            return new Order{Action=act,Id=a.Id,Other=a.Partner(p.Who),AirKey=a.City,ExpectedTile=a.Tile,
                Amount=Cost,Periods=Duration,HostPercent=HostPercent,Supply=a.Supply};
        }
    }
}
