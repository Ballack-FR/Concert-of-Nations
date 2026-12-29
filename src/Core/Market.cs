using System;
using System.Linq;
namespace Concert {
    [Flags]
    enum IssueBlock {
        None=0, Closed=1, Unstable=2, Deficit=4, Rating=8, Pledge=16, Pending=32,
        Live=64, ThisTurn=128, Lenders=256, Capacity=512, Reserve=1024, Debt=2048, Partner=4096
    }
    sealed partial class Panel {
        internal IssueBlock IssueBlocks;
        internal int LastBidClose;
        internal BondView[] LocalBooks;
        bool Engagement125(BondView b)=>b.Live ? (b.Issuer==Who || b.Offered>0)
            : Loans.Any(l=>l.Issue==b.Id && l.Outstanding);
        internal bool Engagements125(int portrait)=>Rules109.Enabled(Modules109.Bonds) &&
            (portrait<0?Titles:LocalBooks??Titles).Any(b=>(portrait<0 || b.Issuer==portrait) && Engagement125(b));
        internal BondView[] MarketTitles(int portrait){
            return (portrait<0?Titles:LocalBooks??Titles).Where(b=>(portrait<0 || b.Issuer==portrait) && Engagement125(b)).ToArray();
        }
        internal int OpenIssues(int portrait)=>Titles.Count(b=>b.Live &&
            (portrait<0 || b.Issuer==portrait && b.Issuer!=Who));
        internal bool MarketNewsFor(int portrait){
            if(!Engagements125(portrait))return false;
            if(portrait<0)return MarketNews;
            return (LocalBooks??Titles).Any(b=>b.Issuer==portrait && b.Issuer!=Who &&
                (b.Live?b.Limit>=Bond.Unit:b.Close==Turn && (b.Released || b.Award>0)));
        }
    }
    sealed partial class Council {
        IssueBlock BorrowBlocks(int i){
            if(!MarketReady)return IssueBlock.Closed;
            var why=IssueBlock.None;
            if(!SoundSeat(i))why|=IssueBlock.Unstable;
            if(W.Countries[i].Deficit>0)why|=IssueBlock.Deficit;
            if(CreditRating(i)<55)why|=IssueBlock.Rating;
            if(Promised(i)>0)why|=IssueBlock.Pledge;
            if(S.Loans.Any(l=>l.Debtor==i && l.Status==Phase.Waiting) ||
               S.Rescues.Any(x=>x.Borrower==i && (x.Reserved>0 || x.Stage==Decision.Revision)))why|=IssueBlock.Pending;
            return why;
        }
        IssueBlock PublicationBlocks(int i){
            var why=IssueBlock.None;
            if(S.Serial>int.MaxValue-100 || S.Bonds.Count>=10000)why|=IssueBlock.Closed;
            if(Raising(i))why|=IssueBlock.Live;
            if(S.Bonds.Any(x=>x.Borrower==i && x.End==W.Turn))why|=IssueBlock.ThisTurn;
            if(Enumerable.Range(0,W.Count).Count(j=>Investor(j,i))<2)why|=IssueBlock.Lenders;
            return why;
        }
        IssueBlock LenderBlocks(int i){
            if(!MarketReady)return IssueBlock.Closed;
            var why=IssueBlock.None;
            if(!SoundSeat(i))why|=IssueBlock.Unstable;
            if(Raising(i))why|=IssueBlock.Live;
            if(MarketDebt(i))why|=IssueBlock.Debt;
            return why;
        }
    }
}
