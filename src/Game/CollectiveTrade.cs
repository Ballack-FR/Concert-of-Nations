using System;
using System.Collections.Generic;
using System.Linq;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury.Data.Simulation;
namespace Concert {
    sealed partial class Native {
        // Only the effective stock is adjusted. The purchased quantity and the
        // commercial relation are never written, sold, refunded or reconstructed.
        static class FreightHold {
            internal static readonly System.Reflection.MethodInfo imported=Method(Empire,"GetBoughtResourceAccessCount",typeof(ResourceType));
            internal static readonly System.Reflection.MethodInfo exact=Method(typeof(FixedPoint),"FixedPointFromRawValue",typeof(int));
            internal static Dictionary<int,List<Rule>> byBuyer=new Dictionary<int,List<Rule>>();
            internal static void Read(Rule[] rules){byBuyer=DeliveryHolds.ByBuyer(rules);}
        }
        internal static void HoldImports(object agency,ResourceType resource,ref FixedPoint total){
            object box=Restrictions.Owner;
            if(box==null || Restrictions.List.Length==0 || !ReferenceEquals(box,Current) || !OnThread(box) ||
                Online(box) || total.Raw<=0 || FreightHold.byBuyer.Count==0)return;
            object empire=Ground.affiliation.GetValue(agency);
            if(empire==null || !Major.IsInstanceOfType(empire))return;
            int actor=(int)index.GetValue(empire),turn=Turn(box);
            List<Rule> group;
            if(!FreightHold.byBuyer.TryGetValue(actor,out group))return;
            int category=Category((int)resource);
            if(category!=1 && category!=2)return;
            long full=0,limited=0;int last=-1;
            foreach(var r in group){
                if(!DeliveryHolds.Take(r,turn,category,ref last))continue;
                var pair=ExchangePair(actor,r.Target);
                // Inactive exchanges already contribute nothing to the buyer's
                // aggregate. A second subtraction would consume a third party's imports.
                if(pair==null || TradeRoadHeld(pair,actor))continue;
                var account=Trade.account.Invoke(pair,new object[]{actor});
                if(account==null)continue;
                var args=new object[]{resource};
                int delivered=((FixedPoint)Trade.received.Invoke(account,args)).Raw;
                if(r.Mask==3)full+=DeliveryHolds.Held(3,0,delivered);
                else limited+=DeliveryHolds.Held(2,((FixedPoint)Trade.bought.Invoke(account,args)).Raw,delivered);
            }
            if(full==0 && limited==0)return;
            int imported=((FixedPoint)FreightHold.imported.Invoke(empire,new object[]{resource})).Raw;
            int left=DeliveryHolds.RemainingRaw(total.Raw,imported,full,limited);
            if(left!=total.Raw)total=(FixedPoint)FreightHold.exact.Invoke(null,new object[]{left});
        }
        void ApplyFreight(Rule[] previous,Rule[] next){
            if(!previous.Any(r=>r.Id<0) && !next.Any(r=>r.Id<0))return;
            var before=FreightHold.byBuyer;
            FreightHold.Read(next);
            var touched=before.Keys.Union(FreightHold.byBuyer.Keys).ToArray();
            foreach(int i in touched){
                if(i<0 || i>=Count || !(bool)alive.GetValue(At(i)))continue;
                foreach(var product in Products())RefreshAccess(i,product.Id);
            }
            SimulationController.RefreshAll();
        }
    }
}
