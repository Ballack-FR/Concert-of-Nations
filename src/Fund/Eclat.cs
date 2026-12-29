using System;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        int generationEclat139=-1,lecteurEclat139=-1;
        Selection126 eclatEnCours139;
        long debutEclat139,imageEclat139;
        bool eclatAffiche139;
        Bulles139 bulles139;
        Texture2D textureEclat139;

        // Le camp du bulletin personnel ne dit rien du résultat collectif.
        // Un quorum manquant, un partage ou un arrêt ne désignent pas de vainqueur.
        static int CampEclat139(Docket d,FundReading v){
            if(!v.QuorumMet)return 0;
            if(d.Stage==Decision.Denied)
                return d.No30>d.Yes && d.No30>d.Power-d.Yes-d.No30?-1:0;
            if(d.Stage==Decision.Paid || d.Stage==Decision.Review || d.Stage==Decision.Hold)
                return v.Majority?1:0;
            return 0;
        }

        // Appelé dans la passe de dessin, juste après le tracé de l'hémicycle.
        void Eclat131(Panel p,Docket d,FundReading v,Rect arc,bool moving,long now){
            if(generationEclat139!=p.Generation || lecteurEclat139!=p.Who){
                generationEclat139=p.Generation;lecteurEclat139=p.Who;
                eclatEnCours139=null;
            }
            if(d.Stage==Decision.Ballot || moving)return;
            int camp=CampEclat139(d,v);
            if(camp==0)return;
            // Une sélection par visite. Le reclassement du dossier et le
            // passage du tour conservent la même sélection.
            if(eclatEnCours139!=scrutin126){
                eclatEnCours139=scrutin126;
                eclatAffiche139=false;
                debutEclat139=now;imageEclat139=-1;
            }
            long age=now-debutEclat139;
            const int apparition=140,fondu=700,duree=3600;
            // Si le rendu s'est interrompu avant la première image nette,
            // reprendre à la fin de l'apparition, une seule fois.
            if(!eclatAffiche139 && age>duree-fondu){
                age=apparition;
                debutEclat139=now-age;
            }
            if(age<=0 || age>=duree)return;
            if(bulles139==null)bulles139=new Bulles139();
            if(textureEclat139==null){
                textureEclat139=new Texture2D(Bulles139.W,Bulles139.H,TextureFormat.RGBA32,false){
                    wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
                imageEclat139=-1;
            }
            long image=(age*60+500)/1000;
            if(image!=imageEclat139){
                imageEclat139=image;
                bulles139.Peindre(image/60.0,camp,deskScale);
                textureEclat139.LoadRawTextureData(bulles139.Pixels);
                textureEclat139.Apply(false,false);
            }
            float alpha=Math.Min(1,age/(float)apparition)*Math.Min(1,(duree-age)/(float)fondu);
            float w=Bulles139.W/2f,h=Bulles139.H/2f;
            Tile(new Rect(camp>0?arc.x:arc.xMax-w,arc.yMax-h,w,h),new Color(1,1,1,alpha),0,textureEclat139);
            // Un défilement rapide peut ne montrer qu'une passe transparente.
            if(alpha==1)eclatAffiche139=true;
        }
    }

    // Même double définition et même origine basse que la texture de l'hémicycle.
    // Une seule petite surface mobile, sans création d'objet ni tirage aléatoire par image.
    sealed class Bulles139 {
        internal const int W=256,H=320;
        internal readonly byte[] Pixels=new byte[W*H*4];
        readonly byte[] fond=new byte[W*H*4];
        int cote;

        void Lueur(int camp){
            cote=camp;
            // Le filtre bilinéaire interpole aussi la couleur des texels transparents.
            // Un bord noir y tracerait un anneau gris autour de chaque point blanc.
            for(int k=0;k<fond.Length;k+=4)fond[k]=fond[k+1]=fond[k+2]=255;
            for(int y=0;y<190;y++)for(int x=0;x<W;x++){
                int k=4*(y*W+(camp>0?x:W-1-x));
                double dx=Hemicycle126.Radius-x-.5,dy=y+.5;
                double r=Math.Sqrt(dx*dx+dy*dy);
                double centre=(r-328)/81;
                double force=Math.Max(0,1-centre*centre)*(1-dy/190);
                double halo=force*force,lumiere=halo*halo;
                fond[k+3]=(byte)(175*halo);
                if(fond[k+3]<8)continue;
                fond[k]=(byte)(camp>0?233+22*lumiere:135+120*lumiere);
                fond[k+1]=(byte)(camp>0?142+113*lumiere:145+110*lumiere);
                fond[k+2]=(byte)(camp>0?28+204*lumiere:158+97*lumiere);
            }
        }

        internal void Peindre(double age,int camp,float echelle){
            if(cote!=camp)Lueur(camp);
            Array.Copy(fond,Pixels,fond.Length);
            for(int j=0;j<180;j++){
                double vitesse=.78+(j*47%31)*.016;
                double phase=(j*.61803398875+age*vitesse)%1;
                if(phase>.12+age*vitesse)continue;
                double angle=.022+phase*(.59+.006*(j*71%43));
                double rayon=256+(j*53%144);
                double x=Hemicycle126.Radius-rayon*Math.Cos(angle),y=rayon*Math.Sin(angle);
                if(camp<0)x=W-x;
                double taille=(1.55+.25*(j%6))/Math.Max(.72,echelle);
                double intensite=Math.Min(1,phase*18)*(1-phase*phase*phase);
                Point(x,y,taille,intensite,j%9);
            }
        }

        void Point(double cx,double cy,double taille,double force,int nuance){
            bool blanc=nuance<5;
            byte r=(byte)(blanc || cote>0?255:240);
            byte g=(byte)(blanc?255:cote>0 && nuance==8?215:246);
            byte b=(byte)(blanc || cote<0?255:nuance==8?98:165);
            int limite=(int)Math.Ceiling(taille+.5);
            int x0=(int)cx,y0=(int)cy;
            for(int y=Math.Max(0,y0-limite);y<=Math.Min(H-1,y0+limite);y++)
            for(int x=Math.Max(0,x0-limite);x<=Math.Min(W-1,x0+limite);x++){
                double dx=x+.5-cx,dy=y+.5-cy;
                double bord=taille-Math.Sqrt(dx*dx+dy*dy);
                if(bord<=-.5)continue;
                int k=4*(y*W+x);
                byte a=(byte)(255*force*Math.Min(1,bord+.5));
                if(a<=Pixels[k+3])continue;
                Pixels[k]=r;
                Pixels[k+1]=g;
                Pixels[k+2]=b;
                Pixels[k+3]=a;
            }
        }
    }
}
