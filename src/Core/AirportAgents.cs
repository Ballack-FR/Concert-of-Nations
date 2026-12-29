using System;
using System.Linq;
namespace Concert {
    interface ILectureCivile139 {
        AirPlot Lire139(int guest,int host,ulong city,int tile,out bool? libre,out bool panne);
    }
    sealed partial class Council {
        AirPlot LireProjet139(AirProject a,out bool? libre,out bool panne){
            if(W.AirWorks is ILectureCivile139 carte)
                return carte.Lire139(a.Guest,a.Host,a.City,a.Tile,out libre,out panne);
            var plot=W.AirWorks?.Read(a.Guest,a.Host,a.City,a.Tile);
            libre=plot?.TerreLibre36;
            panne=!libre.HasValue;
            return plot;
        }
        bool AirAlly(int guest,int host)=>W.Friends(guest,host) || Shield(guest)?.Contains(host)==true;
        bool FightsPartner(int actor,int observer)=>Enumerable.Range(0,W.Count).Any(j=>
            ConfirmedWar(actor,j) && AirAlly(observer,j));
        int PortUtility(int i,int h){
            if(!W.AtPeace(i,h) || Gov(i).LastEnemy==h || Gov(h).LastEnemy==i || W.Air.ShortFuel[i] ||
                W.Countries[i].Revolution || Gov(i).Interim || Gov(i).Crisis || Raising(i) || MarketDebt(i))return -1;
            bool partner=AirAlly(i,h);
            int need=(W.Countries[i].Wars>0?3:0)+(W.Countries[h].Wars>0 && partner?2:0);
            if(need==0 || !partner && Gov(i).Policy!=Doctrine.Coalition || FightsPartner(h,i))return -1;
            return need*10+(partner?15:0)+Math.Min(15,Math.Max(0,Priority(i,h)/4));
        }
        void AirportIdeas(){
            if(W.Air==null || W.Air.Sites.Count==0)return;
            for(int i=0;i<W.Count;i++){
                if(!W.Active(i) || W.Countries[i].Human || !W.Air.Home(i) || W.Countries[i].Net<3 ||
                    S.AirProjects.Any(a=>a.Guest==i && a.Pending(W.Turn)) ||
                    S.Ports.Any(a=>a.Guest==i && (a.Current(W.Turn) || W.Turn-a.Opened<8)))continue;
                int guest=i;
                var pick=W.Air.Sites.Where(f=>CanAskPort(guest,f) &&
                    !S.Ports.Any(a=>a.Host==f.Host && a.Start<0 && a.Current(W.Turn)))
                    .Select(f=>new{Field=f,Score=PortUtility(guest,f.Host)}).Where(x=>x.Score>=25)
                    .OrderByDescending(x=>x.Score).ThenBy(x=>x.Field.Tile).FirstOrDefault();
                if(pick==null)continue;
                var site=pick.Field;
                int rent=Math.Min(50,Math.Max(1,W.Countries[i].Net/20));
                if(W.Bank.Raw(i)/1000L-Promised(i)-Service(i)-Committed(i)<Cushion(i)+rent*6L)continue;
                RequestPort(i,site.Host,site.Tile,site.Key,rent,6,0);
            }
        }
        // Each side keeps half of its own discretionary funds in reserve.
        long AirBudget(int i)=>(W.Bank.Raw(i)/1000L-Promised(i)-Service(i)-Committed(i)-Cushion(i))/2;
        void AirBuildIdeas(){
            if(W.AirWorks==null || W.Air==null || S.Cash.Frozen)return;
            for(int g=0;g<W.Count;g++){
                if(!W.Active(g) || W.Countries[g].Human || !W.Air.Home(g) || W.Air.ShortFuel[g] ||
                    W.Countries[g].Net<3 || S.Ports.Any(a=>a.Guest==g && (a.Current(W.Turn) || W.Turn-a.Opened<8)) ||
                    S.AirProjects.Any(a=>a.Guest==g && (a.Pending(W.Turn) || W.Turn-a.Opened<8)))continue;
                long budget=AirBudget(g);
                if(budget<=0)continue;
                var needs=Enumerable.Range(0,W.Count).Where(h=>W.AtPeace(g,h) && Sanction(g,h)==0)
                    .Select(h=>new{Host=h,Value=PortUtility(g,h)})
                    .Where(x=>x.Value>=25 && !S.AirProjects.Any(a=>a.Host==x.Host && a.Pending(W.Turn)))
                    .ToDictionary(x=>x.Host,x=>x.Value);
                if(needs.Count==0 || !W.AirWorks.Skilled(g))continue;
                // Avoid spending on short hops or on a route with no known point of departure.
                // Ask for a contribution without consulting the host's private accounts or research.
                const int request=40;
                var candidats=W.AirWorks.Explore(g).Where(p=>p!=null && p.Guest==g && needs.ContainsKey(p.Host) &&
                    p.Distance>=8 && p.LandValue>=0 && p.LandValue<=60 && AirProject.Terms(p.Cost,request,6) &&
                    p.Cost-AirProject.Share(p.Cost,request)<=budget).Select(p=>p.Copy())
                    .OrderByDescending(p=>needs[p.Host]+Math.Min(40,p.Distance)-p.LandValue/2-
                        30L*(p.Cost-AirProject.Share(p.Cost,request))/budget)
                    // Among equally useful and equally priced links, spare the
                    // capital's population, then influence. Access is not consumed.
                    .ThenBy(p=>p.Cost).ThenBy(p=>p.Supply.Population).ThenBy(p=>p.Supply.InfluenceRaw)
                    .ThenBy(p=>p.Tile).Where(p=>CanOfferAirport(p,request));
                foreach(var candidat in candidats)
                    if(RequestAirport(candidat,6,request)!=null)break;
            }
        }
        int HostShare(AirProject a,AirPlot plot,int duration){
            int h=a.Host;
            // A first working airport, available fuel and local expertise make the
            // district more useful. A longer transit and scarce land reduce its value.
            int cap=(W.Air.Home(h)?10:30)+(W.AirWorks.Skilled(h)?10:0)+(W.Air.ShortFuel[h]?0:10)
                -(duration>6?10:0)-(plot.LandValue>30?10:0);
            long budget=AirBudget(h);
            for(int part=Math.Min(cap,a.HostPercent);part>0;part-=10)
                if(AirProject.Terms(a.Cost,part,duration) && AirProject.Share(a.Cost,part)<=budget)return part;
            return 0;
        }
        void AirBuildReplies(){
            if(W.AirWorks==null || W.Air==null)return;
            foreach(var a in S.AirProjects.Where(x=>x.Pending(W.Turn) && W.Active(x.Respondent) &&
                !W.Countries[x.Respondent].Human).ToArray()){
                if(S.Cash.Frozen)return;
                int h=a.Host,g=a.Guest;
                var plot=LireProjet139(a,out _,out bool panne);
                // Ni nouvelle échéance ni réponse déduite d’une lecture impossible.
                if(panne && W.AtPeace(g,h) && Sanction(g,h)==0)continue;
                if(!a.Countered){
                    var gov=Gov(h);
                    bool ally=AirAlly(h,g);
                    bool safe=W.AtPeace(h,g) && !gov.Interim && !gov.Crisis && !W.Countries[h].Revolution &&
                        gov.LastEnemy!=g && !FightsPartner(g,h) && Sanction(g,h)==0;
                    bool benefit=ally || (gov.Policy==Doctrine.Trade && !W.Air.Home(h) && W.Countries[g].Wars==0);
                    int duration=Math.Min(a.Duration,ally?12:6);
                    if(!safe || !benefit || a.Duration>duration+6){
                        AnswerAirport(h,a.Id,false,safe && benefit?SortieCivile133.Duree:SortieCivile133.Refus);continue;
                    }
                    if(!a.SameSite(plot) || !plot.Visible || !plot.Valid || !plot.Skilled ||
                        plot.LandValue<0 || plot.LandValue>(ally?60:30)){AnswerAirport(h,a.Id,false,SortieCivile133.Site);continue;}
                    int share=HostShare(a,plot,duration);
                    if(duration==a.Duration && share==a.HostPercent){AnswerAirport(h,a.Id,true);continue;}
                    if(!CounterAirport(h,a,duration,share,out bool interrompu)){
                        if(!interrompu)AnswerAirport(h,a.Id,false);
                        continue;
                    }
                }
                if(!W.Active(g) || W.Countries[g].Human)continue;
                bool agree=W.Air.Home(g) && Sanction(g,h)==0 && PortUtility(g,h)>=25 &&
                    a.Duration>=4 && a.GuestCost<=AirBudget(g);
                AnswerAirport(g,a.Id,agree);
            }
        }
        void AirportReplies(){
            if(W.Air==null)return;
            foreach(var a in S.Ports.Where(x=>x.Current(W.Turn) && x.Start<0 && !W.Countries[x.Host].Human)){
                int h=a.Host,g=a.Guest;
                var site=W.Air.Find(h,a.Tile,a.Key);
                if(site!=null && site.Ready && (!site.Known(g) || !site.TerreLibre36.HasValue) &&
                    W.AtPeace(g,h) && Sanction(g,h)==0 && PortLoan(g,h,a.Credit,a.Id))continue;
                var gov=Gov(h);
                bool ally=AirAlly(h,g);
                bool risk=FightsPartner(g,h);
                bool support=ally && (a.Rent>0 || a.Credit!=0 || W.Countries[g].Wars>0 || gov.Policy==Doctrine.Solidarity);
                bool business=gov.Policy==Doctrine.Trade && a.Rent>=Math.Max(3,W.Countries[h].Net/10);
                bool agree=!gov.Interim && !gov.Crisis && !W.Countries[h].Revolution && gov.LastEnemy!=g &&
                    !risk && (support || business) && (ally || a.Duration<=8) && Sanction(g,h)==0;
                SignPort(h,a.Id,agree);
            }
        }
    }
}
