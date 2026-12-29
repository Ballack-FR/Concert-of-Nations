namespace Concert {
    // IMGUI multiplies a texture by its tint. A black texel therefore needs
    // an independent coverage mask before it can receive the gold ink.
    static class Emblem100 {
        internal static byte Coverage(byte alpha)=>
            alpha<=48?(byte)0:(byte)(((alpha-48)*255+103)/207);
        internal static byte Light(byte r,byte g,byte b,bool glyph)=>
            glyph?(byte)255:(byte)(168+(r+2*g+b)*87/1020);
    }
}
