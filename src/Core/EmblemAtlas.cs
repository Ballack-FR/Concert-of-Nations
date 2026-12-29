using Box=Concert.Access.Box;
namespace Concert {
    static class EmblemAtlas99 {
        // UITexture.Coordinates already includes SubCoordinates. Amplitude
        // measures from the top, Unity's IMGUI sampler from the bottom.
        internal static Box UnityUv(Box part,int width,int height,float iconWidth,float iconHeight){
            if(!new Box(0,0,1,1).Contains(part) || width<=0 || height<=0 ||
               !(iconWidth>0 && iconHeight>0))return default;
            // Allow rounding to a texel, never an entire sheet for one symbol.
            if(part.W*width>iconWidth+1 || part.H*height>iconHeight+1)return default;
            return new Box(part.X,1-part.Bottom,part.W,part.H);
        }
    }
}
