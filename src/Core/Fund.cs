using System;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace Concert {
    enum Decision { Revision,Ballot,Denied,Review,Hold,Paid,Stopped }
    sealed class Seat {
        public int Empire,Quota,Vote;
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
        public int? TourVote132;
        public bool Suspended;
        public Seat Copy(){return (Seat)MemberwiseClone();}
    }
    sealed class Rescue {
        public int Id,Borrower,Requested,Granted,Opened,Close,Score,Target,Drawn,Tranches,Next=-1,Missed;
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
        public int? TourCloture132;
        public bool LongTerm;
        [JsonProperty(DefaultValueHandling=DefaultValueHandling.Ignore)]
        public bool Pair117;
        // Zero preserves the original terms of outstanding votes and counteroffers.
        [JsonProperty(DefaultValueHandling=DefaultValueHandling.Ignore)]
        public int InitialLimit118;
        // Absent on previously signed dossiers, including their undrawn tranches.
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
        public List<int> AccrualTurns;
        // Only a partially settled day needs a boundary. Earlier saves and
        // ordinary payments retain their existing calendar and wire format.
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
        public Dictionary<int,int> FirstDeferred115;
        public Decision Stage;
        public string Reason="";
        public Seat[] Seats=new Seat[0];
        [JsonIgnore] public int Length {get{return LongTerm?10:8;}}
        [JsonIgnore] public int Parts {get{return LongTerm?3:1;}}
        [JsonIgnore] public int Eligible=>Seats.Count(s=>!s.Suspended);
        [JsonIgnore] int VotingCapital=>Seats.Where(s=>!s.Suspended).Sum(s=>s.Quota);
        [JsonIgnore] public int Power=>2*Eligible*VotingCapital;
        [JsonIgnore] public int Yes {get{int all=VotingCapital,n=Eligible;return Seats.Where(s=>s.Vote==1).Sum(s=>all+s.Quota*n);}}
        [JsonIgnore] public int Voted {get{return Seats.Count(s=>s.Vote!=0);}}
        [JsonIgnore] public int Quorum=>Pair117?1:Math.Max(2,(Eligible+1)/2);
        [JsonIgnore] public bool Approved {get{return Voted>=Quorum && 2L*Yes>Power;}}
        [JsonIgnore] public int Reserved {get{return Stage==Decision.Ballot || Stage==Decision.Review || Stage==Decision.Hold?Granted-Drawn:0;}}
        public int Size(int k){return k+1==Parts?Granted-(Parts-1)*(Granted/Parts):Granted/Parts;}
        public bool Valid(int count,int serial,int turn){
            if(Id<1 || Id>serial || Borrower<0 || Borrower>=count || Requested<Granted || Requested>1000000 ||
                Granted<Parts*Length || Opened<0 || Opened>turn || Close<Opened || Tranches<0 || Tranches>Parts ||
                Score<0 || Score>100 || Reason==null || Missed<0 || Drawn<0 || Drawn>Granted ||
                !Enum.IsDefined(typeof(Decision),Stage) || Seats==null || Seats.Length>=count ||
                (Pair117?Seats.Length!=1 || LongTerm || InitialLimit118==0 && Granted>FundRule16.PairLimit:Seats.Length<2) ||
                InitialLimit118!=0 && (LongTerm || InitialLimit118<Granted || InitialLimit118>Urgency118.Maximum) ||
                Seats.Any(s=>s==null || s.Empire<0 || s.Empire>=count || s.Empire==Borrower || s.Quota<10 || s.Quota>FundRule16.MaxReserve ||
                    Math.Abs((long)s.Vote)>1 || s.Suspended && s.Vote!=0) ||
                Seats.Sum(s=>(long)s.Quota)>FundRule16.MaxReserve || Seats.GroupBy(x=>x.Empire).Any(g=>g.Count()!=1))return false;
            if(Drawn>0 && !Approved || (Stage==Decision.Paid)!=(Drawn==Granted))return false;
            if((Stage==Decision.Ballot || Stage==Decision.Denied || Stage==Decision.Revision) && Drawn>0)return false;
            if((Stage==Decision.Hold || Stage==Decision.Review) && (!LongTerm || Tranches==0 || Next<Opened))return false;
            return true;
        }
        public Rescue Copy(){
            var p=(Rescue)MemberwiseClone();p.Seats=Seats.Select(s=>s.Copy()).ToArray();
            if(AccrualTurns!=null)p.AccrualTurns=new List<int>(AccrualTurns);
            if(FirstDeferred115!=null)p.FirstDeferred115=new Dictionary<int,int>(FirstDeferred115);
            return p;
        }
    }
    sealed partial class Council {
        Seat[] Electors(int borrower){
            return S.Shares.Where(q=>q.Member!=borrower && q.Closed<0 && Participates(q.Member) && W.Met(q.Member,borrower) && FundSanctionLevel(q.Member)<3)
                .Select(q=>new Seat{Empire=q.Member,Quota=q.Amount}).ToArray();
        }
        bool PairEligible117(int borrower,int electors)=>electors==1 &&
            S.Shares.Count(q=>q.Member!=borrower && q.Closed<0 && Participates(q.Member))==1;
        // Service includes suspended debts, unlike the next payment on the desk.
        static long FundThreshold(int net,int service)=>
            Math.Max(50L,Math.Max(0,net)+2L*service+3L*Math.Max(0,-(long)net));
        long FundLossHistory(int borrower,out int last){
            long total=0;last=-1;
            foreach(var l in S.Loans)if(l.Program>0 && l.Debtor==borrower && l.Loss>0){
                total+=l.Loss;last=Math.Max(last,l.Last);
            }
            return total;
        }
        public int FundLimit(int i,bool detailed,out string why,int except=0)=>
            FundCapacity(i,detailed,out why,except,false);
        int FundCapacity(int i,bool detailed,out string why,int except,bool ballot,Panel projection=null){
            if(!FundOpen109 || !W.Active(i)){why="Opérations du Fonds indisponibles pour le moment.";return 0;}
            if(FundSanctionLevel(i)>0){why=FundSuspension;return 0;}
            if(W.Countries[i].Era<5){why="Adhésion à partir de l’ère industrielle";return 0;}
            if(!Participates(i)){
                why=Quotas(i)==0?"Devenez membre du Fonds pour demander un prêt.":
                    "Emprunt indisponible pendant le retrait du Fonds.";
                return 0;
            }
            var me=W.Countries[i];
            if(detailed && me.Era<6){why="Programme à partir de l’ère contemporaine";return 0;}
            // RefreshFundSeats already checked the final electorate, including votes cast before sanctions.
            var prior=except==0?null:S.Rescues.Find(x=>x.Id==except);
            bool pair=prior?.Pair117??false;
            // Une révision n'a pas encore reçu de bulletin. La présence d'un
            // deuxième électeur autorise le scrutin ordinaire au montant proposé.
            if(pair && prior.Stage==Decision.Revision && Electors(i).Length>=2)pair=false;
            if(!ballot){
                int voters=Electors(i).Length;
                bool eligible=!detailed && PairEligible117(i,voters);
                if(prior==null)pair=eligible;
                if(pair?!eligible:voters<2){why="Deux autres membres connus sont requis";return 0;}
            }
            if(S.Rescues.Any(x=>x.Id!=except && x.Borrower==i && (x.Reserved>0 || x.Stage==Decision.Revision || x.Opened==W.Turn)) ||
                S.Loans.Any(l=>l.Program>0 && l.Debtor==i && l.Outstanding)){
                why="Un dossier ou un remboursement est déjà ouvert";return 0;
            }
            int memory=Duration(15);
            if(FundLossHistory(i,out int last)>0 && W.Turn-last<memory){
                why="Après une perte du Fonds, nouvelle demande possible au tour "+(last+memory);return 0;
            }
            int rating=CreditRating(i);
            if(rating<35 || S.Loans.Any(l=>l.Debtor==i && l.Status==Phase.Missed)){
                why="Défaut ou note inférieure à 35 sur 100";return 0;
            }
            int service=Service(i),cash=W.Bank.Raw(i)/1000;
            if(cash>=FundThreshold(me.Net,service)){
                why="Trésorerie suffisante au regard du solde et du service";return 0;
            }
            int quota=Quotas(i);
            long capacity=Math.Max(0,me.Net)+Math.Max(0,cash)/6L-service;
            if(detailed)capacity+=Math.Max(0,quota/8L+Math.Min(0,me.Net));
            int cap=Math.Min(AvailableFunds(except),quota*(detailed?5:2));
            if(detailed)cap=(int)Math.Min(cap,Math.Min(250000L,Math.Max(0,capacity)*7));
            else{
                // Membership changes cannot rewrite an open offer. All other
                // checks, including available funds and ability, remain live.
                int bound=prior==null?UrgentBound118(out _):prior.InitialLimit118;
                if(bound==0 && prior!=null)bound=pair?FundRule16.PairLimit:Urgency118.Maximum;
                int ability=Urgency118.Ability(capacity);
                if(projection!=null)projection.UrgentAbility118=ability;
                cap=Math.Min(cap,Math.Min(ability,Math.Min(bound,Urgency118.Maximum)));
            }
            if(cap<FundRule16.Minimum(detailed)){why="Réserve ou capacité de remboursement insuffisante";return 0;}
            why="Plafond    "+cap+"    •    Note    "+rating+"/100    •    Service    "+service;
            return cap;
        }
        void FundState(Rescue p,Decision next,string why){
            if(p.Stage==Decision.Ballot && next!=Decision.Ballot)p.TourCloture132=W.Turn;
            p.Stage=next;p.Reason=why;
            S.Note(W.Count,p.Borrower,"Dossier n° "+p.Id+" • "+why);
        }
        public Rescue Help(int who,int amount,bool program){
            if(W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) || amount<FundRule16.Minimum(program) || amount>FundRule16.MaxRequest)return null;
            string why;int limit=FundLimit(who,program,out why);
            if(limit<=0)return null;
            int net=W.Countries[who].Net;
            var p=new Rescue{Id=++S.Serial,Borrower=who,Requested=amount,Granted=Math.Min(limit,amount),LongTerm=program,
                Opened=W.Turn,Close=W.Turn+3,Score=CreditRating(who),Target=net>=0?Math.Max(0,net*3/4):net+Math.Max(1,(-net+3)/4),
                Seats=Electors(who),AccrualTurns=new List<int>()};
            p.Pair117=p.Seats.Length==1;
            if(!program)p.InitialLimit118=limit;
            S.Rescues.Add(p);
            if(limit<amount)FundState(p,Decision.Revision,"Contre-offre de "+p.Granted+" • accord du demandeur requis");
            else FundState(p,Decision.Ballot,"Scrutin ouvert • clôture T"+p.Close);
            return p;
        }
        public bool ReviewOffer(int who,int id,bool agree){
            var p=S.Rescues.Find(x=>x.Id==id);
            if(p==null || !FundOpen109 || p.Borrower!=who || !Participates(who) || !S.Unchanged(S.CashSequence) || p.Stage!=Decision.Revision || p.Close<=W.Turn || W.Turn!=S.Turn)return false;
            if(!agree){FundState(p,Decision.Denied,"Contre-offre déclinée");return true;}
            string why;
            if(FundLimit(who,p.LongTerm,out why,id)<p.Granted){FundState(p,Decision.Denied,why.StartsWith("Plafond ",StringComparison.Ordinal)?"Plafond révisé":"Plafond révisé • "+why);return false;}
            p.Seats=Electors(who);p.Pair117=p.Seats.Length==1;p.Close=W.Turn+3;p.Score=CreditRating(who);
            FundState(p,Decision.Ballot,"Montant révisé accepté • scrutin ouvert jusqu’au tour "+p.Close);
            return true;
        }
        public bool Ballot(int who,int id,bool yes){
            var p=S.Rescues.Find(x=>x.Id==id);
            if(p==null || !FundOpen109 || !Participates(p.Borrower) || !W.Met(who,p.Borrower) ||
               W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) || !Participates(who) || p.Stage!=Decision.Ballot || p.Close<=W.Turn || p.Borrower==who)return false;
            var v=p.Seats.FirstOrDefault(e=>e.Empire==who);
            if(v==null || v.Vote!=0 || FundSanctionLevel(who)>=3 || !RefreshFundSeats(p))return false;
            SettleBallot(p,v,yes);
            return true;
        }
        // A snapshot must never record a decisive vote without its financial outcome.
        // On expiry ServiceFund closes the same ballot without adding another vote.
        void SettleBallot(Rescue p,Seat seat=null,bool yes=false){
            S.BeginPayment();
            try{
                if(seat!=null){
                    seat.Vote=yes?1:-1;seat.TourVote132=W.Turn;
                    S.Note(W.Count,seat.Empire,"Dossier n° "+p.Id+" • "+(yes?"vote favorable":"vote défavorable"));
                    if(p.Voted!=p.Eligible)return;
                }
                DecideFund115(p);
            }catch{S.Cash.Frozen=true;throw;}
            finally{S.EndPayment();}
        }
        void DecideFund115(Rescue p){
            if(FundSanctionLevel(p.Borrower)>0){FundState(p,Decision.Stopped,FundSuspension);return;}
            if(!p.Approved){FundState(p,Decision.Denied,p.Voted<p.Quorum?"Quorum non atteint":"Majorité pondérée insuffisante");return;}
            if(FundCapacity(p.Borrower,p.LongTerm,out string why,p.Id,true)<p.Granted){
                FundState(p,Decision.Stopped,why.StartsWith("Plafond ",StringComparison.Ordinal)?"Plafond révisé":"Plafond révisé • "+why);return;
            }
            IssueDraw(p);
        }
        void Draw(Rescue p){
            // A later tranche has no ballot of its own.
            S.BeginPayment();
            try{IssueDraw(p);}finally{S.EndPayment();}
        }
        void IssueDraw(Rescue p){
            var l=new Loan{Id=++S.Serial,Creditor=W.Count,Debtor=p.Borrower,Initiator=W.Count,Program=p.Id,Amount=p.Size(p.Tranches),
                Length=p.Length,Percent=1,Opened=W.Turn};
            S.Loans.Add(l);
            if(!Issue(l,null)){FundState(p,Decision.Stopped,"Versement interrompu • vérifier la caisse");return;}
            p.Drawn+=l.Amount;p.Tranches++;p.Missed=0;
            if(p.AccrualTurns!=null)S.ScheduleFund(p);
            if(p.Tranches==p.Parts){
                p.Next=-1;FundState(p,Decision.Paid,"Versements achevés • échéances dans Prêts");
            }else{
                p.Next=W.Turn+2;FundState(p,Decision.Review,"Tranche "+p.Tranches+" versée • revue au tour "+p.Next);
            }
        }
        void ServiceFund(){
            foreach(var p in S.Rescues.Where(x=>x.Reserved>0 || x.Stage==Decision.Revision)){
                if(!S.Unchanged(S.CashSequence))return;
                if(!Participates(p.Borrower)){FundState(p,Decision.Stopped,"Retrait du demandeur • tirages futurs annulés");continue;}
                if(p.Drawn==0 && FundSanctionLevel(p.Borrower)>0){
                    FundState(p,Decision.Stopped,FundSuspension);continue;
                }
                if(p.Drawn>0 && S.Loans.Any(l=>l.Program==p.Id && l.Loss>0)){
                    FundState(p,Decision.Stopped,"Défaut définitif • tirages futurs annulés");continue;
                }
                if(p.Stage==Decision.Revision){
                    if(W.Turn>=p.Close)FundState(p,Decision.Denied,"Contre-offre expirée");
                }else if(p.Stage==Decision.Ballot){
                    if(RefreshFundSeats(p) && (W.Turn>=p.Close || p.Voted==p.Eligible))SettleBallot(p);
                }else if(W.Turn>=p.Next){
                    if(FundSanctionLevel(p.Borrower)>0){
                        p.Next=W.Turn+1;
                        if(p.Reason!=FundSuspension)FundState(p,Decision.Hold,FundSuspension);
                        continue;
                    }
                    bool clean=!S.Loans.Any(l=>l.Debtor==p.Borrower && l.Outstanding && (l.Arrears>0 || l.InterestDue>0 || l.Standstill || l.Status==Phase.Missed));
                    if(clean && W.Countries[p.Borrower].Net>=p.Target)Draw(p);
                    else if(++p.Missed>=3)FundState(p,Decision.Stopped,"Trois revues manquées • dette maintenue");
                    else {
                        // Le moratoire peut précéder la première échéance. Seul le motif change.
                        string reason=clean?"Solde net insuffisant":
                            S.Loans.Any(l=>l.Debtor==p.Borrower && l.Outstanding &&
                                (l.Arrears>0 || l.InterestDue>0 || l.Status==Phase.Missed))
                                ?"Un paiement de prêt est en retard":"Moratoire sur un prêt";
                        p.Next=W.Turn+2;FundState(p,Decision.Hold,reason+" • nouvelle revue T"+p.Next);
                    }
                }
            }
            ClearShares();
        }
    }
}
