using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Concert {
    // Snapshot of the native grievance vote. Only the identity and a fingerprint of
    // the demands are saved. Native ballots, territory and claims never enter the UI.
    enum RulingCause { None,Claims,Law,Other }
    sealed class RulingView {
        internal int Enforced=-1;
        internal uint Compensation;
        internal static bool ResolvedAlly(int winner,int loser,int third,int count,bool alive)=>
            alive && third>=0 && third<count && third!=winner && third!=loser;
        internal bool SameRecipient=>Enforced==-1 || Enforced==Loser;
        internal RulingCause Cause;
        internal int Pool,Opened,Winner,Loser;
        internal string Terms="",Block="";
        internal uint Supporters;
        internal bool Ready,Answered,Accepted;
    }
    enum RulingState { Open,Blocked,Posted,Uncertain,Applied }
    sealed class RulingCase {
        public int Id,Pool,Opened,Winner,Loser,Observed,Last,Completed,Posted=-1,Confirmed=-1;
        public string Terms="";
        // Each bit records the effective native outcome of a verified ally demand.
        // Old saves had no supported conversion and therefore default to zero.
        public uint Compensation;
        [Newtonsoft.Json.JsonIgnore] internal RulingCause Cause;
        public uint Supporters;
        public RulingState State;
        public bool Eligible;
        internal bool Same(RulingView v)=>v!=null && Pool==v.Pool && Opened==v.Opened && Winner==v.Winner && Loser==v.Loser;
        internal bool Matches(RulingView v)=>Same(v) && Terms.Length!=0 && Terms==v.Terms &&
            v.SameRecipient && Compensation==v.Compensation && v.Ready && !v.Answered && !v.Accepted;
        internal bool Supported(int seat)=>seat>=0 && seat<32 && (Supporters&(1u<<seat))!=0;
        internal int Loss(int observer,int turn){
            if(State!=RulingState.Applied || Confirmed<0 || turn<Confirmed || turn-Confirmed>=5 || observer==Loser)return 0;
            return observer==Winner?10:Supported(observer)?4:0;
        }
    }
    sealed class RulingNotice {
        internal RulingCause Cause;
        internal int Id,Other,Remaining,Last,Loss,Pool,Begin;
        internal bool Indemnity;
        internal bool MustReply,Blocked,Checking,Uncertain,Applied;
    }
    sealed partial class Panel {
        internal RulingNotice[] Rulings=new RulingNotice[0];
    }
    sealed partial class Records {
        public List<RulingCase> Rulings=new List<RulingCase>();
        internal static uint Others(int n,int a,int b)=>(n==32?uint.MaxValue:(1u<<n)-1)&~((1u<<a)|(1u<<b));
        internal static bool IsFingerprint(string value)=>!string.IsNullOrEmpty(value) && value.Length<=128 &&
            value.Length>=32 && value.All(c=>c>='0' && c<='9' || c>='a' && c<='f' || c>='A' && c<='F');
        void CheckRulings(){
            if(Rulings==null || Rulings.Count>Count*(Count-1)*6)
                throw new InvalidDataException("Suivi des verdicts invalide");
            var ids=new HashSet<int>();
            var votes=new HashSet<Tuple<int,int>>();
            foreach(var a in Rulings){
                if(a==null || a.Id<=0 || a.Id>Serial || !ids.Add(a.Id) || a.Pool<0 || a.Opened<0 ||
                    a.Opened>a.Observed || a.Observed>a.Last || a.Last>Turn ||
                    !votes.Add(Tuple.Create(a.Pool,a.Opened)) ||
                    a.Winner<0 || a.Winner>=Count || a.Loser<0 || a.Loser>=Count || a.Winner==a.Loser ||
                    (a.Supporters & ~Others(Count,a.Winner,a.Loser))!=0 ||
                    !Enum.IsDefined(typeof(RulingState),a.State) ||
                    a.Terms==null || a.Compensation!=0 && a.Terms=="" || !IsFingerprint(a.Terms) && !(a.State==RulingState.Blocked && a.Terms=="") ||
                    a.Completed<0 || a.Completed>2 || a.Completed>Math.Max(0,a.Last-a.Observed-1) ||
                    a.Eligible && (a.State!=RulingState.Open || a.Last<=a.Observed) ||
                    (a.Posted>=0)!=(a.Completed==2) || a.Posted< -1 ||
                    (a.State==RulingState.Posted || a.State==RulingState.Uncertain || a.State==RulingState.Applied)!=(a.Posted>=0) ||
                    a.Posted>=0 && (a.Posted-a.Observed<3 || a.Posted>a.Last) ||
                    (a.State==RulingState.Applied ? a.Confirmed<a.Posted || a.Confirmed>a.Last : a.Confirmed!=-1))
                    throw new InvalidDataException("Décision du Congrès incohérente");
            }
        }
    }
    sealed partial class Council {
        internal int RulingLoss(int observer,int loser){
            if(!W.CongressOpen || !W.Met(observer,loser))return 0;
            int loss=0;
            foreach(var a in S.Rulings)if(a.Loser==loser)loss=Math.Max(loss,a.Loss(observer,W.Turn));
            return loss;
        }
        // Every empire pair is observed on the simulation thread. A successful post
        // is not a verdict. Valid requires ticket, validation and native acceptance.
        internal bool ProcessRulings(RulingView[] views,Func<RulingCase,bool> post,Func<RulingCase,Verdict> outcome){
            if(S.Turn!=W.Turn || !S.Unchanged(S.CashSequence))return false;
            int now=W.Turn;
            bool changed=S.Rulings.RemoveAll(a=>a.State==RulingState.Applied && now-a.Confirmed>=5)>0;
            bool reliable=W.CongressOpen && views!=null && views.All(v=>v!=null && v.Pool>=0 &&
                v.Opened>=0 && v.Opened<=now && v.Winner!=v.Loser && v.Winner>=0 && v.Winner<W.Count &&
                v.Loser>=0 && v.Loser<W.Count) &&
                views.Select(v=>v.Pool).Distinct().Count()==views.Length;
            var live=new Dictionary<int,RulingView>();
            if(reliable)foreach(var v in views)if(!v.Answered && W.Active(v.Winner) && W.Active(v.Loser) &&
                W.Relation[v.Winner,v.Loser]!=7 && W.Relation[v.Loser,v.Winner]!=7)live.Add(v.Pool,v);
            foreach(var a in S.Rulings.ToArray()){
                if(a.State==RulingState.Applied)continue;
                if(a.State==RulingState.Posted){
                    var answer=outcome==null?Verdict.Missing:outcome(a);
                    if(answer==Verdict.Valid){
                        a.Confirmed=a.Last=now;a.State=RulingState.Applied;changed=true;continue;
                    }
                    if(answer!=Verdict.Wait || now>a.Posted){
                        a.State=RulingState.Uncertain;changed=true;
                    }else continue;
                }
                RulingView row;
                if(reliable && (!live.TryGetValue(a.Pool,out row) || !a.Same(row))){
                    S.Rulings.Remove(a);changed=true;continue;
                }
                if(!reliable && a.State!=RulingState.Uncertain){
                    changed|=a.State!=RulingState.Blocked;
                    a.State=RulingState.Blocked;a.Last=now;a.Eligible=false;a.Cause=RulingCause.None;
                }
            }
            if(!reliable)return changed;
            foreach(var v in live.Values.OrderBy(x=>x.Pool)){
                var a=S.Rulings.FirstOrDefault(q=>q.Pool==v.Pool && q.Opened==v.Opened);
                bool known=Records.IsFingerprint(v.Terms);
                if(a==null){
                    if(S.Serial==int.MaxValue || S.Rulings.Count>=W.Count*(W.Count-1)*6)continue;
                    a=new RulingCase{Id=++S.Serial,Pool=v.Pool,Opened=v.Opened,Winner=v.Winner,Loser=v.Loser,
                        Observed=now,Last=now,Terms=known?v.Terms:"",Compensation=known?v.Compensation:0,
                        Supporters=v.Supporters & Records.Others(W.Count,v.Winner,v.Loser)};
                    S.Rulings.Add(a);changed=true;
                }
                if(a.State==RulingState.Posted || a.State==RulingState.Uncertain || a.State==RulingState.Applied)continue;
                // Do not count the turn in which the terms first become readable.
                // A native conversion becoming a surrender (or vice versa) also
                // requires two fresh, complete turns on the identical frozen claims.
                if(known && (a.Terms=="" || a.Terms==v.Terms && a.Compensation!=v.Compensation && v.SameRecipient)){
                    a.Terms=v.Terms;a.Compensation=v.Compensation;
                    a.Last=a.Observed=now;a.Completed=0;a.Eligible=false;changed=true;
                }
                if(!W.AtPeace(v.Winner,v.Loser) || !a.Matches(v) || post==null || W.Countries[a.Loser].Human && W.User!=a.Loser){
                    var cause=!v.SameRecipient?RulingCause.Other:
                        known && a.Terms!=v.Terms?RulingCause.Claims:v.Cause;
                    changed|=a.State!=RulingState.Blocked || a.Cause!=cause;
                    a.State=RulingState.Blocked;a.Last=now;a.Eligible=false;a.Cause=cause;continue;
                }
                if(a.State==RulingState.Blocked){
                    a.Cause=RulingCause.None;a.State=RulingState.Open;changed=true;
                }
                if(a.Last==now)continue; // first observation or same-turn refresh
                bool whole=a.Eligible && now-a.Last==1;
                a.Last=now;a.State=RulingState.Open;a.Eligible=true;changed=true;
                if(!whole || ++a.Completed<2)continue;
                // Persist the attempt before crossing the native boundary. Even a
                // missing ticket or an interrupted reload can never cause a retry.
                a.Eligible=false;a.Posted=now;a.State=RulingState.Posted;
                if(!post(a))a.State=RulingState.Uncertain;
            }
            return changed;
        }
        void ShowRulings(Panel p){
            if(!W.CongressOpen)return;
            var rows=new List<RulingNotice>();
            foreach(var a in S.Rulings){
                bool actor=p.Who==a.Loser;
                if(!actor && p.Who!=a.Winner)continue;
                int other=actor?a.Winner:a.Loser;
                if(!W.Met(p.Who,other))continue;
                bool done=a.State==RulingState.Applied;
                int left=done?5-(W.Turn-a.Confirmed):Math.Max(0,2-a.Completed);
                if(done && left<=0)continue;
                int last=done?a.Confirmed+4:W.Turn+Math.Max(0,left-(a.Eligible?1:0));
                rows.Add(new RulingNotice{Id=a.Id,Pool=a.Pool,Begin=a.Opened,Other=other,MustReply=actor,Remaining=left,Last=last,
                    Blocked=a.State==RulingState.Blocked,Uncertain=a.State==RulingState.Uncertain,
                    Cause=a.Cause,Indemnity=a.Compensation!=0,
                    Checking=a.State==RulingState.Posted,Applied=done,Loss=done?10:0});
            }
            p.Rulings=rows.OrderBy(r=>r.Applied).ThenByDescending(r=>r.Id).GroupBy(r=>r.Other).Select(g=>g.First()).ToArray();
        }
    }
}
