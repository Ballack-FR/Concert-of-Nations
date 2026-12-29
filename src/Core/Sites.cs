using System.Collections.Generic;
using System.Linq;

namespace Concert {
    sealed partial class Lease {
        internal static long PendingCost117(IEnumerable<Lease> leases,int who,int exceptId)=>
            leases.Where(a=>a.Operator==who && a.Respondent!=who && a.Id!=exceptId && a.Status==Phase.Waiting)
                .Sum(a=>(long)a.Cost+a.Fee);
    }

    sealed partial class Panel {
        internal long MinePledged117(int exceptId=0)=>Lease.PendingCost117(Leases,Who,exceptId);
    }

    sealed partial class Council {
        internal long MinePledged117(int who,int exceptId=0)=>Lease.PendingCost117(S.Leases,who,exceptId);
    }
}
