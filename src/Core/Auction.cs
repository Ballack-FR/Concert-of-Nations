using System;
using System.Linq;
using System.Collections.Generic;
namespace Concert {
    // Uniform-price auction, in lots of Bond.Unit. Only the acceptance calculation sees all bids.
    sealed class Bid {
        internal readonly int Lender,Quantity,Rate;
        internal Bid(int lender,int quantity,int rate){Lender=lender;Quantity=quantity;Rate=rate;}
    }
    sealed class Auction {
        internal readonly Bid[] Awards;
        internal readonly int Cutoff,Volume;
        Auction(List<Bid> won){
            Awards=won.OrderBy(a=>a.Lender).ToArray();
            Cutoff=won.Max(a=>a.Rate);Volume=won.Sum(a=>a.Quantity);
        }
        internal int Lots(int lender){return Awards.Where(b=>b.Lender==lender).Sum(b=>b.Quantity);}
        // Round the sovereign coupon once, then share it among the lenders.
        // Carry the under-allocation (hundredths) so tied lenders rotate over
        // the life of the issue. No scheduled share exceeds its own ceiling.
        internal Dictionary<int,int[]> Coupons(int term,int round){
            var schedule=Awards.ToDictionary(a=>a.Lender,a=>new int[term]);
            int[] owed=new int[Awards.Length],residue=new int[Awards.Length];
            for(int k=0;k<term;k++){
                int extras=Loan.Interest(Volume*(Bond.Unit/term)*(term-k),Cutoff);
                for(int j=0;j<Awards.Length;j++){
                    var a=Awards[j];
                    int scaled=a.Quantity*(Bond.Unit/term)*(term-k)*Cutoff;
                    schedule[a.Lender][k]=scaled/100;
                    extras-=scaled/100;
                    residue[j]=scaled%100;owed[j]+=residue[j];
                }
                if(extras<=0)continue;
                var order=ByRemainder(Awards.Length,j=>owed[j],(round%Awards.Length+k)%Awards.Length);
                foreach(int j in order.Where(x=>residue[x]>0).Take(extras)){
                    schedule[Awards[j].Lender][k]++;
                    owed[j]-=100;
                }
            }
            return schedule;
        }
        internal static bool Valid(int target,int minimum,int ceiling){
            return target>=4 && target<=500000/Bond.Unit && minimum>=1 && minimum<=target && 5*minimum>=3*target && ceiling>=0 && ceiling<=12;
        }
        internal static IEnumerable<int> ByRemainder(int length,Func<int,int> remainder,int round){
            // Only the members of each tie rotate. A different remainder must not
            // lengthen the rotation cycle of the peers sharing the last lot.
            foreach(var group in Enumerable.Range(0,length).GroupBy(remainder).OrderByDescending(g=>g.Key)){
                var peers=group.ToArray();
                for(int j=0;j<peers.Length;j++)yield return peers[(j+round%peers.Length)%peers.Length];
            }
        }
        internal static Auction Clear(Bid[] input,int target,int minimum,int ceiling,int round){
            if(!Valid(target,minimum,ceiling) || round<0 || input==null || input.Length>31 ||
                input.Any(b=>b==null || b.Quantity<=0 || b.Quantity>500000/Bond.Unit || b.Lender<0 || b.Lender>31 || b.Rate<0 || b.Rate>12) ||
                input.GroupBy(b=>b.Lender).Any(g=>g.Count()>1))return null;
            var curve=input.Where(b=>b.Rate<=ceiling).OrderBy(b=>b.Rate).ThenBy(b=>b.Lender).ToArray();
            if(curve.Length<2)return null;
            // Cap the share of the actual placement, even when demand falls short.
            int volume=Math.Min(target,curve.Sum(b=>b.Quantity));
            while(volume>=minimum){
                int feasible=curve.Sum(b=>Math.Min(b.Quantity,3*volume/5));
                if(feasible>=volume)break;
                volume=feasible;
            }
            if(volume<minimum)return null;
            int left=volume;
            var won=new List<Bid>();
            foreach(var group in curve.GroupBy(b=>b.Rate)){
                var level=group.Select(b=>new Bid(b.Lender,Math.Min(3*volume/5,b.Quantity),b.Rate)).ToArray();
                int offered=level.Sum(b=>b.Quantity);
                if(left>=offered){won.AddRange(level);left-=offered;}
                else{
                    // Equal prices are rationed by size. Rotate exact remainder ties between peers.
                    var parts=level.Select(b=>left*b.Quantity/offered).ToArray();
                    var order=ByRemainder(level.Length,i=>left*level[i].Quantity%offered,round);
                    foreach(var i in order.Take(left-parts.Sum()))parts[i]++;
                    for(int i=0;i<level.Length;i++)if(parts[i]>0)won.Add(new Bid(level[i].Lender,parts[i],group.Key));
                    left=0;
                }
                if(left==0)break;
            }
            return left==0 && won.Count>=2?new Auction(won):null;
        }
    }
}
