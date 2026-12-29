using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace Concert {
    enum Measure { Boycott,Withhold,Transit }
    sealed class Product {
        public int Id,Category;
        public string Title;
    }
    sealed class Freight {
        public int Buyer=0,Seller=0,Resource,Category,Bought,Delivered,UnitCostRaw,Supply=0;
        public Freight Copy(){return (Freight)MemberwiseClone();}
    }
    // Une lecture incomplète suspend la décision jusqu'au prochain relevé.
    interface IFlux139i {
        bool? Activite139i(int buyer,int seller,int categories,int product);
        bool? Traverse139i(int buyer,int seller,int empire);
    }
    interface IMarket {
        Product[] Products();
        int[] Path(int buyer,int seller);
        Freight[] Exchange(int buyer,int seller);
        bool Cancel(int buyer,int seller,int resource,int amount);
        void UpdateTrade(Rule[] rules);
    }
    sealed class Invitation {
        public int Who,Since,Answer;
        internal int DernierTour136(int until)=>Math.Min(Since+2,until-1);
        public Invitation Copy(){return (Invitation)MemberwiseClone();}
    }
    sealed class Rule {
        public int Id,Issuer,Target,Mask,Product=-1,Issued,Until,End=-1,Parent,GivenUp,Lost;
        public long RebuyRaw;
        public Measure Kind;
        public List<Invitation> Partners=new List<Invitation>();
        internal bool Attend139c(int siege,int tour)=>Effective(tour) && Partners.Any(p=>
            p.Who==siege && p.Answer==0 && p.Since<=tour && tour<=p.DernierTour136(Until));
        internal bool Recoupe139c(int siege,int cible,Measure genre,int masque,int produit,int tour)=>
            Effective(tour) && Issuer==siege && Target==cible && Kind==genre && (Mask&masque)!=0 &&
            (Product==produit || Product<0 || produit<0);
        public bool Effective(int now){return End<0 && Issued<=now && now<Until;}
        public bool Applies(int buyer,int seller,int category,int resource,bool group,Func<int,int,int[]> path){
            if(buyer==seller || (Mask&category)==0 || Product>=0 && (!group && Product!=resource))return false;
            if(Kind==Measure.Withhold)return Issuer==seller && Target==buyer;
            if(seller!=Target)return false;
            if(Kind==Measure.Boycott)return Issuer==buyer;
            return Issuer!=buyer && Issuer!=seller && path!=null && (path(buyer,seller)??new int[0]).Contains(Issuer);
        }
        public Rule Copy(){
            var r=(Rule)MemberwiseClone();r.Partners=Partners.Select(x=>x.Copy()).ToList();return r;
        }
    }
    sealed partial class Records {
        public List<Rule> Rules=new List<Rule>();
        partial void CheckTrade(){
            if(Rules==null || Rules.Any(x=>x==null) || Rules.GroupBy(x=>x.Id).Any(g=>g.Count()!=1))throw new InvalidDataException("Mesures commerciales en double");
            foreach(var r in Rules){
                if(r.Id<1 || r.Id>Serial || r.Issuer<0 || r.Issuer>=Count || r.Target<0 || r.Target>=Count || r.Issuer==r.Target ||
                    r.Mask<1 || r.Mask>3 || r.Product< -1 || r.Product>=64 || r.Issued<0 || r.Issued>Turn ||
                    r.Until<=r.Issued || r.Until-r.Issued>30 || r.End< -1 || r.End>Turn || r.End>=0 && r.End<r.Issued ||
                    r.GivenUp<0 || r.Lost<0 || r.RebuyRaw<0 || r.Kind!=Measure.Boycott && (r.GivenUp>0 || r.RebuyRaw>0) ||
                    !Enum.IsDefined(typeof(Measure),r.Kind) || r.Partners==null ||
                    r.Partners.Any(p=>p==null || p.Since<r.Issued || p.Since>Turn || p.Who<0 || p.Who>=Count || p.Who==r.Issuer || p.Who==r.Target || p.Answer< -1 || p.Answer>1) ||
                    r.Partners.GroupBy(p=>p.Who).Any(g=>g.Count()!=1) || r.Parent!=0 && !Rules.Any(b=>b.Id==r.Parent && b.Id<r.Id &&
                        b.Kind==r.Kind && b.Target==r.Target && b.Mask==r.Mask && b.Product==r.Product && b.Partners.Any(x=>x.Who==r.Issuer && x.Answer==1)))
                    throw new InvalidDataException("Mesure commerciale incohérente");
            }
        }
    }
    sealed partial class Council {
        readonly Dictionary<int,Freight[]> tradeFlow=new Dictionary<int,Freight[]>();
        Product[] inventory;
        internal Product[] Catalogue(){
            return inventory??(inventory=W.Market==null?new Product[0]:W.Market.Products());
        }
        internal Freight[] Imports(int buyer,int seller){
            if(W.Market==null || !W.Met(buyer,seller))return new Freight[0];
            int k=buyer*W.Count+seller;Freight[] goods;
            if(tradeFlow.TryGetValue(k,out goods))return goods;
            goods=W.Market.Exchange(buyer,seller);
            foreach(var item in goods){item.Buyer=buyer;item.Seller=seller;}
            return tradeFlow[k]=goods;
        }
        int SupplyDependence(int buyer,int seller){
            int high=0,other=0;
            var scope=RestrictionsFor(buyer,seller);
            foreach(var f in Imports(buyer,seller)){
                // Exchange reports the bilateral account, but Supply is already the usable total.
                int delivered=scope.SimulatedDelivery(f);
                if(delivered<=0)continue;
                int weight=(int)((f.Category==2?60L:28L)*delivered/Math.Max(f.Supply,delivered));
                if(high>weight)other+=weight;else{other+=high;high=weight;}
            }
            return Math.Min(85,high+other/6);
        }
        int[] Corridor(int a,int b){return W.Market==null?null:W.Market.Path(a,b);}
        internal bool IncreaseAllowed(bool original,int buyer,int seller,int category,int resource,bool group){
            if(!original || buyer<0 || seller<0 || buyer>=W.Count || seller>=W.Count)return original;
            int level=Sanction(buyer,seller);
            if(level==3 || level==2 && category==2)return false;
            return !Rules109.Enabled(Modules109.Trade) || !S.Rules.Any(r=>r.Effective(W.Turn) && r.Applies(buyer,seller,category,resource,group,Corridor));
        }
        partial void TradeBarrier(int buyer,int seller,int resource,ref bool blocked){
            if(W.Market==null || (S.Rules.Count==0 && S.Resolutions.Count==0))return;
            var good=Catalogue().FirstOrDefault(t=>t.Id==resource);
            if(good!=null && !IncreaseAllowed(true,buyer,seller,good.Category,resource,false))blocked=true;
        }
        public void RefreshTrade(bool reconcile=false){
            if(W.Market==null || !Rules109.Enabled(Rules109.Sanctions))return;
            var direct=Rules109.Enabled(Modules109.Trade)?
                S.Rules.Where(r=>r.Effective(W.Turn)).Select(r=>r.Copy()):Enumerable.Empty<Rule>();
            W.Market.UpdateTrade(direct.Concat(CollectiveTrade()).ToArray());
            tradeFlow.Clear();
            if(reconcile && Rules109.Enabled(Modules109.Mines))RefreshMineDeliveries();
        }
        bool Overlaps(int who,int target,Measure kind,int mask,int product){
            return S.Rules.Any(r=>r.Recoupe139c(who,target,kind,mask,product,W.Turn));
        }
        public Rule Restrict(int who,int target,Measure kind,int mask,int product,int duration){
            return Embargo(who,target,kind,mask,product,duration,0);
        }
        Rule Embargo(int who,int target,Measure kind,int mask,int product,int duration,int parent){
            if(!Rules109.Enabled(Modules109.Trade))return null;
            if(W.Market==null || !W.Met(who,target) || S.Turn!=W.Turn || S.Cash.Frozen ||
                !Enum.IsDefined(typeof(Measure),kind) || mask<1 || mask>3 || duration<1 || duration>30 ||
                product< -1 || product>=64 || product>=0 && !Catalogue().Any(m=>m.Id==product && m.Category==mask) ||
                Overlaps(who,target,kind,mask,product))return null;
            var r=new Rule{Id=++S.Serial,Issued=W.Turn,Issuer=who,Target=target,Kind=kind,Mask=mask,Product=product,Until=W.Turn+duration,Parent=parent};
            S.Rules.Add(r);
            // Separate the inclusive date from older notices that used the first unblocked turn.
            S.Note(who,target,"Mesure n° "+r.Id+" • "+RuleLabel(kind)+" • Jusqu’au tour "+(r.Until-1)+" inclus");
            RefreshTrade(true);return r;
        }
        internal static string RuleLabel(Measure k){
            return k==Measure.Boycott?"Boycott des achats":k==Measure.Withhold?"Restriction des ventes":"Refus de transit";
        }
        public bool Lift(int who,int id){
            var r=S.Rules.Find(v=>v.Id==id);
            if(W.Turn!=S.Turn || r==null || who!=r.Issuer || !r.Effective(W.Turn))return false;
            StopTradeRule(r,"Levée anticipée");RefreshTrade(true);return true;
        }
        void StopTradeRule(Rule r,string reason){
            r.End=W.Turn;S.Note(r.Issuer,r.Target,reason+" • mesure n° "+r.Id);
            foreach(var p in r.Partners.Where(x=>x.Answer==0))p.Answer=-1;
        }
        public bool Drop(int who,int id,int resource,int count,long quote=-1){
            var r=S.Rules.Find(v=>v.Id==id);
            if(W.Market==null || W.Turn!=S.Turn || r==null || r.Issuer!=who || r.Kind!=Measure.Boycott || !r.Effective(W.Turn) ||
                !W.Met(who,r.Target) || count<=0)return false;
            var line=Imports(who,r.Target).FirstOrDefault(f=>f.Resource==resource && f.Bought==count);
            if(line==null || !r.Applies(who,r.Target,line.Category,resource,false,null) || quote>=0 && quote!=(long)count*line.UnitCostRaw)return false;
            if(!W.Market.Cancel(who,r.Target,resource,count))return false;
            tradeFlow.Clear();
            var after=Imports(who,r.Target).FirstOrDefault(f=>f.Resource==resource);
            if(after!=null && after.Bought!=0)return false;
            r.GivenUp+=line.Bought;r.Lost+=Math.Max(0,line.Delivered-(after==null?0:after.Delivered));r.RebuyRaw+=(long)line.Bought*line.UnitCostRaw;
            S.Note(who,r.Target,"Abandon de "+line.Bought+" accès • mesure n° "+r.Id);
            return true;
        }
        // En paix, une invitation préventive reste possible. En guerre,
        // seule une activité que la mesure vise réellement justifie la demande.
        // null signifie que la lecture manque. On ne décide rien dans ce cas.
        bool? InteretCommercial139h(int invite,Rule r){
            int cible=r.Target;
            if(W.AtPeace(invite,cible))return true;
            if(!W.Met(invite,cible) || W.Relation[invite,cible]!=7 || W.Relation[cible,invite]!=7)return false;
            if(W.Market==null)return null;
            if(r.Kind==Measure.Boycott)return Flux139h(invite,cible,r);
            if(r.Kind==Measure.Withhold)return Flux139h(cible,invite,r);
            byte passage=W.TradeRights139h[cible,invite];
            if(passage==Frame.Indisponible139h)return null;
            if((passage&Frame.Passage139h)==0)return false;
            bool? resultat=false;
            for(int tiers=0;tiers<W.Count;tiers++){
                if(!W.Met(tiers,invite) || !W.Met(tiers,cible))continue;
                bool? traverse=W.Market is IFlux139i marche?marche.Traverse139i(tiers,cible,invite):
                    Corridor(tiers,cible)?.Contains(invite);
                if(traverse==false)continue;
                var flux=Flux139h(tiers,cible,r);
                if(flux==false)continue;
                if(traverse==true && flux==true)return true;
                resultat=null;
            }
            return resultat;
        }
        bool? Flux139h(int acheteur,int vendeur,Rule r){
            int droits=W.AtPeace(acheteur,vendeur)?3:W.TradeRights139h[acheteur,vendeur];
            if(droits==Frame.Indisponible139h)return null;
            int categories=droits&r.Mask;
            if(categories==0)return false;
            if(W.Market is IFlux139i marche)return marche.Activite139i(acheteur,vendeur,categories,r.Product);
            return W.Market.Exchange(acheteur,vendeur)?.Any(f=>
                (f.Category&categories)!=0 && (r.Product<0 || r.Product==f.Resource) &&
                (f.Bought>0 || f.Delivered>0));
        }
        bool CanRecruit(int who,Rule r,int partner){
            return r!=null && W.Turn==S.Turn && r.Issuer==who && r.Effective(W.Turn) && r.Parent==0 && W.Met(who,r.Target) && W.AtPeace(who,partner) &&
                !r.Partners.Any(p=>p.Who==partner) && !Overlaps(partner,r.Target,r.Kind,r.Mask,r.Product) &&
                InteretCommercial139h(partner,r)==true;
        }
        public bool Recruit(int who,int id,int partner){
            var r=S.Rules.Find(x=>x.Id==id);
            if(!CanRecruit(who,r,partner))return false;
            r.Partners.Add(new Invitation{Who=partner,Since=W.Turn});
            S.Note(who,partner,"Invitation à la mesure n° "+id);
            return true;
        }
        public bool Endorse(int who,int id,bool agree){
            var r=S.Rules.Find(x=>x.Id==id);
            if(W.Turn!=S.Turn || !Invitation139c(r,who))return false;
            var invite=r.Partners.Find(p=>p.Who==who);
            if(agree && Embargo(who,r.Target,r.Kind,r.Mask,r.Product,r.Until-W.Turn,r.Id)==null)return false;
            invite.Answer=agree?1:-1;S.Note(r.Issuer,who,(agree?"Participation":"Refus")+" • mesure n° "+id);return true;
        }
        // Même entre deux tours, classer les invitations devenues sans objet.
        // Comme une expiration, sans enregistrer de refus volontaire.
        internal bool CloseWarInvitations139g(){
            // Le retour ne concerne que la vue locale. Le registre est identique pour tous.
            bool visible=false;
            foreach(var r in S.Rules){
                if(!r.Effective(W.Turn) || r.Partners.Count==0)continue;
                foreach(var q in r.Partners){
                    if(q.Answer!=0)continue;
                    if(q.DernierTour136(r.Until)>=W.Turn && W.AtPeace(q.Who,r.Issuer) &&
                        W.Met(r.Issuer,r.Target) && InteretCommercial139h(q.Who,r)!=false)continue;
                    q.Answer=-1;
                    if(q.Who==W.User || r.Issuer==W.User)visible=true;
                }
            }
            return visible;
        }
        void ServiceTrade(){
            CloseWarInvitations139g();
            foreach(var r in S.Rules.Where(x=>x.End<0)){
                if(r.Until<=W.Turn || !W.Met(r.Issuer,r.Target)){StopTradeRule(r,"Expiration");continue;}
            }
            RefreshTrade();
        }
    }
}
