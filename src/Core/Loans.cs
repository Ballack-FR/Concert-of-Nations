using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    // All indices refer to the unmodified snapshot, including after an inbox jump.
    sealed class LoanBook109 {
        internal readonly int Portrait,Who,Generation;
        internal readonly int[] Active,Offers,Archive,Debts;
        internal readonly long Owed,Lent;
        internal readonly long Service;
        readonly Loan[] loans;
        internal LoanBook109(Panel p,int portrait){
            Who=p.Who;Generation=p.Generation;Portrait=portrait;loans=p.Loans;
            var active=new List<int>();var offers=new List<int>();
            var archive=new List<int>();var debts=new List<int>();
            if(portrait==-1)Service=p.Service;
            for(int i=0;i<loans.Length;i++){
                if(!Contains(i))continue;
                Loan a=loans[i];
                if(a.Outstanding){
                    active.Add(i);
                    if(a.Debtor==Who){
                        debts.Add(i);Owed+=a.Balance;
                        if(portrait>=0 && a.Status==Phase.Current && !a.Standstill && a.Next>=0 &&
                            a.Next<=p.Turn+1 && !Terms.Interrupted(p,a))Service+=a.Instalment();
                    }
                    else Lent+=a.Balance;
                }else if(a.Status==Phase.Waiting)offers.Add(i);
                else archive.Add(i);
            }
            Active=active.ToArray();Offers=offers.ToArray();Archive=archive.ToArray();Debts=debts.ToArray();
        }
        internal bool Contains(int index){
            if(index<0 || index>=loans.Length)return false;
            var a=loans[index];
            if(a.Creditor!=Who && a.Debtor!=Who)return false;
            return Portrait==-1 || Portrait>=0 && Portrait!=Who && a.Program==0 &&
                (a.Creditor==Who?a.Debtor:a.Creditor)==Portrait;
        }
        internal int Find(int id){
            if(id<=0)return -1;
            int k=Array.FindIndex(loans,a=>a.Id==id);
            return Contains(k)?k:-1;
        }
        internal int[] Rows(int group)=>group==0?Active:group==1?Offers:group==2?Archive:group==3?Debts:Array.Empty<int>();
        internal static int Group(Loan a)=>a.Outstanding?0:a.Status==Phase.Waiting?1:2;
        internal static string Result(Loan a,int who){
            if(a.Status==Phase.Refused)return L.F("H056")+" · "+(CreditUI31.Motif(a.Reason,L.Code)??L.F("BMFail"));
            if(a.Status==Phase.Done)return Aides128.Solde(a.Creditor==who,a.InterestPaid.ToString("N0",L.Culture));
            if(a.Loss>0)return L.F("Loss103",a.Loss.ToString("N0",L.Culture));
            return L.Report(a.Reason);
        }
    }
    sealed class LoanReturn109 {
        internal readonly int Group,First,Id;
        readonly int portrait,who,generation;
        internal LoanReturn109(LoanBook109 book,int group,int first,int id){
            Group=group;First=first;Id=id;portrait=book.Portrait;who=book.Who;generation=book.Generation;
        }
        internal bool Matches(LoanBook109 book)=>who==book.Who && portrait==book.Portrait && generation==book.Generation;
        internal bool Closed(LoanBook109 book){
            if(!Matches(book) || Group==2)return false;
            int index=book.Find(Id);
            return index<0 || book.Archive.Contains(index);
        }
    }
}
