using System;
using System.Linq;
namespace Concert {
    // All values here are indicative. Only the ledger and the native stock establish a payment.
    sealed class Brief {
        internal int Now,Next,Last,Stops;
        internal long Forgone,Total;
        internal bool Blocked,Sanction129,CanCounter129;
        internal string Motif139;
        internal bool Choix139=>!Blocked || CanCounter129;
        internal static bool CanLeave(Pact t,int who)=>t!=null && t.Contains(who);
        internal static bool Replaces(Aid proposal,Aid active){
            return active.Status==Phase.Current && active.To==proposal.To && active.Id!=proposal.Id &&
                (proposal.Exclusive || active.Exclusive);
        }
        internal static Brief Of(Panel p,Aid a){
            var stop=p.Aids.Where(old=>Replaces(a,old)).ToArray();
            bool payer=a.From==p.Who;
            bool sanction=p.Links.Any(l=>l.Empire==(payer?a.To:a.From) && l.AidSanction129);
            return new Brief{Now=payer?-a.Amount:a.Amount,Last=a.Opened+1,Total=a.Amount*(long)a.Periods,
                Stops=stop.Length,Forgone=stop.Sum(old=>old.Amount*(long)(old.Periods-old.Paid)),
                Sanction129=sanction,Motif139=a.Obstacle139,
                CanCounter129=!sanction && (a.Obstacle139==null || a.Obstacle139=="H015") && (!payer || p.Raw>=1000) && a.Parent==0 && p.Turn<=a.Opened+1 && a.Status==Phase.Waiting && a.Respondent==p.Who,
                Blocked=a.Obstacle139!=null || sanction || payer && (stop.Length>0 || p.Raw<a.Amount*1000L) || p.Turn>a.Opened+1};
        }
        internal static Brief Of(Panel p,Loan l){
            bool payer=l.Creditor==p.Who;
            int first=CreditReading.First(l.Amount,l.Length,l.Percent);
            return new Brief{Now=payer?-l.Amount:l.Replaces>0?0:l.Amount,Last=l.Opened+2,Total=l.Projected(),
                Next=payer?first:-first,
                Motif139=l.AccordBloque139?(p.Links.Any(x=>x.Empire==l.Initiator && x.AidSanction129)?"A016":"H057"):null,
                CanCounter129=!l.Caduc139 && l.Previous==0 && l.Status==Phase.Waiting && l.Respondent==p.Who &&
                    p.Turn<=l.Opened+2 && (!payer || p.Raw>=(l.Replaces>0?l.Amount:2)*1000L),
                Blocked=l.AccordBloque139 || payer && p.Raw<l.Amount*1000L || p.Turn>l.Opened+2};
        }
        internal static int Needed(Pact t)=>t.Voters.Count(i=>!t.Yes.Contains(i));
        internal static int Movement(Panel p,Receipt r)=>r.From==p.Who?-r.Amount:r.To==p.Who?r.Amount:0;
        internal static int? Before(Panel p,Receipt r){
            if(r==null)return null;
            return r.From==p.Who?r.DebitBefore:r.To==p.Who?r.CreditBefore:(int?)null;
        }
        internal static int? After(Panel p,Receipt r){
            if(r==null)return null;
            return r.From==p.Who?r.DebitAfter:r.To==p.Who?r.CreditAfter:(int?)null;
        }
        internal static long? Between(Panel p,Receipt newer,Receipt older)=>(long?)Before(p,newer)-After(p,older);
        internal static long? SinceLast(Panel p)=>(long)p.Raw-After(p,p.Receipts.FirstOrDefault());
    }

    // Drafts belong to one revision of one offer. Never reuse the unrelated creation form.
    sealed class RevisionDraft {
        int seat,generation,turn,revision,id=-1;
        internal string Amount,Count,Rate;
        internal bool Exclusive;
        internal int Share;
        internal void Cancel(){id=-1;}
        internal bool Open(Panel p,int key){
            return id>0 && id==key && generation==p.Generation && turn==p.Turn && seat==p.Who && revision==p.Revision;
        }
        void Bind(Panel p,int key,int value,int count){
            generation=p.Generation;turn=p.Turn;seat=p.Who;revision=p.Revision;id=key;
            Amount=value.ToString();Count=count.ToString();Rate="";Exclusive=false;Share=0;
        }
        internal void Edit(Panel p,Lease a){Bind(p,a.Id,a.Fee,a.Duration);Share=a.Share;}
        internal void Edit(Panel p,Loan l){Bind(p,l.Id,l.Amount,l.Length);Rate=l.Percent.ToString();}
        internal void Edit(Panel p,Aid a){Bind(p,a.Id,a.Amount,a.Periods);Exclusive=a.Exclusive;}
    }
}
