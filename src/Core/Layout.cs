using System;
using System.Collections.Generic;
namespace Concert {
    static class Layout {
        // Old receipts and lookup keys retain their separators. Space columns only
        // at presentation time, before measuring the line and before rendering.
        static readonly System.Text.RegularExpressions.Regex separators=
            new System.Text.RegularExpressions.Regex(" +[·•] +");
        internal static string Label(string text){
            return text==null || text.IndexOf('·')<0 && text.IndexOf('•')<0 ? text : separators.Replace(text,"    ");
        }
        internal static string Bulletin(Notice e,int who,Func<int,string> name){
            // A collective notice is stored once per eligible reader, with A == B.
            // That reader did not necessarily propose or cast the deciding vote.
            if(e.A==e.B && (e.Message??"").StartsWith("Emprunt d’État n° ",StringComparison.Ordinal))return L.F("BMSovereign");
            if(e.A==e.B)return (e.Message??"").StartsWith("Pacte n",StringComparison.Ordinal)
                ?L.T("Conseil de défense"):L.T("Gouvernement");
            return name(e.A==who?e.B:e.A);
        }
        // HUMANKIND's diplomacy panel floors the unscaled amount before compacting it.
        // This is a presentation conversion only. All settlement values remain in millièmes.
        internal static long Whole(long milli)=>milli/1000L-(milli%1000L<0?1:0);
        internal static string Integer(long value)=>value.ToString("0",L.Culture);
        internal static string StockText(long milli)=>Integer(Whole(milli));
        internal static string MoneyLine(Panel p,int? raw,string label=null){
            long flow=raw.HasValue?Whole(raw.Value):p.Net;
            return L.F("Economy",label??StockText(p.Raw),(flow>0?"+":"")+Integer(flow));
        }
        internal struct Crop {public int Start,Caret;public string Text;}
        internal static Crop Slice(string value,int caret,float width,Func<string,float> measure){
            string s=value??"";
            caret=Math.Max(0,Math.Min(s.Length,caret));
            int first=0,last=caret;
            while(first<last){
                int m=(first+last)/2;
                if(measure(s.Substring(m,caret-m))<=width)last=m;else first=m+1;
            }
            int lo=caret,hi=s.Length;
            while(lo<hi){
                int m=(lo+hi+1)/2;
                if(measure(s.Substring(first,m-first))<=width)lo=m;else hi=m-1;
            }
            return new Crop{Start=first,Caret=caret-first,Text=s.Substring(first,lo-first)};
        }
        public static string Caption(string label){return (label??"").ToUpper(L.Culture);}
        // Use the physical width of the run and its tracking. Keep a legible floor for a two-line caption.
        public static float Fitted(float normal,float floor,float space,float measured){
            return measured<=space || measured<=0?normal:Math.Max(floor,normal*space/measured);
        }
        public static string FaceText(string original,Func<char,bool> has){
            string value=original.Replace('\u202f',' ').Replace('\u00a0',' ').Replace("\r","");
            const string symbols="•‹›→−’–—×";
            const string similar="·<>>-'--x";
            char[] result=null;
            for(int i=0;i<value.Length;i++){
                var ch=value[i];
                if(ch=='\n' || has(ch))continue;
                int at=symbols.IndexOf(ch);
                if(at<0 || !has(similar[at]))return null;
                if(result==null)result=value.ToCharArray();
                result[i]=similar[at];
            }
            return result==null?value:new string(result);
        }
        // Use the glyphs Paint will actually draw. A line break does not consume any
        // horizontal room and a two-line transfer needs only its widest line.
        internal static float CaptionWidth(string text,Func<char,bool> has,Func<string,float> measure){
            if(String.IsNullOrEmpty(text))return 0;
            var rendered=FaceText(text,has)??text;
            if(rendered.IndexOf('\n')<0)return measure(rendered);
            float width=0;
            foreach(string line in rendered.Split('\n'))width=Math.Max(width,measure(line));
            return width;
        }
        static bool IsCjk(char c){return c>=0x2e80 && c<=0x9fff || c>=0xac00 && c<=0xd7af || c>=0xff01 && c<=0xffef;}
        internal static int Groupe138(string s,int pos,int cut){
            if(cut>pos && cut+1<s.Length && s[cut]==' ' && Char.IsDigit(s[cut-1]) &&
                (Char.IsDigit(s[cut+1]) || s[cut+1]=='%')){
                int debut=cut;
                while(debut>pos){
                    char c=s[debut-1];
                    if(Char.IsDigit(c) || c==',' || c=='.' || c==' ' && debut>pos+1 && Char.IsDigit(s[debut-2]))debut--;
                    else break;
                }
                if(debut>pos+1 && s[debut-1]==' ')cut=debut-1;
            }
            return cut;
        }
        public static string[] Lines(string text,float width,int max,Func<string,float> measure){
            string tail=(text??"").Replace("\r","").Trim();
            var result=new List<string>();
            while(tail.Length!=0 && result.Count<max){
                int split=tail.IndexOf('\n');
                string word=split<0?tail:tail.Substring(0,split);
                if(measure(word)<=width && (split<0 || result.Count+1<max)){
                    result.Add(word);
                    tail=split<0?"":tail.Substring(split+1);
                    continue;
                }
                bool end=result.Count+1==max;
                string extra=end?"…":"";
                int lo=0,hi=word.Length;
                while(lo<hi){
                    int len=(lo+hi+1)/2;
                    if(measure(word.Substring(0,len)+extra)<=width)lo=len;
                    else hi=len-1;
                }
                int n=Math.Max(1,lo);
                if(!end && n<word.Length && word[n]!=' '){
                    if(IsCjk(word[n]) || IsCjk(word[n-1])){
                        if(n>1 && "。？！：、，；）」》】』…".IndexOf(word[n])>=0)n--;
                        if(n>1 && "（「《【『".IndexOf(word[n-1])>=0)n--;
                    }else{
                        int blank=word.LastIndexOf(' ',n);
                        if(blank>0)n=blank;
                    }
                    if(n>1 && Char.IsHighSurrogate(word[n-1]))n--;
                }
                if(!end)n=Groupe138(word,0,n);
                result.Add(word.Substring(0,Math.Min(word.Length,n)).TrimEnd()+extra);
                tail=tail.Substring(Math.Min(n,tail.Length)).TrimStart();
            }
            return result.ToArray();
        }
    }
}
