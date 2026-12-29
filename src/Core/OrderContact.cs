using System;
using System.Linq;
namespace Concert {
    // Refuse to place an order before the intended interlocutor has become the live portrait.
    // On the map there are no portraits, but all the people named by the action must be known.
    static class OrderContact {
        internal static bool Collective109(Act action)=>Rules109.Required(action)==Modules109.Congress ||
            Rules109.Required(action)==Modules109.Fund || action==Act.FloatBond || action==Act.CancelBond ||
            action==Act.Buyout;
        internal static bool Allows(Panel p,Order o,int portrait,Func<int,bool> live){
            if(p==null || o==null || p.Revision<0 || p.Who!=o.Who || portrait< -1)return false;
            bool known(int other)=>EmbassyVisit.Known(p,other) && live!=null && live(other);
            bool face(int other)=>known(other) && (portrait<0 || portrait==other);
            int self=p.Who;
            switch(o.Action){
                case Act.Summon:case Act.Ballot:
                    return known(o.Other) && (o.Third==self || known(o.Third)) && p.Sessions.Any(h=>h.Target==o.Other &&
                        h.Victim==o.Third && h.Since==o.ConflictTurn && h.Id==o.Id && face(VoteReading.Contact(p,h)) &&
                        (o.Action==Act.Summon?h.CanCall:h.CanVote));
                case Act.ProposeAirport:
                    return o.Id==0 && face(o.Other) && o.Periods>=2 && o.Periods<=30 &&
                        p.AirPlots.Any(o.MatchesAirport);
                case Act.CounterAirport:
                    return face(o.Other) && p.AirProjects.Any(a=>a.Pending(p.Turn) && !a.Countered && a.Respondent==self &&
                        a.Partner(self)==o.Other && o.MatchesAirSite(a));
                case Act.AcceptAirport:case Act.RefuseAirport:case Act.WithdrawAirport:
                    return face(o.Other) && p.AirProjects.Any(a=>a.Pending(p.Turn) && o.MatchesAirport(a) && a.Partner(self)==o.Other &&
                        (o.Action==Act.WithdrawAirport?a.Respondent!=self:a.Respondent==self));
                case Act.RequestPort:
                    return face(o.Other) && p.Airfields.Any(x=>x.Host==o.Other && x.Tile==o.ExpectedTile && x.Key==o.AirKey);
                case Act.SignPort:case Act.RefusePort:case Act.EndPort:
                    return face(o.Other) && p.AccessDeals.Any(a=>a.Id==o.Id && a.Tile==o.ExpectedTile && a.Key==o.AirKey &&
                        a.Project==0 && a.Partner(self)==o.Other && (o.Action==Act.EndPort || a.Host==self && a.Start<0));
                case Act.FloatBond:return Perimetre125.Emissions && portrait<0 && o.Other==self && o.Id==0;
                case Act.CancelBond:return portrait<0 && o.Other==self && p.Titles.Any(b=>b.Issuer==self && b.Id==o.Id && b.Live);
                case Act.PlaceBid:case Act.PullBid:
                    return face(o.Other) && p.Titles.Any(b=>b.Issuer==o.Other && b.Id==o.Id && b.Live &&
                        (o.Action==Act.PlaceBid?b.Limit>=Bond.Unit:b.Offered>0));
                case Act.Orient:return portrait<0 && o.Other==self;
                case Act.LeavePact:return portrait<0 && p.Treaties.Any(t=>t.Id==o.Id && t.Contains(self));
                case Act.JoinFund:case Act.ExitFund:case Act.AskFund:return portrait<0 && o.Id==0 && !p.FundUnavailable;
                case Act.AcceptFund:case Act.DeclineFund:
                    return portrait<0 && !p.FundUnavailable && !p.Leaving && p.Dockets.Any(d=>d.Id==o.Id &&
                        d.Borrower==self && d.Stage==Decision.Revision && p.Turn<d.Close &&
                        (o.Action==Act.DeclineFund || !d.RevisionBloquee139));
                case Act.SupportFund:case Act.OpposeFund:{
                    var vote=p.Dockets.FirstOrDefault(x=>x.Id==o.Id);
                    return vote!=null && p.Vote139(vote) && face(vote.Borrower);
                }
                case Act.Buyout:{
                    var loan=p.Loans.FirstOrDefault(l=>l.Id==o.Id);
                    return loan!=null && loan.Debtor==self && loan.Creditor==o.Other && loan.Outstanding &&
                        loan.Program==0 && loan.Replaces==0 && o.Amount==loan.Payoff() && !Terms.Interrupted(p,loan) &&
                        o.Third!=o.Other && known(o.Other) && face(o.Third);
                }
                case Act.AcceptLoan:case Act.DeclineLoan:case Act.ReviseLoan:case Act.RecallLoan:
                case Act.RequestGrace:case Act.GrantGrace:case Act.DenyGrace:case Act.FreezeLoan:case Act.CureLoan:{
                    var loan=p.Loans.FirstOrDefault(l=>l.Id==o.Id);
                    if(loan==null || (loan.Debtor==self?loan.Creditor:loan.Debtor)!=o.Other)return false;
                    if(o.Action==Act.GrantGrace || o.Action==Act.DenyGrace)
                        return loan.Creditor==self && loan.WantsGrace && !loan.GraceUsed && p.Turn<loan.GraceRequest+3 &&
                            !Terms.Interrupted(p,loan) && face(o.Other);
                    if(o.Action==Act.ReviseLoan)return Brief.Of(p,loan).CanCounter129 &&
                        (loan.Replaces==0 || o.Amount==loan.Amount) && face(o.Other);
                    if(o.Action==Act.AcceptLoan || o.Action==Act.DeclineLoan || o.Action==Act.RecallLoan)
                        return loan.Status==Phase.Waiting && p.Turn<loan.Opened+3 &&
                            (o.Action==Act.RecallLoan?loan.Initiator:loan.Respondent)==self && face(o.Other);
                    if(loan.Debtor!=self || !loan.Outstanding || Terms.Interrupted(p,loan))return false;
                    if(o.Action==Act.RequestGrace)return loan.Program==0 && !loan.GraceUsed && !loan.WantsGrace && face(o.Other);
                    if(o.Action==Act.FreezeLoan?loan.Status!=Phase.Current || loan.Standstill:loan.Status!=Phase.Missed)return false;
                    return o.Other==p.Institution && loan.Program>0 || face(o.Other);
                }
                case Act.CancelImports:case Act.Rescind:case Act.JoinBoycott:case Act.DeclineBoycott:case Act.AskBoycott:{
                    var rule=p.Embargoes.FirstOrDefault(r=>r.Id==o.Id);
                    if(rule==null)return false;
                    if(o.Action==Act.CancelImports)return rule.Issuer==self && rule.Target==o.Other && face(rule.Target);
                    if(o.Action==Act.AskBoycott)return o.Third==rule.Target && p.CanInvite(rule,o.Other) && known(rule.Target) && face(o.Other);
                    if(o.Action==Act.Rescind)return rule.Issuer==self && face(rule.Target);
                    return rule.Issuer==o.Other && rule.Target==o.Third && face(rule.Issuer) && known(rule.Target) &&
                        rule.Attend139c(self,p.Turn) && (o.Action==Act.DeclineBoycott || !p.Embargoes.Any(r=>
                            r.Recoupe139c(self,rule.Target,rule.Kind,rule.Mask,rule.Product,p.Turn)));
                }
                case Act.SignPact:case Act.DenyPact:{
                    var pact=p.Treaties.FirstOrDefault(t=>t.Id==o.Id);
                    return o.Scrutin139c(pact) && Defence109.Asked(p,pact,portrait) && face(pact.Proposer) &&
                        pact.Voters.All(i=>i==self || known(i));
                }
                case Act.Support:case Act.PauseSupport:case Act.ResumeSupport:case Act.StopSupport:case Act.JoinFront:{
                    if(o.Other==o.Third || !face(o.Other) || !known(o.Third))return false;
                    if(o.Id==0)return (o.Action==Act.Support || o.Action==Act.JoinFront) && p.Theatres.Any(f=>
                        f.Client==o.Other && f.Target==o.Third && !o.Avenant139c && o.Front139c(f.Since,f.First) &&
                        (o.Action==Act.JoinFront?String.IsNullOrEmpty(f.Declaration):f.Indirect));
                    int index=Array.FindIndex(p.Appeals,c=>c.Id==o.Id);
                    return index>=0 && o.Gestion139c(p,p.Appeals[index],index);
                }
                case Act.Intervene:case Act.ApproveProxy:case Act.DenyProxy:{
                    int index=Array.FindIndex(p.Appeals,a=>a.Id==o.Id);
                    if(index<0)return false;
                    var call=p.Appeals[index];
                    return o.Reponse139c(call,p.Turn) && known(call.Target) && face(o.Other) &&
                        (o.Action!=Act.ApproveProxy || !call.Support.Blocked) &&
                        (o.Action!=Act.Intervene || o.Rate!=(int)Effort.Fight ||
                            index<p.Restrictions.Length && String.IsNullOrEmpty(p.Restrictions[index]));
                }
                case Act.FoundPact:return portrait<0 && o.Third!=o.Other && known(o.Third) && known(o.Other) && p.Fondation39(o.Other,o.Third).Length==0;
                case Act.ExtendPact:return face(o.Other) && p.Extension39(o.Id,o.Other).Length==0;
                case Act.InviteWar:return o.Id==0 && face(o.Other) && known(o.Third) &&
                        p.Theatres.Any(f=>f.Client==self && f.Target==o.Third && o.Front139c(f.Since,f.First) && f.Helpers.Contains(o.Other));
                case Act.OfferProxy:
                    return o.Third!=o.Other && known(o.Third) && face(o.Other) &&
                        p.Theatres.Any(f=>f.Client==o.Other && f.Target==o.Third && o.Id==0 && o.Front139c(f.Since,f.First) && f.Indirect);
                case Act.Protester33:case Act.Classer33:case Act.Reparer33:case Act.Refuser33:
                    return portrait==o.Other && face(o.Other) && p.Incidents33.Any(x=>x.Id==o.Id && x.Autre(self)==o.Other &&
                        x.Accepte(self,o.Action) && p.Turn<=x.Limite && (o.Action!=Act.Reparer33 || x.PaiementPossible));
                case Act.Autoriser32:return p.Clandestin32 && portrait==o.Other && face(o.Other) && o.Id==0 && p.Cibles32.Contains(o.Other);
                case Act.Annuler32:return p.Clandestin32 && portrait==o.Other && face(o.Other) &&
                    p.Mandats32.Any(m=>m.Auteur==self && m.Cible==o.Other && m.Id==o.Id && m.Resolution<0 && m.Etat==EtatMandat32.Ouvert);
                case Act.Garantie31:return o.Id==0 && portrait==o.Other && face(o.Other) && p.Garantissables31.Contains(o.Other); case Act.Projet29:case Act.Escale122:case Act.Impose:return face(o.Other);
                case Act.Offer:case Act.Request:case Act.Lend:case Act.Borrow:return o.Id==0 && face(o.Other);
                case Act.Accept:case Act.Decline:case Act.Counter:case Act.End:{
                    var a=p.Aids.FirstOrDefault(x=>x.Id==o.Id);
                    if(a==null || (a.From==self?a.To:a.From)!=o.Other || !face(o.Other))return false;
                    if(a.Status==Phase.Current)return o.Action==Act.End;
                    if(a.Status!=Phase.Waiting || p.Turn>=a.Opened+2)return false;
                    if(o.Action==Act.End)return a.By==self;
                    return a.Respondent==self && (o.Action!=Act.Counter || Brief.Of(p,a).CanCounter129);
                }
                case Act.ProposeMine:case Act.AcceptMine:case Act.DeclineMine:case Act.CounterMine:
                case Act.BuildMine:case Act.PauseMine:case Act.ResumeMine:case Act.EndMine:
                    return face(o.Other);
                default:return false;
            }
        }
    }
}
