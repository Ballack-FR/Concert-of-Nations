using System;
using System.Linq;
namespace Concert {
    sealed partial class Council {
        bool SuiviPossible33=>W.Turn==S.Turn && S.LastTick==W.Turn && Rules109.Enabled(Modules109.Support) &&
            !S.Cash.Frozen && S.CanStore(S.SnapshotSequence);
        bool Defiance33(int i,int j)=>Rules109.Enabled(Modules109.Support) &&
            S.Incidents33.Any(x=>x.Victime==i && x.Parrain==j && x.Litige(W.Turn));
        bool Solvable33(int i)=>W.Active(i) && W.Bank.Raw(i)>=Dossier31.CoutBrut;
        bool Creditable33(int j)=>W.Active(j) && W.Bank.Raw(j)<=int.MaxValue-Dossier31.CoutBrut;
        void Publier33(Panel p){
            if(!SuiviPossible33 || p.Who!=W.User || !W.Active(p.Who))return;
            p.Solvable33=Solvable33(p.Who);
            p.Incidents33=S.Incidents33.Where(x=>(x.Victime==p.Who || x.Parrain==p.Who && x.Demande>=0) &&
                W.Met(x.Parrain,x.Victime)).Select(x=>x.Copie(x.Parrain==p.Who && x.Attend(p.Who) &&
                    p.Solvable33 && Creditable33(x.Victime))).ToArray();
            if(p.Incidents33.Length>0)p.Clandestin32=true;
        }
        // Un seul chemin de validation et de règlement pour la simulation et les ordres du joueur.
        internal bool Repondre33(int i,int autre,int id,Act choix){
            if(!SuiviPossible33 || !W.Met(i,autre))return false;
            var x=S.Incidents33.Find(d=>d.Id==id && d.Autre(i)==autre);
            if(x==null || !x.Accepte(i,choix) || W.Turn>x.Limite ||
                choix==Act.Reparer33 && (!Solvable33(i) || !Creditable33(autre)))return false;
            S.BeginPayment();
            try{
                if(choix==Act.Protester33){
                    x.Demande=W.Turn;x.Limite=W.Turn+2;x.Etat=EtatIncident33.Protestation;
                    return true;
                }
                if(choix==Act.Reparer33 && S.Cash.Pay(W.Bank,x.Cle,W.Turn,i,autre,Incident33.Montant)!=Outcome.Paid)
                    return false;
                x.Resolution=W.Turn;
                x.Etat=choix==Act.Reparer33?EtatIncident33.Repare:choix==Act.Refuser33?EtatIncident33.Refuse:EtatIncident33.Classe;
                return true;
            }finally{S.EndPayment();}
        }
        internal bool Suivre33(){
            if(!SuiviPossible33)return false;
            bool change=false;
            if(S.Signaux33.Count!=0){
                S.BeginPayment();
                try{
                    foreach(int id in S.Signaux33){
                        var a=S.Mandats32.Find(m=>m.Id==id);
                        if(a==null || a.Etat!=EtatMandat32.Forme || S.Incidents33.Any(z=>z.Id==id) ||
                           !S.Formations31.Any(r=>r.Action==a.Action && r.Auteur==a.Auteur && r.Victime==a.Cible &&
                              r.Tour==a.Resolution && r.Avant-(long)r.Apres==Dossier31.CoutBrut))continue;
                        S.Incidents33.Add(new Incident33{Id=id,Parrain=a.Auteur,Victime=a.Cible,
                            Ouverture=a.Resolution,Limite=a.Resolution+2});
                    }
                    S.Signaux33.Clear();
                    change=true;
                }finally{S.EndPayment();}
            }
            foreach(var x in S.Incidents33){
                if(x.Resolution>=0)continue;
                bool demande=x.Etat==EtatIncident33.Protestation;
                if(W.Turn>x.Limite){
                    S.BeginPayment();
                    try{
                        x.Etat=demande?EtatIncident33.Expire:EtatIncident33.Classe;
                        x.Resolution=demande?x.Limite+1:x.Limite;
                        change=true;
                    }finally{S.EndPayment();}
                    continue;
                }
                // Une décision au plus par dossier et par tour. Aucun choix automatique pour les humains.
                int i=demande?x.Parrain:x.Victime,j=x.Autre(i);
                if(W.Turn<=x.Limite-2 || !W.Met(i,j) || W.Countries[i].Human)continue;
                bool paix=W.AtPeace(i,j);
                Act choix=demande?
                    (paix && Budget32(i) && Creditable33(j) && !Facing(i,j)?Act.Reparer33:Act.Refuser33):
                    (W.Friends(i,j) && Trust(i,j)>0?Act.Classer33:Act.Protester33);
                change|=Repondre33(i,j,x.Id,choix);
            }
            return change;
        }
    }
}
