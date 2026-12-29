using System;
namespace Concert {
    enum AirPermit {Native,Leased,Embargo,Concession}
    static class AirPermitRules {
        internal static bool Local(AirPermit mode)=>mode==AirPermit.Leased || mode==AirPermit.Concession;
        // PathArmyAction.FlyTo must be the sole requested and returned action.
        const int FlyTo=512;
        internal static bool MissingFlight(int forced,int action,int host,ulong key,bool army,bool district)=>
            forced==FlyTo && action==FlyTo && !district && (host==-1 && key==0 || army && host>=0 && key!=0);
        internal static bool OwnFlightArmy(int guest,int targetEmpire,ulong source,ulong target,ulong army,ulong onTile)=>
            targetEmpire==guest && target!=0 && target!=source && target==army && army==onTile;
        internal static bool HiddenFlightArmy(int guest,int owner,int targetEmpire,ulong target,bool invisible)=>
            owner>=0 && owner!=guest && targetEmpire==-1 && target==0 && invisible;
        internal static bool MayTarget(AirPermit mode,AirSite site,int guest,bool visible,bool transport)=>
            Local(mode) && !transport && AirDestination.Visible(site,guest,visible);
        // AvailableAirportFailureFlags.CannotCrossCity. No other bit is changed.
        internal static uint Arrival(AirPermit mode,uint mask,bool visible)=>
            mode==AirPermit.Embargo?mask|2u:Local(mode) && visible?mask&~2u:mask;
        internal static bool MayDepart(AirPermit mode,bool diplomacyOnly,bool fuel)=>Local(mode) && diplomacyOnly && fuel;
    }
    sealed partial class Council {
        internal AirPermit AirPolicy(int guest,int host,int tile,ulong key){
            if(S.Cash.Frozen || !W.AtPeace(guest,host))return AirPermit.Native;
            if(Sanction(guest,host)>=2)return AirPermit.Embargo;
            if(!Rules109.Enabled(Modules109.Airports))return AirPermit.Native;
            var deal=S.Ports.Find(a=>a.Guest==guest && a.Host==host && a.Tile==tile && a.Key==key && PortLive(a));
            return deal==null?AirPermit.Native:deal.Project>0?AirPermit.Concession:AirPermit.Leased;
        }
    }
}
