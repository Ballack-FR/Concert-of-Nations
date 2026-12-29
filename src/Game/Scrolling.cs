using System;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        int dragButton=-1,dragFirst;
        float dragY;
        readonly ListKeys listKeys=new ListKeys();
        bool listAxisFailed;

        // The native camera polls the forward axis outside IMGUI. Only mask that
        // component for a held list arrow, never change the game's input settings.
        static void ReserveListAxis(ref Vector4 __result){
            var p=live;
            if(ReferenceEquals(p,null) || !p.ready || !p.open || p.permit==null || !p.HudSolo144() || p.fault!=null)return;
            if(p.airPick!=null || p.leaseLocator!=null){p.MapAxes96(ref __result);return;}
            if(!p.listKeys.Recent(Time.frameCount) || !Application.isFocused || ModifiedKey())return;
            if(Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow))__result.z=0;
        }
        static bool ModifiedKey(){
            return Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)
                || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)
                || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)
                || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand);
        }

        // Only one list is displayed per sheet. Coordinates are local to the Concert group.
        int ScrollRows(int first,int count,int visible,Rect area){
            int last=count-visible;
            var ev=Event.current;
            if(ev.rawType==EventType.MouseUp || ev.rawType==EventType.MouseDown || last<=0)dragButton=-1;
            if(last<=0){listKeys.Clear();return 0;}
            bool keyboard=!listAxisFailed && open && Application.isFocused && dragButton<0 &&
                String.IsNullOrEmpty(GUI.GetNameOfFocusedControl()) && !ModifiedKey();
            int delta=0;
            if(!keyboard)listKeys.Clear();
            else if(ev.type==EventType.Repaint){
                // Read the same Unity input stream as F8. Some windows never
                // receive IMGUI KeyDown. Only a paint may advance the list.
                int pressed=Input.GetKeyDown(KeyCode.UpArrow)?-1:Input.GetKeyDown(KeyCode.DownArrow)?1:
                    Input.GetKeyDown(KeyCode.Home)?int.MinValue:Input.GetKeyDown(KeyCode.End)?int.MaxValue:0;
                int held=Input.GetKey(KeyCode.UpArrow)?-1:Input.GetKey(KeyCode.DownArrow)?1:0;
                delta=listKeys.Step(Time.frameCount,clock.ElapsedMilliseconds,pressed,held);
                if(delta!=0)gesture.Cancel();
            }
            first=Rows.Move(first,delta,count,visible);
            var track=new Rect(area.xMax-12,area.y+4,12,area.height-8);
            float thumb=Mathf.Max(22,track.height*visible/count);
            float travel=track.height-thumb;
            float top=track.y+travel*first/last;
            var point=ev.mousePosition;
            bool onTrack=track.Contains(point);
            if(ev.type==EventType.Repaint){
                Tile(new Rect(track.x+5,track.y,2,track.height),new Color32(206,221,233,54),1);
                Tile(new Rect(track.x+3,top,6,thumb),onTrack || dragButton>=0?White:Brass,3);
                return first;
            }
            if(ev.type==EventType.ScrollWheel && area.Contains(point) && ev.delta.y!=0){
                first=Rows.Move(first,ev.delta.y>0?1:-1,count,visible);
            }else if(keyboard && ev.type==EventType.KeyDown && (ev.keyCode==KeyCode.UpArrow ||
                     ev.keyCode==KeyCode.DownArrow || ev.keyCode==KeyCode.Home || ev.keyCode==KeyCode.End)){
                // Consume duplicate IMGUI notifications without moving twice.
                ev.Use();return first;
            }else if(ev.type==EventType.MouseDown && (ev.button==2 && area.Contains(point) || ev.button==0 && onTrack)){
                dragButton=ev.button;
                if(dragButton==0 && (point.y<top || point.y>top+thumb))
                    first=Rows.At((point.y-track.y-thumb/2)/travel,count,visible);
                dragY=point.y;dragFirst=first;
            }else if(ev.type==EventType.MouseDrag && dragButton>=0 && ev.button==dragButton){
                float shift=(point.y-dragY)*(dragButton==2?-visible/area.height:last/travel);
                first=Rows.Move(dragFirst,Mathf.RoundToInt(shift),count,visible);
            }else return first;
            gesture.Cancel();
            ev.Use();
            return first;
        }

        void SingleLine(Rect cell,string text,GameFace font,Color ink,float size){
            if(Event.current.type!=EventType.Repaint)return;
            string label=Rows.Fit(text,cell.width-3,s=>RunWidth(font,s,size,.32f));
            Legend(cell,label,font,ink,size,.32f,TextAnchor.MiddleLeft,size);
            if(label!=text)Help(cell,text);
        }
        void RegisterName(Rect cell,int id,Color ink){
            if(Event.current.type!=EventType.Repaint)return;
            const int diameter=27;
            bool icon=Medal(id,new Rect(cell.x,cell.center.y-diameter*.5f,diameter,diameter));
            if(icon)cell.xMin+=diameter+7;
            SingleLine(cell,NameOf(id),plain??regular,ink,13.2f);
            PlayerHover(cell,id);
        }
    }
}
