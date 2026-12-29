using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
namespace Concert {
    sealed class Front {public int First,Start;}
    enum Effort { Decline,Funds,Lessons,Science,Fight }
    enum CallState { Asked,Offered,Posted,Fighting,Sent,Refused,Late,Closed,Blocked,Uncertain }
    enum Verdict { Wait,Valid,Refused,Missing }
    enum Delivery { Unavailable,Confirmed,Uncertain }
    sealed class Mission {
        public Effort Mode;
        public string Item;
        public int Limit;
        internal static int Cap(Effort kind)=>kind==Effort.Science?10:kind==Effort.Lessons?5:kind==Effort.Funds?Ledger.Limit:0;
        public static int Price(Effort k){return k==Effort.Science?2:k==Effort.Lessons?5:1;}
    }
    interface IIntervention {
        string Refusal(int actor,int target);
        uint Send(Appeal call);
        Verdict Status(uint ticket);
        Mission Preview(int sender,int client,Effort mode);
        Delivery Assist(int sender,int client,Mission offer,int quantity);
    }
    sealed class Appeal {
        public int Id,Treaty,Helper,Client,Target,Opened,Changed,Due,Start,First,Amount,Spent,Delivered;
        public bool Defensive,NativeAlly,Refunded,PostedOnce,Unsolicited;
        public uint Ticket;
        // Null in old journals. A negative marker records a confirmed peace
        // without dropping the intervention from the history of the alliance.
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)] public int? JoinedWarStart;
        public Effort Mode;
        public CallState State;
        public string Reason="",Item="";
        public SupportRun Run=null;
        [JsonIgnore] internal SupportLock Support;
        // Keep the historical exemption for native allies on already settled calls.
        [JsonProperty(DefaultValueHandling=DefaultValueHandling.Ignore)] public bool Accountable117;
        [JsonIgnore] public bool Breach {get{return Run==null && Amount==0 && Defensive && (!NativeAlly || Accountable117) && (State==CallState.Refused || State==CallState.Late);}}
        [JsonIgnore] public bool Pending {get{return State==CallState.Asked || State==CallState.Offered || State==CallState.Posted;}}
        // A timed-out ticket still belongs to Concert until the engine finishes processing it.
        internal bool ForgetTicket(bool done){return done && State!=CallState.Posted;}
        internal bool CanDeclare(uint number,int turn,Records records){
            if(records==null || !PostedOnce || State!=CallState.Posted || Ticket==0 || Ticket!=number ||
                turn<Opened || turn>=Due || !records.Calls.Contains(this))return false;
            if(records.GarantieAppel31(this))return true; var pact=records.Pacts.Find(p=>p.Id==Treaty);
            return pact!=null && pact.Contains(Helper) && pact.Contains(Client) && !pact.Contains(Target);
        }
        public Appeal Copy(){var c=(Appeal)MemberwiseClone();c.Run=Run?.Copy();return c;}
        public bool Valid(int count,int serial,int turn){
            if(Id<1 || Id>serial || Treaty<0 || Treaty>serial || Start<0 || Start>Opened || Due<=Opened || Changed<Opened || Changed>turn ||
                new[]{Client,Helper,Target}.Distinct().Count()!=3 || new[]{Client,Helper,Target}.Any(i=>i<0 || i>=count) ||
                First!=Client && First!=Target || Defensive && (First!=Target || Treaty<1 || Unsolicited) ||
                !Enum.IsDefined(typeof(Effort),Mode) || !Enum.IsDefined(typeof(CallState),State) ||
                Amount<0 || Amount>Ledger.Limit || Spent<0 || Spent>Amount || Delivered<0 || Reason==null || Item==null ||
                State==CallState.Posted && (!PostedOnce || Ticket==0 || Mode!=Effort.Fight) ||
                JoinedWarStart.HasValue && (State!=CallState.Fighting || !PostedOnce ||
                    JoinedWarStart!=-1 && (JoinedWarStart<Opened || JoinedWarStart>Changed)) ||
                State==CallState.Offered && !Unsolicited && Run==null &&
                    (Treaty==0 || Amount==0 || Amount%Mission.Price(Mode)!=0 || Amount/Mission.Price(Mode)>Mission.Cap(Mode)) ||
                Refunded && (Spent==0 || Mode==Effort.Funds) ||
                Spent>0 && (State!=CallState.Blocked && State!=CallState.Uncertain && State!=CallState.Sent || Mode==Effort.Fight || Mode==Effort.Decline))
                return false;
            return true;
        }
    }
    // A one-shot escrow: verified fees buy one service, never a second spendable treasury.
    sealed class Expense:IBank {
        readonly IBank real;
        int hold;
        internal Expense(IBank ledger){real=ledger;}
        public int Count {get{return real.Count+2;}}
        public int Raw(int who){
            if(who==real.Count+1)return hold;
            if(who==real.Count)throw new InvalidOperationException("Compte de mission");
            return real.Raw(who);
        }
        public void Add(int who,int units){
            if(who==real.Count+1)hold=checked(hold+units*1000);
            else if(who!=real.Count)real.Add(who,units);
            else throw new InvalidOperationException("Compte de mission");
        }
    }
    sealed partial class Council {
        public bool CrisisChanged;
        void CrisisState(Appeal a,CallState state,string message){
            if(a.NativeAlly && a.Defensive && a.Run==null && (state==CallState.Refused || state==CallState.Late))
                a.Accountable117=true;
            a.Changed=W.Turn;a.State=state;a.Reason=message;CrisisChanged=true;
            S.Note(a.Client,a.Helper,"Crise n° "+a.Id+" • "+message+(a.Breach?" • confiance réduite":""));
        }
        public bool ConfirmedWar(int actor,int enemy){
            if(!W.Met(actor,enemy) || W.Relation[actor,enemy]!=7 || W.Relation[enemy,actor]!=7)return false;
            var w=W.Fronts[actor,enemy];
            return w!=null && (w.First==actor || w.First==enemy) && w.Start>=0 && w.Start<=W.Turn;
        }
        bool SameConflict(Appeal a){
            if(!ConfirmedWar(a.Client,a.Target) || !W.AtPeace(a.Helper,a.Client))return false;
            var f=W.Fronts[a.Client,a.Target];
            return f.First==a.First && f.Start==a.Start && AppelCompatible31(a,f) &&
                (!a.Pending || Mandat39(a.Helper,a.Client,a.Target,a));
        }
        internal string Neutrality117(int helper,int client,int enemy){
            return W.AtPeace(client,helper) && ConfirmedWar(client,enemy) &&
                (W.Friends(helper,enemy) || W.Friends(enemy,helper) || Shield(helper)?.Contains(enemy)==true)
                ?"PactNeutral117":"";
        }
        bool ValidTeam(int client,int helper,int enemy){
            return S.Turn==W.Turn && ConfirmedWar(client,enemy) && W.AtPeace(client,helper) && W.AtPeace(helper,enemy) &&
                Neutrality117(helper,client,enemy)=="";
        }
        // A prior civilian grant does not cancel the obligation to defend a pact.
        // It still excludes voluntary attacks and any payment to the other camp.
        bool OpposedWar117(Appeal a){
            return a.Defensive ? S.Calls.Any(x=>MilitaryCommitment115(x,a.Helper,a.Target,a.Client))
                : BackedOpponent(a.Helper,a.Client,a.Target);
        }
        bool AllowedContribution(int client,int helper,int enemy,bool indirect=false){
            // L'aide indirecte suit le formulaire, même face à un ennemi commun.
            return S.Turn==W.Turn && (indirect?EligibleFront(helper,client,enemy):ValidTeam(client,helper,enemy)) &&
                Mandat39(helper,client,enemy) && !S.Calls.Any(a=>a.Helper==helper && a.Client==client &&
                a.Target==enemy && (a.Pending || a.Run?.Live==true || a.Changed==W.Turn));
        }
        // Keep one financial commitment per pair, even while the instalments
        // are paused. An independent military decision remains possible.
        bool SupportReserved(int helper,int client,Appeal except=null){
            return S.Calls.Any(x=>x!=except && x.Helper==helper && x.Client==client &&
                (x.Run?.Live==true || x.State==CallState.Offered || x.Changed==W.Turn && x.State==CallState.Sent));
        }
        Appeal OpenCall(int client,int helper,int enemy,Pact t,bool obligation,bool offered=false){
            var f=W.Fronts[client,enemy];
            var a=new Appeal{Id=++S.Serial,Treaty=t==null?0:t.Id,Client=client,Helper=helper,Target=enemy,
                Start=f.Start,First=f.First,Opened=W.Turn,Due=W.Turn+3,Defensive=obligation,
                NativeAlly=W.Relation[helper,client]==3,Unsolicited=offered};
            S.Calls.Add(a);
            CrisisState(a,offered?CallState.Offered:CallState.Asked,offered?"Soutien proposé":obligation?"Appel défensif • réponse avant T"+a.Due:"Participation volontaire demandée");
            return a;
        }
        public Appeal Call(int who,int helper,int target){
            if(!AllowedContribution(who,helper,target))return null;
            var t=Shield(who);
            if(t==null || !t.Contains(helper) || t.Contains(target) || S.Calls.Any(a=>a.Client==who && a.Helper==helper && a.Target==target &&
                (a.Treaty==t.Id || S.GarantieAppel31(a)) && !a.Unsolicited && a.Start==W.Fronts[who,target].Start))return null;
            var front=W.Fronts[who,target];
            bool defence=front.First==target && front.Start>Math.Max(t.Joined[who],t.Joined[helper]) && !InterventionWar(front,target,who);
            return defence?OpenCall(who,helper,target,t,true):null;
        }
        bool InterventionWar(Front f,int actor,int victim)=>InterventionFor(f,actor,victim)!=null;
        Appeal InterventionFor(Front f,int actor,int victim){
            return S.Calls.Find(a=>a.Helper==actor && a.Target==victim && a.PostedOnce &&
                (a.State==CallState.Posted && f.Start>=a.Opened && f.Start<a.Due ||
                 a.State==CallState.Fighting && (a.JoinedWarStart.HasValue?a.JoinedWarStart==f.Start:
                    f.Start>=a.Opened && f.Start<=a.Changed)));
        }
        public Appeal Proxy(int who,int client,int enemy,Effort mode,int amount){
            if(!AllowedContribution(client,who,enemy,indirect:true) || SupportReserved(who,client) || BackedOpponent(who,client,enemy) || !CanAssist(who,client,mode,amount))return null;
            var a=OpenCall(client,who,enemy,null,false,true);
            a.Mode=mode;a.Amount=amount;return a;
        }
        bool CanAssist(int who,int client,Effort mode,int amount){
            if(Sanction(who,client)>0)return false;
            if(!W.Active(who) || !W.Active(client) || !S.Unchanged(S.CashSequence) || amount<1 || amount>Ledger.Limit ||
                !AffordSupport(who,client,amount,mode==Effort.Funds?amount:0))return false;
            if(mode==Effort.Funds)return true;
            if(W.Response==null || mode!=Effort.Lessons && mode!=Effort.Science)return false;
            var offer=W.Response.Preview(who,client,mode);
            int price=Mission.Price(mode);
            return offer!=null && offer.Mode==mode && amount%price==0 && amount/price<=Math.Min(offer.Limit,Mission.Cap(mode));
        }
        public bool Receive(int who,int id,bool agree){
            var a=S.Calls.Find(x=>x.Id==id);
            if(a==null || who!=a.Client || W.Turn!=S.Turn || !W.Active(who) || a.State!=CallState.Offered || W.Turn>=a.Due)return false;
            if(a.Run!=null)return ReplyRun(a,agree);
            if(!agree){CrisisState(a,CallState.Refused,"Offre de soutien déclinée");return true;}
            return GiveSupport(a,a.Mode,a.Amount);
        }
        bool GiveSupport(Appeal a,Effort mode,int amount){
            if(!SameConflict(a) || !EligibleFront(a.Helper,a.Client,a.Target)){CrisisState(a,CallState.Closed,"Front ou alliance modifié");return false;}
            if(BackedOpponent(a.Helper,a.Client,a.Target)){
                if(a.State==CallState.Offered)CrisisState(a,CallState.Closed,"Traité ou statut incompatible");
                return false;
            }
            if(a.State==CallState.Offered && amount>Mission.Cap(mode)*Mission.Price(mode)){
                CrisisState(a,CallState.Closed,"Mission indisponible");return false;
            }
            if(!CanAssist(a.Helper,a.Client,mode,amount))return false;
            bool grant=mode==Effort.Funds;
            var mission=grant?null:W.Response.Preview(a.Helper,a.Client,mode);
            if(!grant && (mission==null || mission.Mode!=mode || mission.Limit<amount/Mission.Price(mode)))return false;
            S.BeginPayment();
            try{return PayMission(a,mode,amount,mission);}
            finally{S.EndPayment();}
        }
        bool PayMission(Appeal a,Effort mode,int amount,Mission mission){
            var funds=new Expense(W.Bank);
            bool grant=mode==Effort.Funds;
            int units=amount/Mission.Price(mode);
            int destination=grant?a.Client:W.Count+1;
            var status=S.Cash.Pay(grant?W.Bank:funds,"support-"+a.Id,W.Turn,a.Helper,destination,amount);
            if(status!=Outcome.Paid)return false;
            a.Mode=mode;a.Amount=a.Spent=amount;
            if(!grant){
                Delivery delivered;
                try{delivered=W.Response.Assist(a.Helper,a.Client,mission,units);}
                catch{delivered=Delivery.Uncertain;}
                if(delivered==Delivery.Unavailable){
                    a.Refunded=S.Cash.Pay(funds,"return-"+a.Id,W.Turn,destination,a.Helper,amount)==Outcome.Paid;
                    if(a.Refunded){CrisisState(a,CallState.Blocked,"Mission impossible • frais restitués");return false;}
                }
                if(delivered!=Delivery.Confirmed){
                    CrisisState(a,CallState.Uncertain,"Contrôle de la mission impossible • opération suspendue");
                    return false;
                }
                a.Item=mission.Item;
            }
            a.Delivered=units;
            CrisisState(a,CallState.Sent,grant?"Soutien de "+amount+" versé":(mode==Effort.Lessons?"Instruction • ":"Coopération • ")+units+" points pour "+amount);
            return true;
        }
        bool ReadyToIntervene(int i){
            var me=W.Countries[i];var g=Gov(i);
            return !me.Human && !me.Revolution && !g.Crisis && !g.Interim &&
                me.Forces>=Math.Max(2,2*me.Wars+1) && me.Deficit<2;
        }
        // The initiator of the original front determines the side, including
        // voluntary reinforcements without a formal defensive obligation.
        bool SanctionedOffence(Appeal a)=>a.First==a.Client && S.Resolutions.Any(r=>
            r.Attacker==a.Client && r.Votes[a.Helper]>0 && InForce(r)>0 && r.Votes[a.Helper]>=r.Result());
        internal bool PermitIntervention(Appeal a,uint number,bool fromPlayer){
            if(!Rules109.Enabled(Modules109.Support) || a==null || W.Turn!=S.Turn || !a.CanDeclare(number,W.Turn,S) ||
               !SameConflict(a) || !ValidTeam(a.Client,a.Helper,a.Target) || OpposedWar117(a) || SanctionedOffence(a) ||
               W.Relation[a.Helper,a.Target]!=2 || W.Relation[a.Target,a.Helper]!=2)return false;
            if(fromPlayer)return W.User==a.Helper && W.Countries[a.Helper].Human;
            return W.User!=a.Helper && !W.Rules.Peaceful && ReadyToIntervene(a.Helper);
        }
        internal string LegalWar(Appeal a){
            if(a.PostedOnce)return "Ordre déjà soumis • soutien indirect possible";
            if(!SameConflict(a) || !ValidTeam(a.Client,a.Helper,a.Target) || OpposedWar117(a) || W.Relation[a.Helper,a.Target]!=2 || W.Relation[a.Target,a.Helper]!=2)
                return "Traité ou statut incompatible";
            if(SanctionedOffence(a))return L.F("Offensive119");
            if(W.Rules.Peaceful && !W.Countries[a.Helper].Human)return "Traité ou statut incompatible";
            if(S.Tensions.Any(t=>t.Actor==a.Helper && t.State==Escalation.Posted) ||
               S.Calls.Any(x=>x.Helper==a.Helper && x.Target==a.Target && x.State==CallState.Posted))return "Ordre en attente";
            return W.Response==null?"Canal de déclaration indisponible":W.Response.Refusal(a.Helper,a.Target);
        }
        public bool Respond(int who,int id,Effort mode,int amount){
            var a=S.Calls.Find(x=>x.Id==id);
            if(a==null || a.Helper!=who || W.Turn!=S.Turn || !W.Active(who) || a.State!=CallState.Asked || W.Turn>=a.Due)return false;
            if(!SameConflict(a)){CrisisState(a,CallState.Closed,"Front ou alliance modifié");return false;}
            if(Neutrality117(a.Helper,a.Client,a.Target)!=""){
                CrisisState(a,CallState.Closed,"Neutralité imposée par une alliance incompatible");return false;
            }
            if(mode==Effort.Decline){
                CrisisState(a,CallState.Refused,a.Defensive?"Appel refusé":"Neutralité choisie");return true;
            }
            if(mode!=Effort.Fight){
                if(!EligibleFront(who,a.Client,a.Target) || SupportReserved(who,a.Client) ||
                    BackedOpponent(who,a.Client,a.Target) || !CanAssist(who,a.Client,mode,amount))return false;
                a.Amount=amount;a.Mode=mode;a.Due=W.Turn+3;
                CrisisState(a,CallState.Offered,"Soutien proposé");
                if(!W.Countries[a.Client].Human)ConsiderSupport(a);
                return a.State!=CallState.Blocked && a.State!=CallState.Uncertain;
            }
            string reason=LegalWar(a);
            if(!string.IsNullOrEmpty(reason)){a.Reason=reason;return false;}
            uint ticket=W.Response.Send(a);
            if(ticket==0){a.Reason="Déclaration non transmise";return false;}
            a.PostedOnce=true;a.Ticket=ticket;a.Mode=mode;
            CrisisState(a,CallState.Posted,"Déclaration formelle transmise • confirmation attendue");
            return true;
        }
        public void ObserveWars(){
            // OnBegin can be posted after the last economic tick. Revoke rights without re-billing any site.
            if(Rules109.Enabled(Modules109.Mines) && W.Turn==S.Turn){
                foreach(var site in S.Leases.Where(l=>l.Active && !W.AtPeace(l.Operator,l.Host))){
                    
                    MineState(site,Phase.Expired,"Relations rompues");
                    CrisisChanged=true;
                }
            }
            if(!Rules109.Enabled(Modules109.Support))return;
            CheckPacts();
            WatchDeclarations();
            CheckSupport();
            foreach(var a in S.Calls.Where(x=>x.State==CallState.Fighting && x.JoinedWarStart!=-1)){
                if(W.AtPeace(a.Helper,a.Target)){
                    a.JoinedWarStart=-1;CrisisChanged=true;
                }
            }
            foreach(var a in S.Calls.Where(x=>x.Pending && x.Run==null)){
                if(a.State==CallState.Posted){
                    var answer=W.Response==null?Verdict.Missing:W.Response.Status(a.Ticket);
                    if(answer==Verdict.Valid && ConfirmedWar(a.Helper,a.Target) && W.Fronts[a.Helper,a.Target].First==a.Helper &&
                        W.Fronts[a.Helper,a.Target].Start>=a.Opened){
                        a.JoinedWarStart=W.Fronts[a.Helper,a.Target].Start;
                        CrisisState(a,CallState.Fighting,"Entrée en guerre confirmée");continue;
                    }
                    if(answer==Verdict.Refused || answer==Verdict.Missing || W.Turn>=a.Due){
                        bool retry=answer==Verdict.Refused && W.Turn<a.Due && SameConflict(a) && W.AtPeace(a.Helper,a.Target);
                        CrisisState(a,retry?CallState.Asked:CallState.Blocked,retry?"Refus du jeu • contribution indirecte possible":"Ordre non confirmé • aucun renvoi");
                    }
                    continue;
                }
                if(!SameConflict(a) || !(a.State==CallState.Offered
                    ?EligibleFront(a.Helper,a.Client,a.Target):ValidTeam(a.Client,a.Helper,a.Target))){
                    CrisisState(a,CallState.Closed,Neutrality117(a.Helper,a.Client,a.Target)!=""?
                        "Neutralité imposée par une alliance incompatible":"Fin du conflit ou des conditions d’intervention");continue;
                }
                if(W.Turn>=a.Due)CrisisState(a,CallState.Late,"Délai de réponse dépassé");
            }
            ObserverGaranties31(); foreach(var p in S.Pacts.Where(p=>p.Live)){
                foreach(int client in p.Members){
                    for(int e=0;e<W.Count;e++){
                        if(!ConfirmedWar(client,e) || p.Contains(e))continue;
                        var f=W.Fronts[client,e];
                        if(f.First!=e || InterventionWar(f,e,client))continue;
                        foreach(int j in p.Members)if(j!=client && f.Start>Math.Max(p.Joined[j],p.Joined[client]))Call(client,j,e);
                    }
                }
            }
        }
    }
}
