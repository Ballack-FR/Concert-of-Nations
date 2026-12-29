using Amplitude.Graphics;
using UnityEngine;
using Scene=Amplitude.Mercury.Presentation.Presentation;

namespace Concert {
    public sealed partial class Plugin {
        bool SiteCameraAvailable(int other)=>
            AirMapMark.CanEnter(atMap,viaDiplomacy,visit.Target,other) &&
            Scene.PresentationCameraController!=null && Scene.PresentationCursorController!=null;

        // Use the same relief and world copy as CenterCameraAt. Never pin an
        // off-screen position to a different tile at the edge of the viewport.
        void ShowSiteMarker(int tile,Rect card,string label){
            var world=Scene.PresentationWorldController;
            if(world==null)return;
            var graphics=RenderContextAccess.GetInstance<CameraGraphicService>(0);
            var camera=graphics==null?null:graphics.Camera;
            if(camera==null || !camera.isActiveAndEnabled)return;
            var point=world.GetWorldPositionInUnityWorld(tile,true,true);
            world.UnifyPositionCyclicity(camera.transform.position,ref point);
            var s=camera.WorldToScreenPoint(point);
            if(!AirMapMark.Locate(s.x,s.y,s.z,camera.nearClipPlane,camera.farClipPlane,
                Screen.height,ToBox(camera.pixelRect),ToBox(card),out var ring))return;
            var r=ToRect(ring);
            var ink=new Color32(18,34,52,244);
            Tile(r,ink,17,null,5);
            Tile(new Rect(r.x+1,r.y+1,32,32),Gold,16,null,2);
            Tile(new Rect(r.x+13,r.y+13,8,8),ink,4);
            Tile(new Rect(r.x+15,r.y+15,4,4),White,2);
            var tag=new Rect(r.center.x-102,r.y-35,204,27);
            if(tag.x<0 || tag.y<0 || tag.xMax>Screen.width || tag.Overlaps(card))return;
            Tile(tag,ink,3);Tile(tag,Brass,3,null,1);
            Legend(new Rect(tag.x+6,tag.y+1,tag.width-12,25),label,plain??regular,White,14,.32f,TextAnchor.MiddleCenter,11);
        }

        void DrawAirOffer(Panel p,AirPick view,Rect box,Event ev){
            if(!SiteControls(box,ev,()=>EndAirPick(p),()=>view.Centered=false))return;
            var site=view.Site;
            if(view.Contrat!=null){
                var c=view.Contrat;
                string titre=c.Escale?EscaleTexte122.Titre:c.Chantier?ProjetTexte29.Titre:Civil39;
                ShowSiteMarker(c.Case,box,titre);
                SiteDetails(box,Place108(p,c.Hote,c.Case),titre,Person(p,c.Visiteur)+"   →   "+Person(p,c.Hote));
                return;
            }
            string city=AirCity(p,site.Host,site.City,site.Center);
            if(string.IsNullOrEmpty(city))city=Place108(p,site.Host,site.Tile);
            ShowSiteMarker(site.Tile,box,L.F("AirSpot16"));
            SiteDetails(box,city,L.F("AirProject16"),AirPayer(p,site.Guest));
        }
        bool SiteControls(Rect box,Event ev,System.Action leave,System.Action recenter){
            // Inspection never dispatches a map click, a selection or an order.
            var back=new Rect(box.xMax-box.width*.27f,box.y+13,box.width*.25f,38);
            var focus=new Rect(back.x,box.y+62,back.width,38);
            if(GUI.Button(back,GUIContent.none,GUIStyle.none)){leave();return false;}
            if(GUI.Button(focus,GUIContent.none,GUIStyle.none)){recenter();return false;}
            if(ev.type!=EventType.Repaint){
                if(ev.type==EventType.MouseDown || ev.type==EventType.MouseUp)ev.Use();
                return false;
            }
            Tile(box,new Color32(23,43,65,247),5);
            Tile(box,Color.white,5,shade);
            Tile(box,Brass,5,null,1);
            void Control(Rect area,string caption){
                bool hover=area.Contains(ev.mousePosition);
                Tile(area,Color.white,4,hover?copper:blue);
                Tile(area,hover?White:Brass,4,null,1);
                Caps(area,caption,White,10.6f);
            }
            MapDirections96(box);
            Control(back,L.T("Retour"));
            Control(focus,L.F("AirFocus16"));
            return true;
        }
        void SiteDetails(Rect box,string title,string subtitle,string terms){
            float x=box.x+18,w=box.width*.73f-30;
            Legend(new Rect(x,box.y+7,w,32),title,roman??medium,White,19,.4f,TextAnchor.MiddleLeft,12);
            Legend(new Rect(x,box.y+40,w,30),subtitle,plain??regular,Gold,16,.32f,TextAnchor.MiddleLeft,12);
            Legend(new Rect(x,box.y+72,w,29),terms,plain??regular,White,14,.3f,TextAnchor.MiddleLeft,11);
        }
    }
}
