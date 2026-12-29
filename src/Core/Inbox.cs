using System;
using System.Collections.Generic;
using System.Linq;
using Box=Concert.Access.Box;

namespace Concert {
    // Identify an offer rather than its position in a list that is sorted again on every change.
    sealed class LetterTicket {
        readonly string key;
        readonly int other,seat,generation,turn,revision;
        internal LetterTicket(Panel p,DispatchItem item){
            key=item.Key;other=item.Other;seat=p.Who;turn=p.Turn;generation=p.Generation;revision=p.Revision;
        }
        internal DispatchItem Resolve(Panel p,bool exact){
            if(p==null || seat!=p.Who || turn!=p.Turn || generation!=p.Generation || (exact && revision!=p.Revision))return null;
            return Dispatches.Mail(p).FirstOrDefault(q=>q.Other==other && q.Key==key);
        }
        // Every empire letter goes through the native audience, including the first click on the map.
        // A counteroffer from the Fund has no ruler. Its borrower is the local player.
        static bool FromFund(Panel p,DispatchItem item)=>item.Tab==7 && p.Institution>=0 &&
            item.Other==p.Institution && p.Dockets[item.Index].Borrower==p.Who;
        internal DispatchItem Open(Panel p,Func<Panel,int,bool> request){
            var item=Resolve(p,true);
            if(item==null || FromFund(p,item))return item;
            return EmbassyVisit.Known(p,other) && request!=null && request(p,other)?item:null;
        }
        internal bool Allows(Panel p,EmbassyVisit visit,int tab,int page,int bilateral,int? orderId){
            var item=Resolve(p,false);
            if(item==null || item.Tab!=tab || item.Index!=page || orderId.HasValue && item.Id!=orderId ||
                bilateral>=0 && bilateral!=other || visit==null || visit.Waiting)return false;
            return item.Institutional && visit.Target<0 || FromFund(p,item) || visit.Ready(p,other);
        }
        // The arrows page through the underlying register. Its order can differ from mail priority.
        internal static DispatchItem ForPage(Panel p,int tab,int page,int ruleMode,int partner=-1){
            if(tab!=1 && tab!=7 && !(tab==9 && ruleMode==1))return null;
            return Dispatches.For(p,partner).FirstOrDefault(q=>q.Tab==tab && q.Index==page && (tab!=9 || q.Mode==1));
        }
    }

    // Mouse down and up can straddle a rebuild, a change of priority or a moving notification rail.
    sealed class LetterPress {
        LetterTicket pressed;
        Box original;
        internal void Down(LetterTicket ticket,Box area){
            pressed=area.Valid?ticket:null;original=area;
        }
        internal void Cancel(){pressed=null;}
        internal DispatchItem Release(Panel p,LetterTicket current,Box area){
            var ticket=pressed;Cancel();
            if(ticket==null || current==null || original.X!=area.X || original.Y!=area.Y ||
                original.W!=area.W || original.H!=area.H)return null;
            var item=ticket.Resolve(p,true);
            var active=current.Resolve(p,true);
            return item!=null && active!=null && item.Key==active.Key && item.Other==active.Other?item:null;
        }
    }

