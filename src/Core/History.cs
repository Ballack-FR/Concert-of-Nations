using System.Collections.Generic;
namespace Concert {
    sealed partial class Panel {
        // Only local records can disclose an elimination. This list never feeds Links.
        internal readonly Dictionary<int,int> ArchiveTurns103=new Dictionary<int,int>();
        internal bool Archived103(int id)=>Revision>=0 && id>=0 && id<Institution && id!=Who &&
            ArchiveTurns103.ContainsKey(id);
    }

    sealed partial class Council {
        void ShowHistory103(Panel p){
            void Register(int a,int b){
                int id=a==p.Who?b:b==p.Who?a:-1;
                if(id<0 || id>=W.Count || W.Active(id) || p.Archived103(id))return;
                var dates=S.GoneTurn103;
                int turn=dates!=null && id<dates.Length?dates[id]:-1;
                p.ArchiveTurns103[id]=turn>=0 && turn<=p.Turn?turn:-1;
            }
            // Les dossiers ont déjà filtré les participants et les bulletins connus.
            foreach(var d in p.Dockets){
                Register(p.Who,d.Borrower);
                foreach(var s in d.Known126)if(s.Vote!=0)Register(p.Who,s.Empire);
            }
            foreach(var e in p.Events)Register(e.A,e.B);
            foreach(var r in p.Receipts)Register(r.From,r.To);
            foreach(var l in p.Loans)Register(l.Creditor,l.Debtor);
            foreach(var a in p.Archives134)Register(p.Who,a.Partenaire(p.Who));
        }
    }
}
