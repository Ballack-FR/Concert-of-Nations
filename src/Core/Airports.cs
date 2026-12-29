using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed class AirSite {
        internal int Host,Tile;
        internal ulong Key;
        internal uint Visible;
        internal bool Ready;
        internal bool? TerreLibre36;
        internal bool Known(int who)=>Host==who || (Visible & (1u<<who))!=0;
        internal AirSite View()=>new AirSite{Host=Host,Tile=Tile,Key=Key,Ready=Ready};
    }
    sealed class AirportMap {
        internal readonly List<AirSite> Sites=new List<AirSite>();
        internal readonly bool[,] Public;
        internal readonly bool[] ShortFuel;
        internal AirportMap(int n){Public=new bool[n,n];ShortFuel=new bool[n];}
        internal void Add(int host,int tile,ulong key,uint seen,bool ready,bool? libre36=null){
            if(tile<0 || key==0 || host<0 || host>=ShortFuel.Length || Sites.Exists(s=>s.Key==key || s.Tile==tile))
                throw new InvalidDataException("Aéroport ambigu");
            Sites.Add(new AirSite{Host=host,Tile=tile,Key=key,Visible=seen,Ready=ready,TerreLibre36=libre36});
        }
        internal AirSite Find(int host,int tile,ulong key)=>Sites.Find(s=>s.Host==host && s.Tile==tile && s.Key==key);
        internal bool Home(int i)=>Sites.Exists(s=>s.Host==i && s.Ready);
    }
    sealed partial class Frame {
        internal AirportMap Air=null;
    }
    sealed partial class Order {
        public ulong AirKey=0;
        public int RelatedLoan=0;
    }
    sealed partial class Panel {
        internal AirSite[] Airfields=new AirSite[0];
        internal PortDeal[] AccessDeals=new PortDeal[0];
        internal int[] PortLoans=new int[0];
        internal bool AirRead,HasHome;
        internal readonly HashSet<int> PaixAir139i=new HashSet<int>();
    }
    // Une sollicitation du visiteur auprès d'un hôte. Aucun blocage de ses droits
    // acquis, du sens inverse, de la consultation ou de la réponse à un ancien dossier.
    readonly struct DemandeAir139d {
        internal const int Delai=3;
        internal readonly int Ouverte,Reprise;
        internal bool Bloquee=>Ouverte>0 || Reprise>0;
        internal DemandeAir139d(int ouverte,int reprise){Ouverte=ouverte;Reprise=reprise;}
        internal static bool Refus(AirProject a)=>a.Signed<0 && a.End>=0 &&
            (a.Sortie133==SortieCivile133.Refus || a.Sortie133==SortieCivile133.Site || a.Sortie133==SortieCivile133.Duree);
    }
    sealed partial class Panel {
        internal readonly Dictionary<int,DemandeAir139d> Demandes139d=new Dictionary<int,DemandeAir139d>();
    }
    sealed partial class Council {
        DemandeAir139d Demande139d(int guest,int host){
            int ouverte=0,reprise=0;
            foreach(var a in S.Ports){
                if(a.Guest!=guest || a.Host!=host || a.Start>=0)continue;
                if(a.Current(W.Turn))ouverte=Math.Max(ouverte,a.Id);
                else if(a.Refus139d)reprise=Math.Max(reprise,a.End+DemandeAir139d.Delai);
            }
            foreach(var a in S.AirProjects){
                if(a.Guest!=guest || a.Host!=host || a.Signed>=0)continue;
                if(a.Pending(W.Turn))ouverte=Math.Max(ouverte,a.Id);
                else if(DemandeAir139d.Refus(a))reprise=Math.Max(reprise,a.End+DemandeAir139d.Delai);
            }
            return new DemandeAir139d(ouverte,reprise>W.Turn?reprise:0);
        }
    }
    sealed class PortDeal {
        public int Id,Guest,Host,Tile,Rent,Opened,Duration,Credit,Start=-1,Last=-1,Paid,End=-1;
        [Newtonsoft.Json.JsonProperty(DefaultValueHandling=Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public bool Refus139d;
        public int Project; // Zero for existing-airport agreements, including free leases.
        public ulong Key;
        [Newtonsoft.Json.JsonIgnore] internal bool Available;
        [Newtonsoft.Json.JsonIgnore] internal bool Louable36;
        [Newtonsoft.Json.JsonIgnore] internal BlocageCivil129 Obstacle129;
        internal int Until=>Start<0?Opened+3:Start+Duration;
        internal int Partner(int i)=>i==Guest?Host:Guest;
        internal bool Current(int turn)=>End<0 && turn>=Opened && turn<Until;
        internal PortDeal Copy(){
            var row=(PortDeal)MemberwiseClone();
            if(End>=0)row.Obstacle129=BlocageCivil129.Aucun;
            return row;
        }
    }
    sealed partial class Records {
        public List<PortDeal> Ports=new List<PortDeal>();
        void CheckPorts(){
            if(Ports==null || Ports.Count>10000 || Ports.Any(a=>a==null))throw new InvalidDataException("Registre aéroportuaire invalide");
            var log=Cash.Entries.Where(x=>x.Id.StartsWith("air-",StringComparison.Ordinal)).ToLookup(x=>x.Id);
            var ids=new HashSet<int>();var used=new HashSet<int>();var pairs=new HashSet<long>();
            var projects=new HashSet<int>();var delivered=new HashSet<ulong>();
            int count=0;
            foreach(var a in Ports){
                if(a.Id<1 || a.Id>Serial || !ids.Add(a.Id) || a.Guest<0 || a.Guest>=Count || a.Host<0 || a.Host>=Count ||
                   a.Host==a.Guest || a.Tile<0 || a.Key==0 || a.Duration<2 || a.Duration>30 || a.Rent<0 || a.Rent>100000 ||
                   a.Opened<0 || a.Opened>Turn || a.Opened>int.MaxValue-33 || a.Start< -1 || a.Start>Turn ||
                   a.Start>=0 && (a.Start<a.Opened || a.Start>=a.Opened+3) || a.End< -1 || a.End>Turn ||
                   a.End>=0 && a.End<Math.Max(a.Start,a.Opened) || a.Paid<0 || a.Paid>a.Duration || a.Last< -1 ||
                   a.Credit<0 || a.Credit!=0 && (a.Rent!=0 || !Loans.Exists(l=>l.Id==a.Credit && l.Creditor==a.Guest &&
                      l.Debtor==a.Host && l.Program==0 && l.Replaces==0 && l.Start>=0 && l.Start<=a.Opened) ||
                      a.Start>=0 && !used.Add(a.Credit)) ||
                   a.Current(Turn) && !pairs.Add(((long)a.Guest<<32)+(uint)a.Tile))
                    throw new InvalidDataException("Convention aéroportuaire incohérente");
                if(a.Refus139d && (a.Start>=0 || a.End<0 || a.End>=a.Until) ||
                    a.Project<0 || a.Project>0 && (a.Project>=a.Id || !projects.Add(a.Project) || !delivered.Add(a.Key) ||
                    a.Start!=a.Opened || a.Last!=a.Start || a.Rent!=0 || a.Credit!=0 || a.Paid!=0))
                    throw new InvalidDataException("Concession aéroportuaire incohérente");
                var items=log["air-"+a.Id];
                count+=items.Count();
                if(a.Start<0 && (a.Last!=-1 || a.Paid!=0) || a.Start>=0 && a.Last<a.Start ||
                    a.Rent==0 && a.Paid!=0 || a.Last!=-1 && (a.Last<a.Start || a.Last>=a.Until || a.Last>Turn ||
                    a.End>=0 && a.Last>a.End) || items.Count()!=(a.Rent==0?0:a.Paid) ||
                    a.Rent>0 && a.Last!=items.Select(x=>x.Turn).DefaultIfEmpty(-1).Max() ||
                    items.Any(x=>x.From!=a.Guest || x.To!=a.Host || x.Amount!=a.Rent || x.Turn<a.Start || x.Turn>=a.Until))
                    throw new InvalidDataException("Reçus de transport incohérents");
            }
            if(count!=log.Sum(x=>x.Count()))throw new InvalidDataException("Loyer sans convention");
        }
    }
    sealed partial class Council {
        bool PortLoan(int guest,int host,int id,int skip=0){
            return id==0 || (id>0 && Sanction(guest,host)==0 && S.Loans.Exists(l=>l.Id==id && l.Outstanding &&
                l.Creditor==guest && l.Debtor==host && l.Replaces==0 && l.Program==0 && l.Start>=0) &&
                !S.Ports.Exists(a=>a.Credit==id && a.Id!=skip && (a.Start>=0 || a.Current(W.Turn))));
        }
        bool PortEligible(int guest,AirSite site){
            return site!=null && site.Ready && site.TerreLibre36==true && W.Air!=null && W.AtPeace(guest,site.Host) && site.Known(guest) &&
                W.Air.Home(guest) && !W.Air.Public[guest,site.Host] && Sanction(guest,site.Host)<2;
        }
        bool CanAskPort(int guest,AirSite site){
            return PortEligible(guest,site) && !Demande139d(guest,site.Host).Bloquee && !S.Ports.Any(a=>a.Guest==guest && a.Tile==site.Tile &&
                (a.Current(W.Turn) || a.Opened==W.Turn || a.End==W.Turn && a.Start<0));
        }
        internal PortDeal RequestPort(int guest,int host,int tile,ulong key,int rent,int duration,int credit){
            if(!Rules109.Enabled(Modules109.Airports))return null;
            if(S.Turn!=W.Turn || S.Serial==int.MaxValue || W.Turn>int.MaxValue-33 || S.Cash.Frozen ||
                S.Ports.Count>=10000 || duration<2 || duration>30 || rent<0 || rent>100000 || credit<0 ||
                rent>0 && credit!=0 || !CanAskPort(guest,W.Air?.Find(host,tile,key)) || !PortLoan(guest,host,credit) ||
                rent>0 && W.Bank.Raw(guest)<(rent+(long)Promised(guest))*1000)return null;
            var a=new PortDeal{Id=++S.Serial,Guest=guest,Host=host,Tile=tile,Key=key,Rent=rent,Duration=duration,Opened=W.Turn,Credit=credit};
            S.Ports.Add(a);return a;
        }
        // The project already paid for transit. Delivery consumes neither a lease nor a second payment.
        internal PortDeal DeliverAirport(int project,int guest,int host,int tile,ulong key,int duration){
            if(project<=0 || project>S.Serial || S.Serial==int.MaxValue || S.Ports.Count>=10000 ||
                S.Turn!=W.Turn || W.Turn>int.MaxValue-33 || duration<2 || duration>30 || !W.AtPeace(guest,host) ||
                W.Air?.Find(host,tile,key)?.Ready!=true || S.Ports.Exists(a=>a.Project==project ||
                    a.Project>0 && a.Key==key || a.Guest==guest && a.Tile==tile && a.Current(W.Turn)))return null;
            var deal=new PortDeal{Id=++S.Serial,Project=project,Guest=guest,Host=host,Tile=tile,Key=key,
                Opened=W.Turn,Start=W.Turn,Last=W.Turn,Duration=duration};
            S.Ports.Add(deal);
            return deal;
        }
        // Même contrôle public à la lecture et à la signature. Le Trésor du visiteur
        // est vérifié au règlement et lors de son réexamen, jamais dans la projection.
        BlocageCivil129 ObstacleBail129(PortDeal a){
            if(Sanction(a.Guest,a.Host)>=2)return BlocageCivil129.Location;
            if(W.Air==null)return BlocageCivil129.Carte;
            var site=W.Air.Find(a.Host,a.Tile,a.Key);
            if(site!=null && site.TerreLibre36!=true)return BlocageCivil129.Occupation;
            if(!PortEligible(a.Guest,site))return BlocageCivil129.Piste;
            if(!PortLoan(a.Guest,a.Host,a.Credit,a.Id)){
                if(!S.Loans.Exists(l=>l.Id==a.Credit && l.Outstanding))return BlocageCivil129.PretClos;
                return Sanction(a.Guest,a.Host)>0?BlocageCivil129.Financement:BlocageCivil129.Pret;
            }
            return BlocageCivil129.Aucun;
        }
        internal bool SignPort(int who,int id,bool agree){
            var a=S.Ports.Find(x=>x.Id==id);
            if(a==null || a.Host!=who || a.Start>=0 || !a.Current(W.Turn) || W.Turn!=S.Turn || !W.Active(who))return false;
            if(!agree){a.Refus139d=true;a.End=W.Turn;return true;}
            if(S.Cash.Frozen || ObstacleBail129(a)!=BlocageCivil129.Aucun)return false;
            a.Obstacle129=BlocageCivil129.Aucun;
            a.Start=W.Turn;
            if(ServePort(a))return true;
            a.Start=-1;return false;
        }
        bool ReglementBail139c(PortDeal a)=>CanPayAirport(a.Guest,a.Rent) &&
            W.Bank.Raw(a.Host)+a.Rent*1000L<=int.MaxValue;
        bool ServePort(PortDeal a){
            if(a.Last==W.Turn)return true;
            if(a.Rent>0){
                if(!ReglementBail139c(a)){
                    if(a.Last<0)a.Obstacle129=BlocageCivil129.Indisponible139c;
                    return false;
                }
                S.BeginPayment();
                try{
                    if(S.Cash.Pay(W.Bank,"air-"+a.Id,W.Turn,a.Guest,a.Host,a.Rent)!=Outcome.Paid)return false;
                    a.Paid++;a.Last=W.Turn;
                }finally{S.EndPayment();}
            }else a.Last=W.Turn;
            return true;
        }
        bool PortLive(PortDeal a){
            return Rules109.Enabled(Modules109.Airports) && S.Turn==W.Turn && a.Start>=0 && a.Current(W.Turn) && (a.Project>0 || a.Last==W.Turn) && W.AtPeace(a.Guest,a.Host) &&
                PortEligibleLive(a);
        }
        internal bool AirRight(int guest,int host,int tile,ulong key)=>AirPermitRules.Local(AirPolicy(guest,host,tile,key));
        internal void MaintainPorts(bool charge){
            if(!Rules109.Enabled(Modules109.Airports))return;
            if(W.Turn!=S.Turn)return;
            if(!charge)ExpireAirports();
            foreach(var a in S.Ports){
                if(a.End>=0)continue;
                if(!a.Current(W.Turn) || !W.AtPeace(a.Guest,a.Host) || W.Air!=null && W.Air.Find(a.Host,a.Tile,a.Key)==null){
                    a.End=W.Turn;continue;
                }
                // Après un échec, réexaminer la faisabilité sans présenter le motif privé.
                if(a.Start<0 && a.Obstacle129==BlocageCivil129.Indisponible139c && ReglementBail139c(a))
                    a.Obstacle129=BlocageCivil129.Aucun;
                // Free leases can resume between turns. A rent still needs the regular payment pass.
                if((charge || a.Rent==0) && a.Project==0 && !S.Cash.Frozen && a.Start>=0 && a.Last!=W.Turn &&
                    PortEligibleLive(a))ServePort(a);
            }
        }
        bool PortEligibleLive(PortDeal a)=>W.Air?.Find(a.Host,a.Tile,a.Key)?.Ready==true &&
            (a.Project>0 || W.Air.Home(a.Guest) && !W.Air.Public[a.Guest,a.Host]) && Sanction(a.Guest,a.Host)<2;
        bool AirOrder(Order o){
            if(o.Action==Act.RequestPort)return o.Id==0 && RequestPort(o.Who,o.Other,o.ExpectedTile,o.AirKey,o.Amount,o.Periods,o.RelatedLoan)!=null;
            var a=S.Ports.Find(x=>x.Id==o.Id && x.Key==o.AirKey && x.Tile==o.ExpectedTile);
            if(a==null || !a.Current(W.Turn) || a.Guest!=o.Who && a.Host!=o.Who || a.Partner(o.Who)!=o.Other)return false;
            if(o.Action==Act.EndPort){
                if(a.Project>0 || a.Start<0 && a.Guest!=o.Who)return false;
                a.End=W.Turn;return true;
            }
            return (o.Action==Act.SignPort || o.Action==Act.RefusePort) && SignPort(o.Who,o.Id,o.Action==Act.SignPort);
        }
        void ShowPorts(Panel p){
            int me=p.Who;p.AirRead=W.Air!=null;p.HasHome=W.Air?.Home(me)==true;
            for(int h=0;h<W.Count;h++)if(W.AtPeace(me,h)){
                p.PaixAir139i.Add(h);
                var demande=Demande139d(me,h);
                if(demande.Bloquee)p.Demandes139d.Add(h,demande);
            }
            if(p.HasHome){
                p.Airfields=W.Air.Sites.Where(s=>CanAskPort(me,s)).OrderBy(s=>s.Host).ThenBy(s=>s.Tile).Select(s=>s.View()).ToArray();
                p.PortLoans=S.Loans.Where(l=>l.Creditor==me && PortLoan(me,l.Debtor,l.Id)).Select(l=>l.Id).ToArray();
            }
            p.AccessDeals=S.Ports.Where(a=>a.Current(W.Turn) && (a.Host==me || a.Guest==me) && W.AtPeace(a.Guest,a.Host))
                .OrderByDescending(a=>a.Host==me && a.Start<0).ThenByDescending(a=>a.Id).Select(a=>{
                    var row=a.Copy();row.Available=PortLive(a);
                    row.Louable36=a.Start<0 && a.Host==me && W.Air?.Find(a.Host,a.Tile,a.Key)?.TerreLibre36==true;
                    if(a.Start<0){
                        row.Obstacle129=ObstacleBail129(a);
                        if(a.Host==me && row.Obstacle129==BlocageCivil129.Aucun &&
                            (a.Obstacle129==BlocageCivil129.Indisponible139c || p.Raw+a.Rent*1000L>int.MaxValue))
                            row.Obstacle129=BlocageCivil129.Indisponible139c;
                    }
                    return row;
                }).ToArray();
        }
    }
}
