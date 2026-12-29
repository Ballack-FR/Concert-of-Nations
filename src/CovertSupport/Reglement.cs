using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
namespace Concert {
    sealed class RecuFormation31 {
        public int Auteur,Victime,Tour,Avant,Apres,Grade;
        public ulong Action,Armee,Unite;
    }
    sealed partial class Records {
        public List<RecuFormation31> Formations31=new List<RecuFormation31>();
        void ControlerFormations31(){
            if(Formations31==null || Formations31.Any(r=>r==null || r.Auteur<0 || r.Victime<0 ||
                r.Auteur>=Count || r.Victime>=Count || r.Auteur==r.Victime || r.Action==0 || r.Armee==0 || r.Unite==0 ||
                r.Tour<0 || r.Tour>Turn || r.Grade<1000 || r.Grade%1000!=0 || r.Apres<0 ||
                r.Avant-(long)r.Apres!=Dossier31.CoutBrut) ||
                Formations31.GroupBy(r=>r.Action).Any(x=>x.Count()>1) ||
                Formations31.GroupBy(r=>r.Armee).Any(x=>x.Count()>1))
                throw new InvalidDataException("Formation non justifiée");
        }
    }
    sealed partial class Council {
        internal bool Budget32(int i){
            if(!W.Active(i) || Raising(i) || MarketDebt(i))return false;
            return Manque33(i)==0;
        }
        long Manque33(int i){
            long minimum=Math.Max(30,W.Countries[i].Net)+(long)Service(i)+Committed(i)+Promised(i);
            long brut=minimum*1000L+Dossier31.CoutBrut-W.Bank.Raw(i);
            return brut<=0?0:(brut+999)/1000;
        }
        internal bool ReglerFormation31(Dossier31 d,Func<Dossier31,Func<bool>,bool> former,Mandat32 mandat){
            if(d==null || former==null || d.Etat!=Etat31.Observe || d.Mission.Partie!=S.Game ||
               d.Tour!=W.Turn || W.Turn!=S.Turn || !S.CanStore(S.SnapshotSequence))return false;
            int i=d.Mission.Auteur,j=d.Mission.Victime;
            if(!W.Active(i) || !W.Active(j) || d.Faction<W.Count || d.Faction<2 ||
               S.Formations31.Any(r=>r.Action==d.Mission.Action || r.Armee==d.Armee) ||
               mandat==null || !S.Mandats32.Contains(mandat) || d.Crise<0 || !mandat.Correspond(d) ||
               mandat.Humain!=W.Countries[i].Human || mandat.Debut>W.Turn || W.Turn>mandat.Fin || S.LastTick!=W.Turn || !Adversaire32(i,j) || !Budget32(i))return false;
            int solde=W.Bank.Raw(i);
            S.BeginPayment();
            int garde=S.CashSequence;
            bool SousGarde()=>S.CashSequence==garde && !S.Cash.Frozen && d.Tour==W.Turn && S.Turn==W.Turn;
            bool termine=false;
            try{
                if(!former(d,SousGarde) || !SousGarde() || d.Etat!=Etat31.Confirme ||
                   d.SoldeInitial!=solde || W.Bank.Raw(i)!=solde)return false;
                W.Bank.Add(i,-Dossier31.CoutBrut/1000);
                int apres=W.Bank.Raw(i);
                if(!SousGarde() || !d.Quittance(apres))return false;
                S.Formations31.Add(new RecuFormation31{Auteur=i,Victime=j,Tour=d.Tour,Action=d.Mission.Action,
                    Armee=d.Armee,Unite=d.Unite,Avant=solde,Apres=apres,Grade=d.Apres.Grade});
                mandat.Grade=d.Apres.Grade/1000;
                mandat.Terminer(EtatMandat32.Forme,W.Turn);
                termine=true;
                return true;
            }finally{
                if(!termine && d.Etat>=Etat31.EnCours)S.Cash.Frozen=true;
                S.EndPayment();
            }
        }
    }
}
