using System;
using System.Linq;
namespace Concert {
    sealed partial class Records {
        // Dernier refus local de ce tour, jamais sauvegardé. Aucun graphe de dettes dans la vue.
        [Newtonsoft.Json.JsonIgnore] internal Order RefusPret139;
    }
    sealed partial class Panel {
        public Loan[] Loans=new Loan[0];
        public int Rating,Service;
        internal readonly System.Collections.Generic.Dictionary<int,int> Recovery103=new System.Collections.Generic.Dictionary<int,int>();
        internal string RecoveryLine103(Loan a)=>L.F("Recovery103",a.Payoff().ToString("N0",L.Culture),
            Recovery103.TryGetValue(a.Id,out int n)?n:0);
    }
    sealed partial class Order {public int Rate=0,Third=-1;}
    sealed partial class Council {
        void ShowCredit(Panel p){
            p.Rating=DetailNote128(p.Who,p);
            // The risk estimate in Service() also includes frozen debts. The desk
            // only announces what ClearCredit can actually call next turn.
            p.Service=(int)Math.Min(int.MaxValue,S.Loans.Where(l=>l.Debtor==p.Who &&
                l.Status==Phase.Current && !l.Standstill && l.Next<=W.Turn+1 && W.Active(l.Debtor) &&
                (l.Program!=0 || W.Active(l.Creditor) && W.AtPeace(l.Debtor,l.Creditor))).Sum(l=>(long)l.Instalment()));
            p.Loans=S.Loans.Where(l=>(l.Creditor==p.Who || l.Debtor==p.Who) &&
                    (l.Status!=Phase.Waiting || W.Active(l.Debtor) && W.Active(l.Creditor)))
                .OrderByDescending(l=>l.Status==Phase.Waiting || l.WantsGrace)
                .ThenByDescending(l=>l.Outstanding).ThenByDescending(l=>l.Id).Select(l=>l.Copy()).ToArray();
            // Ne pas annoncer par avance les engagements privés d'un tiers.
            var refus=S.RefusPret139;
            if(refus!=null && refus.Who==p.Who && refus.Turn==p.Turn && refus.Generation==p.Generation &&
               W.AtPeace(p.Who,refus.Other)){
                bool donne=refus.Action==Act.Lend;
                if(Revolving(donne?p.Who:refus.Other,donne?refus.Other:p.Who,0)){
                    if(donne)p.PretBloque139=refus.Other;
                    else p.EmpruntBloque139=refus.Other;
                }
            }
            foreach(var l in p.Loans){
                if(!l.Outstanding && l.Status!=Phase.Waiting)continue;
                l.Interrompu139=l.Program==0 && !W.AtPeace(l.Debtor,l.Creditor);
                if(l.Status!=Phase.Waiting || l.Respondent!=p.Who)continue;
                l.Caduc139=!LegalCredit(l.Creditor,l.Debtor,l.Amount,l.Percent,l.Length,l.Replaces,l.Id);
                // L'intention du débiteur et ses comptes restent privés jusqu'à la décision finale.
                l.AccordBloque139=l.Caduc139 || l.Debtor==p.Who && !FitsAlongsideFund(l);
            }
            foreach(var l in p.Loans)if(l.Status==Phase.Missed)p.Recovery103[l.Id]=RecoveryLeft(l);
            // The archive shown in Registres is capped. Build the timeline before that cut.
            if(!p.Loans.Any(a=>a.Outstanding))return;
            var dues=S.Cash.Entries.Where(r=>r.From==p.Who || r.To==p.Who).ToLookup(r=>r.Id);
            foreach(var a in p.Loans.Where(a=>a.Outstanding && !Concert.Terms.Interrupted(p,a)))
                a.Curve=CreditCurve.Build(a,p.Turn,dues["due-"+a.Id]);
        }
        internal bool Recall(int who,int id){
            var l=S.Loans.Find(x=>x.Id==id);
            if(l==null || W.Turn!=S.Turn || !W.Active(who) || l.Initiator!=who || l.Status!=Phase.Waiting || W.Turn>=l.Opened+3)return false;
            CreditState(l,Phase.Ended,"Offre retirée");return true;
        }
        bool CreditAction(Order o){
            if(o.Action==Act.Lend || o.Action==Act.Borrow){
                bool give=o.Action==Act.Lend;
                if(o.Id!=0)return false;
                int preteur=give?o.Who:o.Other,emprunteur=give?o.Other:o.Who;
                if(Quote(o.Who,preteur,emprunteur,o.Amount,o.Rate,o.Periods)!=null)return true;
                if(Revolving(preteur,emprunteur,0))
                    S.RefusPret139=new Order{Who=o.Who,Other=o.Other,Generation=o.Generation,Turn=o.Turn,Action=o.Action};
                return false;
            }
            var l=S.Loans.Find(x=>x.Id==o.Id);
            if(l==null || !((l.Creditor==o.Who && l.Debtor==o.Other) || (l.Debtor==o.Who && l.Creditor==o.Other)))return false;
            switch(o.Action){
                case Act.AcceptLoan:case Act.DeclineLoan:return AcceptCredit(o.Who,o.Id,o.Action==Act.AcceptLoan);
                case Act.ReviseLoan:return Quote(o.Who,l.Creditor,l.Debtor,o.Amount,o.Rate,o.Periods,l.Replaces,l.Id)!=null;
                case Act.RecallLoan:return Recall(o.Who,o.Id);
                case Act.RequestGrace:return AskGrace(o.Who,o.Id);
                case Act.GrantGrace:case Act.DenyGrace:return Grace(o.Who,o.Id,o.Action==Act.GrantGrace);
                case Act.Buyout:return l.Debtor==o.Who && o.Amount==l.Payoff() && Quote(o.Who,o.Third,o.Who,o.Amount,o.Rate,o.Periods,l.Id)!=null;
                case Act.FreezeLoan:return Moratorium(o.Who,o.Id);
                case Act.CureLoan:return Cure(o.Who,o.Id);
                default:return false;
            }
        }
    }
}
