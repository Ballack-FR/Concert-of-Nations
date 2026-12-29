using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // Keep only a tiny, softened colour map of the area behind the desk. No file or desktop access.
        Texture2D scenePaper;
        Rect paperRect;
        bool attempted,loggedBlur;
        void ClearBackdrop(){
            if(scenePaper!=null)Destroy(scenePaper);
            scenePaper=null;attempted=false;
        }
        void PrepareBackground(Rect window,float scale){
            if(Event.current.type!=EventType.Repaint || !Application.isFocused || RenderTexture.active!=null)return;
            int x=Math.Max(0,Mathf.RoundToInt(window.x*scale)),top=Math.Max(0,Mathf.RoundToInt(window.y*scale));
            int w=Math.Min(Screen.width-x,Mathf.RoundToInt(window.width*scale)),h=Math.Min(Screen.height-top,Mathf.RoundToInt(window.height*scale));
            var area=new Rect(x,Screen.height-top-h,w,h);
            if(w<100 || h<100 || attempted && (paperRect==area || Input.GetMouseButton(0)))return;
            ClearBackdrop();attempted=true;paperRect=area;
            Texture2D source=null;
            long start=clock.ElapsedMilliseconds;
            try{
                source=new Texture2D(w,h,TextureFormat.RGB24,true);
                source.ReadPixels(area,0,0,false);
                source.Apply(true,false);
                int level=w>=1550?4:w>=780?3:2;
                int a=w>>level,b=h>>level;
                var pixels=source.GetPixels32(level);
                if(pixels.Length!=a*b)return;
                long light=0;
                foreach(var c in pixels)light+=c.r+c.g+c.b;
                if(light<45L*pixels.Length || light>740L*pixels.Length)return;
                var result=new Color32[pixels.Length];
                for(int v=0;v<b;v++)for(int u=0;u<a;u++){
                    int red=0,green=0,blueValue=0;
                    for(int j=-2;j<=2;j++)for(int i=-2;i<=2;i++){
                        var c=pixels[Mathf.Clamp(v+j,0,b-1)*a+Mathf.Clamp(u+i,0,a-1)];
                        int weight=(3-Math.Abs(j))*(3-Math.Abs(i));
                        red+=weight*c.r;green+=weight*c.g;blueValue+=weight*c.b;
                    }
                    result[v*a+u]=new Color32((byte)(red/81),(byte)(green/81),(byte)(blueValue/81),255);
                }
                scenePaper=new Texture2D(a,b,TextureFormat.RGBA32,false);
                scenePaper.SetPixels32(result);scenePaper.filterMode=FilterMode.Bilinear;
                scenePaper.wrapMode=TextureWrapMode.Clamp;scenePaper.Apply(false,true);
                if(!loggedBlur){Logger.LogInfo("CONCERT FOND • "+a+" × "+b+" • "+(clock.ElapsedMilliseconds-start)+" ms");loggedBlur=true;}
            }catch(Exception e){Logger.LogWarning("Fond de remplacement • "+e.Message);}
            finally{if(source!=null)Destroy(source);}
        }
        void Background(float w,float h,bool modal){
            if(NativeDraw)return;
            Ramps();
            var box=new Rect(0,0,w,h);
            int edge=DiplomacyTheme.FrameRadius;
            if(scenePaper!=null)Tile(box,Color.white,edge,scenePaper);
            Tile(box,scenePaper==null?new Color32(46,66,92,245):new Color32(26,45,71,modal?(byte)113:DiplomacyTheme.FootOpacity),edge);
            if(!modal)Tile(box,Color.white,edge,shade);
        }
    }
}