    // Only the preview is timed. An actionable envelope has the same lifetime as the inbox.
    sealed class Inbox {
        int seat=-1,generation=-1;
        DispatchItem priority;
        HashSet<string> shown=new HashSet<string>();
        Queue<DispatchItem> waiting=new Queue<DispatchItem>();
        long remaining,previous=-1;
        readonly HashSet<string> signals121=new HashSet<string>();
        long tick121=-1,elapsed121;
        internal bool Signal121=>signals121.Count>0;
        internal bool Shine121=>signals121.Any(key=>key.EndsWith("!",StringComparison.Ordinal));
        internal float Lift121=>!Signal121 || Urgent>0 || elapsed121>=3200 ? 0 :
            (float)(2-2*Math.Cos(elapsed121*Math.PI/800));
        internal int Count{get;private set;}
        internal int Urgent{get;private set;}
        internal DispatchItem First{get;private set;}
        internal bool Preview=>remaining>0;
        internal void Read(){waiting.Clear();previous=-1;remaining=0;First=priority;}
        // A rendered row acknowledges only its own preview, never a decision.
        internal void ReadVisible(IEnumerable<DispatchItem> rows){
            if(rows==null)return;
            foreach(var item in rows)if(item.RequiresAction)signals121.Remove(Identity(item)+(item.Last==turn?"!":""));
            if(!Preview)return;
            var read=new HashSet<string>(rows.Select(Identity));
            if(waiting.Count>0)waiting=new Queue<DispatchItem>(waiting.Where(item=>!read.Contains(Identity(item))));
            if(read.Contains(Identity(First)))ReadFirst();
        }
        internal void ReadFirst(){
            if(waiting.Count>0)PreviewItem(waiting.Dequeue());
            else Read();
        }
        const int PreviewMs=7200;
        void PreviewItem(DispatchItem item){First=item;remaining=PreviewMs;previous=-1;}
        int turn=-1;
        static string Identity(DispatchItem item)=>item.Key+"/"+item.Other;
        internal void Sync(Panel p){
            bool initial=p==null || p.Revision<0 || p.Who!=seat || p.Generation!=generation;
            if(initial){
                signals121.Clear();shown.Clear();Count=Urgent=0;priority=null;Read();
                seat=generation=turn=-1;
                if(p==null || p.Revision<0)return;
                seat=p.Who;generation=p.Generation;
            }
            // Timed previews never carry a ticket or an index across a turn.
            bool sameTurn=turn==p.Turn;
            if(!sameTurn){Read();turn=p.Turn;}
            // Informational rows belong to the desk, never to the map or its reminder queue.
            var items=Dispatches.For(p);
            Count=items.Length;Urgent=0;
            var seen=new HashSet<string>();
            var pending=new HashSet<string>(waiting.Select(Identity));
            var losses=new Queue<DispatchItem>();
            var arrivals=new List<DispatchItem>();
            DispatchItem summary=null,retained=null;
            foreach(var item in items){
                bool last=item.Last==p.Turn;
                if(last)Urgent++;
                string key=Identity(item),id=key+(last?"!":"");
                if(!seen.Add(id))continue;
                bool fresh=!shown.Contains(id);
                if(fresh){signals121.Add(id);elapsed121=0;tick121=-1;}
                if(Preview && First.Key==item.Key && First.Other==item.Other)retained=item;
                if(item.IsRuling){
                    if(fresh || pending.Contains(key))losses.Enqueue(item);
                }else if(!initial && (!last || pending.Contains(key))){
                    // The dispatch list is already ordered by deadline, then ID.
                    // Keep an interrupted reminder but never expand a grouped deadline into a new queue.
                    if(fresh || pending.Contains(key))arrivals.Add(item);
                }else if(fresh && summary==null)summary=item;
            }
            // Retain acknowledgements across a transient loss of contact within
            // this turn, but keep only current items when the turn changes.
            signals121.IntersectWith(seen);
            if(sameTurn)shown.UnionWith(seen);else shown=seen;
            priority=items.FirstOrDefault();
            bool keepLoss=retained!=null && retained.IsRuling;
            bool interrupt=losses.Count>0;
            bool reminder=summary!=null;
            waiting=losses;
            // Both a verdict and a deadline reminder can replace a card before the map is visible.
            if((interrupt || reminder) && !keepLoss && retained!=null && retained!=summary && remaining==PreviewMs)
                waiting.Enqueue(retained);
            foreach(var item in arrivals)waiting.Enqueue(item);
            if(keepLoss)First=retained;
            else if(interrupt)ReadFirst();
            // The initial snapshot and last-turn reminders stay grouped.
            else if(reminder)PreviewItem(summary);
            else if(retained!=null)First=retained;
            else if(waiting.Count>0)ReadFirst();
            else Read();
        }
        internal void Presented(long ms,bool showingCard){
            if(tick121>=0 && ms>=tick121)elapsed121+=Math.Min(ms-tick121,250);
            tick121=ms;
            if(!showingCard || !Preview){previous=-1;return;}
            if(previous>=0 && ms>=previous)remaining=Math.Max(0,remaining-Math.Min(ms-previous,250));
            if(!Preview){ReadFirst();return;}
            previous=ms;
        }
    }

