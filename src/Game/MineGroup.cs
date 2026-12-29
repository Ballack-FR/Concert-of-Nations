using System.Threading;
namespace Concert {
    public sealed partial class Plugin {
        Order minePending117;
        bool MineBatchBusy117=>minePending117!=null;
        bool SubmitMineBatch117(Panel p,Order[] orders){
            if(MineBatchBusy117 || answering!=null || orders==null || orders.Length==0 || !DecisionAllowed(p))return false;
            foreach(var o in orders){
                o.Generation=p.Generation;o.Turn=p.Turn;o.Who=p.Who;o.Revision=p.Revision;
                if(!NamedOrder(p,o) || !o.FigerMine139(p))return false;
            }
            var first=new Order{Action=orders[0].Action,Other=orders[0].Other,Who=p.Who,Generation=p.Generation,Turn=p.Turn,Revision=p.Revision};
            first.Group117=orders;
            if(Interlocked.CompareExchange(ref queued,first,null)!=null)return false;
            minePending117=first;
            message="Décision en cours…";
            return true;
        }
        void FollowGroup117(){
            var cmd=minePending117;
            if(cmd==null)return;
            int n=Volatile.Read(ref cmd.Completed117);
            if(n==0)return;
            minePending117=null;
            if(!open || tab!=10 || panel==null || panel.Generation!=cmd.Generation || panel.Who!=cmd.Who ||
                viaDiplomacy && visit.Target!=cmd.Other)return;
            int count=cmd.Group117.Length;
            MineBatchResult117(n-1,count);
            message=L.F("BatchResult117",n-1,count);
            if(n<=count && panel.Turn==cmd.Turn){
                var fail=cmd.Group117[n-1];
                var detail=MotifMine139.Retour(fail,panel);
                if(detail!=null)message+="    "+detail;
            }
        }
    }
}
