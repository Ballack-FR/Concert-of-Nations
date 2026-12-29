using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        void RuleVerticale134(int x,int y,int h){
            Tile(new Rect(x,y,1,h),new Color32(193,208,217,69),0);
        }
        // Le pavillon et le quai restent à distance des flèches du sélecteur.
        void FriseMarchande134(int scene,int hauteur,int debut,bool commandes){
            if(Event.current.type!=EventType.Repaint)return;
            Fond35(new Rect(20,175,864,hauteur));
            var cadre=new Rect(debut,175,(commandes?660:884)-debut,hauteur);
            if(DrawContractArt105(scene,cadre,true))
                Tile(cadre,Color.white,0,Fondu134(0f,.26f,commandes?.14f:0f));
        }
    }
}
