using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
namespace Concert {
    // The last account is a claim on the fund. Its only source is verified receipts.
    sealed class ReserveBank:IBank {
        readonly IBank real;
        readonly Records books;
        internal ReserveBank(IBank bank,Records s){real=bank;books=s;}
        public int Count {get{return real.Count+1;}}
        public int Raw(int who){return who==real.Count?checked(books.Reserve*1000):real.Raw(who);}
        public void Add(int who,int units){
            if(who!=real.Count){real.Add(who,units);return;}
            int next=checked(books.Reserve+units);
            if(next<0 || next>int.MaxValue/1000)throw new InvalidOperationException("Capacité du fonds");
            books.Reserve=next;
        }
    }
    sealed class Subscription {
        public int Id,Member,Entered,Amount,Leave=-1,Closed=-1,Refund;
        // Rebuilt from the ledger on load, including the original single-payment shares.
        internal int LastPayment=-1;
        // A departure is exposed only to dossiers opened by the time of its request.
        // Old saves do not have this marker, so use the last day of membership instead.
        public int Through;
        public bool Lapsed;
        [Newtonsoft.Json.JsonProperty(DefaultValueHandling=Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public bool Dotation139i;
        [Newtonsoft.Json.JsonProperty(DefaultValueHandling=Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public int Preuve139i;
        internal int Apport139i=>Amount-(Dotation139i?FundRule16.MinShare:0);
    }
    sealed partial class Records {
        public int Reserve;
        public List<Subscription> Shares=new List<Subscription>();
        public List<Rescue> Rescues=new List<Rescue>();
        partial void CheckFund(){
            if(Reserve<0 || Reserve>int.MaxValue/1000 || Shares==null || Rescues==null ||
               Shares.Any(q=>q==null) || Rescues.Any(p=>p==null) ||
               Shares.GroupBy(q=>q.Id).Any(g=>g.Count()!=1) || Rescues.GroupBy(p=>p.Id).Any(g=>g.Count()!=1) ||
               Shares.Where(q=>q.Closed<0).Sum(q=>(long)q.Amount)>FundRule16.MaxReserve ||
               Shares.Where(q=>q.Closed<0).GroupBy(q=>q.Member).Any(g=>g.Count()!=1))
                throw new InvalidDataException("Caisse incohérente");
            int raw=0;var log=Cash.Entries.ToLookup(r=>r.Id);
            var expected=new HashSet<string>();
            foreach(var q in Shares){
                string sub="fund-in-"+q.Id,redeem="fund-out-"+q.Id;
                long paid=q.Dotation139i?FundRule16.MinShare:0;
                int last=q.Dotation139i?q.Entered:-1;
                // Une part de reprise n'autorise aucun remboursement de la dotation.
                if(q.Dotation139i){
                    if(q.Refund>q.Apport139i || q.Preuve139i<=0 || q.Preuve139i>Cash.Entries.Count)
                        throw new InvalidDataException("Part de reprise sans justificatif");
                    var piece=Cash.Entries[q.Preuve139i-1];
                    int brut=piece.From==Count?piece.DebitAfter:piece.To==Count?piece.CreditAfter:0;
                    var precedentes=Shares.Where(x=>x.Id<q.Id && x.Entered<=q.Entered);
                    var closes=precedentes.Where(x=>x.Closed>=0 && x.Closed<=q.Entered);
                    int places=1+precedentes.Count(x=>x.Dotation139i && (x.Closed<0 || x.Closed>q.Entered));
                    if(piece.Turn>q.Entered || brut<=(FundRule16.MaxReserve-FundRule16.MinShare)*1000 ||
                        !closes.Any(x=>x.Lapsed && !x.Dotation139i) ||
                        closes.Sum(x=>(long)x.Apport139i-x.Refund)<places*FundRule16.MinShare ||
                        precedentes.Any(x=>x.Member==q.Member && (x.Closed<0 || x.Closed>=q.Entered)))
                        throw new InvalidDataException("Part de reprise incohérente");
                }else if(q.Preuve139i!=0)throw new InvalidDataException("Justificatif inattendu");
                foreach(var r in log[sub]){
                    if(r.From!=q.Member || r.To!=Count || r.Amount<FundRule16.MinShare || r.Turn<=last ||
                       last<0 && r.Turn!=q.Entered || q.Leave>=0 && r.Turn>q.Leave)
                        throw new InvalidDataException("Versement au fonds incohérent");
                    paid+=r.Amount;last=r.Turn;
                }
                if(q.Id<=0 || q.Id>Serial || q.Entered<0 || q.Entered>Turn || q.Member<0 || q.Member>=Count ||
                    q.Amount<FundRule16.MinShare || q.Amount>FundRule16.MaxReserve || paid!=q.Amount ||
                    q.Through<0 || q.Through>Serial || q.Through!=0 && (q.Through<q.Id || q.Leave<0) ||
                    q.Leave>Turn || q.Leave< -1 || q.Leave>=0 && q.Leave<q.Entered || q.Closed>Turn || q.Closed< -1 ||
                    q.Closed>=0 && (q.Leave<0 || q.Closed<q.Leave) || q.Lapsed && (q.Refund!=0 || q.Closed<0) ||
                    q.Refund<0 || q.Refund>q.Amount || q.Closed<0 && q.Refund!=0 ||
                    log[redeem].Count()!=(q.Refund>0?1:0) ||
                    log[redeem].Any(r=>r.From!=Count || r.To!=q.Member || r.Amount!=q.Refund || r.Turn!=q.Closed))
                    throw new InvalidDataException("Quote-part sans justification");
                if(q.LastPayment<0)q.LastPayment=last;
                expected.Add(sub);if(q.Refund>0)expected.Add(redeem);
            }
            var draws=Loans.Where(l=>l.Program>0).ToLookup(l=>l.Program);
            foreach(var p in Rescues){
                var loans=draws[p.Id].Where(l=>l.Start>=0).OrderBy(l=>l.Id).ToArray();
                if(!p.Valid(Count,Serial,Turn) || loans.Sum(l=>(long)l.Amount)!=p.Drawn || loans.Length!=p.Tranches ||
                   loans.Any(l=>l.Debtor!=p.Borrower || l.Start<p.Opened || l.Percent!=1 || l.Length!=p.Length || l.Replaces!=0) ||
                   loans.Where((l,k)=>l.Amount!=p.Size(k)).Any())
                    throw new InvalidDataException("Dossier ou tirages incohérents");
                if(p.AccrualTurns!=null)ScheduleFund(p,loans);
                else if(p.FirstDeferred115!=null)throw new InvalidDataException("Report du Fonds sans calendrier");
            }
            var ids=new HashSet<int>(Rescues.Select(p=>p.Id));
            foreach(var loan in Loans.Where(l=>l.Creditor==Count)){
                if(!ids.Contains(loan.Program))throw new InvalidDataException("Prêt sans dossier");
                expected.Add("issue-"+loan.Id);expected.Add("due-"+loan.Id);expected.Add("cure-"+loan.Id);
            }
            foreach(var r in Cash.Entries.Where(x=>x.To==Count || x.From==Count)){
                if(!expected.Contains(r.Id) || (r.To==Count?r.CreditBefore:r.DebitBefore)!=raw)
                    throw new InvalidDataException("Mouvement de caisse sans justification");
                raw=r.To==Count?r.CreditAfter:r.DebitAfter;
            }
            if(raw!=Reserve*1000L || Rescues.Sum(p=>(long)p.Reserved)>Reserve)
                throw new InvalidDataException("Réserve non rapprochée");
        }
    }
    sealed partial class Council {
        // A failed native reading is not permission. Standalone frames with no
        // session rules retain the original independent Fund simulation.
        bool FundOpen109=>Rules109.Enabled(Modules109.Fund) &&
            (W.CongressOpen || !W.Rules.Inspected && W.Rules.Congress==CongressPhase.Unknown);
        partial void UseReserve(ref IBank book){book=new ReserveBank(W.Bank,S);}
        Subscription Member(int i){return S.Shares.Find(q=>q.Member==i && q.Closed<0);}
        public int Quotas(int i){var q=Member(i);return q==null?0:q.Amount;}
        bool Participates(int i){
            var q=Member(i);
            return W.Active(i) && q!=null && q.Leave<0;
        }
        bool FundWait(int who)=>S.Shares.Any(x=>x.Member==who && x.Closed==W.Turn);
        internal bool FundPaid(int who)=>Member(who)?.LastPayment==W.Turn;
        // Seul le minimum est affecté. Il reste dans la caisse à la sortie.
        // Une fois la reprise commencée, laisser la même possibilité à chaque siège.
        bool Reprise139i(int who){
            if(!FundOpen109 || !W.Active(who) || W.Countries[who].Era<5 || Member(who)!=null ||
                FundWait(who) || S.Serial==int.MaxValue || S.Reserve<=FundRule16.MaxReserve-FundRule16.MinShare ||
                Capital()>FundRule16.MaxReserve-FundRule16.MinShare ||
                S.Shares.Count(q=>q.Closed<0 && !q.Dotation139i)>=2 || S.Rescues.Any(x=>x.Reserved>0 || x.Stage==Decision.Revision) ||
                FundBalance()!=0 || !S.Shares.Any(x=>x.Lapsed && !x.Dotation139i))return false;
            long avoir=S.Shares.Where(q=>q.Closed>=0).Sum(q=>(long)q.Apport139i-q.Refund);
            return avoir>=FundRule16.MinShare*(1+S.Shares.Count(q=>q.Closed<0 && q.Dotation139i));
        }
        public bool Subscribe(int who,int amount){
            if(amount==0){
                if(W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) || !Reprise139i(who))return false;
                int preuve=S.Cash.Entries.FindLastIndex(r=>r.From==W.Count || r.To==W.Count)+1;
                if(preuve==0)return false;
                S.BeginPayment();
                try{
                    S.Shares.Add(new Subscription{Id=++S.Serial,Member=who,Entered=W.Turn,LastPayment=W.Turn,
                        Amount=FundRule16.MinShare,Dotation139i=true,Preuve139i=preuve});
                    return true;
                }finally{S.EndPayment();}
            }
            if(!FundOpen109)return false;
            if(W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) || !W.Active(who) || W.Countries[who].Era<5 || amount<FundRule16.MinShare ||
                S.Reserve+(long)amount>FundRule16.MaxReserve || FundWait(who))return false;
            var q=Member(who);
            bool join=q==null;
            int capital=Capital();
            if(amount>FundRule16.ShareRoom(capital,q?.Amount??0) ||
               amount>FundRule16.Capacity(capital,S.Reserve,FundBalance()) || !join && (q.Leave>=0 || q.LastPayment==W.Turn) ||
                join && S.Serial==int.MaxValue || W.Bank.Raw(who)<amount*1000L)return false;
            if(join)q=new Subscription{Id=S.Serial+1,Member=who,Entered=W.Turn};
            S.BeginPayment();
            try{
                if(S.Cash.Pay(Cashier(W.Count),"fund-in-"+q.Id,S.Turn,who,W.Count,amount)!=Outcome.Paid)return false;
                q.Amount+=amount;q.LastPayment=W.Turn;
                if(join){S.Serial++;S.Shares.Add(q);}
                S.Note(who,W.Count,(join?"Adhésion":"Fonds")+" • "+amount+" versés à la réserve commune");
                return true;
            }finally{S.EndPayment();}
        }
        public bool Depart(int who){
            if(W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) || !Participates(who))return false;
            var q=Member(who);q.Leave=W.Turn;q.Through=S.Serial;
            S.Note(who,W.Count,"Retrait demandé • seuls les dossiers déjà engagés retardent la sortie");
            // Annuler dès le retrait les votes et contre-offres sans tirage.
            foreach(var p in S.Rescues.Where(x=>x.Borrower==who &&
                    (x.Stage==Decision.Ballot || x.Stage==Decision.Revision)))
                FundState(p,Decision.Stopped,"Retrait du demandeur");
            foreach(var p in S.Rescues.Where(x=>x.Stage==Decision.Ballot && x.Seats.Any(s=>s.Empire==who && s.Vote==0)))
                RefreshFundSeats(p);
            return true;
        }
        int FundBalance(){return S.Loans.Where(l=>l.Program>0 && l.Outstanding).Sum(l=>l.Balance);}
        int Capital(){return S.Shares.Where(q=>q.Closed<0).Sum(q=>q.Amount);}
        public int FreeFunds()=>AvailableFunds(0);
        int AvailableFunds(int except){
            int pending=S.Rescues.Sum(p=>p.Id==except?0:p.Reserved);
            // Même résultat avant la clôture des sièges et au dernier bulletin.
            int exiting=0,active=0;
            foreach(var q in S.Shares){
                if(q.Closed>=0 || !W.Active(q.Member))continue;
                if(q.Leave>=0)exiting+=q.Apport139i;
                else active+=q.Amount;
            }
            return Math.Max(0,S.Reserve-pending-exiting-(active+4)/5);
        }
        void ClearShares(){
            if(!S.Unchanged(S.CashSequence))return;
            foreach(var q in S.Shares.Where(q=>q.Closed<0 && !W.Active(q.Member))){
                if(q.Leave<0)q.Leave=W.Turn;
                q.Closed=W.Turn;q.Lapsed=true;
                S.Note(W.Count,q.Member,"Siège vacant • quote-part conservée par le fonds");
            }
            // A frozen claim has no liquid value at exit. Later recoveries stay in the fund.
            // New loans do not delay an old withdrawal and are carried at outstanding principal.
            int pending=S.Rescues.Sum(p=>p.Reserved);
            int performing=S.Loans.Where(l=>l.Program>0 && l.Status==Phase.Current).Sum(l=>l.Balance);
            foreach(var q in S.Shares.Where(q=>q.Leave>=0 && q.Closed<0).OrderBy(x=>x.Leave).ThenBy(x=>x.Id)){
                var prior=new HashSet<int>(S.Rescues.Where(p=>q.Through>0?p.Id<=q.Through:p.Opened<=q.Leave).Select(p=>p.Id));
                if(S.Rescues.Any(p=>p.Reserved>0 && prior.Contains(p.Id)) ||
                   S.Loans.Any(l=>l.Program>0 && l.Outstanding && (l.Debtor==q.Member || l.Status==Phase.Current && prior.Contains(l.Program))))continue;
                int refund=(int)Math.Min(q.Apport139i,((long)S.Reserve+performing)*q.Apport139i/Capital());
                if(refund>S.Reserve-pending)continue;
                S.BeginPayment();
                try{
                    if(refund>0 && S.Cash.Pay(Cashier(W.Count),"fund-out-"+q.Id,W.Turn,W.Count,q.Member,refund)!=Outcome.Paid){
                        if(S.Cash.Frozen)return;
                        continue;
                    }
                    q.Closed=W.Turn;q.Refund=refund;
                    S.Note(q.Member,W.Count,refund+" restitués, perte de "+(q.Apport139i-refund));
                }finally{S.EndPayment();}
            }
        }
    }
}
