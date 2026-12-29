using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
namespace Concert {
    interface IFields {
        IEnumerable<Site> Explore(int who);
        Site Read(Lease a);
        bool Build(Site s);
        bool Allocate(Lease a,int held,int due);
    }
    sealed class Site {
        internal ulong Settlement117=0;
        internal bool Settling117=false;
        internal bool? Occupation36=false;
        public int Pool,Tile,Host,Operator,Resource,Quantity,Cost,Produced;
        public string Product;
        public bool Transfer=false;
        public bool Seen,Permit,Skilled,HostTech=false,Merchant=false,Built=false;
        public bool Eligible(){return Occupation36==false && !Settling117 && Seen && Permit && Skilled && !Built && Produced==0 && Quantity>0 && Cost>0 && Cost<=Ledger.Limit;}
        internal bool Reusable()=>Occupation36==false && Seen && Skilled && Built && !HostTech && Produced>0 && Quantity>0 && Cost==0;
        internal int OfferQuantity=>Built?Produced:Quantity;
        public Site Copy(){return (Site)MemberwiseClone();}
        internal int RetryTurn(IEnumerable<Lease> history,int turn,int delay,int fee,int length,int share,int price){
            int next=turn;
            foreach(var a in history){
                // Older journals also used "Fin des droits" for unanswered offers.
                if(a.Opened<=turn-delay || a.Status!=Phase.Expired || a.Built || a.Origin!=0 && !a.Reopened || a.Start>=0 ||
                    (a.Reason!="Offre expirée" && a.Reason!="Fin des droits") ||
                    !a.Same(this) || a.Cost!=Cost || a.Quantity!=OfferQuantity || a.Fee!=fee || a.Duration!=length ||
                    a.Share!=share || a.Price!=price)continue;
                next=Math.Max(next,a.Opened+delay);
            }
            return next;
        }
    }
    sealed partial class Lease {
        public int Id,Pool,Tile,Operator,Host,Resource,Cost,Fee,Share,Opened,Start=-1,Duration,Last=-1,Output,Shipped,Rounds,Quantity,Due;
        public bool Built,Paused,Countered;
        [JsonIgnore] internal bool TermsChanged;
        public string Product,Reason;
        public Phase Status;
        [JsonIgnore] public int Respondent {get{return Countered!=HostOffer?Operator:Host;}}
        [JsonIgnore] public bool Active {get{return Status==Phase.Current || Status==Phase.Waiting;}}
        public Lease Copy(){return (Lease)MemberwiseClone();}
        internal bool Same(Site f){return f!=null && f.Host==Host && f.Tile==Tile && f.Pool==Pool && f.Operator==Operator && f.Resource==Resource;}
    }
    sealed partial class Records {
        public List<Lease> Leases=new List<Lease>();
        void CheckMines(){
            if(Camps117==null || Camps117.Any(x=>x.Key==0 || x.Value< -1 || x.Value>Turn))
                throw new InvalidDataException("Date de fondation incohérente");
            if(Leases==null || Leases.Any(a=>a==null) || Leases.GroupBy(a=>a.Id).Any(g=>g.Count()!=1) ||
               Leases.Where(l=>l.Active).GroupBy(l=>l.Tile).Any(g=>g.Count()>1))throw new InvalidDataException("Concessions en double");
            var log=Cash.Entries.ToLookup(r=>r.Id);
            if(Cash.Entries.Any(e=>e.Id.StartsWith("oil-",StringComparison.Ordinal) && !Leases.Any(l=>"oil-"+l.Id==e.Id)))
                throw new InvalidDataException("Cession sans contrat");
            foreach(var a in Leases){
                CheckOil(a,log);
                CheckReuse(a,log);
                var works=log["mine-"+a.Id];
                var refunds=log["refund-"+a.Id];
                // Works are unique for the whole contract, not just for a single turn.
                if(works.Count()>1 || refunds.Count()>1 ||
                   works.Any(r=>r.From!=a.Operator || r.To!=a.Host || r.Amount!=a.Cost || r.Turn<a.Opened) ||
                   refunds.Any(r=>r.From!=a.Host || r.To!=a.Operator || r.Amount!=a.Cost ||
                       a.Built || a.Status!=Phase.Ended || !works.Any(w=>w.Turn==r.Turn)) ||
                   !a.Built && works.Any() && !refunds.Any())
                    throw new InvalidDataException("Règlement du chantier incohérent");
                if(a.Id<=0 || a.Id>Serial || a.Host<0 || a.Operator<0 || a.Host>=Count || a.Operator>=Count || a.Operator==a.Host ||
                   !Enum.IsDefined(typeof(Phase),a.Status) || a.Resource<0 || a.Resource>=64 || a.Tile<0 || a.Pool<0 ||
                   a.Fee<0 || a.Fee>100000 || a.Share<25 || a.Share>100 || a.Share%25!=0 || a.Duration<2 || a.Duration>60 ||
                   (a.Origin==0 && a.Cost<1) || a.Cost>Ledger.Limit || a.Opened<0 || a.Opened>Turn || a.Start>Turn || a.Last>Turn ||
                   a.Output<0 || a.Shipped<0 || a.Shipped>a.Output || a.Rounds<0 || a.Rounds>a.Duration ||
                   a.Due<0 || a.Due>a.Quantity || a.Quantity<0 || a.Product==null || a.Reason==null ||
                   (a.Built && (a.Status==Phase.Waiting || a.Origin==0 && !works.Any())) ||
                   a.Status==Phase.Current && a.Start<0 ||
                   log["roy-"+a.Id].Count()!=(a.Fee==0?0:a.Rounds) ||
                   log["roy-"+a.Id].Any(r=>r.From!=a.Operator || r.To!=a.Host || r.Amount!=a.Fee))
                    throw new InvalidDataException("Convention minière incohérente");
            }
        }
    }

