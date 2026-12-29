using System;
using System.Linq;

namespace Concert {
    sealed partial class Council {
        // Le journal conserve seulement le motif public, jamais la marge du débiteur
        // ni les conditions d’un autre prêteur.
        string RefusCredit31(Loan l){
            int i=l.Debtor;
            var pays=W.Countries[i];
            if(!W.AtPeace(i,l.Creditor) || Facing(i,l.Creditor) || Sanction(l.Creditor,i)>0)
                return "Relations incompatibles";
            if(pays.Revolution || Gov(i).Interim)return "Conditions de prêt refusées";
            if(S.Loans.Any(q=>q.Program==0 && q.Debtor==i && q.Id!=l.Id && q.Start>=l.Opened &&
                q.Outstanding && q.Replaces==l.Replaces))return "Besoin déjà financé";
            if(l.Replaces!=0)
                return l.Savings && !SavesMoney(S.Loans.Find(x=>x.Id==l.Replaces),l)?"Conditions de prêt refusées":null;
            if(Raising(i) || MarketDebt(i) || Promised(i)>0)return "Besoin déjà financé";
            if(W.Bank.Raw(i)>=Math.Max(80L,pays.Net*2L)*1000L && !(pays.Wars>0 && Risk(i)>65))
                return "Aucun besoin de crédit";
            return null;
        }

        // Un rachat doit payer intégralement l’ancien créancier. Pour les autres
        // prêts, essayer d’abord de conserver le capital puis réduire la somme
        // par paliers sur la durée initiale. Chaque essai inclut le dernier reliquat.
        Loan AdapterCredit31(Loan offre){
            if(offre.Replaces!=0 || offre.Previous!=0)return null;
            var projet=offre.Copy();
            int fin=Math.Min(offre.Amount,40);
            Loan repli=null;
            for(int t=offre.Length+1;t<=fin;t++){
                projet.Length=t;
                int taux=MaxRate(projet,out _);
                if(taux<0)continue;
                if(taux>=offre.Percent)return projet;
                if(repli==null || repli.Percent<taux){
                    repli=projet.Copy();
                    repli.Percent=taux;
                }
            }
            if(repli!=null)return repli;
            projet.Length=offre.Length;
            while(projet.Amount>projet.Length){
                projet.Amount=Math.Max(projet.Length,projet.Amount/2);
                int taux=MaxRate(projet,out _);
                if(taux<0)continue;
                projet.Percent=Math.Min(offre.Percent,taux);
                return projet;
            }
            return null;
        }

        void RepondreCredit31(Loan offre,Loan[] offres){
            int i=offre.Debtor;
            string refus=RefusCredit31(offre);
            if(refus!=null){CreditState(offre,Phase.Refused,refus);return;}
            var projet=offre;
            int plafond=MaxRate(offre,out var motif);
            if(plafond<0){
                projet=AdapterCredit31(offre);
                if(projet==null){
                    CreditState(offre,Phase.Refused,"Échéances trop lourdes");
                    return;
                }
                plafond=projet.Percent;
                motif=RateDriver.Burden;
            }
            // Seules des offres vivantes, comparables et recevables pour ce
            // débiteur peuvent modifier son taux, y compris après adaptation.
            foreach(var q in offres){
                if(q.Id==offre.Id || q.Debtor!=i || q.Replaces!=offre.Replaces || q.Status!=Phase.Waiting ||
                    q.Opened+3<=W.Turn || q.Amount<projet.Amount || q.Length<projet.Length || q.Percent>=plafond ||
                    (long)q.Projected()*projet.Amount>(long)projet.Projected()*q.Amount ||
                    RefusCredit31(q)!=null || !FitsAlongsideFund(q) ||
                    !LegalCredit(q.Creditor,i,q.Amount,q.Percent,q.Length,q.Replaces,q.Id))continue;
                if(MaxRate(q,out _)>=q.Percent){plafond=q.Percent;motif=RateDriver.Competition;}
            }
            if(projet==offre && offre.Percent<=plafond){AcceptCredit(i,offre.Id,true);return;}
            if(offre.Previous==0){
                var retour=Quote(i,offre.Creditor,i,projet.Amount,plafond,projet.Length,offre.Replaces,offre.Id);
                if(retour!=null){retour.Driver=motif;return;}
            }
            CreditState(offre,Phase.Refused,projet==offre?"Taux refusé":"Conditions de prêt refusées");
        }
    }
}
