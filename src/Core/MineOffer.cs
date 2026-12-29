namespace Concert {
    // All values are signed from the perspective of the person reviewing the offer.
    // The optional oil licence settles separately at the end of the concession.
    internal readonly struct MineOffer16 {
        internal readonly int Capital,Royalty,Share;
        internal readonly long Limit,Units;
        internal static bool Fresh(Lease a)=>a!=null && a.Status==Phase.Waiting && !a.Built && a.Start<0 &&
            (a.Reopened?a.Origin>0 && a.Cost==0 && !a.HostOffer:a.Origin==0 && a.Cost>0);
        internal static string Conditions(Lease a)=>L.F("LeaseTerms",a.Cost,a.Fee,a.Duration,a.Share,100-a.Share);
        internal MineOffer16(Lease a,int who){
            bool host=who==a.Host;
            Capital=host?a.Cost:-a.Cost;
            Royalty=host?a.Fee:-a.Fee;
            Limit=Capital+(long)a.Duration*Royalty;
            Share=host?100-a.Share:a.Share;
            long total=(long)a.Quantity*a.Duration;
            long use=Terms.OperatorUnits(total,a.Share);
            Units=host?total-use:use;
        }
    }
}