    sealed partial class Council {
        partial void TradeBarrier(int buyer,int seller,int resource,ref bool blocked);
        internal bool BlockedTrade(int buyer,int seller,int resource){
            bool blocked=false;
            TradeBarrier(buyer,seller,resource,ref blocked);
            return blocked;
        }
        // Even at the fastest speed, leave a full turn after the three-turn response period.
        int MineDelay=>Math.Max(5,Duration(8));
        bool CanContract(Site f){
            if(f!=null && Sanction(f.Operator,f.Host)>=2)return false;
            return f!=null && !f.Settling117 && !S.Priority117(f.Settlement117,W.Turn) &&
                (f.Eligible() || ReusableOrigin(f)!=0) && W.AtPeace(f.Operator,f.Host) && !BlockedTrade(f.Operator,f.Host,f.Resource) &&
                !S.Leases.Any(l=>l.Tile==f.Tile && (l.Active || l.Opened==W.Turn));
        }
        public Lease ProposeMine(int who,int host,int pool,int fee,int length,int share,int price=0){
            return ProposeMine(who,host,pool,fee,length,share,price,null);
        }
        // La prospection automatique a déjà identifié ce gisement. Les ordres
        // du joueur le recherchent ici. Read et Viable confirment les deux voies.
        Lease ProposeMine(int who,int host,int pool,int fee,int length,int share,int price,Site candidat){
            if(!Rules109.Enabled(Modules109.Mines))return null;
            if(W.Fields==null || S.Serial==int.MaxValue || S.Turn!=W.Turn || !S.Unchanged(S.CashSequence) || !W.AtPeace(who,host) ||
                fee<0 || fee>100000 || length<2 || length>60 || share<25 || share>100 || share%25!=0)return null;
            var f=candidat??W.Fields.Explore(who).FirstOrDefault(s=>s!=null && s.Operator==who && s.Host==host && s.Pool==pool);
            if(f==null || f.Operator!=who || f.Host!=host || f.Pool!=pool)return null;
            if(!CanContract(f) || !CanPrice(f,price) || f.RetryTurn(S.Leases,W.Turn,MineDelay,fee,length,share,price)>W.Turn ||
                (f.Cost+(long)fee+Promised(who)+MinePledged117(who))*1000L>W.Bank.Raw(who))return null;
            var a=new Lease{Pool=f.Pool,Host=host,Operator=who,Tile=f.Tile,Resource=f.Resource,
                Cost=f.Cost,Product=f.Product,Quantity=f.OfferQuantity,Price=price,Share=share,Fee=fee,Opened=W.Turn,Duration=length,
                Origin=ReusableOrigin(f),Reopened=f.Built,Reason="En attente de l’hôte"};
            // Explore may still describe a site from the beginning of this simulation step.
            var current=W.Fields.Read(a);
            if(!Viable(a,current) || !ValidLicence(a,current,price))return null;
            a.Id=++S.Serial;
            if(price>0 || a.Reopened)S.Format=3;
            S.Leases.Add(a);
            S.Note(who,host,"Concession n° "+a.Id+" • "+a.Product+(a.Reopened?"":" • chantier "+a.Cost)+" • "+fee+" par tour produit • "+share+" % à l’exploitant");
            return a;
        }
        void MineState(Lease a,Phase status,string reason){
            if(a.Status!=status || a.Reason!=reason)S.Note(a.Operator,a.Host,"Mine n° "+a.Id+" • "+reason);
            a.Status=status;a.Reason=reason;
            if(!a.Active){
                if(a.Built)CheckFormerSite(a);
                a.Dismiss();
                if(a.Price>0 && a.Licence==AccessRight.None)a.Licence=AccessRight.Interrupted;
            }
        }
        bool Authorized(Lease a){
            return W.Fields!=null && W.AtPeace(a.Operator,a.Host) && W.Turn==S.Turn && S.Unchanged(S.CashSequence);
        }
        bool Viable(Lease a,Site f){
            if(Sanction(a.Operator,a.Host)>=2)return false;
            return a.Same(f) && f.Skilled && f.Seen && !BlockedTrade(a.Operator,a.Host,a.Resource) &&
                (a.Built?f.Built:!f.Settling117 && !S.Priority117(f.Settlement117,W.Turn) && f.Cost==a.Cost && f.OfferQuantity==a.Quantity &&
                    (a.Reopened?a.Origin!=0 && ReusableOrigin(f)==a.Origin:a.Origin==0 && f.Eligible()));
        }
        public bool MineCounter(int who,int id,int fee,int share,int price=-1){
            var a=S.Leases.Find(x=>x.Id==id);
            if(a==null || a.Respondent!=who || !Authorized(a) || a.Status!=Phase.Waiting || a.Countered ||
               fee<0 || fee>100000 || share<25 || share>100 || share%25!=0 || W.Turn>=a.Opened+3)return false;
            var field=W.Fields.Read(a);
            if(!Viable(a,field) || price< -1 || !ValidLicence(a,field,a.Price) ||
                price>=0 && price!=a.Price && !ValidLicence(a,field,price))return false;
            if(!Commerce136.Modifie(a,fee,share,price))return false;
            if(price>=0)a.Price=price;
            if(a.Price>0)S.Format=3;
            a.Countered=true;a.Fee=fee;a.Share=share;a.Opened=W.Turn;
            MineState(a,Phase.Waiting,"Contre-offre • "+fee+" et "+share+" % à l’exploitant");
            return true;
        }
        // Même contrôle dans la projection et à la signature. Aucun montant ni
        // motif diplomatique privé de l’autre partie ne quitte le moteur.
        BlocageMine139 VerifierChantier139(Lease a,Site f,int siege){
            bool signature=a.Status==Phase.Waiting;
            int who=a.Operator;
            if(a.Built || W.Turn!=S.Turn || (signature ? W.Turn>=a.Opened+3 :
                a.Status!=Phase.Current || a.Origin!=0 || W.Turn>=a.Start+a.Duration))return BlocageMine139.Perime;
            if(!W.AtPeace(who,a.Host) || Sanction(who,a.Host)>=2 || BlockedTrade(who,a.Host,a.Resource))
                return BlocageMine139.Relations;
            if(f==null || !f.Seen || !f.Occupation36.HasValue)return BlocageMine139.Releve;
            if(!Viable(a,f) || a.Origin!=0 && !a.Reopened || f.OfferQuantity!=a.Quantity)
                return BlocageMine139.Site;
            if(!ValidLicence(a,f,a.Price))return BlocageMine139.Licence;
            if(!S.Unchanged(S.CashSequence) || S.Cash.Entries.Any(e=>e.Id=="mine-"+a.Id))
                return BlocageMine139.Paiement;
            int soldeHote=W.Bank.Raw(a.Host);
            if(signature && AvoidMinePartner(a.Host,who) || !a.Reopened && soldeHote<0 ||
                soldeHote+(a.Cost+(long)a.Fee)*1000L>int.MaxValue)
                return BlocageMine139.Indisponible;
            if(W.Bank.Raw(who)<(a.Cost+(long)a.Fee+Promised(who)+MinePledged117(who,a.Id))*1000L)
                return siege==who?BlocageMine139.Fonds:BlocageMine139.Indisponible;
            if(!W.Countries[who].Human && (Raising(who) || MarketDebt(who) ||
               Gov(who).Crisis && W.Bank.Raw(who)<a.Fee*3000L))return BlocageMine139.Indisponible;
            return BlocageMine139.Aucun;
        }
        static bool Refus139(Order ordre,BlocageMine139 raison){
            if(ordre!=null)ordre.Blocage139=raison;
            return false;
        }
        public bool MineAnswer(int who,int id,bool agree,Order ordre=null){
            var a=S.Leases.Find(x=>x.Id==id);
            if(a==null || a.Status!=Phase.Waiting || a.Respondent!=who || W.Turn!=S.Turn || W.Turn>=a.Opened+3)
                return Refus139(ordre,BlocageMine139.Perime);
            if(!W.AtPeace(a.Operator,a.Host))return Refus139(ordre,BlocageMine139.Relations);
            if(!S.Unchanged(S.CashSequence))return Refus139(ordre,BlocageMine139.Paiement);
            var field=W.Fields?.Read(a);
            if(MineOccupee36(a,field) || ObsoleteMineOffer(a,field) || MineTransferred(a,field))
                return Refus139(ordre,BlocageMine139.Site);
            if(!agree){MineState(a,Phase.Refused,"Convention refusée");return true;}
            return StartWorks(a,field,who,ordre);
        }
        public bool OpenMine(int who,int id,Order ordre=null){
            var a=S.Leases.Find(x=>x.Id==id);
            if(a==null || a.Operator!=who || a.Status!=Phase.Current || a.Built)
                return Refus139(ordre,BlocageMine139.Perime);
            return StartWorks(a,W.Fields?.Read(a),who,ordre);
        }
        bool StartWorks(Lease a,Site f,int siege,Order ordre){
            var obstacle=VerifierChantier139(a,f,siege);
            if(obstacle!=BlocageMine139.Aucun)return Refus139(ordre,obstacle);
            int who=a.Operator;
            bool signing=a.Status==Phase.Waiting;
            string payment="mine-"+a.Id;
            if(!S.Unchanged(S.CashSequence))return Refus139(ordre,BlocageMine139.Paiement);
            S.BeginPayment();
            try{
                if(a.Reopened){
                    // Same physical allocation, new rights. No construction or capital transfer.
                    a.Start=W.Turn;a.Built=true;
                    MineState(a,Phase.Current,"Signée");
                    Operate(a,paymentHeld:true);
                    return true;
                }
                // A destroyed installation may still have a reservation until the next refresh.
                // Clear its own allocation before starting new, independently paid works.
                var previous=S.Leases.Where(l=>l.Built && l.Tile==a.Tile).OrderByDescending(l=>l.Id).FirstOrDefault();
                if(previous!=null)Route(previous,0,0);
                var cash=S.Cash;int start=cash.Entries.Count;
                if(cash.Pay(W.Bank,payment,W.Turn,who,a.Host,a.Cost)!=Outcome.Paid)return Refus139(ordre,BlocageMine139.Paiement);
                var receipt=cash.Entries[start];
                // Build(false) certifies an untouched tile. Never retry an uncertain native write.
                if(!W.Fields.Build(f)){
                    if(W.Bank.Raw(who)!=receipt.DebitAfter || W.Bank.Raw(a.Host)!=receipt.CreditAfter ||
                       cash.Pay(W.Bank,"refund-"+a.Id,W.Turn,a.Host,who,a.Cost)!=Outcome.Paid ||
                       W.Bank.Raw(who)!=receipt.DebitBefore || W.Bank.Raw(a.Host)!=receipt.CreditBefore ||
                       cash.Entries.Count!=start+2)cash.Frozen=true;
                    MineState(a,Phase.Ended,"Chantier refusé");return Refus139(ordre,BlocageMine139.Chantier);
                }
                if(signing)a.Start=W.Turn;
                a.Built=true;
                MineState(a,Phase.Current,"Chantier financé et installation construite");
                Operate(a,paymentHeld:true);
                return true;
            }catch{S.Cash.Frozen=true;throw;}
            finally{S.EndPayment();}
        }
        void Route(Lease a,int withheld,int due){
            if(W.Fields!=null && !W.Fields.Allocate(a,withheld,due))throw new InvalidOperationException("Répartition non confirmée pour la mine "+a.Id);
        }
        public bool PauseMine(int who,int id,bool idle){
            var a=S.Leases.Find(x=>x.Id==id);
            if(a==null || a.Operator!=who || a.Status!=Phase.Current || !a.Built || !Authorized(a) ||
               a.Paused==idle || W.Turn>=a.Start+a.Duration)return false;
            a.Paused=idle;Operate(a);return true;
        }
        public bool EndMine(int who,int id){
            var a=S.Leases.Find(x=>x.Id==id);
            if(a==null || !a.Active || (who!=a.Operator && who!=a.Host) || W.Turn!=S.Turn || !S.Unchanged(S.CashSequence))return false;
            
            MineState(a,Phase.Ended,who==a.Host?"Concession retirée par l’hôte":"Retrait de l’exploitant");return true;
        }
        const string UnfundedRoyalty="Suspendue • redevance indisponible";
        const string ProductionSuspended="Production ou livraison suspendue";
        // A missing reading, another deposit or a concealed owner is not proof of capture.
        bool MineTransferred(Lease a,Site f)=>f!=null && f.Seen && f.Pool==a.Pool && f.Tile==a.Tile &&
            f.Resource==a.Resource && f.Operator==a.Operator && f.Host!=a.Host && W.Active(f.Host);
        void Operate(Lease a,bool restoring=false,bool inspecting=false,bool paymentHeld=false){
            if(!a.Active || W.Fields==null)return;
            var f=W.Fields.Read(a);
            a.ObserveCapacity95(f);
            bool transferred=MineTransferred(a,f);
            if(transferred || !W.AtPeace(a.Operator,a.Host) || a.Status==Phase.Current && W.Turn>=a.Start+a.Duration ||
               a.Status==Phase.Waiting && W.Turn>=a.Opened+3){
                if(!inspecting)SettleOil(a,f);
                MineState(a,Phase.Expired,transferred?"Contrôle du site perdu":!W.AtPeace(a.Operator,a.Host)?"Relations rompues":
                    a.Status==Phase.Waiting?"Offre expirée":"Fin des droits");
                return;
            }
            if(!a.Built)return;
            int units=a.Same(f) && f.Seen && f.Built?Math.Max(0,f.Produced):0;
            // Unpaid production stays reserved until the next round or an explicit
            // restart. A failed technical allocation can still be retried on load.
            if(a.Last!=W.Turn && (inspecting || restoring &&
                (a.Reason==UnfundedRoyalty || a.Reason==ProductionSuspended))){
                Route(a,units,0);return;
            }
            if(!Viable(a,f) || units==0 || a.Paused){
                Route(a,units,0);
                MineState(a,Phase.Current,a.Paused?"En pause • aucune nouvelle redevance":ProductionSuspended);
                return;
            }
            if(a.Last==W.Turn){
                int current=Math.Min(a.Due,units);
                // A higher yield cannot expand either party's original allocation.
                // Only a host that can extract independently may use the surplus.
                int surplus=f.HostTech?0:Math.Max(0,units-a.Quantity);
                Route(a,current+surplus,current);
                MineState(a,Phase.Current,"En service • "+current+" sur "+units+" à l’exploitant");
                return;
            }
            if(W.Bank.Raw(a.Operator)<a.Fee*1000L && a.Fee>0){
                Route(a,units,0);MineState(a,Phase.Current,UnfundedRoyalty);return;
            }
            // StartWorks already covers the first delivery. Later rounds protect
            // allocation, payment and publication together, after any oil settlement.
            if(paymentHeld){SettleProduction(a,units);return;}
            if(!S.Unchanged(S.CashSequence))return;
            S.BeginPayment();
            try{SettleProduction(a,units);}finally{S.EndPayment();}
        }
        void SettleProduction(Lease a,int units){
            // Round cumulative production up for the operator. Example with one unit at 75% gives 1,1,1,0.
            int due=Range((int)Concert.Terms.OperatorUnits((long)a.Output+units,a.Share)-a.Shipped,0,units);
            if(!W.Fields.Allocate(a,due,due)){
                Route(a,units,0);MineState(a,Phase.Current,"Livraison non confirmée • paiement suspendu");return;
            }
            if(a.Fee>0 && S.Cash.Pay(W.Bank,"roy-"+a.Id,W.Turn,a.Operator,a.Host,a.Fee)!=Outcome.Paid){
                Route(a,units,0);MineState(a,Phase.Current,"Redevance refusée • accès suspendu");return;
            }
            a.Last=W.Turn;a.Rounds++;a.Output+=units;a.Shipped+=due;a.Quantity=units;a.Due=due;
            MineState(a,Phase.Current,"En service • "+due+" sur "+units+" à l’exploitant");
        }
        // An existing extractor is not a permanent transfer of extraction rights.
        // Derive this at every turn and load, including old format 1/2 campaigns.
        void CheckFormerSite(Lease a){
            if(W.Fields==null)return;
            var f=W.Fields.Read(a);
            int held=W.Active(a.Host) && a.Same(f) && f.Built && !f.HostTech ? Math.Max(0,f.Produced) : 0;
            Route(a,held,0);
        }
        internal const string MineTrade="Ce gisement est déjà exploité. Pour acheter la ressource, ouvrez le commerce.";
        static bool ObsoleteMineOffer(Lease a,Site f){
            if(a.Reopened)return a.Status==Phase.Waiting && a.Same(f) && f.Seen && f.HostTech;
            return a.Status==Phase.Waiting && (a.Origin!=0 || a.Same(f) && f.Seen && (f.Built || f.Produced>0));
        }
        bool CloseObsoleteUnbuiltMine(Lease a){
            // Legacy signatures can still await construction. A confirmed transfer
            // ends them just like unsigned offers, before a later owner can return.
            if(!a.Active || a.Built)return false;
            var f=W.Fields.Read(a);
            bool transferred=MineTransferred(a,f);
            if(MineOccupee36(a,f)){
                MineState(a,Phase.Expired,MotifOccupation36);return true;
            }
            if(!transferred && !ObsoleteMineOffer(a,f))return false;
            MineState(a,Phase.Expired,transferred?"Contrôle du site perdu":MineTrade);
            return true;
        }
        internal bool CheckFormerSites(bool inspectActive=true){
            if(!Rules109.Enabled(Modules109.Mines))return false;
            if(W.Fields==null || W.Turn!=S.Turn || !S.Unchanged(S.CashSequence))return false;
            bool closed=W.Fields is ICampSurvey117 survey && S.Survey117(survey.Settlements117(),W.Turn);
            foreach(var a in S.Leases){
                if(a.Extension!=0){a.Dismiss();closed=true;}
                closed|=CloseObsoleteUnbuiltMine(a);
            }
            // Only the most recent construction on each tile can still reserve production.
            foreach(var a in S.Leases.Where(l=>l.Built).GroupBy(l=>l.Tile).Select(g=>g.OrderByDescending(x=>x.Id).First())){
                if(!a.Active)CheckFormerSite(a);
                else if(inspectActive){
                    Operate(a,inspecting:true);
                    closed|=!a.Active;
                }
            }
            return closed;
        }
        // Changes to trade may suspend or restore an existing allocation. Only
        // revisit confirmed rounds, so a third party cannot trigger a royalty.
        void RefreshMineDeliveries(){
            if(W.Fields==null || W.Turn!=S.Turn || !S.Unchanged(S.CashSequence))return;
            foreach(var a in S.Leases)
                if(a.Active && a.Built && a.Last==W.Turn)Operate(a);
        }
        public bool ReconcileMines(bool nextTurn=false){
            if(!Rules109.Enabled(Modules109.Mines))return false;
            if(W.Fields==null || W.Turn!=S.Turn || !S.Unchanged(S.CashSequence))return false;
            bool closed=CheckFormerSites(false);
            foreach(var a in S.Leases.Where(l=>l.Active))Operate(a,restoring:!nextTurn);
            return closed;
        }
        void MineIdeas(){
            if(W.Fields==null)return;
            for(int i=0;i<W.Count;i++){
                var c=W.Countries[i];
                if(!c.Alive || c.Human || c.Net<5 || Raising(i) || MarketDebt(i) || Gov(i).Crisis || Gov(i).Interim ||
                   S.Leases.Any(l=>l.Operator==i && (l.Active || l.Opened>W.Turn-Duration(8))))continue;
                int who=i,fee=Math.Min(50,Math.Max(1,c.Net/12)),length=Duration(12);
                var candidates=W.Fields.Explore(i).Where(s=>s!=null && s.Operator==who).Where(CanContract).Where(s=>!AvoidMinePartner(who,s.Host))
                    .Where(s=>W.Bank.Raw(who)-Promised(who)*1000L>s.Cost*2000L && (W.Friends(who,s.Host) || Gov(who).Policy==Doctrine.Trade || Risk(who)>62))
                    .Select(s=>s.Copy()).OrderByDescending(s=>Priority(who,s.Host)+s.OfferQuantity*10L-s.Cost/10);
                foreach(var f in candidates){
                    int value=PlantValue(ReusableOrigin(f),f.Cost);
                    int price=Math.Max(1,value/2);
                    if(!CanPrice(f,price) || !CanSellOil(who,f.Host,price,value) || Gov(who).Policy!=Doctrine.Trade)price=0;
                    if(f.RetryTurn(S.Leases,W.Turn,MineDelay,fee,length,75,price)>W.Turn)continue;
                    if(ProposeMine(who,f.Host,f.Pool,fee,length,75,price,f)!=null)break;
                }
            }
        }
        void MineDecisions(){
            if(W.Fields==null)return;
            foreach(var a in S.Leases.Where(l=>l.Active).ToArray()){
                if(CloseObsoleteUnbuiltMine(a))continue;
                if(a.Status==Phase.Waiting && !W.Countries[a.Respondent].Human){
                    int who=a.Respondent;
                    var terrain36=W.Fields.Read(a);
                    if(terrain36==null || !terrain36.Occupation36.HasValue)continue;
                    if(AvoidMinePartner(who,a.Party(who)) || a.Price>0 && !ValidLicence(a,terrain36,a.Price)){
                        MineAnswer(who,a.Id,false);
                        continue;
                    }
                    if(who==a.Host)HostMineReply(a);
                    if(a.Status==Phase.Waiting && a.Respondent==a.Operator && !W.Countries[a.Operator].Human){
                        MineAnswer(a.Operator,a.Id,!AvoidMinePartner(a.Operator,a.Host) &&
                            CanSellOil(a.Operator,a.Host,a.Price,PlantValue(a)) &&
                            a.Share>=50 && a.Fee<=Math.Max(2,W.Countries[a.Operator].Net/5));
                    }
                }
                if(a.Status!=Phase.Current || W.Countries[a.Operator].Human)continue;
                bool hold=Gov(a.Operator).Crisis && W.Bank.Raw(a.Operator)<a.Fee*3000L;
                if(!a.Built)OpenMine(a.Operator,a.Id);
                else if(a.Paused!=hold)PauseMine(a.Operator,a.Id,hold);
            }
        }
        partial void TradeExposure(int client,int patron,ref int supply,ref bool byAir){
            supply=AccessStake95(client,patron,SupplyDependence(client,patron),ref byAir);
        }
    }
}
