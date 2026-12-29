using System;
using System.Linq;
namespace Concert {
    sealed partial class Records {
        [Newtonsoft.Json.JsonIgnore] internal SeatSession Authority;
    }
    // One authority for one turn, used in the offline replay harness. A future host
    // must supply an authenticated identity separately from the request. There is
    // no socket, lobby or second simulation loop here.
    sealed class SeatSession {
        readonly Records state;
        readonly Frame world;
        readonly int turn,generation;
        readonly string game;
        readonly bool[] humans;
        bool retired;
        public int Revision{get;private set;}
        internal SeatSession(Records state,Frame world,int generation,int revision,int[] replaced=null){
            if(world==null || state==null || state.Count!=world.Count || state.Turn!=world.Turn ||
               state.LastTick!=world.Turn || revision<0 || generation<1)throw new ArgumentException("Session de décision invalide");
            var previous=state.Authority;
            if(previous!=null && (generation<previous.generation ||
                generation==previous.generation && previous.turn==world.Turn))
                throw new ArgumentException("Session de décision périmée");
            if(replaced!=null && (replaced.Any(x=>x<0 || x>=world.Count) ||
               previous!=null && generation<=previous.generation))throw new ArgumentException("Relève sans nouvelle autorité");
            this.state=state;this.world=world;this.generation=generation;this.Revision=revision;
            game=state.Game;turn=world.Turn;
            humans=world.Countries.Select(c=>c.Human).ToArray();
            if(previous!=null)previous.retired=true;
            if(previous!=null && generation!=previous.generation && replaced==null)
                replaced=Enumerable.Range(0,world.Count).Where(i=>humans[i] || previous.humans[i]).ToArray();
            if(state.Bonds.Count>0)new Council(state,world).RecheckOwners(replaced);
            state.Authority=this;
        }
        Council Controller(int seat){
            if(retired || !ReferenceEquals(state.Authority,this) || game!=state.Game || turn!=state.Turn || turn!=world.Turn || state.LastTick!=turn ||
               !humans.SequenceEqual(world.Countries.Select(c=>c.Human))){retired=true;return null;}
            var view=world.ForSeat(seat);
            return view==null?null:new Council(state,view);
        }
        int PersonalRevision(int seat){
            if(seat<0 || seat>=world.Count)return -1;
            int local=state.PrivateTurn==turn?state.PrivateChanges[seat]:0;
            return local>int.MaxValue-Revision?-1:Revision+local;
        }
        internal Panel View(int seat){
            var c=Controller(seat);
            return c?.Project(seat,generation,PersonalRevision(seat));
        }
        internal bool Submit(string campaign,int authenticatedSeat,Order request){
            int seen=PersonalRevision(authenticatedSeat);
            if(seen<0 || seen==int.MaxValue || campaign!=game || request==null || authenticatedSeat!=request.Who ||
                request.Generation!=generation || request.Revision!=seen || request.Turn!=turn ||
                !state.Unchanged(state.CashSequence) || !Enum.IsDefined(typeof(Act),request.Action))return false;
            var c=Controller(authenticatedSeat);
            if(c==null || !OrderContact.Allows(c.Project(authenticatedSeat,generation,seen),request,-1,
                j=>world.Met(authenticatedSeat,j)))return false;
            // Do not change any other player's revision or trigger pending responses
            // when a sealed offer is lodged. Persist replay protection for this turn.
            if(request.PrivateBid){
                if(!c.Execute(request,generation,seen))return false;
                if(state.PrivateTurn!=turn){state.PrivateTurn=turn;state.PrivateChanges=new int[world.Count];}
                state.PrivateChanges[authenticatedSeat]++;
                return true;
            }
            ReplyNote result;
            Revision++;
            return c.Apply(request,generation,seen,out result);
        }
    }
}
