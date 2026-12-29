using System;
namespace Concert {
    sealed partial class Council {
        // This score only prices a voluntary Concert commitment. The game's own diplomatic
        // scores, war support, war eligibility, objectives and orders are never written here.
        internal int Rivalry(int actor,int other){
            if(!W.Met(actor,other))return 0;
            var me=W.Countries[actor];
            var peer=W.Countries[other];
            if(me.Human || me.Era<1 || !me.Fame.HasValue || !peer.Fame.HasValue ||
                me.Fame.Value<=0 || peer.Fame.Value<=0)return 0;
            var g=Gov(actor);
            if(g.Crisis || g.Interim)return 0;
            // Each empire compares only itself and its own contacts. No global ranking.
            long best=me.Fame.Value;
            for(int j=0;j<W.Count;j++){
                if(!W.Met(actor,j))continue;
                best=Math.Max(best,W.Countries[j].Fame.GetValueOrDefault());
            }
            if(100L*peer.Fame.Value<88L*best)return 0;
            int stake;
            switch(g.Policy){
                case Doctrine.Expansion:case Doctrine.Hegemony:stake=26;break;
                case Doctrine.Regional:case Doctrine.Opportunism:stake=16;break;
                case Doctrine.Revanche:stake=other==g.LastEnemy?22:5;break;
                case Doctrine.Independence:stake=12;break;
                case Doctrine.Alignment:case Doctrine.Solidarity:case Doctrine.Loyalty:
                case Doctrine.Trade:case Doctrine.Coalition:stake=0;break;
                default:stake=6;break;
            }
            if(me.Has(32))stake+=6;
            if(me.Has(256))stake+=4;
            if(me.Has(8))stake-=6;
            if(me.Has(16))stake-=8;
            if(me.Has(64))stake-=4;
            if(me.Fame.Value*100L<60L*best && g.Policy!=Doctrine.Hegemony)stake/=2;
            if(W.Friends(actor,other))stake=stake*2/3;
            return Range(stake,0,36);
        }
    }
}
