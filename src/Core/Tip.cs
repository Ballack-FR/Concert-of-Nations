using System;
using System.Collections.Generic;
using System.Text;
namespace Concert {
    // Private runs interpreted by the tooltip painter only. Neither rich text nor dynamic markup.
    static partial class Tip16 {
        const char Start='\u0011',Section='\u0012',Bright='\u0013',Warning='\u0014',End='\u0015';
        internal static string Strong(string text)=>Bright+text+End;
        internal static string Gold(string text)=>Warning+text+End;
        internal static bool Titled(string tip)=>!string.IsNullOrEmpty(tip) && tip[0]==Start;
        internal static string Card(string title,string body,params string[] pairs){
            var b=new StringBuilder();
            if(!String.IsNullOrWhiteSpace(title))b.Append(Start).Append(title);
            if(!String.IsNullOrWhiteSpace(body)){if(b.Length!=0)b.Append('\n');b.Append(body);}
            for(int i=0;i+1<pairs.Length;i+=2){
                if(String.IsNullOrWhiteSpace(pairs[i+1]))continue;
                if(b.Length!=0)b.Append('\n');
                if(!String.IsNullOrWhiteSpace(pairs[i]))b.Append(Section).Append(pairs[i]).Append('\n');
                b.Append(pairs[i+1]);
            }
            return b.ToString();
        }
    }
}
