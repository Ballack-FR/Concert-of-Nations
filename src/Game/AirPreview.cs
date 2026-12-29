using System;
using Amplitude.Graphics;
using Amplitude.Mercury;
using Amplitude.Mercury.Interop;
using UnityEngine;
using Scene=Amplitude.Mercury.Presentation.Presentation;

namespace Concert {
    public sealed partial class Plugin {
        readonly int[] ring96=new int[6];
        readonly Vector3[] around96=new Vector3[6];
        readonly float[] angles96=new float[6],hexX96=new float[6],hexY96=new float[6];
        bool previewProblem96;
        static readonly Color32 clear96=new Color32(143,226,145,255),blocked96=new Color32(255,111,99,255);

        // Project the six corners at the visible tile's elevation. Neighbour
        // centres are purely planar, never inspected for fog, ownership or relief.
        bool TintHex96(int tile,int count,Color32 ink){
            var world=Scene.PresentationWorldController;
            if(world==null)return false;
            var graphics=RenderContextAccess.GetInstance<CameraGraphicService>(0);
            var camera=graphics==null?null:graphics.Camera;
            if(camera==null || !camera.isActiveAndEnabled)return false;
            var center=world.GetWorldPositionInUnityWorld(tile,true,true);
            world.UnifyPositionCyclicity(camera.transform.position,ref center);
            WorldPosition.FillNeighboursFromTileIndex(tile,ring96);
            for(int i=0;i<6;i++){
                int next=ring96[i];
                if(next<0 || next>=count || next==tile)return false;
                var pt=world.GetWorldPositionInUnityWorld(next,false,false);
                world.UnifyPositionCyclicity(center,ref pt);
                pt.y=center.y;
                float angle=Mathf.Atan2(pt.z-center.z,pt.x-center.x);
                int k=i;
                while(k>0 && angles96[k-1]>angle){
                    angles96[k]=angles96[k-1];around96[k]=around96[k-1];k--;
                }
                around96[k]=pt;angles96[k]=angle;
            }
            float top=Screen.height,bottom=0;
            for(int i=0;i<6;i++){
                var vertex=(center+around96[i]+around96[(i+1)%6])/3f;
                var screen=camera.WorldToScreenPoint(vertex);
                if(!(screen.z>camera.nearClipPlane && screen.z<camera.farClipPlane &&
                    screen.x>=-Screen.width && screen.x<=2*Screen.width &&
                    screen.y>=-Screen.height && screen.y<=2*Screen.height))return false;
                hexX96[i]=screen.x;hexY96[i]=Screen.height-screen.y;
                top=Mathf.Min(top,hexY96[i]);bottom=Mathf.Max(bottom,hexY96[i]);
            }
            if(bottom-top<6 || bottom-top>Screen.height*.75f)return false;
            float step=Mathf.Max(1,Mathf.Ceil((bottom-top)/64));
            var fill=ink;fill.a=68;
            for(float y=top;y<bottom;y+=step){
                if(FreeHelp96.Span(hexX96,hexY96,y+step*.5f,out float l,out float r))
                    Tile(new Rect(l,y,r-l,step),fill,0);
            }
            var matrix=GUI.matrix;
            try{
                for(int i=0,j=5;i<6;j=i++){
                    var start=new Vector2(hexX96[j],hexY96[j]);
                    var delta=new Vector2(hexX96[i],hexY96[i])-start;
                    GUI.matrix=matrix;
                    GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,start);
                    Tile(new Rect(start.x-1,start.y-2,delta.magnitude+2,4),new Color32(18,30,40,150),0);
                    Tile(new Rect(start.x-1,start.y-1,delta.magnitude+2,2),ink,0);
                }
            }finally{GUI.matrix=matrix;}
            return true;
        }

        void DrawAirPreview96(Panel p,AirPick pick,int tile,AirPlot candidate,Rect card,Vector2 point){
            if(tile<0 || pick.Inspecting || pick.CancelRequested || !ReferenceEquals(panel,p))return;
            try{
                var data=Snapshots.GameSnapshot?.PresentationData;
                var sight=Scene.PresentationVisibilityController;
                if(data==null || sight==null || permit==null || !permit.Shows(p) || data.GameID!=permit.Id ||
                    data.CurrentTurn!=p.Turn || data.LocalEmpireInfo.EmpireIndex!=p.Who)return;
                var tiles=data.LocalEmpireInfo.TileInfo.Data;
                if(tiles==null || tile>=tiles.Length)return;
                var city=pick.Site;
                bool visible=sight.IsTileVisible(tile);
                bool same=visible && AirSettlement(p,city.Host,city.City,city.Center,tile,out _);
                var verdict=AirPreview96.Read(p,city,tile,visible,same,candidate,a=>AirShown(p,a),airShare);
                var color=!verdict.Known?new Color32(232,233,229,255):verdict.Valid?clear96:blocked96;
                string cityName=verdict.Key=="AirCity96"?AirCity(p,city.Host,city.City,city.Center):"";
                string reason=verdict.Reason(cityName);
                string msg=!verdict.Known?Tip16.Card(L.F("AirPick16"),reason):
                    verdict.Valid?Tip16.Card(L.F("AirValid96"),verdict.Key=="AirFunds96"?Tip16.Gold(reason):reason,
                        L.F("TooltipCost16"),AirSplitLine(candidate.Cost,airShare)+"\n"+AirCostsHint(candidate.Cost,candidate.Supply)):
                        Tip16.Card(L.F("AirInvalid16"),reason);
                // The hint still works at the map edge and at distant zoom.
                bool painted=false;
                if(verdict.Known)try{painted=TintHex96(tile,tiles.Length,color);}
                catch(Exception e){
                    if(!previewProblem96)Logger.LogWarning("Contour de terrain • "+e.GetBaseException().GetType().Name);
                    previewProblem96=true;
                }
                if(verdict.Known && !painted){
                    Tile(new Rect(point.x-7,point.y-7,14,14),color,7,null,2);
                }
                ShowOutside96(msg,card,point,color);
            }catch(Exception e){
                if(!previewProblem96)Logger.LogWarning("Aperçu de terrain • "+e.GetBaseException().GetType().Name);
                previewProblem96=true;
            }
        }
        void MapDirections96(Rect card){
            var r=new Rect(card.x,card.yMax+2,card.width,27);
            Tile(r,new Color32(22,39,61,225),3);
            Legend(new Rect(r.x+8,r.y,r.width-16,27),L.F("MapMove96"),plain??regular,Silk,14,.32f,TextAnchor.MiddleCenter,11);
        }
    }
}
