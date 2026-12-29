using System;

namespace Concert {
    enum LeaseReturn { Closed, Deferred, Restored }
    sealed class LeaseLocator {
        readonly Lease original;
        readonly Site prospect;
        internal int Mode=>prospect==null?1:0;
        readonly int revision;
        readonly LetterTicket letter;
        readonly ReplyNote filed;
        long marked;
        bool returned;
        internal readonly int Tile;
        internal readonly Permit Seat;
        internal readonly bool Embassy;
        internal bool Closing=false,Centered=false,CancelRequested=false;

        internal LeaseLocator(Panel p,Lease a,Permit seat,long now,bool embassy=false,LetterTicket ticket=null,ReplyNote reply=null){
            Seat=seat;Tile=a?.Tile??-1;marked=now;
            Embassy=embassy;letter=ticket;filed=reply;
            if(p==null || !CanInspect(a,p.Turn) || a.Id<=0 || Tile<0 || a.Pool<0)return;
            revision=p.Revision;
            original=a.Copy();
            // An invalid selection must not become valid on a later refresh.
            if(Resolve(p,now)==null)original=null;
        }
        internal static bool CanInspect(Lease a,int turn)=>a!=null && (a.Active ||
            a.Built && a.Status==Phase.Expired && a.Start>=0 && a.Duration>0 && a.Through<turn);

        internal LeaseLocator(Panel p,Site site,Permit seat,long now,bool embassy=false){
            Seat=seat;Tile=site?.Tile??-1;marked=now;Embassy=embassy;
            if(p==null || site==null || Tile<0 || site.Pool<0 || !site.Eligible() && !site.Reusable())return;
            revision=p.Revision;
            prospect=site.Copy();
            if(CurrentSite(p)==null)prospect=null;
        }
        internal Site CurrentSite(Panel p){
            var s=prospect;
            if(s==null || Seat==null || !Seat.Shows(p) || p.Revision!=revision ||
                p.Who<0 || p.Who!=s.Operator || !EmbassyVisit.Known(p,s.Host) ||
                p.Sites==null || p.Leases==null)return null;
            foreach(var a in p.Leases)if(a==null || a.Tile==Tile && a.Active)return null;
            Site found=null;
            foreach(var f in p.Sites){
                if(f==null)return null;
                if(f.Tile!=Tile && f.Pool!=s.Pool)continue;
                if(found!=null || f.Tile!=Tile || f.Pool!=s.Pool || f.Host!=s.Host || f.Operator!=s.Operator ||
                    f.Resource!=s.Resource || f.Product!=s.Product || f.Built!=s.Built || f.Cost!=s.Cost ||
                    f.Quantity!=s.Quantity || f.Produced!=s.Produced || f.Transfer!=s.Transfer ||
                    f.HostTech!=s.HostTech || f.Merchant!=s.Merchant || !f.Eligible() && !f.Reusable())return null;
                found=f;
            }
            return found;
        }

        // The marker fades, but a player still studying the map can return to the offer.
        internal bool Marked(long now)=>now>=marked && now-marked<20000;
        internal Lease Resolve(Panel p,long now)=>Marked(now)?Current(p):null;
        internal void Center(long now){marked=now;Centered=true;}
        internal Lease Current(Panel p){
            if(original==null || Seat==null || !Seat.Shows(p) || p.Leases==null ||
                p.Who<0 || p.Who!=original.Host && p.Who!=original.Operator ||
                !EmbassyVisit.Known(p,original.Party(p.Who)))return null;
            Lease found=null;
            foreach(var a in p.Leases){
                if(a==null)return null;
                if(a.Id!=original.Id){
                    if(a.Tile==Tile && a.Active)return null;
                    continue;
                }
                if(found!=null || a.Status!=original.Status || a.Tile!=Tile || a.Host!=original.Host ||
                    a.Operator!=original.Operator || a.Pool!=original.Pool || a.Resource!=original.Resource ||
                    a.Product!=original.Product || a.Extension!=original.Extension || a.Author!=original.Author ||
                    a.HostOffer!=original.HostOffer || a.Origin!=original.Origin || a.Fee!=original.Fee ||
                    a.Price!=original.Price || a.Cost!=original.Cost || a.Share!=original.Share ||
                    a.Start!=original.Start || a.Duration!=original.Duration ||
                    a.ProposedPrice!=original.ProposedPrice || a.OfferedAt!=original.OfferedAt)return null;
                if(a.Status==Phase.Current && (a.Start<0 || a.Start>p.Turn || a.Through<p.Turn))return null;
                if(a.Status==Phase.Expired && (!CanInspect(a,p.Turn) || p.Revision!=revision))return null;
                if(a.Status==Phase.Waiting && (a.Built || a.Opened<0 || a.Opened>p.Turn || p.Turn-a.Opened>2 ||
                    p.Revision!=revision || a.Opened!=original.Opened || a.Countered!=original.Countered ||
                    a.Quantity!=original.Quantity || a.Transfer!=original.Transfer))return null;
                found=a;
            }
            if(found==null)return null;
            if(letter!=null){
                var item=letter.Resolve(p,false);
                if(item==null || item.Tab!=10 || item.IsAirport || item.Id!=found.Id ||
                    item.Other!=found.Party(p.Who) || p.Leases[item.Index]!=found)return null;
            }
            if(filed!=null && (filed.Tab!=10 || filed.Id!=found.Id || filed.Other!=found.Party(p.Who) ||
                filed.Page(p,out int mode)<0 || mode!=1))return null;
            return found;
        }
        internal LeaseReturn Return(Panel p,Func<Panel> published,Func<Panel,int,bool> visit,out int page){
            page=-1;
            var site=CurrentSite(p);
            var a=Current(p);
            if(returned || site==null && a==null || revision!=p.Revision)return LeaseReturn.Closed;
            if(published()==p && (!Embassy || visit(p,site!=null?site.Host:a.Party(p.Who)))){
                returned=true;
                page=site!=null?Array.IndexOf(p.Sites,site):Array.IndexOf(p.Leases,a);
                return LeaseReturn.Restored;
            }
            // A refresh may have raced the visit. Recheck visibility on the new panel
            // before retrying. Never repeat a successful request for an audience.
            var latest=published();
            if(latest==p || Current(latest)==null && CurrentSite(latest)==null || latest.Revision!=revision)return LeaseReturn.Closed;
            CancelRequested=true;
            return LeaseReturn.Deferred;
        }
    }
}
