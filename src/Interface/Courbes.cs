using System;
using System.Collections.Generic;
namespace Concert {
    // Ces masques reprennent les dimensions et le lissage des Reçus.
    sealed class Courbes132 {
        internal readonly Point132[] Points;
        internal readonly bool Notes;
        readonly int empires;
        internal readonly int[] Lignes;
        internal readonly int Premier,Dernier,Maximum;
        internal const int Taille=6;
        internal int Pages=>Math.Max(1,(Lignes.Length+Taille-1)/Taille);
        internal Courbes132(Point132[] points,bool notes,int who,int count){
            Points=points;
            Notes=notes;empires=count;
            var lignes=new List<int>();
            if(!notes){lignes.Add(-1);lignes.Add(-2);}
            int max=0;
            Premier=-1;Dernier=-1;
            foreach(var p in points){
                bool vu=false;
                if(notes){
                    for(int i=0;i<count;i++)if(p.Rating(i)>=0){
                        vu=true;
                        if(!lignes.Contains(i))lignes.Add(i);
                    }
                }else if(p.Capital>=0 || p.Reserve>=0){
                    vu=true;max=Math.Max(max,Math.Max(p.Capital,p.Reserve));
                }
                if(vu){if(Premier<0)Premier=p.Turn;Dernier=p.Turn;}
            }
            lignes.Sort();
            if(notes && lignes.Remove(who))lignes.Insert(0,who);
            Lignes=lignes.ToArray();
            Maximum=notes?100:Math.Max(4,max);
        }
        internal bool MemeSerie(Point132[] suite){
            if(ReferenceEquals(Points,suite))return true;
            if(Points.Length!=suite.Length)return false;
            for(int i=0;i<suite.Length;i++){
                if(Points[i].Turn!=suite[i].Turn)return false;
                for(int l=Notes?0:-2;l<(Notes?empires:0);l++)
                    if(Valeur(Points[i],l)!=Valeur(suite[i],l))return false;
            }
            return true;
        }
        internal static int Valeur(Point132 p,int ligne)=>ligne==-1?p.Capital:ligne==-2?p.Reserve:p.Rating(ligne);
        internal float X(int tour)=>Premier==Dernier?.5f:(float)(tour-Premier)/(Dernier-Premier);
        internal int Tour(float x)=>Premier+(int)Math.Round(Math.Min(1,Math.Max(0,x))*(Dernier-Premier));
        internal int Index(int ligne,int tour,bool avant){
            for(int i=Points.Length-1;i>=0;i--){
                var p=Points[i];
                if(p.Turn>tour)continue;
                if(!avant && p.Turn<tour)break;
                if(Valeur(p,ligne)>=0)return i;
            }
            return -1;
        }
        internal byte[] Masque(int ligne){
            var mask=new byte[FlowTrace.Width*FlowTrace.Height*4];
            for(int i=0;i<mask.Length;i+=4)mask[i]=mask[i+1]=mask[i+2]=255;
            float x=0,y=0;
            int dernier=-2;
            foreach(var p in Points){
                int valeur=Valeur(p,ligne);
                if(valeur<0)continue;
                float nx=FlowTrace.Margin+FlowTrace.Span*X(p.Turn);
                float ny=FlowTrace.Margin+FlowTrace.HeightOfPlot*((float)valeur/Maximum);
                if(dernier==p.Turn-1)FlowTrace.Segment(mask,x,y,nx,ny);
                else if(Notes && dernier>=0 && p.Turn>dernier+1)Pointilles133(mask,x,y,nx,ny);
                FlowTrace.Segment(mask,nx,ny,nx,ny);
                x=nx;y=ny;dernier=p.Turn;
            }
            return mask;
        }
        internal const float Largeur133=457,Hauteur133=192;
        // Dessin dans le masque seulement. Les points du dossier restent les seules
        // mesures. Le pas est mesuré à l'écran, y compris sur une forte pente.
        static void Pointilles133(byte[] mask,float x,float y,float nx,float ny){
            const float sx=Largeur133/FlowTrace.Span,sy=Hauteur133/FlowTrace.HeightOfPlot;
            float dx=(nx-x)*sx,dy=(ny-y)*sy;
            double longueur=Math.Sqrt(dx*dx+dy*dy);
            if(longueur<9)return;
            int n=(int)Math.Round(longueur/6);
            for(int k=1;k<n;k++){
                float cx=x+(nx-x)*k/n,cy=y+(ny-y)*k/n;
                for(int j=(int)cy-1;j<=(int)cy+1;j++)
                    for(int i=(int)cx-2;i<=(int)cx+2 && i<FlowTrace.Width;i++){
                        float u=(i+.5f-cx)*sx,v=(j+.5f-cy)*sy;
                        double poids=1.3-Math.Sqrt(u*u+v*v);
                        if(poids<=0)continue;
                        int a=4*(j*FlowTrace.Width+i)+3;
                        byte alpha=(byte)(185*Math.Min(1,poids));
                        if(alpha>mask[a])mask[a]=alpha;
                    }
            }
        }
    }
}
