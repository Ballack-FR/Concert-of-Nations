using System;
using Amplitude.Mercury.UI;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Layouts;
using Amplitude.UI.Renderers;
using Amplitude.UI.Windows;
using UnityEngine;
using Box=Concert.Access.Box;

namespace Concert {
    public sealed partial class Plugin {
        readonly TabStrip embassyStrip=new TabStrip();
        readonly TabStrip congressStrip=new TabStrip();

        // Copy only the outside corner to the new end. The controller, badge,
        // tooltip, label, selection and native tab array stay with the game.
        sealed class Corners {
            // The public CornerRadius would alter all four corners, including
            // the two on the baseline. Resolve just the two top properties.
            static readonly System.Reflection.PropertyInfo rightTop=HarmonyLib.AccessTools.Property(
                typeof(SquircleBackgroundWidget),"CornerRadiusTopRight");
            static readonly System.Reflection.PropertyInfo leftTop=HarmonyLib.AccessTools.Property(
                typeof(SquircleBackgroundWidget),"CornerRadiusTopLeft");
            readonly SquircleBackgroundWidget panel;
            readonly UISquircleImage image;
            internal Corners(Transform skin){
                if(skin==null)return;
                if(rightTop?.CanWrite==true && leftTop?.CanWrite==true && rightTop.CanRead && leftTop.CanRead)
                    panel=skin.GetComponentInChildren<SquircleBackgroundWidget>(true);
                if(panel==null)image=skin.GetComponentInChildren<UISquircleImage>(true);
            }
            internal float Right=>panel!=null?(float)rightTop.GetValue(panel):image!=null?image.TopRightRadius:0;
            internal void End(float radius){
                if(panel!=null){
                    if(Right!=radius)rightTop.SetValue(panel,radius);
                }else if(image!=null && image.TopRightRadius!=radius)image.TopRightRadius=radius;
            }
            internal void Shape(float left,float right){
                if(panel!=null){
                    if((float)leftTop.GetValue(panel)!=left)leftTop.SetValue(panel,left);
                }else if(image!=null && image.TopLeftRadius!=left)image.TopLeftRadius=left;
                End(right);
            }
        }

        // UILabel rectangles include localisation slack and line padding.
        // Query the game's current formatted metrics (wrapping, symbols, font
        // changes), then express them in standardized view coordinates.
        // No labels are changed. Only their passive text can use this test.
        static Box LabelInk96(UILabel label,Box outer){
            if(String.IsNullOrWhiteSpace(label.Text) || label.Color.a<=.001f)return default;
            var t=label.UITransform;
            if(!label.Loaded || t.Width<=0 || t.Height<=0)return outer;
            try{
                var margins=label.Margins;
                float sx=outer.W/t.Width,sy=outer.H/t.Height;
                float mx=margins.Left+margins.Right,my=margins.Top+margins.Bottom;
                var inner=new Box(outer.X+margins.Left*sx,outer.Y+margins.Top*sy,
                    outer.W-mx*sx,outer.H-my*sy);
                if(!inner.Valid)return outer;
                float w=(label.TextWidthWithMargins-mx)*sx,h=(label.TextHeightWithMargins-my)*sy;
                if(!(w>0 && h>0))return outer;
                var align=label.Alignment;
                float x=align.Horizontal==HorizontalAlignment.Left?0:align.Horizontal==HorizontalAlignment.Right?1:.5f;
                float y=align.Vertical==VerticalAlignment.Top?0:align.Vertical==VerticalAlignment.Bottom?1:.5f;
                return NativeRow16.Ink(inner,w,h,x,y);
            }catch(Exception){return outer;}
        }

