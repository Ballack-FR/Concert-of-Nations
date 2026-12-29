using System;
using System.Linq;
using ConcertStopovers.Natif;

namespace Concert {
    sealed partial class Council {
        bool DroitProjet29(int g,int h){
            if(!Rules109.Enabled(Modules109.Airports) || W.Rules.Peaceful || !W.AtPeace(g,h) || LitigeMilitaire34(g,h) ||
               W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) || !Compatibilite122.Autorise(g,h))return false;
            foreach(var r in new[]{RestrictionsFor(g,h),RestrictionsFor(h,g)})
                if(r.Freezes(Coop15.Transport) || r.Freezes(Coop15.MilitaryAid))return false;
            return true;
        }
        bool SiteProjet29(AirPlot x,int g,int h,int id=0){
            if(x==null || x.TerreLibre36!=true || x.Guest!=g || x.Host!=h || !x.Visible || !x.Skilled || !x.Valid ||
                !x.ValidQuote || x.Center<0 || x.Tile<0 || x.Tile==x.Center ||
                Liaison.Reserve(x.Tile) || S.AirProjects.Any(a=>a.Tile==x.Tile && a.Pending(W.Turn)))return false;
            return !S.Projets29.Any(a=>a.Id!=id && (a.Tile==x.Tile || a.Guest==g && a.Host==h) &&
                (a.Pending(W.Turn) || a.Opened==W.Turn || a.End==W.Turn || a.Signed==W.Turn));
        }
        bool ProposerProjet29(AirPlot choix,int part){
            if(!Perimetre125.Chantiers || choix==null || !AirProject.Terms(choix.Cost,part,2) || S.Serial==int.MaxValue ||
               W.Turn>int.MaxValue-3 || S.Projets29.Count>=10000)return false;
            int g=choix.Guest,h=choix.Host;
            if(!DroitProjet29(g,h) || !SiteProjet29(choix,g,h))return false;
            var devis=choix.Copy();
            var x=Chantier29.Read(this,g,h,devis.City,devis.Tile);
            if(!devis.SameQuote(x) || !DroitProjet29(g,h) || !SiteProjet29(x,g,h) ||
                !CanPayAirport(g,x.Cost-AirProject.Share(x.Cost,part)))return false;
            S.Projets29.Add(new AirProject{Id=++S.Serial,Guest=g,Host=h,City=x.City,Center=x.Center,
                Tile=x.Tile,Cost=x.Cost,HostPercent=part,Supply=x.Supply,Opened=W.Turn});
            S.Note(g,h,"Offre envoyée");
            return true;
        }
        bool RepondreProjet29(AirProject a,int qui,ChoixProjet29 choix){
            if(a==null || !a.Pending(W.Turn) || !W.Active(qui) || S.Turn!=W.Turn ||
               !S.Unchanged(S.CashSequence))return false;
            if(choix==ChoixProjet29.Refuser && qui==a.Host || choix==ChoixProjet29.Retirer && qui==a.Guest){
                CloseAirport(a);return true;
            }
            if(!Perimetre125.Chantiers || choix!=ChoixProjet29.Accepter || qui!=a.Host || !DroitProjet29(a.Guest,a.Host))return false;
            int stamp=S.CashSequence;
            var x=Chantier29.Read(this,a.Guest,a.Host,a.City,a.Tile)?.Copy();
            if(!a.SameSite(x) || !DroitProjet29(a.Guest,a.Host) || !SiteProjet29(x,a.Guest,a.Host,a.Id) || !CanPayAirport(a.Guest,a.GuestCost) ||
                !CanPayAirport(a.Host,a.HostCost) || !S.Unchanged(stamp) || !a.Pending(W.Turn))return false;
            S.BeginPayment();
            try{
                if(S.CashSequence!=unchecked(stamp+1) || W.Turn!=S.Turn || !a.Pending(W.Turn))return false;
                var resultat=Chantier29.Build(this,x,a.Id,a.HostPercent,out var cle);
                if(resultat==AirBuildResult.Failed && cle==0){CloseAirport(a,true);return false;}
                if(resultat!=AirBuildResult.Built || cle==0){
                    a.End=W.Turn;S.Cash.Frozen=true;return false;
                }
                a.Signed=W.Turn;a.Key=cle;
                S.Cash.Check(W.Count+2,W.Turn);
                return true;
            }catch(Exception){
                if(a.Signed<0)a.End=W.Turn;
                S.Cash.Frozen=true;return false;
            }finally{S.EndPayment();}
        }
        internal bool TraiterProjet29(Order o){
            if(o==null || o.Action!=Act.Projet29 || o.Who!=W.User || !W.Met(o.Who,o.Other) ||
                !W.Countries[o.Who].Human || o.Turn!=W.Turn || o.Turn!=S.Turn || o.AirKey==0 ||
                o.ExpectedTile<0 || o.CentreProjet29<0 || o.Periods!=0 || !Rules109.Enabled(Modules109.Airports))return false;
            if(o.ProjetChoix29==ChoixProjet29.Proposer){
                if(!Perimetre125.Chantiers || o.Id!=0 || !DroitProjet29(o.Who,o.Other))return false;
                var x=Chantier29.Read(this,o.Who,o.Other,o.AirKey,o.ExpectedTile);
                return x!=null && x.Host==o.Other && x.Guest==o.Who && x.City==o.AirKey && x.Tile==o.ExpectedTile &&
                    x.Center==o.CentreProjet29 && x.Cost==o.Amount && x.Supply.Same(o.Supply) && ProposerProjet29(x,o.HostPercent);
            }
            var a=S.Projets29.Find(v=>v.Id==o.Id);
            return a!=null && a.Partner(o.Who)==o.Other && a.City==o.AirKey && a.Tile==o.ExpectedTile &&
                a.Center==o.CentreProjet29 && a.Cost==o.Amount && a.HostPercent==o.HostPercent &&
                a.Supply.Same(o.Supply) && RepondreProjet29(a,o.Who,o.ProjetChoix29);
        }
        internal void PublierProjet29(Panel p,bool lire,int cible=-1){
            if(p==null || p.Who!=W.User || p.Turn!=W.Turn || !Rules109.Enabled(Modules109.Airports))return;
            int g=p.Who;
            p.Projets29=S.Projets29.Where(a=>(a.Host==g || a.Guest==g) && W.AtPeace(a.Guest,a.Host) &&
                (a.Pending(W.Turn) || a.Signed==W.Turn || a.End==W.Turn))
                .OrderByDescending(a=>a.Host==g && a.Pending(W.Turn)).ThenByDescending(a=>a.Id)
                .Select(a=>a.Copy()).ToArray();
            var lecture=W.AirWorks as ITechnologie35;
            p.Civil35=p.AirSkilled?true:lecture?.Maitrise35(g,false);
            if(!lire)return;
            p.Projets29Lus=true;
            p.CibleProjet35=cible;
            p.Pacifique35=W.Rules.PeacefulMode;
            if(!Perimetre125.Chantiers || W.Rules.Peaceful)return;
            p.LecturePlan39=true;p.Militaire35=lecture?.Maitrise35(g,true);
            if(p.Militaire35!=true)return;
            p.Sites29=p.Links.Select(l=>l.Empire).Where(h=>(cible<0 || cible==h) && DroitProjet29(g,h))
                .SelectMany(h=>Chantier29.Explore(this,g,h).Where(x=>SiteProjet29(x,g,h)))
                .OrderBy(x=>x.Host).ThenBy(x=>x.City).ThenBy(x=>x.LandValue).ThenBy(x=>x.Tile)
                .Select(x=>x.Copy()).ToArray();
        }
        internal void SuivreProjet29(){
            if(!Rules109.Enabled(Modules109.Airports) || W.Turn!=S.Turn || !S.Unchanged(S.CashSequence))return;
            foreach(var a in S.Projets29.Where(v=>v.Signed<0 && v.End<0).ToArray()){
                int g=a.Guest,h=a.Host;
                if(!a.Pending(W.Turn) || !DroitProjet29(g,h)){CloseAirport(a);continue;}
                if(!Perimetre125.Chantiers || h==W.User || W.Countries[h].Human)continue;
                var x=Chantier29.Read(this,g,h,a.City,a.Tile);
                bool accord=Strategie122.Interet(this,g,h,true)>0 && a.HostPercent<=40 && a.HostCost<=AirBudget(h) &&
                    a.SameSite(x) && x.LandValue>=0 && x.LandValue<=60;
                if(!accord || !RepondreProjet29(a,h,ChoixProjet29.Accepter))
                    RepondreProjet29(a,h,ChoixProjet29.Refuser);
                if(S.Cash.Frozen)return;
            }
            if(!Perimetre125.Chantiers || !W.MilitaryInitiatives || S.ConsultationProjet29==W.Turn)return;
            S.ConsultationProjet29=W.Turn;
            bool Libre(int i)=>W.Active(i) && !S.Projets29.Any(a=>(a.Host==i || a.Guest==i) && W.Turn-a.Opened<8);
            var pays=Enumerable.Range(0,W.Count).Where(Libre).ToArray();
            var candidats=from g in pays where g!=W.User && !W.Countries[g].Human && W.Countries[g].Net>0
                from h in pays where W.Countries[h].Wars>0 && DroitProjet29(g,h)
                let score=Strategie122.Interet(this,g,h,false) where score>0
                orderby score descending,(g+W.Count-W.Turn%W.Count)%W.Count,h select new{g,h};
            foreach(var duo in candidats){
                int g=duo.g,h=duo.h;
                long budget=AirBudget(g);
                if(budget<=0)continue;
                const int part=40;
                var x=Chantier29.Explore(this,g,h).Where(v=>SiteProjet29(v,g,h) && v.LandValue>=0 && v.LandValue<=60 &&
                    v.Cost-AirProject.Share(v.Cost,part)<=budget && v.Supply.Population==0 && v.Supply.InfluenceRaw==0)
                    .OrderBy(v=>v.LandValue).ThenBy(v=>v.Cost).ThenBy(v=>v.Tile).FirstOrDefault();
                if(ProposerProjet29(x,part))break;
            }
        }
    }
}
