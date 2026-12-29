using System;
using Box=Concert.Access.Box;

namespace Concert {
    // The control stays in the game's coordinate space. Only the junction with
    // the Concert panel and its underline are painted in physical pixels.
    internal readonly struct AgendaTab100 {
        internal readonly Box Join,Line;
        AgendaTab100(Box join,Box line){Join=join;Line=line;}
        internal static AgendaTab100 Fit(Box view,Box cell,float textWidth,int w,int h,float top){
            if(!view.Contains(cell) || w<=0 || h<=0 || !(textWidth>0) || float.IsInfinity(textWidth))return default;
            float sx=w/view.W,sy=h/view.H;
            if(!(Math.Abs((cell.Bottom-view.Y)*sy-top)<1.01f))return default;
            float left=(float)Math.Round((cell.X-view.X+2)*sx);
            float right=(float)Math.Round((cell.Right-view.X-2)*sx);
            float depth=(float)Math.Ceiling(5*sy);
            if(depth>cell.H*sy/3 || right-left<8)return default;
            var join=new Box(left,top-depth,right-left,depth);
            float width=Math.Min(join.W-4,Math.Max(1,(float)Math.Round(textWidth*sx)));
            float x=(float)Math.Ceiling((left+right-width)/2);
            float thickness=Math.Max(1,(float)Math.Round(2*sy));
            return new AgendaTab100(join,new Box(x,top-thickness,width,thickness));
        }
    }
}