        // A temporary horizontal translation only. No reparenting, additional
        // child in the game's table, replacement event or new screen mode.
        sealed class TabStrip {
            readonly UITransform[] stock=new UITransform[5];
            readonly Rect[] original=new Rect[5];
            readonly float[] positions=new float[5];
            int count;
            UIComponent[] source;
            UITable1D table;
            Corners last;
            // InternationalScreen_TabItem.Bind marks its third tab Right.
            // A radius override alone is lost when the reactive style changes.
            static readonly System.Reflection.MethodInfo style101=HarmonyLib.AccessTools.Method(
                typeof(InternationalScreen_TabItem),"RefreshStyle",new[]{typeof(bool),typeof(bool),typeof(bool)});
            InternationalScreen_TabItem middle101;
            float radius;
            Box frame;
            internal NativeRow16 Row {get;private set;}
            internal Box HitArea {get;private set;}
            internal string Status {get;private set;}
            Box obstacle,ink;
            string centre;
            // Keep text content out of the log. Record only the component
            // type and geometry when a native element needs its own space.
            string Reason=>Status=="UILabel"?Status+" "+ToRect(obstacle)+" / texte "+ToRect(ink):
                Status=="UIControl"?Status+" "+ToRect(obstacle):
                Row.Valid && HitArea.H<Row.Extension.H?Status+" • fond "+ToRect(Row.Extension)+" • UIControl "+ToRect(obstacle):Status;
            internal string Trace=>Row.Valid && Row.Offset!=0?Status:
                String.IsNullOrEmpty(centre)?Reason:"centrage "+centre+" • "+Reason;
            internal bool Deferred {get;private set;}
            internal float Radius=>radius>0?radius:Row.Full.H*.5f;

            static bool Crisis101(InternationalScreen_TabItem item)=>item!=null && item.Loaded &&
                entryMode98!=null && (InternationalScreenMode)entryMode98.GetValue(item)==InternationalScreenMode.Crisis;
            internal bool JoinCongress101(UITransform sanctions,UITransform fund){
                if(style101==null || count!=3 || source.Length!=3)return false;
                var item=source[2] as InternationalScreen_TabItem;
                if(!Crisis101(item) || item.UITransform!=stock[2] ||
                    !(Agenda16.Both?
                        AgendaCorner101.Joined(ToBox(stock[2].GlobalRect),ToBox(sanctions.GlobalRect),ToBox(fund.GlobalRect)):
                        AgendaCorner101.Touch(ToBox(stock[2].GlobalRect),ToBox((sanctions??fund).GlobalRect))))return false;
                if(middle101==item)return true;
                middle101=item;
                // Same presentation as the native middle tab. No Bind, toggle or vote.
                style101.Invoke(item,new object[]{false,false,true});
                return true;
            }
            internal void ReleaseCongress101(){
                var item=middle101;
                middle101=null;
                // Unbind clears the mode and its style tags. Never restyle a recycled tab.
                if(Crisis101(item) && ReferenceEquals(source[2],item))
                    style101.Invoke(item,new object[]{false,true,true});
            }

