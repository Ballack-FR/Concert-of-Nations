namespace Concert {
    // Même disposition pour les offres et le choix d'une ville, y compris sans texture.
    readonly struct AirBoard108 {
        internal readonly int Visible;
        internal AirBoard108(int count){Visible=System.Math.Min(count,4);}
        internal int BannerHeight=>Visible<4?128:108;
        internal int Top=>180+BannerHeight;
        internal int Height=>Visible*55;
        internal int Row(int i)=>Top+3+i*55;
    }
}
