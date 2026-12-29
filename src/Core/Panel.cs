using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    static class InputGate {
        internal static bool Camera(bool modal,AirPick pick,bool atMap,bool overview,LeaseLocator mine){
            if(!modal || !atMap || overview)return false;
            return pick!=null?mine==null && pick.Centered && !pick.CancelRequested:
                mine!=null && mine.Centered && !mine.CancelRequested;
        }
        public static int Response(bool modal,int id,AirPick pick=null,bool atMap=false,bool overview=false,LeaseLocator mine=null){
            if(!modal)return 0;
            if(id==40)return pick==null && mine==null?2:0;
            // The camera handles MouseCovered itself when receiving the wheel.
            if(id==37)return Camera(modal,pick,atMap,overview,mine)?0:1;
            return id==16 || id==17 || id==18 || id==24 || id==32 || id==33 || id==34 || id==36?1:0;
        }
    }
    enum Act { Impose, Rescind, CancelImports, AskBoycott, JoinBoycott, DeclineBoycott, FoundPact, ExtendPact, SignPact, DenyPact, LeavePact, InviteWar, Intervene, OfferProxy, ApproveProxy, DenyProxy, JoinFund, ExitFund, AskFund, AcceptFund, DeclineFund, SupportFund, OpposeFund, Lend, Borrow, AcceptLoan, DeclineLoan, ReviseLoan, RecallLoan, RequestGrace, GrantGrace, DenyGrace, Buyout, FreezeLoan, CureLoan, ProposeMine, AcceptMine, DeclineMine, CounterMine, BuildMine, PauseMine, ResumeMine, EndMine, Orient, Offer, Request, Accept, Decline, Counter, End, FloatBond, PlaceBid, PullBid, CancelBond, ExtendMine, AcceptExtension, DenyExtension, Support, PauseSupport, ResumeSupport, StopSupport, JoinFront, RenewMine, Summon, Ballot, RequestPort, SignPort, RefusePort, EndPort, ProposeAirport, AcceptAirport, RefuseAirport, WithdrawAirport, CounterAirport, Escale122, Projet29, Garantie31, Autoriser32, Annuler32, Protester33, Classer33, Reparer33, Refuser33 }
    sealed partial class Order {
        public Act Action;
        public int Generation,Turn,Who,Other,Id=0,Amount,Periods,Revision;
        public bool Exclusive=false;
    }
    sealed class Link {
        internal bool Vers136,Depuis136;
        public int Empire,Relation,Power,Dependent;
        internal bool Followed=false,AirSupply,AidSanction129;
        public string Name;
        public int[] Need,PartnerNeed;
        public Government Leadership;
        public Stake? Warning;
        public int Influence,Resistance;
    }
    sealed partial class Panel {
        public int Generation,Turn,Who,Raw,Net,Revision;
        public int? IncomeRaw;
        public string Budget {get{return Layout.MoneyLine(this,IncomeRaw);}}
        public Government Home;
        public Link[] Links=new Link[0];
        public Aid[] Aids=new Aid[0];
        public Notice[] Events=new Notice[0];
        public Receipt[] Receipts=new Receipt[0];
    }
    sealed partial class Council {
        public bool Execute(Order o,int generation,int revision){
            if(o==null || !Rules109.Enabled(Rules109.Required(o.Action)) ||
               o.Generation!=generation || o.Turn!=W.Turn || o.Revision!=revision ||
               W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) || !W.Active(o.Who) || W.User!=o.Who)return false;
            if(o.Action>=Act.Protester33 && o.Action<=Act.Refuser33)return Repondre33(o.Who,o.Other,o.Id,o.Action);
            if(o.Action==Act.Autoriser32)return o.Id==0 && Autoriser32(o.Who,o.Other);
            if(o.Action==Act.Annuler32)return Annuler32(o.Who,o.Other,o.Id);
            if(o.Action==Act.Garantie31)return o.Id==0 && Garantir31(o.Who,o.Other); if(o.Action==Act.Summon || o.Action==Act.Ballot)return CongressOrder(o);
            if(o.Action>=Act.RequestPort && o.Action<=Act.EndPort)return AirOrder(o);
            if(o.Action>=Act.ProposeAirport && o.Action<=Act.CounterAirport)return AirportBuildOrder(o);
            if(o.MarketAction)return BondAction(o);
            if(o.Action==Act.Orient)return o.Other==o.Who && Choose(o.Who,(Doctrine)o.Amount);
            if(o.Action>=Act.Impose && o.Action<=Act.DeclineBoycott)return TradeOrder(o);
            if(o.Action>=Act.FoundPact && o.Action<=Act.DenyProxy)return PactOrder(o);
            if(o.Action>=Act.JoinFund && o.Action<=Act.OpposeFund)return FundAction(o);
            if(o.Other==W.Count && (o.Action==Act.FreezeLoan || o.Action==Act.CureLoan))return CreditAction(o);
            if(!W.Met(o.Who,o.Other))return false;
            if(o.Action>=Act.Support && o.Action<=Act.JoinFront)return SupportAction(o);
            if(o.Action>=Act.Lend && o.Action<=Act.CureLoan)return CreditAction(o);
            if(o.Action>=Act.ProposeMine && o.Action<=Act.EndMine || o.Action>=Act.ExtendMine && o.Action<=Act.DenyExtension || o.Action==Act.RenewMine)return MineOrder(o);
            if(o.Action==Act.Offer || o.Action==Act.Request){
                bool give=o.Action==Act.Offer;
                return o.Id==0 && Offer(o.Who,give?o.Who:o.Other,give?o.Other:o.Who,o.Amount,o.Periods,o.Exclusive)!=null;
            }
            if(!S.Aids.Any(a=>a.Id==o.Id && ((a.From==o.Who && a.To==o.Other)||(a.To==o.Who && a.From==o.Other))))return false;
            switch(o.Action){
                case Act.Accept:case Act.Decline:return Answer(o.Who,o.Id,o.Action==Act.Accept);
                case Act.Counter:return Counter(o.Who,o.Id,o.Amount,o.Periods,o.Exclusive)!=null;
                case Act.End:return EndAid(o.Who,o.Id);
                default:return false;
            }
        }
        public Panel Project(int user,int generation,int revision){
            if(!Rules109.Enabled(Modules109.All) || !W.Active(user) || user!=W.User || W.Turn!=S.Turn)return null;
            var links=new List<Link>();
            for(int i=0;i<W.Count;i++)if(W.Met(i,user)){
                int power=Leverage(i,user);
                // Reuse the two measurements only for this single projection.
                // Apply the diplomatic band last, never to the inputs of the score.
                var local=Dependence(user,i,out bool byAir);
                var other=Dependence(i,user);
                int clout=Clout(other);
                links.Add(new Link{Empire=i,Name=W.Countries[i].Name,Relation=W.Relation[user,i],
                    AidSanction129=Sanction(user,i)>0,
                    Warning=Rules109.Enabled(Modules109.Support)?VisibleWarning(i,user):null,Followed=W.BorderSeen(user,i),
                    Leadership=Gov(i).Copy(),Need=local,AirSupply=byAir,
                    PartnerNeed=other.Select(DiplomaticBand).ToArray(),
                    Influence=DiplomaticBand(clout),Resistance=DiplomaticBand(WeightedClout(i,user,clout)),
                    Power=power==0?0:Math.Min(100,10*((power+9)/10)),Dependent=Leverage(user,i)});
            }
            var p=new Panel{Who=user,Turn=W.Turn,Generation=generation,Revision=revision,
                Home=Gov(user).Copy(),Raw=W.Bank.Raw(user),Net=W.Countries[user].Net,Links=links.ToArray()};
            p.IncomeRaw=W.Countries[user].IncomeRaw; Publier32(p);Publier33(p);
            // These fields are also used by the journal and the other institutions.
            p.Institution=W.Count;p.Era=W.Countries[user].Era;
            p.Congress=W.CongressOpen;p.Chamber=W.Rules.Congress;
            if(Rules109.Enabled(Modules109.Congress))ShowRulings(p);
            if(Rules109.Enabled(Modules109.Mines))ShowMines(p);
            if(Rules109.Enabled(Rules109.Debt)){
                ShowCredit(p);
                p.RatingNote="Solde net "+p.Net+"    •    Déficit "+W.Countries[user].Deficit+" tour(s)    •    Guerres "+W.Countries[user].Wars+
                    "    •    Retards "+S.Loans.Count(l=>l.Debtor==user && l.Outstanding && (l.Arrears>0 || l.Standstill))+
                    "    •    Défauts "+S.Loans.Count(l=>l.Debtor==user && l.Status==Phase.Missed);
            }
            if(Rules109.Enabled(Modules109.Bonds))ShowBonds(p);
            if(Rules109.Enabled(Modules109.Fund))ShowFund(p);
            if(Rules109.Enabled(Modules109.Support))ShowPacts(p);
            if(Rules109.Enabled(Modules109.Trade))ShowTrade(p);
            if(Rules109.Enabled(Modules109.Congress))ShowCongress(p);
            if(Rules109.Enabled(Modules109.Airports)){ShowPorts(p);ShowAirProjects(p);}
            if(Rules109.Enabled(Modules109.Aid))p.Aids=S.Aids.Where(a=>(a.From==user || a.To==user) && a.Live && W.Met(a.From,a.To))
                .OrderByDescending(a=>a.Status==Phase.Waiting && a.Respondent==user).ThenBy(a=>a.Opened).ThenBy(a=>a.Id).Select(a=>VueAide139(a,user)).ToArray();
            if(Rules109.Enabled(Modules109.Aid))foreach(var a in S.Aids){
                if(a.Live || (a.From!=user && a.To!=user) || !(a.Opened==p.Turn || a.Last==p.Turn))continue;
                var partenaire=Array.Find(p.Links,x=>x.Empire==(a.From==user?a.To:a.From));
                if(partenaire==null)continue;
                if(a.From==user)partenaire.Vers136=true;else partenaire.Depuis136=true;
            }
            p.Events=S.History.Where(e=>e.A==user || e.B==user).Reverse().Take(80).Select(e=>e.Copy()).ToArray();
            p.Receipts=S.Cash.Entries.Where(r=>r.From==user || r.To==user).Reverse()
                .Select(r=>r.Local(user)).ToArray();
            ShowHistory103(p);
            ShowClosedFlows115(p);
            return p;
        }
    }
}
