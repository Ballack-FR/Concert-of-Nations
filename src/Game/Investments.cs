using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury.Data.Simulation;
using Math=System.Math;

namespace Concert {
    sealed partial class Native {
        static class Yields {
            internal static readonly Type work=SimType("Construction"),model=SimType("SettlementImprovementEvaluator"),
                worker=model.GetNestedType("Worker",BindingFlags.NonPublic),
                mode=model.GetNestedType("GainsInterpretation",BindingFlags.NonPublic),
                table=typeof(Dictionary<StaticString,FixedPoint>), improvement=typeof(SettlementImprovementDefinition);
            internal static readonly FieldInfo queues=Field(Ground.works,"constructionQueues"),
                owner=Field(Ground.queue,"settlement"),output=Field(Ground.city,"ProductionNetAfterAffinityBonuses"),
                definition=Field(work,"ConstructibleDefinition"),key=Field(work,"ConstructionGUID"),
                id=Field(key.FieldType,"guid"),paid=Field(work,"HasBeenBoughtOut"),complete=Field(work,"Completed"),
                failure=Field(work,"FailureFlags"),cost=Field(work,"Cost"),invested=Field(work,"InvestedResource"),
                evaluator=Field(Sandbox,"SettlementImprovementEvaluator"),cash=Field(model,"MoneyNet");
            internal static readonly MethodInfo quote=Method(Treasury,"GetBuyoutCost",Ground.city,work),
                ahead=Method(Treasury,"GetBuyoutCost",typeof(FixedPoint),typeof(FixedPoint),Ground.city,definition.FieldType,typeof(int)),
                start=Method(worker,"Start",model,typeof(string)),collect=Method(worker,"Collect",improvement),
                score=Method(worker,"ComputeScores",Ground.city),evaluate=Method(worker,"Evaluate",improvement,Ground.city,mode,table),
                release=Method(worker,"Release");
            internal static readonly object full=Enum.Parse(mode,"Full");
            // Own scratch storage. Never take over, restart or release a worker in use by the game.
            internal static int Income(object engine,object city,object asset){
                var results=new Dictionary<StaticString,FixedPoint>();
                var local=Activator.CreateInstance(worker,true);
                start.Invoke(local,new object[]{engine,"Concert"});
                try{
                    collect.Invoke(local,new[]{asset});
                    score.Invoke(local,new[]{city});
                    evaluate.Invoke(local,new object[]{asset,city,full,results});
                    FixedPoint value;
                    return results.TryGetValue((StaticString)cash.GetValue(null),out value)?value.Raw/1000:0;
                }finally{release.Invoke(local,null);}
            }
        }
        // Economic signal only, sampled on the simulation thread. Lack of support for any
        // field cancels investment decisions, including revalidation of outstanding issues.
        internal bool ForecastUnavailable {get;private set;}
        internal int ProjectsRead {get;private set;}
        readonly Dictionary<int,Venture[]> opportunities=new Dictionary<int,Venture[]>();
        Venture[] ReadInvestments(int who){
            if(who<0 || who>=Count || !MainTurn(sandbox) || !ReferenceEquals(Current,sandbox) ||
                Online(sandbox) || ForecastUnavailable)return Array.Empty<Venture>();
            try{
                var empire=At(who);
                if((bool)human.GetValue(empire,null) || !(bool)alive.GetValue(empire))return Array.Empty<Venture>();
                Venture[] cached;
                if(opportunities.TryGetValue(who,out cached))return cached;
                var engine=Yields.evaluator.GetValue(null);
                var works=Ground.industry.GetValue(empire);
                var treasury=department.GetValue(empire);
                if(engine==null || works==null || treasury==null)return Array.Empty<Venture>();
                var candidates=new List<Venture>();
                foreach(object queue in (IEnumerable)Yields.queues.GetValue(works)){
                    if(queue==null)continue;
                    object city=Entity(Yields.owner.GetValue(queue));
                    if(city==null || !ReferenceEquals(Entity(Ground.land.GetValue(city)),empire) ||
                        !ReferenceEquals(Entity(Ground.projects.GetValue(city)),queue))continue;
                    object jobs=Ground.items.GetValue(queue);
                    if(jobs==null || (int)Ground.length.GetValue(jobs)<1)continue;
                    object first=((Array)Ground.array.GetValue(jobs)).GetValue(0);
                    var asset=Yields.definition.GetValue(first) as SettlementImprovementDefinition;
                    // Bit one is insufficient money. Every other construction restriction is a veto.
                    if(asset==null || (bool)Yields.paid.GetValue(first) || (bool)Yields.complete.GetValue(first) ||
                        Convert.ToUInt64(Yields.failure.GetValue(first))>1)continue;
                    var guid=(ulong)Yields.id.GetValue(Yields.key.GetValue(first));
                    var cost=(FixedPoint)Yields.cost.GetValue(first);
                    var paid=(FixedPoint)Yields.invested.GetValue(first);
                    var production=((Property)Yields.output.GetValue(city)).Value;
                    if(guid==0 || cost.Raw<=0 || paid.Raw<0 || production.Raw<=0 ||
                        cost.Raw-paid.Raw<=production.Raw)continue;
                    long turns=((long)cost.Raw-paid.Raw+production.Raw-1)/production.Raw;
                    var now=(FixedPoint)Yields.quote.Invoke(treasury,new[]{city,first});
                    if(now.Raw<=0 || Raw(who)>=now.Raw || turns>100000)continue;
                    var projected=now;
                    if(turns>2){
                        projected=(FixedPoint)Yields.ahead.Invoke(treasury,new object[]{cost,paid+production+production,city,asset,0});
                        if(projected.Raw<=0 || projected.Raw>now.Raw)projected=now;
                    }
                    int income=Yields.Income(engine,city,asset);
                    if(income<=0)continue;
                    candidates.Add(new Venture{Id=guid,Price=(int)((now.Raw+999L)/1000),
                        PriceAtClose=(int)((projected.Raw+999L)/1000),Turns=(int)turns,Income=income});
                }
                ProjectsRead+=candidates.Count;
                return opportunities[who]=candidates.ToArray();
            }catch(Exception){
                ForecastUnavailable=true;
                return Array.Empty<Venture>();
            }
        }
    }
}
