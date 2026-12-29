using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using Newtonsoft.Json;
namespace Concert {
    sealed partial class Records {
        // Odd from the first native write through publication of all contracts.
        // Never serialized. A saved game can contain only a complete generation.
        [JsonIgnore] int cashSequence;
        internal int CashSequence=>Volatile.Read(ref cashSequence);
        internal bool Unchanged(int stamp)=> (stamp&1)==0 && CashSequence==stamp && !Cash.Frozen;
        // LastTick advances before the first payment. Between two services the cash
        // book is usable by the simulation, but the turn is not yet a save point.
        [JsonIgnore] int processingTurn;
        internal int SnapshotSequence {
            get {
                int stamp=CashSequence;
                return Volatile.Read(ref processingTurn)==0?stamp:-1;
            }
        }
        internal bool CanStore(int stamp)=>SnapshotSequence==stamp && Unchanged(stamp);
        internal bool BeginTurn115()=>Interlocked.CompareExchange(ref processingTurn,1,0)==0;
        internal void EndTurn115(){
            // Reject a native snapshot started before a turn even when no cash moved.
            Interlocked.Add(ref cashSequence,2);
            Volatile.Write(ref processingTurn,0);
        }
        internal void BeginPayment(){
            int current=CashSequence;
            if((current&1)!=0 || Cash.Frozen || Interlocked.CompareExchange(ref cashSequence,current+1,current)!=current)
                throw new InvalidOperationException("Règlement déjà en cours");
        }
        internal void EndPayment(){Interlocked.Increment(ref cashSequence);}
        // Stage only mutable entries. Existing contracts and previous receipts are read-only.
        internal Records PrepareBook(Bond source,out Bond book){
            var draft=(Records)MemberwiseClone();
            // The private award draft must pass its own Pack() size/consistency
            // check before any debit. The live record remains unavailable for saving.
            draft.processingTurn=0;
            draft.Authority=null;
            draft.Loans=new List<Loan>(Loans);
            draft.History=new List<Notice>(History);
            draft.Bonds=new List<Bond>(Bonds);
            book=source.Copy();
            draft.Bonds[Bonds.IndexOf(source)]=book;
            draft.Cash=new Ledger{Entries=new List<Receipt>(Cash.Entries)};
            draft.Cash.Check(Count+2,Turn);
            return draft;
        }
    }
    // A temporary accounting view, not a balance stored outside the save.
    sealed class Syndicate : IBank {
        readonly IBank bank;
        readonly int[] before,after,sequence;
        readonly int debtor,version,serial,entries;
        readonly Ledger prior;
        readonly Auction allocation;
        readonly Records state;
        readonly Bond original,planned;
        readonly Records draft;
        bool ready;
        int tried;
        public int Count=>bank.Count;
        public int Raw(int who){return after[who];}
        public void Add(int who,int units){after[who]=checked(after[who]+units*1000);}
        internal Syndicate(IBank cash,Records s,Bond b,Auction auction,int[] accepted){
            state=s;original=b;bank=cash;allocation=auction;debtor=b.Borrower;
            prior=s.Cash;version=s.CashSequence;serial=s.Serial;entries=prior.Entries.Count;
            sequence=auction.Awards.Select(x=>x.Lender).Concat(new[]{debtor}).ToArray();
            before=new int[bank.Count];after=new int[bank.Count];
            foreach(int i in sequence)before[i]=after[i]=bank.Raw(i);
            draft=s.PrepareBook(b,out planned);
            planned.Status=AuctionState.Placed;planned.Rate=auction.Cutoff;planned.Raised=auction.Volume;
            planned.End=s.Turn;planned.Closure=BondClosure.Placed;
            foreach(var offer in planned.Bids)offer.Eligible=accepted[offer.Lender];
        }
        bool Current(){
            if(!state.Unchanged(version) || state.Serial!=serial || state.Cash!=prior ||
               entries!=state.Cash.Entries.Count || state.Turn!=planned.End || !original.Live ||
               !state.Bonds.Contains(original) || original.Id!=planned.Id || original.Borrower!=debtor ||
               original.Human!=planned.Human || original.Opened!=planned.Opened || original.Target!=planned.Target ||
               original.Term!=planned.Term || original.Minimum!=planned.Minimum || original.Ceiling!=planned.Ceiling ||
               original.Grade!=planned.Grade || original.Use!=planned.Use || original.Project!=planned.Project ||
               original.Bids.Count!=planned.Bids.Count)return false;
            for(int i=0;i<planned.Bids.Count;i++){
                var a=original.Bids[i];var b=planned.Bids[i];
                if(a.Lender!=b.Lender || a.Human!=b.Human || a.Quantity!=b.Quantity ||
                    a.Rate!=b.Rate || a.Loan!=0 || a.Eligible!=0)return false;
            }
            return true;
        }
        internal bool Prepare(){
            if(ready || !Current())return false;
            if(draft.Serial>int.MaxValue-sequence.Length || !original.Live ||
               (long)before[debtor]+planned.Raised*Bond.Unit*1000L>int.MaxValue)return false;
            var coupons=allocation.Coupons(planned.Term,planned.Opened);
            foreach(int lender in sequence){
                if(lender==debtor)break;
                var bid=planned.Bids.Single(x=>x.Lender==lender);
                int units=allocation.Lots(lender)*Bond.Unit;
                var loan=new Loan{Id=++draft.Serial,Creditor=lender,Debtor=debtor,Initiator=debtor,Amount=units,
                    Balance=units,Percent=planned.Rate,Length=planned.Term,Opened=draft.Turn,Start=draft.Turn,
                    Next=draft.Turn+1,Status=Phase.Current,Issue=original.Id,Coupons=coupons[lender],Reason="Crédit versé • "+units};
                if(draft.Cash.Pay(this,"issue-"+loan.Id,draft.Turn,lender,debtor,units)!=Outcome.Paid)return false;
                draft.Loans.Add(loan);bid.Loan=loan.Id;
                draft.Note(lender,lender,"Emprunt d’État n° "+planned.Id+" • "+units+" placés à "+planned.Rate+" % par tour");
            }
            if(sequence.Sum(i=>(long)before[i]-after[i])!=0 ||
               (long)after[debtor]-before[debtor]!=planned.Raised*Bond.Unit*1000L)return false;
            draft.Note(debtor,debtor,"Emprunt d’État n° "+planned.Id+" • "+(planned.Raised*Bond.Unit)+" levés à "+planned.Rate+" % par tour");
            // Validate the ledger, the awarded quantities and the save size before touching cash.
            draft.Pack();ready=true;
            return true;
        }
        bool Matches(int written){
            for(int j=0;j<sequence.Length;j++){
                int i=sequence[j];
                if(bank.Raw(i)!=(j<written?after[i]:before[i]))return false;
            }
            return true;
        }
        // Only undo this operation's known delta. Reverse the credit before restoring
        // debits. Stop on any mismatch, including a third-party change to a written account.
        bool Reverse(){
            for(int j=tried-1;j>=0;j--){
                int i=sequence[j];int seen=bank.Raw(i);
                if(seen==before[i] && j==tried-1)continue;
                if(seen!=after[i])return false;
                try{bank.Add(i,(before[i]-after[i])/1000);}
                catch{if(bank.Raw(i)!=before[i])return false;}
                if(bank.Raw(i)!=before[i])return false;
            }
            for(int j=0;j<tried;j++)if(bank.Raw(sequence[j])!=before[sequence[j]])return false;
            return true;
        }
        internal Outcome Commit(){
            if(!ready || tried!=0 || !Current() || !Matches(0))return Outcome.Conflict;
            state.BeginPayment();
            try{
                try{
                    for(int j=0;j<sequence.Length;j++){
                        int who=sequence[j];
                        if(!Matches(j))throw new InvalidOperationException("Le solde a changé avant le mouvement");
                        tried=j+1;
                        bank.Add(who,(after[who]-before[who])/1000);
                        if(!Matches(j+1))throw new InvalidOperationException("Montant non confirmé");
                    }
                }catch{
                    try{if(Reverse())return Outcome.RolledBack;}catch{ /* uncertainty is terminal */ }
                    state.Cash.Frozen=true;return Outcome.Frozen;
                }
                // No allocation, callback, foreign mutation or I/O after the last balance check.
                state.Serial=draft.Serial;state.Cash=draft.Cash;state.Loans=draft.Loans;state.History=draft.History;
                original.Bids=planned.Bids;original.Raised=planned.Raised;original.Rate=planned.Rate;
                original.End=planned.End;original.Status=planned.Status;original.Closure=planned.Closure;
                return Outcome.Paid;
            }finally{state.EndPayment();}
        }
    }
}