    // Local, bounded diagnostics. No player names, control text, paths or cursor positions.
    sealed class MailTrace {
        string last;
        int pending,urgent;
        long sent;
        Box target,obstacle;
        string kind;
        internal void Clear(){last=null;ResetArea();}
        internal void ResetArea(){target=obstacle=default;kind=null;}
        internal void Occupied(Box wanted,Box by,string category){
            if(target.Valid || !wanted.Valid)return;
            target=wanted;obstacle=by;kind=category;
        }
        internal static string Cause(bool map,bool changing,bool diplomacy,bool modal,bool paused,bool full,bool video,bool help,bool tools){
            if(video)return "vidéo";
            if(help)return "aide";
            if(!tools)return "GUI Tools";
            if(changing)return "changement de partenaire";
            if(modal)return "fenêtre modale";
            if(paused)return "pause";
            if(diplomacy)return "diplomatie";
            if(full)return "plein écran";
            if(!map)return "carte absente";
            return null;
        }
        static string Rect(Box r)=>r.Valid?
            (int)r.X+","+(int)r.Y+" "+(int)r.W+"×"+(int)r.H:"indisponible";
        internal string Event(long now,string state,int count,int due,bool geometry=false){
            if(last!=null && (last==state && pending==count && urgent==due || now>=sent && now-sent<1600))return null;
            last=state;sent=now;pending=count;urgent=due;
            string detail=geometry?(target.Valid?" • zone "+Rect(target)+" • "+kind+" "+Rect(obstacle):" • hors cadre"):"";
            return state+" • "+count+" • urgentes "+due+detail;
        }
    }

    // One geometry for the host's UILabel and the fallback. Keep the seal outside the drag region.
    static class PaperHead {
        internal static readonly Box Cash=new Box(22,23,229,24), Title=new Box(260,5,384,42), Mail=new Box(657,8,47,37);
        internal static Box Turn(bool embassy)=>new Box(713,10,embassy?167:134,31);
    }

    static class OperatorPin {
        internal static bool Visible(Panel p,Lease a,int tile,int owner){
            if(p==null || a==null || tile<0 || owner<0 || a.Host!=owner || a.Tile!=tile ||
               a.Operator<0 || a.Operator==owner || (p.Who!=a.Host && p.Who!=a.Operator) ||
               !Dispatches.Producing(a,p.Turn))return false;
            int other=p.Who==owner?a.Operator:owner;
            return p.Links.Any(l=>l.Empire==other);
        }
        internal static Box Join(Box a,Box b){
            if(!a.Valid)return b;
            if(!b.Valid)return a;
            float x=Math.Min(a.X,b.X),y=Math.Min(a.Y,b.Y);
            return new Box(x,y,Math.Max(a.Right,b.Right)-x,Math.Max(a.Bottom,b.Bottom)-y);
        }
    }
    static class MailSpace {
        // Only a structural map catchment covering the entire viewport is a background.
        // All of its descendants are still checked separately.
        internal static bool MapSurface(Box view,Box box,bool structural){
            return structural && view.Valid && box.Valid && box.Contains(view);
        }
        static Box Find(Box view,Func<Box,bool> free,params Box[] places){
            foreach(var r in places)if(r.Valid && view.Contains(r) && free(r))return r;
            return default;
        }
        // Réserver le débordement du signal sans agrandir la cible du clic.
        internal static Box Signal(Box r)=>new Box(r.X-4,r.Y-13,r.W+8,r.H+17);

