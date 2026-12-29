using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        static string Mark(int id)=>EmpireLabels.Mark(id);

        // Allocate space from the same font used for painting. Use compact symbols
        // only when there are several real ones and every non-player word still fits.
        float People(float x,float y,float width,float height,string line,Color color,int size=14,bool bold=false){
            if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(line))return x+width;
            var runs=EmpireLabels.Read(line,NameOf);
            var portraits=new Emblem[runs.Length];
            var advances=new float[runs.Length];
            bool title=bold && size>=18;
            GameFace face=title?roman??medium??regular:bold?plain??medium??regular:regular;
            GameFace RunFace(EmpireLabels.Run r){
                if(r.Id<0 && r.Text.IndexOf('→')>=0 && r.Text.Trim()=="→" && roman!=null && roman.Coverage("→")==1)return roman;
                return face;
            }
            float em=title?size:size*.92f,tracking=title?.42f:bold?.4f:.44f;
            float diameter=Mathf.Min(height-2,title?35:height>=45?32:28);
            const float gutter=7;
            float full=0,compact=0;
            int count=0,first=-1;
            for(int i=0;i<runs.Length;i++){
                var run=runs[i];
                float advance=advances[i]=Mathf.Ceil(RunWidth(RunFace(run),run.Text,em,tracking))+3;
                if(run.Id>=0)portraits[i]=ResolveEmblem(drawing,run.Id);
                full+=advance;
                if(portraits[i].Valid){
                    full+=diameter+gutter;compact+=diameter;
                    if(first<0)first=i;
                    count++;
                }else compact+=advance;
            }
            var mode=EmpireLabels.Fit(width,full,compact,count);
            if(mode==LabelMode.Wrapped || count==0 || line.Contains("\n")){
                string original=String.Concat(runs.Select(r=>r.Text));
                if(count==1 && ShowMedal(portraits[first],new Rect(x,y+(height-diameter)/2,diameter,diameter))){
                    x+=diameter+gutter;width-=diameter+gutter;
                }
                Text(x,y,width,height,original,color,size,bold);
                if(runs.Length==1 && runs[0].Id>=0)PlayerHover(new Rect(x,y,width,height),runs[0].Id);
                return x+width;
            }
            for(int i=0;i<runs.Length;i++){
                var run=runs[i];
                if(portraits[i].Valid){
                    var rect=new Rect(x,y+(height-diameter)/2,diameter,diameter);
                    bool painted=ShowMedal(portraits[i],rect);
                    if(mode==LabelMode.Symbols){
                        if(!painted){
                            // Text remains available even if a texture is temporarily offline.
                            Legend(rect,(run.Id+1).ToString(),plain??regular,White,13,.4f);
                            Help(rect,run.Text);
                        }
                        x+=diameter;continue;
                    }
                    x+=diameter+gutter;
                }
                var text=run.Text.Trim();
                if(text.Length>0){
                    GameFace chosen=RunFace(run);
                    float offset=0;
                    if(char.IsWhiteSpace(run.Text[0]))
                        offset=RunWidth(chosen,run.Text.Substring(0,run.Text.Length-run.Text.TrimStart().Length),em,tracking);
                    var cell=new Rect(x+offset,y,advances[i]-offset,height);
                    Legend(cell,text,chosen,color,em,tracking,TextAnchor.MiddleLeft);
                    if(run.Id>=0)PlayerHover(cell,run.Id);
                }
                x+=advances[i];
            }
            return x;
        }
    }
}
