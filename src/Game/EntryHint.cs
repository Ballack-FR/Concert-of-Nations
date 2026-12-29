using System;
using Amplitude.UI;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        readonly LabelHover entryHover96=new LabelHover();
        Tip16.Sheet outsideSheet96;
        string outsideCaption96;
        bool outsideProblem96;

        // Native navigation and the terrain cursor draw without the Concert
        // window. Reuse its type hierarchy and palette, never its hit targets.
        void ShowOutside96(string text,Rect card,Vector2 point,Color? stripe=null,float opacity=1,bool agenda=false){
            if(String.IsNullOrEmpty(text))return;
            Skin();Ramps();
            if(outsideSheet96==null || outsideCaption96!=text){
                outsideSheet96=Tip16.Arrange(text,TipMeasure);
                outsideCaption96=text;
            }
            var sheet=outsideSheet96;
            // Les cibles natives, la souris et les marges restent en pixels.
            var view=new Access.Box(0,0,Screen.width,Screen.height);
            Access.Box Place(float z)=>FreeHelp96.Place(view,ToBox(card),point.x,point.y,sheet.Width*z,sheet.Height*z);
            if(sheet.Rows.Count==0)return;
            float zoom=agenda?DiplomacyTheme.Limit(Screen.width,Screen.height,Width,Height,0,default):1;
            if(zoom>1){
                var b=Place(zoom);
                if(b.Valid){
                    var old=GUI.matrix;
                    try{
                        GUI.matrix=Matrix4x4.Scale(new Vector3(zoom,zoom,1));
                        DrawHintSheet96(sheet,new Access.Box(b.X/zoom,b.Y/zoom,sheet.Width,sheet.Height),opacity);
                    }finally{GUI.matrix=old;}
                    return;
                }
            }
            // Conserver la taille initiale sur la carte, en ambassade et faute de place.
            var bounds=Place(1);
            if(!bounds.Valid)return;
            DrawHintSheet96(sheet,bounds,opacity);
            if(stripe.HasValue)Tile(new Rect(bounds.X+1,bounds.Y+4,3,bounds.H-8),stripe.Value,1);
        }

        void PaintEntryHint96(){
            int prior=GUI.depth;
            try{
                var view=UIHierarchyManager.Instance?.MainFullscreenView;
                if(view==null || !view.ReceiveInputEvents || !Application.isFocused)return;
                var screen=view.StandardizedRect;
                if(screen.width<=0 || screen.height<=0)return;
                var mouse=Event.current.mousePosition;
                void Check(NativePress button,int index){
                    if(button==null || !button.CanClick)return;
                    var r=button.Area.GlobalRect;
                    float sx=Screen.width/screen.width,sy=Screen.height/screen.height;
                    var area=new Rect((r.x-screen.x)*sx,(r.y-screen.y)*sy,r.width*sx,r.height*sy);
                    if(!area.Contains(mouse))return;
                    string hint;
                    if(index<0){
                        var p=panel;
                        int other=p==null || p.Revision<0?-1:PairNow(p);
                        var link=other<0?null:Array.Find(p.Links,l=>l.Empire==other);
                        hint=EntryHelp115.Embassy(link?.Relation??-1);
                    }else hint=TabHelp96.Agenda(index);
                    GUI.depth=-203;
                    float opacity=entryHover96.Alpha(hint,area.x,area.y,Time.frameCount,clock.ElapsedMilliseconds);
                    if(opacity>0)ShowOutside96(hint,area,mouse,null,opacity,index>=0);
                }
                if(agendaVisible){
                    for(int i=0;i<onAgenda.Length;i++)Check(onAgenda[i],i);
                }else if(showEntry && ReferenceEquals(displayed,onEmbassy))Check(onEmbassy,-1);
            }catch(Exception e){
                if(!outsideProblem96)Logger.LogWarning("Aide des onglets • "+e.GetBaseException().GetType().Name);
                outsideProblem96=true;
            }finally{GUI.depth=prior;}
        }
    }
}
