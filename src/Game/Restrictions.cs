using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Data.Simulation;
using Math=System.Math;
namespace Concert {
    sealed partial class Native:IMarket,IFlux139i {
        static class Trade {
            internal static readonly Type controller=SimType("TradeController"),relation=SimType("ExternalTradeRelation"),
                exchange=SimType("ExternalTradeExchange"),territory=SimType("Territory");
            internal static readonly FieldInfo service=Field(Sandbox,"TradeController"),frame=Field(Sandbox,"Frame"),
                version=Field(controller,"ExternalTradeFrame"),road=Field(relation,"PathAsTerritories"),
                province=Field(territory,"Region");
            internal static readonly PropertyInfo count=Prop(road.FieldType,"Count"),entry=Prop(road.FieldType,"Item");
            internal static readonly MethodInfo get=Method(controller,"GetExternalTradeRelation",typeof(int),typeof(int)),
                account=Method(relation,"GetExternalTradeExchange",typeof(int)),
                bought=Method(exchange,"GetBoughtResourceAccessCount",typeof(ResourceType)),
                received=Method(exchange,"GetResourceAccessCount",typeof(ResourceType)),
                price=Method(controller,"GetSetupTradeBuyerCostPerResource",Major,Empire,typeof(ResourceType)),
                valid=Method(Ground.resources,"ValidateOrderSetTradeResourceAccessCount",typeof(OrderSetTradeResourceAccessCount)),
                process=Method(Ground.resources,"ProcessOrderSetTradeResourceAccessCount",typeof(OrderSetTradeResourceAccessCount));
        }
        static class Restrictions {
            internal static object Owner;
            internal static Rule[] List=new Rule[0];
        }
        internal static bool OwnsTrade(object box)=>box!=null && ReferenceEquals(box,Restrictions.Owner);
        internal static void ClearTrade(){
            ClearEmbassies();
            Restrictions.Owner=null;Restrictions.List=new Rule[0];FreightHold.Read(Restrictions.List);
        }
        static object ExchangePair(int buyer,int seller){
            var tc=Trade.service.GetValue(null);
            if(tc==null || buyer==seller)return null;
            return Trade.get.Invoke(tc,new object[]{buyer,seller});
        }
        static int[] Across(int buyer,int seller)=>Across(buyer,seller,out _);
        static int[] Across(int buyer,int seller,out bool complete){
            complete=false;
            var rel=ExchangePair(buyer,seller);if(rel==null)return new int[0];
            var entries=Trade.road.GetValue(rel);if(entries==null)return new int[0];
            int n=(int)Trade.count.GetValue(entries,null);
            complete=true;
            var zones=new HashSet<int>();
            for(int k=0;k<n;k++){
                var land=Trade.entry.GetValue(entries,new object[]{k});
                if(land==null){complete=false;continue;}
                var region=Entity(Trade.province.GetValue(land));if(region==null){complete=false;continue;}
                var settlement=Entity(Field(region.GetType(),"Settlement").GetValue(region));if(settlement==null)continue;
                var owner=Entity(Ground.land.GetValue(settlement));if(owner==null){complete=false;continue;}
                int i=(int)index.GetValue(owner);
                if(i!=buyer && i!=seller && i>=0)zones.Add(i);
            }
            return zones.ToArray();
        }
        public int[] Path(int buyer,int seller){return Across(buyer,seller);}
        public bool? Traverse139i(int buyer,int seller,int empire){
            try{
                var zones=Across(buyer,seller,out bool complete);
                if(zones.Contains(empire))return true;
                return complete?(bool?)false:null;
            }catch(TargetInvocationException){return null;}
        }
        public bool? Activite139i(int buyer,int seller,int categories,int product){
            try{
                var pair=ExchangePair(buyer,seller);if(pair==null)return null;
                var data=Trade.account.Invoke(pair,new object[]{buyer});if(data==null)return null;
                var def=(ResourceDefinition[])Ground.definitions.GetValue(null);
                if(def==null)return null;
                bool lu=false;
                for(int i=0;i<Math.Min(64,def.Length);i++){
                    if(ReferenceEquals(def[i],null) || product>=0 && product!=i)continue;
                    int kind=Category(i);
                    if((kind!=1 && kind!=2) || (kind&categories)==0)continue;
                    lu=true;
                    var args=new object[]{(ResourceType)i};
                    if(((FixedPoint)Trade.bought.Invoke(data,args)).Raw>0 ||
                        ((FixedPoint)Trade.received.Invoke(data,args)).Raw>0)return true;
                }
                return lu?(bool?)false:null;
            }catch(TargetInvocationException){return null;}
        }
        Product[] products;
        public Product[] Products(){
            if(products!=null)return products;
            var def=(ResourceDefinition[])Ground.definitions.GetValue(null);
            var list=new List<Product>();
            for(int i=0;def!=null && i<Math.Min(64,def.Length);i++){
                if(ReferenceEquals(def[i],null))continue;
                int kind=Category(i);
                if(kind==1 || kind==2)list.Add(new Product{Id=i,Title=ResourceName(i),Category=kind});
            }
            return products=list.OrderByDescending(g=>g.Category).ThenBy(g=>g.Id).ToArray();
        }
        static int Quantity(MethodInfo read,object exchange,int resource){
            return Math.Max(0,((FixedPoint)read.Invoke(exchange,new object[]{(ResourceType)resource})).Raw/1000);
        }
        public Freight[] Exchange(int buyer,int seller){
            var pair=ExchangePair(buyer,seller);if(pair==null)return new Freight[0];
            var data=Trade.account.Invoke(pair,new object[]{buyer});if(data==null)return new Freight[0];
            var rows=new List<Freight>();
            foreach(var good in Products()){
                int b=Quantity(Trade.bought,data,good.Id),d=Quantity(Trade.received,data,good.Id);
                if(b==0 && d==0)continue;
                int cost=b==0?0:((FixedPoint)Trade.price.Invoke(Trade.service.GetValue(null),
                    new object[]{At(buyer),At(seller),(ResourceType)good.Id})).Raw;
                rows.Add(new Freight{Buyer=buyer,Seller=seller,Resource=good.Id,Category=good.Category,
                    Bought=b,Delivered=d,UnitCostRaw=Math.Max(0,cost),Supply=Math.Max(0,Supply(buyer,good.Id)/1000)});
            }
            return rows.ToArray();
        }
        public bool Cancel(int buyer,int seller,int resource,int amount){
            if(!MainTurn(sandbox) || !ReferenceEquals(sandbox,Current) || Online(sandbox) || resource<0 || resource>=64 || amount<=0)return false;
            var pair=ExchangePair(buyer,seller);if(pair==null)return false;
            var data=Trade.account.Invoke(pair,new object[]{buyer});
            if(data==null || Quantity(Trade.bought,data,resource)!=amount)return false;
            var office=Ground.resource.GetValue(At(buyer));
            var order=new OrderSetTradeResourceAccessCount{OtherEmpireIndex=seller,ResourceType=(ResourceType)resource,Value=0};
            if(!(bool)Trade.valid.Invoke(office,new object[]{order}))return false;
            Changed=true;
            Trade.process.Invoke(office,new object[]{order});
            SimulationController.RefreshAll();
            return Quantity(Trade.bought,data,resource)==0;
        }
        public void UpdateTrade(Rule[] rules){
            if(!CanPublish144())return;
            bool same=ReferenceEquals(Restrictions.Owner,sandbox) && Restrictions.List.Length==rules.Length &&
                rules.Zip(Restrictions.List,(a,b)=>a.Id==b.Id && a.Issued==b.Issued && a.Until==b.Until &&
                    a.Mask==b.Mask && a.Target==b.Target && a.Issuer==b.Issuer && a.Product==b.Product && a.Kind==b.Kind).All(x=>x);
            bool active=Restrictions.List.Length>0 || rules.Length>0;
            var prior=ReferenceEquals(Restrictions.Owner,sandbox)?Restrictions.List:new Rule[0];
            Restrictions.Owner=sandbox;Restrictions.List=rules;
            if(same || !active)return;
            RefreshEmbassies(rules);
            if(!CanPublish144())return;
            RefreshTradeHold(prior,rules);
            if(!CanPublish144())return;
            ApplyFreight(prior,rules);
            if(!CanPublish144())return;
            object tc=Trade.service.GetValue(null);
            if(tc!=null)Trade.version.SetValue(tc,Trade.frame.GetValue(null));
            if(CanPublish144())sync.SetValue(sandbox,true);
        }
        static bool TradeParties(object buyer,object seller,out int actor,out int target,out int turn){
            actor=target=turn=-1;
            if(Restrictions.List.Length==0 || buyer==null || seller==null)return false;
            object box=Restrictions.Owner;
            if(box==null || !ReferenceEquals(box,Current) || !OnThread(box) || Online(box))return false;
            actor=(int)index.GetValue(buyer);target=(int)index.GetValue(seller);
            if(actor<0 || target<0 || actor>=Size(box) || target>=Size(box))return false;
            turn=Turn(box);
            return true;
        }
        internal static bool Prohibited(object buyer,object seller,int category,int resource,bool group){
            int actor,target,turn;
            if(!TradeParties(buyer,seller,out actor,out target,out turn))return false;
            var list=Restrictions.List;
            if(ConventionHold.Applies(list,turn,actor,target))return true;
            if(category==0 && resource>=0)category=Category(resource);
            foreach(var r in list)if(r.Effective(turn) && r.Applies(actor,target,category,resource,group,Across))return true;
            return false;
        }
        // An order may have passed validation before the collective vote closed.
        // Reject new purchases before either treasury or the exchange is written.
        internal static bool AllowTradeOrder(object controller,object buyer,object seller,ResourceType resource,int desired,bool group){
            if(!group && desired<=0)return true;
            int actor,target,turn;
            if(!TradeParties(buyer,seller,out actor,out target,out turn) ||
                !ReferenceEquals(controller,Trade.service.GetValue(null)) ||
                !ConventionHold.Applies(Restrictions.List,turn,actor,target))return true;
            if(group)return false;
            var pair=ExchangePair(actor,target);
            var account=pair==null?null:Trade.account.Invoke(pair,new object[]{actor});
            if(account==null)return false;
            int bought=((FixedPoint)Trade.bought.Invoke(account,new object[]{resource})).Raw;
            return !DeliveryHolds.Increase(desired,bought);
        }
    }
    public sealed partial class Plugin {
        void HookTrade(){
            Type trade=Native.SimType("TradeController"),major=Native.SimType("MajorEmpire"),empire=Native.SimType("Empire");
            Hook(trade,"HasDiplomaticAbilityToTradeResourceCategory",new[]{major,empire,typeof(ResourceCategory)},null,nameof(FilterCategory));
            Hook(trade,"GetIncreaseTradeFailureFlags",new[]{major,empire,typeof(ResourceType),typeof(FixedPoint)},null,nameof(FilterProduct));
            Hook(trade,"GetBuyAllAccessesFailureFlags",new[]{major,empire,typeof(ResourceCategory)},null,nameof(FilterBulk));
            Hook(trade,"OrderSetTradeResourceAccessCountFor",new[]{major,empire,typeof(ResourceType),typeof(int)},nameof(AllowTradeChange),null);
            Hook(trade,"OrderBuyAllTradeResourceAccessesFor",new[]{major,empire,typeof(ResourceCategory)},nameof(AllowTradeBulk),null);
        }
        static bool AllowTradeChange(object __instance,object __0,object __1,ResourceType __2,int __3){
            return Native.AllowTradeOrder(__instance,__0,__1,__2,__3,false);
        }
        static bool AllowTradeBulk(object __instance,object __0,object __1){
            return Native.AllowTradeOrder(__instance,__0,__1,default(ResourceType),0,true);
        }
        static void FilterCategory(object __0,object __1,ResourceCategory __2,ref bool __result){
            if(__result && Native.Prohibited(__0,__1,(int)__2,-1,false))__result=false;
        }
        static void FilterProduct(object __0,object __1,ResourceType __2, ref TradeFailureFlags __result){
            if(__result==TradeFailureFlags.None && Native.Prohibited(__0,__1,0,(int)__2,false))__result=TradeFailureFlags.NoTradePermission;
        }
        static void FilterBulk(object __0,object __1,ResourceCategory __2,ref TradeFailureFlags __result){
            if(__result==TradeFailureFlags.None && Native.Prohibited(__0,__1,(int)__2,-1,true))__result=TradeFailureFlags.NoTradePermission;
        }
    }
}
