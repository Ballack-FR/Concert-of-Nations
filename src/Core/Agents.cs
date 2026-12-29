using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed partial class Council {
        // Opportunity cost of an exclusive agreement, expressed in the recipient's own units per turn.
        public int Cost(Aid a) {
            if(!a.Exclusive)return 0;
            var me=W.Countries[a.To];
            int price=me.Has(65536)?80:me.Has(131072)?25:50;
            var g=Gov(a.To);
            if(g.Policy==Doctrine.Independence)price+=18;
            if(g.Policy==Doctrine.Alignment)price-=10;
            if(g.Crisis)price=Math.Max(10,price/2);
            return Math.Max(1,Math.Max(0,me.Net)*price/100);
        }
        int Budget(int payer,int periods=3) {
            var c=W.Countries[payer];
            if(Gov(payer).Crisis || Gov(payer).Interim || Raising(payer) || MarketDebt(payer))return 0;
            int cash=W.Bank.Raw(payer)/1000;
            long reserve=c.Has(64)?Math.Max(40L,2L*c.Net):15;
            long free=cash-reserve-Service(payer)-Committed(payer)-Promised(payer);
            if(free<=0 || c.Net<=0)return 0;
            return (int)Math.Min(free/Math.Max(5,periods+2),Math.Max(1,c.Net/(c.Has(2)?8:14)));
        }
        int Priority(int actor,int partner) {
            // No access to another empire's treasury or hidden objectives.
            var self=W.Countries[actor];
            int score=W.Friends(actor,partner)?40:0;
            if(self.Has(2))score+=12;
            if(self.Has(1))score-=10;
            if(self.Has(8) && W.Friends(actor,partner))score+=10;
            if(S.Aids.Any(a=>a.From==partner && a.To==actor && a.Paid>0))score+=10;
            if(S.Aids.Any(a=>a.From==partner && a.To==actor && a.Status==Phase.Missed && a.Last>=W.Turn-8))score-=18;
            var g=Gov(actor);
            if(g.Policy==Doctrine.Opportunism){
                bool backing=S.Aids.Any(a=>a.From==partner && a.To==actor && a.Status==Phase.Current && a.Paid>0);
                score+=backing?20:-8;
            }
            if(g.Policy==Doctrine.Solidarity)score+=8;
            if(g.Policy==Doctrine.Principles && g.Rule!=Regime.Unknown && g.Rule==Gov(partner).Rule)score+=10;
            if(g.Policy==Doctrine.Revanche && g.LastEnemy==partner)score-=50;
            if(g.Policy==Doctrine.Independence && !W.Friends(actor,partner))score-=8;
            return score+Pressure(actor,partner)/5+Trust(actor,partner)-Rivalry(actor,partner);
        }
        void Initiatives() {
            // Hear all requests before considering unsolicited grants, independently of seat order.
            for(int pass=0;pass<2;pass++)for(int n=0;n<W.Count;n++){
                int i=(n+W.Turn)%W.Count;
                var country=W.Countries[i];
                if(!country.Alive || country.Human || Gov(i).Interim)continue;
                bool seeks=country.Net<0 && W.Bank.Raw(i)/1000 < Math.Max(60L,-3L*country.Net);
                if(seeks!=(pass==0) || S.Aids.Any(a=>(a.By==i && a.Opened>W.Turn-Math.Max(4,Duration(seeks?5:8))) ||
                    (a.From==i && a.Status==Phase.Waiting)))continue;
                int funds=Budget(i);
                if(!seeks && (funds<1 || country.Wars>0 && !country.Has(128)))continue;
                var partners=Enumerable.Range(0,W.Count)
                    .Where(j=>W.AtPeace(i,j) && !Facing(i,j) && !S.Aids.Any(a=>a.Live && (a.From==i && a.To==j || a.From==j && a.To==i)))
                    .OrderByDescending(j=>Priority(i,j)).ThenBy(j=>(j+i+S.Turn/5)%W.Count).ToArray();
                if(seeks){
                    foreach(int k in partners){
                        if(Priority(i,k)<10 && !country.Has(128) && W.Bank.Raw(i)>=0)continue;
                        if(S.Aids.Any(a=>a.By==i && a.From==k && a.To==i && a.Opened>=W.Turn-Duration(12)))continue;
                        var ask=Offer(i,k,i,Math.Min(500,Math.Max(1,-country.Net)),3);
                        if(ask!=null){ask.Purpose=GrantPurpose.Appeal;break;}
                    }
                    continue;
                }
                // Stable sort preserves priority and seat rotation for equal merit.
                // Offer checks sanctions and same-turn dealings before creating any letter.
                var options=partners.Select(j=>new {Partner=j,Plan=PlanGrant(i,j,funds)})
                    .Where(x=>x.Plan!=null).OrderByDescending(x=>x.Plan.Merit);
                foreach(var option in options){
                    var plan=option.Plan;
                    var proposal=Offer(i,i,option.Partner,plan.Amount,plan.Periods,plan.Exclusive);
                    if(proposal==null)continue;
                    proposal.Purpose=plan.Purpose;
                    break;
                }
            }
        }
        public void Decide() {
            if(S.Turn!=W.Turn || S.Cash.Frozen)return;
            if(Rules109.Enabled(Modules109.Support))TreatyResponses();
            if(Rules109.Enabled(Modules109.Trade))TradeResponses();
            if(FundOpen109)FundResponses();
            if(Rules109.Enabled(Modules109.Credit|Modules109.Bonds))CreditResponses();
            if(Rules109.Enabled(Modules109.Mines))MineDecisions();
            if(Rules109.Enabled(Modules109.Congress))VoteAgents();
            if(Rules109.Enabled(Modules109.Airports)){AirportReplies();AirBuildReplies();}
            if(S.Cash.Frozen || !Rules109.Enabled(Modules109.Aid))return;
            foreach(var a in S.Aids.Where(a=>a.Status==Phase.Waiting).ToArray())Fresh(a);
            for(int i=0;i<W.Count;i++){
                if(!W.Active(i) || W.Countries[i].Human)continue;
                foreach(var a in S.Aids.Where(a=>a.Status==Phase.Waiting && a.Respondent==i && a.From==i && Sanction(a.From,a.To)==0).ToArray()){
                    var plan=PlanGrant(i,a.To,Budget(i,a.Periods),true);
                    if(plan==null){Answer(i,a.Id,false);continue;}
                    int cap=Math.Min(a.Amount,plan.Amount);
                    // Respect the full planned envelope, including counter-proposals.
                    int periods=Math.Min(a.Periods,plan.Amount*plan.Periods/cap);
                    if(cap<a.Amount || periods<a.Periods){
                        var alt=Counter(i,a.Id,cap,periods,a.Exclusive);
                        if(alt!=null)alt.Purpose=plan.Purpose;
                        else Answer(i,a.Id,false);
                        continue;
                    }
                    a.Purpose=plan.Purpose;
                    Answer(i,a.Id,true);
                }
            }
            for(int i=0;i<W.Count;i++){
                if(!W.Active(i) || W.Countries[i].Human)continue;
                // Une offre bloquée ne doit pas écarter un autre partenaire. Un accord signé reste en vigueur.
                var alternatives=S.Aids.Where(a=>a.To==i && (a.Status==Phase.Current ||
                    a.Status==Phase.Waiting && a.By==a.From && Sanction(a.From,a.To)==0)).ToArray();
                var exclusive=alternatives.Where(a=>a.Exclusive).OrderByDescending(a=>Value(a,Cost(a))).ThenBy(a=>a.Id).FirstOrDefault();
                int freeValue=alternatives.Where(a=>!a.Exclusive).Sum(a=>Value(a,0));
                var best=exclusive!=null && Value(exclusive,Cost(exclusive))>freeValue ? exclusive : null;
                foreach(var a in alternatives.Where(a=>a.Status==Phase.Waiting)){
                    bool select=!Facing(i,a.From) && (best!=null ? a==best : !a.Exclusive);
                    Answer(i,a.Id,select);
                    if(!select) S.Note(a.From,a.To,"N° "+a.Id+" • coût de l’exclusivité ou offre concurrente plus avantageuse");
                }
            }
        }
    }
}
