using System;
using System.IO;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        // Top-to-bottom order in the RGB pack. Each strip has a different native aspect.
        static readonly int[] artRows106={0,156,312,468,768,940,1346,1502,1658,1814,1970,2126,2282,2438,2594,2750,2906,3062,3218,3418,3618,3818,4018};
        static readonly string[] artName106={"Copper","Loans","Oil","Airfield","Support","Bonds","Fund","Sanctions","Diplomacy","Congress",
            "Mine","Saltpetre","Horses","Warehouse","Iron","Aid","Coalition","Blockade","MilitaryStop","MilitaryWorks","Covert","DiplomaticNote"};
        readonly Texture2D[] contractArt105=new Texture2D[artRows106.Length-1];
        readonly bool[] contractMissing105=new bool[artRows106.Length-1];
        // Le fond est indépendant du cadrage et reste visible si la texture est absente.
        Rect fond35;
        int image35=-1;
        void Fond35(Rect zone){
            fond35=zone;image35=Time.frameCount;
            Tile(zone,new Color32(24,46,71,255),0);
        }
        bool SurFond35(Rect r)=>image35==Time.frameCount && fond35.Overlaps(r);

        void PaintedStrip107(int picture,Rect area,float clearLeft=0,bool columns=false){
            if(Event.current.type!=EventType.Repaint)return;
            Fond35(area);
            bool recent=picture>=18 && picture<=21;
            float reserve=recent && (picture<=19 || area.y==114 && clearLeft>0)?68f:0f;
            float width=recent?Mathf.Min(area.width-reserve,area.height*6.09f):
                Panorama108.Span(picture,area.width,area.height,clearLeft);
            if(width<=0)return;
            SceneRight107(picture,new Rect(area.xMax-reserve-width,area.y,width,area.height),columns,reserve>0);
        }

        // Une seule texture sans raccord. Les extrémités internes rejoignent exactement le fond.
        readonly System.Collections.Generic.Dictionary<Vector3,Texture2D> voiles35=
            new System.Collections.Generic.Dictionary<Vector3,Texture2D>();
        internal static float Alpha35(float x,float debut,float fin,float retour){
            float t=Math.Max(0f,Math.Min(1f,(x-debut)/(fin-debut)));
            if(retour>0)t=Math.Min(t,(1f-x)/retour);
            return 255f-243f*t*t*(3f-2f*t);
        }
        // Repères dans le bandeau entier, même lorsque le sujet ne remplit que sa droite.
        internal static void Bornes35(int picture,float largeur,float scene,float marge,bool colonnes,
            out float debut,out float fin,out float retour){
            bool recent=picture>=18 && picture<=21;
            float gauche=largeur-marge-scene;
            float a=colonnes?.68f:recent?.45f:picture==3?.56f:.50f;
            float b=colonnes?.92f:recent?.68f:picture==3?.77f:.74f;
            retour=marge>0?Math.Min(.16f,22f/scene):0;
            debut=Math.Max(0,(a*largeur-gauche)/scene);
            fin=Math.Min(1f-retour,Math.Max((b*largeur-gauche)/scene,debut+64f/scene));
            debut=Math.Min(debut,fin*.94f);
        }
        Texture2D Voile35(int picture,Rect scene,bool colonnes,bool reserve){
            Bornes35(picture,fond35.width,scene.width,reserve?68f:0f,colonnes,out float a,out float b,out float r);
            return Fondu134(a,b,r);
        }
        Texture2D Fondu134(float a,float b,float r){
            var index=new Vector3(a,b,r);
            if(voiles35.TryGetValue(index,out var existant))return existant;
            var pixels=new Color32[1024];
            for(int i=0;i<pixels.Length;i++)
                pixels[i]=new Color32(24,46,71,(byte)Math.Round(Alpha35(i/1023f,a,b,r)));
            var masque=new Texture2D(pixels.Length,1,TextureFormat.RGBA32,false);
            masque.wrapMode=TextureWrapMode.Clamp;masque.filterMode=FilterMode.Bilinear;
            masque.SetPixels32(pixels);masque.Apply(false,true);
            return voiles35[index]=masque;
        }
        bool SceneRight107(int picture,Rect scene,bool columns=false,bool reserve=false){
            if(!DrawContractArt105(picture,scene,true))return false;
            Tile(scene,Color.white,0,Voile35(picture,scene,columns,reserve));
            return true;
        }
        bool DrawContractArt105(int picture,Rect dest,bool alignRight=false){
            if(Event.current.type!=EventType.Repaint || picture<0 || picture>=contractArt105.Length || contractMissing105[picture])return false;
            const int w=1218;
            int h=artRows106[picture+1]-artRows106[picture],bytes=w*h*3;
            bool first=contractArt105[picture]==null;
            try{
                if(first){
                    var data=new byte[bytes];
                    using(var s=typeof(Plugin).Assembly.GetManifestResourceStream("concert-banners.rgb")){
                        if(s==null || s.Length!=artRows106[artRows106.Length-1]*w*3)throw new InvalidDataException("RGB24");
                        s.Position=artRows106[picture]*w*3;
                        for(int offset=0;offset<bytes;){
                            int n=s.Read(data,offset,bytes-offset);
                            if(n<=0)throw new EndOfStreamException();
                            offset+=n;
                        }
                    }
                    var tex=contractArt105[picture]=new Texture2D(w,h,TextureFormat.RGB24,false);
                    tex.wrapMode=TextureWrapMode.Clamp;
                    tex.filterMode=FilterMode.Bilinear;
                    tex.LoadRawTextureData(data);
                    tex.Apply(false,true);
                }
                // The narrative focus lies on the right. Crop from the left on compact rows.
                float fraction=dest.width*h/(dest.height*w);
                if(picture==3 && fraction>1f){
                    float visible=1f/fraction;
                    GUI.DrawTextureWithTexCoords(dest,contractArt105[picture],new Rect(0,Panorama108.Runway119(visible),1,visible),false);
                }else if(alignRight && fraction<1f){
                    float focus=picture==8?.36f:picture==6?.85f:picture==3?.76f:.98f;
                    GUI.DrawTextureWithTexCoords(dest,contractArt105[picture],new Rect((1f-fraction)*focus,0,fraction,1),false);
                }else GUI.DrawTexture(dest,contractArt105[picture],ScaleMode.ScaleAndCrop,false);
                if(first)Logger.LogInfo("CONCERT BANNER • "+artName106[picture]+" • "+w+"x"+h);
                return true;
            }catch(Exception e){
                contractMissing105[picture]=true;
                if(contractArt105[picture]!=null)Destroy(contractArt105[picture]);
                contractArt105[picture]=null;
                Logger.LogWarning("CONCERT BANNER "+picture+" "+e.Message);
                return false;
            }
        }
    }
}
