using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed partial class Order {public int Resource=-1;public long Estimate=-1;}
    sealed partial class Panel {
        public Rule[] Embargoes=new Rule[0];
        // Only a generic refusal for a known candidate, never the contacts or policies of third parties.
        internal readonly Dictionary<int,int[]> UnavailableInvites=new Dictionary<int,int[]>();
        internal bool CanInvite(Rule rule,int other)=>rule!=null && rule.Effective(Turn) && rule.Issuer==Who && rule.Parent==0 &&
            EmbassyVisit.Known(this,rule.Target) && other!=Who && rule.Target!=other &&
            Links.Any(l=>l.Empire==other && l.Relation!=7) && !rule.Partners.Any(v=>v.Who==other) &&
            (!UnavailableInvites.TryGetValue(rule.Id,out var blocked) || !blocked.Contains(other));
        public Product[] Goods=new Product[0];
        public Freight[] Imported=new Freight[0];
        public bool Consulted;
        public int[] Routes=new int[0];
    }
    sealed partial class Council {
        bool TradeOrder(Order o){
            switch(o.Action){
                case Act.Impose:return Restrict(o.Who,o.Other,(Measure)o.Rate,o.Amount,o.Resource,o.Periods)!=null;
                case Act.Rescind:return Lift(o.Who,o.Id);
                case Act.CancelImports:return o.Estimate>=0 && Drop(o.Who,o.Id,o.Resource,o.Amount,o.Estimate);
                case Act.AskBoycott:return S.Rules.Any(r=>r.Id==o.Id && r.Target==o.Third) &&
                        Recruit(o.Who,o.Id,o.Other);
                case Act.JoinBoycott:case Act.DeclineBoycott:
                    return S.Rules.Any(r=>r.Id==o.Id && r.Issuer==o.Other && r.Target==o.Third) &&
                        Endorse(o.Who,o.Id,o.Action==Act.JoinBoycott);
                default:return false;
            }
        }
        void ShowTrade(Panel p){
            if(W.Market==null)return;
            int i=p.Who;
            p.Goods=Catalogue().Select(g=>new Product{Id=g.Id,Category=g.Category,Title=g.Title}).ToArray();
            p.Imported=p.Links.SelectMany(x=>Imports(i,x.Empire)).Where(f=>f.Bought>0 || f.Delivered>0).Select(f=>f.Copy()).ToArray();
            p.Embargoes=S.Rules.Where(r=>r.Effective(W.Turn) && (r.Issuer==i || r.Target==i ||
                Invitation139c(r,i) || r.Kind==Measure.Transit && W.Met(i,r.Target) &&
                W.Met(i,r.Issuer) && (Corridor(i,r.Target)??new int[0]).Contains(r.Issuer)))
                .OrderByDescending(r=>Invitation139c(r,i)).ThenByDescending(r=>r.Id)
                .Select(r=>r.Copy()).ToArray();
            foreach(var r in p.Embargoes){
                if(r.Issuer!=i){
                    // Une restriction de transit reste visible même sans invitation.
                    bool invite=Invitation139c(r,i);
                    r.Partners.RemoveAll(q=>q.Who!=i || q.Answer==0 && !invite);
                }
                else if(r.Parent==0)p.UnavailableInvites[r.Id]=p.Links.Where(l=>!CanRecruit(i,r,l.Empire))
                    .Select(l=>l.Empire).ToArray();
            }
            foreach(var row in p.Imported)row.Delivered=RestrictionsFor(i,row.Seller).SimulatedDelivery(row);
            p.Consulted=p.Embargoes.Any(r=>r.Partners.Any(a=>a.Who==i && a.Answer==0));
            p.Routes=new int[W.Count];
            foreach(var target in p.Links)
                p.Routes[target.Empire]=p.Links.Count(j=>W.Met(j.Empire,target.Empire) && (Corridor(j.Empire,target.Empire)??new int[0]).Contains(i));
        }
    }
}
