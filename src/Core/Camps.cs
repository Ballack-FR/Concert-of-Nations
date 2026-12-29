using System;
using System.Collections.Generic;
using System.Linq;

namespace Concert {
    interface ICampSurvey117 {
        IEnumerable<Camp117> Settlements117();
    }

    readonly struct Camp117 {
        internal readonly ulong Key;
        internal readonly bool Building;
        internal Camp117(ulong key,bool building){Key=key;Building=building;}
    }

    sealed partial class Records {
        // -1 marks an observed worksite. A non-negative value is the first
        // completed turn. An existing camp of unknown age has no entry.
        public Dictionary<ulong,int> Camps117=new Dictionary<ulong,int>();

        internal bool Survey117(IEnumerable<Camp117> settlements,int turn){
            var next=new Dictionary<ulong,int>();
            foreach(var camp in settlements){
                if(camp.Key==0)continue;
                if(camp.Building)next[camp.Key]=-1;
                else if(Camps117.TryGetValue(camp.Key,out int finished)){
                    if(finished<0)finished=turn;
                    if(turn-finished<2)next[camp.Key]=finished;
                }
            }
            if(next.Count==Camps117.Count && next.All(x=>Camps117.TryGetValue(x.Key,out int old) && old==x.Value))return false;
            Camps117=next;
            return true;
        }

        internal bool Priority117(ulong key,int turn)=>
            key!=0 && Camps117.TryGetValue(key,out int finished) && (finished<0 || turn-finished<2);
    }
}
