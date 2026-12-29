namespace Concert {
    // Keep an offset, never the old dispatch or a row index to be re-opened.
    sealed class Return117 {
        internal readonly bool Mail,Tasks;
        internal readonly int First,Peer;
        internal bool Civil40=false;
        internal int BoardTarget40=-1, BoardSince40;
        internal bool Garantie125;
        internal PositionAppel136 Position136;
        internal Return117 Courrier125;
        internal bool Board40=>BoardTarget40>=0;
        internal Return117(bool mail,bool tasks,int first,int peer=-1){
            Mail=mail;Tasks=!mail && tasks;First=System.Math.Max(0,first);
            Peer=peer;
        }
        internal bool GlobalMail=>Mail && Peer<0;
        internal int Commerce(int mode,int remaining)=>Tasks && remaining>0?(mode==2?Air31.Taches:3):mode;
        internal static int Draft(Panel p,Order order,DecisionResult result,int peer){
            if(p==null || order==null || p.Generation!=order.Generation || p.Who!=order.Who ||
                p.Turn!=order.Turn || peer>=0 && peer!=order.Other || p.Revision<order.Revision)return AnswerSlip.Closed;
            if(result==null || !ReferenceEquals(result.Command,order) || p.Revision==order.Revision)return AnswerSlip.Pending;
            return result.Accepted?AnswerSlip.Recorded:AnswerSlip.Refused;
        }
    }
}
