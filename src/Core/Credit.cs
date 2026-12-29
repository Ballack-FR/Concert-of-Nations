using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace Concert {
    sealed class Loan {
        public int Id,Creditor,Debtor,Initiator,Amount,Percent,Length,Opened,Start=-1,Next=-1,
            Balance,InterestDue,Arrears,PrincipalPaid,InterestPaid,Period,Last=-1,Misses,
            Replaces,Previous,Program,GraceRequest=-1,Delay,Loss;
        public int Issue=0;
        // A pre-0.16.7 default starts with the entire recovery window left.
        [JsonProperty(DefaultValueHandling=DefaultValueHandling.Ignore)]
        public int RecoveryTurns;
        [JsonProperty(DefaultValueHandling=DefaultValueHandling.Ignore)]
        public int LateSettled;
        public bool Savings=false;
        public Phase Status;
        public bool GraceUsed,Standstill;
        public RateDriver Driver;
        public string Reason="Offre à examiner";
        [JsonIgnore] public int Respondent {get{return Initiator==Creditor?Debtor:Creditor;}}
        [JsonIgnore] public bool Outstanding {get{return Status==Phase.Current || Status==Phase.Missed;}}
        [JsonIgnore] public bool WantsGrace {get{return Outstanding && GraceRequest>=0;}}
        [JsonIgnore] internal CreditCurve Curve=null;
        [JsonIgnore] internal bool Interrompu139,Caduc139,AccordBloque139;
        public int[] Coupons;
        [JsonIgnore] internal int[] FundCoupons;
        public Loan Copy(){
            var copy=(Loan)MemberwiseClone();
            if(Coupons!=null)copy.Coupons=(int[])Coupons.Clone();
            if(FundCoupons!=null)copy.FundCoupons=(int[])FundCoupons.Clone();
            return copy;
        }
        internal int Coupon(int k,int balance){
            if(FundCoupons!=null && k>=0 && k<Length)return FundCoupons[k];
            if(Issue==0 || Coupons==null || k<0 || k>=Length)return Interest(balance,Percent);
            int scheduled=Amount-k*(Amount/Length);
            // Once in arrears only this lender's unpaid principal has to be
            // priced separately. It cannot change the other lenders’ contracts.
            return Coupons[k]+Interest(Math.Max(0,balance-scheduled),Percent);
        }
        internal static int Interest(int principal,int percent){return (int)((principal*(long)percent+50)/100);}
        public int Projected(){
            int total=Amount,part=Amount/Length;
            for(int i=0;i<Length;i++)total+=Coupon(i,Amount-part*i);
            return total;
        }
        public int Instalment(){
            if(!Outstanding)return 0;
            if(Status==Phase.Missed || Period>=Length)return Balance+InterestDue;
            int principal=Period+1>=Length?Balance:Math.Min(Balance,Arrears+Amount/Length);
            return principal+InterestDue+Coupon(Period,Balance);
        }
        public int Payoff(){
            // A buyout during a negotiated pause must not charge the first
            // coupon due on resumption. Read the schedule, including old saves.
            bool paused=GraceUsed && Delay>0 && Next>Math.Max(Start,Last)+1;
            return Balance+InterestDue+(Status==Phase.Current && Period<Length && !paused?Coupon(Period,Balance):0);
        }
    }

    sealed partial class Records {
        public List<Loan> Loans=new List<Loan>();
        // A public tranche may be paused by war. Period counts actual due dates,
        // never the elapsed turns. A partial instalment remains debt until paid.
        void CheckTranche(Loan l,Receipt[] payments){
            var cure=payments.Where(r=>r.Id=="cure-"+l.Id).ToArray();
            if(l.Length!=5 && l.Length!=10 && l.Length!=20 || l.Coupons.Length!=l.Length ||
               l.Amount%Bond.Unit!=0 || l.Period>LastTick-l.Start || l.Status==Phase.Current && l.Next<=LastTick ||
               l.Next>(long)LastTick+3 || l.Last>LastTick || l.Last!= -1 && l.Last<l.Start ||
               payments.Any(r=>r.Turn<=l.Start || r.Turn>l.Last) ||
               l.Misses<0 || l.Misses>3 || l.Status==Phase.Missed && l.Misses!=3 ||
               l.Status==Phase.Current && l.Misses==3 ||
               (l.Status==Phase.Ended)!=(l.Loss>0) ||
               !l.Outstanding && (l.Balance!=0 || l.InterestDue!=0 || l.Arrears!=0) ||
               cure.Length>0 && (cure.Length!=1 || l.Status!=Phase.Done || l.Misses!=3 ||
                   l.Period<3 || cure[0].Turn!=l.Last) ||
               l.Status==Phase.Done && (l.PrincipalPaid!=l.Amount || !payments.Any(e=>e.Turn==l.Last) ||
                   cure.Length==0 && l.Period!=l.Length))
                throw new InvalidDataException("Calendrier de la part invalide");

            int part=l.Amount/l.Length;
            long minimum=0,maximum=0;
            for(int k=0;k<l.Period;k++){
                minimum+=l.Coupons[k];
                maximum+=(long)l.Coupons[k]+Loan.Interest(k*part,l.Percent);
            }
            // Only a buyout can include a coupon that has not matured yet.
            if(l.Status==Phase.Replaced && l.Period<l.Length)
                maximum+=(long)l.Coupons[l.Period]+Loan.Interest(l.Period*part,l.Percent);
            long accrued=(long)l.InterestPaid+l.InterestDue;
            if(l.Outstanding && l.Arrears!=Math.Max(0,part*l.Period-l.PrincipalPaid) ||
               l.Outstanding && l.RecoveryTurns==0 && l.PrincipalPaid>part*l.Period ||
               l.Status!=Phase.Ended && accrued<minimum || accrued>maximum)
                throw new InvalidDataException("Échéances de la part incohérentes");

            // Replay consecutive receipts. For a gap (war, grace, no cash)
            // the next due date cannot be reconstructed from receipts alone.
            // Still enforce the lower and upper bounds above on the entire loan.
            int step=0;
            long principal=0,unpaid=0,interest=0;
            foreach(var e in payments){
                if(e.Turn!=l.Start+step+1 || step>=l.Length || e.Id!="due-"+l.Id)break;
                if(step>=l.Period){
                    if(l.RecoveryTurns>0)break;
                    throw new InvalidDataException("Paiement avant échéance");
                }
                // An unpaid coupon is carried forward, never capitalized. Even
                // a payment smaller than the coupon cannot undo past amortization.
                int coupon=l.Coupon(step,l.Amount-(int)principal);
                interest+=coupon;unpaid+=coupon;
                long paidInterest=Math.Min(unpaid,e.Amount);
                unpaid-=paidInterest;
                principal+=e.Amount-paidInterest;
                step++;
                if(principal>step*part)
                    throw new InvalidDataException("Prélèvement supérieur à l’échéance");
            }
            if(step==l.Period && l.Status!=Phase.Replaced && l.Status!=Phase.Ended && accrued!=interest)
                throw new InvalidDataException("Intérêts différents de l’échéancier");
        }
        partial void CheckLoans(){
            if(Loans==null || Loans.Any(l=>l==null) || Loans.GroupBy(l=>l.Id).Any(g=>g.Count()!=1))throw new InvalidDataException("Identifiant de prêt");
            var log=Cash.Entries.ToLookup(r=>r.Id);
            var prior=Loans.ToDictionary(l=>l.Id);
            if(Format>=2){
                var keys=new HashSet<string>(Loans.SelectMany(l=>new[]{"issue-"+l.Id,"due-"+l.Id,"cure-"+l.Id}));
                foreach(var e in Cash.Entries)
                    if((e.Id.StartsWith("issue-",StringComparison.Ordinal) || e.Id.StartsWith("due-",StringComparison.Ordinal) ||
                        e.Id.StartsWith("cure-",StringComparison.Ordinal)) && !keys.Contains(e.Id))
                        throw new InvalidDataException("Reçu de crédit sans contrat");
            }
            var replacements=Loans.Where(l=>l.Replaces>0 && l.Start>=0).ToLookup(l=>l.Replaces);
            if(Loans.Where(l=>l.Previous>0).GroupBy(l=>l.Previous).Any(g=>g.Count()>1))
                throw new InvalidDataException("Contre-offre en double");
            foreach(var l in Loans){
                if(l.Id<1 || l.Id>Serial || l.Amount<l.Length || l.Amount>1000000 || l.Length<1 || l.Length>40 ||
                    l.Percent<0 || l.Percent>12 || l.Creditor<0 || l.Creditor>Count || (l.Creditor==Count)!=(l.Program>0) ||
                    l.Debtor<0 || l.Debtor>=Count || l.Debtor==l.Creditor || (l.Initiator!=l.Creditor && l.Initiator!=l.Debtor) ||
                    l.Opened>Turn || l.Opened<0 || l.Start>Turn || l.Last>Turn || l.Period<0 || l.Period>l.Length ||
                    l.Balance<0 || l.PrincipalPaid<0 || l.InterestPaid<0 || l.InterestDue<0 || l.Arrears<0 || l.Arrears>l.Balance ||
                    (l.Issue>0)!=(l.Coupons!=null) || l.Loss<0 || l.Reason==null || !Enum.IsDefined(typeof(Phase),l.Status) ||
                    l.RecoveryTurns<0 || l.RecoveryTurns>40 || l.RecoveryTurns>0 &&
                        (l.Misses!=3 || l.Start<0 || l.Last-l.Start<3+l.RecoveryTurns ||
                         l.Status!=Phase.Missed && l.Status!=Phase.Ended && l.Status!=Phase.Done && l.Status!=Phase.Replaced) ||
                    l.Outstanding && (l.Balance<=0 || l.Next<=l.Start) || l.Status==Phase.Done && l.Balance!=0)
                    throw new InvalidDataException("Conditions de prêt invalides");
                Loan source;
                if(!Enum.IsDefined(typeof(RateDriver),l.Driver) || l.Previous<0 || l.Previous>0 &&
                   (!prior.TryGetValue(l.Previous,out source) || source.Id>=l.Id || source.Previous!=0 ||
                    source.Status!=Phase.Replaced || source.Start>=0 || source.Respondent!=l.Initiator ||
                    source.Savings!=l.Savings || source.Debtor!=l.Debtor || source.Creditor!=l.Creditor || source.Replaces!=l.Replaces ||
                    source.Opened>l.Opened || source.Opened+3<=l.Opened))
                    throw new InvalidDataException("Contre-offre incohérente");
                Loan old=null;
                if(l.Savings && (l.Replaces==0 || l.Previous==0 && l.Initiator!=l.Debtor) ||
                   l.Replaces>0 && (!prior.TryGetValue(l.Replaces,out old) || old.Id>=l.Id || old.Debtor!=l.Debtor || l.Creditor==old.Creditor))
                    throw new InvalidDataException("Rachat incohérent");
                var issues=log["issue-"+l.Id].ToArray();
                var payments=log["due-"+l.Id].Concat(log["cure-"+l.Id]).ToArray();
                if(l.Start<0){
                    if(l.Outstanding || l.Balance!=0 || issues.Length>0 || payments.Length>0 || l.PrincipalPaid!=0 || l.InterestPaid!=0 || l.LateSettled!=0)
                        throw new InvalidDataException("Prêt sans versement");
                    continue;
                }
                if(l.Start<l.Opened || issues.Length!=1 || issues[0].Amount!=l.Amount || issues[0].From!=l.Creditor ||
                    issues[0].Turn!=l.Start || issues[0].To!=(old==null?l.Debtor:old.Creditor) ||
                    l.Balance+(long)l.PrincipalPaid+l.Loss!=l.Amount ||
                    payments.Any(r=>r.From!=l.Debtor || r.To!=l.Creditor || r.Turn<l.Start) ||
                    l.LateSettled!=0 && (l.LateSettled<=l.Start+1 || l.LateSettled>l.Last || !payments.Any(r=>r.Turn==l.LateSettled)) ||
                    old!=null && old.Status!=Phase.Replaced)
                    throw new InvalidDataException("Capital non rapproché");
                if(l.Issue>0)CheckTranche(l,payments);
                var buyouts=replacements[l.Id].ToArray();
                if(buyouts.Length!=(l.Status==Phase.Replaced?1:0) ||
                   payments.Sum(r=>(long)r.Amount)+buyouts.Sum(r=>(long)r.Amount)!=l.PrincipalPaid+(long)l.InterestPaid)
                    throw new InvalidDataException("Remboursements incohérents");
            }
        }
    }
    sealed partial class Council {
        partial void UseReserve(ref IBank book);
        IBank Cashier(int i){
            var b=W.Bank;if(i==W.Count)UseReserve(ref b);return b;
        }
        void CreditState(Loan l,Phase state,string why){
            l.Reason=why;l.Status=state;
            if(!l.Outstanding)l.GraceRequest=-1;
            S.Note(l.Creditor,l.Debtor,"Prêt n° "+l.Id+" • "+why);
        }
        bool Revolving(int lender,int debtor,int ignore){
            var visited=new HashSet<int>{debtor};
            for(int k=0;k<W.Count;k++){
                int count=visited.Count;
                foreach(var l in S.Loans)if(l.Id!=ignore && l.Outstanding && visited.Contains(l.Creditor))visited.Add(l.Debtor);
                if(visited.Contains(lender))return true;
                if(visited.Count==count)break;
            }
            return false;
        }
        bool LegalCredit(int lender,int debtor,int amount,int rate,int turns,int replace,int skip=0){
            if(S.Turn!=W.Turn || !S.Unchanged(S.CashSequence) || Sanction(lender,debtor)>0 || !W.AtPeace(lender,debtor) || rate<0 || rate>12 ||
                turns<2 || turns>40 || amount<turns || amount>1000000 ||
                S.Loans.Any(l=>l.Id!=skip && l.Id!=replace && l.Creditor==lender && l.Debtor==debtor && (l.Status==Phase.Waiting || l.Outstanding)) ||
                Revolving(lender,debtor,replace))return false;
            if(replace==0)return true;
            var old=S.Loans.Find(l=>l.Id==replace);
            return old!=null && old.Outstanding && old.Debtor==debtor && old.Creditor!=lender && old.Program==0 && old.Replaces==0 &&
                old.Payoff()==amount && W.AtPeace(debtor,old.Creditor) && W.AtPeace(lender,old.Creditor);
        }
        public Loan Quote(int who,int lender,int debtor,int amount,int rate,int turns,int replace=0,int previous=0){
            if(!Rules109.Enabled(Modules109.Credit))return null;
            if((who!=debtor && who!=lender) || !LegalCredit(lender,debtor,amount,rate,turns,replace,previous) ||
               Raising(debtor) || !W.Countries[debtor].Human && replace==0 && (MarketDebt(debtor) || Promised(debtor)>0) ||
               who==lender && W.Bank.Raw(lender)<amount*1000L)return null;
            if(previous!=0){
                var p=S.Loans.Find(v=>v.Id==previous);
                if(p==null || p.Status!=Phase.Waiting || p.Previous!=0 || p.Respondent!=who ||
                    p.Creditor!=lender || p.Debtor!=debtor || p.Replaces!=replace || replace!=0 && amount!=p.Amount || p.Opened+3<=W.Turn)return null;
                CreditState(p,Phase.Replaced,"Contre-offre");
            }
            var l=new Loan{Id=++S.Serial,Creditor=lender,Debtor=debtor,Amount=amount,Percent=rate,Length=turns,
                Opened=W.Turn,Initiator=who,Replaces=replace,Previous=previous};
            if(previous!=0)l.Savings=S.Loans.Find(v=>v.Id==previous).Savings;
            S.Loans.Add(l);
            CreditState(l,Phase.Waiting,(replace>0?"Refinancement • ":"")+amount+" à "+rate+" % sur "+turns+" tours");
            return l;
        }
        bool Issue(Loan l,Loan old){
            var result=S.Cash.Pay(Cashier(l.Creditor),"issue-"+l.Id,S.Turn,l.Creditor,old==null?l.Debtor:old.Creditor,l.Amount);
            if(result!=Outcome.Paid){CreditState(l,Phase.Ended,"Décaissement impossible");return false;}
            if(old!=null){
                old.InterestPaid+=l.Amount-old.Balance;old.PrincipalPaid+=old.Balance;
                old.Last=W.Turn;old.InterestDue=old.Balance=old.Arrears=0;
                CreditState(old,Phase.Replaced,"Créance rachetée par le prêt n° "+l.Id);
            }
            l.Start=W.Turn;l.Next=W.Turn+1;l.Balance=l.Amount;
            // A Fund draw is not a competing private signature. Only a buyout
            // or an automatic application for the same need becomes exclusive.
            if(l.Program==0){
                foreach(var q in S.Loans.Where(q=>q.Id!=l.Id && q.Debtor==l.Debtor &&
                        q.Replaces==l.Replaces && q.Status==Phase.Waiting &&
                        (old!=null || q.Initiator==q.Debtor && q.Driver!=RateDriver.None)))
                    CreditState(q,Phase.Refused,"Besoin déjà financé");
            }
            CreditState(l,Phase.Current,(old==null?"Crédit versé":"Ancien créancier payé directement")+" • "+l.Amount);
            return true;
        }
        public bool AcceptCredit(int who,int id,bool agree){
            var l=S.Loans.Find(q=>q.Id==id);
            if(l==null || l.Status!=Phase.Waiting || !W.Active(who) || W.Turn!=S.Turn || l.Respondent!=who)return false;
            if(!agree && l.Opened+3<=W.Turn)return false;
            if(!agree){CreditState(l,Phase.Refused,"Offre refusée");return true;}
            if(l.Opened+3<=W.Turn || !FitsAlongsideFund(l) || !BorrowerStillWilling(l) || !LegalCredit(l.Creditor,l.Debtor,l.Amount,l.Percent,l.Length,l.Replaces,l.Id)){
                CreditState(l,Phase.Expired,"Conditions devenues caduques");return false;
            }
            S.BeginPayment();
            try{return Issue(l,l.Replaces==0?null:S.Loans.Find(a=>a.Id==l.Replaces));}
            finally{S.EndPayment();}
        }
        public bool AskGrace(int who,int id){
            var l=S.Loans.Find(x=>x.Id==id);
            if(l==null || !l.Outstanding || l.Debtor!=who || l.GraceUsed || l.GraceRequest>=0 || l.Program>0 ||
               !W.AtPeace(l.Debtor,l.Creditor) || W.Turn!=S.Turn)return false;
            l.GraceRequest=W.Turn;
            CreditState(l,l.Status,"Demande de deux tours sans intérêts nouveaux");
            return true;
        }
        public bool Grace(int who,int id,bool yes){
            var l=S.Loans.Find(x=>x.Id==id);
            if(l==null || !l.Outstanding || l.Creditor!=who || l.GraceRequest<0 || W.Turn!=S.Turn ||
               W.Turn>=l.GraceRequest+3 || l.GraceUsed || !W.AtPeace(l.Debtor,l.Creditor))return false;
            l.GraceUsed=true;l.GraceRequest=-1;
            if(!yes){CreditState(l,l.Status,"Délai refusé");return true;}
            l.Next=W.Turn+3;l.Delay=2;l.Standstill=false;
            if(l.Status==Phase.Current)l.Misses=0;
            CreditState(l,l.Status,"Report sans intérêt supplémentaire • reprise T"+l.Next);
            return true;
        }
        public bool Moratorium(int who,int id){
            var l=S.Loans.Find(x=>x.Id==id);
            if(l==null || l.Status!=Phase.Current || l.Debtor!=who || l.Standstill || W.Turn!=S.Turn ||
               l.Program==0 && !W.AtPeace(l.Debtor,l.Creditor))return false;
            l.Standstill=true;CreditState(l,l.Status,"Moratoire unilatéral • risque de défaut");
            return true;
        }
        public bool Cure(int who,int id){
            var l=S.Loans.Find(x=>x.Id==id);
            if(l==null || l.Status!=Phase.Missed || l.Debtor!=who || W.Turn!=S.Turn ||
               (l.Program==0 && !W.AtPeace(l.Debtor,l.Creditor)))return false;
            if(!S.Unchanged(S.CashSequence))return false;
            S.BeginPayment();
            try{
                if(S.Cash.Pay(Cashier(l.Creditor),"cure-"+l.Id,W.Turn,who,l.Creditor,l.Payoff())!=Outcome.Paid)return false;
                l.InterestPaid+=l.InterestDue;l.PrincipalPaid+=l.Balance;l.Balance=l.InterestDue=l.Arrears=0;l.Last=W.Turn;
                CreditState(l,Phase.Done,"Défaut régularisé");return true;
            }finally{S.EndPayment();}
        }
        sealed class Invoice {
            internal Loan Contract;
            internal int Due,Pay;
            internal long Rest;
            internal bool Late;
        }
        void ClearCredit(){
            var batches=new List<Invoice>();
            var programs=new HashSet<int>();
            var stopped=new Dictionary<int,int>();
            foreach(var l in S.Loans){
                if(l.Status==Phase.Waiting){
                    if(W.Turn>=l.Opened+3 || !W.AtPeace(l.Debtor,l.Creditor)) CreditState(l,Phase.Expired,"Offre expirée");
                    continue;
                }
                if(!l.Outstanding)continue;
                if(!W.Active(l.Debtor) || l.Program==0 && !W.Active(l.Creditor)){
                    l.Last=W.Turn;
                    l.Loss=l.Balance;l.Balance=l.InterestDue=l.Arrears=0;
                    CreditState(l,Phase.Ended,"Disparition d’un signataire • capital radié "+l.Loss);continue;
                }
                if(l.GraceRequest>=0 && W.Turn>=l.GraceRequest+3){l.GraceRequest=-1;CreditState(l,l.Status,"Demande de report expirée");}
                if(l.Next>W.Turn || l.Last==W.Turn)continue;
                // The agreed pause has run its course. A later suspension for
                // war or failed settlement must not renew this concession.
                l.Delay=0;
                if(l.Program==0 && !W.AtPeace(l.Debtor,l.Creditor)){
                    if(l.Reason!="Suspension pendant le conflit")CreditState(l,l.Status,"Suspension pendant le conflit");
                    l.Next=W.Turn+1;continue;
                }
                if(l.Status==Phase.Missed){
                    batches.Add(new Invoice{Contract=l,Due=l.Payoff()});
                    continue;
                }
                // Quote against the current balance. Posting the coupon before
                // the transfer is confirmed would turn a bank error into arrears.
                batches.Add(new Invoice{Contract=l,Due=l.Instalment(),Late=l.Misses>0 || l.GraceUsed && l.Arrears>0});
            }
            // All debtors' available balances are fixed before any repayment. Same-turn receipts cannot cascade.
            foreach(var batch in batches.GroupBy(b=>b.Contract.Debtor)){
                int cash=Math.Max(0,W.Bank.Raw(batch.Key)/1000);
                cash-=Allocate(batch.Where(b=>b.Contract.Status==Phase.Current && !b.Contract.Standstill),cash,false);
                if(cash>0)Allocate(batch.Where(b=>b.Contract.Status==Phase.Missed),cash,true);
            }
            foreach(var item in batches){
                var l=item.Contract;
                int paid=item.Pay;
                bool accrue=l.Status==Phase.Current && l.Period<l.Length;
                bool pooled=accrue && l.FundCoupons!=null;
                // Tranches share a rounding remainder. Once a coupon has been
                // deferred, later coupons of this dossier cannot precede it.
                bool defer=pooled && stopped.ContainsKey(l.Program);
                if(!defer && paid>0){
                    string key=l.Status==Phase.Missed && paid==item.Due?"cure-":"due-";
                    var result=S.Cash.Pay(Cashier(l.Creditor),key+l.Id,W.Turn,l.Debtor,l.Creditor,paid);
                    if(result==Outcome.Frozen || result==Outcome.Duplicate || result==Outcome.Conflict){
                        S.Cash.Frozen=true;
                        throw new InvalidOperationException("Versement de dette non confirmé");
                    }
                    if(result==Outcome.Poor)paid=0;
                    else if(result!=Outcome.Paid){
                        defer=true;
                        if(pooled)stopped.Add(l.Program,l.Id);
                    }
                }
                if(defer){
                    l.Next=W.Turn+1;
                    CreditState(l,l.Status,"Incident de règlement • capital conservé");continue;
                }
                if(accrue){
                    if(pooled)programs.Add(l.Program);
                    l.InterestDue+=l.Coupon(l.Period,l.Balance);
                    l.Period++;
                    l.Arrears=l.Period==l.Length?l.Balance:Math.Min(l.Balance,l.Arrears+l.Amount/l.Length);
                }
                if(paid>0){
                    int interest=Math.Min(l.InterestDue,paid),principal=paid-interest;
                    l.InterestDue-=interest;l.InterestPaid+=interest;l.PrincipalPaid+=principal;l.Balance-=principal;
                    l.Arrears=Math.Max(0,l.Arrears-principal);
                }
                l.Last=W.Turn;l.Next=W.Turn+1;
                if(item.Late && l.Arrears==0 && l.InterestDue==0)l.LateSettled=W.Turn;
                if(l.Status==Phase.Missed){
                    FinishRecovery(l,paid);
                }else if(l.Balance==0 && l.InterestDue==0){
                    CreditState(l,Phase.Done,"Soldé • intérêts versés "+l.InterestPaid);
                }else if(l.Arrears>0 || l.InterestDue>0){
                    l.Misses++;
                    if(l.Misses>=3){
                        CreditState(l,Phase.Missed,"Défaut • créance gelée à "+(l.Balance+l.InterestDue));
                    }else CreditState(l,Phase.Current,"Versé "+paid+" • retard "+(l.Arrears+l.InterestDue)+
                        (!l.GraceUsed && !l.WantsGrace && l.Program==0?" • délai à négocier":""));
                }else{
                    l.Misses=0;
                    CreditState(l,Phase.Current,"Échéance "+paid+" • capital restant "+l.Balance);
                }
            }
            foreach(var p in S.Rescues.Where(p=>programs.Contains(p.Id))){
                p.AccrualTurns.Add(W.Turn);
                if(stopped.TryGetValue(p.Id,out int skipped)){
                    if(p.FirstDeferred115==null)p.FirstDeferred115=new Dictionary<int,int>();
                    p.FirstDeferred115.Add(W.Turn,skipped);
                }
                S.ScheduleFund(p);
            }
        }
        internal int Service(int who){
            return (int)Math.Min(int.MaxValue,S.Loans.Where(l=>l.Debtor==who && l.Outstanding && l.Next<=W.Turn+1).Sum(l=>(long)l.Instalment()));
        }
        bool FitsAlongsideFund(Loan l){
            int i=l.Debtor;
            if(l.Replaces!=0 || !S.Loans.Any(q=>q.Program>0 && q.Debtor==i && q.Outstanding))return true;
            long capacity=Math.Max(0,W.Countries[i].Net)+Math.Max(0,W.Bank.Raw(i))/6000L;
            return CreditReading.Peak(l.Amount,l.Length,l.Percent)<=capacity-Service(i);
        }
        // All tranches of a bond or a Fund program share one history.
        IEnumerable<IGrouping<int,Loan>> DebtHistory(int i){
            return S.Loans.Where(l=>l.Debtor==i && l.Start>=0).GroupBy(l=>l.Program>0?l.Program:l.Issue>0?l.Issue:l.Id);
        }
        public int CreditRating(int i)=>DetailNote128(i,null);
        int DetailNote128(int i,Panel vue){
            int bad=0,late=0,past=0,good=0;
            foreach(var group in DebtHistory(i)){
                if(group.Any(l=>l.Status==Phase.Missed))bad++;
                if(group.Any(l=>l.Outstanding && (l.Arrears>0 || l.Standstill)))late++;
                if(group.Any(RecentDefault))past+=10;
                else if(!group.Any(l=>l.Status==Phase.Missed || l.Outstanding && (l.Arrears>0 || l.Standstill)))
                    past+=group.Max(l=>LatePenalty(l,6));
                if(group.All(l=>l.Status==Phase.Done && !l.Standstill && l.Loss==0 && l.Misses==0 && l.LateSettled==0))good++;
            }
            var me=W.Countries[i];
            int service=Service(i);
            long capacity=Math.Max(0,me.Net)+Math.Max(0,W.Bank.Raw(i))/5000L;
            int strain=service==0?0:Range((int)(Math.Min(40L,25L*service/(1+capacity))));
            if(vue!=null && vue.Who==i)
                vue.Note128=new Bilan128(good,bad,late,past,strain,me.Deficit,me.Wars);
            return Range(85+Math.Min(10,good*3)-55*bad-14*late-past-strain-
                Math.Min(18,me.Deficit*6)-Math.Min(12,me.Wars*6),0,100);
        }
        partial void CreditCrisis(int who,ref bool distress){
            distress=S.Loans.Any(l=>l.Debtor==who && l.Outstanding && l.Misses>=2);
        }
        // A public bid has already become a Loan at settlement. Only the remaining
        // principal of each issued loan is at risk, never its original face value.
        partial void CreditExposure(int client,int patron,ref int credit){
            long total=0,borrowed=0,lent=0,late=0,due=0,weight=0,stress=0;
            Loan first=null;
            Dictionary<int,Loan> others=null;
            bool offers=false;
            // Keep the existing half weight for distant/frozen payments and
            // one third for an affordable replacement. Six is the common denominator.
            void Include(Loan l,int payment,int factor){
                long n=(long)payment*factor*(l.Next>W.Turn+1 || l.Status==Phase.Missed?1:2);
                weight+=n;
                if(l.GraceRequest>=0 || l.Misses>0)stress+=n;
            }
            foreach(var l in S.Loans){
                if(!l.Outstanding){
                    if(l.Debtor==client && RefinanceOffer(l))offers=true;
                    continue;
                }
                if(l.Debtor==client){
                    total+=l.Balance;
                    if(l.Creditor!=patron)continue;
                    borrowed+=l.Balance;
                    int payment=l.Instalment();
                    due+=payment;Include(l,payment,3);
                    if(first==null)first=l;
                    else{
                        if(others==null)others=new Dictionary<int,Loan>();
                        others[l.Id]=l;
                    }
                }else if(l.Debtor==patron && l.Creditor==client){
                    lent+=l.Balance;
                    if(l.Misses>0 || l.Status==Phase.Missed)late+=l.Balance;
                }
            }
            if(lent>0){
                long buffer=Math.Max(0,W.Bank.Raw(client))/1000L+Math.Max(0,W.Countries[client].Net)*3L;
                // At most 20 points at normal risk. Only the overdue share
                // doubles, reaching the former 40-point bound at full default.
                credit=Math.Max(credit,(int)(20L*(lent+late)/(1L+lent+buffer)));
            }
            if(borrowed<=0 || due<=0)return;
            // Never discount an entire portfolio for a single offer, nor
            // discount the same tranche twice if two lenders bid on it.
            if(offers)foreach(var q in S.Loans){
                if(q.Debtor!=client || !RefinanceOffer(q))continue;
                Loan old;
                if(first!=null && first.Id==q.Replaces)old=first;
                else if(others==null || !others.TryGetValue(q.Replaces,out old))continue;
                if(q.Amount!=old.Payoff() || q.Percent>old.Percent || Facing(client,q.Creditor) || !BorrowerStillWilling(q) ||
                    !LegalCredit(q.Creditor,client,q.Amount,q.Percent,q.Length,q.Replaces,q.Id) ||
                    W.Bank.Raw(q.Creditor)<q.Amount*1000L ||
                    CreditReading.Peak(q.Amount,q.Length,q.Percent)>old.Instalment())continue;
                Include(old,old.Instalment(),-2);
                if(first==old)first=null;else others.Remove(old.Id);
                if(first==null && (others==null || others.Count==0))break;
            }
            long income=Math.Max(0,W.Countries[client].Net)+Math.Max(0,W.Bank.Raw(client))/3000L;
            long basePower=65L*due/(due+1L+income);
            int strength=(int)((basePower*weight+15L*stress)/(6L*due));
            strength=(int)(strength*(50L+50L*borrowed/total)/100);
            long free=Math.Max(0,W.Bank.Raw(patron))/1000L+Math.Max(0,W.Countries[patron].Net)*3L;
            int locked=(int)(100L*borrowed/(1L+free+borrowed));
            if(locked>30)strength=strength*(130-locked)/100;
            credit=Math.Max(credit,strength);
        }
        bool RefinanceOffer(Loan q)=>q.Status==Phase.Waiting && q.Replaces>0 &&
            q.Initiator==q.Creditor && q.Opened+3>W.Turn;
    }
}
