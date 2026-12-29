using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
namespace Concert {
    // Une déclaration unilatérale. Le bénéficiaire ne s'engage pas en retour.
    sealed class Garantie31 {
        public int Id,Garant,Protege,Signature,Fin,Rupture=-1;
        internal bool Active(int t)=>Signature<=t && t<=Fin && Rupture<0;
        internal bool Justifie(Appeal a)=>a.Treaty==Id && a.Id>Id && a.Defensive && !a.Unsolicited &&
            a.Helper==Garant && a.Client==Protege && a.First==a.Target && a.Start>Signature && a.Opened<=Fin && (Rupture<0 || a.Opened<=Rupture);
        internal bool Suspendue;
        internal Garantie31 Copie(bool suspendue){
            var g=(Garantie31)MemberwiseClone();
            g.Suspendue=suspendue;
            return g;
        }
    }
    sealed partial class Records {
        public List<Garantie31> Garanties31=new List<Garantie31>();
        internal bool GarantieAppel31(Appeal a)=>Garanties31.Any(g=>g.Justifie(a));
        void ControlerGaranties31(){
            if(Garanties31==null || Garanties31.Any(g=>g==null || g.Id<1 || g.Id>Serial ||
                g.Garant<0 || g.Garant>=Count || g.Protege<0 || g.Protege>=Count || g.Protege==g.Garant ||
                g.Signature<0 || g.Signature>Turn || g.Signature>int.MaxValue-12 || g.Fin!=g.Signature+12 ||
                g.Rupture!= -1 && (g.Rupture<g.Signature || g.Rupture>Turn || g.Rupture>g.Fin) ||
                Pacts.Any(p=>p.Id==g.Id) || Calls.Any(a=>a.Id==g.Id)) ||
                Garanties31.GroupBy(g=>g.Id).Any(x=>x.Count()>1))
                throw new InvalidDataException("Garantie incohérente");
            // Une rupture libère le garant dès ce tour, une échéance au tour suivant.
            var derniers=new Garantie31[Count];
            foreach(var g in Garanties31.OrderBy(x=>x.Signature).ThenBy(x=>x.Id)){
                bool Concomitante(Garantie31 x)=>x!=null && x.Fin>=g.Signature && (x.Rupture<0 || x.Rupture>g.Signature);
                var inverse=derniers[g.Protege];
                if(Concomitante(derniers[g.Garant]) || Concomitante(inverse) && inverse.Protege==g.Garant)
                    throw new InvalidDataException("Garanties simultanées ou réciproques");
                derniers[g.Garant]=g;
            }
        }
    }
    sealed partial class Panel {
        internal Garantie31[] Garanties31=Array.Empty<Garantie31>();
        internal int[] Garantissables31=Array.Empty<int>();
        internal readonly Dictionary<int,int> Racines136=new Dictionary<int,int>();
        internal Appeal[] AppelsGarantie31=Array.Empty<Appeal>();
        internal readonly HashSet<int> SousGarantie33=new HashSet<int>();
        internal readonly HashSet<int> AppelsAnterieurs31=new HashSet<int>();
    }
    sealed partial class Council {
        bool RelationsGarantie31(int i,int j)=>!LitigeMilitaire34(i,j) && W.AtPeace(i,j) && !Facing(i,j) && Sanction(i,j)==0;
        bool PeutGarantir31(int i,int j)=>Droit125(i,j,true)==Motif125.Libre;
        internal bool Garantir31(int i,int j){
            if(!PeutGarantir31(i,j))return false;
            var g=new Garantie31{Id=++S.Serial,Garant=i,Protege=j,Signature=W.Turn,Fin=W.Turn+12};
            S.Garanties31.Add(g);
            S.Note(i,j,LibelleGarantie31.Titre+" · "+L.F("Turn",g.Fin));
            return true;
        }
        Appeal OrigineGarantie31(Appeal visible){
            var source=visible;
            while(source.Run?.Previous>0){
                int id=source.Run.Previous;
                if(id>=source.Id)return null;
                // L'appel initial peut avoir quitté les 80 fiches récentes.
                // Ne remonter que le même front entre les mêmes parties.
                source=S.Calls.Find(a=>a.Id==id && a.Helper==visible.Helper && a.Client==visible.Client &&
                    a.Target==visible.Target && a.Start==visible.Start && a.First==visible.First);
                if(source==null)return null;
            }
            return source.Defensive && S.GarantieAppel31(source)?source:null;
        }
        void AfficherGaranties31(Panel p){
            p.Garanties31=S.Garanties31.Where(g=>g.Active(p.Turn) && (g.Garant==p.Who || g.Protege==p.Who) &&
                W.Met(g.Garant,g.Protege))
                .Select(g=>g.Copie(!RelationsGarantie31(g.Garant,g.Protege) || Shield(g.Garant)?.Contains(g.Protege)==true)).ToArray();
            Diagnostic125(p);
            // Le registre classe les offres en attente avant les soutiens actifs,
            // puis les archives. Seule la fiche visible prioritaire de chaque chaîne est publiée.
            var actives=new HashSet<int>(p.Garanties31.Select(g=>g.Id));
            var liens=p.Appeals.Select(a=>new {Visible=a,Origine=OrigineGarantie31(a)})
                .Where(x=>x.Origine!=null).ToArray();
            foreach(var x in liens)p.SousGarantie33.Add(x.Visible.Id);
            var chaines=liens.Where(x=>SupportTabs.CurrentRun(x.Visible) || actives.Contains(x.Origine.Treaty))
                .OrderByDescending(x=>SupportTabs.NeedsReply(p,x.Visible))
                .GroupBy(x=>x.Origine.Id).Select(g=>g.First()).ToArray();
            // Un avenant peut survivre à la garantie, y compris si les deux pays inversent les rôles.
            foreach(var x in chaines)
                if(!actives.Contains(x.Origine.Treaty))p.AppelsAnterieurs31.Add(x.Visible.Id);
            foreach(var x in chaines)p.Racines136.Add(x.Visible.Id,x.Origine.Id);
            p.AppelsGarantie31=chaines.Select(x=>x.Visible).ToArray();
        }
        void EcheancesGaranties31(int dernierTour){
            if(!Rules109.Enabled(Modules109.Support))return;
            foreach(var g in S.Garanties31.Where(g=>g.Rupture<0 && g.Fin>=dernierTour && g.Fin<W.Turn))
                S.Note(g.Garant,g.Protege,LibelleGarantie31.Echue+" · "+L.F("Turn",g.Fin));
        }
        void IdeesGaranties31(){
            for(int i=0;i<W.Count;i++){
                var me=W.Countries[i];
                if(!W.Active(i) || me.Human || me.Era<1 || me.Wars>0 || !ReadyToIntervene(i) || (W.Turn+i)%6!=0)continue;
                foreach(var j in Enumerable.Range(0,W.Count).Where(j=>PeutGarantir31(i,j) && W.Friends(i,j) &&
                    NewGuaranteeValue(i,j)>=23).OrderByDescending(j=>NewGuaranteeValue(i,j)))
                    if(Garantir31(i,j))break;
            }
        }
        // La lecture inverse, lorsqu’elle existe, doit confirmer le même agresseur et le même départ.
        bool AgressionGarantie31(int protege,int ennemi,Front front){
            var autre=W.Fronts[ennemi,protege];
            return front.First==ennemi && (autre==null || autre.First==ennemi && autre.Start==front.Start) &&
                !InterventionWar(front,ennemi,protege);
        }
        // L'échéance ne retire pas les trois tours de réponse. Une incompatibilité
        // survenue entre l'affichage et l'ordre, en revanche, éteint l'appel.
        bool AppelCompatible31(Appeal a,Front front){
            if(!a.Pending || !a.Defensive)return true;
            var g=S.Garanties31.Find(x=>x.Id==a.Treaty);
            return g==null || g.Rupture<0 && RelationsGarantie31(a.Helper,a.Client) &&
                AgressionGarantie31(a.Client,a.Target,front);
        }
        bool RuptureGarantie31(int i,int j){
            if(!W.Active(i) || !W.Active(j))return true;
            // Un contact manquant ou deux lectures contradictoires suspendent la couverture.
            var front=W.Fronts[i,j];
            var inverse=W.Fronts[j,i];
            if(front==null)return ConfirmedWar(j,i);
            return ConfirmedWar(i,j) && (inverse==null || inverse.First==front.First && inverse.Start==front.Start);
        }
        void ObserverGaranties31(){
            if(W.Turn!=S.Turn)return;
            foreach(var g in S.Garanties31.Where(g=>g.Active(W.Turn))){
                int i=g.Garant,j=g.Protege;
                if(RuptureGarantie31(i,j)){
                    g.Rupture=W.Turn;CrisisChanged=true;
                    S.Note(i,j,LibelleGarantie31.Titre+" · "+L.F("I045"));
                    continue;
                }
                if(Shield(i)?.Contains(j)==true || !RelationsGarantie31(i,j))continue;
                for(int e=0;e<W.Count;e++){
                    if(!AllowedContribution(j,i,e))continue;
                    var f=W.Fronts[j,e];
                    if(f.Start<=g.Signature || !AgressionGarantie31(j,e,f) ||
                       S.Calls.Any(a=>a.Helper==i && a.Client==j && a.Target==e && a.Start==f.Start))continue;
                    if(W.Turn>int.MaxValue-3 || S.Serial==int.MaxValue)continue;
                    var appel=OpenCall(j,i,e,null,true);
                    appel.Treaty=g.Id;
                }
            }
        }
    }
}
