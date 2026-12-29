using System.Linq;
namespace Concert {
    // Keep the register's original embargo indices for invitations. Only freight
    // is scoped to the supplier. A missing audience never means all suppliers.
    readonly struct TradeImports99 {
        readonly Panel panel;
        internal readonly Freight[] Rows;
        internal TradeImports99(Panel p,int supplier){
            panel=p;
            Rows=EmbassyVisit.Known(p,supplier)?p.Imported.Where(f=>f.Buyer==p.Who && f.Seller==supplier &&
                (f.Bought>0 || f.Delivered>0)).ToArray():System.Array.Empty<Freight>();
        }
        internal static long Cost(Freight row)=>(long)row.Bought*row.UnitCostRaw;
        internal Order Drop(int resource){
            var row=Rows.FirstOrDefault(f=>f.Resource==resource);
            if(row==null || row.Bought<=0 || row.UnitCostRaw<0)return null;
            var p=panel;
            var ban=p.Embargoes.FirstOrDefault(r=>r.Kind==Measure.Boycott && r.Effective(p.Turn) &&
                r.Applies(p.Who,row.Seller,row.Category,row.Resource,false,null));
            return ban==null?null:new Order{Action=Act.CancelImports,Id=ban.Id,Other=row.Seller,
                Resource=row.Resource,Amount=row.Bought,Estimate=Cost(row)};
        }
    }
}
