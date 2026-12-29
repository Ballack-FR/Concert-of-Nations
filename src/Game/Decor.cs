using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // Compact colour ramps and rounded controls rendered in the game's own GUI pass.
        Texture2D copper,blue,shade,mist,thread,bar,frontShade,crestEdge,crestRight,chamberTone100;
        static readonly Color Brass=new Color32(239,210,155,255),Silk=new Color32(241,244,249,255);
        static Color32 PaintTint(DiplomacyTheme.Tint tint,float opacity=1){
            return new Color32(tint.R,tint.G,tint.B,(byte)(255*opacity));
        }
        static void HintBackground(Rect box,float opacity=1){
            var shadow=new Rect(box.x-1,box.y+2,box.width+2,box.height);
            Tile(shadow,new Color32(19,16,14,(byte)(72*opacity)),5);
            Tile(box,PaintTint(DiplomacyTheme.HintPanel,opacity),4);
        }
        static Texture2D Ramp(Color a,Color b,bool horizontal=false,bool symmetric=false){
            var t=new Texture2D(horizontal?128:1,horizontal?1:128,TextureFormat.RGBA32,false);
            var col=new Color[128];
            for(int i=0;i<col.Length;i++){
                float f=i/127f;
                col[i]=Color.Lerp(a,b,symmetric?1-Mathf.Abs(2*f-1):horizontal?f:1-f);
            }
            t.SetPixels(col);t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;t.Apply(false,true);
            return t;
        }
        void Ramps(){
            if(copper!=null)return;
            copper=Ramp(PaintTint(DiplomacyTheme.CopperTop),PaintTint(DiplomacyTheme.CopperBottom));
            chamberTone100=Ramp(new Color32(48,63,87,251),new Color32(45,42,71,99));
            blue=Ramp(new Color32(46,70,100,244),new Color32(25,49,78,244));
            shade=Ramp(new Color32(42,64,92,DiplomacyTheme.HeadOpacity),new Color32(37,56,81,0));
            mist=Ramp(new Color32(73,89,116,205),new Color32(43,61,88,133));
            frontShade=Ramp(new Color32(24,46,71,255),new Color32(24,46,71,78),true,true);
            crestEdge=Ramp(new Color32(255,255,255,117),new Color32(255,255,255,0),true);
            crestRight=Ramp(new Color32(255,255,255,0),new Color32(255,255,255,117),true);
            
            thread=Ramp(new Color32(244,213,161,0),new Color32(244,213,161,210),true,true);
            bar=Ramp(new Color32(42,65,96,0),new Color32(57,78,107,223),true,true);
        }
        void ClearDécor(){
            LibererCapital126();LibererGraphique132();
            foreach(var masque in voiles35.Values)if(masque!=null)Destroy(masque);
            voiles35.Clear();
            foreach(var t in new[]{copper,blue,shade,mist,thread,bar,frontShade,crestEdge,crestRight,chamberTone100})if(t!=null)Destroy(t);
            copper=blue=shade=mist=thread=bar=frontShade=crestEdge=crestRight=chamberTone100=null;
            RetireTrace();RetireFlowTrace();ClearBackdrop();ClearSeals();
        }
        static void Plate(Rect r,Color color,float left,float right,float bottomRight,float bottomLeft,Texture texture=null,float line=0){
            if(Event.current.type!=EventType.Repaint || r.width<1 || r.height<1)return;
            GUI.DrawTexture(r,texture??Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,Vector4.one*line,
                new Vector4(left,right,bottomRight,bottomLeft));
        }
        static void Tile(Rect r,Color color,float rad=2,Texture texture=null,float line=0){
            Plate(r,color,rad,rad,rad,rad,texture,line);
        }
        void Legend(Rect r,string value,GameFace font,Color color,float size,float spacing,TextAnchor align=TextAnchor.MiddleCenter,float floor=0,float leading=1.2f){
            if(String.IsNullOrEmpty(value) || Event.current.type!=EventType.Repaint)return;
            value=Layout.Label(value);
            font=SelectFace(font,value);
            if(font!=null){
                if(font.Wide)spacing=Mathf.Min(.4f,spacing);
                float actual=floor==0?size:Layout.Fitted(size,floor,r.width-1,font.WidthOf(value,size,spacing));
                if(font.Paint(r,value,color,actual,align,spacing*actual/size,leading,floor))return;
            }
            var fallback=SystemFont(size);
            var text=new GUIContent(value);
            while(fallback.fontSize>Math.Max(floor,10) && fallback.CalcHeight(text,r.width)>r.height+1)fallback.fontSize--;
            fallback.normal.textColor=color;fallback.alignment=align;
            GUI.Label(r,text,fallback);
        }
        void Caps(Rect r,string label,Color color,float size=10.6f,TextAnchor align=TextAnchor.MiddleCenter,float gap=1.05f){
            Legend(r,Layout.Caption(label),medium??plain??regular,color,size,gap,align,Mathf.Min(size,9.5f));
        }
        void Alert(float x,float y,string count,float radius=8){
            var b=new Rect(x-radius,y-radius,radius*2,radius*2);
            Tile(new Rect(b.x-2,b.y-2,b.width+4,b.height+4),new Color32(93,39,47,146),radius+2);
            Tile(b,new Color32(193,31,43,255),radius);
            Tile(b,new Color32(245,162,100,255),radius,null,.85f);
            Legend(b,count,medium??plain??regular,Color.white,radius*1.3f,0);
        }
    }
}
