using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // Une seule cible pour le chevron et le libellé. Ne jamais traiter le geste deux fois.
        bool RetourLibelle40(int x,int y,int largeur,string destination,bool detail,string navigation=null){
            string texte=L.T("Retour")+(detail?"    ·    "+destination:"");
            var face=plain??regular;
            var zone=new Rect(x,y,largeur,34);
            string cle=texte+" · "+destination;
            bool clic=Tap(zone,cle,false,navigation);
            bool survol=zone.Contains(Event.current.mousePosition);
            if(Event.current.type==EventType.Repaint){
                var icone=new Rect(x+5,y+5,24,24);
                if(!ShowButton(icone,"",false,survol,true,survol && PressedHere(zone,cle))){
                    Tile(icone,Color.white,DiplomacyTheme.ButtonRadius,survol?copper:blue);
                    Tile(icone,survol?White:Brass,DiplomacyTheme.ButtonRadius,null,.86f);
                }
                Legend(icone,"‹",regular,White,20,0);
                SingleLine(new Rect(x+42,y,largeur-42,34),texte,face,survol?Gold:White,14);
            }
            if(survol)Help(zone,L.T("Retour")+"\n"+destination);
            return clic;
        }
        bool Back108(string destination){
            var area=FinanceTabs.Back108;
            return BackAt108((int)area.X,(int)area.Y,destination);
        }
        // Use the very same glyph, hit area and hover as the working pagination control.
        bool BackAt108(int x,int y,string destination){
            var hit=new Rect(x,y,34,34);
            bool tapped=Button(x,y,34,34,"‹");
            if(hit.Contains(Event.current.mousePosition))Help(hit,L.T("Retour")+"\n"+destination);
            return tapped;
        }
    }
}
