using System;
namespace Concert {
    sealed class Permit {
        public readonly object World,Session;
        public readonly string Id;
        public readonly int Turn,Local,Generation;
        public readonly long Time;
        public Permit(object world,string id,int turn,int local,int generation,long milliseconds,object session){
            World=world;Session=session;Id=id;Turn=turn;Local=local;Generation=generation;Time=milliseconds;
        }
        public bool Shows(Panel current){
            return current!=null && current.Generation==Generation && current.Turn==Turn && current.Who==Local;
        }
        public bool SameSeat(Permit other){
            return other!=null && Local==other.Local && Generation==other.Generation && Id==other.Id &&
                Object.ReferenceEquals(World,other.World) && Object.ReferenceEquals(Session,other.Session);
        }
        public bool Match(object world,string id,int turn,int local,int generation,long milliseconds,bool online,bool main){
            return !online && main && world!=null && Object.ReferenceEquals(World,world) && !String.IsNullOrEmpty(Id) &&
                Id==id && Local>=0 && Local==local && Generation==generation && Turn==turn &&
                milliseconds>=Time && milliseconds-Time<=2500;
        }
    }
}
