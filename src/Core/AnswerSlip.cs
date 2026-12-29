using System.Linq;
namespace Concert {
    // Shared view of one completed order. The exact object identifies this click across the two threads.
    sealed class DecisionResult {
        internal readonly Order Command;
        internal readonly bool Accepted;
        internal int Projet133 { get; private set; }
        internal int AidId109 { get; private set; }
        internal readonly Receipt Paid,Returned;
        internal readonly string Report;
        internal DecisionResult(Order order,bool accepted){Command=order;Accepted=accepted;}
        DecisionResult(Order order,bool accepted,Receipt paid,Receipt returned,string report):this(order,accepted){
            Paid=paid;Returned=returned;Report=report;
        }
        readonly int loanId=-1;
        internal readonly Receipt[] SupportPayments;
        internal readonly int PaidPeriods,TotalPeriods,Experience,Science;
        internal readonly bool MissingMission;
        DecisionResult(Order order,int id):this(order,true){loanId=id;}
        internal bool FeedbackFor(Panel p,Order submitted,int partner){
            if(!Accepted || p==null || submitted==null || !ReferenceEquals(Command,submitted) ||
                string.IsNullOrEmpty(Report) || p.Revision<=submitted.Revision || p.Generation!=submitted.Generation ||
                p.Who!=submitted.Who || p.Turn!=submitted.Turn || partner!=-1 && partner!=submitted.Other)return false;
            return p.Links.Any(l=>l.Empire==submitted.Other);
        }
        internal int LoanFor(Panel p,Order o){
            if(!Accepted || loanId<1 || p==null || o==null || !ReferenceEquals(Command,o) || p.Revision<=o.Revision ||
                p.Generation!=o.Generation || p.Who!=o.Who || p.Turn!=o.Turn)return -1;
            var loan=p.Loans.FirstOrDefault(l=>l.Id==loanId);
            if(loan==null || loan.Opened!=o.Turn)return -1;
            bool lend=o.Action==Act.Lend;
            return loan.Creditor==(lend?o.Who:o.Other) && loan.Debtor==(lend?o.Other:o.Who)?loanId:-1;
        }
        DecisionResult(Order o,Receipt[] parts,SupportRun plan):
            this(o,true,parts.FirstOrDefault(),null,"Soutien accepté"){
            SupportPayments=parts;PaidPeriods=plan.Paid;TotalPeriods=plan.Periods;
            Experience=plan.Worked;Science=plan.Researched;
            MissingMission=plan.Training!=Experience || plan.Research!=Science;
        }
        static DecisionResult SupportReceipt(Order o,Records s,int start,Appeal a,int local){
            var plan=a.Run;
            if(a.State!=CallState.Sent || plan.Started!=o.Turn)
                return new DecisionResult(o,true,null,null,a.Reason);
            var plain=new DecisionResult(o,true);
            if(s.Cash.Frozen || plan.Paid>1 || plan.Paid==1 && plan.Last!=o.Turn)return plain;
            // Bind each completed service to a distinct new receipt. Each copy
            // retains only the local balance. Never invent an aggregate transfer.
            string aid="relief-"+a.Id,xp="instructors-"+a.Id,research="research-"+a.Id;
            var rows=s.Cash.Entries.Skip(start).Where(x=>x!=null && (x.Id==aid || x.Id==xp || x.Id==research)).ToArray();
            if(rows.Any(r=>r.Turn!=o.Turn || !r.Valid(s.Count+2,o.Turn) || r.From!=a.Helper) ||
               rows.Select(r=>r.Id).Distinct().Count()!=rows.Length)return plain;
            bool Match(string name,int seat,int amount){
                var r=rows.FirstOrDefault(x=>x.Id==name);
                return amount==0?r==null:r!=null && r.To==seat && r.Amount==amount;
            }
            if(!Match(aid,a.Client,a.Delivered) || a.Delivered!=plan.Money*plan.Paid ||
               !Match(xp,s.Count+1,plan.Worked*5) || !Match(research,s.Count+1,plan.Researched*2) ||
               rows.Sum(x=>(long)x.Amount)!=a.Spent)return plain;
            for(int i=1;i<rows.Length;i++)if(rows[i-1].DebitAfter!=rows[i].DebitBefore)return plain;
            return new DecisionResult(o,rows.Select(x=>x.Local(local)).Where(r=>r!=null).ToArray(),plan);
        }
        // Only entries appended by this order (including an immediate AI answer) may acknowledge it.
        internal static DecisionResult Capture(Order o,bool ok,Records s,int start,int key,int local,bool voting=false){
            var plain=new DecisionResult(o,ok);
            if(o==null || s==null || start<0 || start>s.Cash.Entries.Count || o.Who!=local ||
                local<0 || local>=s.Count || o.Turn!=s.Turn)return plain;
            if(ok && o.Action==Act.ProposeAirport){
                // La contre-offre peut déjà avoir modifié la durée et les parts.
                if(key>0 && s.AirProjects.Exists(a=>a.Id==key && a.Opened==o.Turn && a.Guest==local &&
                    a.Host==o.Other && a.City==o.AirKey && a.Tile==o.ExpectedTile &&
                    a.Cost==o.Amount && a.Supply.Same(o.Supply)))plain.Projet133=key;
                return plain;
            }
            if(ok && (o.Action==Act.Offer || o.Action==Act.Request)){
                var aid=s.Aids.Find(a=>a.Id==key && a.By==local && a.Parent==0 && a.Opened==o.Turn &&
                    a.From==(o.Action==Act.Offer?local:o.Other) && a.To==(o.Action==Act.Offer?o.Other:local) &&
                    a.Amount==o.Amount && a.Periods==o.Periods && a.Exclusive==o.Exclusive);
                if(aid==null)return plain;
                var counter=aid.Status==Phase.Replaced?s.Aids.Find(a=>a.Parent==key && a.By==o.Other &&
                    a.Opened==o.Turn && a.From==aid.From && a.To==aid.To):null;
                plain.AidId109=counter?.Id??key;
                return plain;
            }
            if(ok && (o.Action==Act.Lend || o.Action==Act.Borrow)){
                bool lend=o.Action==Act.Lend;
                var loan=s.Loans.Find(x=>x.Id==key && x.Opened==o.Turn && x.Initiator==o.Who &&
                    x.Creditor==(lend?o.Who:o.Other) && x.Debtor==(lend?o.Other:o.Who) &&
                    x.Previous==0 && x.Replaces==0 && x.Amount==o.Amount && x.Percent==o.Rate && x.Length==o.Periods);
                if(loan==null)return plain;
                var counter=s.Loans.Find(x=>x.Previous==key && x.Opened==o.Turn && x.Initiator==o.Other &&
                    x.Creditor==loan.Creditor && x.Debtor==loan.Debtor);
                if(loan.Status==Phase.Replaced && counter==null)return plain;
                return new DecisionResult(o,counter?.Id??key);
            }
            if(ok && o.Action==Act.Support){
                var run=s.Calls.Find(x=>x.Id==key && x.Run!=null && (o.Id==0 || x.Run.Previous==o.Id)) ??
                    s.Calls.Find(x=>x.Id==o.Id && x.Run!=null && x.Run.Previous==0);
                if(run!=null && run.Helper==local && run.Client==o.Other && run.Target==o.Third &&
                    run.Start==o.ConflictTurn && run.First==o.Aggressor && run.Changed==o.Turn &&
                    run.Run.Money==o.Amount && run.Run.Periods==o.Periods && run.Run.Training==o.Xp && run.Run.Research==o.Tech)
                    return SupportReceipt(o,s,start,run,local);
                return plain;
            }
            if(o.Id<1)return plain;
            int id=o.Action==Act.Counter || o.Action==Act.ReviseLoan?key:o.Id;
            if(id<1)return plain;
            string reference,report=null,unpaid=null;int from,to,amount;
            bool refund=false;
            switch(o.Action){
                case Act.Accept:case Act.Counter:{
                    var a=s.Aids.Find(x=>x.Id==id);
                    if(!ok || a==null || o.Action==Act.Counter && a.Parent!=o.Id ||
                        !(a.From==local && a.To==o.Other || a.From==o.Other && a.To==local))return plain;
                    if(o.Action==Act.Counter){
                        if(a.By!=local || a.Opened!=o.Turn || a.Amount!=o.Amount || a.Periods!=o.Periods ||
                           a.Exclusive!=o.Exclusive || !s.Aids.Exists(x=>x.Id==o.Id && x.Status==Phase.Replaced &&
                           x.By==o.Other && x.From==a.From && x.To==a.To))return plain;
                        if(a.Paid==0 && a.Last<0 && (a.Status==Phase.Waiting || a.Status==Phase.Refused))
                            unpaid=a.Status==Phase.Waiting?"Réponse attendue.":"Proposition refusée";
                    }
                    if(a.Last==o.Turn && a.Paid==1 && (a.Status==Phase.Current || a.Status==Phase.Done))report="Accord conclu";
                    if(o.Action==Act.Counter && unpaid==null && report==null)return plain;
                    reference=a.Key;from=a.From;to=a.To;amount=a.Amount;break;
                }
                case Act.AcceptAirport:case Act.CounterAirport:{
                    var a=s.AirProjects.Find(x=>x.Id==id);
                    if(!ok || s.Cash.Frozen || a==null || (a.Guest!=local && a.Host!=local) ||
                       a.Partner(local)!=o.Other || !o.MatchesAirport(a) ||
                       (o.Action==Act.CounterAirport? !a.Countered || local!=a.Host : local!=a.Respondent))return plain;
                    if(a.Signed!=o.Turn)return plain;
                    from=local;to=s.Count+1;
                    amount=local==a.Host?a.HostCost:a.GuestCost;
                    if(amount<=0)return plain;
                    reference=(local==a.Host?"piste-hote-":"piste-")+id;
                    break;
                }

                case Act.SignPort:{
                    var port=s.Ports.Find(x=>x.Id==id);
                    if(!ok || port==null || port.Host!=local || port.Guest!=o.Other || port.Key!=o.AirKey ||
                        port.Tile!=o.ExpectedTile || port.Rent<=0 || port.Start!=o.Turn || port.Last!=o.Turn ||
                        port.Paid!=1 || port.Credit!=0)return plain;
                    reference="air-"+id;from=port.Guest;to=port.Host;amount=port.Rent;break;
                }
                case Act.AcceptLoan:case Act.ReviseLoan:{
                    var l=s.Loans.Find(x=>x.Id==id);
                    if(!ok || l==null || o.Action==Act.ReviseLoan && l.Previous!=o.Id ||
                        !(l.Creditor==local && l.Debtor==o.Other || l.Creditor==o.Other && l.Debtor==local))return plain;
                    if(o.Action==Act.ReviseLoan){
                        if(l.Initiator!=local || l.Opened!=o.Turn || l.Amount!=o.Amount || l.Percent!=o.Rate || l.Length!=o.Periods ||
                           !s.Loans.Exists(x=>x.Id==o.Id && x.Status==Phase.Replaced && x.Initiator==o.Other &&
                           x.Creditor==l.Creditor && x.Debtor==l.Debtor && x.Replaces==l.Replaces))return plain;
                        if(l.Start<0 && (l.Status==Phase.Waiting || l.Status==Phase.Refused))
                            unpaid=l.Status==Phase.Waiting?"Réponse attendue.":"Offre refusée";
                    }
                    if(l.Start==o.Turn && l.Status==Phase.Current)
                        report=l.Replaces==0?"Crédit accordé":"Ancien créancier payé directement";
                    if(o.Action==Act.ReviseLoan && unpaid==null && report==null)return plain;
                    reference="issue-"+id;from=l.Creditor;to=l.Debtor;amount=l.Amount;
                    if(l.Replaces>0){
                        var old=s.Loans.Find(x=>x.Id==l.Replaces && x.Debtor==l.Debtor);
                        if(old==null || old.Creditor==l.Creditor)return plain;
                        to=old.Creditor;
                    }
                    break;
                }
                case Act.GrantGrace:case Act.DenyGrace:{
                    var l=s.Loans.Find(x=>x.Id==id);
                    bool grant=o.Action==Act.GrantGrace;
                    if(!ok || l==null || l.Creditor!=local || l.Debtor!=o.Other || !l.GraceUsed || l.GraceRequest>=0 ||
                       !l.Outstanding || (grant?l.Delay!=2 || l.Next!=o.Turn+3:l.Delay!=0))return plain;
                    return new DecisionResult(o,ok,null,null,grant?"Report sans intérêt supplémentaire • reprise T"+l.Next:"Délai refusé");
                }
                case Act.SignPact:case Act.DenyPact:{
                    if(!ok)return plain;
                    var t=s.Pacts.Find(x=>x.Id==id);
                    if(!voting || t==null || t.Proposer==local)return plain;
                    if(!t.Voting && t.Reason=="Adhésion refusée")return new DecisionResult(o,ok,null,null,t.Reason);
                    if(o.Action==Act.DenyPact)return plain;
                    if(t.Voting && t.Voters.Contains(local) && t.Yes.Contains(local))
                        return new DecisionResult(o,ok,null,null,"Réponse attendue.");
                    if(t.Contains(local) && !t.Voting && t.Members.Any(i=>t.Joined[i]==o.Turn) &&
                        t.Reason=="Garantie active • "+t.Members.Length+" signataires")
                        return new DecisionResult(o,ok,null,null,t.Reason);
                    return plain;
                }
                case Act.Intervene:case Act.ApproveProxy:{
                    var a=s.Calls.Find(x=>x.Id==id);
                    if(a==null || (o.Action==Act.Intervene?a.Helper:a.Client)!=local)return plain;
                    if(a.Run!=null){
                        if(!ok || local!=a.Client || o.Other!=a.Helper)
                            return new DecisionResult(o,ok,null,null,a.Reason);
                        return SupportReceipt(o,s,start,a,local);
                    }
                    if(ok && a.State==CallState.Posted)return new DecisionResult(o,ok,null,null,a.Reason);
                    if(a.Spent<=0 || a.Spent!=a.Amount || o.Action==Act.Intervene &&
                        (a.Spent!=o.Amount || a.Mode!=(Effort)o.Rate))return plain;
                    reference="support-"+id;from=a.Helper;to=a.Mode==Effort.Funds?a.Client:s.Count+1;amount=a.Spent;
                    refund=a.Refunded;
                    if(a.State==CallState.Blocked || a.State==CallState.Uncertain)report=a.Reason;
                    break;
                }
                default:return plain;
            }
            Receipt payment=null,reversal=null;
            for(int i=start;i<s.Cash.Entries.Count;i++){
                var r=s.Cash.Entries[i];
                if(r==null || r.Turn!=o.Turn)continue;
                if(r.Id==reference){
                    if(payment!=null || r.From!=from || r.To!=to || r.Amount!=amount || !r.Valid(s.Count+2,o.Turn))return plain;
                    payment=r;
                }else if(refund && r.Id=="return-"+id){
                    if(payment==null || reversal!=null || r.From!=to || r.To!=from || r.Amount!=amount || !r.Valid(s.Count+2,o.Turn))return plain;
                    reversal=r;
                }
            }
            // A refusal or a pending quote must never be accompanied by a transfer.
            if(unpaid!=null)return payment==null?new DecisionResult(o,ok,null,null,unpaid):plain;
            if(payment==null)return plain;
            if(refund && reversal==null)report=null;
            return new DecisionResult(o,ok,payment.Local(local),reversal?.Local(local),report);
        }
    }
    sealed class AnswerSlip {
        internal const int Closed=-1,Pending=0,Recorded=1,Refused=2;
        internal bool MemeSiege127(Panel p)=>p!=null && p.Generation==order.Generation &&
            p.Who==order.Who && p.Turn>=order.Turn;
        readonly Order order;
        internal readonly int Other;
        internal readonly bool Credit;
        internal readonly int Picture107;
        AnswerSlip(Panel p,DispatchItem item,Order command){
            // Capture the illustration before a refusal or a new turn removes the item.
            Picture107=item.Tab==10?(item.IsProject || item.IsAirport?3:ContractPicture105.Mine(p.Leases[item.Index])):
                item.Tab==6?ContractPicture105.Credit(p.Loans[item.Index],p.Institution):
                item.Tab==1?15:item.Tab==7?6:item.Tab==8?(item.Mode==0?16:4):
                item.Tab==9?(item.Mode==3?9:17):8;
            order=command;Other=item.Other;Credit=item.Tab==6;
        }
        static bool Answers(DispatchItem item,Act action){
            switch(item.Tab){
                case 1:return action==Act.Accept || action==Act.Decline || action==Act.Counter;
                case 6:return action==Act.AcceptLoan || action==Act.DeclineLoan || action==Act.ReviseLoan ||
                    action==Act.GrantGrace || action==Act.DenyGrace;
                case 7:return action==Act.AcceptFund || action==Act.DeclineFund || action==Act.SupportFund || action==Act.OpposeFund;
                case 8:return item.Mode==0?action==Act.SignPact || action==Act.DenyPact:
                    action==Act.Intervene || action==Act.Support || action==Act.ApproveProxy || action==Act.DenyProxy;
                case 9:return item.Mode==3?action==Act.Ballot:item.Mode==1 && (action==Act.JoinBoycott || action==Act.DeclineBoycott);
                case 10:
                    if(item.IsEscale122 || item.IsProjet29)return false; if(item.IsProject)return action==Act.AcceptAirport || action==Act.RefuseAirport || action==Act.CounterAirport;
                    if(item.IsAirport)return action==Act.SignPort || action==Act.RefusePort;
                    return action==Act.AcceptMine || action==Act.DeclineMine || action==Act.CounterMine;
                default:return false;
            }
        }
        internal static AnswerSlip For(Panel p,int tab,Order cmd){
            if(cmd==null || cmd.Id<1 || p==null || p.Revision<0 || p.Revision!=cmd.Revision ||
                p.Generation!=cmd.Generation || p.Turn!=cmd.Turn || p.Who!=cmd.Who)return null;
            var item=Dispatches.For(p).FirstOrDefault(d=>d.Tab==tab && d.Id==cmd.Id && Answers(d,cmd.Action));
            if(item==null || (tab==1 || tab==6 || tab==10) && item.Other!=cmd.Other)return null;
            return new AnswerSlip(p,item,cmd);
        }
        internal static string Headline(int state){
            if(state!=Recorded)return state==Pending?L.F("A045"):Aides128.Rejet;
            string label=L.F("A046");
            int cut=label.IndexOf('•');
            return cut>0?label.Substring(0,cut).TrimEnd():label;
        }
        internal int State(Panel p,DecisionResult result){
            if(p==null || p.Generation!=order.Generation || p.Who!=order.Who || p.Turn!=order.Turn ||
               p.Revision<order.Revision || Other!=p.Institution && !p.Links.Any(x=>x.Empire==Other))return Closed;
            if(result==null || !ReferenceEquals(result.Command,order) || p.Revision==order.Revision)return Pending;
            return result.Accepted?Recorded:Refused;
        }
        bool Ready(Panel p,DecisionResult result){
            int state=State(p,result);
            return state==Recorded || state==Refused;
        }
        internal Pact Ratification(Panel p,DecisionResult result){
            if(order.Action!=Act.SignPact || State(p,result)!=Recorded || result.Report==null)return null;
            if(result.Report=="Adhésion refusée")return null;
            var t=p.Treaties.FirstOrDefault(q=>q.Id==order.Id && q.Proposer==Other);
            if(t==null || !(t.Voting?t.Yes.Contains(p.Who):t.Contains(p.Who)))return null;
            var seats=t.Voting?t.Voters:t.Members;
            return seats.Length>=3 && seats.All(i=>i==p.Who || p.Links.Any(l=>l.Empire==i))?t:null;
        }
        internal Receipt Payment(Panel p,DecisionResult result){
            if(!Ready(p,result))return null;
            var r=result.Paid;
            if(r==null || r.Turn!=order.Turn || r.Amount<=0 || r.From!=p.Who && r.To!=p.Who)return null;
            if((long?)Brief.After(p,r)-Brief.Before(p,r)!=Brief.Movement(p,r)*1000L)return null;
            return r;
        }
        internal Receipt Refund(Panel p,DecisionResult result){
            var paid=Payment(p,result);
            if(paid==null)return null;
            var r=result.Returned;
            return r!=null && r.Turn==paid.Turn && r.From==paid.To && r.To==paid.From && r.Amount==paid.Amount &&
                (long?)Brief.After(p,r)-Brief.Before(p,r)==Brief.Movement(p,r)*1000L?r:null;
        }
        internal string Detail(Panel p,DecisionResult result)=>Ready(p,result)?result.Report:null;
    }
}
