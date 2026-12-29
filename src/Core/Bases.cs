using System;
using System.Linq;

namespace Concert {
    // Offline feasibility model. An observed district, not an instruction to place one.
    enum BaseKind { None,Airport,Airfield,Silo }
    enum BaseState { Proposed,Construction,TechnicalReview,NativeReview,FixedSilo,Ready,Paused,Expired,Revoked }
    sealed class BaseSite {
        internal int Tile=-1,Owner=-1;
        internal BaseKind Built=BaseKind.None;
        internal bool Allowed=false,HostKnows=false,GuestKnows=false,Damaged=false,Occupied=false;
        // Only a test fixture can provide this evidence in the local study.
        internal bool GuestSlotVerified=false;
    }

    sealed class BaseTerms {
        readonly string game;
        readonly int guest,host,tile,offered,duration,credit;
        readonly BaseKind kind;
        int signed=-1,delivered=-1;
        bool revoked;
        internal long RentQuote {get;}
        BaseTerms(Council c,int visitor,int resident,BaseSite site,BaseKind facility,int turns,int rent,int loan){
            game=c.S.Game;offered=c.W.Turn;guest=visitor;host=resident;tile=site.Tile;
            kind=facility;duration=turns;credit=loan;RentQuote=(long)rent*turns;
        }
        bool CanSign(Council c,BaseSite site){
            return site!=null && site.Tile==tile && site.Owner==host && site.Allowed &&
                (site.Built==kind || site.Built==BaseKind.None && (site.GuestKnows || site.HostKnows)) &&
                (kind==BaseKind.Airport || site.GuestKnows) && c.W.AtPeace(guest,host) &&
                !c.RestrictionsFor(guest,host).Freezes(Coop15.Transport) &&
                (credit==0 || !c.RestrictionsFor(guest,host).Freezes(Coop15.NewCredit)) &&
                c.S.Game==game && c.W.Turn==c.S.Turn && c.W.Turn>=offered && c.W.Turn-offered<3 &&
                (credit==0 || c.S.Loans.Any(l=>l.Id==credit && l.Creditor==guest && l.Debtor==host &&
                    l.Outstanding && l.Program==0 && l.Replaces==0));
        }
        internal static BaseTerms Offer(Council c,int visitor,int resident,BaseSite site,BaseKind kind,int turns,int rent,int loan){
            if(site==null || site.Tile<0 || kind<BaseKind.Airport || kind>BaseKind.Silo ||
                turns<1 || turns>30 || rent<0 || rent>Ledger.Limit || loan<0 || (rent>0 && loan!=0))return null;
            var p=new BaseTerms(c,visitor,resident,site,kind,turns,rent,loan);
            return p.CanSign(c,site)?p:null;
        }
        internal bool Accept(Council c,int actor,BaseSite site){
            if(actor!=host || signed>=0 || !CanSign(c,site))return false;
            signed=c.W.Turn;
            if(site.Built==kind)delivered=signed;
            return true;
        }
        // Sample once per simulated turn and before checking access. A terminated
        // convention must never revive just because the old owner recovers a tile.
        internal BaseState Inspect(Council c,BaseSite site){
            if(c.S.Game!=game || c.W.Turn!=c.S.Turn || site==null || site.Tile!=tile)return BaseState.Paused;
            if(signed<0)return c.W.Turn-offered>=3?BaseState.Expired:BaseState.Proposed;
            if(revoked || !c.W.AtPeace(guest,host) || site.Owner!=host ||
                (site.Built!=kind && (delivered>=0 || site.Built!=BaseKind.None))){
                revoked=true;return BaseState.Revoked;
            }
            if(delivered>=0 && c.W.Turn-delivered>=duration)return BaseState.Expired;
            if(site.Built==kind && delivered<0)delivered=c.W.Turn;
            if(!site.Allowed || site.Damaged || c.RestrictionsFor(guest,host).Freezes(Coop15.Transport))return BaseState.Paused;
            if(delivered<0)return site.HostKnows?BaseState.Construction:BaseState.TechnicalReview;
            if(kind==BaseKind.Silo)return BaseState.FixedSilo;
            if(kind==BaseKind.Airfield){
                if(!site.GuestSlotVerified)return BaseState.NativeReview;
                if(site.Occupied)return BaseState.Paused;
            }
            return BaseState.Ready;
        }
        // Contract rights only. Native placement, movement, visibility and
        // transport checks remain mandatory. No change to a district or to cash.
        internal bool Allows(Council c,BaseSite site,int empire,BaseKind purpose){
            var state=Inspect(c,site);
            if(purpose!=kind || signed<0 || site==null || site.Tile!=tile || site.Owner!=host ||
                site.Built!=kind || c.S.Game!=game || c.W.Turn!=c.S.Turn || !c.W.Active(empire))return false;
            if(empire==host)return kind==BaseKind.Airport && site.Allowed && !site.Damaged;
            return empire==guest && state==BaseState.Ready;
        }
    }
}
