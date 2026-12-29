using System;
using System.Linq;
namespace Concert {
    sealed partial class Council {
        void TradeResponses(){
            if(W.Market==null)return;
            foreach(var r in S.Rules.Where(x=>x.Effective(W.Turn) && x.Parent==0).ToArray()){
                foreach(var a in r.Partners.Where(x=>x.Answer==0 && !W.Countries[x.Who].Human).ToArray()){
                    int i=a.Who;
                    int ownCost=r.Kind==Measure.Boycott?SupplyDependence(i,r.Target):r.Kind==Measure.Transit?8:12;
                    int desire=Priority(i,r.Issuer)-Priority(i,r.Target)+Pressure(i,r.Issuer)/3;
                    if(Gov(i).Policy==Doctrine.Trade || Gov(i).Policy==Doctrine.Independence)desire-=15;
                    if(Gov(i).LastEnemy==r.Target)desire+=30;
                    if(Gov(i).Crisis && ownCost>0)desire-=18;
                    Endorse(i,r.Id,desire>=20+ownCost/2 && !Gov(i).Interim);
                }
            }
        }
        void TradeIdeas(){
            if(W.Market==null)return;
            for(int i=0;i<W.Count;i++){
                var country=W.Countries[i];if(country.Human || !country.Alive || country.Era<1 || Gov(i).Interim)continue;
                foreach(var r in S.Rules.Where(r=>r.Issuer==i && r.Effective(W.Turn)).ToArray()){
                    if(W.Friends(i,r.Target) || Gov(i).Crisis && SupplyDependence(i,r.Target)>=30){Lift(i,r.Id);continue;}
                    if(r.Kind!=Measure.Boycott || Gov(i).Crisis)continue;
                    foreach(var line in Imports(i,r.Target).Where(f=>f.Bought>0)){
                        if(!r.Applies(i,r.Target,line.Category,line.Resource,false,null))continue;
                        // Never surrender the only current strategic source.
                        if(line.Category==2 && line.Delivered>0 && line.Delivered>=line.Supply)continue;
                        if(line.Delivered==0 || line.Bought*(long)line.UnitCostRaw<W.Bank.Raw(i)/12L && Risk(i)>38)
                            Drop(i,r.Id,line.Resource,line.Bought);
                    }
                }
                if(S.Rules.Any(r=>r.Issuer==i && (r.Effective(W.Turn) || r.Issued>W.Turn-Duration(7))))continue;
                for(int ally=0;ally<W.Count;ally++){
                    if(!W.AtPeace(i,ally) || !W.Friends(i,ally) && Shield(i)?.Contains(ally)!=true)continue;
                    for(int e=0;e<W.Count;e++){
                        if(!ConfirmedWar(ally,e) || W.Fronts[ally,e].First!=e || !W.Met(i,e) || W.Friends(i,e))continue;
                        int cost=SupplyDependence(i,e);
                        int solidarity=Priority(i,ally)-Priority(i,e)+(country.Has(8)?16:0);
                        if(solidarity<22 || Gov(i).Crisis && cost>20)continue;
                        var kind=cost>40?Measure.Withhold:Measure.Boycott;
                        if((Gov(i).Policy==Doctrine.Regional || Gov(i).Policy==Doctrine.Hegemony) &&
                           Enumerable.Range(0,W.Count).Any(j=>j!=i && W.Met(e,j) && W.Met(i,j) && (Corridor(j,e)??new int[0]).Contains(i)))
                            kind=Measure.Transit;
                        // A trading government prefers a concrete import it can replace.
                        int mask=solidarity>55?3:2,product=-1;
                        if(kind==Measure.Boycott && (Gov(i).Policy==Doctrine.Trade || Gov(i).Policy==Doctrine.Opportunism)){
                            var target=Imports(i,e).Where(f=>f.Bought>0 && (f.Delivered==0 || f.Supply>f.Delivered))
                                .OrderByDescending(f=>f.Category==2).ThenByDescending(f=>f.Bought).ThenBy(f=>f.Resource).FirstOrDefault();
                            if(target!=null){mask=target.Category;product=target.Resource;}
                        }
                        var rule=Restrict(i,e,kind,mask,product,Range(Duration(6),3,30));
                        if(rule!=null && Gov(i).Policy==Doctrine.Coalition){
                            foreach(int j in Enumerable.Range(0,W.Count).Where(o=>CanRecruit(i,rule,o) && Priority(i,o)>=20).Take(2))
                                Recruit(i,rule.Id,j);
                        }
                        break;
                    }
                    if(S.Rules.Any(r=>r.Issuer==i && r.Issued==W.Turn))break;
                }
            }
        }
    }
}
