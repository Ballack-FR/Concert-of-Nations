using System;
using Amplitude.Mercury.UI;
using Amplitude.UI.Renderers;
using UnityEngine;

namespace Concert {
    // La couronne provient de la relation avec l'empire. Conserver ses
    // espaces, les ombres et le métal. Le bulletin ne porte que le symbole.
    static class Relief139c {
        static int Lueur(Color32 c)=>(c.r+2*c.g+c.b)/4;
        static byte Octet(int v)=>(byte)Math.Min(255,Math.Max(0,v));
        static int Rang(int[] poids,int position){
            for(int i=0;i<255;i++)if((position-=poids[i])<0)return i;
            return 255;
        }
        // Une ombre sous le symbole, adaptée à la largeur de la tuile.
        internal static bool FondClair(Color32 c)=>2*c.r+5*c.g+c.b>=146*8;
        static int Bord(Color32[] brut,int i,int w){
            int x=i%w,y=i/w,h=brut.Length/w,r=Math.Max(1,(w+11)/23);
            int maximum=0;
            for(int d=1;d<=r;d++){
                int a=Math.Max(0,x-d),b=Math.Min(w-1,x+d);
                int c=Math.Max(0,y-d)*w,e=Math.Min(h-1,y+d)*w;
                int haut=Math.Max(brut[c+x].a,brut[e+x].a);
                int cote=Math.Max(brut[y*w+a].a,brut[y*w+b].a);
                maximum=Math.Max(maximum,Math.Max(haut,cote)*(r*3+1-d)/(3*r));
                if(maximum==255)break;
            }
            return maximum/2;
        }
        internal static void Graver(Color32[] pixels,int largeur,bool symbole,bool bulletin,bool ombre=true){
            var brut=(Color32[])pixels.Clone();
            int sombre=0,clair=0;
            if(!symbole){
                var tons=new int[256];
                int n=0;
                foreach(var c in brut)if(c.a>=96){tons[Lueur(c)]++;n++;}
                sombre=Rang(tons,n/10);
                clair=Rang(tons,n*8/10);
            }
            for(int i=0;i<pixels.Length;i++){
                var c=brut[i];
                var gauche=brut[i%largeur==0?i:i-1];
                var droite=brut[i%largeur==largeur-1?i:i+1];
                var haut=brut[i+largeur>=brut.Length?i:i+largeur];
                var bas=brut[i<largeur?i:i-largeur];
                int voisins=gauche.a+droite.a+haut.a+bas.a;
                int relief=4*c.a-voisins;
                if(symbole){
                    // Le coeur d'un bulletin est toujours blanc. Sur un fond
                    // lumineux, la sous-couche reste hors des traits opaques.
                    byte a=Octet((c.a+relief/8-35)*255/181);
                    if(bulletin){
                        int sous=ombre && a<255?Bord(brut,i,largeur)*(255-a)/255:0;
                        if(sous==0)pixels[i]=new Color32(255,255,255,a);
                        else{
                            int opacite=a+sous;
                            pixels[i]=new Color32((byte)((a*255+sous*30)/opacite),
                                (byte)((a*255+sous*36)/opacite),(byte)((a*255+sous*58)/opacite),(byte)opacite);
                        }
                    }else{
                        int ombreLocale=Octet((haut.a+gauche.a/2-c.a)*2/3);
                        int arriere=ombreLocale*(255-a)/255;
                        int force=a+arriere;
                        int v=force==0?255:a*255/force;
                        pixels[i]=new Color32(Octet(48+207*v/255),Octet(31+197*v/255),Octet(25+143*v/255),(byte)force);
                    }
                }else{
                    // L'ancienne conversion ramenait les 256 tons du cadre à
                    // 32 gris clairs, puis les multipliait par une seconde teinte.
                    int l=Lueur(c);
                    int detail=4*l-Lueur(gauche)-Lueur(droite)-Lueur(haut)-Lueur(bas);
                    int or=clair-sombre>=24?(l-sombre)*255/(clair-sombre)+detail/4:210;
                    or=Octet(or+(bas.a+droite.a-haut.a-gauche.a)/6);
                    byte a=Octet((c.a+relief/5-37)*255/135);
                    pixels[i]=new Color32(Octet(51+204*or/235),Octet(30+190*or/255),Octet(22+128*or/255),a);
                }
            }
        }
    }

