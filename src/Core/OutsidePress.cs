namespace Concert {
    // The native UI owns the target. Concert only checks the visible region,
    // keeps the down/up pair together and stops it before the map.
    sealed class OutsidePress99 {
        int forwarded;
        bool valid;
        object initialTarget;
        int? initialMandatory;
        float startX,startY;
        bool absorbed;
        internal bool LeaveDesk {get;private set;}
        internal bool BlockOtherDown(object responder)=>forwarded==33 && initialTarget!=null && !ReferenceEquals(initialTarget,responder);
        internal bool Received(bool inside,bool interactive,object responder=null){
            if(forwarded!=34)return false;
            if(CancelRelease || initialTarget!=null && !ReferenceEquals(initialTarget,responder))return true;
            LeaveDesk|=inside && interactive;
            return false;
        }
        internal void Absorb(){absorbed=true;}
        internal bool Consume(int id,int key){
            if(!absorbed || key!=0 || id!=34 && id!=33)return false;
            if(id==34)absorbed=false;
            return true;
        }
        internal bool Held {get;private set;}
        internal bool CancelRelease=>forwarded==34 && !valid;
        internal static bool Hit(Access.Box view,Access.Box desk,float x,float y,bool covered,bool reserved){
            return covered && !reserved && view.Valid && desk.Valid &&
                x>=view.X && x<view.Right && y>=view.Y && y<view.Bottom &&
                (x<desk.X || x>desk.Right || y<desk.Y || y>desk.Bottom);
        }
        internal void Clear(){initialTarget=null;initialMandatory=null;absorbed=LeaveDesk=Held=valid=false;forwarded=0;}
        internal bool RequestDetach(){valid=false;LeaveDesk=false;return !Held && !absorbed;}
        internal bool Before(int id,int key,float x,float y,bool hit,object target=null,int? mandatory=null){
            forwarded=0;
            if(Held && (id==40 || id==34 && key==0)){
                float dx=x-startX,dy=y-startY;
                valid&=hit && ReferenceEquals(initialTarget,target) && initialMandatory==mandatory && dx*dx+dy*dy<25;
            }
            if(key!=0 || id!=33 && id!=34)return false;
            if(id==33){
                if(Held){valid=false;return false;}
                if(!hit)return false;
                initialTarget=target;initialMandatory=mandatory;startX=x;startY=y;Held=valid=true;
            }else if(!Held)return false;
            forwarded=id;
            return true;
        }
        internal bool After(int id,int key){
            if(forwarded==0 || id!=forwarded || key!=0)return false;
            forwarded=0;
            if(id==34)Clear();
            return true;
        }
    }
}
