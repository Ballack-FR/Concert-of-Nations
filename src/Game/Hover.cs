using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // The game still owns the tab and button skins. IMGUI adds only the
        // response of custom rows, sub-tabs, text fields and contextual hints.
        Hover16.Motion controlMotion,hintMotion;
        Rect hintAnchor;
        bool overControl;

        bool PressedHere(Rect area,string key){
            return gesture.Active && Input.GetMouseButton(0) && area.Contains(Event.current.mousePosition) &&
                gesture.Holds(hudGeneration,drawing?.Turn??-1,tab,page,selected,
                    (int)area.x,(int)area.y,key,drawing?.Revision??-1,drawing);
        }
        float ControlLight(Rect area,string key){
            if(Event.current.type!=EventType.Repaint || !area.Contains(Event.current.mousePosition))return 0;
            overControl=true;
            return controlMotion.Read(ToBox(area),key,Time.frameCount,clock.ElapsedMilliseconds);
        }
        void RowLight(Rect area,string key){
            if(!Hover16.Row(ToBox(area)))return;
            float light=ControlLight(area,key);
            bool pressed=PressedHere(area,key);
            float h=area.height*(pressed?.78f:.36f+light*.32f);
            Tile(new Rect(area.x+1,area.center.y-h/2,1.8f,h),pressed?White:(Color)PaintTint(DiplomacyTheme.Gold,light),.8f);
            if(pressed)Tile(area,new Color32(16,33,52,80),3);
        }
        void SubTabLight(Rect area,string key,bool active,float margin){
            if(Event.current.type!=EventType.Repaint)return;
            float light=ControlLight(area,key);
            if(!active && light==0)return;
            bool down=light>0 && PressedHere(area,key);
            var shade=down?new Color32(24,46,71,176):new Color32(97,118,145,(byte)((active?96:0)+(active?32:76)*light));
            Tile(area,shade,3);
            float width=(area.width-margin*2)*(active?1:.6f+.4f*light);
            Tile(new Rect(area.center.x-width/2,area.yMax-2,width,1.4f),
                active?Color.white:new Color(1,1,1,light*.74f),0,thread);
        }
        void HintLight(){
            // The winning tooltip alone may illuminate the underlying value.
            // Live graphs, controls and large illustrations have their own treatment.
            if(string.IsNullOrEmpty(emblemTip) || !Hover16.Readable(ToBox(hintAnchor),tipLive,overControl))return;
            float light=hintMotion.Read(ToBox(hintAnchor),emblemTip,Time.frameCount,clock.ElapsedMilliseconds);
            Tile(hintAnchor,new Color32(175,206,227,(byte)(31*light)),3);
        }
    }
}
