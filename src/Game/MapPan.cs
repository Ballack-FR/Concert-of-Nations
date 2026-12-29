using Amplitude.Mercury.Presentation;
using UnityEngine;
using Scene=Amplitude.Mercury.Presentation.Presentation;

namespace Concert {
    public sealed partial class Plugin {
        readonly MapPan96 mapPan=new MapPan96();

        bool MapControl96(){
            if(!InputGate.Camera(open,airPick,atMap,toolOverview,leaseLocator) ||
               !ready || inputs==null || !HudSolo144() || fault!=null || !Application.isFocused)return false;
            var seat=airPick!=null?airPick.Seat:leaseLocator.Seat;
            return seat!=null && seat.SameSeat(permit) && seat.Shows(panel) &&
                Scene.PresentationCursorController?.CurrentCursor is DefaultCursor;
        }
        // IMGUI owns the primary gesture and the return buttons. Never forward a
        // down/up pair to the map, the HUD or an army under the cursor.
        bool MapPointer96(Rect card,Event ev){
            if(ev.type!=EventType.MouseDown && ev.type!=EventType.MouseUp && ev.type!=EventType.MouseDrag)return false;
            var point=ev.mousePosition;
            if(ev.type==EventType.MouseDown){
                bool clear=MapControl96() && !card.Contains(point) && !ModifiedKey() && AirPointer.Free();
                if(mapPan.Begin(ev.button,point.x,point.y,clear))return ev.button==0;
                gesture.Cancel();
            }else if(ev.type==EventType.MouseUp){
                bool click=mapPan.End(ev.button,point.x,point.y);
                if(click && !card.Contains(point) && !ModifiedKey() && MapControl96())return true;
                gesture.Cancel();
            }else if(mapPan.Move(point.x,point.y))gesture.Cancel();
            return false;
        }
        // Keep the native camera's own relief, inertia, world wrap, input locks
        // and zoom. This postfix affects only the camera's drag query.
        static void MapDrag96(ref bool __result){
            var p=live;
            if(ReferenceEquals(p,null) || p.mapPan.Button<0 || !p.MapControl96() ||
                !Input.GetMouseButton(p.mapPan.Button))return;
            var pos=Input.mousePosition;
            if(!p.mapPan.Move(pos.x,Screen.height-pos.y))return;
            p.gesture.Cancel();
            __result=true;
        }
        void MapAxes96(ref Vector4 axes){
            if(!MapControl96() || ModifiedKey())return;
            axes.x=MapPan96.Axis(axes.x,Input.GetKey(KeyCode.LeftArrow),Input.GetKey(KeyCode.RightArrow));
            axes.z=MapPan96.Axis(axes.z,Input.GetKey(KeyCode.DownArrow),Input.GetKey(KeyCode.UpArrow));
            if(mapPan.Button>=0 && (axes.x!=0 || axes.z!=0))gesture.Cancel();
        }
    }
}
