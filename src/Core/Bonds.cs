using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
namespace Concert {
    enum AuctionState { Open,Placed,Failed,Cancelled,Interrupted }
    // Unknown also covers archives written before the reason was recorded.
    enum BondClosure { Unknown,Placed,Withdrawn,Succession,Unavailable,Grade,Ineligible,NeedEnded,Shortfall,Settlement,Interrupted }
    enum Purpose { Treasury, Investment, Defence, Operations }
    sealed class TenderBid {
        public int Lender, Quantity, Rate, Eligible=0, Loan=0;
        public bool Human;
        // A successor inherits the asset, never a private unsuccessful bid.
        [Newtonsoft.Json.JsonProperty(DefaultValueHandling=Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public bool Former;
        internal TenderBid Copy(){return (TenderBid)MemberwiseClone();}
    }
    sealed class Bond {
        internal const int Unit=20, StartSize=4*Unit;
        public int Id, Borrower, Opened, Target, Minimum, Ceiling, Term, End=-1, Raised=0, Rate=0, Grade;
        public bool Human;
        public AuctionState Status;
        [Newtonsoft.Json.JsonProperty(DefaultValueHandling=Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public BondClosure Closure;
        public Purpose Use;
        public ulong Project;
        public List<TenderBid> Bids=new List<TenderBid>();
        internal bool Live=>Status==AuctionState.Open;
        internal bool ConsistentClosure(){
            switch(Closure){
                case BondClosure.Unknown:return true;
                case BondClosure.Placed:return Status==AuctionState.Placed;
                case BondClosure.Withdrawn:return Status==AuctionState.Cancelled && End<Opened+2;
                case BondClosure.Succession:return Status==AuctionState.Cancelled && Bids!=null && Bids.Count==0;
                case BondClosure.Interrupted:return Status==AuctionState.Interrupted && End==Opened+2;
                case BondClosure.Unavailable:return Status==AuctionState.Failed && End>=Opened+2;
                case BondClosure.NeedEnded:return Status==AuctionState.Failed && End==Opened+2 && !Human;
                case BondClosure.Grade:
                case BondClosure.Ineligible:
                case BondClosure.Shortfall:
                case BondClosure.Settlement:return Status==AuctionState.Failed && End==Opened+2;
                default:return false;
            }
        }
        internal Bond Copy(){
            var copy=(Bond)MemberwiseClone();
            copy.Bids=Bids.Select(x=>x.Copy()).ToList();return copy;
        }
    }
    sealed partial class Records {
        public bool ExchangeOpened;
        public int PrivateTurn=-1;
        public int[] PrivateChanges;
        public List<Bond> Bonds=new List<Bond>();
        void CheckBonds(){
            if(PrivateTurn< -1 || PrivateTurn>Turn || (PrivateChanges==null)!=(PrivateTurn<0) ||
               PrivateChanges!=null && (PrivateChanges.Length!=Count || PrivateChanges.Any(x=>x<0)) ||
               Observation< -1 || Observation>Turn || (Tight==null)!=(Observation<0) ||
               (Tight==null)!=(Recovered==null) ||
               Tight!=null && (Tight.Length!=Count || Tight.Any(x=>x< -3 || x>3) ||
                   Recovered.Length!=Count || Recovered.Any(x=>x< -1 || x>Observation)) ||
               Bonds==null || Bonds.Count>10000 || Bonds.Any(x=>x==null) ||
               Bonds.Count>0 && (Format<2 || !ExchangeOpened) ||
               Bonds.GroupBy(x=>x.Id).Any(g=>g.Count()!=1) ||
               Bonds.Where(x=>x.Live).GroupBy(x=>x.Borrower).Any(g=>g.Count()>1))
                throw new InvalidDataException("Émissions incompatibles");
            var loans=Loans.Where(l=>l.Issue!=0).ToDictionary(l=>l.Id);
            var positions=new Dictionary<string,int>();
            if(Bonds.Count>0)for(int ix=0;ix<Cash.Entries.Count;ix++){
                var receipt=Cash.Entries[ix];
                if(receipt.Id.StartsWith("issue-",StringComparison.Ordinal))positions[receipt.Id]=ix;
            }
            var ids=new HashSet<int>(Loans.Select(x=>x.Id));
            foreach(var b in Bonds){
                if(b.Id<1 || b.Id>Serial || !ids.Add(b.Id) || b.Borrower<0 || b.Borrower>=Count ||
                   b.Opened<0 || b.Opened>Turn || b.Opened>int.MaxValue-2 ||
                   !Enum.IsDefined(typeof(AuctionState),b.Status) || !Enum.IsDefined(typeof(Purpose),b.Use) ||
                   !Auction.Valid(b.Target,b.Minimum,b.Ceiling) || b.Term!=5 && b.Term!=10 && b.Term!=20 ||
                   b.Grade<1 || b.Grade>3 || b.Human!=(b.Use==Purpose.Treasury) ||
                   (b.Use==Purpose.Investment)!=(b.Project!=0) ||
                   (b.Live?b.End!=-1:b.End<b.Opened || b.End>Turn) || !b.ConsistentClosure() ||
                   b.Bids==null || b.Bids.Count>=Count ||
                   b.Bids.Any(x=>x==null || x.Lender<0 || x.Lender>=Count || x.Lender==b.Borrower ||
                       x.Quantity<1 || x.Quantity>3*b.Target/5 || x.Rate<0 || x.Rate>b.Ceiling ||
                       x.Eligible<0 || x.Eligible>x.Quantity || x.Loan<0 || x.Former && (b.Live || !x.Human)) ||
                   b.Bids.GroupBy(x=>x.Lender).Any(g=>g.Count()!=1))
                    throw new InvalidDataException("Conditions d’émission incohérentes");
                if(b.Status!=AuctionState.Placed){
                    if(b.Raised!=0 || b.Rate!=0 || b.Bids.Any(x=>x.Loan!=0 || x.Eligible!=0))
                        throw new InvalidDataException("Titre sans clôture");
                    continue;
                }
                var result=Auction.Clear(b.Bids.Where(x=>x.Eligible>0).Select(x=>new Bid(x.Lender,x.Eligible,x.Rate)).ToArray(),
                    b.Target,b.Minimum,b.Ceiling,b.Opened);
                if(result==null || b.End!=b.Opened+2 || b.Raised!=result.Volume || b.Rate!=result.Cutoff)
                    throw new InvalidDataException("Adjudication incohérente");
                // The individual receipts are successive accounting parts of one native
                // credit. Their running total, order and lender identities must agree.
                var coupons=result.Coupons(b.Term,b.Opened);
                int last=-1,first=0;
                foreach(var x in b.Bids.OrderBy(y=>y.Lender)){
                    int lots=result.Lots(x.Lender);
                    if(lots==0 && x.Loan==0)continue;
                    Loan l;
                    if(lots==0 || x.Loan<=b.Id || !loans.TryGetValue(x.Loan,out l) || l.Issue!=b.Id ||
                       l.Creditor!=x.Lender || l.Debtor!=b.Borrower || l.Length!=b.Term || l.Amount!=Bond.Unit*lots ||
                       l.Percent!=b.Rate || l.Opened!=b.End || l.Start!=b.End || l.Previous!=0 || l.Replaces!=0 || l.Program!=0 ||
                       !l.Coupons.SequenceEqual(coupons[x.Lender]) || l.Savings || l.Initiator!=b.Borrower || l.Status==Phase.Waiting || l.Status==Phase.Refused || l.Status==Phase.Expired)
                        throw new InvalidDataException("Part de dette non justifiée");
                    int at;
                    if(!positions.TryGetValue("issue-"+l.Id,out at) ||
                       last>=0 && (at!=last+1 || Cash.Entries[last].CreditAfter!=Cash.Entries[at].CreditBefore))
                        throw new InvalidDataException("Reçus de levée discontinus");
                    if(last<0)first=Cash.Entries[at].CreditBefore;
                    last=at;
                    loans.Remove(x.Loan);
                }
                if(last<0 || (long)Cash.Entries[last].CreditAfter-first!=b.Raised*Bond.Unit*1000L)
                    throw new InvalidDataException("Crédit global sans contrepartie");
            }
            if(loans.Count!=0)throw new InvalidDataException("Prêt sans émission");
        }
    }
    sealed partial class Council {
        internal bool Industrial=>S.ExchangeOpened || W.Countries.Any(x=>x.Alive && x.Era>=5);
        internal bool HasExchange=>Perimetre125.Emissions && MarcheHistorique125;
        bool MarcheHistorique125=>Rules109.Enabled(Modules109.Bonds) && W.CongressOpen && Industrial;
        bool MarketReady=>S.Unchanged(S.CashSequence) && MarcheHistorique125 && W.Turn==S.Turn && S.LastTick==W.Turn && !S.Cash.Frozen && W.Turn<int.MaxValue-42;
        internal bool Raising(int i)=>S.Bonds.Any(b=>b.Borrower==i && b.Live);
        internal int Promised(int who){
            return S.Bonds.Where(b=>b.Live).SelectMany(b=>b.Bids).Where(x=>x.Lender==who).Sum(x=>Bond.Unit*x.Quantity);
        }
        bool SoundSeat(int i){
            return W.Active(i) && W.Countries[i].Era>=1 && !W.Countries[i].Revolution &&
                !Gov(i).Crisis && !Gov(i).Interim && !S.Loans.Any(l=>l.Debtor==i && l.Outstanding &&
                    (l.Misses>0 || l.Arrears>0 || l.Standstill || l.Status==Phase.Missed || l.WantsGrace));
        }
        // Neither the number nor the names of other applicants enter this public risk band.
        internal int MarketGrade(int i){
            int score=CreditRating(i);
            return score>=80?1:score>=65?2:3;
        }
        bool CleanHistory(Loan l){
            if(l.Status!=Phase.Done || l.PrincipalPaid!=l.Amount || l.Loss!=0 || l.Misses!=0 ||
               l.Standstill || l.GraceUsed || l.Last<0 || l.Period!=l.Length)return false;
            // Consecutive misses reset after a catch-up. Check the actual payments
            // before letting a recovered borrower issue a longer loan.
            string key="due-"+l.Id;
            int k=0,remaining=l.Amount;
            foreach(var r in S.Cash.Entries){
                if(r.Id!=key)continue;
                int principal=k+1==l.Length?remaining:l.Amount/l.Length;
                if(k>=l.Length || r.Amount!=principal+l.Coupon(k,remaining))return false;
                remaining-=principal;k++;
            }
            return k==l.Length && remaining==0;
        }
        internal int AccessTier(int i){
            int level=W.Countries[i].Era;
            if(level>=4)return level>=5?3:2;
            bool proven=DebtHistory(i).Any(group=>group.Sum(l=>(long)l.Amount)>=Bond.StartSize &&
                group.All(CleanHistory));
            return proven?2:1;
        }
        // Estimate the peak across all overlapping loans including periods of grace or war.
        long Overhang(int i,bool includeAid=true){
            return S.Loans.Where(l=>l.Debtor==i && l.Outstanding)
                .Sum(l=>(long)Math.Max(l.Instalment(),CreditReading.Peak(l.Amount,l.Length,l.Percent)))+
                S.Leases.Where(a=>a.Operator==i && a.Status==Phase.Current && !a.Paused).Sum(a=>(long)a.Fee)+
                S.Calls.Where(a=>a.Helper==i && a.Run?.Live==true && !a.Run.Paused).Sum(a=>(long)a.Run.Money)+
                (includeAid?S.Aids.Where(a=>a.From==i && a.Status==Phase.Current).Sum(a=>(long)a.Amount):0);
        }
        int Headroom(int i,int tier){
            if(BorrowBlocks(i)!=IssueBlock.None)return 0;
            long income=Math.Max(0,W.Countries[i].Net);
            return (int)Math.Max(0L,income*80*(tier==1?25:tier==2?35:45)/10000-Overhang(i));
        }
        internal int IssueLimit(int i,int term,int ceiling){
            if(!W.Active(i))return 0;
            int tier=AccessTier(i);
            return Math.Min(MaxDeposit(W.Bank.Raw(i)),CreditLimit(tier,Headroom(i,tier),term,ceiling));
        }
        internal static int MaxDeposit(int raw){
            return (int)(((long)int.MaxValue-raw)/(1000*Bond.Unit))*Bond.Unit;
        }
        internal static int CreditLimit(int tier,int available,int term,int ceiling){
            if(tier<1 || tier>3 || ceiling<0 || ceiling>12 || term!=5 && term!=10 && term!=20 ||
               tier==1 && term>5 || tier==2 && term>10)return 0;
            // The principal divides evenly. Round the interest half up on the aggregate principal.
            long lots=(Math.Max(0L,available)*100+49)/(100/term+ceiling)/Bond.Unit;
            return (int)Math.Min(tier==1?1000:tier==2?5000:500000,lots*Bond.Unit);
        }
        internal int BondCapacity(int i){
            if(LenderBlocks(i)!=IssueBlock.None)return 0;
            long borrowed=S.Loans.Where(l=>l.Debtor==i && l.Outstanding).Sum(l=>(long)l.Balance);
            long free=W.Bank.Raw(i)/1000L-borrowed-Math.Max(30,W.Countries[i].Net)-Overhang(i,false)-Committed(i);
            return (int)Math.Max(0,Math.Min(500000L,free));
        }
        internal bool Investor(int lender,int debtor){
            return W.AtPeace(lender,debtor) && !Facing(lender,debtor) &&
                W.Countries[lender].Era>=1 && !W.Countries[lender].Revolution && !Raising(lender) &&
                LegalCredit(lender,debtor,Bond.Unit,1,5,0);
        }
        bool MayPublish(int who){
            return PublicationBlocks(who)==IssueBlock.None;
        }
        internal Bond Announce(int who,int amount,int minimum,int ceiling,int term,Purpose use=Purpose.Treasury,ulong project=0){
            if(!Perimetre125.Emissions || !W.Active(who) || amount%Bond.Unit!=0 || minimum%Bond.Unit!=0 || !Auction.Valid(amount/Bond.Unit,minimum/Bond.Unit,ceiling) ||
               !Enum.IsDefined(typeof(Purpose),use) || W.Countries[who].Human!=(use==Purpose.Treasury) ||
               (use==Purpose.Investment)!=(project!=0) || IssueLimit(who,term,ceiling)<amount ||
               !MayPublish(who))return null;
            var b=new Bond{Id=++S.Serial,Borrower=who,Human=W.Countries[who].Human,Target=amount/Bond.Unit,
                Minimum=minimum/Bond.Unit,Ceiling=ceiling,Term=term,Use=use,Project=project,
                Grade=MarketGrade(who),Opened=W.Turn,Status=AuctionState.Open};
            S.ExchangeOpened=true;S.Format=Math.Max(S.Format,2);S.Bonds.Add(b);
            S.Note(who,who,"Emprunt d’État n° "+b.Id+" • Offres acceptées avant le tour "+(b.Opened+2));
            return b;
        }
        internal bool BidFor(int lender,int issuer,int id,int amount,int rate){
            var b=S.Bonds.Find(x=>x.Id==id);
            if(!Perimetre125.Emissions || b==null || !b.Live || b.Borrower!=issuer || !MarketReady ||
               W.Turn<b.Opened || W.Turn>=b.Opened+2 || !Investor(lender,issuer) ||
               b.Human!=W.Countries[issuer].Human || amount<Bond.Unit || amount%Bond.Unit!=0 || amount>3*b.Target/5*Bond.Unit ||
               rate<0 || rate>b.Ceiling || b.Bids.Exists(x=>x.Lender==lender) ||
               BondCapacity(lender)<amount+Promised(lender))return false;
            b.Bids.Add(new TenderBid{Lender=lender,Quantity=amount/Bond.Unit,Rate=rate,Human=W.Countries[lender].Human});
            b.Bids.Sort((a,d)=>a.Lender.CompareTo(d.Lender));
            return true;
        }
        internal bool WithdrawBid(int who,int issuer,int id){
            var b=S.Bonds.Find(x=>x.Id==id);
            return b!=null && b.Borrower==issuer && b.Live && W.Active(who) && W.Turn==S.Turn && S.Unchanged(S.CashSequence) &&
                W.Turn<b.Opened+2 && b.Bids.RemoveAll(x=>x.Lender==who && x.Human==W.Countries[who].Human)==1;
        }
        internal bool WithdrawIssue(int who,int id){
            var b=S.Bonds.Find(x=>x.Id==id);
            if(b==null || !b.Live || b.Borrower!=who || !W.Active(who) || W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) ||
               b.Human!=W.Countries[who].Human || W.Turn>=b.Opened+2)return false;
            b.End=W.Turn;b.Status=AuctionState.Cancelled;b.Closure=BondClosure.Withdrawn;
            S.Note(who,who,"Emprunt d’État n° "+b.Id+" • Émission retirée");return true;
        }
    }
}
