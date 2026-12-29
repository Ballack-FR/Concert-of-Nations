using System;
namespace Concert {
    // Limit vertical crop at extreme aspect ratios. The remaining width carries
    // the same navy wash as the artwork, without stretching figures or aircraft.
    static class Panorama108 {
        // Unity UVs start at the foot of the strip. Follow the runway as the crop tightens.
        internal static float Runway119(float height)=>.49f*(1f-height);
        internal static float Span(int image,float width,float height,float badge){
            float maxRatio=image==3?8.5f:image==5?5.6f:11.8f;
            return Math.Max(0,Math.Min(width-Math.Max(badge,0),height*maxRatio));
        }
    }
}
