using System;
using System.Collections.Generic;
using System.Text;
namespace Concert {
    static partial class Tip16 {
        const char FirstMarker='\u0016',SecondMarker='\u0017';
        internal static string First37(string s)=>FirstMarker+s+End;
        internal static string Second37(string s)=>SecondMarker+s+End;

        // Un séparateur de présentation ouvre une ligne. Les rapports chiffrés
        // restent groupés, sans toucher aux noms, aux clés et au journal.
        static string Detail37(string raw){
            string s=Layout.Label(raw??"").Replace("\r","").Trim();
            if(s.IndexOf(" / ",StringComparison.Ordinal)<0)return s;
            var b=new StringBuilder();bool nom=false;
            for(int i=0;i<s.Length;i++){
                char c=s[i];
                if(c==FirstMarker || c==SecondMarker)nom=true;
                if(c==End || c=='\n')nom=false;
                if(c=='/' && !nom && i>0 && s[i-1]==' ' && i+1<s.Length && s[i+1]==' '){
                    while(b.Length!=0 && b[b.Length-1]==' ')b.Length--;
                    int r=i+1;while(r<s.Length && s[r]==' ')r++;
                    bool ratio=i>1 && s[i-2]!=' ' && r==i+2 && r<s.Length && Char.IsDigit(s[r]) && b.Length>0 && Char.IsDigit(b[b.Length-1]);
                    b.Append(ratio?'/':'\n');i=r-1;
                }else b.Append(c);
            }
            return b.ToString();
        }

        static bool Cjk37(char c)=>c>=0x2e80 && c<=0x9fff || c>=0xac00 && c<=0xd7af || c>=0xff01 && c<=0xffef;
        static int FirstLine37(string s,int pos,float width,Func<int,float> mesure){
            int rest=s.Length-pos;
            if(rest<=1 || mesure(rest)<=width)return rest;
            int lo=1,hi=rest-1;
            while(lo<hi){
                int n=(lo+hi+1)/2;
                if(mesure(n)<=width)lo=n;else hi=n-1;
            }
            int cut=pos+lo;
            if(s[cut]!=' '){
                if(Cjk37(s[cut]) || Cjk37(s[cut-1])){
                    if(lo>1 && "。？！：、，；）」》】』…".IndexOf(s[cut])>=0)cut--;
                    if(cut>pos+1 && "（「《【『".IndexOf(s[cut-1])>=0)cut--;
                }else{
                    int blank=s.LastIndexOf(' ',cut-1,lo);
                    if(blank>pos)cut=blank;
                }
            }
            cut=Layout.Groupe138(s,pos,cut);
            if(Char.IsHighSurrogate(s[cut-1]) && Char.IsLowSurrogate(s[cut]))cut+=cut>pos+1?-1:1;
            return cut-pos;
        }
        sealed class Segment37 {
            internal string Texte;
            internal Ink Style;
            internal List<Ink> Couleurs;
            // Une seule méthode pour la coupure de ligne et les positions dessinées.
            internal float Largeur(int debut,int longueur,Func<string,Ink,float> mesure,Row ligne=null){
                if(Style!=Ink.Body)return mesure(Texte.Substring(debut,longueur),Style);
                float x=0;
                for(int k=debut;k<debut+longueur;){
                    var encre=Couleurs[k];int j=k+1;
                    while(j<debut+longueur && Couleurs[j]==encre)j++;
                    if(k>debut)x+=Spacing(encre);
                    string brut=Texte.Substring(k,j-k);
                    if(ligne!=null){
                        string t=brut.Trim();
                        if(t.Length>0){
                            int marge=brut.Length-brut.TrimStart().Length;
                            float dx=marge==0?0:mesure(brut.Substring(0,marge),encre)+Spacing(encre);
                            ligne.Runs.Add(new Run{Text=t,Style=encre,X=x+dx,Width=mesure(t,encre)});
                        }
                    }
                    x+=mesure(brut,encre);k=j;
                }
                return x;
            }
        }
        internal static Sheet Arrange(string message,Func<string,Ink,float> measure,float colonne139=0){
            string[] parts=Detail37(message).Split('\n');
            var blocs=new List<Segment37>();
            float max=0;
            foreach(string raw in parts){
                string part=raw.Trim();if(part.Length==0)continue;
                Ink style=Role(part,blocs.Count==0 && parts.Length>1),active=style;
                var text=new StringBuilder();var colors=new List<Ink>();
                foreach(char ch in part){
                    if(ch==Bright){active=Ink.Strong;continue;}
                    if(ch==Warning){active=Ink.Gold;continue;}
                    if(ch==FirstMarker){active=Ink.First;continue;}
                    if(ch==SecondMarker){active=Ink.Second;continue;}
                    if(ch==End){active=style;continue;}
                    if(Char.IsControl(ch))continue;
                    text.Append(ch);colors.Add(active);
                }
                if(text.Length==0)continue;
                var bloc=new Segment37{Texte=style==Ink.Body?text.ToString():Layout.Caption(text.ToString()),Style=style,Couleurs=colors};
                blocs.Add(bloc);
                max=Math.Max(max,bloc.Largeur(0,bloc.Texte.Length,measure));
            }
            if(colonne139>=232)return Make37(blocs,colonne139,measure);
            float width=Math.Min(278,Math.Max(blocs.Count>1?232:77,max+23));
            Sheet book=Make37(blocs,width,measure);
            return book.Height>=340 && max+23>width?Make37(blocs,Math.Min(424,Math.Max(334,max+23)),measure):book;
        }
        static Sheet Make37(List<Segment37> blocs,float width,Func<string,Ink,float> measure){
            var sheet=new Sheet{Width=width};float y=0;
            foreach(var bloc in blocs){
                var style=bloc.Style;bool band=style!=Ink.Body;
                if(y==0 && !band)y=6;
                if(sheet.Rows.Count>0)y+=band?5:sheet.Rows[sheet.Rows.Count-1].Style==Ink.Body?2:4;
                float height=style==Ink.Title?(bloc.Largeur(0,bloc.Texte.Length,measure)>width-21?22:33):style==Ink.Section?20:16f;
                int pos=0;
                string sentence=bloc.Texte;
                // Layout.Lines appelle la mesure sur des préfixes de la ligne en cours.
                // L’offset reste explicite, même pour deux mots identiques de graisses différentes.
                while(pos<sentence.Length){
                    while(pos<sentence.Length && Char.IsWhiteSpace(sentence[pos]))pos++;
                    if(pos>=sentence.Length)break;
                    if(y+height>501){
                        sheet.Coupee139=true;
                        var last=sheet.Rows[sheet.Rows.Count-1];
                        last.Runs.Clear();last.Runs.Add(new Run{Text="…",Style=Ink.Body,Width=width-20});
                        sheet.Height=last.Y+last.Height+6;return sheet;
                    }
                    int len=FirstLine37(sentence,pos,width-21,n=>bloc.Largeur(pos,n,measure));
                    var row=new Row{Y=y,Height=height,Style=style};
                    if(band)row.Runs.Add(new Run{Text=sentence.Substring(pos,len).TrimEnd(),Style=style,Width=width});
                    else bloc.Largeur(pos,len,measure,row);
                    sheet.Rows.Add(row);y+=height;pos+=len;
                }
            }
            sheet.Height=sheet.Rows.Count==0?0:y+6;
            return sheet;
        }
    }
}
