using System;
using System.Linq;
namespace Concert {
    // UI routing only. Both entrances read the same projected ballots and fund.
    static class Agenda16 {
        internal static bool Enabled(int id)=>id==7?Rules109.Enabled(Modules109.Fund):id==9 && Rules109.Enabled(Modules109.Congress);
        internal static bool Both=>Enabled(7) && Enabled(9);
        internal static bool FundPending(Panel p)=>Dispatches.For(p).Any(d=>d.Tab==7);
        internal static int First(Panel p){
            if(p==null || !p.Congress)return -1;
            if(!Enabled(9))return Enabled(7)?7:-1;
            if(!Enabled(7))return 9;
            return !new CongressTab(p).News && FundPending(p)?7:9;
        }
        // The visible entries are fixed by the campaign, never by the next ballot.
        const float Gap=4,MinWidth=120;
        internal const int Slots=13;
        internal static int Page(int index)=>index==0?9:index==1?7:-1;
        internal static string Caption(int index)=>L.F(index==0?"A016":"A014");
        internal static Access.Box Button(Access.Box row,int index){
            if(!row.Valid || !Enabled(Page(index)) || row.W<MinWidth)return default;
            if(!Both)return row;
            if(row.W<MinWidth*2+Gap)return default;
            float w=(row.W-Gap)/2;
            return new Access.Box(row.X+index*(w+Gap),row.Y,w,row.H);
        }
        // Only decorative images can underlay our entries. Labels, buttons,
        // tooltips and small illustrations remain obstacles in the same scan.
        internal static bool Backdrop(Access.Box view,Access.Box cell,Access.Box image,float opacity){
            if(opacity<=.001f)return true;
            if(image.H<=3 && image.W>=cell.W && image.Y>=cell.Bottom-3)return true;
            if(!image.Contains(cell) || image.W<view.W*.65f)return false;
            return image.H>=view.H*.7f || image.Bottom<=view.Y+view.H*.25f;
        }
        internal static Access.Box Entry(Access.Box view,Access.Box tabs,Access.Box close,int slot,float tabWidth=0){
            if(!view.Valid || slot<0 || slot>=Slots || !Enabled(7) && !Enabled(9))return default;
            int count=Both?2:1;
            float gutter=count==2?Gap:0;
            float minimum=count*MinWidth+gutter;
            bool row=view.Contains(tabs) && tabs.H>=24 && tabs.H<=60;
            bool quit=view.Contains(close);
            float x,y,h,w;
            if(slot<2){
                if(!row)return default;
                y=tabs.Y;h=tabs.H;
                float preferred=tabWidth>0?tabWidth:(float)Math.Round(h*190/37);
                w=count*Math.Max(MinWidth,Math.Min(224,preferred))+gutter;
                bool right=slot==0;
                bool sameRow=quit && close.Bottom+2>tabs.Y && close.Y<tabs.Bottom+2;
                float edge=right?tabs.Right+4:tabs.X-4;
                float limit=right?view.Right-4:view.X+4;
                if(sameRow && right && close.X>=tabs.Right)limit=close.X-4;
                if(sameRow && !right && close.Right<=tabs.X)limit=close.Right+4;
                w=Math.Min(w,count*(float)Math.Floor(((right?limit-edge:edge-limit)-gutter)/count)+gutter);
                x=right?edge:edge-w;
            }else if(slot<4){
                // The close button and even tabsTable can be absent while the
                // window itself is up. Real controls are still checked separately.
                w=count*160+gutter;h=36;
                x=slot==2?(quit?close.X:view.Right)-w-14:view.X+16;
                y=quit?Math.Max(view.Y+4,close.Y+(close.H-h)/2):view.Y+12;
            }else{
                // Compact, symmetric alternatives below the tabs, beside the
                // title and finally in the footer. Never cover native content.
                w=minimum;h=34;
                int column=(slot-4)%3;
                x=column==0?view.X+(view.W-w)/2:column==1?view.Right-w-16:view.X+16;
                y=slot<7?(view.Contains(tabs)?tabs.Bottom+8:view.Y+56):
                    slot<10?view.Y+10:view.Bottom-h-16;
            }
            if(w<minimum)return default;
            var cell=new Access.Box(x,y,w,h);
            return view.Contains(cell) && !tabs.Conflicts(cell) && !close.Conflicts(cell)?cell:default;
        }
    }
}