    // Un échantillon de couverture par pixel de sortie. Garder la silhouette
    // de la relation diplomatique, y compris les espaces entre deux feuilles.
    static class Couronne139d {
        static float Limite(float x)=>x<0?0:x>1?1:x;
        static byte Teinte(float x)=>(byte)(Limite(x/255)*255+.5f);
        static Color32 Or(float poids,float face,float a){
            float rouge=151+104*poids,vert=91+133*poids,bleu=48+110*poids;
            return new Color32(Teinte(43+(rouge-43)*face),Teinte(27+(vert-27)*face),
                Teinte(24+(bleu-24)*face),Teinte(a*255));
        }
        // Les texels d'origine peuvent être peu nombreux. Échantillonner le
        // masque avant la mise en relief évite une nouvelle interpolation de l'or.
        static float Valeur(Color32 c,bool alpha)=>alpha?c.a:(c.r+2*c.g+c.b)*.25f;
        static float Lire(Color32[] p,int w,int h,float x,float y,bool alpha){
            x=Math.Min(w-1,Math.Max(0,x)); y=Math.Min(h-1,Math.Max(0,y));
            int i=(int)x,j=(int)y,r=Math.Min(w-1,i+1),t=Math.Min(h-1,j+1);
            float a=x-i,b=y-j;
            return (1-b)*((1-a)*Valeur(p[j*w+i],alpha)+a*Valeur(p[j*w+r],alpha))
                     + b*((1-a)*Valeur(p[t*w+i],alpha)+a*Valeur(p[t*w+r],alpha));
        }
        // Lors d'une réduction une nervure peut passer entièrement entre deux
        // centres de pixels. Mesurer sa surface avant de tracer le filet.
        static float Couverture(Color32[] p,int w,int h,int n,int x,int y){
            float l=x*w/(float)n,r=(x+1)*w/(float)n,b=y*h/(float)n,t=(y+1)*h/(float)n;
            float somme=0;
            for(int j=(int)b;j<t;j++)for(int i=(int)l;i<r;i++){
                float portion=(Math.Min(i+1,r)-Math.Max(i,l))*(Math.Min(j+1,t)-Math.Max(j,b));
                somme+=portion*Limite((p[j*w+i].a-80)/96f);
            }
            return Limite(1.6f*somme/((r-l)*(t-b)));
        }
        internal static Color32[] Frapper(Color32[] source,int w,int h,int n,bool symbole){
            var v=new float[n*n];var p=new Color32[n*n];
            int max=0,min=255;
            for(int i=0;i<source.Length;i++){max=Math.Max(max,(int)source[i].a);min=Math.Min(min,(int)source[i].a);}
            if(max<=37 || (max-min<=2 && min<=224))return p;
            // Une image pleine en couleur doit conserver ses couleurs, sans fond noir artificiel.
            bool pleine=min>224;
            float seuil=Math.Min(128,max*.56f);
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                float sx=(x+.5f)*w/n-.5f,sy=(y+.5f)*h/n-.5f;
                int i=y*n+x;
                if(pleine){
                    p[i]=source[Math.Min(h-1,(int)(sy+.5f))*w+Math.Min(w-1,(int)(sx+.5f))];
                    continue;
                }
                v[i]=Lire(source,w,h,sx,sy,true);
            }
            if(pleine)return p;
            float filet=symbole?Math.Min(.97f,n*.036f):Math.Min(1.05f,n*.022f);
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                int i=y*n+x;
                float z=v[i],g=v[x==0?i:i-1],d=v[x==n-1?i:i+1],b=v[y==0?i:i-n],t=v[y==n-1?i:i+n];
                float gx=(d-g)*.5f,gy=(t-b)*.5f;
                // Transition en pixels physiques. Un masque binaire conserve un
                // trait de bord même lorsque les deux échantillons sont opaques.
                float pente=(float)Math.Sqrt(gx*gx+gy*gy);
                // Une nervure très fine peut culminer sous le milieu de l'échelle.
                // N'abaisser le seuil que si aucun coeur opaque n'est adjacent.
                float pic=Math.Max(z,Math.Max(Math.Max(g,d),Math.Max(t,b)));
                float iso=Math.Min(seuil,Math.Max(90,pic*.82f));
                float distance=(z-iso)/Math.Max(15,pente);
                if(z<=0 && Math.Max(Math.Max(g,d),Math.Max(t,b))>=240)distance=-.92f;
                float pigment=Limite(.5f+distance);
                if((w>n || h>n) && pigment<1 && pic<115){
                    // Au bord d'un aplat déjà net, préserver le filet de bronze.
                    pigment=Math.Max(pigment,Couverture(source,w,h,n,x,y));
                }
                float a=Math.Max(pigment,Limite(.5f+distance+filet));
                if(a<=0)continue;
                float face=pigment/a;
                float lumiere=Limite((gx-gy)/(Math.Max(pente,1)*2)+.5f);
                float poids=symbole?.80f+.2f*lumiere:.56f+.4f*lumiere;
                if(!symbole){
                    float l=Lire(source,w,h,(x+.5f)*w/n-.5f,(y+.5f)*h/n-.5f,false);
                    poids=Limite(poids+(l-175)*.00085f);
                }
                p[i]=Or(poids,face,a);
            }
            return p;
        }
    }


    public sealed partial class Plugin {
        // Pendant la préparation, garder un bord fin et la couleur de l'empire.
        void Cadre139d(Emblem e,Rect cadre){
            if(e.Rim.IsDefined)Tile(cadre,Brass,cadre.width/2,null,1);
        }
        // Même repère local que la ligne, son masque et son survol.
        static Rect Centre133(Rect caseLibre,Rect proportion){
            float cote=Mathf.Clamp(Mathf.Min(proportion.width,proportion.height),.26f,1f)*caseLibre.width;
            return new Rect(caseLibre.center.x-cote/2,caseLibre.center.y-cote/2,cote,cote);
        }
        // InternationalScreen_MemberItem. Lire les calques et les proportions du modèle sans le déplacer.
        // La relation du joueur détermine le cadre de chaque portrait via ResolveEmblem.
        int modeleLu132=-1;
        Rect fondLois132,marqueLois132;
        void LirePortrait132(){
            if(modeleLu132==Time.frameCount)return;
            modeleLu132=Time.frameCount;
            fondLois132=marqueLois132=default;
            fond139e=signe139e=bord139e=null;
            if(congressScreen==null)return;
            var panel=PartOf<object>(congressScreen,"civicVotePanel");
            var item=PartOf<object>(panel,"memberItemSample");
            var sample=PartOf<DiplomaticPortrait>(item,"empirePortrait");
            if(sample==null)return;
            var frame=portraitBorder?.GetValue(sample) as UIAbstractImage;
            if(frame==null)return;
            bord139e=frame;
            fond139e=portraitGround?.GetValue(sample) as UIAbstractImage;
            signe139e=portraitMark?.GetValue(sample) as UIAbstractImage;
            fondLois132=RelativeImage(fond139e,frame,.81f);
            marqueLois132=RelativeImage(signe139e,frame,.52f);
        }
        bool PortraitLois132(Emblem e,Rect rect){
            if(!e.Valid || Event.current.type!=EventType.Repaint)return false;
            try{LirePortrait132();}catch(Exception ex){ReportEmblem(ex);}
            try{
                if(Tirage139e(e,rect,false))return true;
                var plate=Centre133(rect,new Rect(.08f,.08f,.84f,.84f));
                var mark=Centre133(rect,new Rect(.21f,.21f,.58f,.58f));
                Tile(plate,e.Primary,plate.width/2);
                Cadre139d(e,rect);
                return AtlasPart(e.Symbol,mark,true,Color.white,Relief139c.FondClair(e.Primary)?Trace139c.BulletinClair:Trace139c.Bulletin);
            }catch(Exception ex){ReportEmblem(ex);return false;}
        }
        bool MedalLeader132(int id,Rect rect){
            if(Event.current.type!=EventType.Repaint || !PortraitLois132(ResolveEmblem(drawing,id),rect))return false;
            PlayerHover(rect,id);
            return true;
        }

        // InternationalEmpireBlip. Le disque occupe la case, sans cadre ni relief.
        bool MedalVote132(int id,Rect rect){
            if(Event.current.type!=EventType.Repaint)return false;
            var e=ResolveEmblem(drawing,id);
            if(!e.Valid)return false;
            try{
                if(Tirage139e(e,rect,true)){PlayerHover(rect,id);return true;}
                var plate=rect;
                Tile(plate,e.Primary,plate.width/2);
                var mark=Within(rect,new Rect(.145f,.145f,.71f,.71f));
                if(!AtlasPart(e.Symbol,mark,true,Color.white,Relief139c.FondClair(e.Primary)?Trace139c.BulletinClair:Trace139c.Bulletin))return false;
                PlayerHover(rect,id);
                return true;
            }catch(Exception ex){ReportEmblem(ex);return false;}
        }
    }
}
