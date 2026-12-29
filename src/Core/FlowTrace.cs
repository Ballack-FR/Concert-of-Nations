using System;
using System.Collections.Generic;
namespace Concert {
    // Unités locales du panneau. L'axe vertical de la texture RGBA part du bas.
    sealed class FlowTrace {
        internal const int Left=146,Bottom=452,Span=682,HeightOfPlot=184,Margin=2,Width=Span+2*Margin,Height=HeightOfPlot+2*Margin;
        internal readonly FlowCurve Curve;
        internal readonly long[] Ticks;
        int Range=>Curve.Last-Curve.First;
        internal FlowTrace(FlowCurve curve){
            Curve=curve;
            // Toujours inscrire le zéro, même si l'une des deux séries est très petite.
            var ticks=new List<long>{0};
            foreach(long limit in new[]{curve.Minimum,curve.Maximum}){
                float height=Math.Abs(Rise(limit)-Rise(0));
                if(height>=24)ticks.Add(limit);
                if(height>=112 && Math.Abs(limit)>1)ticks.Add(limit/2);
            }
            Ticks=ticks.ToArray();
        }
        internal bool Matches(FlowCurve next){
            if(Curve.Turns.Length!=next.Turns.Length)return false;
            for(int i=0;i<Curve.Turns.Length;i++)
                if(Curve.Turns[i]!=next.Turns[i] || Curve.Points[i].Received!=next.Points[i].Received ||
                    Curve.Points[i].Spent!=next.Points[i].Spent)return false;
            return true;
        }
        internal float X(int turn)=>Range==0?Span/2f:(float)(Span*(double)(turn-Curve.First)/Range);
        internal float Rise(long value)=>(float)(HeightOfPlot*(double)(value-Curve.Minimum)/Math.Max(1L,Curve.Maximum-Curve.Minimum));
        internal int TurnAt(float x){
            double fraction=Math.Max(0,Math.Min(1,x/(double)Span));
            return Curve.First+(int)Math.Round(fraction*Range);
        }
        // Le même rectangle sert au dessin et au survol. En vue isolée, le
        // seul libellé visible suit immédiatement la date.
        internal static Access.Box LegendBox(FlowLine line,int direction){
            if(line==FlowLine.Received && direction>=0)return new Access.Box(178,482,199,26);
            if(line==FlowLine.Paid && direction<=0)return new Access.Box(direction==0?377:178,482,202,26);
            if(line==FlowLine.Net && direction==0)return new Access.Box(579,482,277,26);
            return default;
        }
        internal FlowLine? Highlight(float x,float y,int direction){
            if(Curve.Turns.Length==0)return null;
            const float reach=5;
            float px=x-Left,py=Bottom-y,best=reach*reach;
            FlowLine? selected=null;
            void Consider(FlowLine line){
                var cell=LegendBox(line,direction);
                if(!cell.Valid)return;
                if(x>=cell.X && x<cell.Right && y>=cell.Y && y<cell.Bottom)selected=line;
                if(px< -reach || px>Span+reach || py< -reach || py>HeightOfPlot+reach)return;
                // Les montants restent ceux du tour le plus proche. La sélection suit
                // le segment réellement dessiné, même sur une pente entre deux tours.
                for(int i=Curve.Turns.Length==1?0:1;i<Curve.Turns.Length;i++){
                    float right=X(Curve.Turns[i]);
                    if(right<px-reach)continue;
                    int previous=Math.Max(0,i-1);
                    float left=X(Curve.Turns[previous]);
                    if(left>px+reach)break;
                    float from=Rise(Curve.Points[previous].Value(line));
                    float dx=right-left,dy=Rise(Curve.Points[i].Value(line))-from;
                    float distance=DistanceSquared(px-left,py-from,dx,dy,dx*dx+dy*dy);
                    if(distance<best){best=distance;selected=line;}
                }
            }
            // À égalité, le tracé normalement dessiné par-dessus reste prioritaire.
            Consider(FlowLine.Received);
            Consider(FlowLine.Paid);
            Consider(FlowLine.Net);
            return selected;
        }
        internal byte[] Pixels(FlowLine line){
            var pixels=new byte[Width*Height*4];
            // Masque blanc teinté dans le jeu, y compris au bord du filtrage bilinéaire.
            for(int i=0;i<pixels.Length;i+=4)pixels[i]=pixels[i+1]=pixels[i+2]=255;
            float x=0,y=0;
            for(int i=0;i<Curve.Turns.Length;i++){
                var point=Curve.Points[i];
                float nx=Margin+X(Curve.Turns[i]),ny=Margin+Rise(point.Value(line));
                if(i>0)Segment(pixels,x,y,nx,ny);
                x=nx;y=ny;
            }
            return pixels;
        }
        // Distance au segment fini. Les extrémités rondes se rejoignent sans surépaisseur,
        // y compris si deux tours ont la même abscisse après passage en flottants.
        static float DistanceSquared(float u,float v,float dx,float dy,float length2){
            float t=length2==0?0:Math.Min(1,Math.Max(0,(u*dx+v*dy)/length2));
            u-=t*dx;v-=t*dy;
            return u*u+v*v;
        }
        internal static void Segment(byte[] pixels,float x,float y,float nx,float ny){
            float dx=nx-x,dy=ny-y,length2=dx*dx+dy*dy;
            int low=(int)Math.Min(y,ny)-1,high=(int)Math.Max(y,ny)+1;
            for(int row=low;row<=high;row++)for(int col=(int)x-1;col<=(int)nx+1;col++){
                float d2=DistanceSquared(col+.5f-x,row+.5f-y,dx,dy,length2);
                if(d2>=2.25f)continue;
                int alpha=4*(row*Width+col)+3;
                byte coverage=(byte)(255*Math.Min(1,1.5-Math.Sqrt(d2)));
                if(coverage>pixels[alpha])pixels[alpha]=coverage;
            }
        }
    }
}
