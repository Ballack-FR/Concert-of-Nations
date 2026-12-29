using System;
using System.Linq;
namespace Concert {
    enum FlowKind { All,Aid,Loan,Market,Concession,Fund,Transport,Support,Training,Research,Other }
    enum FlowLine { Received,Paid,Net }
    struct FlowPoint {
        internal long Received,Spent;
        internal long Net=>Received-Spent;
        internal long Value(FlowLine line)=>line==FlowLine.Received?Received:line==FlowLine.Paid?-Spent:Net;
    }
    sealed class ReceiptIndex {
        // Contrepartie d'affichage uniquement. -1 reste réservé à Tous.
        internal const int AirportWorks=-2;
        internal readonly Panel Source;
        internal readonly FlowKind[] Kinds;
        internal readonly int[] Partners;
        readonly FlowKind[] classes;
        readonly int[] parties,valid;
        internal static FlowKind Kind(Panel p,Receipt r){
            string id=r.Id??"";
            if(id.StartsWith("a-",StringComparison.Ordinal))return FlowKind.Aid;
            if(id.StartsWith("air-",StringComparison.Ordinal) || id.StartsWith("piste-",StringComparison.Ordinal))return FlowKind.Transport;
            if(id.StartsWith("mine-") || id.StartsWith("roy-") || id.StartsWith("oil-") ||
                id.StartsWith("refund-") || id.StartsWith("undo-oil-"))return FlowKind.Concession;
            if(id.StartsWith("relief-") || id.StartsWith("support-") || id.StartsWith("return-"))return FlowKind.Support;
            if(id.StartsWith("instructors-"))return FlowKind.Training;
            if(id.StartsWith("research-"))return FlowKind.Research;
            if(id.StartsWith("fund-") || p.Institution>0 && (r.From==p.Institution || r.To==p.Institution))return FlowKind.Fund;
            if(id.StartsWith("issue-") || id.StartsWith("due-") || id.StartsWith("cure-"))return p.IsMarketReceipt(r)?FlowKind.Market:FlowKind.Loan;
            return FlowKind.Other;
        }
        internal ReceiptIndex(Panel p){
            Source=p;
            valid=Enumerable.Range(0,p.Receipts.Length).Where(i=>{
                var r=p.Receipts[i];
                return r!=null && r.Turn>=0 && r.Turn<=p.Turn && r.Amount>0 && r.From!=r.To && (r.From==p.Who || r.To==p.Who);
            }).ToArray();
            classes=new FlowKind[p.Receipts.Length];parties=new int[p.Receipts.Length];
            foreach(int i in valid){
                var r=p.Receipts[i];classes[i]=Kind(p,r);
                parties[i]=r.From==p.Who && r.To==p.Institution+1 &&
                    (r.Id??"").StartsWith("piste-",StringComparison.Ordinal)
                    ?AirportWorks:r.From==p.Who?r.To:r.From;
            }
            Kinds=new[]{FlowKind.All}.Concat(valid.Select(i=>classes[i]).Distinct().OrderBy(x=>x)).ToArray();
            Partners=new[]{-1}.Concat(valid.Select(i=>parties[i]).Distinct().OrderBy(x=>x)).ToArray();
        }
        internal ReceiptSlice Select(FlowKind kind,int partner,int direction){
            var rows=valid.Where(i=>(kind==FlowKind.All || classes[i]==kind) && (partner==-1 || parties[i]==partner) &&
                (direction==0 || Math.Sign(Brief.Movement(Source,Source.Receipts[i]))==direction)).ToArray();
            return new ReceiptSlice(Source,rows);
        }
    }
    // Totals use actual ledger movements, never treasury changes between receipts.
    sealed class ReceiptSlice {
        internal readonly int[] Indices;
        internal readonly long Received,Spent;
        internal long Net=>Received-Spent;
        readonly Panel panel;
        internal ReceiptSlice(Panel p,int[] indices){
            panel=p;Indices=indices;
            foreach(int i in indices){
                var r=p.Receipts[i];
                if(r.From==p.Who)Spent+=r.Amount;else Received+=r.Amount;
            }
        }
        internal FlowCurve Curve(bool cumulative){
            var movements=Indices.Select(i=>panel.Receipts[i]);
            return new FlowCurve(movements,panel.Who,panel.Turn,cumulative);
        }
    }
    // Preserve each actual turn. Only flat stretches are compressed, including at the tail.
    sealed class FlowCurve {
        internal readonly int[] Turns;
        internal readonly FlowPoint[] Points;
        internal readonly long Minimum,Maximum;
        internal int First=>Turns[0];
        internal int Last=>Turns[Turns.Length-1];
        internal FlowCurve(System.Collections.Generic.IEnumerable<Receipt> rows,int who,int now,bool cumulative){
            var sums=rows.GroupBy(r=>r.Turn).ToDictionary(g=>g.Key,g=>new FlowPoint{
                Received=g.Where(r=>r.To==who).Sum(r=>(long)r.Amount),
                Spent=g.Where(r=>r.From==who).Sum(r=>(long)r.Amount)});
            var ticks=new System.Collections.Generic.SortedSet<int>(sums.Keys);
            if(ticks.Count>0){
                int first=ticks.Min;
                foreach(int turn in sums.Keys){
                    // A change has a one-turn slope. A daily spike returns to zero next turn.
                    if(turn>first)ticks.Add(turn-1);
                    if(!cumulative && turn<now)ticks.Add(turn+1);
                }
                ticks.Add(now);
            }
            Turns=ticks.ToArray();Points=new FlowPoint[Turns.Length];
            FlowPoint sum=default(FlowPoint);
            for(int i=0;i<Turns.Length;i++){
                FlowPoint entry;
                sums.TryGetValue(Turns[i],out entry);
                if(cumulative){sum.Received+=entry.Received;sum.Spent+=entry.Spent;}
                Points[i]=cumulative?sum:entry;
                // La variation nette est toujours comprise entre le versement signé et le montant reçu.
                Minimum=Math.Min(Minimum,Points[i].Value(FlowLine.Paid));
                Maximum=Math.Max(Maximum,Points[i].Received);
            }
        }
        internal FlowPoint At(int turn){
            if(Turns.Length==0 || turn<First || turn>Last)return default(FlowPoint);
            int i=Array.BinarySearch(Turns,turn);
            return Points[i<0?~i-1:i];
        }
    }
}
