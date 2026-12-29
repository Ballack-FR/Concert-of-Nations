using System;
using System.Linq;
namespace Concert {
    // One observation per living AI and only the most recent decision round.
    // No seat identifiers, quotes, balances, or entries in the player's inbox.
    sealed class FundSurvey {
        public int Turn,NonMember,Busy,Restricted,NoQuorum,NoNeed,NoCapacity,Requested;
        public override string ToString()=>
            "T"+Turn+" horsFonds="+NonMember+" engagement="+Busy+" restriction="+Restricted+
            " electoratInsuffisant="+NoQuorum+" besoinInsuffisant="+NoNeed+
            " creditIndisponible="+NoCapacity+" demandes="+Requested;
    }
    sealed partial class Records {
        [Newtonsoft.Json.JsonIgnore] internal FundSurvey FundSurvey116;
    }
    sealed partial class Council {
        // A small first share may buy access before a shortage. Keep cash for
        // commitments and never rely on a favourable vote to pay today's bills.
        bool StarterShare117(int i){
            var me=W.Countries[i];
            if(me.Net<=0 || Gov(i).Interim || Raising(i) || MarketDebt(i) || FundSanctionLevel(i)>0 ||
               S.Loans.Any(l=>l.Debtor==i && (l.Outstanding || l.Status==Phase.Waiting)) ||
               CreditRating(i)<35 || S.Shares.Any(x=>x.Member==i && W.Turn-x.Closed<Duration(12)))return false;
            int voters=Electors(i).Length;
            if(voters<2 && !PairEligible117(i,voters))return false;
            long spare=W.Bank.Raw(i)/1000L-Service(i)-Committed(i)-Promised(i);
            return spare>=FundRule16.MinShare+Math.Max(20,me.Net/3);
        }
        bool Secours139c(int i,int cash){
            // Le premier secours reste possible après un refus privé. Après un
            // rejet collectif, respecter aussi la pause du prêt de relais.
            int delai=DelaiFinancement139c(),dernier=-1;
            foreach(var x in S.Rescues)
                if(x.Borrower==i && x.Stage==Decision.Denied)dernier=Math.Max(dernier,x.Opened);
            if(dernier<0)return true;
            if(W.Turn-dernier<delai)return false;
            if(W.Turn-dernier>delai){
                // Rattacher les prêts ouverts pendant la période qui suit la
                // reprise, même si le prêteur ou le Fonds a manqué un tour.
                // Une contre-offre conserve cette origine et décale sa propre pause.
                int reprise=dernier+delai;
                bool Relais(int ouverture)=>ouverture>=reprise && ouverture-reprise<delai;
                return !S.Loans.Any(q=>q.Opened>W.Turn-delai && RefusDirect139c(q,i) &&
                    (q.Previous==0?Relais(q.Opened):S.Loans.Any(p=>p.Id==q.Previous && Relais(p.Opened))));
            }
            // À la reprise, laisser une chance au crédit direct pendant ce tour.
            int net=W.Countries[i].Net;
            if(!Rules109.Enabled(Modules109.Credit) || net<8 || cash>=net*900L ||
                CreditOccupe139c(i) || MarketDebt(i))return true;
            return !Enumerable.Range(0,W.Count).Any(j=>PreteurPossible139c(i,j) &&
                LegalCredit(j,i,Math.Min(500,net*2),0,6,0));
        }
        bool PreferFund117(int i,int service,int cash,int need,out bool insufficient){
            insufficient=false;
            var me=W.Countries[i];
            if(need<FundRule16.Minimum(false))return false;
            if(Gov(i).Crisis)return Secours139c(i,cash);
            if(HasExchange && me.Deficit==0 && me.Net>0 && me.Wars==0 && cash>=service*1000L)return false;
            if(cash<=Math.Max(20,me.Net/2)*1000L)return Secours139c(i,cash);
            // Une crise ou une trésorerie critique garde l’accès au Fonds.
            // En régime ordinaire, éviter les demandes alternées et le cumul des échéances.
            if(PauseFinancement139c(i) || S.Loans.Any(q=>q.Debtor==i && q.Program==0 && q.Outstanding))return false;
            if(me.Net<8 || cash>=me.Net*900L)return false;
            // In the same liquidity band as a bilateral request, compare a
            // plausible opening rate with the Fund's 1% and the amount needed.
            if(!Rules109.Enabled(Modules109.Credit))return true;
            int limit=FundLimit(i,false,out _);
            if(limit<need){insufficient=true;return false;}
            // Une négociation en attente a déjà suspendu la demande au Fonds.
            // Ne comparer le taux privé que si une nouvelle demande peut partir.
            if(CreditOccupe139c(i))return true;
            // Si les deux délais expirent ensemble, le même prêteur qui vient
            // de refuser ne prime pas sur un scrutin recevable ce seul tour.
            int attente=DelaiFinancement139c()+1;
            for(int j=0;j<W.Count;j++)
                if(PreteurPossible139c(i,j,attente) && OpeningRate(i,j,6)<1 &&
                    LegalCredit(j,i,Math.Min(500,me.Net*2),0,6,0))return false;
            return true;
        }
        void FundIdeas(){
            for(int i=0;i<W.Count;i++){
                var me=W.Countries[i];
                if(me.Human || !me.Alive || me.Era<5 || Gov(i).Interim)continue;
                if(me.Net<=0)continue;
                var q=Member(i);
                bool starter=q==null && StarterShare117(i);
                if(Gov(i).Policy==Doctrine.Independence && !me.Has(2) && !starter)continue;
                if(q==null){
                    if(S.Shares.Any(x=>x.Member==i && W.Turn-x.Closed<Duration(12)))continue;
                }else if(q.Leave>=0 || W.Turn-q.LastPayment<Duration(12) || me.Deficit>0 ||
                    S.Loans.Any(l=>l.Debtor==i && (l.Outstanding || l.Status==Phase.Waiting)) ||
                    S.Rescues.Any(x=>x.Borrower==i && (x.Reserved>0 || x.Stage==Decision.Revision)))continue;
                if(Reprise139i(i)){Subscribe(i,0);continue;}
                int budget=ShareBudget118(i);
                int capital=Capital();
                int room=Math.Min(FundRule16.ShareRoom(capital,q?.Amount??0),
                    FundRule16.Capacity(capital,S.Reserve,FundBalance()));
                if(room<FundRule16.MinShare)continue;
                int amount=FundContribution(i,q?.Amount??0,Math.Min(room,budget));
                if(budget<20 || amount<FundRule16.MinShare){
                    // A small first share can unlock relief for a pre-existing
                    // shortfall. Never cross the threshold just to qualify.
                    if(!starter || budget<FundRule16.MinShare && UrgentNeed118(i)<FundRule16.Minimum(false))continue;
                    amount=FundRule16.MinShare;
                }
                Subscribe(i,amount);
            }
            var survey=new FundSurvey{Turn=W.Turn};
            for(int i=0;i<W.Count;i++){
                var me=W.Countries[i];
                if(me.Human || !me.Alive)continue;
                if(!Participates(i)){survey.NonMember++;continue;}
                if(Raising(i)){survey.Busy++;continue;}
                // Recovery is handled once in ClearCredit, including former members.
                if(S.Loans.Any(l=>l.Program>0 && l.Debtor==i && l.Status==Phase.Missed) ||
                   Gov(i).Interim){survey.Restricted++;continue;}
                if((Gov(i).Policy==Doctrine.Independence || me.Has(64)) &&
                   S.Loans.Any(l=>l.Program>0 && (l.Status==Phase.Missed || l.Loss>0) && l.Last>=Member(i).Entered) &&
                   !S.Loans.Any(l=>l.Program>0 && l.Outstanding && l.Debtor==i)){Depart(i);survey.Restricted++;continue;}
                if(S.Rescues.Any(x=>x.Borrower==i && (x.Opened>W.Turn-Duration(8) || x.Reserved>0 || x.Stage==Decision.Revision)) ||
                   S.Loans.Any(l=>l.Debtor==i && (l.Status==Phase.Waiting ||
                       l.Program>0 && l.Outstanding))){survey.Busy++;continue;}
                if(me.Era<5 || FundSanctionLevel(i)>0){survey.Restricted++;continue;}
                int voters=Electors(i).Length;
                if(voters<2 && !PairEligible117(i,voters)){survey.NoQuorum++;continue;}
                int service=Service(i),cash=W.Bank.Raw(i),need=UrgentNeed118(i);
                if(!PreferFund117(i,service,cash,need,out bool insufficient)){
                    if(insufficient)survey.NoCapacity++;else survey.NoNeed++;
                    continue;
                }
                bool term=me.Era>=6 && (me.Deficit>0 || Gov(i).Crisis || me.Net<0);
                string why;int cap=FundLimit(i,term,out why);
                if(term && cap==0){term=false;cap=FundLimit(i,false,out why);}
                int request=Conseil135(i,term,cap);
                if(request>0 && Help(i,request,term)!=null)survey.Requested++;
                else survey.NoCapacity++;
            }
            S.FundSurvey116=survey;
        }
        void FundResponses(){
            foreach(var p in S.Rescues.Where(x=>x.Stage==Decision.Revision && !W.Countries[x.Borrower].Human))
                ReviewOffer(p.Borrower,p.Id,p.Granted*3>=p.Requested || Gov(p.Borrower).Crisis);
            foreach(var p in S.Rescues.Where(x=>x.Stage==Decision.Ballot)){
                // The voter sees the same loss history as a human. During the
                // first window after readmission, raise caution once, never per tranche.
                int caution=FundLossHistory(p.Borrower,out int last)>0 && W.Turn-last<2*Duration(15)?5:0;
                foreach(var s in p.Seats.Where(x=>x.Vote==0)){
                    int i=s.Empire,j=p.Borrower;
                    if(!Participates(i) || W.Countries[i].Human || Gov(i).Interim)continue;
                    int exposure=(int)(25L*p.Granted/(1L+Capital())+15L*s.Quota/(1L+Capital()));
                    int cutoff=68+caution+exposure-Risk(i)/4-Priority(i,j)/2-(Gov(i).Policy==Doctrine.Solidarity?10:0);
                    Ballot(i,p.Id,W.AtPeace(i,j) && p.Score>=cutoff);
                }
            }
        }
    }
}
