using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Concert {
    sealed class AirPlot {
        public int Guest,Host,Tile,Center,Cost,Distance,LandValue;
        public ulong City;
        public AirContribution Supply;
        public string Name="";
        public bool Skilled,Visible,Valid;
        internal bool? TerreLibre36; // Observation locale du devis, jamais enregistrée.
        // Current sponsor's own information for comparing visible sites only.
        // Never part of the price, the order or the saved contract.
        internal bool GeneralAccess,ShortFuel;
        internal bool ValidQuote=>City!=0 && Cost>0 && Cost<=Ledger.Limit && Supply.Valid && Supply.Source!=City;
        internal bool SameQuote(AirPlot other)=>other!=null && ValidQuote && Guest==other.Guest &&
            Host==other.Host && City==other.City && Center==other.Center && Tile==other.Tile &&
            Cost==other.Cost && Supply.Same(other.Supply);
        internal AirPlot Copy()=>(AirPlot)MemberwiseClone();
    }
    enum AirBuildResult { Failed, Started, Built, Uncertain, LectureImpossible139 }
    interface IAirWorks {
        bool Skilled(int guest);
        bool Transferred(AirProject project);
        IEnumerable<AirPlot> Explore(int guest);
        AirPlot Read(int guest,int host,ulong city,int tile);
        AirBuildResult Build(AirPlot plot,out ulong district);
        void Refresh(Frame w);
    }
    sealed class AirProject {
        public int Id,Guest,Host,Tile,Center,Cost,Duration,Opened,Signed=-1,End=-1;
        // Absent from older journals, where the builder paid the whole quote.
        public int HostPercent;
        public bool Countered;
        [Newtonsoft.Json.JsonProperty(DefaultValueHandling=Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public SortieCivile133 Sortie133;
        [Newtonsoft.Json.JsonIgnore] internal BlocageCivil129 Obstacle129;
        internal int Respondent=>Countered?Guest:Host;
        internal int HostCost=>Share(Cost,HostPercent);
        internal int GuestCost=>Cost-HostCost;
        internal static int Share(int cost,int hostPercent)=>(int)((cost*(long)hostPercent+50)/100);
        internal static bool ValidShare(int percent)=>percent>=0 && percent<=90 && percent%10==0;
        internal static bool Terms(int cost,int percent,int duration)=>duration>=2 && duration<=30 &&
            cost>0 && cost<=Ledger.Limit && ValidShare(percent) &&
            (percent==0 || Share(cost,percent)>0 && Share(cost,percent)<cost);
        internal bool SameSite(AirPlot plot)=>plot!=null && plot.Guest==Guest && plot.Host==Host && plot.City==City &&
            plot.Center==Center && plot.Tile==Tile && plot.Cost==Cost && plot.Supply.Same(Supply);
        public ulong City,Key;
        public AirContribution Supply;
        public string Name="";
        internal int Partner(int who)=>who==Guest?Host:Guest;
        internal bool Pending(int turn)=>Signed<0 && End<0 && turn>=Opened && turn-Opened<3;
        internal AirProject Copy()=>(AirProject)MemberwiseClone();
    }
    sealed partial class Order {
        public int HostPercent;
        public AirContribution Supply;
        internal bool MatchesAirport(AirPlot plot)=>plot!=null && plot.ValidQuote && plot.Guest==Who &&
            AirProject.Terms(Amount,HostPercent,Periods) &&
            plot.Host==Other && plot.City==AirKey && plot.Tile==ExpectedTile && plot.Cost==Amount && plot.Supply.Same(Supply);
        internal bool MatchesAirSite(AirProject a)=>a.Id==Id && a.City==AirKey && a.Tile==ExpectedTile &&
            a.Cost==Amount && AirProject.Terms(Amount,HostPercent,Periods) &&
            Supply.Valid && Supply.Source!=AirKey && a.Supply.Same(Supply);
        internal bool MatchesAirport(AirProject a)=>MatchesAirSite(a) && a.Duration==Periods && a.HostPercent==HostPercent;
    }
    sealed partial class Frame {
        internal IAirWorks AirWorks=null;
    }
    sealed partial class Panel {
        internal AirPlot[] AirPlots=new AirPlot[0];
        internal AirProject[] AirProjects=new AirProject[0],AirDelivered=new AirProject[0];
        internal bool AirSkilled=false;
    }
    sealed partial class Records {
        public List<AirProject> AirProjects=new List<AirProject>();
        // The build receipt and the district right are the two independent proofs of delivery.
        void CheckAirProjects(){
            if(AirProjects==null || AirProjects.Count>10000)throw new InvalidDataException("Registre de construction absent ou excessif");
            var rights=Ports.Where(p=>p.Project>0).ToDictionary(p=>p.Project);
            var paid=Cash.Entries.Where(r=>r.Id.StartsWith("piste-",StringComparison.Ordinal)).ToLookup(r=>r.Id);
            var ids=new HashSet<int>(Ports.Select(p=>p.Id));
            var sites=new HashSet<int>();
            int delivered=0,expected=0;
            foreach(var a in AirProjects){
                if(a==null || a.Id<1 || a.Id>Serial || !ids.Add(a.Id) || a.City==0 || a.Center<0 ||
                    a.Tile<0 || a.Center==a.Tile || a.Guest<0 || a.Host<0 || a.Guest>=Count || a.Host>=Count ||
                    a.Guest==a.Host || !AirProject.Terms(a.Cost,a.HostPercent,a.Duration) ||
                    !a.Supply.Valid || a.Supply.Source==a.City ||
                    a.Opened<0 || a.Opened>Turn || a.Opened>int.MaxValue-33 || a.Signed< -1 || a.Signed>Turn ||
                    a.End< -1 || a.End>Turn || a.End>=0 && a.End<a.Opened || a.Name==null || a.Name.Length>256 ||
                    a.Pending(Turn) && !sites.Add(a.Tile))
                    throw new InvalidDataException("Projet d’aéroport incohérent");
                if(a.Signed<0){
                    if(a.Key!=0)throw new InvalidDataException("Piste non financée");
                    continue;
                }
                delivered++;
                bool Proof(string id,int payer,int amount,int before){
                    var receipts=paid[id];
                    if(amount==0)return !receipts.Any();
                    expected++;
                    return receipts.Count()==1 && receipts.All(r=>r.Turn==a.Signed && r.From==payer && r.To==Count+1 &&
                        r.Amount==amount && r.CreditBefore==before);
                }
                if(a.Key==0 || a.Signed<a.Opened || a.Signed-a.Opened>=3 || a.End!=-1 ||
                    !rights.TryGetValue(a.Id,out var port) || port.Guest!=a.Guest || port.Host!=a.Host ||
                    port.Key!=a.Key || port.Tile!=a.Tile || port.Start!=a.Signed || port.Duration!=a.Duration ||
                    !Proof("piste-"+a.Id,a.Guest,a.GuestCost,0) ||
                    !Proof("piste-hote-"+a.Id,a.Host,a.HostCost,a.GuestCost*1000))
                    throw new InvalidDataException("Concession sans preuve de livraison ou de règlement");
            }
            if(delivered!=rights.Count || expected!=paid.Sum(g=>g.Count()))
                throw new InvalidDataException("Droit de transit ou règlement sans chantier");
        }
    }
    sealed partial class Council {
        bool ChantierSanctionne129(int guest,int host)=>Sanction(guest,host)>=2;
        bool ValidAirSite(AirPlot plot,int skip=0){
            if(plot==null || plot.TerreLibre36!=true || W.Air==null || W.AirWorks==null || !plot.Skilled || !plot.Visible || !plot.Valid ||
                plot.Tile<0 || plot.Center<0 || plot.Tile==plot.Center || !plot.ValidQuote ||
                !W.AtPeace(plot.Guest,plot.Host) || ChantierSanctionne129(plot.Guest,plot.Host) ||
                W.Air.Sites.Any(f=>f.Tile==plot.Tile))return false;
            return !S.Projets29.Any(a=>a.Tile==plot.Tile && a.Pending(W.Turn)) && !S.AirProjects.Any(a=>a.Id!=skip && a.Tile==plot.Tile &&
                (a.Pending(W.Turn) || a.Host==plot.Host &&
                    (a.Opened==W.Turn || a.End==W.Turn || a.Signed==W.Turn)));
        }
        bool CanPayAirport(int who,int amount)=>amount==0 || W.Bank.Raw(who)>=(amount+(long)Promised(who))*1000;
        internal bool CanFundAirport(AirPlot plot)=>CanOfferAirport(plot,0);
        bool CanOfferAirport(AirPlot plot,int percent)=>CanPrepareAirport(plot,0) && !Demande139d(plot.Guest,plot.Host).Bloquee &&
            CanPayAirport(plot.Guest,plot.Cost-AirProject.Share(plot.Cost,percent));
        bool CanPrepareAirport(AirPlot plot,int skip){
            if(!Rules109.Enabled(Modules109.Airports))return false;
            return S.Turn==W.Turn && S.Unchanged(S.CashSequence) && W.Turn<=int.MaxValue-33 &&
                S.Serial<=(skip==0?int.MaxValue-2:int.MaxValue-1) && S.Ports.Count<10000 &&
                (skip!=0 || S.AirProjects.Count<10000) && ValidAirSite(plot,skip) &&
                W.AirWorks.Skilled(plot.Guest);
        }
        internal AirProject RequestAirport(AirPlot plot,int duration,int hostPercent=0){
            if(plot==null || !AirProject.Terms(plot.Cost,hostPercent,duration))return null;
            // A provider can reuse its own plot object during the next read.
            plot=plot.Copy();
            if(!CanOfferAirport(plot,hostPercent))return null;
            var site=W.AirWorks.Read(plot.Guest,plot.Host,plot.City,plot.Tile);
            if(!plot.SameQuote(site) || !CanOfferAirport(site,hostPercent))return null;
            var a=new AirProject{Id=++S.Serial,Guest=site.Guest,Host=site.Host,City=site.City,Center=site.Center,
                Name=site.Name??"",Tile=site.Tile,Cost=site.Cost,Supply=site.Supply,Duration=duration,Opened=W.Turn,HostPercent=hostPercent};
            S.AirProjects.Add(a);
            S.Note(a.Guest,a.Host,"Offre envoyée");
            return a;
        }
        void CloseAirport(AirProject a,bool failed=false){
            if(a.Signed>=0 || a.End>=0)return;
            a.End=W.Turn;
            if(failed)a.Sortie133=SortieCivile133.Annulation;
            S.Note(a.Guest,a.Host,failed?"Chantier annulé • aucun frais":"Proposition de construction close");
        }
        void ExpireAirports(){
            foreach(var a in S.AirProjects)
                if(a.Signed<0 && a.End<0 && (!a.Pending(W.Turn) || !W.AtPeace(a.Guest,a.Host) ||
                    W.AirWorks?.Transferred(a)==true))CloseAirport(a);
        }
        bool CounterAirport(int who,AirProject a,int duration,int hostPercent)=>
            CounterAirport(who,a,duration,hostPercent,out _);
        bool CounterAirport(int who,AirProject a,int duration,int hostPercent,out bool panne){
            panne=false;
            int stamp=S.CashSequence;
            if(a.Host!=who || a.Countered || !a.Pending(W.Turn) || !S.Unchanged(stamp) || S.Turn!=W.Turn ||
                !AirProject.Terms(a.Cost,hostPercent,duration) || duration==a.Duration && hostPercent==a.HostPercent)return false;
            var plot=LireProjet139(a,out _,out panne)?.Copy();
            if(panne)return false;
            if(!a.SameSite(plot) || !CanPrepareAirport(plot,a.Id) || !CanPayAirport(who,AirProject.Share(a.Cost,hostPercent)) ||
                !a.Pending(W.Turn) || a.Countered || !S.Unchanged(stamp))return false;
            a.Duration=duration;a.HostPercent=hostPercent;a.Countered=true;
            S.Note(a.Host,a.Guest,"Contre-offre");
            return true;
        }
        internal bool AnswerAirport(int who,int id,bool agree,SortieCivile133 refus=SortieCivile133.Refus){
            var a=S.AirProjects.Find(d=>d.Id==id);
            int stamp=S.CashSequence;
            if(a==null || who!=a.Respondent || !a.Pending(W.Turn) || S.Turn!=W.Turn ||
                !W.Active(who) || !S.Unchanged(stamp))return false;
            if(!agree){a.Sortie133=refus;CloseAirport(a);return true;}
            var plot=LireProjet139(a,out _,out bool panne)?.Copy();
            if(panne)return false;
            bool valid=AirProject.Terms(a.Cost,a.HostPercent,a.Duration) && a.SameSite(plot) && CanPrepareAirport(plot,a.Id) &&
                CanPayAirport(a.Guest,a.GuestCost) && CanPayAirport(a.Host,a.HostCost);
            if(who!=a.Respondent || !a.Pending(W.Turn) || !S.Unchanged(stamp))return false;
            if(!valid){CloseAirport(a,true);return false;}
            return PurchaseAirport(a,plot,stamp,who);
        }
        // A buyout pays for a service. The host does not receive a spendable grant.
        // Stage both receipts until a unique, operational district is confirmed.
        bool PurchaseAirport(AirProject a,AirPlot plot,int stamp,int who){
            var funds=new Expense(W.Bank);
            var pending=new Ledger();
            int guestBefore=W.Bank.Raw(a.Guest),hostBefore=W.Bank.Raw(a.Host),escrow=W.Count+1;
            int guestCost=a.GuestCost,hostCost=a.HostCost;
            bool Paid()=>W.Bank.Raw(a.Guest)==guestBefore-guestCost*1000L && W.Bank.Raw(a.Host)==hostBefore-hostCost*1000L;
            bool Charge(){
                try{
                    return pending.Pay(funds,"piste-"+a.Id,W.Turn,a.Guest,escrow,guestCost)==Outcome.Paid &&
                        W.Bank.Raw(a.Host)==hostBefore && (hostCost==0 ||
                        pending.Pay(funds,"piste-hote-"+a.Id,W.Turn,a.Host,escrow,hostCost)==Outcome.Paid) && Paid();
                }catch(Exception){
                    // A native balance read can fail between the two charges.
                    // No construction has begun, so compensate confirmed receipts.
                    return false;
                }
            }
            bool Cancel(bool conserver=false){
                // Reverse only our own exact debits. A failed second debit is already
                // compensated by Ledger.Pay, so it has no staged receipt.
                var reverse=new Ledger();
                bool restored=!pending.Frozen;
                for(int i=pending.Entries.Count-1;i>=0;i--){
                    var r=pending.Entries[i];
                    if(W.Bank.Raw(r.From)!=r.DebitAfter ||
                        reverse.Pay(funds,"annulation-"+r.Id,W.Turn,escrow,r.From,r.Amount)!=Outcome.Paid)restored=false;
                }
                if(!restored || funds.Raw(escrow)!=0 || W.Bank.Raw(a.Host)!=hostBefore || W.Bank.Raw(a.Guest)!=guestBefore)
                    S.Cash.Frozen=true;
                else if(!conserver)CloseAirport(a,true);
                return false;
            }
            if(who!=a.Respondent || !S.Unchanged(stamp))return false;
            S.BeginPayment();
            try{
                // BeginPayment advances the captured even generation by one.
                if(S.CashSequence!=unchecked(stamp+1) || S.Turn!=W.Turn || !a.Pending(W.Turn))return false;
                if(!Charge())return Cancel();
                var built=W.AirWorks.Build(plot,out var key);
                if(built==AirBuildResult.LectureImpossible139 && key==0)return Cancel(true);
                if(built==AirBuildResult.Failed && key==0)return Cancel();
                if(!Paid()){S.Cash.Frozen=true;return false;}
                if(built!=AirBuildResult.Built || key==0){S.Cash.Frozen=true;return false;}
                W.AirWorks.Refresh(W);
                var deal=DeliverAirport(a.Id,a.Guest,a.Host,a.Tile,key,a.Duration);
                if(deal==null){S.Cash.Frozen=true;return false;}
                a.Key=key;a.Signed=W.Turn;
                S.Cash.Entries.AddRange(pending.Entries);
                S.Cash.Check(W.Count+2,W.Turn);
                S.Note(a.Guest,a.Host,"Aéroport mis en service • transit jusqu’au tour "+(deal.Until-1)+" inclus");
                return true;
            }catch(Exception){
                // Native code may already have changed the city. Do not retry or invent a refund.
                S.Cash.Frozen=true;
                return false;
            }finally{S.EndPayment();}
        }
        bool AirportBuildOrder(Order o){
            if(!W.Met(o.Who,o.Other) || o.AirKey==0 || o.ExpectedTile<0)return false;
            if(o.Action==Act.ProposeAirport){
                if(o.Id!=0 || W.AirWorks==null)return false;
                var plot=W.AirWorks.Read(o.Who,o.Other,o.AirKey,o.ExpectedTile);
                return o.MatchesAirport(plot) && RequestAirport(plot,o.Periods,o.HostPercent)!=null;
            }
            var a=S.AirProjects.Find(d=>o.MatchesAirSite(d) && d.Pending(W.Turn));
            if(a==null || (a.Guest!=o.Who && a.Host!=o.Who) || a.Partner(o.Who)!=o.Other)return false;
            if(o.Action==Act.CounterAirport)return CounterAirport(o.Who,a,o.Periods,o.HostPercent);
            if(!o.MatchesAirport(a))return false;
            if(o.Action==Act.WithdrawAirport && a.Respondent!=o.Who){CloseAirport(a);return true;}
            return (o.Action==Act.AcceptAirport || o.Action==Act.RefuseAirport) &&
                AnswerAirport(o.Who,a.Id,o.Action==Act.AcceptAirport);
        }
        void ShowAirProjects(Panel p){
            int me=p.Who;
            bool shared(AirProject x)=>(x.Guest==me || x.Host==me) && W.AtPeace(x.Guest,x.Host);
            // Les dossiers clos ne doivent ni gonfler les tâches ni réserver une piste.
            bool archive(int visiteur,int hote){
                int autre=me==visiteur?hote:me==hote?visiteur:-1;
                return autre>=0 && autre<W.Count && (W.Met(me,autre) || !W.Active(autre));
            }
            p.Clos133=S.AirProjects.Where(a=>a.Signed<0 && a.End>=0 && archive(a.Guest,a.Host))
                .OrderByDescending(a=>a.End).ThenByDescending(a=>a.Id).Select(a=>{
                    // LieuClos133 dépend de la visibilité actuelle, jamais du nom sauvegardé.
                    var copie=a.Copy();copie.Name="";return copie;
                }).ToArray();
            p.Archives134=ArchiveAir134.Lire(p,S.Ports.Where(a=>
                a.End>=0 && archive(a.Guest,a.Host)),
                S.AirProjects.Where(a=>a.Signed>=0 && a.End<0 && archive(a.Guest,a.Host)).ToDictionary(a=>a.Id));
            p.AirProjects=S.AirProjects.Where(a=>a.Pending(W.Turn) && shared(a))
                .OrderByDescending(a=>a.Respondent==me).ThenByDescending(a=>a.Id).Select(a=>{
                    var row=a.Copy();
                    if(ChantierSanctionne129(a.Guest,a.Host))row.Obstacle129=BlocageCivil129.Chantier;
                    else if(W.Air==null || W.AirWorks==null)row.Obstacle129=BlocageCivil129.Carte;
                    else if(a.Respondent==me){
                        // Le même terrain et le même devis doivent rester valables à la signature.
                        // Ne jamais déduire le solde de l’autre partie de ce diagnostic.
                        var actuel=LireProjet139(a,out var libre,out bool panne)?.Copy();
                        if(panne)row.Obstacle129=BlocageCivil129.Carte;
                        else if(libre==false)row.Obstacle129=BlocageCivil129.Occupation;
                        else if(!a.SameSite(actuel))row.Obstacle129=BlocageCivil129.Devis;
                        else if(!CanPrepareAirport(actuel,a.Id))row.Obstacle129=ValidAirSite(actuel,a.Id)?
                            BlocageCivil129.Indisponible139c:BlocageCivil129.Devis;
                    }
                    return row;
                }).ToArray();
            var active=new HashSet<int>(p.AccessDeals.Where(a=>a.Project>0).Select(a=>a.Project));
            p.AirDelivered=S.AirProjects.Where(a=>active.Contains(a.Id) && shared(a)).Select(a=>a.Copy()).ToArray();
            p.AirSkilled=W.AirWorks?.Skilled(me)==true;
            if(!p.AirSkilled || W.Air==null)return;
            p.AirPlots=W.AirWorks.Explore(me).Where(s=>s!=null && s.Guest==me && !p.Demandes139d.ContainsKey(s.Host) && ValidAirSite(s))
                .OrderBy(s=>s.Host).ThenBy(s=>s.City).ThenBy(s=>s.LandValue).ThenBy(s=>s.Tile)
                .Select(s=>{
                    var row=s.Copy();
                    row.GeneralAccess=W.Air.Public[me,row.Host];
                    row.ShortFuel=W.Air.ShortFuel[me];
                    return row;
                }).ToArray();
        }
    }
}
