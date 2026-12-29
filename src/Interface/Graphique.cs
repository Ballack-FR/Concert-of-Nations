using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        static Access.Box OngletFonds132(int index){
            switch(index){
                case 0:return new Access.Box(42,120,176,45);
                case 1:return new Access.Box(222,120,111,45);
                case 2:return new Access.Box(337,120,186,45);
                case 3:return new Access.Box(527,120,129,45);
                default:return default;
            }
        }
        Courbes132 courbes132;
        readonly Texture2D[] traits132=new Texture2D[Courbes132.Taille];
        bool afficherNotes132;
        int siege132=-1,partie132=-1,pageNotes132;
        void LibererGraphique132(){
            for(int i=0;i<traits132.Length;i++){
                if(traits132[i]!=null)Destroy(traits132[i]);
                traits132[i]=null;
            }
            courbes132=null;
        }
        bool Filtre132(int x,string titre,bool actif){
            var zone=new Rect(x,175,185,36);
            if(Tap(zone,"fonds132/"+x,false))return !actif;
            if(Event.current.type==EventType.Repaint){
                SubTabLight(zone,titre,actif,18);
                Legend(zone,titre,medium??plain??regular,actif?Gold:White,14,.2f,TextAnchor.MiddleCenter,11);
                Help(zone,Tip16.Card(titre,x==44?L.F("PoolBalance"):Mot132(reperes132)));
            }
            return false;
        }
        void LegendeNotes133(){
            Tile(new Rect(52,224,6,6),Silk,3);
            Legend(new Rect(66,215,164,24),Mot132(mesure133),plain??regular,Silk,12,.2f,TextAnchor.MiddleLeft,10);
            for(int i=0;i<5;i++)Tile(new Rect(237+i*6,226,2,2),Silk,1);
            Legend(new Rect(271,215,315,24),Mot132(lacune133),plain??regular,Silk,12,.2f,TextAnchor.MiddleLeft,10);
        }
        void Graphique132(Panel p){
            if(p.Generation!=partie132 || p.Who!=siege132){
                LibererGraphique132();
                partie132=p.Generation;siege132=p.Who;afficherNotes132=false;pageNotes132=0;
            }
            if(Filtre132(44,L.F("VReserve"),!afficherNotes132) ||
                Filtre132(237,Mot132(notes132),afficherNotes132)){
                afficherNotes132=!afficherNotes132;pageNotes132=0;gesture.Cancel();
                LibererGraphique132();return;
            }
            var points=p.Series132;
            if(points==null || points.Length==0)return;
            if(courbes132==null || !courbes132.MemeSerie(points)){
                LibererGraphique132();
                courbes132=new Courbes132(points,afficherNotes132,p.Who,p.Institution);
            }
            var c=courbes132;
            if(c.Premier<0)return;
            int avant=pageNotes132;
            pageNotes132=Math.Min(pageNotes132,c.Pages-1);
            if(c.Pages>1)Stepper(661,178,180,c.Pages,ref pageNotes132,true);
            if(avant!=pageNotes132){LibererGraphique132();return;}
            if(Event.current.type!=EventType.Repaint)return;
            Cue(439,184,AideGraphique132());
            if(afficherNotes132)LegendeNotes133();
            const float gauche=119,bas=445,largeur=Courbes132.Largeur133,hauteur=Courbes132.Hauteur133;
            var souris=Event.current.mousePosition;
            var zone=new Rect(gauche-6,bas-hauteur-6,largeur+12,hauteur+12);
            bool survol=zone.Contains(souris);
            int tour=survol?c.Tour((souris.x-gauche)/largeur):c.Dernier;
            float X(int t)=>gauche+c.X(t)*largeur;
            float Y(int montantAxe)=>bas-hauteur*((float)montantAxe/c.Maximum);
            string Date(int t)=>L.F("Turn",t);
            string entete=afficherNotes132 && !survol?Mot132(derniers133):Date(tour);
            Legend(new Rect(465,175,125,36),entete,plain??regular,Gold,15,.2f,TextAnchor.MiddleRight,11);
            Tile(new Rect(604,223,1,266),Color.white,0,thread);
            for(int i=0;i<=4;i++){
                int valeur=(int)((long)i*c.Maximum/4);
                float y=Y(valeur);
                Rule(y,gauche,largeur);
                Legend(new Rect(36,y-12,74,24),Units(valeur),plain??regular,Quiet,12,.2f,TextAnchor.MiddleRight,9);
            }
            int labels=Math.Min(5,c.Dernier-c.Premier);
            for(int i=0;i<=labels;i++){
                int t=c.Premier+(int)((long)i*(c.Dernier-c.Premier)/Math.Max(1,labels));
                Legend(new Rect(X(t)-25,453,50,24),t.ToString(L.Culture),plain??regular,Quiet,12,.2f);
            }
            if(survol)Tile(new Rect(X(tour)-.5f,bas-hauteur,1,hauteur),Silk,0);
            int offset=pageNotes132*Courbes132.Taille;
            int n=Math.Min(Courbes132.Taille,c.Lignes.Length-offset);
            Rect Case(int k)=>new Rect(619,224+k*44,234,43);
            int actif=-1;
            for(int k=0;k<n;k++)if(Case(k).Contains(souris))actif=k;
            string detail="";
            for(int j=0;j<=n;j++){
                int k=j==n?actif:j;
                if(k<0 || (j<n && k==actif))continue;
                int id=c.Lignes[offset+k];
                var caseLegende=Case(k);
                string nom=id==-1?Mot132(capital132):id==-2?L.F("VReserve"):NameOf(id);
                Color ton=id==-1?Gold:FlowBlue;
                if(id>=0){
                    var e=ResolveEmblem(p,id);
                    if(e.Valid && e.Primary.a>.01f)ton=e.Primary;
                    float max=Math.Max(ton.r,Math.Max(ton.g,ton.b));
                    if(max<.75f)ton=Color.Lerp(ton,White,.42f);
                }
                if(k==actif)Tile(caseLegende,new Color32(137,159,187,48),3);
                else if(actif>=0)ton.a*=.4f;
                if(traits132[k]==null){
                    var t=new Texture2D(FlowTrace.Width,FlowTrace.Height,TextureFormat.RGBA32,false);
                    t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;
                    t.LoadRawTextureData(c.Masque(id));t.Apply(false,true);traits132[k]=t;
                }
                float mx=largeur*FlowTrace.Margin/FlowTrace.Span,my=hauteur*FlowTrace.Margin/FlowTrace.HeightOfPlot;
                var surface=new Rect(gauche-mx,bas-hauteur-my,largeur+2*mx,hauteur+2*my);
                Tile(surface,ton,0,traits132[k]);
                if(k==actif){surface.y+=1;Tile(surface,ton,0,traits132[k]);}
                // Les observations ponctuelles de crédit doivent rester visibles même isolées.
                if(id>=0)foreach(var pt in points){
                    int v=pt.Rating(id);
                    if(v>=0)Tile(new Rect(X(pt.Turn)-2.5f,Y(v)-2.5f,5,5),ton,2.5f);
                }
                int index=c.Index(id,tour,!survol);
                Tile(new Rect(628,caseLegende.y+9,4,26),ton,2);
                SingleLine(new Rect(642,caseLegende.y,199,22),nom,plain??regular,k==actif?Gold:White,14);
                string date="",montant="";
                if(index>=0){
                    var pt=points[index];
                    date=Date(pt.Turn);
                    int valeur=Courbes132.Valeur(pt,id);
                    montant=Units(valeur);
                    float x=X(pt.Turn),y=Y(valeur);
                    Tile(new Rect(x-5,y-5,10,10),ton,5);
                    Tile(new Rect(x-2,y-2,4,4),White,2);
                    if(survol)detail+=(detail==""?"":"\n")+nom+"    "+Tip16.Gold(montant);
                }
                else if(afficherNotes132 && survol)date=Mot132(absence133);
                Legend(new Rect(642,caseLegende.y+21,105,19),date,plain??regular,Quiet,12,.2f,TextAnchor.MiddleLeft,10);
                Legend(new Rect(749,caseLegende.y+18,91,24),montant,plain??regular,Gold,15,.2f,TextAnchor.MiddleRight,10);
                Help(caseLegende,Tip16.Card(nom,date+"    "+Tip16.Gold(montant),null,id<0?L.F("PoolBalance"):Mot132(reperes132)));
            }
            if(survol && detail!="")Help(new Rect(souris.x-3,souris.y-3,6,6),Tip16.Card(Date(tour),detail),live:true);
        }
    }
}
