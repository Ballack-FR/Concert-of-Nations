using System;
using System.Linq;

namespace Concert {
    sealed partial class Council {
        const string FundSuspension="Financement suspendu par le Congrès";

        // The institution applies the mandate itself, independent of which
        // governments signed it. Individual trade restrictions do not count.
        public int FundSanctionLevel(int who){
            if(!W.Active(who))return 0;
            int level=0;
            foreach(var r in S.Resolutions)
                if(r.Attacker==who)level=Math.Max(level,InForce(r));
            return level;
        }

        // Only uncast seats can be suspended. Keep the final electorate on the
        // dossier so that a later expiry cannot invalidate an approved draw.
        bool RefreshFundSeats(Rescue p){
            foreach(var s in p.Seats)
                s.Suspended=s.Vote==0 && (!Participates(s.Empire) || FundSanctionLevel(s.Empire)>=3);
            if(p.Eligible>=(p.Pair117?1:2))return true;
            FundState(p,Decision.Stopped,p.Pair117?Finances136.MotifDuo:"Deux autres membres connus sont requis");
            return false;
        }

        // Price only a real additional vote gain. The normal target, cash
        // budget and capital ceiling remain binding when no gain is visible.
        int FundContribution(int i,int quota,int limit){
            var me=W.Countries[i];
            int target=Math.Max(25,me.Net);
            int normal=Math.Min(limit,Math.Max(0,target-quota));
            if(me.AuraStock103<=0 || limit<=normal || FundSanctionLevel(i)>=3)return normal;
            var policy=Gov(i).Policy;
            int ambition=(me.Has(32)?1:0)+(policy==Doctrine.Hegemony || policy==Doctrine.Expansion?1:0);
            if(ambition==0)return normal;
            int more=(int)Math.Min(limit,target+(long)target*ambition/4-quota);
            if(more<=normal || more<FundRule16.MinShare)return normal;
            int capital=S.Shares.Where(q=>q.Closed<0 && q.Leave<0).Sum(q=>q.Apport139i);
            quota=Member(i)?.Apport139i??0;
            int baseline=normal<FundRule16.MinShare?0:normal;
            int before=Aura102.Bonus(me.AuraStock103,quota+baseline,capital+baseline);
            return Aura102.Bonus(me.AuraStock103,quota+more,capital+more)>before?more:normal;
        }
    }
}
