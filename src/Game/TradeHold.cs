using System;
using System.Collections.Generic;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury.Interop;

namespace Concert {
    sealed partial class Native {
        // The game serializes descriptor names and reconstructs their providers
        // on load. Only detach the active exchange's providers, never its name,
        // bought quantities, path, interception flags or native road status.
        sealed class RoadEffects {
            internal static readonly FieldInfo left=Field(Trade.relation,"LeftEmpireIndex"),
                right=Field(Trade.relation,"RightEmpireIndex"),status=Field(Trade.relation,"tradeRoadStatus");
            internal static readonly StaticString active=(StaticString)Field(Trade.relation,"activeTradeDescriptorName").GetValue(null);
            internal readonly object Owner;
            internal readonly TradeHold16<BaseSimulationEntity> Book=new TradeHold16<BaseSimulationEntity>();
            internal readonly HashSet<object> Roads=new HashSet<object>();
            internal RoadEffects(object owner){Owner=owner;}
            internal bool CurrentWorld()=>ReferenceEquals(Owner,Restrictions.Owner) && OnThread(Owner) &&
                ReferenceEquals(Owner,Current) && !Online(Owner);
            internal static bool Active(object road)=>(TradeRoadStatus)status.GetValue(road)==TradeRoadStatus.Active;
            internal static BaseSimulationEntity Exchange(object road,int buyer)=>
                Trade.account.Invoke(road,new object[]{buyer}) as BaseSimulationEntity;
            static void Traverse(BaseSimulationEntity account,bool stop){
                int descriptor=SimulationController.FindCompiledDescriptorIndex(active);
                if(descriptor<0)throw new InvalidOperationException("Descripteur commercial introuvable");
                Navigator.StartTraversal(account,descriptor,stop?Navigator.NavigatorOperation.Remove:Navigator.NavigatorOperation.Add);
            }
            internal void Sync(object road,bool allowHold){
                if(road==null || !CurrentWorld())return;
                int a=(int)left.GetValue(road),b=(int)right.GetValue(road);
                if(a<0 || b<0 || a==b || a>=Size(Owner) || b>=Size(Owner) ||
                   !ReferenceEquals(road,ExchangePair(a,b)))return;
                bool stop=allowHold && AgreementHeld(a,b);
                if(!stop && !Roads.Contains(road))return;
                var forward=Exchange(road,a);
                var reverse=Exchange(road,b);
                if(forward==null || reverse==null || ReferenceEquals(forward,reverse))return;
                bool activeRoad=Active(road);
                if(activeRoad && (!forward.ContainsDescriptor(active) || !reverse.ContainsDescriptor(active)))return;
                if(stop && activeRoad)Roads.Add(road);
                if(stop){
                    Book.Update(forward,activeRoad,true,Traverse);
                    Book.Update(reverse,activeRoad,true,Traverse);
                }else{
                    // Finish each independent restoration even if its peer faulted.
                    // The book never retries an account whose last change is uncertain.
                    try{Book.Update(forward,activeRoad,false,Traverse);}
                    finally{Book.Update(reverse,activeRoad,false,Traverse);}
                }
                if(!stop || !activeRoad)Roads.Remove(road);
            }
        }
        static volatile RoadEffects routeEffects;
        internal static bool TradeRoadHeld(object relation,int buyer){
            if(relation==null || !RoadEffects.Active(relation))return true;
            var current=routeEffects;
            if(current==null || !current.CurrentWorld() || !current.Roads.Contains(relation))return false;
            return current.Book.Held(RoadEffects.Exchange(relation,buyer),true);
        }
        void RefreshTradeHold(Rule[] previous,Rule[] next){
            var current=routeEffects;
            if(current==null || !ReferenceEquals(current.Owner,sandbox)){
                if(!Array.Exists(next,r=>r.Id<0 && r.Mask==3))return;
                current=new RoadEffects(sandbox);
                routeEffects=current;
            }
            if(!current.CurrentWorld())return;
            foreach(var road in new List<object>(current.Roads))current.Sync(road,true);
            bool any=false;
            foreach(var rule in next){
                if(rule.Id>=0 || rule.Mask!=3 || !AgreementHeld(rule.Issuer,rule.Target))continue;
                any=true;
                var road=ExchangePair(rule.Issuer,rule.Target);
                if(road!=null && !current.Roads.Contains(road))current.Sync(road,true);
            }
            if(!any && current.Roads.Count==0)routeEffects=null;
        }
        internal static void ChangeTradeHold(object road,bool after){
            var current=routeEffects;
            if(current==null)return;
            try{current.Sync(road,after);}
            catch(Exception e){Plugin.RoadEffectError(e);}
        }
        internal static void ClearTradeHold(){
            var current=routeEffects;
            routeEffects=null;
            if(current==null)return;
            try{
                if(!current.CurrentWorld())return;
                foreach(var road in new List<object>(current.Roads)){
                    try{current.Sync(road,false);}
                    catch(Exception error){Plugin.RoadEffectError(error);}
                }
            }catch(Exception e){Plugin.RoadEffectError(e);}
        }
    }

    public sealed partial class Plugin {
        internal static void RoadEffectError(Exception e){
            var p=live;
            if(!ReferenceEquals(p,null))p.Block("effets des routes commerciales",e);
        }
        void HookTradeHold(){
            var relation=Native.SimType("ExternalTradeRelation");
            // Before the game removes an active descriptor its traversal must
            // be balanced. Native suspension, destruction and restart still run.
            Hook(relation,"ChangeTradeRoadStatus",new[]{typeof(TradeRoadStatus)},
                nameof(ReleaseRoadEffects),nameof(ReviewRoadEffects));
            Hook(Native.SimType("TradeController"),"ReleaseExternalTradeRelation",
                new[]{relation},nameof(ReleasingRoad),null);
        }
        static void ReleaseRoadEffects(object __instance)=>Native.ChangeTradeHold(__instance,false);
        static void ReviewRoadEffects(object __instance)=>Native.ChangeTradeHold(__instance,true);
        static void ReleasingRoad(object __0)=>Native.ChangeTradeHold(__0,false);
    }
}
