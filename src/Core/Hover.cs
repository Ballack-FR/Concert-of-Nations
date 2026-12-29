namespace Concert {
    // At most one hot region per layer. Forget the previous control as soon
    // as the pointer moves. No list, clock update or allocation while idle.
    static class Hover16 {
        internal struct Motion {
            Access.Box region;
            string label;
            int frame;
            long began;
            internal float Read(Access.Box area,string key,int tick,long now){
                if(region.X!=area.X || region.Y!=area.Y || region.W!=area.W || region.H!=area.H ||
                    label!=key || tick-frame>1 || tick<frame || now<began){
                    region=area;label=key;began=now;
                }
                frame=tick;
                long elapsed=now-began;
                if(elapsed>=110)return 1;
                float left=1-elapsed/110f;
                return 1-.75f*left*left;
            }
        }
        // Full list rows and compact account rows. Short choices, sub-tabs
        // and square symbols each have an independent visual treatment.
        internal static bool Row(Access.Box area)=>area.W>=250 && area.H>=40 && area.H<=72;
        internal static bool Readable(Access.Box area,bool live,bool control)=>
            !live && !control && area.W>=45 && area.H>=16 && area.H<=62;
    }
}
