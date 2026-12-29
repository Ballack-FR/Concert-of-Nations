using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Concert {
    sealed partial class Records {
        // Old saves start with no observations. Never infer an elimination date from
        // a missing diplomatic link or from an empire already gone at first load.
        public int[] GoneTurn103;
        public uint SeenAlive103;
        // Only days with a tier III mandate. Keys use the contribution snapshot date.
        public Dictionary<int,uint> AuraHolds103=new Dictionary<int,uint>();
        void CheckObservations103(){
            if(GoneTurn103!=null && GoneTurn103.Length!=Count || ((ulong)SeenAlive103>>Count)!=0 ||
               AuraHolds103==null || AuraHolds103.Any(e=>e.Key<0 || e.Key>Turn || e.Value==0 || ((ulong)e.Value>>Count)!=0))
                throw new InvalidDataException("Historique du Congrès invalide");
            if(GoneTurn103==null)return;
            for(int i=0;i<Count;i++){
                int date=GoneTurn103[i];
                if(date< -1 || date>Turn || date>=0 && (SeenAlive103&(1u<<i))==0)
                    throw new InvalidDataException("Date de disparition invalide");
            }
        }
    }
    sealed partial class Council {
        internal bool ObserveSeats103(bool duringTick=false){
            if(S.Turn!=W.Turn)return false;
            uint mask=0;
            bool changed=false;
            for(int i=0;i<W.Count;i++){
                uint bit=1u<<i;
                if(W.Active(i)){
                    S.SeenAlive103|=bit;
                    if(S.GoneTurn103!=null && S.GoneTurn103[i]>=0){S.GoneTurn103[i]=-1;changed=true;}
                }else if((S.SeenAlive103&bit)!=0){
                    if(S.GoneTurn103==null)S.GoneTurn103=Enumerable.Repeat(-1,W.Count).ToArray();
                    if(S.GoneTurn103[i]<0){S.GoneTurn103[i]=W.Turn;changed=true;}
                }
            }
            foreach(var r in S.Resolutions)
                if(InForce(r)==3)mask|=1u<<r.Attacker;
            S.AuraHolds103.TryGetValue(W.Turn,out uint previous);
            // A peace treaty or elimination can change participation before the next tick.
            // Never reopen a closed vote or disburse funds during a UI refresh.
            if(!duringTick && (changed || mask!=previous))
                foreach(var p in S.Rescues)if(p.Stage==Decision.Ballot)RefreshFundSeats(p);
            if(mask==previous)return changed;
            if(mask==0)S.AuraHolds103.Remove(W.Turn);
            else S.AuraHolds103[W.Turn]=mask;
            return true;
        }
    }
}
