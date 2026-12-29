using System;
namespace Concert {
    static class Disposition133 {
        // Les Lois utilisent 24 pixels et des centres à 29 pixels.
        // Dans le panneau du Congrès, 14 unités du bureau valent 18 pixels à 100 %.
        internal const float Diametre=24f*14/18, Pas=29f*14/18;
        internal static void Place(int n,int index,out float left,out float top,out float size){
            if(n<=0 || index<0 || index>=n)throw new ArgumentOutOfRangeException();
            const int colonnes=8;
            int rang=index/colonnes, lignes=1+(n-1)/colonnes;
            int nb=Math.Min(colonnes,n-rang*colonnes);
            float facteur=Math.Min(1f,76f/((lignes-1)*Pas+Diametre));
            size=Diametre*facteur;
            left=97+(index%colonnes-(nb-1)*.5f)*Pas*facteur-size*.5f;
            top=339+(rang-(lignes-1)*.5f)*Pas*facteur-size*.5f;
        }
        // Uniquement les pixels du masque local, sans modifier l’atlas d’origine.
        internal static byte Contour133(int a,int voisins){
            int net=a+(4*a-voisins)/6;
            return (byte)Math.Max(0,Math.Min(255,(net-56)*255/145));
        }
    }
}
