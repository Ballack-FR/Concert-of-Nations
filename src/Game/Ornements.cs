using System;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        void DrawArt(int i,Rect dest){
            if(paintings[i]==null){
                var plate=new Engraving(i);
                var texture=paintings[i]=new Texture2D(Engraving.W,Engraving.H,TextureFormat.RGBA32,true);
                texture.wrapMode=TextureWrapMode.Clamp;
                texture.filterMode=FilterMode.Trilinear;
                texture.SetPixels32(plate.Pixels);
                texture.Apply(true,true);
            }
            // Le carré isole le médaillon. Les bandeaux dégagent la gauche pour les titres.
            float ratio=dest.width/dest.height;
            float w=Math.Min(1f,ratio*Engraving.H/Engraving.W);
            float h=Math.Min(1f,Engraving.W/(ratio*Engraving.H));
            float anchor=(Engraving.Centre-Engraving.H*.5f)/(Engraving.W-Engraving.H);
            GUI.DrawTextureWithTexCoords(dest,paintings[i],new Rect((1-w)*anchor,(1-h)*.5f,w,h),false);
        }

        // Planche originale. L'origine horizontale des tracés passe par le médaillon.
        sealed class Engraving {
            internal const int W=1536,H=320,Centre=1120;
            internal readonly Color32[] Pixels=new Color32[W*H];
            static readonly Color32 Ink=Rgb(0x102338),Blue=Rgb(0x244562),Slate=Rgb(0x416682),
                Bronze=Rgb(0x9f6242),Copper=Rgb(0xd8965d),Gold=Rgb(0xf1ce8e),Light=Rgb(0xffe9bd);

            static Color32 Rgb(int c){
                return new Color32((byte)(c>>16),(byte)((c>>8)&255),(byte)(c&255),255);
            }
            // Les ordonnées suivent le papier, de haut en bas. Unity stocke le bas en premier.
            void Stroke(int y,int left,int right,Color32 tone){
                if(y<0 || y>=H)return;
                int start=Math.Max(0,left+Centre),end=Math.Min(W-1,right+Centre);
                int row=(H-1-y)*W;
                for(int x=start;x<=end;x++)Pixels[row+x]=tone;
            }
            void Bar(int x,int y,int width,int height,Color32 tone){
                for(int k=0;k<height;k++)Stroke(y+k,x,x+width-1,tone);
            }
            void Oval(int x,int y,int rx,int ry,Color32 tone){
                for(int k=-ry;k<=ry;k++){
                    int dx=(int)Math.Round(rx*Math.Sqrt(1.0-(double)k*k/(ry*ry)));
                    Stroke(y+k,x-dx,x+dx,tone);
                }
            }
            void Line(int x,int y,int u,int v,Color32 tone,int width=1){
                int n=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
                for(int k=0;k<=n;k++){
                    int a=x+(u-x)*k/Math.Max(1,n),b=y+(v-y)*k/Math.Max(1,n);
                    Bar(a-width/2,b-width/2,width,width,tone);
                }
            }
            void Star(int x,int y,int size,Color32 tone){
                for(int d=-size;d<=size;d++){
                    int r=(size-Math.Abs(d))/5;
                    Stroke(y+d,x-r,x+r,tone);
                    Bar(x+d,y-r,1,2*r+1,tone);
                }
            }
            internal Engraving(int subject){
                for(int y=0;y<H;y++){
                    int glow=(160-Math.Abs(160-y))/6;
                    Stroke(y,-Centre,W-Centre,new Color32(18,(byte)(36+glow),(byte)(57+glow),255));
                }
                // Rayons et filets latéraux, puis cercles concentriques du timbre.
                for(int d=-740;d<=740;d+=19)Line(0,160,d,d%2==0?0:319,Blue,2);
                for(int side=-1;side<=1;side+=2){
                    for(int j=0;j<7;j++){
                        int dy=j*8-24;
                        Line(side*146,160+dy,side*(360-4*Math.Abs(dy)),160+dy,j==3?Copper:Slate,j==3?2:1);
                    }
                    Star(side*377,160,12,Gold);
                    for(int n=0;n<3;n++)Star(side*(202+n*33),102+n*58,n==1?11:6,Gold);
                }
                if(subject==2){Concession();return;}
                Oval(0,160,149,149,Slate);
                Oval(0,160,147,147,Ink);
                Oval(0,160,140,140,Bronze);
                Oval(0,160,139,139,Blue);
                for(int k=0;k<120;k++){
                    double angle=k*Math.PI/60;
                    int r=k%5==0?115:127;
                    double c=Math.Cos(angle),s=Math.Sin(angle);
                    Line((int)(r*c),160+(int)(r*s),(int)(135*c),160+(int)(135*s),k%5==0?Gold:Slate,2);
                }
                Oval(0,160,110,110,Slate);
                Oval(0,160,108,108,Ink);
                if(subject==0)Letter();else Treasury();
            }

            void Letter(){
                Bar(-107,100,218,134,Ink);
                Bar(-108,94,217,133,Gold);
                Bar(-105,97,211,127,Bronze);
                for(int j=0;j<125;j++){
                    int dx=Math.Min(104,j*3/2);
                    Stroke(222-j,-dx,dx,j%5==0?Copper:Gold);
                }
                for(int side=-1;side<=1;side+=2)Line(side*105,223,0,151,Ink,2);
                for(int j=0;j<=81;j++){
                    int dx=105-j*105/81;
                    Stroke(100+j,-dx,dx,Ink);
                    Stroke(96+j,-dx,dx,j<5?Gold:Light);
                }
                for(int side=-1;side<=1;side+=2){
                    Line(side*92,101,0,168,Copper,2);
                    Line(0,169,side*27,211,Rgb(0x862f32),13);
                }
                Oval(0,169,29,29,Ink);
                Oval(0,167,28,28,Rgb(0xca5841));
                Oval(0,167,23,23,Gold);
                Oval(0,167,21,21,Rgb(0x902f30));
                Star(0,167,16,Gold);
                Star(0,68,14,Gold);
                Star(0,254,10,Gold);
            }

            void Stack(int x,int baseY,int count){
                for(int j=0;j<count;j++){
                    int y=baseY-j*12;
                    Oval(x,y,45,11,Ink);
                    Oval(x,y-3,44,11,Bronze);
                    Bar(x-44,y-12,89,10,Bronze);
                    for(int k=-40;k<=40;k+=5)
                        Bar(x+k,y-10,2,8-(k*k)/200,k<0?Gold:Copper);
                    Oval(x,y-13,45,11,Light);
                    Oval(x,y-13,39,8,Copper);
                    Oval(x,y-13,31,6,Gold);
                }
            }
            void Treasury(){
                Stack(-52,192,8);
                Stack(43,195,5);
                Stack(-88,216,3);
                Stack(83,222,2);
                Oval(-2,184,68,68,Ink);
                Oval(-5,179,65,65,Copper);
                Oval(-7,177,62,62,Light);
                Oval(-7,177,58,58,Bronze);
                for(int j=0;j<36;j++){
                    double a=j*Math.PI/18;
                    Oval(-7+(int)(52*Math.Cos(a)),177+(int)(52*Math.Sin(a)),2,2,Gold);
                }
                Oval(-7,177,46,46,Gold);
                Oval(-7,177,42,42,Blue);
                // Rose des vents frappée sur le flan.
                for(int side=-1;side<=1;side+=2)Line(-7-side*22,155,-7+side*22,199,Copper,4);
                Star(-7,177,36,Light);
                Oval(-7,177,7,7,Bronze);
                Oval(-7,177,4,4,Gold);
            }

            void Concession(){
                // Soleil strié, crêtes à facettes et terrasses du gisement.
                Oval(68,149,66,66,Gold);
                for(int y=112;y<208;y+=8)Stroke(y,3,133,Copper);
                for(int j=-7;j<=3;j++){
                    int x=j*177-58,peak=106+Math.Abs(j*37)%57;
                    for(int y=peak;y<=230;y++){
                        int dx=(y-peak)*2;
                        Stroke(y,x-dx,x+dx,Slate);
                        Stroke(y,x-(y-peak)/2,x+dx,Blue);
                        if(y%5==0)Stroke(y,x-dx,x-(y-peak)/2,Blue);
                    }
                    Line(x-112,peak+56,x,peak,Copper,2);
                }
                for(int j=0;j<12;j++){
                    int y=203+j*10;
                    Stroke(y,-Centre,W-Centre,j==0?Gold:Slate);
                    Bar(-Centre,y+1,W,9,Ink);
                    Line(-300+j*15,y,201-j*17,y,Copper,2);
                }
                // Tour de forage à croisillons, contre-jour sur le versant.
                for(int j=0;j<4;j++){
                    int dx=11+j*8,y=95+j*31;
                    Line(-dx,y,dx+8,y+31,Ink,5);
                    Line(dx,y,-dx-8,y+31,Ink,5);
                    Bar(-dx-6,y,2*dx+13,5,Ink);
                    Bar(-dx-6,y,2*dx+13,1,Gold);
                }
                for(int side=-1;side<=1;side+=2){
                    Line(side*11,94,side*43,219,Ink,9);
                    Line(side*11+3,94,side*43+3,219,Copper,2);
                }
                Bar(-20,87,41,9,Ink);
                Bar(-20,87,41,2,Gold);
                Bar(-3,68,6,19,Ink);
                Bar(-55,218,111,8,Ink);
                Bar(-55,218,111,2,Gold);
            }
        }
    }
}
