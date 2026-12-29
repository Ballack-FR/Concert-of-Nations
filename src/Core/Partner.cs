using System.Linq;
namespace Concert {
    // Lives on the presentation thread. The game alone binds and animates the two models.
    sealed class EmbassyVisit {
        internal const int Wait=0,Match=1,Close=2;
        int local,turn,generation,firstFrame=-1;
        bool spaced;
        long start;
        internal int Target{get;private set;}=-1;
        internal bool Waiting{get;private set;}
        internal static bool Known(Panel p,int other){
            return p!=null && p.Revision>=0 && other>=0 && other!=p.Who && other!=p.Institution &&
                p.Links!=null && p.Links.Any(l=>l.Empire==other);
        }
        internal static int Pair(Panel p,bool moving,int window,int localCursor,int otherCursor,int left,int right){
            return !moving && Known(p,window) && localCursor==p.Who && left==p.Who &&
                right==window && otherCursor==window?window:-1;
        }
        void ForgetPair(){firstFrame=-1;spaced=false;}
        internal void Clear(){Target=-1;Waiting=false;ForgetPair();}
        internal bool Attach(Panel p,int other){
            if(Waiting || !Known(p,other))return false;
            local=p.Who;turn=p.Turn;generation=p.Generation;Target=other;ForgetPair();
            return true;
        }
        internal bool Begin(Panel p,int other,long now){
            if(other==Target || Target>=0 && !Current(p) || !Attach(p,other))return false;
            Waiting=true;start=now;return true;
        }
        bool Current(Panel p){
            return Known(p,Target) && local==p.Who && turn==p.Turn && generation==p.Generation;
        }
        internal bool Ready(Panel p,int actual){
            // A render between two updates can disprove a match but must never
            // count as a second confirmation or authorize an early click.
            if(Waiting && (actual!=Target || !Current(p)))ForgetPair();
            return !Waiting && actual==Target && Current(p);
        }
        internal bool TimedOut(Panel p,long now)=>Waiting && Current(p) && now-start>=2400;
        internal int Observe(Panel p,int actual,long now,int frame){
            if(!Waiting)return Ready(p,actual)?Match:Close;
            if(!Current(p) || now<start || TimedOut(p,now))return Close;
            if(actual!=Target){ForgetPair();return Wait;}
            if(frame<firstFrame)ForgetPair();
            if(firstFrame<0){firstFrame=frame;return Wait;}
            if(frame==firstFrame)return Wait;
            // With a sparse update cadence require one more distinct sample
            // instead of waiting indefinitely for two adjacent frame numbers.
            if(!spaced && frame-firstFrame>1){spaced=true;firstFrame=frame;return Wait;}
            Waiting=false;return Match;
        }
    }
}
