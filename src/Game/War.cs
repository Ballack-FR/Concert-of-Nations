using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Sandbox;
using Amplitude.Mercury.Data.Simulation;
using Math=System.Math;
namespace Concert {
    sealed partial class Native:IIntervention,IWarOrders {
        static class Affairs {
            internal static readonly Type war=SimType("DiplomaticState_War");
            internal static readonly FieldInfo live=Field(Relation,"DiplomaticState"),details=Field(war,"WarInfo"),
                foreign=Field(Major,"DepartmentOfForeignAffairs"),strength=Field(Major,"MilitaryForceCount");
            internal static readonly MethodInfo flags=Method(foreign.FieldType,"GetDiplomaticActionFailureFlags",typeof(int),typeof(DiplomaticAction));
        }
        static Front WarFront(object row){
            object state=Affairs.live.GetValue(row);
            if(!Affairs.war.IsInstanceOfType(state))return null;
            var w=(DiplomaticWarInfo)Affairs.details.GetValue(state);
            return new Front{Start=w.StartingTurn,First=w.InitiatorEmpire};
        }
        public string Refusal(int actor,int target){
            if(actor==target || actor<0 || target<0 || actor>=Count || target>=Count || !MainTurn(sandbox) ||
                Online(sandbox) || !ReferenceEquals(sandbox,Current))return "Action indisponible";
            var flags=(DiplomaticActionFailureFlags)Affairs.flags.Invoke(Affairs.foreign.GetValue(At(actor)),
                new object[]{target,DiplomaticAction.DeclareFormalWar});
            if(flags==DiplomaticActionFailureFlags.None)return "";
            if((flags&(DiplomaticActionFailureFlags.NotEnoughWarScore|DiplomaticActionFailureFlags.BelowFormalWarMoralThreshold))!=0)
                return "Soutien de guerre insuffisant";
            return "Déclaration formelle indisponible dans Relations";
        }
        sealed class Dispatch {
            public object Owner;
            public OrderDiplomaticAction Request;
            public Appeal Mission;
            public Tension Plan;
            public bool FromPlayer;
            public bool Completed {
                get{return Plan!=null ? Ticket.IsDone && Plan.State!=Escalation.Posted : Mission.ForgetTicket(Ticket.IsDone);}
            }
            public PostOrderTicket Ticket;
        }
        static readonly Dictionary<uint,Dispatch> commands=new Dictionary<uint,Dispatch>();
        internal static bool PostedWar144(OrderDiplomaticAction order){
            lock(commands)return commands.Values.Any(o=>ReferenceEquals(o.Request,order));
        }
        internal static void ClearOrders(){lock(commands)commands.Clear();}
        public uint Send(Appeal call){
            return PostFormal(call.Helper,call.Target,call,null);
        }
        public uint SendDeclaration(Tension plan){
            return CheckClaim(plan)?PostFormal(plan.Actor,plan.Target,null,plan):0;
        }
        uint PostFormal(int actor,int target,Appeal call,Tension plan){
            if(!string.IsNullOrEmpty(Refusal(actor,target)))return 0;
            bool player=(bool)human.GetValue(At(actor),null);
            if(player!=(Local(sandbox)==actor) || player && plan!=null)return 0;
            var order=new OrderDiplomaticAction{OtherEmpireIndex=target,DiplomaticAction=DiplomaticAction.DeclareFormalWar};
            var ticket=SandboxManager.PostAndTrackOrder(order,actor);
            if(ticket==null)return 0;
            uint id=((IBillet)order).TicketNumber;
            lock(commands)commands[id]=new Dispatch{Request=order,Owner=sandbox,Mission=call,Plan=plan,FromPlayer=player,Ticket=ticket};
            return id;
        }
        public Verdict Status(uint id){
            Dispatch order;
            lock(commands){
                if(!commands.TryGetValue(id,out order) || !ReferenceEquals(order.Owner,sandbox))return Verdict.Missing;
                if(!order.Ticket.IsDone)return Verdict.Wait;
                if(order.Ticket.Result==PostOrderResponse.Valid)return Verdict.Valid;
                commands.Remove(id);return Verdict.Refused;
            }
        }
        internal static void ReleaseCompleted(){
            lock(commands){
                foreach(var k in commands.Keys.Where(k=>commands[k].Completed).ToArray())commands.Remove(k);
            }
        }
        internal static bool StillAuthorized(OrderDiplomaticAction order,Records records,bool initiatives){
            if(order==null)return true;
            var billet=(IBillet)order;
            Dispatch d;
            lock(commands)if(!commands.TryGetValue(billet.TicketNumber,out d))return true;
            if(records==null || !ReferenceEquals(Current,d.Owner) || Online(d.Owner) || !OnThread(d.Owner) ||
                order.DiplomaticAction!=DiplomaticAction.DeclareFormalWar)return false;
            if(d.Plan!=null){
                if(!initiatives || order.OtherEmpireIndex!=d.Plan.Target || billet.TargetEmpireIndex!=d.Plan.Actor)return false;
                var reader=new Native(d.Owner);
                if(!reader.CheckClaim(d.Plan))return false;
                // The player or the game can change the situation while an order is queued.
                // Re-read the live frame without running the turn or touching its accounts.
                var latest=reader.Inspect(Turn(d.Owner));
                return new Council(records,latest).PermitDeclaration(d.Plan,billet.TicketNumber);
            }
            var a=d.Mission;
            if(a==null || !MainTurn(d.Owner) || order.OtherEmpireIndex!=a.Target ||
               billet.TargetEmpireIndex!=a.Helper || d.FromPlayer!=(Local(d.Owner)==a.Helper))return false;
            var world=new Native(d.Owner).Inspect(Turn(d.Owner));
            return new Council(records,world).PermitIntervention(a,billet.TicketNumber,d.FromPlayer);
        }
    }
    public sealed partial class Plugin {
        int eventQueued;
        bool waitingOrder;
        void HookWars(){
            var war=Native.SimType("DiplomaticState_War");
            Hook(war,"OnBegin",new[]{typeof(int)},null,nameof(DiplomaticEvent));
            Hook(war,"OnEnd",Type.EmptyTypes,null,nameof(DiplomaticEvent));
            Hook(Native.SimType("DepartmentOfForeignAffairs"),"ValidateOrderDiplomaticAction",new[]{typeof(OrderDiplomaticAction)},null,nameof(ValidateIntervention));
        }
        static void DiplomaticEvent(){
            var p=live;
            if(!ReferenceEquals(p,null) && Solo144(p.owner))Interlocked.Exchange(ref p.eventQueued,1);
        }
        static void ValidateIntervention(OrderDiplomaticAction __0,ref bool __result){
            var p=live;
            if(ReferenceEquals(p,null))return;
            if(!Solo144(p.owner)){
                // Un numéro de billet peut être réutilisé. Seul l'objet d'origine fait foi.
                if(__result && __0!=null){
                    if(Native.PostedWar144(__0))__result=false;
                    else lock(p.rulingOrders)
                        if(p.rulingOrders.Values.Any(o=>ReferenceEquals(o.Request,__0)))__result=false;
                }
                return;
            }
            if(!__result){p.EndNativeReply(__0);return;}
            try{if(!p.ValidateRuling(__0) || !Native.StillAuthorized(__0,p.fault==null?p.state:null,p.allowMilitaryInitiatives))__result=false;}
            catch(Exception e){__result=false;p.Logger.LogWarning("Ordre diplomatique annulé • "+e.Message);}
            if(!__result)p.EndNativeReply(__0);
        }
    }
}
