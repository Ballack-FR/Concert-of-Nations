using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Concert {
    enum Coop15 {
        Talks,Humanitarian,Repayment,NewCredit,Subsidy,MilitaryAid,
        Strategic,Concession,Science,Transport,Luxury,Maps,Intelligence,OtherAgreement
    }
    // Each group contains the sellers whose deliveries the buyer must suspend.
    // Withhold is issued by the seller, so its direction must be reversed here.
    static class DeliveryHolds {
        internal static Dictionary<int,List<Rule>> ByBuyer(IEnumerable<Rule> rules){
            var rows=new Dictionary<int,List<Rule>>();
            foreach(var r in rules){
                if(r.Id>=0 || r.Kind!=Measure.Boycott && r.Kind!=Measure.Withhold)continue;
                var stop=r.Copy();
                if(r.Kind==Measure.Withhold){
                    stop.Issuer=r.Target;stop.Target=r.Issuer;stop.Kind=Measure.Boycott;
                }
                List<Rule> group;
                if(!rows.TryGetValue(stop.Issuer,out group))rows.Add(stop.Issuer,group=new List<Rule>());
                group.Add(stop);
            }
            // A seller may be subject to overlapping mandates. First effective
            // rule per seller wins, even when the shorter mandate expires first.
            foreach(var group in rows.Values)group.Sort((a,b)=>a.Target!=b.Target?
                a.Target.CompareTo(b.Target):b.Mask.CompareTo(a.Mask));
            return rows;
        }
        internal static bool Take(Rule r,int turn,int category,ref int last){
            if(r.Target==last || !r.Effective(turn) || (r.Mask&category)==0)return false;
            last=r.Target;
            return true;
        }
        internal static int Held(int level,int paid,int delivered){
            return Math.Max(0,level==3?delivered:Math.Min(paid,delivered));
        }
        internal static bool Increase(int desired,int boughtRaw){
            return desired>0 && desired*1000L>boughtRaw;
        }
        internal static int RemainingRaw(int total,int imported,long full,long limited){
            // Keep the original whole-unit rounding for II only.
            int left=Remaining(total,imported,full);
            int cap=imported-(total-left);
            int whole=(left-Remaining(left,cap,limited))/1000;
            return left-whole*1000;
        }
        internal static int Remaining(int total,int imported,long held){
            if(total<=0 || imported<=0 || held<=0)return total;
            return total-(int)Math.Min(Math.Min(total,imported),held);
        }
    }
    // Read-only projection. Only the implemented restrictions are shown in the ballot.
    readonly struct TradeScope {
        readonly int level,a,b;
        internal TradeScope(int level,int a,int b){this.level=level;this.a=a;this.b=b;}
        internal bool Freezes(Coop15 right){
            switch(right){
                case Coop15.NewCredit:case Coop15.Subsidy:case Coop15.MilitaryAid:return level>=1;
                case Coop15.Strategic:case Coop15.Concession:case Coop15.Transport:return level>=2;
                case Coop15.Science:case Coop15.Humanitarian:
                case Coop15.Luxury:case Coop15.Maps:case Coop15.Intelligence:case Coop15.OtherAgreement:return level>=3;
                default:return false;
            }
        }
        internal int SimulatedDelivery(Freight line){
            if((line.Buyer==a && line.Seller==b || line.Buyer==b && line.Seller==a) &&
               (line.Category==2 && Freezes(Coop15.Strategic) || line.Category==1 && Freezes(Coop15.Luxury)))
                return line.Delivered-DeliveryHolds.Held(level,line.Bought,line.Delivered);
            return line.Delivered;
        }
    }

    // A seat outside the electorate cannot be added once a vote has begun.
    // 0 is an explicit no. Silence never creates an obligation.
    sealed partial class Resolution {
        internal const int Outside=-2, Silent=-1, Window=2, Term=6;
        public int Requester=-1;
        public bool Retired;
        public int Id,Attacker,Defender,WarStart,Opened;
        public int[] Votes;
        // A missing entry predates the observation. Zero means no cancellations confirmed.
        public int?[] ClosedCards;
        internal int Closing=>Opened+Window;
        internal int Until=>Closing+Term;
        internal int Result(){
            int needed=Math.Max(2,Votes.Count(v=>v!=Outside)/2+1);
            for(int level=3;level>0;level--)
                if(Votes.Count(v=>v>=level)>=needed)return level;
            return 0;
        }
    }

    sealed partial class Records {
        public List<Resolution> Resolutions=new List<Resolution>();
        void CheckResolutions(){
            if(Resolutions==null || Resolutions.Count>Count*(Count-1)/2)
                throw new InvalidDataException("Scrutins invalides");
            VerifierScrutins132(Resolutions,false);
            VerifierArchives132();
        }
        void VerifierScrutins132(List<Resolution> scrutins,bool archives){
            var ids=new HashSet<int>();var fronts=new HashSet<int>();
            foreach(var r in scrutins){
                if(r==null || r.Id<=0 || r.Id>Serial || !ids.Add(r.Id) ||
                   r.Attacker<0 || r.Attacker>=Count || r.Defender<0 || r.Defender>=Count || r.Attacker==r.Defender ||
                   !archives && !fronts.Add(Math.Min(r.Attacker,r.Defender)*Count+Math.Max(r.Attacker,r.Defender)) ||
                   r.WarStart<0 || r.WarStart>r.Opened || r.Opened>Turn || r.Opened>int.MaxValue-8 ||
                   r.Votes==null || r.Votes.Length!=Count || r.Votes.Any(v=>v<Resolution.Outside || v>3) ||
                   r.Votes[r.Attacker]!=Resolution.Outside || r.Votes[r.Defender]!=Resolution.Outside ||
                   r.Requester< -1 || r.Requester>=Count ||
                   r.Requester>=0 && r.Requester!=r.Defender && r.Votes[r.Requester]==Resolution.Outside ||
                   r.Votes.Count(v=>v!=Resolution.Outside)<2)
                    throw new InvalidDataException("Mandat de coalition invalide");
                if(r.ClosedCards==null)continue;
                if(r.ClosedCards.Length!=Count)throw new InvalidDataException("Registre d’ambassade invalide");
                for(int seat=0;seat<Count;seat++){
                    int cards=r.ClosedCards[seat]??0;
                    if(cards<0 || cards>=(1<<AgreementGate.Count) ||
                       cards!=0 && (Turn<r.Closing || r.Result()!=3 || r.Votes[seat]!=3))
                        throw new InvalidDataException("Rupture d’accord invalide");
                }
            }
        }
    }

    sealed partial class Council {
        bool ThirdParty(int i,int aggressor,int victim){
            return W.AtPeace(i,aggressor) && W.AtPeace(i,victim);
        }
        bool SameWar(Resolution r)=>!r.Retired && FrontDuMandat139i(r);
        bool FrontDuMandat139i(Resolution r){
            if(!OriginalWar(r.Attacker,r.Defender))return false;
            var front=W.Fronts[r.Attacker,r.Defender];
            return front.First==r.Attacker && front.Start==r.WarStart;
        }
        internal int Convene(int aggressor,int victim,int requester=-1){
            if(W.Turn!=S.Turn || W.Turn>int.MaxValue-8 || S.Serial==int.MaxValue ||
               !MayCall(requester==-1?victim:requester,aggressor,victim))return 0;
            var votes=Enumerable.Range(0,W.Count).Select(i=>ThirdParty(i,aggressor,victim)?
                Resolution.Silent:Resolution.Outside).ToArray();
            // Replace the expired ballot or a previous war between the same empires.
            // Keep a single record per pair and a fresh ID for stale orders.
            Consigner132();
            S.Resolutions.RemoveAll(r=>r.Attacker==aggressor && r.Defender==victim ||
                                       r.Attacker==victim && r.Defender==aggressor);
            var motion=new Resolution{Id=++S.Serial,Attacker=aggressor,Defender=victim,Requester=requester,
                WarStart=W.Fronts[aggressor,victim].Start,Opened=W.Turn,Votes=votes,
                ClosedCards=Enumerable.Repeat<int?>(0,W.Count).ToArray()};
            S.Resolutions.Add(motion);
            return motion.Id;
        }
        internal bool CastResolution(int id,int level){
            int who=W.User;
            var r=S.Resolutions.Find(m=>m.Id==id);
            if(r==null || who<0 || level<0 || level>3 || S.Turn!=W.Turn || W.Turn>=r.Closing ||
               r.Votes[who]!=Resolution.Silent || !SameWar(r) || !ThirdParty(who,r.Attacker,r.Defender))return false;
            return r.Deposer136(who,level,W.Turn);
        }
        // Never persist an independent, mutable list of signatories.
        int InForce(Resolution r){
            return W.Turn>=r.Closing && W.Turn<r.Until && SameWar(r)?r.Result():0;
        }
        internal int Sanction(int a,int b)=>SanctionWindow(a,b,out _);
        int SanctionWindow(int a,int b,out int until){
            until=0;
            if(a==b || !W.Active(a) || !W.Active(b))return 0;
            int result=0;
            foreach(var r in S.Resolutions){
                int seat=r.Attacker==a?b:r.Attacker==b?a:-1;
                if(seat<0 || r.Votes[seat]<1)continue;
                int level=InForce(r);
                if(level>0 && r.Votes[seat]>=level){
                    result=Math.Max(result,level);
                    until=Math.Max(until,r.Until);
                }
            }
            return result;
        }
        internal TradeScope RestrictionsFor(int a,int b)=>new TradeScope(Sanction(a,b),a,b);
        int AgentVote(int i,Resolution r){
            var cabinet=Gov(i);
            if(cabinet.Interim || W.Friends(i,r.Attacker))return 0;
            int value=Priority(i,r.Defender)-Priority(i,r.Attacker);
            if(Shield(i)?.Contains(r.Defender)==true)value+=25;
            if(cabinet.LastEnemy==r.Attacker)value+=20;
            if(cabinet.Policy==Doctrine.Coalition || cabinet.Policy==Doctrine.Solidarity)value+=10;
            if(cabinet.Policy==Doctrine.Trade || cabinet.Policy==Doctrine.Independence)value-=10;
            int cost=SupplyDependence(i,r.Attacker);
            if(cabinet.Crisis)value-=20;
            if(value<12)return 0;
            if(W.Market==null || cost>=40 || value-cost<23)return 1;
            return value-cost>=47?3:2;
        }
        internal bool ServiceMandates(){
            if(!Rules109.Enabled(Modules109.Congress))return false;
            // La paix libère la paire. Une lecture interrompue suspend les effets.
            // Seul le même front peut les rétablir, sans décaler la clôture ni le terme.
            bool changed=S.Resolutions.RemoveAll(r=>W.AtPeace(r.Attacker,r.Defender))>0;
            foreach(var r in S.Resolutions){
                bool suspendu=!FrontDuMandat139i(r);
                if(r.Retired==suspendu)continue;
                r.Retired=suspendu;
                changed=true;
            }
            Consigner132();
            return changed;
        }
        void VoteAgents(){
            foreach(var r in S.Resolutions.Where(x=>W.Turn<x.Closing && SameWar(x))){
                for(int i=0;i<W.Count;i++){
                    if(!W.Countries[i].Human && r.Votes[i]==Resolution.Silent && ThirdParty(i,r.Attacker,r.Defender))
                        r.Deposer136(i,AgentVote(i,r),W.Turn);
                }
            }
        }
        // These rules are derived every turn. They cannot be lifted as individual boycotts.
        internal IEnumerable<Rule> CollectiveTrade(){
            // Distinct from positive individual rule IDs, even when two wars overlap.
            foreach(var r in S.Resolutions){
                int level=InForce(r);
                if(level<2)continue;
                for(int seat=0;seat<W.Count;seat++){
                    if(r.Votes[seat]<level || !W.Active(seat))continue;
                    foreach(var kind in new[]{Measure.Boycott,Measure.Withhold})
                        yield return new Rule{Id=-(1+(int)kind+2*(seat+32*(r.Attacker+32*(r.Defender+32*level)))),
                            Issuer=seat,Target=r.Attacker,Issued=r.Closing,
                            Kind=kind,Mask=level==2?2:3,Until=r.Until};
                }
            }
        }
    }
}
