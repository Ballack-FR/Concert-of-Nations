using System;
using UnityEngine;

namespace Concert {
    // Même frontière angulaire pour le dessin, le survol et la sélection.
    // Les coordonnées d'entrée sont celles du panneau, positives vers le bas.
    internal sealed class Anneau126 {
        internal const int Diametre=174,Tribune=312,Taille=Tribune*2;
        const double Tour=Math.PI*2,Interieur=50,Exterieur=78,InterieurActif=45,ExterieurActif=82;
        const double Pas=(double)Diametre/Taille;
        readonly double[] limites;
        readonly Color32[] fond=new Color32[Taille*Taille],or=new Color32[Taille*Taille],image=new Color32[Taille*Taille];
        readonly byte[] zone=new byte[Taille*Taille];
        readonly byte[] accent=new byte[Taille*Taille];

        internal Anneau126(int[] valeurs){
            int total=0;
            foreach(int valeur in valeurs)total+=valeur;
            limites=new double[valeurs.Length+1];
            int somme=0;
            for(int i=0;i<valeurs.Length;i++){
                somme+=valeurs[i];
                limites[i+1]=(double)somme/total;
            }
        }
        internal static string Part(int valeur,int total,IFormatProvider culture){
            decimal part=total>0?valeur/(decimal)total:0m;
            if(part>0 && part<.0001m)return "< "+.0001m.ToString("P2",culture);
            if(part<1 && part>.9999m)return "> "+.9999m.ToString("P2",culture);
            return part.ToString("P2",culture);
        }
        internal double Centre(int i)=>(limites[i]+limites[i+1])/2;
        static double Position(double x,double y){
            double t=Math.Atan2(x,-y)/Tour;
            return t<0?t+1:t;
        }
        int Secteur(double t){
            int i=0;
            while(i<limites.Length-2 && t>=limites[i+1])i++;
            return i;
        }
        internal int Cible(double x,double y,int actif=-1){
            double r2=x*x+y*y;
            if(r2<InterieurActif*InterieurActif || r2>ExterieurActif*ExterieurActif)return -1;
            int i=Secteur(Position(x,y));
            return i==actif || r2>=Interieur*Interieur && r2<=Exterieur*Exterieur?i:-1;
        }
        static byte Canal(double c)=>(byte)Math.Min(255,Math.Max(0,c+.5));
        static Color32 Nuance(Color32 c,double e,double v){
            return new Color32(Canal(c.r*e+v),Canal(c.g*e+v),Canal(c.b*e+v),255);
        }
        // Les jointures laissent voir le fond du panneau. Leur largeur dépend
        // du plus petit voisin pour garder lisibles les parts de moins de 1 %.
        static byte Couverture139c(double d)=>Canal(255*(.5+d/.51));
        double Joint139c(int i,double t,double r,Color32[] teintes){
            int n=limites.Length-1;
            if(n<=1)return 1;
            double largeur=limites[i+1]-limites[i];
            int voisin=t-limites[i]<limites[i+1]-t?(i+n-1)%n:(i+1)%n;
            // Des teintes bien distinctes se touchent. Un interstice sur le
            // fond du panneau sépare uniquement les nuances trop proches.
            var a=teintes[i];var b=teintes[voisin];
            int rouge=a.r-b.r,vert=a.g-b.g,bleu=a.b-b.b;
            if(rouge*rouge+vert*vert+bleu*bleu>=78*78)return 1;
            double marge=Math.Min(.38,Math.Min(largeur,limites[voisin+1]-limites[voisin])*Tour*r*.085);
            return marge<.07?1:Math.Min(t-limites[i],limites[i+1]-t)*Tour*r-marge;
        }
        internal void Peindre(Color32[] teintes){
            for(int j=0;j<Taille;j++)for(int i=0;i<Taille;i++){
                double x=(i+.5-Taille*.5)*Pas,y=(Taille*.5-j-.5)*Pas;
                double r=Math.Sqrt(x*x+y*y);
                if(r>ExterieurActif+.7 || r<InterieurActif-.7)continue;
                int k=j*Taille+i;
                double t=Position(x,y);
                int s=Secteur(t);
                zone[k]=(byte)(s+1);
                double joint=Joint139c(s,t,r,teintes);
                double force=1-(x*.25+y*.75)/1500;
                // Même teinte dans les texels de transition, pour ne pas
                // interpoler du noir entre un pixel coloré et un pixel vide.
                var base139=Nuance(teintes[s],force,1);
                var actif=Nuance(teintes[s],force,9);
                base139.a=Couverture139c(Math.Min(joint,Math.Min(r-Interieur,Exterieur-r)));
                actif.a=Couverture139c(Math.Min(joint,Math.Min(r-InterieurActif,ExterieurActif-r)));
                fond[k]=base139;
                or[k]=actif;
                accent[k]=Couverture139c(.63-Math.Abs(r-81.15));
            }
        }
        internal Color32[] Pixels(int choix,int survol,int eclat){
            var clair=new Color32(255,(byte)(217+6*eclat),(byte)(148+15*eclat),255);
            for(int i=0;i<image.Length;i++){
                int secteur=zone[i]-1;
                if(secteur<0){image[i]=default;continue;}
                var c=secteur==choix?or[i]:fond[i];
                byte a=c.a;
                if(secteur==choix && accent[i]!=0){
                    int f=accent[i],b=255-f;
                    c.r=(byte)((c.r*b+clair.r*f)/255);
                    c.g=(byte)((c.g*b+clair.g*f)/255);
                    c.b=(byte)((c.b*b+clair.b*f)/255);
                }else if(secteur==survol && survol!=choix){
                    c=Nuance(c,.87,33);
                    c.a=a;
                }
                image[i]=c;
            }
            // Une part trop étroite peut tomber entre deux texels. L'indiquer
            // sur le bord extérieur sans modifier ses angles ni sa cible.
            int index=survol>=0?survol:choix;
            if(index>=0 && index<limites.Length-1 && limites[index+1]>limites[index] &&
                (limites[index+1]-limites[index])*Tour*Exterieur<1.6){
                double t=Centre(index)*Tour,x=Math.Sin(t),y=Math.Cos(t);
                int cx=(int)(Taille*.5+84.2*x/Pas),cy=(int)(Taille*.5+84.2*y/Pas);
                for(int j=Math.Max(0,cy-15);j<=Math.Min(Taille-1,cy+15);j++)
                for(int i=Math.Max(0,cx-15);i<=Math.Min(Taille-1,cx+15);i++){
                    double dx=(i+.5-Taille*.5)*Pas,dy=(j+.5-Taille*.5)*Pas;
                    double d=dx*x+dy*y-84.2;
                    double l=Math.Max(0,Math.Abs(dx*y-dy*x)-2.4);
                    byte a=Couverture139c(.66-Math.Sqrt(d*d+l*l));
                    if(a!=0)image[j*Taille+i]=new Color32(clair.r,clair.g,clair.b,a);
                }
            }
            return image;
        }

    }
}
