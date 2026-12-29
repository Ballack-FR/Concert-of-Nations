using System;
using System.Linq;
namespace Concert {
    // The global totals are public. Only a member's own seat can authorize actions.
    sealed class Docket {
        internal int TourPersonnel132=-1,TourCloture132=-1;
        public readonly int No30,Close,Id,Borrower,Requested,Granted,Drawn,Score,Power,Yes,Voted,Quorum,Eligible,Target;
        public readonly bool LongTerm;
        public readonly Decision Stage;
        internal bool RevisionBloquee139;
        internal int Perte139i;
        internal string Conclusion139i=>Perte139i>0?L.F("Loss103",Perte139i.ToString("N0",L.Culture)):L.Report(Reason);
        public readonly string Reason;
        public readonly Seat[] Seats;
        internal readonly long PriorLoss104;
        internal readonly int LastLoss104;
        internal readonly Sceau126[] Known126;
        public Docket(Rescue p,int who,long priorLoss=0,int lastLoss=-1,Func<int,bool> known=null){
            Known126=Sceau126.Visible(p,who,known);
            PriorLoss104=priorLoss;LastLoss104=lastLoss;
            Close=p.Close;Id=p.Id;Borrower=p.Borrower;Requested=p.Requested;Granted=p.Granted;Drawn=p.Drawn;
            Target=p.Target;Score=p.Score;Power=p.Power;Yes=p.Yes; int capital=p.Seats.Where(x=>!x.Suspended).Sum(x=>x.Quota); int n=p.Eligible; No30=p.Seats.Where(x=>!x.Suspended && x.Vote<0).Sum(x=>capital+x.Quota*n);Voted=p.Voted;Quorum=p.Quorum;Eligible=p.Eligible;
            LongTerm=p.LongTerm;Stage=p.Stage;
            // Keep the borrower's updated debt service out of the public ballot, including old dossiers.
            Reason=who!=Borrower && p.Reason.StartsWith("Plafond révisé",StringComparison.Ordinal)
                ?"Plafond révisé":p.Reason;
            // Ancien dossier à deux membres déjà arrêté. Ne pas réécrire la sauvegarde.
            if(p.Pair117 && Stage==Decision.Stopped && Eligible==0 && Reason=="Deux autres membres connus sont requis")
                Reason=Finances136.MotifDuo;
            Seats=p.Seats.Where(s=>s.Empire==who).Select(s=>s.Copy()).ToArray();
        }
    }
    sealed partial class Panel {
        public int Institution=-1,Era,Reserve,Free,FundLoans,Quota,Members,UrgentLimit,ProgramLimit,Capital;
        public bool Leaving,CanVote;
        internal bool Vote139(Docket d)=>!FundUnavailable && Sanction103<3 && Quota>0 &&
            FundReading.Of(d).CanVote(d,Turn,Leaving) && d.Seats[0].Empire==Who;
        internal bool FundUnavailable,FundWait,FundPaid,Pair117;
        internal int Programme135,HorizonUrgent135,HorizonProgramme135;
        internal int UrgentPercent118,UrgentCapital118,UrgentNeed118,UrgentAbility118;
        internal long FundThreshold;
        internal int Sanction103,FundFrozen103,ExitValue103;
        internal long FundLoss103,Interets130,Restes130;
        internal bool ReprisePossible139i,PartDotee139i;
        internal int DotationsActives139i;
        internal string Risk103=>L.F("FundRisk103",FundFrozen103.ToString("N0",L.Culture),FundLoss103.ToString("N0",L.Culture));
        internal string ExitHint103=>L.F("FundExit103",ExitValue103.ToString("N0",L.Culture));
        internal int AuraBase=-1,AuraBonus=0;
        internal int ProjectedBonus115(int amount)=>Sanction103>=3 || Leaving?0:
            amount<=0?AuraBonus:Aura102.Bonus(AuraBase,Quota-(PartDotee139i?FundRule16.MinShare:0)+amount,Capital-Exiting-DotationsActives139i+amount);
        internal string AuraPreview(int amount=0){
            if(AuraBase<0)return L.F("FundIdle101");
            int bonus=ProjectedBonus115(amount);
            return AuraBase.ToString("N0",L.Culture)+"  +  "+bonus.ToString("N0",L.Culture)+"  =  "+
                (AuraBase+bonus).ToString("N0",L.Culture);
        }
        public string UrgentAdvice,ProgramAdvice,RatingNote;
        public Docket[] Dockets=new Docket[0];
        public Seat[] MembersList=new Seat[0];
    }
    sealed partial class Order {
        // Published with lastDecision. Never persisted or supplied by the form.
        internal int FundDocket119;
    }
    sealed partial class Council {
        bool FundAction(Order o){
            if(!FundOpen109 || o.Id!=0 &&
               (o.Action==Act.JoinFund || o.Action==Act.ExitFund || o.Action==Act.AskFund))return false;
            switch(o.Action){
                case Act.JoinFund:return Subscribe(o.Who,o.Amount);
                case Act.ExitFund:return Depart(o.Who);
                case Act.AskFund:
                    o.FundDocket119=Help(o.Who,o.Amount,o.Exclusive)?.Id??0;
                    return o.FundDocket119>0;
                case Act.AcceptFund:case Act.DeclineFund:return ReviewOffer(o.Who,o.Id,o.Action==Act.AcceptFund);
                case Act.SupportFund:case Act.OpposeFund:return Ballot(o.Who,o.Id,o.Action==Act.SupportFund);
                default:return false;
            }
        }
        Docket FundDocket(Rescue p,int who){
            // Un scrutin établit le contact emprunteur-électeur, jamais entre deux électeurs.
            // Après élimination, seule la ligne diplomatique du lecteur est encore inspectée.
            bool Known(int id)=>W.Met(who,id) || !W.Active(id) &&
                (who==p.Borrower || W.Relation[who,id]>=2 && W.Relation[who,id]<=7);
            if(p.Stage!=Decision.Ballot){
                var vue=Dates132(new Docket(p,who,known:Known),p,who);
                if(!W.Active(p.Borrower) && p.Drawn>0)
                    vue.Perte139i=S.Loans.Where(l=>l.Program==p.Id && l.Debtor==p.Borrower).Sum(l=>l.Loss);
                vue.RevisionBloquee139=p.Stage==Decision.Revision && p.Borrower==who &&
                    FundLimit(who,p.LongTerm,out _,p.Id)<p.Granted;
                return vue;
            }
            long total=FundLossHistory(p.Borrower,out int last);
            return Dates132(new Docket(p,who,total,last,Known),p,who);
        }
        void ShowFund(Panel p){
            int i=p.Who;p.Institution=W.Count;p.Era=W.Countries[i].Era;
            p.Quota=Quotas(i);p.Leaving=p.Quota>0 && !Participates(i);
            p.FundUnavailable=S.Cash.Frozen || !FundOpen109;
            p.Sanction103=FundSanctionLevel(i);
            p.FundWait=FundWait(i);p.FundPaid=p.Quota>0 && FundPaid(i);
            p.FundThreshold=FundThreshold(p.Net,Service(i));
            p.UrgentCapital118=UrgentBound118(out p.UrgentPercent118);
            p.UrgentLimit=FundCapacity(i,false,out p.UrgentAdvice,0,false,p);
            p.ProgramLimit=FundLimit(i,true,out p.ProgramAdvice);
            if(!p.FundUnavailable){
                p.HorizonUrgent135=Horizon135(i,false);
                p.HorizonProgramme135=Horizon135(i,true);
                p.UrgentNeed118=Conseil135(i,false,p.UrgentLimit);
                p.Programme135=Conseil135(i,true,p.ProgramLimit);
            }
            if(p.Era<5 && p.Quota==0)return;
            p.Reserve=S.Reserve;p.Free=FreeFunds();p.FundLoans=FundBalance();p.Capital=Capital();
            // Current valuation mirrors ClearShares. Cumulative write-offs are informative only.
            foreach(var l in S.Loans)if(l.Program>0){
                if(l.Status==Phase.Missed)p.FundFrozen103+=l.Balance;
                p.FundLoss103+=l.Loss;p.Interets130+=l.InterestPaid;
            }
            p.ReprisePossible139i=Reprise139i(i);
            p.DotationsActives139i=FundRule16.MinShare*S.Shares.Count(q=>q.Dotation139i && q.Closed<0 && q.Leave<0);
            p.PartDotee139i=Member(i)?.Dotation139i==true;
            int apport=Member(i)?.Apport139i??0;
            if(p.Capital>0)p.ExitValue103=(int)Math.Min(apport,
                ((long)p.Reserve+p.FundLoans-p.FundFrozen103)*apport/p.Capital);
            p.Restes130=S.Shares.Where(q=>q.Closed>=0).Sum(q=>(long)q.Apport139i-q.Refund)
                -FundRule16.MinShare*S.Shares.Count(q=>q.Closed<0 && q.Dotation139i);
            p.Reserved=S.Rescues.Sum(r=>r.Reserved);
            p.Exiting=S.Shares.Where(q=>q.Closed<0 && q.Leave>=0 && W.Active(q.Member)).Sum(q=>q.Apport139i);
            p.Buffer=(S.Shares.Where(q=>q.Closed<0 && q.Leave<0 && W.Active(q.Member)).Sum(q=>q.Amount)+4)/5;p.Electors=Electors(i).Length;
            p.Pair117=PairEligible117(i,p.Electors);
            p.MembersList=S.Shares.Where(q=>q.Closed<0 && (q.Member==i || W.Met(q.Member,i))).Select(q=>new Seat{Empire=q.Member,Quota=q.Amount,Vote=q.Leave<0?0:-1}).ToArray();
            p.Members=S.Shares.Count(q=>q.Closed<0);
            bool seat=Participates(i);
            p.Dockets=S.Rescues.Where(x=>x.Borrower==i || x.Stage!=Decision.Revision && x.Seats.Any(s=>s.Empire==i) &&
                (p.Quota>0 && W.Met(i,x.Borrower) ||
                 !W.Active(x.Borrower) && (x.Stage==Decision.Paid || x.Stage==Decision.Stopped || x.Stage==Decision.Denied) &&
                 (x.Voted>0 || x.TourCloture132.HasValue)))
                .OrderByDescending(x=>x.Stage==Decision.Revision || x.Stage==Decision.Ballot && x.Seats.Any(s=>s.Empire==i && !s.Suspended && s.Vote==0))
                .ThenByDescending(x=>x.Reserved>0).ThenByDescending(x=>x.Id).Select(x=>FundDocket(x,i)).ToArray();
            p.CanVote=seat && p.Dockets.Any(p.Vote139);
        }
    }
}
