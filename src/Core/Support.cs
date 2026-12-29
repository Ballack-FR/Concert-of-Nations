using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
namespace Concert {
    sealed partial class Order {
        public int Xp=0,Tech=0,ConflictTurn=-1,Aggressor=-1;
    }
    enum RunStage { Proposed,Active,Paused,Empty,Complete,Closed,Blocked,Uncertain }
    sealed class SupportRun {
        public int Money,Periods,Training,Research,Worked,Researched,Paid,Previous,Started=-1,Last=-1;
        public RunStage Stage;
        public bool Alliance;
        // Présent seulement sur une révision qui a elle-même interrompu les versements.
        [Newtonsoft.Json.JsonProperty(DefaultValueHandling=Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public bool Reprise139i;
        internal SupportRun Copy()=>(SupportRun)MemberwiseClone();
        internal bool Live=>Stage==RunStage.Active || Paused;
        internal bool Paused=>Stage==RunStage.Paused || Stage==RunStage.Empty;
        internal long MaxCost=>(long)Money*Periods+5L*Training+2L*Research;
        internal int Initial=>Money+Training*5+Research*2;
        internal int Remaining=>Periods-Paid;
        internal bool Terms=>Money>=0 && Money<=Ledger.Limit && Periods>=0 && Periods<=12 &&
            (Money==0)==(Periods==0) && Training>=0 && Training<=Mission.Cap(Effort.Lessons) &&
            Research>=0 && Research<=Mission.Cap(Effort.Science) &&
            MaxCost>=1 && MaxCost<=Ledger.Limit;
    }
    sealed partial class Records {
        // Les deux missions ponctuelles appartiennent à toute la chaîne des avenants.
        internal bool Served(Appeal a,Effort kind){
            for(var p=a;p?.Run!=null;){
                if((kind==Effort.Lessons?p.Run.Worked:p.Run.Researched)>0)return true;
                int id=p.Run.Previous;
                if(id<=0 || id>=p.Id)break;
                p=Calls.Find(t=>t.Id==id);
            }
            return false;
        }
        void CheckPlan(Appeal a,ILookup<string,Receipt> log,HashSet<string> allowed,
            Dictionary<int,int> missions,HashSet<int> replaced){
            var s=a.Run;
            string cash="relief-"+a.Id,xp="instructors-"+a.Id,science="research-"+a.Id;
            allowed.Add(cash);allowed.Add(xp);allowed.Add(science);
            bool supplied=a.State==CallState.Sent;
            bool issue=s.Stage==RunStage.Blocked || s.Stage==RunStage.Uncertain;
            int used=0;
            bool validOld=s.Previous==0 || missions.TryGetValue(s.Previous,out used) &&
                Calls.Any(prev=>prev.Id==s.Previous && prev.Id<a.Id && prev.Run!=null &&
                prev.State==CallState.Sent && prev.Run.Started>=0 && prev.Run.Started<=a.Opened &&
                (!supplied || prev.Run.Stage==RunStage.Closed && prev.Run.Last<=s.Started && replaced.Add(prev.Id) &&
                 !log[cash].Any(t=>t.Turn<=prev.Run.Last)) &&
                prev.Helper==a.Helper && prev.Client==a.Client && prev.Target==a.Target && prev.Start==a.Start &&
                prev.First==a.First && (a.State!=CallState.Offered || prev.Run.Paused) && (!supplied || !prev.Run.Live));
            if((used&1)!=0 && s.Training>0 || (used&2)!=0 && s.Research>0)validOld=false;
            missions[a.Id]=used|(s.Worked>0?1:0)|(s.Researched>0?2:0);
            bool MissionProof(string name,int points,int requested,int fee){
                return (points==0 || points==requested) && log[name].Count()==(points>0?1:0) &&
                    log[name].All(r=>r.Turn==s.Started && r.From==a.Helper && r.To==Count+1 &&
                        r.Amount==points*fee && r.DebitBefore-r.DebitAfter==1000*r.Amount);
            }
            if(s.Reprise139i && (s.Previous==0 || !a.Unsolicited || a.State!=CallState.Offered ||
                !Calls.Any(x=>x.Id==s.Previous && x.Run?.Stage==RunStage.Paused)))validOld=false;
            if(Format!=3 || !a.Valid(Count,Serial,Turn) || !s.Terms || !Enum.IsDefined(typeof(RunStage),s.Stage) ||
                a.Treaty>0 && !GarantieAppel31(a) && !Pacts.Any(t=>t.Id==a.Treaty) || !validOld ||
                // A formal call may carry the ticket of a native refusal. Retain the
                // no-retry marker. Only State.Posted can ever authorise a declaration.
                a.PostedOnce!=(a.Ticket!=0) || a.PostedOnce && (a.Unsolicited || a.Treaty==0 || s.Previous!=0) ||
                a.Mode!=(s.Money>0?Effort.Funds:s.Training>0?Effort.Lessons:Effort.Science) ||
                a.Amount!=s.MaxCost || s.Paid<0 || s.Paid>s.Periods || a.Refunded ||
                a.Delivered!=s.Paid*s.Money || a.Spent!=a.Delivered+5*s.Worked+2*s.Researched ||
                !MissionProof(xp,s.Worked,s.Training,5) || !MissionProof(science,s.Researched,s.Research,2) ||
                s.Started>Turn || s.Last>Turn || (s.Paid==0?s.Last!=-1:s.Last<s.Started) ||
                log[cash].Count()!=s.Paid || log[cash].Any(r=>r.From!=a.Helper || r.To!=a.Client ||
                    r.Amount!=s.Money || r.Turn<s.Started || r.Turn>s.Last) ||
                (s.Paid>0 && !log[cash].Any(e=>e.Turn==s.Last)) ||
                s.Live && (!supplied || s.Paid>=s.Periods) ||
                s.Stage==RunStage.Complete && (!supplied || s.Paid!=s.Periods || a.Spent==0) ||
                (s.Stage==RunStage.Proposed)!=(a.State==CallState.Offered) ||
                issue!=(a.State==CallState.Blocked || a.State==CallState.Uncertain) ||
                (supplied || issue?s.Started<a.Opened || s.Started>=a.Due:s.Started!=-1 || a.Spent!=0) ||
                !supplied && !issue && a.State!=CallState.Offered && a.State!=CallState.Refused &&
                    a.State!=CallState.Late && a.State!=CallState.Closed ||
                log["support-"+a.Id].Any() || log["return-"+a.Id].Any())
                throw new InvalidDataException("Soutien non justifié par les ordres et les reçus");
        }
    }
    sealed partial class Council {
        bool EligibleFront(int donor,int client,int enemy){
            if(!W.AtPeace(donor,client) || !ConfirmedWar(client,enemy) || !W.Met(donor,enemy) ||
                Shield(donor)?.Contains(enemy)==true || W.Friends(donor,enemy) || W.Friends(enemy,donor))return false;
            return W.AtPeace(donor,enemy) || ConfirmedWar(donor,enemy) &&
                (W.Friends(donor,client) || Shield(donor)?.Contains(client)==true);
        }
        bool SupportValid(Appeal a){
            return a.Run!=null && SameConflict(a) && EligibleFront(a.Helper,a.Client,a.Target) &&
                (!a.Run.Alliance || W.Friends(a.Helper,a.Client)) &&
                (a.Treaty==0 || S.GarantieAppel31(a) || S.Pacts.Any(t=>t.Id==a.Treaty && t.Contains(a.Helper) && t.Contains(a.Client) && !t.Contains(a.Target)));
        }
        bool AffordSupport(int payer,int client,int due,int money){
            return W.Bank.Raw(payer)/1000L-Promised(payer)>=due && (long)W.Bank.Raw(client)+money*1000L<=int.MaxValue;
        }
        bool CheckTargets(int who,int client,SupportRun r){
            if(r.Training>0 && MissionLimit(who,client,Effort.Lessons)<5*r.Training)return false;
            if(r.Research>0 && MissionLimit(who,client,Effort.Science)<2*r.Research)return false;
            return true;
        }
        internal bool OfferRun(Order o){
            int who=o.Who,client=o.Other,target=o.Third;
            if(o.Id==0 && !AllowedContribution(client,who,target,indirect:true))return false;
            if(SupportBlock(who,client,target).Blocked)return false;
            if(S.Turn!=W.Turn || !S.Unchanged(S.CashSequence) || !EligibleFront(who,client,target) ||
                o.ConflictTurn!=W.Fronts[client,target].Start || o.Aggressor!=W.Fronts[client,target].First ||
                o.Id<0)return false;
            var t=Shield(who);if(t!=null && !t.Contains(client))t=null;
            var run=new SupportRun{Money=o.Amount,Periods=o.Periods,Training=o.Xp,Research=o.Tech,
                Alliance=t==null && W.Friends(who,client)};
            if(!run.Terms || !AffordSupport(who,client,run.Initial,run.Money) || !CheckTargets(who,client,run))return false;
            var existing=S.Calls.Find(x=>x.Id==o.Id);
            bool edit=existing?.Run!=null && existing.Run.Live;
            if(!Mandat39(who,client,target,existing))return false;
            if(o.Id!=0 && (existing==null || existing.Helper!=who || existing.Client!=client || existing.Target!=target ||
                !SameConflict(existing) || (!edit && (existing.State!=CallState.Asked || existing.Run!=null || W.Turn>=existing.Due))))return false;
            if(SupportReserved(who,client,existing) || S.Calls.Any(x=>x!=existing && x.Helper==who &&
                x.Client==client && x.Target==target && x.Pending))return false;
            if(edit){
                if(!SupportValid(existing) || o.Xp>0 && S.Served(existing,Effort.Lessons) ||
                    o.Tech>0 && S.Served(existing,Effort.Science))return false;
                run.Previous=existing.Id;
                run.Reprise139i=existing.Run.Stage==RunStage.Active;
                existing.Run.Stage=RunStage.Paused;
            }
            S.Format=3;
            var a=existing!=null && !edit?existing:OpenCall(client,who,target,t,false,true);
            a.Run=run;a.Due=W.Turn+3;a.Amount=(int)run.MaxCost;
            a.Mode=run.Money>0?Effort.Funds:run.Training>0?Effort.Lessons:Effort.Science;
            if(!a.Unsolicited)CrisisState(a,CallState.Offered,"Soutien proposé");
            return true;
        }
        void FinAvenant139i(Appeal a,bool reprendre){
            if(!a.Run.Reprise139i)return;
            a.Run.Reprise139i=false;
            if(!reprendre)return;
            var ancien=S.Calls.Find(x=>x.Id==a.Run.Previous);
            if(ancien?.Run?.Stage==RunStage.Paused && SupportValid(ancien) &&
                Sanction(ancien.Helper,ancien.Client)==0 && !BackedOpponent(ancien.Helper,ancien.Client,ancien.Target))
                ancien.Run.Stage=RunStage.Active; // Le service ordinaire décide du prochain versement.
        }
        void CloseRun(Appeal a,string why){
            var r=a.Run;
            if(!r.Live && r.Stage!=RunStage.Proposed)return;
            FinAvenant139i(a,false);
            r.Stage=RunStage.Closed;
            CrisisState(a,r.Started>=0?CallState.Sent:CallState.Closed,why);
            // Closing the old guarantee also cancels an unanswered revision. A
            // revision already being settled has Started set before its parent closes.
            if(r.Started>=0)
                foreach(var pending in S.Calls.Where(t=>t.Run?.Previous==a.Id && t.State==CallState.Offered && t.Run.Started<0))
                    CloseRun(pending,"Fin du soutien");
        }
        void CheckSupport(){
            foreach(var a in S.Calls.Where(v=>v.Run!=null && (v.Run.Live || v.State==CallState.Offered))){
                if(!SupportValid(a))CloseRun(a,"Front ou alliance modifié");
                else if(a.State==CallState.Offered && W.Turn>=a.Due){
                    FinAvenant139i(a,true);
                    a.Run.Stage=RunStage.Closed;CrisisState(a,CallState.Late,"Délai de réponse dépassé");
                }
            }
        }
        // A service is charged once. A negative acknowledgement is refundable only
        // while the two balances match the exact service receipt. An ambiguous native
        // result suspends the ledger. It is never treated as permission to try again.
        bool DeliverOnce(Appeal a,Effort mode,int units){
            if(units==0)return true;
            var target=W.Response?.Preview(a.Helper,a.Client,mode);
            if(target==null || target.Mode!=mode || target.Limit<units || units>Mission.Cap(mode))return false;
            var account=new Expense(W.Bank);
            var key=(mode==Effort.Lessons?"instructors-":"research-")+a.Id;
            int destination=W.Count+1,cost=units*Mission.Price(mode);
            var ledger=S.Cash;int before=ledger.Entries.Count;
            if(ledger.Pay(account,key,W.Turn,a.Helper,destination,cost)!=Outcome.Paid)return false;
            var result=W.Response.Assist(a.Helper,a.Client,target,units);
            if(result==Delivery.Confirmed){
                if(mode==Effort.Lessons)a.Run.Worked=units;
                else a.Run.Researched=units;
                a.Spent+=cost;
                return true;
            }
            if(result==Delivery.Unavailable && account.Raw(a.Helper)==ledger.Entries[before].DebitAfter &&
                account.Raw(destination)==cost*1000 && ledger.Pay(account,"undo-"+key,W.Turn,destination,a.Helper,cost)==Outcome.Paid &&
                ledger.Entries.Count==before+2 && account.Raw(a.Helper)==ledger.Entries[before].DebitBefore){
                ledger.Entries.RemoveRange(before,2);ledger.Check(S.Count+2,W.Turn);
            }else ledger.Frozen=true;
            return false;
        }
        bool InstalSupport(Appeal a){
            var s=a.Run;
            if(s.Last==W.Turn || s.Paid>=s.Periods)return true;
            if(!AffordSupport(a.Helper,a.Client,s.Money,s.Money) ||
                S.Cash.Pay(W.Bank,"relief-"+a.Id,W.Turn,a.Helper,a.Client,s.Money)!=Outcome.Paid)return false;
            s.Last=W.Turn;s.Paid++;
            a.Delivered+=s.Money;a.Spent+=s.Money;
            return true;
        }
        void UncertainRun(Appeal a){
            S.Cash.Frozen=true;a.Run.Stage=RunStage.Uncertain;
            CrisisState(a,CallState.Uncertain,"Contrôle de la mission impossible • opération suspendue");
        }
        bool ReplyRun(Appeal a,bool agree){
            var r=a.Run;
            if(agree && Sanction(a.Helper,a.Client)>0)return false;
            if(!S.Unchanged(S.CashSequence) || r.Stage!=RunStage.Proposed)return false;
            if(!agree){
                FinAvenant139i(a,true);
                r.Stage=RunStage.Closed;CrisisState(a,CallState.Refused,"Offre de soutien déclinée");return true;
            }
            var prev=r.Previous==0?null:S.Calls.Find(x=>x.Id==r.Previous);
            if(BackedOpponent(a.Helper,a.Client,a.Target)){
                CloseRun(a,"Traité ou statut incompatible");return false;
            }
            if(!SupportValid(a) || r.Previous!=0 && (prev?.Run==null || !prev.Run.Paused || !SupportValid(prev))){
                CloseRun(a,"Soutien indisponible");return false;
            }
            // Aucun versement engagé. Conserver la proposition jusqu'à son échéance.
            if(!MoyensAppui139c(a))return false;
            S.BeginPayment();
            try{
                FinAvenant139i(a,false);
                r.Started=W.Turn;
                bool deferred=prev!=null && prev.Run.Last==W.Turn && r.Money>0;
                bool cash=deferred || InstalSupport(a);
                bool unit=cash && !S.Cash.Frozen && DeliverOnce(a,Effort.Lessons,r.Training);
                bool research=cash && !S.Cash.Frozen && DeliverOnce(a,Effort.Science,r.Research);
                if(S.Cash.Frozen){UncertainRun(a);return false;}
                if(!cash || !deferred && a.Spent==0){
                    r.Stage=RunStage.Blocked;CrisisState(a,CallState.Blocked,"Soutien indisponible");return false;
                }
                if(prev!=null)CloseRun(prev,"Soutien remplacé");
                r.Stage=r.Paid==r.Periods?RunStage.Complete:RunStage.Active;
                CrisisState(a,CallState.Sent,unit && research?"Soutien accepté":"Mission indisponible");
                return true;
            }catch{UncertainRun(a);return false;}
            finally{S.EndPayment();}
        }
        bool ContinueRun(Appeal a){
            var s=a.Run;
            if(Sanction(a.Helper,a.Client)>0 || BackedOpponent(a.Helper,a.Client,a.Target))return false;
            if(!s.Live || !S.Unchanged(S.CashSequence) || !SupportValid(a))return false;
            if(s.Last==W.Turn || s.Started==W.Turn){
                if(s.Paused){
                    s.Stage=RunStage.Active;
                    CrisisState(a,CallState.Sent,"Soutien en cours");
                }
                return true;
            }
            S.BeginPayment();
            try{
                if(!InstalSupport(a)){
                    if(S.Cash.Frozen){UncertainRun(a);return false;}
                    s.Stage=RunStage.Empty;CrisisState(a,CallState.Sent,"Soutien suspendu");return false;
                }
                s.Stage=s.Paid==s.Periods?RunStage.Complete:RunStage.Active;
                CrisisState(a,CallState.Sent,"Soutien de "+s.Money+" versé");
                return true;
            }catch{UncertainRun(a);return false;}
            finally{S.EndPayment();}
        }
        void ServiceSupport(bool agents){
            foreach(var a in S.Calls.Where(x=>x.Run!=null && x.Run.Live).ToArray()){
                if(!SupportValid(a)){CloseRun(a,"Front ou alliance modifié");continue;}
                if(Sanction(a.Helper,a.Client)>0)continue;
                if(BackedOpponent(a.Helper,a.Client,a.Target)){
                    if(!a.Run.Paused){a.Run.Stage=RunStage.Paused;CrisisState(a,CallState.Sent,"Traité ou statut incompatible");}
                    continue;
                }
                if(a.Run.Paused && S.Calls.Any(d=>d.Run?.Previous==a.Id && d.State==CallState.Offered))continue;
                if(agents && !W.Countries[a.Helper].Human){
                    if(Gov(a.Helper).Crisis || Gov(a.Helper).Interim ||
                        W.Bank.Raw(a.Helper)/1000L-Promised(a.Helper)-Service(a.Helper)-Cushion(a.Helper)<a.Run.Money){
                        // Comme un versement non assuré, cette suspension administrative
                        // ou budgétaire sera réexaminée. Ne jamais convertir une pause existante.
                        if(!a.Run.Paused){a.Run.Stage=RunStage.Empty;CrisisState(a,CallState.Sent,"Soutien suspendu");}
                        continue;
                    }
                    // Une pause maintenue à la fin de la négociation reste prioritaire,
                    // y compris après relecture d'un ancien journal sans indication.
                    if(a.Run.Stage==RunStage.Paused && S.Calls.Any(d=>d.Run?.Previous==a.Id &&
                        d.Changed>=a.Changed))continue;
                    if(a.Run.Paused)ContinueRun(a);
                }
                if(a.Run.Stage==RunStage.Active && a.Run.Last<W.Turn)ContinueRun(a);
            }
        }
        internal bool Manage(int who,int id,Act action){
            var a=S.Calls.Find(t=>t.Id==id);
            if(a?.Run==null || !S.Unchanged(S.CashSequence) || W.Turn!=S.Turn || !W.Active(who) ||
                (who!=a.Helper && who!=a.Client) || !a.Run.Live && a.State!=CallState.Offered)return false;
            if(action==Act.StopSupport){
                if(a.State==CallState.Offered && a.Helper!=who)return false;
                if(a.State==CallState.Offered)FinAvenant139i(a,true);
                CloseRun(a,"Fin du soutien");
                return true;
            }
            if(a.Helper!=who || !a.Run.Live || !SupportValid(a) ||
                S.Calls.Any(t=>t.Run?.Previous==id && t.State==CallState.Offered))return false;
            if(action==Act.ResumeSupport && a.Run.Paused)return ContinueRun(a);
            if(action!=Act.PauseSupport || a.Run.Paused)return false;
            a.Run.Stage=RunStage.Paused;CrisisState(a,CallState.Sent,"Soutien suspendu");return true;
        }
        // A supporting state can later choose a formal declaration. Never promote
        // a financial order to a war order. The game checks again at submission.
        string FrontDeclaration(int who,int client,int enemy){
            var t=Shield(who);
            if(t==null || !t.Contains(client) || t.Contains(enemy) || !ValidTeam(client,who,enemy) ||
                !Pacte39(who,client,enemy,W.Fronts[client,enemy]) || !Mandat39(who,client,enemy))
                return "Traité ou statut incompatible";
            var f=W.Fronts[client,enemy];
            var prior=S.Calls.FirstOrDefault(a=>a.Helper==who && a.Client==client && a.Target==enemy &&
                a.Start==f.Start && a.First==f.First && (a.PostedOnce || a.State==CallState.Asked));
            if(prior!=null)return prior.PostedOnce?"Ordre déjà soumis":"Réponse attendue.";
            return LegalWar(new Appeal{Helper=who,Client=client,Target=enemy,First=f.First,Start=f.Start,Treaty=t.Id});
        }
        bool RequestFormalOrder(Order o){
            if(o.Amount!=0 || o.Periods!=0 || o.Xp!=0 || o.Tech!=0 || o.Rate!=0 || !W.Countries[o.Who].Human ||
                !W.Met(o.Who,o.Third) || o.Id==0 && !AvailableSupportFront(o.Who,o.Other,o.Third) ||
                !String.IsNullOrEmpty(FrontDeclaration(o.Who,o.Other,o.Third)))return false;
            var f=W.Fronts[o.Other,o.Third];
            if(f.Start!=o.ConflictTurn || f.First!=o.Aggressor ||
                o.Id!=0 && !S.Calls.Any(a=>a.Id==o.Id && a.Helper==o.Who && a.Client==o.Other &&
                    a.Target==o.Third && a.Start==f.Start && a.First==f.First && a.Run?.Live==true))return false;
            var next=OpenCall(o.Other,o.Who,o.Third,Shield(o.Who),false);
            if(Respond(o.Who,next.Id,Effort.Fight,0))return true;
            CrisisState(next,CallState.Blocked,"Déclaration non transmise");return false;
        }
        bool AvailableSupportFront(int who,int client,int enemy){
            return EligibleFront(who,client,enemy) && Mandat39(who,client,enemy) &&
                !S.Calls.Any(a=>a.Helper==who && a.Client==client && a.Target==enemy &&
                    (a.Run?.Live==true || a.Pending || a.Changed==W.Turn && a.State==CallState.Sent));
        }
        bool StrategicSupport(int who,int client,int enemy,int budget,int motive,Appeal request){
            var me=W.Countries[who];var g=Gov(who);
            if(me.Human || g.Crisis || g.Interim || me.Deficit>0 || motive<38 || budget<24 ||
                !EligibleFront(who,client,enemy) || AlreadyHelping(who,client) || BackedOpponent(who,client,enemy) ||
                (request==null && VoluntaryConflict(who,client,enemy)))return false;
            var f=W.Fronts[client,enemy];
            bool allied=Shield(who)?.Contains(client)==true || W.Friends(who,client);
            // Un appui pluriannuel se justifie en défense, sur un front connu et déséquilibré.
            long strength=Math.Max(1L,W.Countries[client].Forces);
            if(!allied || f.First!=enemy || 2L*W.Countries[enemy].Forces<3L*strength)return false;
            bool costly=me.Wars>0 || Risk(who)<35 || me.Forces<2;
            int turns=!costly && motive>=60?3:2;
            int xp=0,science=0;
            if((me.Has(32) || g.Policy==Doctrine.Expansion) && budget>=45)
                xp=MissionLimit(who,client,Effort.Lessons)/5;
            if((me.Has(16) || g.Policy==Doctrine.Trade) && budget-xp*5>=40)
                science=MissionLimit(who,client,Effort.Science)/2;
            int per=(budget-xp*5-science*2)/turns;
            if(per<=0 || !OfferRun(new Order{Who=who,Other=client,Third=enemy,Id=request?.Id??0,
                ConflictTurn=f.Start,Aggressor=f.First,Amount=per,Periods=turns,Xp=xp,Tech=science}))return false;
            var deal=request??S.Calls.Last();
            if(!W.Countries[client].Human)ConsiderSupport(deal);
            return true;
        }
        void ConsiderSupport(Appeal a){
            int client=a.Client;
            bool wary=Gov(client).Policy==Doctrine.Independence && !Gov(client).Crisis &&
                Priority(client,a.Helper)<5;
            bool conflict=a.Run!=null && !SupportValid(a);
            Receive(client,a.Id,!wary && !conflict && Priority(client,a.Helper)>-35);
        }
        bool SupportAction(Order o){
            if(o.Action==Act.JoinFront)return RequestFormalOrder(o);
            if(o.Action==Act.Support)return o.Avenant139c==S.Calls.Any(x=>x.Id==o.Id && x.Run?.Live==true) &&
                OfferRun(o);
            var a=S.Calls.Find(x=>x.Id==o.Id);
            return a!=null && (a.Helper==o.Who?a.Client:a.Helper)==o.Other && a.Target==o.Third &&
                a.Start==o.ConflictTurn && a.First==o.Aggressor && Manage(o.Who,o.Id,o.Action);
        }
    }
}
