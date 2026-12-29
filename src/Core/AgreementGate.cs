namespace Concert {
    // Constants are checked against the installed enums before enabling the hooks.
    static class AgreementGate {
        internal const int Arms=1,Cooperation=3,Accepted=2,Frozen=3;
        internal const int Count=6;
        internal static bool CanAnswer(int kind,int pending,int status,int state)=>
            Target(kind) && state==1 && kind==pending && (status==1 || status==2);
        internal static int Close(bool held,int kind,int state,int pending,int status){
            if(!held || !Target(kind))return -1;
            if(state==Accepted || state==Frozen)return 4;
            return CanAnswer(kind,pending,status,state)?3:-1;
        }
        static bool Target(int kind)=>kind>=0 && kind<Count;
        internal static int Effective(bool held,int kind,int state)=>
            held && state==Accepted && Target(kind)?Frozen:state;
        internal static bool Locked(bool held,int kind,int action,int pending)=>
            held && action>=0 && action<=2 && (Target(kind) || action!=0 && Target(pending));
    }
}
