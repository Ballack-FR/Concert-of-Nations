namespace Concert {
    sealed partial class Lease {
        // Observed during normal operation and restored by ReconcileMines on load.
        [Newtonsoft.Json.JsonIgnore] internal bool CanResume95;
        internal void ObserveCapacity95(Site f){
            CanResume95=Same(f) && f.Seen && f.Built && f.HostTech && f.Produced>0;
        }
    }
    sealed partial class Council {
        // Only current, paid income is at stake. Keep this in the existing funding
        // channel, separate from the operator's access to resources or airfields.
        int IncomeExposure95(int host,int partner){
            if(S.Cash.Frozen || S.Turn!=W.Turn)return 0;
            long all=0,risk=0;
            foreach(var a in S.Leases){
                if(a.Host!=host || a.Fee<=0 || a.Rounds<=0 || !MineInService95(a))continue;
                all+=a.Fee;
                // The host can retain more output when it can work the deposit.
                // This moderates exposure without inventing a sale price per unit.
                if(a.Operator==partner)risk+=(a.CanResume95?10L:20L)*a.Fee;
            }
            foreach(var a in S.Ports){
                if(a.Host!=host || a.Rent<=0 || a.Paid<=0 || a.Last!=W.Turn || !PortLive(a))continue;
                all+=a.Rent;
                if(a.Guest==partner)risk+=20L*a.Rent;
            }
            if(risk==0)return 0;
            long resources=System.Math.Max(0,W.Countries[host].Net)+System.Math.Max(0,W.Bank.Raw(host))/5000L;
            return (int)(risk/(all+resources+1));
        }
    }
}
