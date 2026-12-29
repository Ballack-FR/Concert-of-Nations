using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
namespace Concert {
    enum LabelMode { Names, Symbols, Wrapped }
    sealed class LabelHover {
        string previous;
        float lastX,lastY;
        int lastFrame;
        long began;
        internal float Alpha(string caption,float x,float y,int frame,long now,bool live=false){
            if(live){previous=null;return String.IsNullOrEmpty(caption)?0:1;}
            if(String.IsNullOrEmpty(caption)){previous=null;return 0;}
            if(previous!=caption || x!=lastX || y!=lastY || frame-lastFrame>1)began=now;
            previous=caption;lastX=x;lastY=y;lastFrame=frame;
            return Math.Min(1,Math.Max(0,(now-began-200)/80f));
        }
    }
    static class EmpireLabels {
        // Check the two independent contact lists before asking for a name, colour or symbol.
        internal static bool Visible(Panel p,int seat,int id,int count,Func<int,bool> met){
            return p!=null && p.Revision>=0 && p.Who==seat && seat>=0 && seat<count &&
                id>=0 && id<count && id<p.Institution &&
                (id==seat || (p.Links.Any(x=>x.Empire==id) && met(id)));
        }

        // An archived receipt permits a numbered entry. The current seat must
        // still know the former partner before we resolve a native persona.
        internal static string History103(Panel p,int seat,int id,int count,Func<int,bool> met,Func<int,string> name){
            if(p!=null && p.Who==seat && seat>=0 && seat<count && id<count && p.Archived103(id) && met(id)){
                string text=Dispatches.CleanName(name(id));
                if(text.Length>0)return text;
            }
            return L.F("EmpireNo",id+1);
        }

        internal static string Player(bool human,string user,string persona){
            if(human){
                var display=Dispatches.CleanName(user);
                if(display.Length>0)return display;
            }
            return persona;
        }

        // Local coordinates in the content group. Keep the tooltip in the body,
        // under its own label or medal, never over the pointer or the close bar.
        internal static Access.Box HoverArea(Access.Box source,float pointerX,float content,int lines=0){
            const float gap=5,left=23,right=881,bottom=516;
            float w=Math.Min(350,Math.Max(76,content+21));
            int count=lines>0?lines:(int)Math.Ceiling(content/322);
            float h=count<=1?27:12+17*Math.Min(10,count);
            float x=source.X+(source.W-w)*.5f;
            // Keep the label steady except when hovering near either end of a wide cell.
            x=Math.Max(pointerX-w+9,Math.Min(pointerX-9,x));
            x=Math.Max(left,Math.Min(right-w,x));
            float y=source.Bottom+gap;
            if(y+h>bottom)y=source.Y-gap-h;
            return new Access.Box(x,y,w,h);
        }
        // Thin copper relief behind the actual silhouette. Scales down with the
        // small journal marks and stays well within the coloured disk.
        internal static Access.Box Relief(Access.Box symbol){
            float edge=Math.Min(1.38f,Math.Max(.64f,symbol.W*.056f));
            return new Access.Box(symbol.X-edge,symbol.Y-.72f*edge,symbol.W+2*edge,symbol.H+2*edge);
        }

        // Localised sentences can reorder their arguments. Resolve the markers only
        // after formatting, exactly once. Never interpret a persona name as markup.
        const char Delimiter='\u001f';
        internal static string Mark(int id)=>Delimiter+id.ToString(CultureInfo.InvariantCulture)+Delimiter;
        internal struct Run {
            internal readonly int Id;
            internal readonly string Text;
            internal Run(int id,string text){Id=id;Text=text;}
        }
        internal static Run[] Read(string sentence,Func<int,string> name){
            var parts=sentence.Split(Delimiter);
            var result=new List<Run>(parts.Length);
            for(int i=0;i<parts.Length;i++){
                string part=parts[i];int id;
                if((i&1)!=0 && int.TryParse(part,NumberStyles.None,CultureInfo.InvariantCulture,out id))
                    result.Add(new Run(id,name(id)));
                else if(part.Length>0)result.Add(new Run(-1,part));
            }
            return result.ToArray();
        }
        internal static LabelMode Fit(float available,float full,float compact,int emblems){
            if(full<=available)return LabelMode.Names;
            if(emblems>=2 && compact<=available)return LabelMode.Symbols;
            return LabelMode.Wrapped;
        }
    }
}
