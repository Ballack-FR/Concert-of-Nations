using System;
using System.Linq;
namespace Concert {
    sealed partial class Council {
        int TreatyValue(int who,int other){
            if(Facing(who,other))return -100;
            var g=Gov(who);var me=W.Countries[who];
            int value=Priority(who,other);
            if(g.Policy==Doctrine.Coalition || g.Policy==Doctrine.Solidarity || g.Policy==Doctrine.Loyalty)value+=14;
            if(g.Policy==Doctrine.Neutrality || g.Policy==Doctrine.Independence)value-=18;
            if(me.Has(32768))value+=16;
            if(me.Has(8))value+=7;
            if(g.Interim)value-=30;
            if(g.Crisis && me.Wars>0)value+=18;
            return value;
        }
        // Existing guarantees and calls retain their original TreatyValue.
        int NewGuaranteeValue(int who,int other)=>TreatyValue(who,other)-RulingLoss(who,other);
        void TreatyIdeas(){IdeesGaranties31();
            if(W.Count<3)return;
            for(int i=0;i<W.Count;i++){
                var me=W.Countries[i];
                if(!me.Alive || me.Human || me.Era<1 || Gov(i).Interim)continue;
                var t=Shield(i);
                if(t!=null){
                    if(!t.Voting && t.Members.Any(j=>Trust(i,j)<=-40) && Gov(i).Policy!=Doctrine.Loyalty){Withdraw(i,t.Id);continue;}
                    if(!t.Voting && t.Members.Length<10 && (W.Turn+i)%12==0){
                        foreach(int j in Enumerable.Range(0,W.Count).Where(j=>Available(j) && W.AtPeace(i,j) && NewGuaranteeValue(i,j)>27)
                            .OrderByDescending(j=>NewGuaranteeValue(i,j)))if(Enlarge(i,t.Id,j))break;
                    }
                    continue;
                }
                if(!Available(i) || Recul34(i) || S.Pacts.Any(p=>p.Founder==i && (p.Refus34!=null ? W.Turn-p.End<2 : W.Turn-p.Opened<Duration(12) ||
                    p.Start<0 && p.End>=0 && W.Turn-p.End<Math.Max(4,Duration(8)))))continue;
                var candidates=Enumerable.Range(0,W.Count).Where(j=>Available(j) && W.AtPeace(i,j) && NewGuaranteeValue(i,j)>=23)
                    .OrderByDescending(j=>NewGuaranteeValue(i,j)).ThenBy(j=>(j+W.Turn)%W.Count).ToArray();
                for(int rang=0;rang<candidates.Length-1;rang++){int j=candidates[rang];
                    if(candidates.Skip(rang+1).Any(k=>Assemble(i,j,k)!=null))break;
                }
            }
        }
        Effort BestMission(int helper,int client,int budget,out int cost){
            var g=Gov(helper);
            bool trainer=g.Policy==Doctrine.Expansion || W.Countries[helper].Has(32);
            bool researcher=g.Policy==Doctrine.Trade || W.Countries[helper].Has(16);
            if(W.Response!=null && (trainer || researcher)){
                var mode=trainer?Effort.Lessons:Effort.Science;
                var target=W.Response.Preview(helper,client,mode);
                int price=Mission.Price(mode);
                if(target!=null && target.Limit>0 && budget>=price){
                    cost=Math.Min(Mission.Cap(mode),Math.Min(target.Limit,budget/price))*price;return mode;
                }
            }
            cost=budget;return Effort.Funds;
        }
        int MissionBudget(int i){
            var self=W.Countries[i];
            if(Raising(i) || MarketDebt(i))return 0;
            long needed=Service(i)+(long)Math.Max(25,self.Net)+Committed(i)+Promised(i);
            long free=W.Bank.Raw(i)/1000L-needed;
            if(free<=0 || Gov(i).Interim)return 0;
            return (int)Math.Min(500,Math.Min(free/4,Math.Max(10,self.Net/2)));
        }
        void ProxyIdeas(){
            for(int i=0;i<W.Count;i++){
                var me=W.Countries[i];
                if(!me.Alive || me.Human || me.Era<1 || Gov(i).Crisis || Gov(i).Interim || S.Calls.Any(a=>a.Helper==i && (a.Pending || W.Turn-a.Changed<Math.Max(3,Duration(4)))))continue;
                int budget=MissionBudget(i);
                if(budget<5)continue;
                // The observer's own live report breaks a tie between eligible
                // fronts. The stable order, spending limits and motives still apply.
                var clients=Enumerable.Range(0,W.Count)
                    .Where(j=>W.AtPeace(i,j) && !Facing(i,j) && W.Countries[j].Wars>0);
                var fronts=from j in clients
                           let rank=Priority(i,j)
                           from e in Enumerable.Range(0,W.Count)
                           where AllowedContribution(j,i,e,indirect:true) && Shield(i)?.Contains(e)!=true &&
                               !VoluntaryConflict(i,j,e) && !AnsweredOnFront(i,j,e)
                           orderby rank descending, FollowedFront(i,j,e) descending
                           select new { Client=j, Enemy=e, Rank=rank };
                foreach(var front in fronts){
                    int j=front.Client,e=front.Enemy;
                    int motive=front.Rank-Priority(i,e)/2;
                    if(Gov(i).Policy==Doctrine.Revanche && Gov(i).LastEnemy==e)motive+=32;
                    if(W.Fronts[j,e].First==j)motive-=Risk(i)<65?30:8;
                    if(motive<25)continue;
                    if(StrategicSupport(i,j,e,budget,motive,null))break;
                    int cost;var mode=BestMission(i,j,budget,out cost);
                    if(mode==Effort.Funds && AlreadyHelping(i,j))continue;
                    if(Proxy(i,j,e,mode,cost)!=null)break;
                }
            }
        }
        void TreatyResponses(){
            foreach(var t in S.Pacts.Where(p=>p.Voting)){
                foreach(int i in t.Voters.Where(i=>!W.Countries[i].Human && t.Asked(i)).ToArray()){
                    if(!t.Voting)break;
                    int[] views=t.Voters.Where(j=>j!=i).Select(j=>
                        t.Contains(i) && t.Contains(j)?TreatyValue(i,j):NewGuaranteeValue(i,j)).ToArray();
                    Ratify(i,t.Id,views.Min()>=-6 && views.Average()>=16 && !Gov(i).Interim);
                }
            }
            foreach(var a in S.Calls.Where(a=>a.State==CallState.Offered && !W.Countries[a.Client].Human)){
                ConsiderSupport(a);
            }
            foreach(var a in S.Calls.Where(a=>a.State==CallState.Asked && !W.Countries[a.Helper].Human).OrderByDescending(x=>x.Defensive).ToArray()){
                int i=a.Helper;
                var g=Gov(i);
                if(!a.Defensive && (!SameConflict(a) || VoluntaryConflict(i,a.Client,a.Target))){
                    Respond(i,a.Id,Effort.Decline,0);continue;
                }
                int incentive=TreatyValue(i,a.Client)-Priority(i,a.Target)/2+(a.Defensive?38:-8);
                if(g.Policy==Doctrine.Revanche && g.LastEnemy==a.Target)incentive+=45;
                bool homeSafe=ReadyToIntervene(i);
                int warScore=incentive+Risk(i),threshold=a.Defensive?94:126;
                // Report a decisive contribution only if subtracting that exact bonus crosses the threshold.
                int pull=Pressure(i,a.Client)/5;
                if(homeSafe && warScore>=threshold && String.IsNullOrEmpty(LegalWar(a)) && Respond(i,a.Id,Effort.Fight,0)){
                    if(warScore-pull<threshold)S.Note(a.Client,i,"Appel n° "+a.Id+" • Influence décisive dans le choix d’intervenir militairement.");
                    continue;
                }
                int funds=MissionBudget(i);
                if(StrategicSupport(i,a.Client,a.Target,funds,incentive,a))continue;
                if(funds>0 && incentive>=(g.Crisis?58:21)){
                    int cost;var mode=BestMission(i,a.Client,funds,out cost);
                    if(Respond(i,a.Id,mode,cost)){
                        if(incentive-pull<(g.Crisis?58:21))S.Note(a.Client,i,"Appel n° "+a.Id+" • Influence décisive pour le soutien indirect.");
                        else if(g.Crisis)S.Note(a.Client,i,"Appel n° "+a.Id+" • Engagement limité par une crise intérieure.");
                        continue;
                    }
                }
                if(Respond(i,a.Id,Effort.Decline,0) && (g.Crisis || g.Interim))
                    S.Note(a.Client,i,"Appel n° "+a.Id+" • Refus en période de "+(g.Crisis?"crise intérieure.":"transition politique."));
            }
        }
    }
}
