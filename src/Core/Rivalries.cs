using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Concert {
    // The trigger is a specific native demand owned by the actor. A grievance,
    // a score gap and an unpaid balance cannot replace that demand.
    enum Stake { Reparation,Territory,Security,Ally,Principle }
    sealed class Dispute {
        public int Id,Created,Support,Minimum,Claims;
        public Stake Kind;
        public bool Arbitration,Mutual;
        internal bool Actionable(int turn){
            return Id>=0 && Created>=0 && Created<=turn && Claims>0 && !Arbitration &&
                Support>=Minimum && Minimum>0 && Support<=100;
        }
    }
    interface IWarOrders {
        uint SendDeclaration(Tension plan);
    }
    enum Escalation { Warning,Posted,Confirmed,Rejected }
    sealed class Tension {
        public int Actor,Target,Claim,Created,Warned,Last,Sent=-1;
        public Stake Kind;
        public Escalation State;
        public uint Ticket;
        internal bool Same(Dispute claim){
            return claim!=null && claim.Id==Claim && claim.Created==Created && claim.Kind==Kind;
        }
        internal bool Authorizes(uint id,int turn,Records s){
            return s!=null && State==Escalation.Posted && Ticket==id && id!=0 && Sent>=0 &&
                turn>=Sent && turn-Sent<2 && s.Tensions.Contains(this) &&
                !s.Pacts.Any(t=>t.Contains(Actor) && t.Contains(Target));
        }
        internal static string Reason(Stake kind){
            switch(kind){
                case Stake.Territory:return "Différend territorial";
                case Stake.Security:return "Agression non réparée";
                case Stake.Ally:return "Défense d’un partenaire";
                case Stake.Principle:return "Conflit de principes";
                default:return "Réparation exigée";
            }
        }
    }
    sealed partial class Records {
        public List<Tension> Tensions=new List<Tension>();
        void CheckTensions(){
            if(Tensions==null || Tensions.Count>Count*(Count-1) || Tensions.Any(t=>t==null) ||
               Tensions.GroupBy(t=>new {t.Actor,t.Target}).Any(g=>g.Count()>1) ||
               Tensions.Where(t=>t.State==Escalation.Warning || t.State==Escalation.Posted)
                   .GroupBy(t=>t.Actor).Any(g=>g.Count()>1))throw new InvalidDataException("Litiges en double");
            foreach(var t in Tensions){
                if(t.Actor<0 || t.Target<0 || t.Actor>=Count || t.Target>=Count || t.Actor==t.Target ||
                   t.Claim<0 || t.Created<0 || t.Created>t.Warned || t.Warned>t.Last || t.Last>Turn ||
                   !Enum.IsDefined(typeof(Stake),t.Kind) || !Enum.IsDefined(typeof(Escalation),t.State) ||
                   (t.State==Escalation.Warning ? t.Sent!=-1 || t.Ticket!=0 :
                    t.Sent<=t.Warned || t.Sent>t.Last || t.State!=Escalation.Rejected && t.Ticket==0))
                    throw new InvalidDataException("Litige invalide");
            }
        }
    }
    sealed partial class Council {
        internal Stake? VisibleWarning(int actor,int recipient){
            if(!W.MilitaryInitiatives || !W.AtPeace(actor,recipient) || W.Countries[actor].Human ||
               W.Relation[actor,recipient]!=2 || W.Relation[recipient,actor]!=2 ||
               Shield(actor)?.Contains(recipient)==true)return null;
            var t=S.Tensions.Find(a=>a.Actor==actor && a.Target==recipient && a.Last==W.Turn &&
                (a.State==Escalation.Warning || a.State==Escalation.Posted));
            var claim=W.Disputes[actor,recipient];
            return t!=null && t.Same(claim) && claim.Actionable(W.Turn)?(Stake?)t.Kind:null;
        }
        internal bool Facing(int i,int j){
            if(!W.MilitaryInitiatives || !W.AtPeace(i,j))return false;
            return S.Tensions.Any(t=>(t.Actor==i && t.Target==j || t.Actor==j && t.Target==i) &&
                (t.State==Escalation.Posted || t.State==Escalation.Warning && t.Last>=W.Turn-1) &&
                !W.Countries[t.Actor].Human && W.Relation[i,j]==2 && W.Relation[j,i]==2 &&
                Shield(i)?.Contains(j)!=true && t.Same(W.Disputes[t.Actor,t.Target]) &&
                W.Disputes[t.Actor,t.Target].Actionable(W.Turn));
        }
        internal bool PermitDeclaration(Tension t,uint number){
            return Rules109.Enabled(Modules109.Support) && t!=null && W.MilitaryInitiatives && W.Turn==S.Turn && W.Turn==t.Sent &&
                t.Authorizes(number,W.Turn,S) && W.Active(t.Actor) && W.Active(t.Target) &&
                t.Actor!=W.User && t.Same(W.Disputes[t.Actor,t.Target]) &&
                ResolveToFight(t.Actor,t.Target)>0;
        }
        // Positive only when an unresolved claim outweighs protection and the cost of fighting.
        internal int ResolveToFight(int actor,int other){
            if(!W.MilitaryInitiatives || !W.AtPeace(actor,other) || W.Relation[actor,other]!=2 || W.Relation[other,actor]!=2)return 0;
            var d=W.Disputes[actor,other];
            if(d==null || !d.Actionable(W.Turn))return 0;
            var me=W.Countries[actor];var them=W.Countries[other];
            var g=Gov(actor);
            if(me.Human || me.Era<1 || me.Revolution || me.Deficit>=2 || me.Cities<1 || me.Forces<2 ||
               me.Wars>0 || g.Interim || g.Crisis || Shield(actor)?.Contains(other)==true ||
               S.Calls.Any(a=>a.Helper==actor && a.State==CallState.Posted))return 0;
            int risk=Risk(actor);
            int balance=(int)Math.Max(-36L,Math.Min(18L,24L*(me.Forces-them.Forces)/Math.Max(2,them.Forces)));
            if((long)me.Forces*3<them.Forces || them.Forces>me.Forces && risk<42)return 0;
            int motive=d.Kind==Stake.Territory?18:d.Kind==Stake.Security?17:d.Kind==Stake.Ally?10:4;
            int age=Range(W.Turn-d.Created,0,Duration(5));
            int score=motive+Math.Min(12,4*(d.Claims-1))+(d.Mutual?5:0)+Math.Min(10,age*2)+
                Math.Min(12,(d.Support-d.Minimum)/2)+risk/4+balance+Rivalry(actor,other)/3;
            if(g.LastEnemy==other && g.LastLoss>=0 && W.Turn-g.LastLoss<=Duration(16))
                score+=me.Has(524288)?0:me.Has(262144)?18:7;
            switch(g.Policy){
                case Doctrine.Expansion:score+=d.Kind==Stake.Territory?21:8;break;
                case Doctrine.Hegemony:score+=Rivalry(actor,other)>0?17:5;break;
                case Doctrine.Regional:score+=d.Kind==Stake.Territory || d.Kind==Stake.Security?15:-6;break;
                case Doctrine.Revanche:score+=g.LastEnemy==other?25:-7;break;
                case Doctrine.Principles:score+=d.Kind==Stake.Principle?25:-6;break;
                case Doctrine.Loyalty:case Doctrine.Solidarity:case Doctrine.Coalition:
                    score+=d.Kind==Stake.Ally?23:-5;break;
                case Doctrine.Opportunism:score+=them.Wars>0 && balance>0?14:-4;break;
                case Doctrine.Neutrality:score-=24;break;
                case Doctrine.Trade:score+=d.Kind==Stake.Security && d.Claims>=2?17:-13;break;
                case Doctrine.Independence:score+=d.Kind==Stake.Security?12:-3;break;
            }
            score+=(me.Has(256)?6:0)-(me.Has(512)?6:0)-(me.Has(16)?(d.Kind==Stake.Security?7:14):0);
            int guarantees=0;
            for(int j=0;j<W.Count;j++)if(W.Met(actor,j) && j!=other &&
                (W.Friends(other,j) || Shield(other)?.Contains(j)==true))guarantees++;
            int costs=Math.Min(18,6*guarantees)+Math.Min(15,Pressure(actor,other)/5)+
                Math.Min(12,SupplyDependence(actor,other)/5);
            if(them.Forces>me.Forces)costs+=(int)(22L*(them.Forces-me.Forces)/them.Forces);
            if(S.Loans.Any(l=>l.Creditor==actor && l.Debtor==other && l.Outstanding))costs+=7;
            if(me.Net<0 && W.Bank.Raw(actor)/1000L<Service(actor)+2L*Math.Abs((long)me.Net))costs+=18;
            return Math.Max(0,score-costs-56);
        }

        void WatchDeclarations(){
            foreach(var t in S.Tensions.Where(x=>x.State==Escalation.Posted)){
                Verdict result=W.Response==null?Verdict.Missing:W.Response.Status(t.Ticket);
                bool confirmed=ConfirmedWar(t.Actor,t.Target) && W.Fronts[t.Actor,t.Target].First==t.Actor &&
                    W.Fronts[t.Actor,t.Target].Start>=t.Sent;
                if(result==Verdict.Valid && confirmed){
                    t.State=Escalation.Confirmed;
                    S.Note(t.Actor,t.Target,"Entrée en guerre confirmée • "+Tension.Reason(t.Kind));
                }else if(result==Verdict.Missing || result==Verdict.Refused || W.Turn-t.Sent>=2 ||
                         !confirmed && (!W.AtPeace(t.Actor,t.Target) || W.Countries[t.Actor].Human)){
                    t.State=Escalation.Rejected;
                }else continue;
                t.Last=W.Turn;CrisisChanged=true;
            }
        }
        // At most one proposal for an actor. A lost bid is not tried again every frame.
        void ConsiderDisputes(){
            var channel=W.Response as IWarOrders;
            if(channel==null || !W.MilitaryInitiatives){
                S.Tensions.RemoveAll(t=>t.State==Escalation.Warning);return;
            }
            var ready=new List<Tuple<Tension,int>>();
            for(int i=0;i<W.Count;i++){
                var prior=S.Tensions.Find(t=>t.Actor==i && t.State==Escalation.Warning);
                int pause=Math.Max(6,Duration(8));
                if(S.Tensions.Any(t=>t.Actor==i && t.State!=Escalation.Warning &&
                    (t.State==Escalation.Posted || W.Turn-t.Last<pause)))continue;
                // Keep one receipt per unresolved claim, even after considering
                // another neighbour. A rejection cannot immobilise a whole empire.
                S.Tensions.RemoveAll(t=>t.Actor==i && t!=prior &&
                    !(t.State==Escalation.Rejected && W.Unread(i,t.Target)) &&
                    !t.Same(W.Disputes[i,t.Target]));
                int chosen=-1,best=0;
                for(int j=0;j<W.Count;j++){
                    if(S.Tensions.Any(t=>t.Actor==i && t.Target==j && t!=prior))continue;
                    int score=ResolveToFight(i,j);
                    if(score<=best || S.Tensions.Any(t=>t.Actor==j && t.Target==i && t.State==Escalation.Posted) ||
                       !String.IsNullOrEmpty(W.Response.Refusal(i,j)))continue;
                    chosen=j;best=score;
                }
                var d=chosen<0?null:W.Disputes[i,chosen];
                if(prior!=null && (prior.Target!=chosen || !prior.Same(d) || prior.Last!=W.Turn-1)){
                    S.Tensions.Remove(prior);prior=null;
                }
                if(chosen<0)continue;
                if(prior==null){
                    prior=new Tension{Actor=i,Target=chosen,Claim=d.Id,Kind=d.Kind,Created=d.Created,
                        Warned=W.Turn,Last=W.Turn};
                    S.Tensions.Add(prior);
                    S.Note(i,chosen,"Risque de guerre • "+Tension.Reason(d.Kind));
                    continue;
                }
                prior.Last=W.Turn;
                int patience=best>=25 && Risk(i)>=65?1:best>=10?2:3;
                if(W.Turn-prior.Warned<Math.Max(1,Duration(patience)))continue;
                ready.Add(Tuple.Create(prior,best));
            }
            // Rank simultaneous intentions before any order. Seat order cannot turn a weaker
            // claim into a first strike. Rotate exact ties, identically on every replica.
            foreach(var pair in ready.OrderByDescending(x=>x.Item2).ThenBy(x=>x.Item1.Warned)
                                    .ThenBy(x=>(x.Item1.Actor+W.Turn)%W.Count)){
                var prior=pair.Item1;
                if(S.Tensions.Any(x=>x.State==Escalation.Posted &&
                   (x.Target==prior.Actor || x.Actor==prior.Target || x.Target==prior.Target)))continue;
                prior.Sent=W.Turn;
                prior.Ticket=channel.SendDeclaration(prior);
                prior.State=prior.Ticket==0?Escalation.Rejected:Escalation.Posted;
                CrisisChanged=true;
            }
        }
    }
}
