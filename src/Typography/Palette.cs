using System;
namespace Concert {
    static partial class Tip16 {
        internal static string Nom37(string texte,bool premier){
            int debut=texte.IndexOf(premier?FirstMarker:SecondMarker);
            if(debut<0)return null;
            int fin=texte.IndexOf(End,debut+1);
            return fin<=debut+1?null:texte.Substring(debut+1,fin-debut-1);
        }
        // Éclaircir seulement les couleurs qui se perdraient sur le fond brun.
        static double Linear37(double canal)=>canal<=.04045?canal/12.92:Math.Pow((canal+.055)/1.055,2.4);
        internal static double Lumiere37(DiplomacyTheme.Tint c)=>
            .2126*Linear37(c.R/255d)+.7152*Linear37(c.G/255d)+.0722*Linear37(c.B/255d);
        internal static DiplomacyTheme.Tint Contraste37(byte r,byte g,byte b){
            double seuil=(Lumiere37(DiplomacyTheme.HintPanel)+.05)*4.6-.05;
            for(int i=0;i<20;i++){
                byte Melange(byte c)=>(byte)(c+(255-c)*i/20);
                var encre=new DiplomacyTheme.Tint(Melange(r),Melange(g),Melange(b));
                if(Lumiere37(encre)>=seuil)return encre;
            }
            return DiplomacyTheme.HintStrong;
        }
    }
}
