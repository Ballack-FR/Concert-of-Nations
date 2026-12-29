using System;
using System.Collections.Generic;
using System.Text;
using Box=Concert.Access.Box;
namespace Concert {
    static partial class Tip16 {
        internal enum Ink { Body,Title,Section,Strong,Gold,First,Second }
        internal sealed class Run {
            internal string Text;
            internal Ink Style;
            internal float X,Width;
        }
        internal sealed class Row {
            internal float Y,Height;
            internal Ink Style;
            internal readonly List<Run> Runs=new List<Run>();
        }
        internal sealed class Sheet {
            internal readonly List<Row> Rows=new List<Row>();
            internal float Width,Height;

            internal bool Coupee139;
            internal bool Longue139=>Height>=146;
            // Toutes les coordonnées sont dans le même repère que le dessin, échelle déjà appliquée.
            internal static Box Marge139(float largeur,float hauteur,float bureau){
                // Conserver les jauges en haut à gauche et le bas du HUD. Aucune sortie côté Tour.
                float haut=hauteur*.34f,bas=hauteur-24;
                float place=(float)Math.Floor(Math.Min(bureau-23,largeur*.34f));
                return place>=232?new Box(15,haut,place,bas-haut):default;
            }
            internal Box Exterieur139(Box marge){
                if(!Longue139 || Coupee139 || !marge.Valid || Width>marge.W || Height>marge.H)return default;
                return new Box(marge.X,marge.Bottom-Height,Width,Height);
            }
            // Repli du bureau, de l'audience et de la tribune. Préserver la rangée
            // d'actions quand la fiche tient au-dessus. Les essais ne suivent pas la souris.
            internal Box Bord139(Box zone,Box cible,float mx,float my){
                if(!zone.Valid || Width>zone.W || Height>zone.H)return default;
                var point=new Box(mx-5,my-5,10,10);
                const float ecart=6;
                float bas=zone.Bottom-Height;
                Box Essai(float x,float y){
                    var b=new Box(x,Math.Max(zone.Y,Math.Min(y,bas)),Width,Height);
                    return b.Conflicts(cible) || b.Intersects(point)?default:b;
                }
                float action=bas-84;
                var gauche=Essai(zone.X,action);
                if(gauche.Valid)return gauche;
                gauche=Essai(zone.X,cible.Y-ecart-Height);
                if(gauche.Valid)return gauche;
                float droite=zone.Right-Width;
                var autre=Essai(droite,action);
                if(autre.Valid)return autre;
                gauche=Essai(zone.X,cible.Bottom+ecart);
                if(gauche.Valid)return gauche;
                autre=Essai(droite,bas);
                if(autre.Valid)return autre;
                // Une ligne pleine largeur peut occuper à elle seule tout l'espace libre.
                // Laisser alors le pointeur et la partie qu'il désigne visibles.
                float haut=Math.Max(zone.Y,action);
                var secours=new Box(zone.X,haut,Width,Height);
                if(!secours.Intersects(point))return secours;
                // Un bandeau pleine largeur porte son chevron à l'extrémité droite.
                // Laisser les deux emplacements de commande libres si possible.
                if(cible.W>=zone.W*.9f && droite-72>=zone.X){
                    secours=new Box(droite-72,haut,Width,Height);
                    if(!secours.Intersects(point))return secours;
                }
                secours=new Box(droite,haut,Width,Height);
                return secours.Intersects(point)?default:secours;
            }

            internal Box Place(Box source,float mx,float my){
                const float left=16,right=888,top=3,bottom=522,gap=6;
                float x=Math.Max(left,Math.Min(right-Width,source.X+(source.W-Width)*.5f));
                float y=Math.Max(top,source.Bottom+gap);
                if(y+Height>bottom){
                    y=Math.Min(bottom-Height,source.Y-gap-Height);
                    if(y<top){
                        y=Math.Max(top,Math.Min(bottom-Height,my-Height*.5f));
                        x=mx<(left+right)*.5f?Math.Max(left,mx+gap):Math.Min(right-Width,mx-Width-gap);
                    }
                }
                return new Box(x,y,Width,Height);
            }
        }
        internal static float Size(Ink kind)=>kind==Ink.Title?15:kind==Ink.Section?9.6f:12.4f;
        internal static float Spacing(Ink kind)=>kind==Ink.Title?1.15f:kind==Ink.Section?1f:.33f;
        static Ink Role(string part,bool first){
            if(part[0]==Section)return Ink.Section;
            if(part[0]==Start)return Ink.Title;
            return first && part.Length<=32 && part[0]>=32 && part.IndexOf("   ",StringComparison.Ordinal)<0 &&
                ".。?!！？…:：;；".IndexOf(part[part.Length-1])<0?Ink.Title:Ink.Body;
        }
    }
}
