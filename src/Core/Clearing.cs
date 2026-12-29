using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed partial class Council {
        sealed class ClosingBook {
            internal Bond Issue;
            internal int[] Supply;
            internal ClosingBook(Bond b,int seats){Issue=b;Supply=new int[seats];}
            internal Auction Clear(){
                var bids=Issue.Bids.Where(x=>Supply[x.Lender]>0)
                    .Select(x=>new Bid(x.Lender,Supply[x.Lender],x.Rate)).ToArray();
                return Auction.Clear(bids,Issue.Target,Issue.Minimum,Issue.Ceiling,Issue.Opened);
            }
        }
        bool RecheckMandate(Bond b){
            if(!b.Live)return false;
            if(!MarketReady || W.Turn!=b.Opened+2)
                CloseWithoutIssue(b,BondClosure.Unavailable);
            else if(!W.Active(b.Borrower) || W.Countries[b.Borrower].Human!=b.Human)
                CloseWithoutIssue(b,BondClosure.Ineligible);
            else if(MarketGrade(b.Borrower)>b.Grade)
                CloseWithoutIssue(b,BondClosure.Grade);
            else if(IssueLimit(b.Borrower,b.Term,b.Ceiling)<Bond.Unit*b.Target || !b.Human && !EligibleIssuer(b.Borrower))
                CloseWithoutIssue(b,BondClosure.Ineligible);
            else if(!b.Human && !StillUseful(b))
                CloseWithoutIssue(b,BondClosure.NeedEnded);
            return b.Live;
        }
        void CloseWithoutIssue(Bond b,BondClosure reason){
            bool uncertain=reason==BondClosure.Interrupted;
            b.Status=uncertain?AuctionState.Interrupted:AuctionState.Failed;b.End=W.Turn;b.Closure=reason;
            if(!uncertain)S.Note(b.Borrower,b.Borrower,"Emprunt d’État n° "+b.Id+" • Clôture sans versement");
        }
        // Before splitting a scarce budget, test whether each book could
        // clear even if all its eligible bids had first claim to their cash.
        // An impossible placement should never block a solvent neighbour.
        void ShareCash(List<ClosingBook> books){
            var capacity=new int[W.Count];
            for(int i=0;i<W.Count;i++){
                if(!W.Active(i) || !books.Any(k=>k.Issue.Bids.Exists(x=>x.Lender==i)))continue;
                int available=W.Countries[i].Human?BondCapacity(i):AllocationLimit(i);
                int held=S.Bonds.Where(b=>b.Live && b.Opened+2>W.Turn).SelectMany(b=>b.Bids)
                    .Where(x=>x.Lender==i).Sum(x=>x.Quantity);
                int free=available/Bond.Unit-held;
                if(free<=0)continue;
                capacity[i]=free;
                foreach(var pending in books){
                    var b=pending.Issue;var x=b.Bids.Find(a=>a.Lender==i);
                    if(x==null || !Investor(i,b.Borrower) || W.Countries[i].Human!=x.Human ||
                       !x.Human && RequiredReturn(i,b,Bond.Unit*x.Quantity,available)>x.Rate)continue;
                    pending.Supply[i]=Math.Min(free,x.Quantity);
                }
            }
            if(books.Count<2)return;
            foreach(var pending in books.Where(k=>k.Clear()==null).ToArray()){
                CloseWithoutIssue(pending.Issue,BondClosure.Shortfall);
                books.Remove(pending);
            }
            if(books.Count<2)return;
            for(int i=0;i<W.Count;i++){
                var list=books.Where(b=>b.Supply[i]>0)
                    .Select(b=>new{Book=b,Bid=b.Issue.Bids.Find(x=>x.Lender==i)})
                    .OrderBy(x=>x.Book.Issue.Borrower).ToArray();
                if(list.Length<2)continue;
                int demand=list.Sum(x=>x.Bid.Quantity);
                int free=capacity[i];
                if(free>=demand)continue;
                int split=0;
                foreach(var m in list){
                    int lots=free*m.Bid.Quantity/demand;
                    m.Book.Supply[i]=lots;split+=lots;
                }
                var remainder=Auction.ByRemainder(list.Length,k=>free*list[k].Bid.Quantity%demand,W.Turn);
                foreach(int k in remainder.Take(free-split))list[k].Book.Supply[i]++;
            }
        }
        void ClearBonds(){
            if(S.Cash.Frozen)return;
            var books=new List<ClosingBook>();
            foreach(var b in S.Bonds.Where(x=>x.Live)){
                if(W.Turn<b.Opened+2)continue;
                // Exclude withdrawn capacity before splitting a common investor.
                if(!RecheckMandate(b))continue;
                books.Add(new ClosingBook(b,W.Count));
            }
            if(books.Count==0)return;
            ShareCash(books);
            foreach(var pending in books.OrderBy(x=>x.Issue.Borrower)){
                var b=pending.Issue;
                if(S.Cash.Frozen)return;
                if(!RecheckMandate(b))continue;
                var auction=pending.Clear();
                if(auction==null || auction.Awards.Any(x=>!Investor(x.Lender,b.Borrower) ||
                    BondCapacity(x.Lender)<Bond.Unit*x.Quantity)){
                    CloseWithoutIssue(b,BondClosure.Shortfall);continue;
                }
                var transfer=new Syndicate(W.Bank,S,b,auction,pending.Supply);
                var result=transfer.Prepare()?transfer.Commit():Outcome.Invalid;
                if(result!=Outcome.Paid)CloseWithoutIssue(b,result==Outcome.Frozen?BondClosure.Interrupted:BondClosure.Settlement);
            }
        }
    }
}
