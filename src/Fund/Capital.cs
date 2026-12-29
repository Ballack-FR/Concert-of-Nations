using System;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        // La tribune contient la liste large avant le groupe IMGUI de l'article.
        // Le même modèle et les mêmes cibles alimentent les deux dispositions.
        bool GrandeTribune128=>inPane98 && room100.Roster;
        Rect cadran126=>GrandeTribune128?new Rect(42,169,Anneau126.Tribune,Anneau126.Tribune):
            new Rect(46,168,Anneau126.Diametre,Anneau126.Diametre);
        Anneau126 anneau126;
        Texture2D textureCapital126;
        int[] valeurs126,cles126;
        Emblem[] insignes126;
        Color32[] teintes126;
        int secteur126=-2,ligne126=-1,appui126,survol130=-1,eclat130,selection130;
        long debut130;
        bool peinture126;

        void LibererCapital126(){
            if(textureCapital126!=null)Destroy(textureCapital126);
            textureCapital126=null;anneau126=null;insignes126=null;
            cles126=valeurs126=null;teintes126=null;ligne126=-1;appui126=selection130=0;
        }
        // Clé 0 = aucune sélection, -1 = agrégat anonyme. Un changement d'ordre
        // ne doit jamais transférer la sélection à l'empire de la ligne suivante.
        int PreparerCapital126(Panel p,int inconnus){
            var liste=p.MembersList;
            int n=liste.Length+(inconnus>0?1:0);
            bool changer=anneau126==null || cles126.Length!=n;
            if(changer){
                valeurs126=new int[n];cles126=new int[n];
                insignes126=new Emblem[n];teintes126=new Color32[n];
            }
            int moi=0,choix=-1;
            for(int i=0;i<n;i++){
                int cle=i<liste.Length?liste[i].Empire+1:-1;
                int montant=i<liste.Length?liste[i].Quota:inconnus;
                if(cle==p.Who+1)moi=i;
                if(cle==seatPage)choix=i;
                if(cles126[i]!=cle || valeurs126[i]!=montant)changer=true;
                cles126[i]=cle;valeurs126[i]=montant;
            }
            if(changer){
                anneau126=new Anneau126(valeurs126);
                peinture126=true;
            }
            if(choix<0){choix=moi;seatPage=cles126[choix];}
            if(Event.current.type==EventType.Repaint){
                for(int i=0;i<n;i++){
                    var e=cles126[i]>0?ResolveEmblem(p,cles126[i]-1):default;
                    insignes126[i]=e;
                    Color32 c=e.Valid && e.Primary.a>.01f?(Color32)e.Primary:new Color32(109,131,157,255);
                    if(teintes126[i].r!=c.r || teintes126[i].g!=c.g || teintes126[i].b!=c.b)peinture126=true;
                    teintes126[i]=c;
                }
            }
            return choix;
        }
        int ViserCapital126(Vector2 souris){
            var ecart=souris-cadran126.center;
            float scale=Anneau126.Diametre/cadran126.width;
            return anneau126.Cible(ecart.x*scale,ecart.y*scale,Array.IndexOf(cles126,seatPage));
        }
        string NomCapital126(int i)=>cles126[i]<0?L.F("FundUnknown108"):NameOf(cles126[i]-1);
        string PartCapital126(Panel p,int i)=>Anneau126.Part(valeurs126[i],p.Capital,L.Culture);
        bool Sortie126(Panel p,int i)=>i<p.MembersList.Length && p.MembersList[i].Vote<0;
        string AideCapital126(Panel p,int i){
            string nom=cles126[i]<0?NomCapital126(i):PlayerTip(cles126[i]-1);
            return Tip16.Card(nom,L.F("Quota",Tip16.Strong(Units(valeurs126[i])))+"    "+Tip16.Gold(PartCapital126(p,i))+
                (Sortie126(p,i)?"\n"+L.F("B037"):""),L.F("FundEquity"),L.F("PoolEquity"));
        }
        void InsigneCapital126(int i,Rect r){
            if(insignes126[i].Valid && PortraitLois132(insignes126[i],r))return;
            Tile(r,teintes126[i],r.width/2);
            Tile(r,Brass,r.width/2,null,1);
        }
        // Le grand registre est dessiné en dehors du groupe de l'article.
        string ficheLigne128;
        Rect cibleLigne128;
        void ListeCapital126(Panel p,int inconnus,bool tribune){
            int choix=PreparerCapital126(p,inconnus);
            var souris=Event.current.mousePosition;
            int arc=ViserCapital126(tribune?souris-new Vector2(room100.Article,40):souris);
            bool dessin=Event.current.type==EventType.Repaint;
            int colonnes=tribune?1:2,places=tribune?10:4;
            int n=cles126.Length,lignes=(n+colonnes-1)/colonnes;
            if(tribune)Caps(new Rect(0,151,224,31),L.F("FundMembers94"),White,11,TextAnchor.MiddleLeft);
            var piste=tribune?new Rect(0,186,238,410):new Rect(234,216,624,100);
            if(arc>=0)membersFirst100=Rows.Reveal(membersFirst100,arc/colonnes,places);
            membersFirst100=ScrollRows(membersFirst100,lignes,places,piste);
            int premier=membersFirst100*colonnes;
            ligne126=-1;
            for(int i=premier;i<Math.Min(n,premier+places*colonnes);i++){
                int rang=(i-premier)/colonnes;
                Rect r=tribune?new Rect(0,186+41*rang,222,39):new Rect(235+305*(i%2),216+25*rang,300,24);
                bool survol=r.Contains(souris);
                if(survol)ligne126=i;
                string cle="Fonds/"+cles126[i];
                if(Tap(r,cle,false))seatPage=cles126[i];
                if(!dessin)continue;
                bool actif=survol || arc==i,elu=choix==i;
                var couleur=actif?Gold:elu?Brass:White;
                float rayon=r.height/2;
                Tile(r,actif?new Color32(75,95,122,255):elu?new Color32(49,70,97,245):
                    new Color32(13,28,49,196),rayon);
                if(actif || elu)Tile(r,couleur,rayon,null,actif?1.4f:.85f);
                if(PressedHere(r,cle))Tile(r,new Color32(11,21,34,90),rayon);
                InsigneCapital126(i,tribune?new Rect(r.x+2,r.y,39,39):new Rect(r.x+4,r.y+1.5f,r.height-3,r.height-3));
                float x=r.x+r.height+5;
                var nom=tribune?new Rect(x,r.y,164,20):new Rect(x,r.y,139,r.height);
                var montant=tribune?new Rect(x,r.y+18,90,20):new Rect(r.x+168,r.y,65,r.height);
                var part=tribune?new Rect(r.x+143,r.y+18,65,20):new Rect(r.x+234,r.y,58,r.height);
                var face=plain??regular;
                string texte=Rows.Fit(NomCapital126(i),nom.width-2,t=>RunWidth(face,t,11.3f,.14f));
                Legend(nom,texte,face,couleur,tribune?13:12,.14f,TextAnchor.MiddleLeft,11);
                Legend(montant,valeurs126[i].ToString("N0",L.Culture),face,Sortie126(p,i)?Rust:White,12,.15f,
                    tribune?TextAnchor.MiddleLeft:TextAnchor.MiddleRight,10);
                Legend(part,PartCapital126(p,i),face,actif || elu?Gold:Silk,12,.1f,TextAnchor.MiddleRight,10);
                if(survol){
                    if(tribune){ficheLigne128=AideCapital126(p,i);cibleLigne128=r;}
                    else Help(r,AideCapital126(p,i));
                }
            }
        }
        void Capital126(Panel p,FundDisplay108 vue){
            bool tribune=GrandeTribune128;
            FundOverview(p,true);
            if(!tribune)ListeCapital126(p,vue.Unseen,false);
            else if(anneau126==null)return;
            var ev=Event.current;
            int arc=ViserCapital126(ev.mousePosition);
            if(ev.type==EventType.MouseDown && ev.button==0)appui126=arc<0?0:cles126[arc];
            if(Tap(cadran126,"Fonds/anneau",false) && arc>=0 && appui126==cles126[arc])seatPage=appui126;
            if(ev.type!=EventType.Repaint)return;
            int choix=Array.IndexOf(cles126,seatPage);
            if(choix<0)return;
            int survol=arc>=0?arc:ligne126;
            int actif=survol>=0?survol:choix;
            // Six nuances sur 240 ms, sans recalculer la géométrie à chaque image.
            long maintenant=clock.ElapsedMilliseconds;
            if(selection130!=seatPage){selection130=seatPage;debut130=maintenant;}
            int eclat=(int)Math.Max(0,6-(maintenant-debut130)/40);
            if(textureCapital126==null){
                textureCapital126=new Texture2D(Anneau126.Taille,Anneau126.Taille,TextureFormat.RGBA32,false){
                    wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
                secteur126=-2;
            }
            if(peinture126 || secteur126!=choix || survol130!=survol || eclat130!=eclat){
                if(peinture126)anneau126.Peindre(teintes126);
                textureCapital126.SetPixels32(anneau126.Pixels(choix,survol,eclat));
                textureCapital126.Apply(false,false);
                secteur126=choix;survol130=survol;eclat130=eclat;peinture126=false;
            }
            GUI.DrawTexture(cadran126,textureCapital126);
            var centre=cadran126.center;
            string montant=valeurs126[actif].ToString("N0",L.Culture);
            if(tribune){
                string partSurCapital=L.F("VotesCount",montant,p.Capital.ToString("N0",L.Culture));
                if(RunWidth(plain??regular,partSurCapital,11.3f,0)<=128)montant=partSurCapital;
            }
            if(tribune){
                bool sortant=Sortie126(p,actif);
                Legend(new Rect(129,sortant?270:279,138,31),NomCapital126(actif),medium??regular,White,15,.1f,TextAnchor.MiddleCenter,11);
                Legend(new Rect(124,sortant?320:312,148,34),PartCapital126(p,actif),plain??regular,Gold,26,.1f,TextAnchor.MiddleCenter,16);
                Legend(new Rect(133,sortant?355:348,130,19),montant,plain??regular,Silk,14,0,TextAnchor.MiddleCenter,11);
                if(sortant)Legend(new Rect(123,302,150,17),L.F("B037"),plain??regular,Rust,12,.1f,TextAnchor.MiddleCenter,10);
            }else{
                Legend(new Rect(98,222,70,26),NomCapital126(actif),plain??regular,White,11,0,TextAnchor.MiddleCenter,10);
                Legend(new Rect(92,248,82,20),PartCapital126(p,actif),plain??regular,Gold,16,.1f,TextAnchor.MiddleCenter,11);
                Legend(new Rect(99,268,68,24),montant,plain??regular,Silk,11,0,TextAnchor.MiddleCenter,10);
            }
            if(arc>=0)Help(cadran126,AideCapital126(p,arc));
            else if((ev.mousePosition-centre).sqrMagnitude<cadran126.width*cadran126.width*.083f)
                Help(cadran126,Tip16.Card(NomCapital126(actif),L.F("Quota",Units(valeurs126[actif]))+
                    (Sortie126(p,actif)?"\n"+L.F("B037"):"")+"\n"+L.F("MemberCount",p.Members,p.MembersList.Length,Units(p.Capital))+
                    "\n"+L.F("PoolEquity"),L.F("VLoans"),p.Risk103));
        }
    }
}
