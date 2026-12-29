using System;
using System.Linq;
namespace Concert {
    sealed partial class Records {
        public int Observation=-1;
        public int[] Tight,Recovered;
    }
    sealed partial class Council {
        bool MarketDebt(int i)=>S.Loans.Any(l=>l.Debtor==i && l.Issue>0 && l.Outstanding);
        bool Defending(int i){
            for(int j=0;j<W.Count;j++)
                if(ConfirmedWar(i,j) && W.Fronts[i,j].First==j)return true;
            return false;
        }
        bool ThinCash(int i){
            var me=W.Countries[i];
            return W.Active(i) && !me.Human && me.Net>0 && me.Deficit==0 && W.Bank.Raw(i)>=0 &&
                W.Bank.Raw(i)<me.Net*600L && SoundSeat(i) && !MarketDebt(i);
        }
        // A war chest and working capital are precautionary. No return on either
        // is booked. Structural deficits and the emergency fund are separate cases.
        void ObserveLiquidity(){
            if(S.Observation!=W.Turn-1 || S.Tight==null)S.Tight=new int[W.Count];
            if(S.Recovered==null)S.Recovered=Enumerable.Repeat(-1,W.Count).ToArray();
            for(int i=0;i<W.Count;i++){
                var me=W.Countries[i];
                bool safe=W.Active(i) && !me.Human && me.Net>0 && me.Deficit==0 && W.Bank.Raw(i)>=me.Net*1000L &&
                    !S.Loans.Any(l=>l.Debtor==i && l.Outstanding) && SoundSeat(i);
                int prior=S.Tight[i];
                S.Tight[i]=safe?Math.Max(-3,Math.Min(0,prior)-1):ThinCash(i)?Math.Min(3,Math.Max(0,prior)+1):0;
                if(S.Tight[i]<=-3)S.Recovered[i]=W.Turn;
            }
            S.Observation=W.Turn;
        }
        // Cover a liquidity episode once. A new loan for routine expenses
        // requires three consecutive healthy, unleveraged observations first.
        bool RecurringShortfall(int i){
            int last=S.Recovered==null?-1:S.Recovered[i];
            return S.Bonds.Any(b=>b.Borrower==i && b.Status==AuctionState.Placed && b.Use==Purpose.Operations && b.End>last);
        }
        bool EligibleIssuer(int i){
            var me=W.Countries[i];
            return W.Active(i) && !me.Human && me.Net>0 && me.Deficit==0 && W.Bank.Raw(i)>=0 &&
                SoundSeat(i) && !S.Loans.Any(l=>l.Debtor==i && (l.Outstanding || l.Status==Phase.Waiting)) &&
                !S.Rescues.Any(x=>x.Borrower==i && (x.Reserved>0 || x.Stage==Decision.Revision)) &&
                Promised(i)==0;
        }
        int OwnCap(int i,Purpose why){
            int extra=Risk(i)>=60?1:Risk(i)<25?-1:0;
            int baseRate=why==Purpose.Defence?5:why==Purpose.Investment?4:3;
            return baseRate+extra-(Gov(i).Policy==Doctrine.Independence?1:0);
        }
        static long Charge(int amount,int turns,int rate){
            var loan=new Loan{Amount=amount,Length=turns,Percent=rate};
            return loan.Projected()-amount;
        }
        bool Sustainable(int i,int amount,int term,int rate){
            if(amount<Bond.StartSize || amount>IssueLimit(i,term,rate))return false;
            long peak=Overhang(i)+CreditReading.Peak(amount,term,rate);
            // Stressed cash flow, without the hoped-for return on the investment.
            long net=W.Countries[i].Net;
            return peak*10000<=net*75L*(33+Risk(i)/5);
        }
        // The AI may accelerate an actual income-producing improvement. Compare
        // against waiting for its OWN cash or for ordinary production, whichever
        // comes first. The rush price falls during that wait, which is a cost of
        // rushing early. Do not send a buyout order on the player's behalf.
        int InvestmentNeed(int i,Venture work,bool closing,out long margin,int mandate=0){
            margin=0;
            if(work==null || work.Id==0 || work.Price<=0 || work.Income<=0 ||
                work.Turns<1 || work.Turns>100000 || work.Price>2147483)return 0;
            long net=W.Countries[i].Net;
            int lead=closing?0:2;
            int left=work.Turns-lead;
            if(left<=1 || net<=0)return 0;
            long price=closing || work.PriceAtClose<=0?work.Price:Math.Min(work.Price,work.PriceAtClose);
            long available=W.Bank.Raw(i)/1000L+net*lead;
            if(available>=price)return 0;
            long gap=price+net/5-available;
            if(gap<=0 || gap>500000)return 0;
            int amount=(int)((gap+Bond.Unit-1)/Bond.Unit)*Bond.Unit;
            if(closing && amount!=mandate){
                // No change to signed terms. A small cash variation can only
                // affect the cushion, never the ability to buy the improvement.
                long reserve=available+mandate-price;
                if(Math.Abs(gap-mandate)*20>mandate || reserve*100<15*net || reserve*100>30*net)return 0;
                amount=mandate;
            }
            // Waiting creates cash AND reduces the remaining rush price. Counting
            // only treasury growth would overestimate the number of turns saved.
            long saved=Math.Min(left,1+(gap*left-1)/(net*left+price));
            long advance=(price*saved+left-1)/left;
            margin=saved*work.Income*(68+Risk(i)/5)/100-advance;
            return amount;
        }
        bool Worthwhile(int i,Purpose use,int amount,int term,int rate,long margin){
            if(!Sustainable(i,amount,term,rate) || rate>OwnCap(i,use))return false;
            long interest=Charge(amount,term,rate);
            if(use==Purpose.Investment)return margin>interest*12/10+Math.Max(5,amount/100);
            if(!ThinCash(i))return false;
            if(use==Purpose.Defence)return Defending(i) && interest*4<=amount;
            return use==Purpose.Operations && !RecurringShortfall(i) && S.Tight!=null && S.Tight[i]>=2 &&
                   S.Observation>=W.Turn-1 && interest*8<=amount && Risk(i)>=25 &&
                   Gov(i).Policy!=Doctrine.Independence && W.Countries[i].Wars==0;
        }
        bool StillUseful(Bond b){
            int i=b.Borrower,amount=b.Target*Bond.Unit;
            long margin=0;
            if(b.Use==Purpose.Investment){
                var work=W.Projects?.Invoke(i)?.FirstOrDefault(x=>x!=null && x.Id==b.Project);
                if(InvestmentNeed(i,work,true,out margin,amount)!=amount)return false;
            }
            return Worthwhile(i,b.Use,amount,b.Term,b.Ceiling,margin);
        }
        void RaiseMoney(int i){
            if(!EligibleIssuer(i) || S.Bonds.Any(b=>b.Borrower==i && (b.Live ||
               W.Turn-b.End<Math.Max(6,Duration(b.Status==AuctionState.Placed?15:9)))))return;
            // A confirmed defensive emergency takes precedence over a profitable
            // buyout. Peace or restored liquidity still ends that mandate.
            if(ThinCash(i) && Defending(i) && RaiseReserve(i,Purpose.Defence))return;
            int chosenAmount=0,chosenTerm=0,chosenCap=0;
            ulong project=0;
            long best=0;
            foreach(var work in W.Projects?.Invoke(i)??Array.Empty<Venture>()){
                long margin;
                int amount=InvestmentNeed(i,work,false,out margin);
                if(amount<Bond.StartSize || margin<=0)continue;
                foreach(int term in new[]{5,10,20}){
                    for(int cap=OwnCap(i,Purpose.Investment);cap>=1;cap--){
                        if(!Worthwhile(i,Purpose.Investment,amount,term,cap,margin))continue;
                        long gain=margin-Charge(amount,term,cap);
                        if(gain>best || gain==best && work.Id<project){
                            chosenAmount=amount;chosenTerm=term;chosenCap=cap;best=gain;project=work.Id;
                        }
                        break;
                    }
                    if(chosenTerm==term && project==work.Id)break;
                }
            }
            if(project>0){
                Announce(i,chosenAmount,chosenAmount,chosenCap,chosenTerm,Purpose.Investment,project);
                return;
            }
            if(ThinCash(i) && W.Countries[i].Wars==0)RaiseReserve(i,Purpose.Operations);
        }
        bool RaiseReserve(int i,Purpose purpose){
            int rate=OwnCap(i,purpose);
            long net=W.Countries[i].Net;
            // Cover only the missing working capital with a 20% cushion,
            // never more than the previous one-turn operating mandate.
            long need=purpose==Purpose.Defence?net*3/2:Math.Min(net,net*6/5-W.Bank.Raw(i)/1000L);
            int debtLimit=(int)((long)W.Countries[i].Net*75*(33+Risk(i)/5)/10000);
            long peakLimit=100L*Math.Max(0,debtLimit-Overhang(i))/(20+rate);
            int requested=(int)Math.Min(Math.Min(need,peakLimit)/Bond.Unit*Bond.Unit,IssueLimit(i,5,rate));
            return Worthwhile(i,purpose,requested,5,rate,0) &&
                Announce(i,requested,Bond.Unit*((requested/Bond.Unit*4+4)/5),rate,5,purpose)!=null;
        }
        // No rival bids or foreign account balances enter the lender's decision.
        int AllocationLimit(int i){
            if(W.Countries[i].Net<=0 || W.Countries[i].Deficit>0 || Gov(i).Crisis || W.Countries[i].Revolution)return 0;
            return BondCapacity(i)*(25+Risk(i)/4)/100;
        }
        int RequiredReturn(int i,Bond b,int amount,int cap){
            int j=b.Borrower;
            if(cap<amount || amount<Bond.Unit || !Investor(i,j) || Facing(i,j) ||
                Rivalry(i,j)>=25 && !W.Friends(i,j) || b.Grade==3 && Risk(i)<50)return 13;
            RateDriver reason;
            int rate=MinimumRate(i,j,amount,b.Term,cap,out reason);
            return Math.Min(13,rate+b.Grade-1);
        }
        void InvestSurplus(int i){
            if(!W.Active(i) || W.Countries[i].Human)return;
            int cap=AllocationLimit(i);
            if(cap<Bond.Unit)return;
            var offers=S.Bonds.Where(b=>b.Live && b.Opened+2>W.Turn && W.AtPeace(i,b.Borrower) &&
                !b.Bids.Any(x=>x.Lender==i)).OrderBy(b=>b.Grade)
                .ThenByDescending(b=>Priority(i,b.Borrower)).ThenBy(b=>b.Term)
                .ThenBy(b=>(b.Borrower+W.Turn)%W.Count);
            foreach(var b in offers){
                int left=cap-Promised(i);
                if(left<Bond.Unit)break;
                int amount=Bond.Unit*Math.Min(3*b.Target/5,Math.Min(left/Bond.Unit,Math.Max(1,cap/(2*Bond.Unit))));
                int rate=RequiredReturn(i,b,amount,cap);
                if(rate<=b.Ceiling)BidFor(i,b.Borrower,b.Id,amount,rate);
            }
        }
        void MarketIdeas(){
            if(!MarketReady)return;
            if(!Perimetre125.Emissions){
                if(S.Bonds.Any(b=>b.Live && b.Use==Purpose.Operations))ObserveLiquidity();
                return;
            }
            ObserveLiquidity();
            for(int i=0;i<W.Count;i++)RaiseMoney(i);
            for(int i=0;i<W.Count;i++)InvestSurplus(i);
        }
        // A voluntary refinancing must pay the old lender directly, including
        // its coupon. Check the original maturity and remaining total again if
        // the creditor counters. Distressed restructurings follow separate rules.
        static bool SavesMoney(Loan old,Loan quote){
            if(old==null || !old.Outstanding || old.Misses!=0 || old.Arrears>0 ||
                old.Standstill || old.WantsGrace || old.GraceUsed || quote.Amount!=old.Payoff() ||
                quote.Percent>=old.Percent || quote.Length>old.Length-old.Period ||
                CreditReading.Peak(quote.Amount,quote.Length,quote.Percent)>old.Instalment())return false;
            long due=old.Balance+old.InterestDue;
            for(int k=0;k<old.Length-old.Period;k++)due+=Loan.Interest(old.Balance-k*(old.Amount/old.Length),old.Percent);
            return quote.Projected()+Math.Max(2,old.Balance/100)<due;
        }
        void SeekSavings(int i,Loan old){
            if(!MarcheHistorique125 || !SoundSeat(i) || old.Program>0 || old.Issue!=0 || old.Replaces!=0 ||
                old.Period<2 || old.Length-old.Period<4 || old.Percent<3 ||
                S.Loans.Any(l=>l.Debtor==i && (l.Status==Phase.Waiting ||
                     l.Replaces==old.Id && l.Opened>W.Turn-Math.Max(6,Duration(8)))))return;
            foreach(int j in Enumerable.Range(0,W.Count).Where(x=>x!=old.Creditor && W.AtPeace(i,x) &&
                !Facing(i,x) && (W.Friends(i,x) || Priority(i,x)>=12)).OrderByDescending(x=>Priority(i,x))){
                var draft=new Loan{Amount=old.Payoff(),Length=old.Length-old.Period,Replaces=old.Id,
                    Creditor=j,Debtor=i,Percent=Math.Max(1,OpeningRate(i,j,old.Length-old.Period))};
                RateDriver limit;
                if(draft.Percent>MaxRate(draft,out limit) || !SavesMoney(old,draft))continue;
                var proposal=Quote(i,j,i,draft.Amount,draft.Percent,draft.Length,old.Id);
                if(proposal!=null){proposal.Driver=RateDriver.Competition;proposal.Savings=true;break;}
            }
        }
    }
}