        // Le chevron et les boutons sont parfois chargés avant le contenu du ruban.
        // Un parent pleine page ne délimite pas le ruban.
        internal static Box Rail(Box view,Box fold,Box rail){
            bool local=view.Intersects(rail) && rail.Y>=view.Y+view.H*.5f;
            if(!view.Intersects(fold) || fold.Y<view.Y+view.H*.5f)return local?rail:default;
            float x=local?Math.Min(fold.X,rail.X):fold.X;
            float y=local?Math.Min(fold.Y,rail.Y):fold.Y;
            return new Box(x,y,view.Right-x,view.Bottom-y);
        }
        internal static Box Envelope(Box view,Box fold,Box strip,Func<Box,bool> free){
            if(!view.Valid || view.W<680 || view.H<420)return default;
            const int w=56,h=42;
            float top=strip.Valid?Math.Max(view.Y+115,strip.Bottom+9):view.Y+119;
            // La longueur du ruban change, son bord supérieur reste le repère.
            float y=fold.Valid?Math.Min(view.Bottom-143,fold.Y-12-h):view.Bottom-143;
            return Find(view,free,
                new Box(view.X+view.W*.745f-w/2,y,w,h),
                fold.Valid?new Box(fold.X-w-9,fold.Y+(fold.H-h)/2,w,h):default,
                fold.Valid?new Box(fold.X+(fold.W-w)/2,fold.Y-9-h,w,h):default,
                new Box(view.X+view.W*.745f-w/2,view.Bottom-76,w,h),
                new Box(view.X+view.W*.5f-w/2,top,w,h),
                new Box(view.X+view.W*.27f-w/2,view.Y+24,w,h),
                new Box(view.X+view.W*.24f,view.Bottom-76,w,h),
                new Box(view.X+view.W*.24f,view.Bottom-143,w,h),
                new Box(view.X+view.W*.73f,view.Bottom-143,w,h),
                new Box(view.X+view.W*.36f,top+9,w,h),
                new Box(view.X+view.W*.62f,top+9,w,h));
        }
        internal static Box Card(Box view,Box press,Func<Box,bool> free){
            if(!press.Valid || !view.Contains(press))return default;
            const int w=306,h=88,gap=8;
            float x=Math.Max(view.X+6,Math.Min(press.X+(press.W-w)/2,view.Right-w-6));
            float y=Math.Max(view.Y+6,Math.Min(press.Y+(press.H-h)/2,view.Bottom-h-6));
            // The notification rail extends above its own fold button. Keep the
            // pointer over the envelope and try a higher card before moving sideways.
            bool bottom=press.H>=40 && press.W>=50 && press.Bottom>=view.Bottom-60;
            float clearY=press.Y-h-32;
            int above=press.W==56 && press.H==42?17:gap;
            return Find(view,free,new Box(x,press.Y-above-h,w,h),
                bottom?new Box(x,clearY,w,h):default,
                bottom?new Box(press.Right+gap-w,clearY,w,h):default,
                bottom?new Box(press.X-gap,clearY,w,h):default,
                new Box(x,press.Bottom+gap,w,h),
                new Box(press.X-gap-w,y,w,h),new Box(press.Right+gap,y,w,h),
                new Box(press.Right+gap,press.Bottom-h,w,h),new Box(press.X-gap-w,press.Bottom-h,w,h),
                new Box(press.Right+gap,press.Y,w,h),new Box(press.X-gap-w,press.Y,w,h));
        }
        internal static Box Site(Box view,Box pin,Func<Box,bool> free){
            const int edge=23,gap=4;
            if(!pin.Valid)return default;
            return Find(view,free,new Box(pin.Right+gap,pin.Y,edge,edge),new Box(pin.X-edge-gap,pin.Y,edge,edge),
                new Box(pin.X+(pin.W-edge)/2,pin.Y-edge-gap,edge,edge),
                new Box(pin.X+(pin.W-edge)/2,pin.Bottom+gap,edge,edge),
                new Box(pin.Right+gap,pin.Bottom-edge,edge,edge),new Box(pin.X-edge-gap,pin.Bottom-edge,edge,edge));
        }
    }
    // Keep an absolute location while the native rail slides. After an obstruction,
    // give the next free rectangle a full HUD inventory cycle before it can take a click.
    sealed class MailAnchor {
        const int SettleMs=240;
        Box screen,slot;
        int width,height;
        bool visible;
        long since=-1;
        internal void Hide(){visible=false;since=-1;}
        internal void Reset(){Hide();slot=screen=default;}
        internal bool Matches(Box view,int w,int h)=>width==w && height==h &&
            screen.X==view.X && screen.Y==view.Y && screen.W==view.W && screen.H==view.H;
        internal Box Locate(Box view,int w,int h,Box fold,Box strip,Func<Box,bool> free,long now){
            if(!Matches(view,w,h)){
                Reset();screen=view;width=w;height=h;
            }
            if(!view.Valid || w<=0 || h<=0){Reset();return default;}
            // Garder le créneau libre, même après repli. Tout déplacement
            // impose une nouvelle stabilisation et annule l'appui dans ShowMail.
            if(!slot.Valid || !view.Contains(slot) || !free(slot)){
                Hide();
                slot=MailSpace.Envelope(view,fold,strip,free);
                if(!slot.Valid)return default;
            }
            if(!visible){
                if(since<0 || now<since)since=now;
                if(now-since<SettleMs)return default;
                visible=true;
            }
            return slot;
        }
    }
}
