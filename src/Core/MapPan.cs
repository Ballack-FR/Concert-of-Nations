namespace Concert {
    // A tile click and a map drag share the primary button. Once a drag
    // starts, returning to the initial pixel must never confirm the tile.
    sealed class MapPan96 {
        internal int Button {get;private set;}=-1;
        float startX,startY;
        bool dragged;
        internal void Reset(){Button=-1;dragged=false;}
        internal bool Begin(int key,float x,float y,bool clear){
            if(Button!=-1 || !clear || key!=0 && key!=2){Reset();return false;}
            Button=key;startX=x;startY=y;
            return true;
        }
        internal bool Move(float x,float y){
            if(Button<0)return false;
            float dx=x-startX,dy=y-startY;
            if(dx*dx+dy*dy>=25)dragged=true;
            return dragged;
        }
        internal bool End(int key,float x,float y){
            bool click=Button==0 && key==0 && !Move(x,y);
            Reset();return click;
        }
        // Keep configured propulsion (including analogue sticks). Supply
        // a direction only if the modal filter stopped the keyboard action.
        internal static float Axis(float native,bool negative,bool positive)=>
            native!=0?native:negative==positive?0:negative?-1:1;
    }
}
