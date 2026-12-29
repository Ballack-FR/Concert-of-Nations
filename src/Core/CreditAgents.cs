using System;
using System.Linq;
namespace Concert {
    sealed partial class Council {
        internal int LendingBudget(int i){
            var me=W.Countries[i];
            long stock=(long)W.Bank.Raw(i)/1000-Service(i)-Math.Max(30,me.Net)-Committed(i)-Promised(i);
            if(Gov(i).Crisis || Gov(i).Interim || Raising(i) || MarketDebt(i) || stock<1)return 0;
            return (int)Math.Min(1000000,stock*(25+Risk(i)/4)/100);
        }
        bool CreditSignal(int lender,int debtor){
            if(AlreadyHelping(lender,debtor))return false;
            if(Gov(debtor).Crisis || S.Aids.Any(a=>a.By==debtor && a.From==lender && a.To==debtor &&
                a.Opened>=W.Turn-Duration(5) && (a.Status==Phase.Refused || a.Status==Phase.Expired)))return true;
            for(int j=0;j<W.Count;j++){
                if(!W.Met(lender,j) || !ConfirmedWar(debtor,j) || W.Fronts[debtor,j].First!=j ||
                   W.Friends(lender,j) || Shield(lender)?.Contains(j)==true)continue;
                return true;
            }
            return false;
        }
        int Shortfall(Loan loan){
            if(loan.Replaces>0)return 0;
            int i=loan.Debtor;
            long target=Math.Min(500,Math.Max(10L,W.Countries[i].Net-W.Bank.Raw(i)/1000L));
            return (int)Math.Max(0,target-loan.Amount);
        }
        Loan SeekCredit(int debtor,int creditor,Loan old=null){
            var me=W.Countries[debtor];
            if(me.Human || me.Revolution || Gov(debtor).Interim)return null;
            int amount=old==null?Math.Min(500,me.Net*2):old.Payoff();
            int first=old==null?6:Math.Min(40,old.Length+3);
            // An uneven final instalment can make a short loan unserviceable.
            // Keep the principal intact and test longer terms, never invent a
            // cheaper partial buyout that leaves the previous creditor unpaid.
            for(int turns=first;turns<=Math.Min(amount,old==null?12:40);turns++){
                var draft=new Loan{Debtor=debtor,Creditor=creditor,Amount=amount,Length=turns,Replaces=old?.Id??0};
                RateDriver limit;
                int cap=MaxRate(draft,out limit);
                if(cap<0)continue;
                int opening=old==null?OpeningRate(debtor,creditor,turns):Math.Max(0,old.Percent-1);
                var proposal=Quote(debtor,creditor,debtor,amount,Math.Min(opening,cap),turns,draft.Replaces);
                if(proposal!=null)proposal.Driver=cap<opening?limit:me.Wars>0?RateDriver.Risk:RateDriver.Burden;
                return proposal;
            }
            return null;
        }
        bool BorrowerStillWilling(Loan l){
            if(l.Savings && !SavesMoney(S.Loans.Find(x=>x.Id==l.Replaces),l))return false;
            if(l.Driver==RateDriver.None || l.Initiator!=l.Debtor)return true;
            if(l.Previous!=0 && l.Replaces==0 && RefusCredit31(l)!=null)return false;
            RateDriver limit;
            var me=W.Countries[l.Debtor];
            return !me.Human && !me.Revolution && !Gov(l.Debtor).Interim && !Facing(l.Debtor,l.Creditor) &&
                l.Percent<=MaxRate(l,out limit);
        }
        // Une nouvelle initiative privée respecte les engagements du siège
        // et sa pause générale, indépendamment du partenaire envisagé.
        bool CreditOccupe139c(int i)=>
            S.Loans.Any(l=>l.Debtor==i && (l.Outstanding || l.Status==Phase.Waiting) ||
                l.Initiator==i && l.Opened>W.Turn-Duration(8)) || Promised(i)>0 ||
            S.Rescues.Any(x=>x.Borrower==i && (x.Reserved>0 || x.Stage==Decision.Revision));
        // Quote permet une seule contre-offre et inverse alors l’auteur.
        // Distinguer une demande directe du débiteur, un rachat et une offre spontanée.
        static bool RefusDirect139c(Loan q,int i)=>
            q.Debtor==i && q.Program==0 && q.Replaces==0 && q.Issue==0 &&
            (q.Previous==0?q.Initiator==i:q.Initiator==q.Creditor) &&
            (q.Status==Phase.Refused || q.Status==Phase.Expired);
        int DelaiFinancement139c()=>Math.Max(6,Duration(8));
        bool PauseFinancement139c(int i){
            int depuis=W.Turn-DelaiFinancement139c();
            return S.Loans.Any(q=>q.Opened>depuis && RefusDirect139c(q,i)) ||
                S.Rescues.Any(x=>x.Borrower==i && x.Opened>depuis && x.Stage==Decision.Denied);
        }
        bool PreteurPossible139c(int i,int j,int attente=0)=>
            j!=i && W.AtPeace(i,j) && !Facing(i,j) && Sanction(j,i)==0 &&
            (W.Friends(i,j) || Priority(i,j)>=10) &&
            !S.Loans.Any(q=>q.Creditor==j && RefusDirect139c(q,i) &&
                W.Turn-q.Opened<Math.Max(attente,Math.Max(6,Duration(12))));
        void CreditIdeas(){
            for(int i=0;i<W.Count;i++){
                var me=W.Countries[i];
                if(!W.Active(i) || me.Human || Gov(i).Interim || Raising(i))continue;
                var my=S.Loans.Where(l=>l.Outstanding && l.Debtor==i).ToArray();
                var strained=my.FirstOrDefault(l=>l.Program==0 && (l.Misses>0 || W.Bank.Raw(i)<l.Instalment()*1000L && Gov(i).Crisis));
                if(strained!=null){
                    // ClearCredit already applied the recovery budget. Receipts
                    // from this turn can settle the balance on the next one.
                    if(strained.Status==Phase.Missed && W.Bank.Raw(i)>=strained.Payoff()*1000L)continue;
                    if(!strained.GraceUsed && strained.GraceRequest<0){AskGrace(i,strained.Id);continue;}
                    if(Rules109.Enabled(Modules109.Credit) && strained.GraceUsed && strained.Replaces==0 && !S.Loans.Any(p=>p.Replaces==strained.Id && p.Opened>W.Turn-4)){
                        foreach(int j in Enumerable.Range(0,W.Count).Where(x=>x!=strained.Creditor && W.AtPeace(i,x) && !Facing(i,x)).OrderByDescending(x=>Priority(i,x))){
                            if(SeekCredit(i,j,strained)!=null)break;
                        }
                    }
                    continue;
                }
                if(!Rules109.Enabled(Modules109.Credit))continue;
                if(my.Length==1)SeekSavings(i,my[0]);
                if(CreditOccupe139c(i))continue;
                bool need=me.Net>=8 && W.Bank.Raw(i)<me.Net*900L;
                if(need){
                    if(PauseFinancement139c(i))continue;
                    if(HasExchange && me.Wars==0 && !Gov(i).Crisis &&
                       (S.Tight==null || S.Tight[i]<2 || RecurringShortfall(i) || me.Deficit>0))continue;
                    var options=Enumerable.Range(0,W.Count).Where(j=>PreteurPossible139c(i,j))
                        .OrderByDescending(j=>Priority(i,j)).ThenBy(j=>(j+W.Turn)%W.Count).ToArray();
                    foreach(int j in options)if(SeekCredit(i,j)!=null)break;
                }else if(Gov(i).Policy==Doctrine.Hegemony || Gov(i).Policy==Doctrine.Trade){
                    int limit=LendingBudget(i);if(limit<30)continue;
                    foreach(int j in Enumerable.Range(0,W.Count).Where(x=>W.AtPeace(i,x) && !Facing(i,x) && W.Friends(i,x)).OrderByDescending(x=>Priority(i,x)))
                    {
                        if(!CreditSignal(i,j) || S.Loans.Any(q=>q.Creditor==i && q.Debtor==j &&
                            (q.Outstanding || q.Opened>W.Turn-Math.Max(8,Duration(16)))))continue;
                        int amount=Math.Min(180,limit);
                        RateDriver reason;int rate=MinimumRate(i,j,amount,8,limit,out reason);
                        if(rate>12)continue;
                        var offer=Quote(i,i,j,amount,rate,8);
                        if(offer!=null){offer.Driver=reason;break;}
                    }
                }
            }
        }
        void CreditResponses(){
            foreach(var l in S.Loans.Where(l=>l.Outstanding && l.GraceRequest>=0 && l.Program==0).ToArray()){
                if(!W.Countries[l.Creditor].Human)
                    Grace(l.Creditor,l.Id,W.Friends(l.Debtor,l.Creditor) || Pressure(l.Creditor,l.Debtor)>15 || W.Countries[l.Creditor].Has(2) || Risk(l.Creditor)<50);
            }
            if(!Rules109.Enabled(Modules109.Credit))return;
            // First price all applications received by automated creditors. Assess
            // offers together before drawing the same working capital from two lenders.
            foreach(var l in S.Loans.Where(l=>l.Status==Phase.Waiting && l.Respondent==l.Creditor)
                .OrderByDescending(l=>l.Percent).ThenBy(l=>l.Id).ToArray()){
                int i=l.Creditor;
                if(!W.Active(i) || W.Countries[i].Human || l.Status!=Phase.Waiting)continue;
                int cap=LendingBudget(i);
                RateDriver driver;
                int ask=MinimumRate(i,l.Debtor,l.Amount,l.Length,cap,out driver);
                if(ask<=12 && cap>=l.Length && (l.Amount>cap || l.Percent<ask) && l.Previous==0 &&
                    (l.Replaces==0 || cap>=l.Amount)){
                    var alt=Quote(i,i,l.Debtor,Math.Min(l.Amount,cap),Math.Max(ask,l.Percent),l.Length,l.Replaces,l.Id);
                    if(alt!=null){alt.Driver=l.Amount>cap?RateDriver.Liquidity:driver;continue;}
                }
                if(ask<=l.Percent && l.Amount<=cap)AcceptCredit(i,l.Id,true);
                else CreditState(l,Phase.Refused,ask<=12 && l.Amount<=cap?"Taux refusé":"Conditions de prêt refusées");
            }
            var offers=S.Loans.Where(l=>l.Status==Phase.Waiting && l.Respondent==l.Debtor &&
                W.Active(l.Debtor) && !W.Countries[l.Debtor].Human)
                .OrderBy(l=>l.Replaces==0?1:0).ThenBy(l=>Shortfall(l))
                .ThenBy(l=>10000L*(l.Projected()-l.Amount)/l.Amount).ThenBy(l=>l.Percent)
                .ThenBy(l=>(l.Creditor+W.Turn)%W.Count).ThenBy(l=>l.Id).ToArray();
            foreach(var l in offers){
                if(l.Status!=Phase.Waiting)continue;
                RepondreCredit31(l,offers);
            }
        }
    }
}
