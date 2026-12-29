using System;

namespace Concert {
    enum AirReturn { Closed, Deferred, Restored }
    // The same map interaction can suspend a draft or display a received offer.
    sealed partial class AirPick {
        readonly AirportDraft original;
        readonly int revision,opened,duration,hostPercent,respondent;
        internal readonly AirPlot Site;
        internal readonly Permit Seat;
        internal readonly int Section,Page,Selected;
        internal readonly long Started;
        internal readonly bool Embassy;
        internal readonly bool Inspecting;
        internal readonly int Partner,ProjectId;
        internal readonly LetterTicket Letter;
        internal bool Closing=false,Centered=false,CancelRequested=false;
        internal AirPlot Preview;
        AirPlot pressed;

        AirPick(Panel p,Permit seat,int section,int page,int selected,bool embassy,long now){
            Seat=seat;revision=p.Revision;
            Section=section;Page=page;Selected=selected;Embassy=embassy;Started=now;
        }
        internal AirPick(Panel p,AirportDraft draft,Permit seat,int section,int page,int selected,bool embassy,long now)
            :this(p,seat,section,page,selected,embassy,now){
            original=draft;Site=draft.Selected.Copy();Partner=Site.Host;
        }
        internal AirPick(Panel p,AirProject project,Permit seat,int section,int page,int selected,bool embassy,long now,
            LetterTicket letter=null):this(p,seat,section,page,selected,embassy,now){
            Inspecting=true;Partner=project.Partner(p.Who);ProjectId=project.Id;Letter=letter;
            respondent=project.Respondent;opened=project.Opened;duration=project.Duration;hostPercent=project.HostPercent;
            Site=new AirPlot{Host=project.Host,Guest=project.Guest,City=project.City,Center=project.Center,
                Tile=project.Tile,Name=project.Name,Cost=project.Cost,Supply=project.Supply};
        }
        internal static bool SameQuote(AirPlot a,AirPlot b)=>a!=null && a.SameQuote(b);
        internal bool Current(Panel p,AirportDraft draft){
            if(Seat==null || !Seat.Shows(p) || revision!=p.Revision || !EmbassyVisit.Known(p,Partner))return false;
            if(Contrat!=null)return Contrat.Actuel(p);
            if(!Inspecting)return p.AirSkilled && p.Who==Site.Guest && original==draft && SameQuote(Site,draft.Selected);

            // The host may lack construction technology. The received quote, not
            // the host's catalogue of buildable plots, identifies the site.
            if(ProjectId<=0 || p.AirProjects==null || !Site.ValidQuote || Site.Tile<0 || Site.Center<0 ||
                Site.Tile==Site.Center || opened<0 || !AirProject.Terms(Site.Cost,hostPercent,duration))return false;
            var a=Array.Find(p.AirProjects,x=>x!=null && x.Id==ProjectId);
            if(a==null || !a.Pending(p.Turn) || a.Key!=0 || (p.Who!=a.Host && p.Who!=a.Guest) || a.Partner(p.Who)!=Partner ||
                !a.SameSite(Site) || a.Name!=Site.Name || a.Opened!=opened || a.Respondent!=respondent ||
                a.Duration!=duration || a.HostPercent!=hostPercent)return false;
            if(Letter==null)return true;
            var item=Letter.Resolve(p,false);
            return item!=null && item.IsProject && item.Id==ProjectId && item.Other==Partner;
        }

        internal void Press(Panel p,AirPlot here,Access.Gesture gesture,long now){
            gesture.Cancel();pressed=null;
            if(Inspecting || !SameQuote(Preview,here))return;
            pressed=here.Copy();
            gesture.Begin(p.Generation,p.Turn,Section,Page,Site.Host,here.Tile,here.Cost,"air-map",p.Revision,p,now);
        }
        internal bool Release(Panel p,AirPlot here,Access.Gesture gesture){
            bool same=!Inspecting && SameQuote(pressed,here) && SameQuote(Preview,here);
            pressed=null;
            if(!same){gesture.Cancel();return false;}
            return gesture.End(p.Generation,p.Turn,Section,Page,Site.Host,here.Tile,here.Cost,"air-map",p.Revision,p);
        }
        internal AirReturn ReturnToOffer(Panel p,Func<Panel> published,Func<Panel,int,bool> visit){
            if(!Inspecting)return AirReturn.Closed;
            var latest=published();
            if(latest==p){
                // A successful visit must never be replayed, even if a new panel arrived.
                if(Finish(p,null,null,visit,null))return AirReturn.Restored;
                latest=published();
                if(latest==p)return AirReturn.Closed;
            }
            if(!Current(latest,null))return AirReturn.Closed;
            CancelRequested=true; // Update rechecks the native context on the next frame.
            return AirReturn.Deferred;
        }
        internal bool Finish(Panel p,AirportDraft draft,AirPlot choice,Func<Panel,int,bool> visit,Action<AirPlot> pick){
            if(!Current(p,draft))return false;
            if(Inspecting)return choice==null && (!Embassy || visit(p,Partner));
            bool Offered(AirPlot site)=>Array.Exists(p.AirPlots,a=>SameQuote(a,site) && a.Valid && a.Visible && a.Skilled);
            if(!Offered(Site) || choice!=null && (!AirportDraft.SameCity(Site,choice) || !Offered(choice)))return false;
            if(Embassy && !visit(p,Partner))return false;
            if(choice!=null)pick(choice);
            return true;
        }
    }
}
