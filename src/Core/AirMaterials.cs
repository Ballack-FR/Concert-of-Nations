namespace Concert {
    // One airport only. Access is a prerequisite, never a transfer.
    struct AirMaterials {
        internal bool Strategic {get; private set;}
        internal bool SponsorMissing {get; private set;}
        internal bool OtherMissing {get; private set;}
        bool hostMissing;

        internal void Check(bool strategic,bool hostHas,bool sponsorHas){
            if(strategic){
                Strategic=true;
                hostMissing|=!hostHas;
                SponsorMissing|=!sponsorHas;
            }else OtherMissing|=!hostHas;
        }
        // The game shares its flags for resource access and supremacy.
        internal bool CanReplace(bool strategicFailure,bool luxuryFailure,bool supremacy)=>
            hostMissing && !SponsorMissing && !OtherMissing && strategicFailure && !luxuryFailure && supremacy;
    }
}
