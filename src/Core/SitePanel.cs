using System;
using System.Linq;
namespace Concert {
    sealed partial class Order {
        public int Share=0,Price=0;
    }
    sealed partial class Panel {
        public Lease[] Leases=new Lease[0];
        public Site[] Sites=new Site[0];
        internal int MineDelay;
        internal int MineRetry(Site site,int fee,int length,int share,int price)=>
            site.RetryTurn(Leases,Turn,MineDelay,fee,length,share,price);
    }
    sealed partial class Council {
        void ShowMines(Panel p){
            p.MineDelay=MineDelay;
            p.Leases=S.Leases.Where(l=>l.Operator==p.Who || l.Host==p.Who).OrderByDescending(l=>l.Active).ThenByDescending(l=>l.Id)
                .Select(l=>{
                    var view=l.Copy();
                    view.Dismiss();
                    if(l.Active && !l.Built){
                        var f=W.Fields?.Read(l);
                        if(l.Status==Phase.Waiting && l.Respondent==p.Who ||
                            l.Status==Phase.Current && l.Operator==p.Who)
                            view.Blocage139=VerifierChantier139(l,f,p.Who);
                        view.SolIncertain36=f!=null && !f.Occupation36.HasValue;
                        if(MineOccupee36(l,f)){
                            view.Status=Phase.Expired;
                            view.Reason=MotifOccupation36;
                        }else if(ObsoleteMineOffer(l,f)){
                            view.Status=Phase.Expired;
                            view.Reason=MineTrade;
                        }else if(l.Status==Phase.Waiting){
                            if(l.Well)view.Transfer=ValidLicence(l,f,1);
                            view.TermsChanged=!Authorized(l) || !Viable(l,f) || l.Price>0 && !view.Transfer;
                        }
                    }
                    return view;
                }).ToArray();
            if(W.Fields==null)return;
            p.Sites=W.Fields.Explore(p.Who).Where(CanContract).Select(f=>{
                var site=f.Copy();site.Quantity=f.OfferQuantity;return site;
            }).ToArray();
        }
        bool MineOrder(Order o){
            if(o.Action==Act.ProposeMine){
                if(o.ExpectedTile>=0 && (W.Fields==null || !W.Fields.Explore(o.Who).Any(f=>f.Operator==o.Who && f.Host==o.Other &&
                    f.Pool==o.Id && f.Tile==o.ExpectedTile && f.Resource==o.ExpectedResource && f.OfferQuantity==o.ExpectedQuantity && f.Cost==o.Estimate)))return false;
                return ProposeMine(o.Who,o.Other,o.Id,o.Amount,o.Periods,o.Share,o.Price)!=null;
            }
            var a=S.Leases.Find(l=>l.Id==o.Id);
            if(a==null || !((a.Host==o.Other && a.Operator==o.Who) || (a.Operator==o.Other && a.Host==o.Who)))return false;
            if(!o.ConformeMine139(a))return Refus139(o,BlocageMine139.Perime);
            switch(o.Action){
                case Act.AcceptMine:case Act.DeclineMine:return (o.Action!=Act.DeclineMine && o.Price!=a.Price)
                    ?Refus139(o,BlocageMine139.Perime):MineAnswer(o.Who,o.Id,o.Action==Act.AcceptMine,o);
                case Act.CounterMine:return MineCounter(o.Who,o.Id,o.Amount,o.Share,o.Price);
                case Act.BuildMine:return OpenMine(o.Who,o.Id,o);
                case Act.PauseMine:case Act.ResumeMine:return PauseMine(o.Who,o.Id,o.Action==Act.PauseMine);
                case Act.EndMine:return EndMine(o.Who,o.Id);
                default:return false;
            }
        }
    }
}

namespace Concert {
    enum BlocageMine139 { Aucun, Releve, Site, Relations, Licence, Fonds, Indisponible, Paiement, Chantier, Perime }

    sealed partial class Lease {
        [Newtonsoft.Json.JsonIgnore] internal BlocageMine139 Blocage139;
    }
    sealed partial class Order {
        internal BlocageMine139 Blocage139;
        Lease mine139;
        bool ReponseMine139=>Action==Act.AcceptMine || Action==Act.DeclineMine ||
            Action==Act.CounterMine || Action==Act.BuildMine;
        internal bool FigerMine139(Panel vue){
            if(!ReponseMine139)return true;
            return FigerMine139(System.Array.Find(vue.Leases,l=>l.Id==Id));
        }
        internal bool FigerMine139(Lease offre){
            if(offre==null || offre.Id!=Id || offre.Party(Who)!=Other)return false;
            if(mine139==null)mine139=offre.Copy();
            return ConformeMine139(offre);
        }
        // Un même numéro peut avoir reçu une nouvelle réponse pendant ce tour.
        // La copie ne sert qu’à confronter les termes, jamais à exécuter l’ordre.
        internal bool ConformeMine139(Lease a){
            if(!ReponseMine139)return true;
            var b=mine139;
            return b!=null && b.Id==a.Id && b.Operator==a.Operator && b.Host==a.Host &&
                b.Tile==a.Tile && b.Pool==a.Pool && b.Resource==a.Resource && b.Quantity==a.Quantity &&
                b.Cost==a.Cost && b.Fee==a.Fee && b.Duration==a.Duration && b.Share==a.Share && b.Price==a.Price &&
                b.Opened==a.Opened && b.Start==a.Start && b.Status==a.Status && b.Built==a.Built &&
                b.Countered==a.Countered && b.HostOffer==a.HostOffer && b.Origin==a.Origin && b.Reopened==a.Reopened;
        }
    }
}
