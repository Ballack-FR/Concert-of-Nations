using System;
using System.Collections.Generic;
using System.Linq;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Sandbox;
using Amplitude.Mercury.Data.Simulation;
namespace Concert {
    sealed partial class Native {
        internal bool CanSendRuling(Records state,RulingCase vote,int seat,bool fromPlayer){
            if(state==null || vote==null || !MainTurn(sandbox) || !ReferenceEquals(sandbox,Current) || Online(sandbox) ||
               Local(sandbox)!=seat || Id(sandbox)!=state.Game || state.Count!=Count || state.Turn!=Turn(sandbox) ||
               !state.Unchanged(state.CashSequence) || vote.Posted!=state.Turn || vote.State!=RulingState.Posted ||
               !state.Rulings.Contains(vote) || fromPlayer!=(vote.Loser==seat) ||
               fromPlayer!=(bool)human.GetValue(At(vote.Loser),null) || ReadSession().Congress!=CongressPhase.Open)return false;
            var rows=ReadRulings();
            return rows!=null && rows.Count(v=>v.Pool==vote.Pool)==1 && rows.Any(vote.Matches);
        }
    }

    public sealed partial class Plugin {
        // The game assigns ticket numbers before enqueueing, then validates and
        // processes the order on the sandbox thread. Tickets are never serialized.
        sealed class RulingOrder {
            internal OrderDiplomaticAction Request;
            internal object Owner;
            internal int Seat;
            internal bool FromPlayer,Validated,Processed,Confirmed;
            internal RulingCase Vote;
            internal PostOrderTicket Ticket;
        }
        readonly Dictionary<uint,RulingOrder> rulingOrders=new Dictionary<uint,RulingOrder>();
        // Keep native choices pending until validation refuses them or processing
        // ends. Wall-clock time does not measure time in the simulation queue.
        sealed class NativeChoice {
            internal OrderDiplomaticAction Order;
            internal int From,To;
            internal uint Number;
        }
        readonly List<NativeChoice> pendingChoices=new List<NativeChoice>();
        bool rulingHooks,rulingReadFailed;
        [ThreadStatic] static RulingOrder postingRuling;
        void HookRulings(){
            try{
                var department=Native.SimType("DepartmentOfForeignAffairs");
                Hook(department,"ProcessOrderDiplomaticAction",new[]{typeof(OrderDiplomaticAction)},null,nameof(FinishedRuling));
                Hook(Native.SimType("SimulationEvent_InternationalCrisisVoteEnded"),"Raise",
                    new[]{typeof(object),typeof(InternationalCrisisVoteInfo).MakeByRefType()},null,nameof(DiplomaticEvent));
                var controller=Type.GetType("Amplitude.Mercury.Sandbox.PostOrderController, Amplitude.Mercury.Firstpass",true);
                Hook(controller,"PostOrderInternal",new[]{typeof(Amplitude.Mercury.Interop.Order),typeof(int)},nameof(WatchNativeReply),null);
                rulingHooks=true;
            }catch(Exception e){Logger.LogWarning("CONCERT CONGRÈS • délai désactivé • "+e.GetBaseException().Message);}
        }
        void ClearRulings(){
            lock(rulingOrders){rulingOrders.Clear();pendingChoices.Clear();}
            rulingReadFailed=false;
        }
        // The native controller has already allocated the ticket at this point,
        // but has not yet enqueued the order. Only our own order can be vetoed.
        static bool WatchNativeReply(object __0,int __1){
            var p=live;var o=__0 as OrderDiplomaticAction;
            if(o==null)return true;
            var mine=postingRuling;
            if(mine!=null && ReferenceEquals(mine.Request,o)){
                if(ReferenceEquals(p,null) || !Solo144(p.owner) || __1!=mine.Vote.Loser || o.OtherEmpireIndex!=mine.Vote.Winner ||
                   o.DiplomaticAction!=DiplomaticAction.AcceptDemands)return false;
                uint number=((IBillet)o).TicketNumber;
                lock(p.rulingOrders){
                    if(number==0 || p.rulingOrders.ContainsKey(number) || p.PendingReply(__1,o.OtherEmpireIndex))return false;
                    p.rulingOrders.Add(number,mine);
                }
                return true;
            }
            if(ReferenceEquals(p,null) || !p.rulingHooks || !Solo144(p.owner) || __1<0 || __1>=32 || o.OtherEmpireIndex<0 || o.OtherEmpireIndex>=32 ||
               o.DiplomaticAction!=DiplomaticAction.AcceptDemands && o.DiplomaticAction!=DiplomaticAction.DeclareSurpriseWar &&
               o.DiplomaticAction!=DiplomaticAction.DeclareFormalWar)return true;
            lock(p.rulingOrders)p.pendingChoices.Add(new NativeChoice{From=__1,To=o.OtherEmpireIndex,Order=o,Number=((IBillet)o).TicketNumber});
            return true;
        }
        void EndNativeReply(OrderDiplomaticAction order){
            if(order==null)return;
            var billet=(IBillet)order;
            lock(rulingOrders){
                int i=pendingChoices.FindIndex(n=>ReferenceEquals(n.Order,order));
                if(i<0)i=pendingChoices.FindIndex(n=>n.From==billet.TargetEmpireIndex && n.To==order.OtherEmpireIndex &&
                    n.Order.DiplomaticAction==order.DiplomaticAction && n.Number==billet.TicketNumber);
                if(i>=0)pendingChoices.RemoveAt(i);
            }
        }
        bool PendingReply(int from,int to){
            lock(rulingOrders)return pendingChoices.Exists(n=>n.From==from && n.To==to);
        }
        bool SendRuling(Native bank,Frame world,RulingCase vote){
            var order=new OrderDiplomaticAction{OtherEmpireIndex=vote.Winner,DiplomaticAction=DiplomaticAction.AcceptDemands};
            try{
                int seat=world.User;bool player=world.Countries[vote.Loser].Human;
                if(!rulingHooks || fault!=null || PendingReply(vote.Loser,vote.Winner) ||
                   !bank.CanSendRuling(state,vote,seat,player))return false;
                var entry=new RulingOrder{Owner=owner,Seat=seat,FromPlayer=player,Vote=vote,Request=order};
                postingRuling=entry;
                var ticket=SandboxManager.PostAndTrackOrder(order,vote.Loser);
                uint number=((IBillet)order).TicketNumber;
                lock(rulingOrders){
                    RulingOrder registered;
                    if(ticket==null || number==0 || !rulingOrders.TryGetValue(number,out registered) ||
                       !ReferenceEquals(registered,entry))return false;
                    entry.Ticket=ticket;
                }
                Logger.LogInfo("CONCERT CONGRÈS • ordre soumis • dossier "+vote.Id+" • tour "+world.Turn);
                return true;
            }catch(Exception e){
                Logger.LogWarning("CONCERT CONGRÈS • envoi incertain, sans réessai • "+e.GetBaseException().Message);
                return false;
            }finally{postingRuling=null;}
        }
        // This is an additional veto only for Concert's own ticket. Never turn
        // a native refusal into an authorization.
        bool ValidateRuling(OrderDiplomaticAction order){
            if(order==null || order.DiplomaticAction!=DiplomaticAction.AcceptDemands)return true;
            var billet=(IBillet)order;
            RulingOrder entry;
            lock(rulingOrders)if(!rulingOrders.TryGetValue(billet.TicketNumber,out entry))return true;
            var vote=entry.Vote;
            if(entry.Ticket==null || fault!=null || !rulingHooks || entry.Processed || !ReferenceEquals(entry.Owner,Native.Current) ||
               !ReferenceEquals(entry.Owner,owner) || !Native.MainTurn(entry.Owner) ||
               billet.TargetEmpireIndex!=vote.Loser || order.OtherEmpireIndex!=vote.Winner ||
               PendingReply(vote.Loser,vote.Winner))return false;
            entry.Validated=new Native(entry.Owner).CanSendRuling(state,vote,entry.Seat,entry.FromPlayer);
            return entry.Validated;
        }
        static void FinishedRuling(OrderDiplomaticAction __0){
            var p=live;
            if(ReferenceEquals(p,null) || __0==null || !p.rulingHooks || !Solo144(p.owner))return;
            p.EndNativeReply(__0);
            if(__0.DiplomaticAction==DiplomaticAction.DeclareSurpriseWar){DiplomaticEvent();return;}
            if(__0.DiplomaticAction!=DiplomaticAction.AcceptDemands)return;
            DiplomaticEvent();
            try{
                var billet=(IBillet)__0;
                RulingOrder entry;
                lock(p.rulingOrders)if(!p.rulingOrders.TryGetValue(billet.TicketNumber,out entry))return;
                var a=entry.Vote;
                if(!entry.Validated || entry.Processed || billet.TargetEmpireIndex!=a.Loser || __0.OtherEmpireIndex!=a.Winner ||
                   !ReferenceEquals(entry.Owner,p.owner) || !ReferenceEquals(entry.Owner,Native.Current) ||
                   !Native.MainTurn(entry.Owner) || Native.Online(entry.Owner))return;
                entry.Processed=true;
                var rows=new Native(entry.Owner).ReadRulings();
                entry.Confirmed=rows!=null && rows.Any(v=>a.Same(v) && v.Answered && v.Accepted);
            }catch(Exception e){p.Logger.LogWarning("CONCERT CONGRÈS • confirmation indisponible • "+e.GetBaseException().Message);}
        }
        Verdict RulingResult(RulingCase vote){
            lock(rulingOrders){
                var item=rulingOrders.FirstOrDefault(e=>ReferenceEquals(e.Value.Vote,vote));
                var entry=item.Value;
                if(entry==null || entry.Ticket==null || !ReferenceEquals(owner,entry.Owner))return Verdict.Missing;
                if(!entry.Ticket.IsDone)return Verdict.Wait;
                rulingOrders.Remove(item.Key);
                return entry.Validated && entry.Processed && entry.Confirmed && entry.Ticket.Result==PostOrderResponse.Valid
                    ? Verdict.Valid:Verdict.Refused;
            }
        }
        bool FollowRulings(Council c,Native bank){
            if(!rulingHooks)return false;
            int now=c.W.Turn;
            RulingView[] views=null;
            if(c.W.CongressOpen){
                try{views=bank.ReadRulings();}
                catch(Exception e){
                    if(!rulingReadFailed)Logger.LogWarning("CONCERT CONGRÈS • "+e.GetBaseException().Message);
                }
                if(views==null && !rulingReadFailed)Logger.LogWarning("CONCERT CONGRÈS • état indisponible, délai suspendu");
                rulingReadFailed=views==null;
            }
            if(views!=null)foreach(var v in views)if(PendingReply(v.Loser,v.Winner)){
                v.Ready=false;v.Cause=RulingCause.Other;v.Block="Décision en cours";
            }
            bool changed=c.ProcessRulings(views,v=>SendRuling(bank,c.W,v),RulingResult);
            lock(rulingOrders){
                foreach(var id in rulingOrders.Where(e=>e.Value.Ticket!=null && e.Value.Ticket.IsDone && e.Value.Vote.State!=RulingState.Posted)
                    .Select(x=>x.Key).ToArray())rulingOrders.Remove(id);
            }
            if(changed || now!=loggedTurn)foreach(var a in state.Rulings){
                var v=views?.FirstOrDefault(a.Same);
                Logger.LogInfo("CONCERT CONGRÈS • tour "+now+" • dossier "+a.Id+" • scrutin "+a.Pool+" • "+a.Loser+
                    " vers "+a.Winner+" • "+a.State+" • tours complets "+a.Completed+
                    (v!=null && v.Enforced==a.Loser?" • sommation concordante":"")+
                    (a.Compensation!=0?" • indemnité native possible":"")+
                    (a.State==RulingState.Blocked && v!=null?" • "+(a.Terms!="" && v.Terms!="" && a.Terms!=v.Terms?"Exigences modifiées":v.Block):""));
            }
            return changed;
        }
    }
}
