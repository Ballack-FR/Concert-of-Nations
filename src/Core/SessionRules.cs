using System;
namespace Concert {
    enum CongressPhase { Unknown, Base, Disabled, Waiting, Open }

    // Rebuilt from the loaded sandbox. Neither ownership on Steam nor a mod.io
    // folder is an indication that a game rule is actually available this turn.
    struct SessionRules {
        internal CongressPhase Congress;
        internal bool Inspected;
        internal bool Agents;
        internal bool? PeacefulMode,Vassalization;
        internal bool Peaceful=>PeacefulMode!=false;
        internal static bool? ReadOption(bool present,string value){
            if(!present)return null;
            bool parsed;
            return bool.TryParse(value,out parsed)?parsed:(bool?)null;
        }
        internal static SessionRules Detect(int? contents,int diplomacyNumber,bool? peaceful,bool? vassals,
            Func<CongressPhase> votes,Func<bool> agents){
            var result=new SessionRules{Inspected=true,PeacefulMode=peaceful,Vassalization=vassals};
            if(!contents.HasValue || diplomacyNumber<=0 || diplomacyNumber>=32)return result;
            if((contents.Value & (1<<diplomacyNumber))==0){
                result.Congress=CongressPhase.Base;
                return result;
            }
            try{result.Congress=votes();}
            catch(Exception){result.Congress=CongressPhase.Unknown;}
            // The Congress can be deliberately disabled on a map with active spies.
            try{result.Agents=agents();}
            catch(Exception){result.Agents=false;}
            return result;
        }

        internal Dispute Check(Dispute claim,int actor,int target,Func<int,int,bool> pending){
            if(claim!=null && Congress!=CongressPhase.Base && Congress!=CongressPhase.Disabled)
                claim.Arbitration=pending(actor,target);
            return claim;
        }
    }

    sealed partial class Frame {
        internal SessionRules Rules;
        public bool CongressOpen {
            get=>Rules.Congress==CongressPhase.Open;
            set=>Rules.Congress=value?CongressPhase.Open:CongressPhase.Waiting;
        }
        bool initiatives=true;
        public bool MilitaryInitiatives {
            get=>initiatives && !Rules.Peaceful;
            set=>initiatives=value;
        }

        // A missing reading is not evidence that an earlier rejection has expired.
        // This set belongs to the current snapshot only, never to the saved game.
        bool[,] unreadClaims;
        internal bool Unread(int actor,int target)=>unreadClaims!=null && unreadClaims[actor,target];

        internal int ReadClaims(Func<int,int,Dispute> demand,Func<int,int,bool> pending){
            Array.Clear(Disputes,0,Disputes.Length);
            unreadClaims=null;
            int unreadable=0;
            for(int i=0;i<Count;i++)for(int j=0;j<Count;j++){
                if(!AtPeace(i,j) || Relation[i,j]!=2 || Relation[j,i]!=2)continue;
                // Failure to check arbitration vetoes this pair, never the other pairs.
                try{Disputes[i,j]=Rules.Check(demand(i,j),i,j,pending);}
                catch(Exception){
                    if(unreadClaims==null)unreadClaims=new bool[Count,Count];
                    unreadClaims[i,j]=true;unreadable++;
                }
            }
            return unreadable;
        }
    }
}
