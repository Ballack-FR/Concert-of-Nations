using System;
using System.Linq;
using System.Globalization;
namespace Concert {
    // Strings are presentation state only. Never round a request or repair
    // invalid input into an order. Use the same limits as the simulation.
    sealed class MarketDraft {
        readonly int who,turn,generation,revision,issuer;
        internal readonly int Id;
        internal int Term;
        internal string Amount,Minimum,Rate;
        internal MarketDraft(Panel p,BondView book=null){
            who=p.Who;turn=p.Turn;generation=p.Generation;revision=p.Revision;
            issuer=book?.Issuer??who;Id=book?.Id??0;
            Term=book?.Term??5;
            int rate=book==null?3:Math.Min(2,book.Ceiling);
            int size=book==null?Math.Min(1000,p.Issuance(Term,rate)):Math.Min(500,book.Limit);
            if(book==null && size<Bond.StartSize){
                foreach(int term in new[]{5,10,20}){
                    if(p.Issuance(term,0)<Bond.StartSize)continue;
                    while(rate>0 && p.Issuance(term,rate)<Bond.StartSize)rate--;
                    Term=term;size=Math.Min(1000,p.Issuance(term,rate));break;
                }
            }
            Amount=size.ToString(CultureInfo.InvariantCulture);
            Minimum=MinimumFor(Amount);
            Rate=rate.ToString(CultureInfo.InvariantCulture);
        }
        internal static int Number(string value){
            int n;
            if(String.IsNullOrEmpty(value) || value.Length>6 || value.Length>1 && value[0]=='0' ||
                value.Any(ch=>ch<'0'||ch>'9') ||
                !int.TryParse(value,NumberStyles.None,CultureInfo.InvariantCulture,out n))return -1;
            return n;
        }
        internal static string MinimumFor(string amount){
            int n=Number(amount);
            return n<Bond.StartSize || n%Bond.Unit!=0?"":(Bond.Unit*((n/Bond.Unit*3+4)/5)).ToString(CultureInfo.InvariantCulture);
        }
        internal bool Current(Panel p){
            return p!=null && p.Turn==turn && p.Generation==generation && p.Revision==revision && p.Who==who;
        }
        internal string Correction(Panel p){
            if(!Current(p) || !p.Exchange)return L.F("BMNeed");
            var book=p.Titles.FirstOrDefault(x=>x.Id==Id);
            if(Id!=0 && book==null)return L.F("BMReleased");
            int cap=book?.Ceiling??12,rate=Number(Rate);
            if(rate<0 || rate>cap)return L.F(Id==0?"BMCap":"BMFloor")+"    0 – "+cap+" %";
            int lo=Id==0?Bond.StartSize:Bond.Unit;
            int hi=book?.Limit??p.Issuance(Term,rate);
            if(hi<lo)return L.F("BMCheck");
            int n=Number(Amount);
            if(n<lo || n>hi || n%Bond.Unit!=0)
                return L.F("B001")+"    "+lo+" – "+hi+"   ·   × "+Bond.Unit;
            if(Id==0){
                int min=Number(Minimum),threshold=Number(MinimumFor(Amount));
                if(min<threshold || min>n || min%Bond.Unit!=0)
                    return L.F("BMMin")+"    "+threshold+" – "+n+"   ·   × "+Bond.Unit;
            }
            return Read(p)==null?L.F("BMCheck"):"";
        }
        internal Order Read(Panel p){
            if(!Current(p) || !p.Exchange)return null;
            int amount=Number(Amount),rate=Number(Rate);
            if(amount<Bond.Unit || amount%Bond.Unit!=0 || rate<0 || rate>12)return null;
            var order=new Order{Generation=generation,Turn=turn,Who=who,Revision=revision,Id=Id,Other=issuer,Amount=amount,Rate=rate};
            if(Id==0){
                int minimum=Number(Minimum);
                if(issuer!=who || minimum<Bond.Unit || minimum%Bond.Unit!=0 || !Auction.Valid(amount/Bond.Unit,minimum/Bond.Unit,rate) ||
                    amount>p.Issuance(Term,rate))return null;
                order.Action=Act.FloatBond;order.Periods=Term;order.Minimum=minimum;
            }else{
                var book=p.Titles.FirstOrDefault(b=>b.Id==Id);
                if(book==null || !book.Live || book.Issuer!=issuer || who==issuer || book.Term!=Term ||
                    book.Close<=p.Turn || book.Offered!=0 || rate>book.Ceiling || amount>book.Limit)return null;
                order.Action=Act.PlaceBid;
            }
            return order;
        }
    }
}
