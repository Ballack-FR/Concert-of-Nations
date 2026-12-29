using System;
using System.Linq;
namespace Concert {
    sealed partial class Order {
        internal int Minimum=0;
        internal bool PrivateBid=>Action==Act.PlaceBid || Action==Act.PullBid;
        internal bool MarketAction=>Action>=Act.FloatBond && Action<=Act.CancelBond;
    }
    // A view contains one seat's own order. No reference to the book or other bids.
    sealed class BondView {
        internal readonly int Id,Issuer,Opened,Close,Target,Minimum,Term,Ceiling,Grade,Limit;
        internal readonly int Offered,Ask,Award,Raised,Rate;
        internal readonly bool Released;
        internal readonly AuctionState Status;
        internal readonly BondClosure Closure;
        internal readonly Purpose Use;
        internal bool Shortfall=false;
        internal IssueBlock Blocks;
        internal bool Live=>Status==AuctionState.Open;
        internal BondView(Bond b,TenderBid mine,int award,int limit){
            Id=b.Id;Issuer=b.Borrower;Opened=b.Opened;Close=b.Live?b.Opened+2:b.End;
            Target=b.Target*Bond.Unit;Minimum=b.Minimum*Bond.Unit;Grade=b.Grade;Ceiling=b.Ceiling;
            Term=b.Term;Status=b.Status;Closure=b.Closure;Use=b.Use;Limit=limit;
            // The final price and award suffice after closing. A losing bidder
            // sees the release, never historical terms from a former occupant.
            Released=!b.Live && mine!=null && award==0;
            Offered=b.Live && mine!=null?Bond.Unit*mine.Quantity:0;
            Ask=b.Live && mine!=null?mine.Rate:0;Award=award;
            Raised=b.Raised*Bond.Unit;Rate=b.Rate;
        }
    }
    // This summary receives only the loans visible to the local sovereign.
    // Individual extensions, arrears and suspensions can split the due dates.
    sealed class BondHolding {
        internal readonly Loan[] Parts;
        internal readonly int Next=-1,Due,Interest,Balance,Paid,Loss;
        internal readonly bool Paused,Delinquent,Refinanced;
        internal BondHolding(Panel p,int id){
            Parts=id<=0?Array.Empty<Loan>():p.Loans.Where(l=>l.Issue==id &&
                (l.Creditor==p.Who || l.Debtor==p.Who)).OrderBy(l=>l.Creditor).ToArray();
            foreach(var l in Parts){
                Interest+=l.Projected()-l.Amount;
                Balance+=l.Balance;Paid+=l.PrincipalPaid+l.InterestPaid;Loss+=l.Loss;
                if(l.Status==Phase.Replaced)Refinanced=true;
                if(!l.Outstanding)continue;
                if(l.Status==Phase.Missed || l.Misses>0 || l.Arrears>0 || l.InterestDue>0)Delinquent=true;
                if(l.Standstill || Terms.Interrupted(p,l)){Paused=true;continue;}
                if(l.Status!=Phase.Current || l.Next<=p.Turn)continue;
                if(Next<0 || l.Next<Next){Next=l.Next;Due=0;}
                if(l.Next==Next)Due+=l.Instalment();
            }
        }
    }
    sealed partial class Panel {
        internal bool MarketNews;
        internal CongressPhase Chamber;
        internal string MarketCondition {
            get {
                if(Exchange)return "";
                switch(Chamber){
                    case CongressPhase.Base:return "BondBase";
                    case CongressPhase.Disabled:return "BondOff";
                    case CongressPhase.Waiting:return "BondWait";
                    case CongressPhase.Open:return "BondIndustry";
                    default:return "BondUnknown";
                }
            }
        }
        internal BondHolding Holding(int id)=>new BondHolding(this,id);
        internal bool IsMarketReceipt(Receipt r){
            if(r==null || r.Id==null || r.From!=Who && r.To!=Who)return false;
            foreach(var l in Loans){
                if(l.Issue<=0)continue;
                if(r.From==l.Creditor && r.To==l.Debtor && r.Id=="issue-"+l.Id)return true;
                if(r.From==l.Debtor && r.To==l.Creditor && (r.Id=="due-"+l.Id || r.Id=="cure-"+l.Id))return true;
            }
            return false;
        }
        internal BondView[] Titles=Array.Empty<BondView>();
        internal bool Exchange,Congress,Industry,CanPublish;
        internal int Tier,Pledged,IssueRoom;
        // Keep a deliberate choice. While publication waits in the simulation
        // queue, the same bulletin remains selected until its title exists.
        internal int MarketSelection(int choice,int portrait){
            var rows=MarketTitles(portrait);
            return (rows.FirstOrDefault(b=>b.Id==choice)??rows.FirstOrDefault(b=>b.Live)??rows.FirstOrDefault())?.Id??0;
        }
        internal int Issuance(int term,int rate){
            return CanPublish?Math.Min(Council.MaxDeposit(Raw),Council.CreditLimit(Tier,IssueRoom,term,rate)):0;
        }
    }
    sealed partial class Council {
        void ShowBonds(Panel p){
            int i=p.Who;
            p.Exchange=HasExchange;p.Congress=W.CongressOpen;p.Industry=Industrial;p.Chamber=W.Rules.Congress;
            p.Tier=AccessTier(i);p.Pledged=Promised(i);
            p.IssueRoom=Headroom(i,p.Tier);
            p.IssueBlocks=BorrowBlocks(i);
            if(p.IssueBlocks==IssueBlock.None &&
                CreditLimit(p.Tier,p.IssueRoom,p.Tier==1?5:p.Tier==2?10:20,0)<Bond.StartSize)
                p.IssueBlocks|=IssueBlock.Capacity;
            if(MaxDeposit(p.Raw)<Bond.StartSize)p.IssueBlocks|=IssueBlock.Capacity;
            p.IssueBlocks|=Perimetre125.Emissions?PublicationBlocks(i):IssueBlock.Closed;
            p.CanPublish=p.IssueBlocks==IssueBlock.None;
            var lender=Perimetre125.Emissions?LenderBlocks(i):IssueBlock.Closed;
            int budget=Math.Max(0,BondCapacity(i)-p.Pledged);
            if(lender==IssueBlock.None && budget<Bond.Unit)lender=IssueBlock.Reserve;
            var held=p.Loans.Where(l=>l.Issue>0).ToLookup(l=>l.Issue);
            var active=S.Bonds.Where(b=>b.Live && (b.Borrower==i || W.Met(i,b.Borrower)))
                .OrderByDescending(b=>b.Borrower==i).ThenBy(b=>b.Opened).ThenBy(b=>b.Borrower);
            // Apply the archive cap independently to the map and each audience.
            int[] seen=new int[W.Count];
            var past=S.Bonds.Where(b=>!b.Live && (b.Borrower==i || W.Met(i,b.Borrower)))
                .OrderByDescending(b=>b.End).ThenByDescending(b=>b.Id)
                .Where(b=>seen[b.Borrower]++<64 || held[b.Id].Any(l=>l.Outstanding));
            p.LocalBooks=active.Concat(past).Select(b=>{
                var mine=b.Bids.FirstOrDefault(x=>x.Lender==i && x.Human && !x.Former);
                int award=b.Borrower==i?0:held[b.Id].Where(l=>l.Creditor==i).Sum(l=>l.Amount);
                var blocks=lender;
                if(b.Live && b.Borrower!=i && mine==null){
                    if(b.Opened+2<=W.Turn)blocks|=IssueBlock.Closed;
                    if(!Investor(i,b.Borrower) && (blocks & IssueBlock.Live)==0)blocks|=IssueBlock.Partner;
                }
                int limit=b.Live && b.Borrower!=i && mine==null && blocks==IssueBlock.None?
                    Bond.Unit*Math.Min(budget/Bond.Unit,3*b.Target/5):0;
                return new BondView(b,mine,award,limit){
                    Blocks=blocks,
                    Shortfall=b.Borrower==i && b.Status==AuctionState.Failed &&
                        (b.Closure==BondClosure.Shortfall ||
                         b.Closure==BondClosure.Unknown && b.Bids.Sum(x=>(long)x.Quantity)<b.Minimum)
                };
            }).ToArray();
            int archived=0;
            p.Titles=p.LocalBooks.Where(b=>b.Live || archived++<64 || held[b.Id].Any(l=>l.Outstanding)).ToArray();
            p.LastBidClose=p.Titles.Where(b=>b.Offered>0).Select(b=>b.Close).DefaultIfEmpty(0).Max();
            p.MarketNews=p.Titles.Any(b=>b.Live?b.Limit>=Bond.Unit:
                b.Close==p.Turn && (b.Issuer==i || b.Released || b.Award>0));
        }
        bool BondAction(Order o){
            int i=o.Who;
            if(!W.Countries[i].Human || o.Third!=-1 || o.Exclusive || o.Letter!=0 || S.LastTick!=W.Turn)return false;
            if(o.Action==Act.FloatBond)return o.Other==i && o.Id==0 &&
                Announce(i,o.Amount,o.Minimum,o.Rate,o.Periods)!=null;
            if(o.Minimum!=0 || o.Periods!=0 || o.Id<=0)return false;
            if(o.Action==Act.PlaceBid)return BidFor(i,o.Other,o.Id,o.Amount,o.Rate);
            if(o.Amount!=0 || o.Rate!=0)return false;
            if(o.Action==Act.CancelBond)return i==o.Other && WithdrawIssue(i,o.Id);
            return o.Action==Act.PullBid && W.Met(i,o.Other) && WithdrawBid(i,o.Other,o.Id);
        }
        // Consent to a new debt or a private bid belongs to the current
        // controller. Existing, disbursed debt stays with the sovereign.
        internal bool RecheckOwners(int[] replaced=null){
            bool changed=false;
            bool turnover(int seat,bool human)=>!W.Active(seat) || W.Countries[seat].Human!=human ||
                replaced!=null && Array.IndexOf(replaced,seat)>=0;
            foreach(var b in S.Bonds){
                if(!b.Live){
                    foreach(var x in b.Bids)
                        if(x.Human && !x.Former && turnover(x.Lender,true)){x.Former=true;changed=true;}
                    continue;
                }
                if(turnover(b.Borrower,b.Human)){
                    b.Status=AuctionState.Cancelled;b.Closure=BondClosure.Succession;b.End=W.Turn;b.Bids.Clear();changed=true;continue;
                }
                if(b.Bids.RemoveAll(x=>turnover(x.Lender,x.Human))!=0)changed=true;
            }
            return changed;
        }
    }
}
