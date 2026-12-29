using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // Only a tab or a choice can stay selected. A command has no persistent "On" state.
        bool Command(int x,int y,int w,int h,string label,bool enabled=true){
            return Button(x,y,w,h,label,false,enabled);
        }
        void Rule(float y,float left=42,float width=818){
            Tile(new Rect(left,y,width,1),new Color32(193,208,217,69),0);
        }
        void Cue(float x,float y,string body){
            Help(new Rect(x,y,19,19),body,true);
        }
        bool SceneBanner(int picture,int other,string title,string caption,string tip){
            if(Event.current.type!=EventType.Repaint)return false;
            var bounds=new Rect(20,174,864,78);
            bool painted;
            Fond35(bounds);
            float span=Panorama108.Span(picture,864,78,74);
            painted=SceneRight107(picture,new Rect(bounds.xMax-span,bounds.y,span,bounds.height));
            bool badge=Medal(other,new Rect(40,188,47,47));
            int x=badge?98:44;
            Rule(251,20,864);
            if(painted){
                var heading=new Rect(x,181,450-x,64);
                Legend(heading,title,roman??medium??regular,White,21,.32f,TextAnchor.MiddleLeft,16);
                PlayerHover(heading,other);
                return true;
            }
            SingleLine(new Rect(x,179,401,36),title,roman??medium??regular,White,21);
            SingleLine(new Rect(x,212,438,31),caption,plain??regular,Quiet,13);
            PlayerHover(new Rect(x,180,405,34),other);
            if(!string.IsNullOrEmpty(tip))Help(new Rect(x,213,438,31),tip);
            return false;
        }
        // Keep the entire name visible before resorting to a grapheme-safe ellipsis.
        void SiteLine115(Rect cell,string value,GameFace font,Color ink,float size,float floor){
            if(Event.current.type!=EventType.Repaint)return;
            string line=Rows.Fit(value,cell.width-3,t=>RunWidth(font,t,floor,.32f));
            Legend(cell,line,font,ink,size,.32f,TextAnchor.MiddleLeft,floor);
            if(line!=value)Help(cell,value);
        }
        void TwinName(int id,int x,int y,int width,string sub,bool right=false,int diameter=36,bool congres133=false){
            var box=new Rect(x,y,width,48);
            int dx=right?x+width-diameter:x;
            var blason=new Rect(dx,y+(48-diameter)/2f,diameter,diameter);
            bool medal=congres133?MedalLeader132(id,blason):Medal(id,blason);
            float at=x+(!right && medal?diameter+9:0),space=width-(medal?diameter+9:0);
            var align=right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft;
            if(Event.current.type!=EventType.Repaint)return;
            string name=Rows.Fit(NameOf(id),space-3,t=>RunWidth(roman??medium??regular,t,14,.32f));
            Legend(new Rect(at,y,space,25),name,roman??medium??regular,White,18,.32f,align,14);
            var second=new Rect(at,y+24,space,22);
            string caption=Layout.Caption(sub);
            string detail=Rows.Fit(caption,space-3,t=>RunWidth(medium??plain??regular,t,9.5f,.68f));
            Caps(second,detail,Quiet,10.4f,align,.68f);
            if(detail!=caption && second.Contains(Event.current.mousePosition))Help(second,sub);
            else PlayerHover(box,id);
        }
        bool CheckChoice(int x,int y,int width,bool value,string caption,string key,bool available=true){
            var r=new Rect(x,y,width,31);
            bool hover=available && r.Contains(Event.current.mousePosition);
            bool hit=available && Tap(r,key);
            var square=new Rect(x+1,y+7,17,17);
            Tile(square,Color.white,1.2f,hover?copper:blue);
            Tile(square,available?Brass:(Color)new Color32(165,180,193,166),1.2f,null,1);
            if(value)Icon(11,square,available?White:Quiet);
            SingleLine(new Rect(x+28,y,width-29,31),caption,plain??regular,
                !available?(Color)new Color32(173,187,198,191):hover?Gold:White,13.2f);
            return hit;
        }
    }
}
