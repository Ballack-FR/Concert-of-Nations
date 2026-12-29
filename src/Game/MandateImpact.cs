using System;
using System.Collections.Generic;
using Amplitude;
using Amplitude.Mercury.Data.Simulation;

namespace Concert {
    sealed partial class Native:IMandateTraffic {
        // Read a bilateral account only. The buyer's overall stock and the
        // partner's income cannot establish a loss caused by this resolution.
        public SanctionFlow ReadSanctionFlow(int buyer,int seller,int level){
            try{
                if(!OwnsTrade(sandbox) || !ReferenceEquals(sandbox,Current) || !OnThread(sandbox) ||
                   Online(sandbox) || buyer==seller || level<2 || level>3)return default;
                int local=Local(sandbox),turn=Turn(sandbox);
                List<Rule> rules;
                if(local!=buyer && local!=seller || !FreightHold.byBuyer.TryGetValue(buyer,out rules) ||
                   !rules.Exists(r=>r.Target==seller && r.Mask==level && r.Effective(turn)))return default;
                var pair=ExchangePair(buyer,seller);
                if(pair==null || !RoadEffects.Active(pair))return default;
                var account=RoadEffects.Exchange(pair,buyer);
                if(account==null)return default;
                var products=Products();
                if(products.Length==0)return default;
                // TradeRoadHeld alone also returns true for a native blockade.
                // Require a live route and a successful removal from this account.
                var flow=new SanctionFlow(level,true,TradeRoadHeld(pair,buyer));
                foreach(var good in products){
                    if(level==2 && good.Category!=2)continue;
                    var args=new object[]{(ResourceType)good.Id};
                    int delivered=((FixedPoint)Trade.received.Invoke(account,args)).Raw;
                    int bought=level==2?((FixedPoint)Trade.bought.Invoke(account,args)).Raw:0;
                    if(delivered<0 || bought<0)return default;
                    flow.Add(good.Category,bought,delivered);
                }
                return flow;
            }catch(Exception){return default;} // An unavailable reading must never block play.
        }
    }
}
