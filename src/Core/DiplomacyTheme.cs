using System;
using Box=Concert.Access.Box;
namespace Concert {
    static class DiplomacyTheme {
        internal readonly struct Tint {
            internal readonly byte R,G,B;
            internal Tint(byte r,byte g,byte b){R=r;G=g;B=b;}
        }
        // Test de fusion, 1920 × 1080. Warm opaque card, darker title and section bands.
        internal static readonly Tint HintPanel=new Tint(55,50,47),HintText=new Tint(203,198,193),
            HintTitle=new Tint(48,48,48),HintBand=new Tint(77,72,69),HintHead=new Tint(245,235,225),
            HintSub=new Tint(214,205,196),HintStrong=new Tint(255,253,248),HintGold=new Tint(255,208,19),
            Gold=new Tint(247,217,155),Teal=new Tint(167,229,245),Rust=new Tint(255,202,183),
            White=new Tint(243,241,232),CopperTop=new Tint(139,96,60),CopperBottom=new Tint(112,70,44);

        // Side panels are sampled from the live game. The reference margins also protect
        // both portraits during a skin reload when one of the transforms is not ready.
        internal static Box Between(int width,int height,Box local,Box other,Box header){
            if(width<=0 || height<=0)return default;
            float reference=Math.Min(width/1920f,height/1080f),gap=Math.Max(4f,6f*reference);
            float l=354f*reference+gap,r=width-l;
            // The animated portrait render texture includes transparent padding on both
            // sides of the desk. Use the actual diplomatic sheet as our bounds and
            // keep local card margins. A nested title group is too narrow to be a sheet.
            float y=0;
            bool sheet=header.Valid && header.W>=width*.50f && header.X<width*.37f && header.Right>width*.63f;
            if(sheet){
                l=Math.Max(l,header.X);r=Math.Min(r,header.Right);
                if(header.Y>=0 && header.Y<height*.09f)y=header.Y;
            }
            if(local.Valid && local.X<width*.20f && local.Right<=width*.25f)l=Math.Max(l,local.Right+gap);
            if(other.Valid && other.Right>width*.80f && other.X>=width*.75f)r=Math.Min(r,other.X-gap);
            return new Box(l,y,r-l,height-y);
        }
        internal static float Limit(int width,int height,int pageWidth,int pageHeight,float top,Box lane){
            float target=Math.Max(1.2f,Math.Min(1.9f,Math.Min(width/1477f,height/830f)));
            float available=lane.Valid?Math.Min(width-32f,lane.W):width-32f;
            return Math.Min(target,Math.Min(available/pageWidth,(height-32f-top)/pageHeight));
        }
        // The embassy keeps its own top-right control. Concert always has a return button.
        internal static bool ShowClose(bool diplomacy){return !diplomacy;}
        internal const int FrameRadius=5,ButtonRadius=2;
        internal const byte HeadOpacity=227,FootOpacity=102;
    }
}
