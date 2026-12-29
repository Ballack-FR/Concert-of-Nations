using System;
using System.Linq;
namespace Concert {
    // GUI Tools 2.3 ViewModeType. Special views own the keyboard and cover the native HUD.
    static class ToolGate {
        internal static bool Allows(bool present,int mode,bool scenario,bool pause){
            return !present || !scenario && (mode==1 || pause && mode==32);
        }
        internal static bool SurfaceFree(bool ready,bool open,bool permitted){
            return !ready || !open || !permitted;
        }
        internal static bool Overview(int mode,bool menu){return mode==8 && !menu;}
        internal static bool Captures(bool enabled,bool modal,bool overview){
            return enabled && (modal || overview);
        }
        internal static bool Reserved(int ours,int theirs,bool withModifiers,bool chordPressed=false){
            return ours!=0 && ours==theirs && (!withModifiers || chordPressed);
        }
    }
    static class Access {
        internal static string EntryName(bool menu,int count,string shortcut){
            if(!menu)return "Concert";
            return WithShortcut("Concert"+(count>0?" ("+count+")":""),shortcut);
        }
        internal static string WithShortcut(string caption,string shortcut){
            return String.IsNullOrEmpty(shortcut)?caption:caption+" ["+shortcut+"]";
        }
        // All rectangles use the native view's standardized coordinates, not desktop pixels.
        internal readonly struct Box {
            internal readonly float X,Y,W,H;
            internal Box(float x,float y,float width,float height){X=x;Y=y;W=width;H=height;}
            internal float Right=>X+W;
            internal float Bottom=>Y+H;
            internal bool Valid=>X>=-100000 && Y>=-100000 && W>0 && H>0 && Right<=100000 && Bottom<=100000;
            internal bool Intersects(Box b)=>Valid && b.Valid && Right>b.X && b.Right>X && Bottom>b.Y && b.Bottom>Y;
            internal bool Contains(Box b)=>Valid && b.Valid && b.X>=X && b.Y>=Y && b.Right<=Right && b.Bottom<=Bottom;
            internal bool Conflicts(Box b)=>Valid && b.Valid && Right+2>b.X && b.Right+2>X && Bottom+2>b.Y && b.Bottom+2>Y;
        }
        internal static bool CanShortcut(bool offline,bool diplomacy,bool modal,bool full,bool hidden){
            return offline && !modal && !hidden && (diplomacy || !full);
        }
        internal static bool CanShow(bool offline,bool map,bool diplomacy,bool modal,bool full,bool hidden){
            return diplomacy && CanShortcut(offline,diplomacy,modal,full,hidden);
        }
        internal static bool CanMenu(bool offline,bool visible,bool interactive,bool blocked,bool full,bool diplomacy){
            return offline && visible && interactive && !blocked && (!full || diplomacy);
        }
        internal static Box Menu(Box view,Box row,Box lower){
            if(!view.Contains(row) || !view.Contains(lower) || row.W<156 || row.H<24 || row.H>100 ||
               Math.Abs(row.X-lower.X)>6 || Math.Abs(row.W-lower.W)>8)return default;
            float gap=Math.Max(8,(float)Math.Round(row.H*.30));
            var cell=new Box(row.X,row.Bottom+gap,row.W,row.H);
            return view.Contains(cell) && cell.Bottom+gap<=lower.Y?cell:default;
        }
        internal static Box Embassy(Box view,Box header,Box tab,bool fullHeight=false){
            if(!view.Contains(tab) || !header.Valid || tab.H<24 || tab.H>86 || tab.W<66 ||
                tab.Right<header.X+header.W*.73f || tab.Right>=header.Right)return default;
            // The Crise badge extends eight units past the last tab at the default size.
            // Keep a two-unit clearance. Only use the full row after checking live obstacles.
            float gap=Math.Max(10,(float)Math.Ceiling(tab.H*.26));
            float height=fullHeight?tab.H:tab.H-(float)Math.Ceiling(tab.H*.25);
            var cell=new Box(tab.Right+gap,tab.Y,Math.Min(tab.W,header.Right-tab.Right-gap-4),height);
            return cell.W>=84 && cell.H>=20 && view.Contains(cell) && header.Contains(cell) && !tab.Conflicts(cell)?cell:default;
        }
        // A mouse-up belongs only to the same command on the same row of the same view.
        // Navigation alone may survive a refreshed panel. Orders still use Gesture.
        internal sealed class Arrow117 {
            Permit seat;
            int source,destination;
            bool previous;
            internal bool Active=>seat!=null;
            internal void Cancel(){seat=null;}
            internal string Begin(Permit seatPermit,Panel p,int from,bool back,int to){
                Cancel();
                if(seatPermit==null || !seatPermit.Shows(p))return "siège indisponible";
                if(from==to || !EmbassyVisit.Known(p,from) || !EmbassyVisit.Known(p,to))return "contact indisponible";
                seat=seatPermit;source=from;destination=to;previous=back;
                return null;
            }
            internal string Take(Permit seatPermit,Panel p,int from,bool back,int to){
                var start=seat;Cancel();
                if(start==null)return "appui absent";
                if(!start.SameSeat(seatPermit) || !start.Shows(p) || !seatPermit.Shows(p))return "siège ou tour modifié";
                if(source!=from || destination!=to || previous!=back)return "portrait, direction ou voisin modifié";
                if(!EmbassyVisit.Known(p,from) || !EmbassyVisit.Known(p,to))return "contact perdu";
                return null;
            }
        }
        internal sealed class Gesture {
            int session,turn,section,page,partner,atX,atY,revision;
            string label,route;
            Permit origin;
            internal bool Active=>label!=null;
            Panel document;
            long pressedAt=-1;
            internal void Cancel(){label=route=null;document=null;origin=null;System.Threading.Interlocked.Exchange(ref pressedAt,-1);}
            // The simulation reads only the timestamp, never a UI document. A periodic
            // refresh may wait for release. Orders, events and turn changes never wait for it.
            internal bool ScanDue(long now,long last,bool command,bool routine,bool visible){
                if(command)return true;
                long age=now-last;
                if(!routine)return age>=250;
                if(!visible || age<2000)return false;
                long started=System.Threading.Interlocked.Read(ref pressedAt);
                return started<0 || now<started || now-started>=400 || age>=2400;
            }
            internal bool Replaced(Panel sheet)=>document!=null && !ReferenceEquals(document,sheet);
            internal void Begin(int g,int t,int id,int row,int empire,int x,int y,string caption,int version=0,Panel sheet=null,long now=-1,
                string navigation=null,Permit seat=null){
                System.Threading.Interlocked.Exchange(ref pressedAt,now);
                session=g;turn=t;section=id;page=row;partner=empire;atX=x;atY=y;label=caption;revision=version;document=sheet;
                route=navigation;origin=seat;
            }
            // Repaint may inspect a press, but only End consumes the gesture.
            internal bool Holds(int g,int t,int id,int row,int empire,int x,int y,string caption,int version,Panel sheet){
                return ReferenceEquals(document,sheet) && revision==version && label!=null && label==caption && session==g && turn==t && section==id &&
                    page==row && partner==empire && atX==x && atY==y;
            }
            internal bool End(int g,int t,int id,int row,int empire,int x,int y,string caption,int version=0,Panel sheet=null,
                string navigation=null,Permit seat=null){
                // Only an explicit, identical destination can cross a new snapshot.
                // A command never inherits a navigation press, even on the same panel.
                bool visit=route!=null && route.Length!=0 && origin!=null && origin.SameSeat(seat) &&
                    origin.Shows(document) && seat.Shows(sheet) && seat.Generation==g && seat.Turn==t &&
                    document.Revision==version && sheet.Revision==version && version>=0;
                bool ok=route==navigation && (route==null || visit) &&
                    Holds(g,t,id,row,empire,x,y,caption,version,visit?document:sheet);
                Cancel();
                return ok;
            }
        }
        // A click in the pause menu is not an order. Wait for native resume and drop stale requests.
        internal sealed class Return {
            int generation,turn;
            long created;
            internal bool Pending {get;private set;}
            internal void Cancel(){Pending=false;}
            internal void Begin(int session,int current,long now){generation=session;turn=current;created=now;Pending=true;}
            internal bool Take(int session,int current,long now,bool ready){
                if(!Pending)return false;
                if(session!=generation || current!=turn || now<created || now-created>2400){Cancel();return false;}
                if(!ready)return false;
                Cancel();return true;
            }
        }
    }
    static class Lobbies {
        public static readonly string[] Names={"Relations","Finances","Défense","Commerce","Registres"};
        public static readonly int[][] Groups={new[]{4,5,11},new[]{0,6},new[]{8},new[]{10,12,9},new[]{1,2,3}};
        public static readonly string[] Pages={"Subventions","Accords d’aide","Reçus","Journal","Mandats","Influence","Prêts","Fonds","Pactes et interventions","Sanctions","Concessions","Dialogue","Aéroports"};
        // Fund mail can still open a dossier. Keep the two local Finance tabs above it.
        public static int Group(int tab){return tab==7?1:Array.FindIndex(Groups,g=>Array.IndexOf(g,tab)>=0);}
        public static int First(int group,Func<int,bool> pending,Func<int,bool> enabled){
            var choices=Groups[group];
            foreach(int id in choices)if(enabled(id) && pending(id))return id;
            return Array.Find(choices,i=>enabled(i));
        }
        static bool Available(DispatchItem item,Func<int,bool> enabled)=>
            item.Institutional?Agenda16.Enabled(item.Tab):enabled(Air31.Page(item));
        // The global envelope includes the Congress and Fund. Local tabs and portraits
        // only flag decisions that can be answered in a bilateral audience.
        internal static DispatchItem[] LocalQuestions(DispatchItem[] items)=>
            Array.FindAll(items,q=>!q.Institutional && q.RequiresAction && VisiblePages109.Tab(Air31.Page(q)));
        public static int Questions(Panel p,Func<int,bool> enabled){
            int count=Dispatches.For(p).Count(q=>Available(q,enabled));
            // Internal obligations use their own marker. Keep the menu useful when there is no mail.
            return count>0?count:(enabled(4)&&Actionable(p,4)?1:0) +
                (enabled(10) && Actionable(p,10)?1:0);
        }
        internal static int ReplyMail(Panel p,Func<int,bool> enabled,out int next,int partner=-1){
            // Only decisions use the shared shortcut. Notices stay in the desk.
            var mail=Dispatches.For(p,partner);
            next=InternalTask(p,enabled,mail,partner);
            return next>=0?0:mail.Count(q=>Available(q,enabled));
        }
        internal static int InternalTask(Panel p,Func<int,bool> enabled,DispatchItem[] items=null,int partner=-1){
            if(p==null || p.Revision<0)return -1;
            var mail=items??Dispatches.For(p,partner);
            if(mail.Any(q=>q.RequiresAction && Available(q,enabled)))return -1;
            if(enabled(4) && Actionable(p,4,mail,partner))return 4;
            if(enabled(10) && Actionable(p,10,mail,partner))return 10;
            return -1;
        }
        internal static string MandateContext(Government g){
            string reason=L.Report(g.Reason);
            string direction=g.Interim?L.T("Décisions reportées"):L.Report(g.Direction);
            if(String.IsNullOrEmpty(direction) || direction==L.T(Government.Aim(g.Policy)) || direction==reason)return reason;
            return String.IsNullOrEmpty(reason)?direction:reason+"   /   "+direction;
        }
        internal static int BuildIndex(Panel p,int partner=-1){
            if(p==null || p.Revision<0)return -1;
            return Array.FindIndex(p.Leases,l=>(partner<0 || l.Host==partner) && TradeWork.Construction(p,l));
        }
        public static bool Actionable(Panel p,int id,DispatchItem[] items=null,int partner=-1){
            if(p==null || p.Revision<0)return false;
            if(id==4)return partner<0 && p.Home!=null && p.Home.Pending && !p.Home.Interim;
            if(id==10 && BuildIndex(p,partner)>=0)return true;
            return (items??Dispatches.For(p,partner)).Any(q=>Air31.Page(q)==id && q.RequiresAction);
        }
    }
}
