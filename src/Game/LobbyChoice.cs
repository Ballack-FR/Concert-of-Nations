namespace Concert {
    // The lobby and the first native save can run on different threads.
    // Keep an opaque identity only. No Unity calls while holding this lock.
    sealed class LobbyChoice109 {
        readonly object sync=new object();
        object session,confirmedSession;
        bool selectedExplicit,pendingExplicit;
        Modules109 selected=Salon110.Public, pending=Salon110.Public;
        internal void Enter(object current){
            lock(sync){
                if(current!=null && ReferenceEquals(session,current))return;
                session=current;
                confirmedSession=null;
                selectedExplicit=pendingExplicit=false;
                selected=pending=Salon110.Public;
            }
        }
        internal Modules109 Value(object current){
            lock(sync)return ReferenceEquals(session,current)?selected:Salon110.Public;
        }
        internal void Apply(object current,Modules109 value,bool chosen){
            lock(sync){
                if(current!=null && ReferenceEquals(session,current) && (value&~Salon110.Public)==0){
                    selected=value;
                    selectedExplicit=chosen;
                }
            }
        }
        // Snapshot the applied choice and publish it as one operation. A save
        // cannot observe partially reset settings while Ready is being handled.
        internal void Ready(object current,bool confirmed){
            lock(sync){
                if(current!=null && ReferenceEquals(session,current)){
                    confirmedSession=confirmed?current:null;
                    pending=confirmed?selected:Salon110.Public;
                    pendingExplicit=confirmed && selectedExplicit;
                }
            }
        }
        // The native lobby closes before the first save. Preserve only the
        // confirmed snapshot. A new session or an actual load calls Clear.
        internal void Close(){
            lock(sync){
                session=null;
                selectedExplicit=false;
                selected=Salon110.Public;
            }
        }
        internal void Clear(){Enter(null);}
        internal Modules109? TakeConfirmed(out object origin,out bool chosen){
            lock(sync){
                origin=confirmedSession;
                chosen=origin!=null && pendingExplicit;
                selectedExplicit=pendingExplicit=false;
                var result=pending;
                session=confirmedSession=null;
                selected=pending=Salon110.Public;
                return origin==null?(Modules109?)null:result;
            }
        }
    }
}
