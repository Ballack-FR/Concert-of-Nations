using System;
using UnityEngine;
namespace Concert {
    // Original line emblems rasterized once. Coordinates use a 32 by 32 drafting grid.
    sealed class Signet {
        const int N=96;
        readonly Color32[] pixels=new Color32[N*N];
        void Edge(float x1,float y1,float x2,float y2,float stroke){
            float dx=x2-x1,dy=y2-y1,dist=Math.Max(.001f,dx*dx+dy*dy);
            float r=.5f*stroke;
            int x0=Math.Max(0,(int)((Math.Min(x1,x2)-r)*3)-1), x3=Math.Min(N,(int)((Math.Max(x1,x2)+r)*3)+2);
            int y0=Math.Max(0,(int)((Math.Min(y1,y2)-r)*3)-1), y3=Math.Min(N,(int)((Math.Max(y1,y2)+r)*3)+2);
            for(int j=y0;j<y3;j++)for(int i=x0;i<x3;i++){
                float rx=(i+.5f)/3-x1,ry=(j+.5f)/3-y1;
                float t=Mathf.Clamp01((rx*dx+ry*dy)/dist);
                rx-=t*dx;ry-=t*dy;
                float cover=Mathf.Clamp01((r-Mathf.Sqrt(rx*rx+ry*ry))*3+.5f);
                int p=(N-1-j)*N+i;
                if(pixels[p].a<cover*255)pixels[p]=new Color32(255,255,255,(byte)(cover*255));
            }
        }
        void Line(params float[] p){
            for(int i=2;i<p.Length;i+=2)Edge(p[i-2],p[i-1],p[i],p[i+1],1.28f);
        }
        void Arc(float cx,float cy,float rx,float ry,int start=0,int end=360){
            float x=cx+rx*Mathf.Cos(start*Mathf.Deg2Rad),y=cy+ry*Mathf.Sin(start*Mathf.Deg2Rad);
            for(int a=start+5;a<=end;a+=5){
                float xx=cx+rx*Mathf.Cos(a*Mathf.Deg2Rad),yy=cy+ry*Mathf.Sin(a*Mathf.Deg2Rad);
                Edge(x,y,xx,yy,1.20f);x=xx;y=yy;
            }
        }
        internal Texture2D Draw(int kind){
            for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32(255,255,255,0);
            switch(kind){
                case 0:
                    Line(2,11,16,3,30,11,2,11);Line(4,14,28,14);Line(4,25,28,25);Line(2,28,30,28);
                    for(int i=7;i<=25;i+=6)Line(i,14,i,25);break;
                case 1:
                    Arc(16,8,6,6);Arc(8.5f,22,6,6);Arc(23.5f,22,6,6);
                    Line(16,11,16,17,11,20);Line(16,17,21,20);Line(6,13,9,7);Line(23,7,26,13);Line(13,28,19,28);break;
                case 2:
                    Arc(11,7,8,3);Line(3,7,3,21);Line(19,7,19,12);Arc(11,11,8,3,0,180);
                    Arc(11,16,8,3,75,180);Arc(11,21,8,3,80,180);
                    Arc(22,17,7,3);Line(15,17,15,25);Line(29,17,29,25);
                    Arc(22,21,7,3,0,180);Arc(22,25,7,3,0,180);break;
                case 3:
                    Line(4,6,16,2,28,6,27,17,24,23,16,30,8,23,5,17,4,6);
                    Line(16,6,16,24);Line(10,12,22,12);Line(12,21,16,25,20,21);break;
                case 4:
                    Line(3,9,13,7);Line(19,6,29,4);Arc(16,6.5f,2.4f,2.4f);
                    Line(16,9,16,25);Line(9,28,16,25,23,28);Line(2,20,7,9,12,20,2,20);
                    Line(20,16,25,5,30,16,20,16);Arc(7,20,5,3,0,180);Arc(25,16,5,3,0,180);break;
                case 5:
                    Line(16,8,10,5,2,5,2,25,10,25,16,28,22,25,30,25,30,5,22,5,16,8,16,28);
                    for(int j=10;j<=20;j+=5){Line(6,j,10,j,12,j+1);Line(26,j,22,j,20,j+1);}break;
                case 6:
                    Line(3,29,22,10);Line(7,24,7,18,11,10,19,4,29,3,27,12,22,18,17,19,19,21,12,24,7,24);
                    Line(13,19,13,14);Line(16,16,20,16);break;
                case 9:
                    Line(2,7,30,7,30,26,2,26,2,7,16,18,30,7);
                    Line(2,26,12,15);Line(20,15,30,26);break;
                case 10:
                    Line(7,19,9,14,16,3,23,14,25,19);Arc(16,19,9,9,0,180);
                    Line(12,19,13,22,16,24);break;
                case 11:
                    Edge(6,16,13,23,3);Edge(13,23,26,8,3);break;
                case 12:
                    Line(3,3,7,4,26,23,23,26,4,7,3,3);Line(20,27,27,20);Line(25,25,29,29);
                    Line(29,3,25,4,18,11);Line(12,17,6,23,9,26,15,20);Line(28,7,21,14);
                    Line(5,20,12,27);Line(7,25,3,29);break;
                case 13:
                    Line(11,3,21,3);Line(13,3,13,12,4,26,5,29,27,29,28,26,19,12,19,3);
                    Line(9,19,23,19);Arc(16,23,1,1);Arc(20,26,1,1);break;
                case 14:
                    Line(6,25,12,21,19,21,26,25);Line(12,21,12,18,9,15,9,11,8,10,9,6,12,4,19,4,22,6,24,10,22,11,22,15,19,18,19,21);
                    Line(6,25,4,29,28,29,26,25);Line(9,10,22,10);Line(12,21,16,28,19,21);break;
                case 15:
                    Line(3,3,3,28,30,28);Line(6,22,14,13,19,17,28,6,28,13);Line(28,6,21,6);break;
                case 16:
                    for(int j=7;j<30;j+=9){Line(4,j,6,j);Line(10,j,28,j);}break;
                case 17:
                    Line(3,14,7,18,11,14);Arc(17,16,11,11,178,510);Line(17,10,17,17,23,17);break;
                case 18: // minerai
                    Line(3,24,7,9,13,12,16,4,22,8,22,15,28,12,27,23,20,28,8,28,3,24);
                    Line(8,27,13,12,19,17,22,8);Line(13,27,19,17,22,15);Line(19,27,28,12);break;
                case 20: // Verre et manche reliés à 45 degrés, marge pour le filet or.
                    float x36=22f,y36=13.5f;
                    for(int a=5;a<=360;a+=5){
                        float angle=a*Mathf.Deg2Rad;
                        float xx=13.5f+8.5f*Mathf.Cos(angle),yy=13.5f+8.5f*Mathf.Sin(angle);
                        Edge(x36,y36,xx,yy,2.1f);x36=xx;y36=yy;
                    }
                    Edge(19.5f,19.5f,27,27,2.5f);break;
                case 19: // observation
                    Line(2,16,6,12,11,9,16,8,21,9,26,12,30,16,26,20,21,23,16,24,11,23,6,20,2,16);
                    Arc(16,16,5.6f,5.6f);Arc(16,16,2,2);Line(16,2,16,5);Line(16,27,16,30);break;
                case 8:
                    Edge(5,5,27,27,1.95f);Edge(5,27,27,5,1.95f);break;
                default:
                    Arc(16,16,13,13);Arc(16,16,6,13);Arc(16,16,13,5);Line(3,16,29,16);break;
            }
            var tex=new Texture2D(N,N,TextureFormat.RGBA32,true);
            tex.SetPixels32(pixels);tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Trilinear;tex.Apply(true,true);return tex;
        }
    }
    public sealed partial class Plugin {
        readonly Texture2D[] seals=new Texture2D[21];
        void Icon(int number,Rect where,Color color){
            if(Event.current.type!=EventType.Repaint)return;
            if(seals[number]==null)seals[number]=new Signet().Draw(number);
            Color old=GUI.color;GUI.color=color;
            GUI.DrawTexture(where,seals[number]);GUI.color=old;
        }
        void ClearSeals(){for(int i=0;i<seals.Length;i++){if(seals[i]!=null)Destroy(seals[i]);seals[i]=null;}}
    }
}
