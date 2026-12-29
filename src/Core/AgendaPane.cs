using System;
using Box=Concert.Access.Box;

namespace Concert {
    // Measured rail in Amplitude coordinates, content in Unity screen pixels.
    internal readonly struct AgendaPane98 {
        internal readonly float Top,Scale;
        internal const int First=94;
        internal bool Valid=>Scale>0;
        AgendaPane98(float top,float scale){Top=top;Scale=scale;}
        internal static AgendaPane98 Fit(int w,int h,Box view,Box row){
            if(w<=0 || h<=0 || !view.Contains(row) || view.H<360 || row.H<24 || row.H>60 ||
                row.Bottom-view.Y>view.H*.4f)return default;
            float top=(float)Math.Ceiling((row.Bottom-view.Y)*h/view.H);
            // Body text is 14 desk units. Match the 18-unit Congress copy,
            // respecting the game's UI scale and the room below the tabs.
            float preferred=Math.Max(.84f,(18f/14f)*w/view.W);
            float scale=Math.Min((w-32)/904f,Math.Min(preferred,(h-top-8)/(620-First)));
            return scale>=.84f?new AgendaPane98(top,scale):default;
        }
        // InternationalScreenMode. Civic owns both subpages, Vote and Selection.
        internal static bool Stock(int mode)=>mode==6 || mode==3 || mode==4;
        internal static bool Current(int page,int entry)=>Stock(entry) &&
            (page==entry || entry==6 && (page==1 || page==2));
    }

    sealed class AgendaPress98 {
        Panel sheet;
        object button;
        // A passive refresh can replace a projection while the user is pressing
        // a tab. This relaxed comparison is for navigation only, never orders.
        internal static bool SamePage(Panel a,Panel b)=>a!=null && b!=null && a.Congress && b.Congress &&
            a.Generation==b.Generation && a.Turn==b.Turn && a.Who==b.Who && a.Revision>=0 && a.Revision==b.Revision;
        Box original;
        int target;
        internal void Begin(Panel panel,object control,Box area,int id){
            sheet=panel;button=control;original=area;target=id;
        }
        internal bool Holds(Panel panel,object control,Box area,int id)=>sheet!=null && button!=null &&
            SamePage(sheet,panel) && ReferenceEquals(button,control) && target==id &&
            area.Valid && original.X==area.X && original.Y==area.Y && original.W==area.W && original.H==area.H;
        internal bool Take(Panel panel,object control,Box area,int id){
            bool same=Holds(panel,control,area,id);
            Cancel();return same;
        }
        internal void Cancel(){sheet=null;button=null;}
    }
}
