using System;
using System.Collections.Generic;
using System.Linq;

namespace Concert {
    sealed partial class Panel {
        // Historical context is separate from actionable lists. Do not resurrect a closed agreement.
        internal readonly Dictionary<string,string> ClosedFlow115=new Dictionary<string,string>(StringComparer.Ordinal);
        internal readonly Dictionary<string,int> SupportHistory115=new Dictionary<string,int>(StringComparer.Ordinal);
        internal readonly Dictionary<string,int> ClosedPort115=new Dictionary<string,int>(StringComparer.Ordinal);
    }
    sealed partial class Council {
        void ShowClosedFlows115(Panel p){
            if(p.Receipts.Length==0)return;
            foreach(var a in S.Aids)
                if(!a.Live && a.Paid>0 && (a.From==p.Who || a.To==p.Who))
                    p.ClosedFlow115[a.Key]=a.Reason;
            // Only the end turn is recorded. Do not infer war, default or a voluntary break.
            foreach(var a in S.Ports){
                if(a.Start<0 || a.End<0 || a.Guest!=p.Who && a.Host!=p.Who)continue;
                if(a.Project>0){
                    p.ClosedPort115["piste-"+a.Project]=a.End;
                    p.ClosedPort115["piste-hote-"+a.Project]=a.End;
                }
                else if(a.Paid>0)p.ClosedPort115["air-"+a.Id]=a.End;
            }
        }
    }

    // Index only the local, already filtered register. No look-up in another empire's books.
    sealed class ContractFlow115 {
        internal readonly string Key;
        internal readonly ReceiptSlice Rows;
        internal int First=int.MaxValue,Last=-1,Next=-1,SupportPartner=-1,Ended=-1;
        internal string Reason="";
        internal Lease Site;
        ContractFlow115(Panel p,string key,int[] indices){
            Key=key;Rows=new ReceiptSlice(p,indices);
            if(p.ClosedFlow115.TryGetValue(key,out var reason))Reason=reason;
            if(p.ClosedPort115.TryGetValue(key,out var ended))Ended=ended;
            if(p.SupportHistory115.TryGetValue(key,out var partner))SupportPartner=partner;
        }
        // Some contracts use several receipt prefixes (works, royalties, refund, sale).
        // Keep separate families even for a hand-written or earlier journal with reused numbers.
        static string Family(Receipt r,int index){
            string id=r.Id;
            if(string.IsNullOrEmpty(id))return "#"+index;
            if(id.StartsWith("undo-oil-",StringComparison.Ordinal))return "mine-"+id.Substring(9);
            int dash=id.IndexOf('-');
            if(dash<=0)return id;
            string suffix=id.Substring(dash);
            switch(id.Substring(0,dash)){
                case "roy":case "refund":case "oil":return "mine"+suffix;
                case "cure":case "due":return "issue"+suffix;
                case "instructors":case "research":case "relief":case "return":return "support"+suffix;
                case "fund":return id.StartsWith("fund-out-",StringComparison.Ordinal)?"fund-in-"+id.Substring(9):id;
                default:return id;
            }
        }
        internal static ContractFlow115[] Group(Panel p,ReceiptSlice filtered){
            var rows=filtered.Indices.GroupBy(i=>Family(p.Receipts[i],i),StringComparer.Ordinal)
                .Select(g=>new ContractFlow115(p,g.Key,g.ToArray())).ToArray();
            if(rows.Length==0)return rows;
            var byKey=rows.ToDictionary(g=>g.Key,StringComparer.Ordinal);
            // The direction and partner filters apply to the lines and totals. Milestones
            // always describe the whole local contract, even if its first payment is filtered.
            for(int i=0;i<p.Receipts.Length;i++){
                var r=p.Receipts[i];
                if(r==null || r.Turn<0 || r.Turn>p.Turn || r.Amount<=0 || r.From==r.To ||
                    r.From!=p.Who && r.To!=p.Who || !byKey.TryGetValue(Family(r,i),out var g))continue;
                g.First=Math.Min(g.First,r.Turn);g.Last=Math.Max(g.Last,r.Turn);
            }
            foreach(var a in p.Leases){
                if(!byKey.TryGetValue("mine-"+a.Id,out var g))continue;
                g.Site=a;g.Reason=a.Reason;
                if(a.Status==Phase.Current && !a.Paused && a.Fee>0 && a.Last==p.Turn && p.Turn+1<a.Start+a.Duration)
                    g.Next=p.Turn+1;
            }
            foreach(var l in p.Loans){
                if(!byKey.TryGetValue("issue-"+l.Id,out var g))continue;
                g.Reason=l.Reason;
                if(l.Status==Phase.Current && !l.Standstill && !Terms.Interrupted(p,l) && l.Next>p.Turn)g.Next=l.Next;
            }
            foreach(var a in p.Aids){
                if(!byKey.TryGetValue(a.Key,out var g))continue;
                g.Reason=a.Reason;
                if(a.Status==Phase.Current && a.Paid<a.Periods)g.Next=p.Turn+1;
            }
            foreach(var a in p.Appeals){
                if(!byKey.TryGetValue("support-"+a.Id,out var g))continue;
                g.Reason=a.Reason;
                g.SupportPartner=p.Who==a.Helper?a.Client:a.Helper;
                if(a.Run?.Stage==RunStage.Active && a.Run.Remaining>0)g.Next=p.Turn+1;
            }
            foreach(var a in p.AccessDeals)
                if(a.Available && a.Rent>0 && p.Turn+1<a.Until && byKey.TryGetValue("air-"+a.Id,out var g))
                    g.Next=p.Turn+1;
            return rows;
        }
    }
}
