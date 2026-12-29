using System.Linq;
namespace Concert {
    // Includes domestic work without turning it into mail from the other ruler.
    static class TradeWork {
        internal const int Build=5;
        internal static bool Construction(Panel p,Lease a)=>a.Status==Phase.Current && !a.Built && !a.SolIncertain36 &&
            a.Origin==0 && (a.Duration==0 || a.Remaining(p.Turn)>0 && p.Turn>=a.Start) &&
            a.Operator==p.Who && p.Links.Any(x=>x.Empire==a.Host);
        internal static DispatchItem[] For(Panel p,int partner=-1){
            if(p==null || p.Revision<0)return new DispatchItem[0];
            bool mines=Rules109.Enabled(Modules109.Mines),air=Rules109.Enabled(Modules109.Airports);
            var builds=p.Leases.Select((a,i)=>mines && (partner==-1 || a.Host==partner) && a.Blocage139==BlocageMine139.Aucun && Construction(p,a)?
                new DispatchItem{Tab=10,Mode=Build,Other=a.Host,Index=i,Id=a.Id,Last=a.Through}:null)
                .Where(x=>x!=null);
            return Dispatches.For(p).Where(q=>q.Tab==10 && (partner==-1 || q.Other==partner) && (q.IsAirport?air:mines)).Concat(builds)
                .OrderBy(x=>x.Last).ThenBy(x=>x.Id).ToArray();
        }
    }
}
