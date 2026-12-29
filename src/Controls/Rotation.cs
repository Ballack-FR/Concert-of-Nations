using System;
using System.Collections.Generic;
using Amplitude.UI;
using System.Reflection;
using Amplitude.Mercury.UI;
using HarmonyLib;

namespace Concert {
    public sealed partial class Plugin {
        static readonly FieldInfo mouvement43=AccessTools.Field(typeof(MandatoryBanner),"dirtyPeripheralsPosition");

        // GlobalRect applique la matrice au coin, puis fournit la largeur et la
        // hauteur locales. Contains a déjà testé la forme exacte aux deux points.
        // L’enveloppe sert à comparer la géométrie entre appui et relâchement.
        static Access.Box Empreinte43(UITransform cible){
            var r=cible.GlobalRect;
            var t=cible.LocalToGlobalMatrix;
            float xx=t.m00*r.width,xy=t.m01*r.height,yx=t.m10*r.width,yy=t.m11*r.height;
            return new Access.Box(r.x+Math.Min(xx,0)+Math.Min(xy,0),r.y+Math.Min(yx,0)+Math.Min(yy,0),
                Math.Abs(xx)+Math.Abs(xy),Math.Abs(yx)+Math.Abs(yy));
        }

        bool EnRotation43(MandatoryBanner_Item item){
            return item!=null && obligations101!=null && mouvement43?.GetValue(obligations101) is bool tourne && tourne &&
                PartOf<List<MandatoryBanner_Item>>(obligations101,"currentPeripheralItems")?.Contains(item)==true;
        }
    }

    // Le satellite suit une ellipse. Les coordonnées restent dans le repère du
    // jeu. L'identité de la commande et la forme native sont vérifiées par TurnHit.
    readonly struct Rotation43 {
        readonly bool anime;
        readonly float x,y;
        internal Rotation43(bool mobile,float x,float y){anime=mobile;this.x=x;this.y=y;}
        bool Contenue(Access.Box zone)=>x>=zone.X && x<zone.Right && y>=zone.Y && y<zone.Bottom;
        internal bool Continue(Rotation43 fin,Access.Box a,Access.Box b)=>
            (anime || fin.anime) && a.W==b.W && a.H==b.H && Contenue(b) && fin.Contenue(a);
    }
}
