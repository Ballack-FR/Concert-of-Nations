using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        // Seule la moitié gauche porte le titre. L'éventuel chevron garde sa propre zone.
        void BandeRegistre134(int scene,int y,int hauteur,string titre,int x=44){
            if(Event.current.type!=EventType.Repaint)return;
            PaintedStrip107(scene,new Rect(20,y,864,hauteur));
            SiteLine115(new Rect(x,y,440-x,hauteur),titre,roman??medium??regular,White,20,14);
            Rule(y+hauteur-1,20,864);
        }
    }
}
