using System;
using Box=Concert.Access.Box;

namespace Concert {
    // Measured in native view units. Keep the existing widths and the same centre,
    // height and baseline. The narrower alternative never moves a stock control.
    internal readonly struct NativeRow16 {
        internal readonly Box Full,Extension;
        internal readonly float Offset;
        readonly int added;
        internal bool Valid=>Extension.Valid;
        NativeRow16(Box row,float dx,float width,int count){
            added=count;Offset=dx;
            Full=new Box(row.X+dx,row.Y,row.W+width,row.H);
            Extension=new Box(row.Right+dx,row.Y,width,row.H);
        }
        internal static NativeRow16 Join(Box view,Box bounds,Box row,int count,bool center=true,bool single=false){
            if(!view.Contains(row) || !bounds.Valid || count<3 || count>5 || row.H<24 || row.H>60 ||
                row.X<bounds.X || row.Right>bounds.Right || row.Y<bounds.Y-2 || row.Bottom>bounds.Bottom+3)return default;
            int extra=count==3 && !single?2:1;
            float cell=(float)Math.Round(row.W/count);
            float min=count==3?120:96;
            if(cell<min || cell>360)return default;
            if(!center)cell=Math.Min(cell,(float)Math.Floor((bounds.Right-4-row.Right)/extra));
            if(cell<min)return default;
            float width=cell*extra;
            var fit=new NativeRow16(row,center?-(float)Math.Round(width*.5f):0,width,extra);
            return fit.Full.X>=bounds.X+4 && fit.Full.Right<=bounds.Right-4 && view.Contains(fit.Full)?fit:default;
        }
        // A fixed strip keeps its own controls exactly where they already were.
        // On a translated strip, protect interactive targets even inside it.
        internal bool Overlap96(Box b,bool input){
            if(!Full.Conflicts(b))return false;
            if(Offset==0)return Extension.Conflicts(b) && b.Right>Extension.X;
            return input || b.X<Full.X-Offset || b.Right>Extension.X-Offset;
        }
        internal Box HitAbove(Box b,bool plainControl){
            // The title and panels sometimes exactly touch the row.
            if(b.Bottom<=Full.Y || b.Y>=Full.Bottom || b.Right<=Full.X || b.X>=Full.Right)return Extension;
            // Only a broad panel below a stationary diplomatic strip can
            // share the ink of its lower edge. Keep its input area intact.
            if(!plainControl || Offset!=0 || added!=1 || !PanelEdge(Full,b) ||
                b.X>Extension.X || b.Right<Extension.Right)return default;
            float h=(float)Math.Floor(b.Y-Extension.Y-2);
            return h>=20?new Box(Extension.X,Extension.Y,Extension.W,h):default;
        }
        internal Box Tab(int i){
            if(i<0 || i>=added)return default;
            float width=Extension.W/added;
            return new Box(Extension.X+i*width,Extension.Y,width,Extension.H);
        }
        // UILabel can extend into the tab row by its empty margins. Use only
        // text metrics supplied by the game. A small allowance covers rounded
        // baselines, accents and edge effects. Unknown metrics never free space.
        internal static Box Ink(Box inner,float w,float h,float horizontal,float vertical){
            if(!inner.Valid || !(w>0 && h>0 &&
                horizontal>=0 && horizontal<=1 && vertical>=0 && vertical<=1))return inner;
            float x=inner.X+(inner.W-w)*horizontal;
            float y=inner.Y+(inner.H-h)*vertical;
            float pad=Math.Min(5,Math.Max(2,h*.14f));
            // A long translated line may overflow horizontally. Conservatively
            // protect all of that width without also claiming its empty height.
            var occupied=new Box(x-2,y-pad,w+4,h+pad*2);
            return occupied.Valid?occupied:inner;
        }
        static bool PanelEdge(Box row,Box b){
            return b.W>=row.W*.4f && b.H>=row.H*3 && b.Y>=row.Bottom-row.H*.25f;
        }
        // Only applied to images. Interactive components and text never use this exemption.
        internal static bool Decor(Box row,Box image){
            return image.Contains(row) || image.H<=3 && image.Y>=row.Bottom-4 || PanelEdge(row,image);
        }
    }
}
