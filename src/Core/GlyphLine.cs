using System;
namespace Concert {
    internal readonly struct GlyphLine99 {
        readonly float baseline,scale,pixel;
        internal GlyphLine99(float localY,float screenY,float zoom,float atlasScale){
            pixel=1f/zoom;
            baseline=localY+((float)Math.Round(screenY)-screenY)*pixel;
            scale=atlasScale*zoom;
        }
        internal void Place(float bearing,float height,out float y,out float h){
            // Le débord optique d'une courbe peut prendre une rangée de l'atlas.
            // À taille réduite, ne pas en faire un pixel de décalage sur l’écran.
            float descent=height-bearing;
            float bottom=scale<1 && Math.Abs(descent)<=1?0:(float)Math.Round(descent*scale);
            float top=(float)Math.Round(-bearing*scale);
            y=baseline+top*pixel;
            h=Math.Max(1,bottom-top)*pixel;
        }
    }
}
