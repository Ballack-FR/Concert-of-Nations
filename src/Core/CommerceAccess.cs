using System.Linq;
namespace Concert {
    readonly struct ConcessionTabs {
        internal readonly DispatchItem[] Work;
        internal readonly bool Mines,Airports;
        internal int TasksIndex=>(Mines?2:0)+(Airports?1:0);
        internal int Count=>TasksIndex+(Work.Length>0?1:0);
        internal ConcessionTabs(Panel p,int partner=-1,bool air=false){
            Mines=!air && Rules109.Enabled(Modules109.Mines);Airports=air && Rules109.Enabled(Modules109.Airports);
            Work=Air31.Travail(p,partner,air);
        }
        internal static bool ContractEnd(DispatchItem item)=>item.Mode==TradeWork.Build || item.Mode==3;
        internal static string Due(Panel p,DispatchItem item)=>
            item.Mode==TradeWork.Build && p.Leases[item.Index].Duration==0?"":L.F("Turn",item.Last);
    }
    readonly struct AirportList {
        internal readonly PortDeal[] Deals;
        internal readonly AirSite[] Sites;
        internal readonly AirProject[] Projects,Clotures133;
        internal readonly string EmptyKey;
        internal AirportList(Panel p,int partner){
            // Only projected sites are public to this seat. An empty audience must
            // not distinguish a hidden airport from one already open or out of service.
            Deals=partner<0?p.AccessDeals:p.AccessDeals.Where(a=>a.Partner(p.Who)==partner).ToArray();
            Sites=partner<0?p.Airfields:p.Airfields.Where(s=>s.Host==partner).ToArray();
            Clotures133=partner<0?p.Clos133:p.Clos133.Where(a=>a.Partner(p.Who)==partner).ToArray();
            Projects=partner<0?p.AirProjects:p.AirProjects.Where(a=>a.Partner(p.Who)==partner).ToArray();
            EmptyKey=Deals.Length+Sites.Length+Projects.Length>0?null:!p.AirRead?"AirRead151":!p.HasHome?"AirHome151":
                partner>=0?"AirPartner151":"EmptyPort15";
        }
        internal static bool CanPayRent(Panel p,int rent)=>rent==0 || p.Raw>=(rent+(long)p.Pledged)*1000;
    }
    readonly struct AirChoices {
        internal readonly AirPlot[] Cities;
        readonly AirPlot[] plots;
        internal AirChoices(Panel p,int partner,System.Func<AirPlot,bool> shown,AirPlot city=null){
            // Both the simulation and the visible presentation must still agree.
            plots=p.AirPlots.Where(a=>p.AirSkilled && a.Guest==p.Who && a.Host!=p.Who &&
                (partner<0 || a.Host==partner) && a.Visible && a.Valid && a.Skilled && a.ValidQuote &&
                (city==null || AirportDraft.SameCity(a,city)) && shown(a)).ToArray();
            Cities=plots.GroupBy(a=>new {a.Host,a.City,a.Center})
                .Select(g=>g.OrderByDescending(a=>SituationVille139d.Financable(p,a)).ThenBy(a=>a.LandValue).ThenBy(a=>a.Cost).ThenBy(a=>a.Tile).First())
                .OrderBy(a=>a.Host).ThenBy(a=>a.Center).ToArray();
        }
        internal int Terrains133(AirPlot ville)=>plots.Count(a=>AirportDraft.SameCity(a,ville));
        internal AirPlot Current(AirPlot plot)=>plots.FirstOrDefault(a=>a.SameQuote(plot));
        internal bool Contains(AirPlot plot)=>Current(plot)!=null;
    }
    sealed class AirportDraft {
        internal int Dossier133;
        internal AirPlot Selected{get;private set;}
        internal AirportDraft(AirPlot plot){Selected=plot.Copy();}
        internal static bool SameCity(AirPlot a,AirPlot b)=>a.Guest==b.Guest && a.Host==b.Host &&
            a.City==b.City && a.Center==b.Center;
        internal void Pick(AirPlot plot){
            if(plot!=null && SameCity(plot,Selected) && plot.Visible && plot.Skilled && plot.Valid && plot.ValidQuote)Selected=plot.Copy();
        }
        internal Order Offer(Panel p,AirChoices plots,int duration,int hostPercent=0){
            var a=Selected;
            if(!AirProject.Terms(a.Cost,hostPercent,duration) || !plots.Contains(a) ||
                !AirportList.CanPayRent(p,a.Cost-AirProject.Share(a.Cost,hostPercent)))return null;
            return new Order{Action=Act.ProposeAirport,Other=a.Host,AirKey=a.City,ExpectedTile=a.Tile,
                Amount=a.Cost,Supply=a.Supply,Periods=duration,HostPercent=hostPercent};
        }
    }
    readonly struct CongressTab {
        internal readonly int Calls;
        internal readonly bool Visible,News;
        internal static int DefaultPage(Panel p)=>
            p.Consulted || p.Embargoes.Length>0?1:0;
        internal CongressTab(Panel p){
            Visible=p.Congress;
            Calls=p.Congress?p.Sessions.Count(h=>h.CanCall):0;
            News=p.Congress && (p.Sessions.Any(h=>h.CanVote) || p.Rulings.Any(RulingText.NeedsReply));
        }
    }
}
