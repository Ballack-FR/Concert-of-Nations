using System.IO;
using System.Linq;
namespace Concert {
    sealed partial class Lease {
        // Old format 3 offers came from either party and reserved the same operator.
        // Only a new request made under the current rules can still be signed.
        public int Origin=0;
        public bool HostOffer=false;
        [Newtonsoft.Json.JsonProperty(DefaultValueHandling=Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public bool Reopened=false;
        internal int AllocationKey=>Origin==0?Id:Origin;
        internal bool AvailableAfter(int turn)=>Built && Status==Phase.Expired &&
            (Reason=="Fin des droits" || Reason=="Relations rompues") &&
            Start>=0 && Through<turn && Last<turn;
    }
    sealed partial class Records {
        void CheckReuse(Lease a,ILookup<string,Receipt> log){
            if(a.Origin==0){
                if(a.HostOffer || a.Reopened)throw new InvalidDataException("Reprise sans convention antérieure");
                return;
            }
            var root=Leases.Find(x=>x.Id==a.Origin);
            if(Format<3 || root==null || root.Origin!=0 || root.Id>=a.Id || !root.Built || root.Status!=Phase.Expired ||
                root.Host!=a.Host || root.Tile!=a.Tile || !a.Reopened && root.Operator!=a.Operator || root.Pool!=a.Pool ||
                root.Resource!=a.Resource || root.Product!=a.Product || root.Opened>a.Opened || a.Cost!=0 ||
                log["mine-"+a.Id].Any() || a.Status==Phase.Current && !a.Built ||
                a.Built && a.Start<a.Opened || !a.Built && (a.Start!=-1 || a.Rounds!=0 || a.Shipped!=0 || a.Output!=0) ||
                Leases.Any(x=>x.Id<a.Id && x.AllocationKey==a.Origin && x.Built &&
                    (x.Status!=Phase.Expired || x.Last>=a.Opened)))
                throw new InvalidDataException("Reprise sans installation disponible");
            if(a.Reopened){
                var previous=Leases.Where(x=>x.Built && x.Tile==a.Tile && x.Id<a.Id).OrderByDescending(x=>x.Id).First();
                if(a.HostOffer || previous.AllocationKey!=a.Origin || !previous.AvailableAfter(a.Opened))
                    throw new InvalidDataException("Installation encore sous concession");
            }
        }
    }
    sealed partial class Council {
        int ReusableOrigin(Site f){
            if(!f.Reusable())return 0;
            var last=S.Leases.Where(x=>x.Built && x.Tile==f.Tile).OrderByDescending(x=>x.Id).FirstOrDefault();
            return last!=null && last.AvailableAfter(W.Turn) && last.Host==f.Host && last.Pool==f.Pool &&
                last.Product==f.Product && last.Resource==f.Resource?last.AllocationKey:0;
        }
        // Use the original construction value only to assess an optional technology sale.
        // This reference is never charged on a renewal.
        int PlantValue(int origin,int cost)=>origin==0?cost:S.Leases.Find(x=>x.Id==origin)?.Cost??0;
        int PlantValue(Lease a)=>PlantValue(a.Origin,a.Cost);
    }
}