            internal void Restore(){
                if(!Row.Valid)return;
                blocked119=null;
                var dx=Row.Offset;
                Row=default;HitArea=default;Deferred=false;
                try{
                    // Never overwrite a new layout calculated by the game.
                    if(dx!=0)for(int i=0;i<count;i++){
                        var t=stock[i];
                        if(t!=null && Mathf.Abs(t.X-positions[i]-dx)<.75f)t.X=positions[i];
                    }
                    if(count==3)ReleaseCongress101();
                    else if(last!=null && last.Right==0)last.End(radius);
                }finally{
                    var held=table;
                    table=null;last=null;source=null;
                    Array.Clear(stock,0,stock.Length);
                    count=0;
                    if(held!=null && !held.AutoArrange)held.AutoArrange=true;
                }
            }
            bool MatchesRow(){
                int active=0;
                foreach(var item in source)if(Active(item))active++;
                if(active!=count)return false;
                for(int i=0;i<count;i++){
                    if(stock[i]==null || !stock[i].VisibleGlobally)return false;
                    var expected=original[i];expected.x+=Row.Offset;
                    if(!Matches(stock[i].GlobalRect,expected))return false;
                }
                return true;
            }
            // Read only already visible native siblings, in visual order.
            bool Read(UIComponent[] items,bool congress,out Box span){
                count=0;span=default;
                foreach(var c in items){
                    if(!Active(c))continue;
                    var t=c.UITransform;
                    if(count>=stock.Length || t.Parent==null)return false;
                    var r=t.GlobalRect;
                    int slot=count++;
                    while(slot>0 && r.x<original[slot-1].x){
                        original[slot]=original[slot-1];stock[slot]=stock[slot-1];slot--;
                    }
                    stock[slot]=t;original[slot]=r;
                }
                if(congress?count!=3:count!=4 && count!=5)return false;
                var first=original[0];
                for(int i=0;i<count;i++){
                    var r=original[i];
                    if(Mathf.Abs(first.y-r.y)>.75f || Mathf.Abs(first.height-r.height)>.75f ||
                        Mathf.Abs(first.width-r.width)>3 || i>0 && Mathf.Abs(original[i-1].xMax-r.x)>3)return false;
                    positions[i]=stock[i].X;
                }
                span=new Box(first.x,first.y,original[count-1].xMax-first.x,first.height);
                return true;
            }
            bool Contains(Transform child){
                for(int i=0;i<count;i++)if(child.IsChildOf(stock[i].transform))return true;
                return false;
            }
            // Log each obstruction once, without the text of the tooltip.
            string blocked119;
            long since119;
            void Transition119(Plugin owner,string kind,Box bounds){
                if(kind==blocked119)return;
                long now=Plugin.clock.ElapsedMilliseconds;
                string screen=count==3?"congrès":"diplomatie";
                if(blocked119!=null)
                    owner.Logger.LogInfo("CONCERT ONGLET • "+screen+" • fin "+blocked119+" • "+(now-since119)+" ms");
                blocked119=kind;since119=now;
                if(kind!=null)owner.Logger.LogInfo("CONCERT ONGLET • "+screen+" • "+Status+" • "+kind+" • "+ToRect(bounds));
            }
            bool Available(Plugin owner,UIWindow host,NativeRow16 plan){
                var row=plan.Full;
                obstacle=default;
                if(!plan.Valid){Status="largeur ou hauteur";return false;}
                if(owner.ToolsCover(plan.Offset==0?plan.Extension:row,out var toolBox)){
                    obstacle=toolBox;Status="outils";return false;
                }
                if(!owner.FreeComponents(owner.tooltip,plan.Extension,null,owner.tipComponents,passiveTip:true)){
                    Status="infobulle";return false;
                }
                // Check both newly occupied ends, including anything which
                // would cover a shifted tab. Preserve the native crisis badge.
                var left=stock[0].GlobalRect.x;
                var right=stock[count-1].GlobalRect.xMax;
                var hit=host==owner.relations?Acces35.Zone(plan.Extension,plan.Offset):plan.Extension;
                foreach(var c in owner.components){
                    bool input=c is UIControl || c is UITooltip || c is UIButtonWidget || c is UIToggleWidget;
                    if(!input && !(c is UIAbstractImage) && !(c is UILabel) || !Active(c))continue;
                    var b=ToBox(c.UITransform.GlobalRect);
                    if(!row.Conflicts(b))continue;
                    if(host==owner.congressScreen?owner.OwnAgenda(c):owner.onEmbassy!=null &&
                        owner.onEmbassy.Valid && c.transform.IsChildOf(owner.onEmbassy.Area.transform))continue;
                    if(c is UILabel label){
                        b=LabelInk96(label,b);
                        if(!row.Conflicts(b))continue;
                    }
                    if(c is UIAbstractImage transparent && transparent.Color.a<=.001f)continue;
                    if(Contains(c.transform)){
                        if(b.Right>right+3 || b.X<left-3){Status="marque de bord";return false;}
                        continue;
                    }
                    if(!plan.Overlap96(b,input || !(c is UILabel)))continue;
                    if(c is UIAbstractImage && (c.transform==owner.headerBackground ||
                        NativeRow16.Decor(row,b)))continue;
                    // A plain panel may reach the baseline. Its visible children,
                    // tooltips and controls must still pass their own checks.
                    var safe=plan.HitAbove(b,c.GetType()==typeof(UIControl));
                    if(safe.Valid){
                        if(safe.H<hit.H){hit=safe;obstacle=b;}
                        continue;
                    }
                    Status=c.GetType().Name;
                    obstacle=b;
                    if(c is UILabel){obstacle=ToBox(c.UITransform.GlobalRect);ink=b;}
                    owner.ProbeCollision(c,row);
                    return false;
                }
                if(Row.Valid && Input.GetMouseButton(0) && hit.H!=HitArea.H){Status="clic en cours";return false;}
                HitArea=hit;
                return true;
            }
            bool Place(Plugin owner,UIWindow host,UIComponent[] items,Box bounds,NativeRow16 plan){
                if(!Available(owner,host,plan))return false;
                // Do not move a control under a held click. A table must consist
                // only of these tabs and the baseline before pausing arrangement.
                Status="disposition automatique";
                var parent=stock[0].Parent;
                if(plan.Offset!=0)for(int i=1;i<count;i++)if(stock[i].Parent!=parent)return false;
                var layout=parent.GetComponent<UILayout>();
                if(plan.Offset!=0 && layout!=null && layout.AutoArrange){
                    var strip=layout as UITable1D;
                    if(strip==null)return false;
                    foreach(Transform child in parent.transform){
                        if(child.name=="Left" || child.name=="Right" || Contains(child))continue;
                        var ui=child.GetComponent<UITransform>();
                        if(ui!=null && ui.VisibleGlobally && !ui.IgnoreLayout)return false;
                    }
                    table=strip;
                }
                Row=plan;source=items;frame=bounds;
                var end=stock[count-1];
                var background=end.transform.Find("Background");
                // Some international styles place their squircle directly on
                // the tab or a differently named child. Never adjust a blip.
                if(background==null){
                    var widget=end.GetComponentInChildren<SquircleBackgroundWidget>(true);
                    if(widget!=null && widget.UITransform!=null && Matches(widget.UITransform.GlobalRect,end.GlobalRect))
                        background=widget.transform;
                }
                last=new Corners(background);
                radius=last.Right;
                if(table!=null)table.AutoArrange=false;
                if(plan.Offset!=0)for(int i=0;i<count;i++)stock[i].X=positions[i]+plan.Offset;
                if(!MatchesRow()){Restore();return false;}
                if(count!=3)last.End(0);
                Status=plan.Offset==0?"rangée fixe":"rangée centrée";
                return true;
            }
            internal bool Join(Plugin owner,UIWindow host,UIComponent[] items,Box view,Box bounds,bool checkOnly){
                if(Row.Valid){
                    if(ReferenceEquals(items,source) && Matches(ToRect(bounds),ToRect(frame)) && view.Contains(Row.Full) &&
                        MatchesRow()){
                        bool clear=Available(owner,host,Row);
                        if(checkOnly)return clear && !Deferred;
                        if(clear)Transition119(owner,null,default);
                        else if(Status=="infobulle")Transition119(owner,owner.tipKind119,owner.tipBounds119);
                        else if(Status=="outils")Transition119(owner,"GUI Tools",obstacle);
                        else Transition119(owner,Status,obstacle.Valid?obstacle:Row.Extension);
                        // Hide our entries immediately on obstruction, but never
                        // shift the game's tabs underneath a held mouse button.
                        // A tooltip can transiently cross the extension. Never
                        // move its source away from the mouse while it is open.
                        if(clear || Input.GetMouseButton(0) || Status=="infobulle" || Status=="outils" ||
                            Row.Extension.Contains(obstacle)){
                            Deferred=!clear;
                            if(clear)Status=Row.Offset==0?"rangée fixe":"rangée centrée";
                            if(count!=3)last.End(0);
                            return true;
                        }
                    }
                    if(checkOnly)return false;
                    Restore();
                }
                if(checkOnly || items==null || Input.GetMouseButton(0))return false;
                centre=null;
                bool congress=host==owner.congressScreen;
                for(int i=0;i<2;i++){
                    if(!Read(items,congress,out var span)){Status="onglets incomplets ou non alignés";break;}
                    var plan=NativeRow16.Join(view,bounds,span,count,i==0,congress && !Agenda16.Both);
                    if(Place(owner,host,items,bounds,plan))return true;
                    if(i==0)centre=Status;
                }
                return false;
            }
        }
    }
}
