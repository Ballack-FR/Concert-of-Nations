using System;
using System.IO;
using System.Linq;
namespace Concert {
    interface IOil {
        AccessRight CheckOil(Lease a);
        Delivery TeachOil(Lease a);
    }
    enum AccessRight { None, Ready, Locked, Studying, Known, Unavailable, Transferred, Funds, Interrupted, Uncertain }
    sealed partial class Lease {
        public int Price,Extension,ProposedPrice,Author=-1,OfferedAt=-1,Reviewed=-1;
        public AccessRight Licence;
        [Newtonsoft.Json.JsonIgnore] internal bool Transfer;
        internal int Through=>Start+Duration-1;
        internal long Royalty=>Rounds*(long)Fee;
        internal long TotalCost=>(Built?Cost:0L)+Royalty;
        internal int Remaining(int turn)=>Status==Phase.Current?Math.Max(0,Math.Min(Duration,Through-turn+1)):0;
        internal bool NearEnd(int turn)=>Built && Remaining(turn)>0 && Remaining(turn)<=2;
        internal int Party(int who)=>Operator==who?Host:Operator;
        internal void Dismiss(){Author=OfferedAt=-1;ProposedPrice=Extension=0;}
        internal static bool Oil(int resource,string name)=>resource==5 && name=="Strategic06";
        internal bool Well=>Oil(Resource,Product);
        internal bool PriceValid(int price)=>price==0 || price>0 && price<=100000 && Well;
    }
    sealed partial class Records {
        void CheckOil(Lease a,ILookup<string,Receipt> log){
            bool delivered=a.Licence==AccessRight.Transferred;
            var proof=log["oil-"+a.Id];
            // HUMANKIND may save the new turn before Concert processes its first tick.
            // Read pending legacy amendments until reconciliation dismisses them.
            bool beforeExpiry=LastTick==a.Through && Turn==a.Through+1 && a.NearEnd(LastTick);
            if(!a.PriceValid(a.Price) || !a.PriceValid(a.ProposedPrice) ||
                !Enum.IsDefined(typeof(AccessRight),a.Licence) || a.Licence==AccessRight.Ready ||
                (a.Price>0 || a.Reviewed!=-1 || a.Extension!=0) && Format<3 ||
                a.Reviewed!=-1 && (!a.Built || a.Reviewed>a.Through || a.Reviewed<a.Start || a.Reviewed>Turn+1) ||
                (a.Extension==0?(a.Author!=-1 || a.OfferedAt!=-1 || a.ProposedPrice!=0):
                   (!a.NearEnd(Turn) && !beforeExpiry) || a.OfferedAt>a.Through || a.Reviewed!=a.Through || a.Extension<2 || a.Extension>60-a.Duration ||
                   a.Author!=a.Operator && a.Author!=a.Host || a.OfferedAt<a.Through-1 || a.OfferedAt>Turn) ||
                (a.Licence!=AccessRight.None && (a.Active || a.Price==0)) ||
                (delivered && (!a.Built || a.Paused || a.Status!=Phase.Expired || a.Last!=a.Through)) ||
                proof.Count()!=(delivered?1:0) ||
                proof.Any(r=>r.Turn!=a.Through+1 || r.Amount!=a.Price || r.From!=a.Host || r.To!=a.Operator))
                throw new InvalidDataException("Avenant ou cession de technologie incohérente");
        }
    }
    sealed partial class Council {
        bool CanPrice(Site site,int price){
            return price==0 || price>0 && price<=100000 && site!=null && site.Transfer &&
                !site.HostTech && site.Skilled && Lease.Oil(site.Resource,site.Product) && W.Fields is IOil;
        }
        bool ValidLicence(Lease a,Site site,int price){
            if(price==0)return true;
            if(!a.Same(site) || !site.Seen || !a.Well || !CanPrice(site,price))return false;
            // A locked prerequisite may be met before expiry. A technology already
            // known or under study must not remain in a new agreement.
            var state=((IOil)W.Fields).CheckOil(a);
            return state==AccessRight.Ready || state==AccessRight.Locked;
        }
        // Consent never buys prerequisites. Both the technology and the field are checked
        // at the actual end of the concession. An interrupted or skipped term lapses.
        void SettleOil(Lease a,Site f){
            if(a.Price==0 || a.Licence!=AccessRight.None)return;
            a.Licence=AccessRight.Interrupted;
            var link=W.Fields as IOil;
            if(!a.Well || link==null || a.Status!=Phase.Current || a.Through+1!=W.Turn || !a.Built || a.Paused ||
                a.Last!=a.Through || !Authorized(a) || !Viable(a,f) || f.Produced<=0 || !S.Unchanged(S.CashSequence))return;
            if(f.HostTech){a.Licence=AccessRight.Known;return;}
            var state=link.CheckOil(a);
            if(state!=AccessRight.Ready){a.Licence=state;return;}
            // A recipient below zero could not pay back the full price if the native
            // research office rejected the transfer. Never start a non-reversible payment.
            int seller=W.Bank.Raw(a.Operator);
            if((long)W.Bank.Raw(a.Host)<(a.Price+(long)Promised(a.Host))*1000L ||
                seller<0 || seller+a.Price*1000L>int.MaxValue){a.Licence=AccessRight.Funds;return;}
            S.BeginPayment();
            try{
                var cash=S.Cash;int start=cash.Entries.Count;
                if(cash.Pay(W.Bank,"oil-"+a.Id,W.Turn,a.Host,a.Operator,a.Price)!=Outcome.Paid){
                    a.Licence=AccessRight.Funds;return;
                }
                var e=cash.Entries[start];
                var grant=link.TeachOil(a);
                if(grant==Delivery.Confirmed){
                    a.Licence=AccessRight.Transferred;
                    S.Note(a.Host,a.Operator,"Technologie pétrolière transférée • "+a.Price);
                }else if(grant==Delivery.Unavailable && W.Bank.Raw(a.Host)==e.DebitAfter && W.Bank.Raw(a.Operator)==e.CreditAfter &&
                    cash.Pay(W.Bank,"undo-oil-"+a.Id,W.Turn,a.Operator,a.Host,a.Price)==Outcome.Paid &&
                    W.Bank.Raw(a.Host)==e.DebitBefore && W.Bank.Raw(a.Operator)==e.CreditBefore && cash.Entries.Count==start+2){
                    cash.Entries.RemoveRange(start,2);cash.Check(S.Count+2,W.Turn);
                    a.Licence=AccessRight.Unavailable;
                }else{a.Licence=AccessRight.Uncertain;cash.Frozen=true;}
            }catch{a.Licence=AccessRight.Uncertain;S.Cash.Frozen=true;}
            finally{S.EndPayment();}
        }
        bool CanBuyOil(int i,int price,int cost){
            if(price==0)return true;
            return !Gov(i).Crisis && !Raising(i) && price<=Math.Max(10,cost) &&
                W.Bank.Raw(i)/1000L-Promised(i)-Service(i)-Committed(i)>=price+Cushion(i);
        }
        bool CanSellOil(int i,int buyer,int price,int cost){
            return price==0 || W.Friends(i,buyer) && price>=Math.Max(1,cost/3) && Gov(i).LastEnemy!=buyer;
        }
    }
}
