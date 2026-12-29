namespace Concert {
    // The native window can take several frames to open. Never retain a list
    // position, a mutable hearing or a reference to the original projection.
    sealed class AgendaLetter116 {
        readonly LetterTicket ticket;
        readonly int target,victim,since,pool,begin;
        internal readonly int Tab,Id,Borrower=-1;
        internal readonly bool NativeReply;
        internal AgendaLetter116(Panel p,DispatchItem item){
            ticket=new LetterTicket(p,item);
            Tab=item.Tab;Id=item.Id;
            if(item.IsRuling){
                var r=p.Rulings[item.Index];
                pool=r.Pool;begin=r.Begin;NativeReply=RulingText.NeedsReply(r);
            }else if(Tab==7)Borrower=p.Dockets[item.Index].Borrower;
            else if(item.Ballot(p) is Hearing h){
                target=h.Target;victim=h.Victim;since=h.Since;
            }
        }
        internal DispatchItem Resolve(Panel p){
            if(p==null || !p.Congress || !Agenda16.Enabled(Tab))return null;
            var item=ticket.Resolve(p,false);
            if(item==null || !item.Institutional)return null;
            if(item.IsRuling){
                var r=p.Rulings[item.Index];
                return r.Pool==pool && r.Begin==begin && RulingText.NeedsReply(r)==NativeReply?item:null;
            }
            if(Tab==7)return p.Dockets[item.Index].Borrower==Borrower?item:null;
            var h=item.Ballot(p);
            return h!=null && h.Target==target && h.Victim==victim && h.Since==since?item:null;
        }
        internal int FundIndex(Panel p)=>Tab==7 && p.Congress?
            System.Array.FindIndex(p.Dockets,d=>d.Id==Id && d.Borrower==Borrower):-1;
    }
}
