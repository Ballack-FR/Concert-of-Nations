using System;
namespace Concert {
    // Carte angulaire à double définition. Les axes et les couleurs gardent
    // leur orientation quand la part non exprimée se réduit après un vote.
    sealed class Hemicycle126 {
        internal const int Radius=410,Width=Radius*2;
        internal readonly byte[] Pixels=new byte[Width*Radius*4];
        readonly float[] angles=new float[Width*Radius];
        readonly byte[] opacity=new byte[Width*Radius];
        double previousYes=-1,previousNo=-1;

        internal Hemicycle126(){
            for(int y=0;y<Radius;y++)for(int x=0;x<Width;x++){
                int k=y*Width+x;
                double dx=Radius-x-.5,dy=y+.5,r=Math.Sqrt(dx*dx+dy*dy);
                double edge=Math.Min(r-Radius*.6,Radius-r);
                if(edge<=0)continue;
                angles[k]=(float)(Math.Atan2(dy,dx)/Math.PI);
                opacity[k]=(byte)(255*Math.Min(1,edge));
            }
        }

        // Les jointures ne créent jamais de secteur à 0 %. Leur largeur se
        // réduit si un camp est très petit, notamment pendant l'animation.
        static double Gap(double side,double neighbour){
            return side>0 && neighbour>0?Math.Min(.013,Math.Min(side,neighbour)*.26):0;
        }

        internal bool Paint(double yes,double no){
            if(yes==previousYes && no==previousNo)return false;
            previousYes=yes;previousNo=no;
            double rest=1-yes-no;
            double leftGap=Gap(yes,rest>1e-10?rest:no);
            double rightGap=Gap(no,rest>1e-10?rest:yes);
            for(int k=0;k<opacity.Length;k++){
                if(opacity[k]==0)continue;
                double a=angles[k];
                bool left=a<yes,right=a>=1-no;
                Pixels[4*k]=(byte)(left?255:right?226:38);
                Pixels[4*k+1]=(byte)(left?225:right?226:45);
                Pixels[4*k+2]=(byte)(left?153:right?222:69);
                double edge=leftGap>0?Math.Abs(a-yes)-leftGap:1;
                if(rightGap>0)edge=Math.Min(edge,Math.Abs(a-1+no)-rightGap);
                Pixels[4*k+3]=(byte)(opacity[k]*Math.Min(1,Math.Max(0,edge*1000+.5)));
            }
            return true;
        }
    }
}
