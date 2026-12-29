using System.Threading;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        void Medallion(float cx,float cy,float radius){
            // Fine circular graduations frame a diplomatic seal.
            if(Event.current.type!=EventType.Repaint)return;
            var disc=new Rect(cx-radius,cy-radius,radius*2,radius*2);
            Tile(disc,new Color32(29,48,75,212),radius,blue);
            Tile(disc,Brass,radius,null,1.3f);
            for(int i=0;i<60;i++){
                float angle=i*6*Mathf.Deg2Rad;
                float r=radius-6f;
                float size=i%5==0?3.5f:1.55f;
                float x=cx+Mathf.Sin(angle)*r,y=cy-Mathf.Cos(angle)*r;
                Tile(new Rect(x-size/2,y-size/2,size,size),Brass,size/2);
            }
            Tile(new Rect(cx-radius+12,cy-radius+12,2*radius-24,2*radius-24),Brass,radius-12,null,.85f);
            Tile(new Rect(cx-radius+16,cy-radius+16,2*radius-32,2*radius-32),new Color32(208,170,113,80),radius-16,null,1.4f);
            Icon(1,new Rect(cx-radius*.6f,cy-radius*.6f,radius*1.2f,radius*1.2f),Gold);
        }
        void Welcome(Panel p){
            Background(810,424,true);
            Tile(new Rect(0,0,810,424),new Color32(26,41,66,82),DiplomacyTheme.FrameRadius);
            Tile(new Rect(6,1,798,298),Color.white,0,bar);
            Medallion(156,142,87);
            Caps(new Rect(21,244,268,22),L.F("Turn",p.Turn),White,10.6f);
            Legend(new Rect(284,38,478,49),L.T("Concert des nations"),capitals??roman??regular,Gold,30,1,TextAnchor.MiddleCenter,21);
            Tile(new Rect(345,103,143,1),Color.white,0,thread);
            Icon(6,new Rect(511,93,22,22),White);
            Tile(new Rect(555,103,143,1),Color.white,0,thread);
            var modules=Rules109.Active;
            Legend(new Rect(299,112,455,96),
                (modules&Salon110.Public)==0?L.F("LbInactive"):Choix125.Proposed+"\n"+LobbySummary109(modules),
                book??regular,White,16,.36f,TextAnchor.MiddleLeft,13,1.15f);
            Legend(new Rect(299,208,455,78),(modules&Modules109.Congress)!=0?L.F("RulingIntro15"):Choix125.Scope,
                plain??regular,Gold,14,.32f,TextAnchor.MiddleLeft,12,1.15f);
            if(!NativeDraw)Plate(new Rect(0,293,810,131),new Color32(44,49,68,211),0,0,5,5);
            Text(62,301,686,52,L.T("Les paiements modifieront les trésoreries. Vos prochaines sauvegardes incluront les accords. Conservez une copie de la partie d’origine."),Silk,14,false,TextAnchor.MiddleCenter);
            if(Button(154,362,193,35,L.T("Plus tard")))open=false;
            if((modules&Salon110.Public)==0)
                Text(373,354,405,52,Choix125.Incompatible,Gold,13,false,TextAnchor.MiddleCenter);
            else if(Button(373,362,284,35,L.T("Activer pour cette partie"),true)){
                Interlocked.Exchange(ref activation,p.Generation);tab=4;message="";
            }
            if(DiplomacyTheme.ShowClose(viaDiplomacy) && Button(765,8,35,32,"×"))open=false;
            GUI.DragWindow(new Rect(0,0,750,76));
        }
    }
}
