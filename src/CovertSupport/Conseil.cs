using System;
using System.Linq;
namespace Concert {
    sealed partial class Frame {
        internal bool Capture32;
        internal bool[] Manipulation32=Array.Empty<bool>(),LectureImpossible33=Array.Empty<bool>();
    }
    sealed partial class Panel {
        internal bool Clandestin32,Manipulation32;
        internal long Manque33;
        internal Mandat32[] Mandats32=Array.Empty<Mandat32>();
        internal int[] Cibles32=Array.Empty<int>();
    }
    sealed partial class Council {
        bool Disponible32=>W.Capture32 && W.Rules.Inspected && W.Rules.Agents && !W.Rules.Peaceful &&
            W.Turn==S.Turn && Rules109.Enabled(Modules109.Support) && !S.Cash.Frozen;
        bool Adversaire32(int i,int j)=>Disponible32 && W.Met(i,j) &&
            W.Manipulation32.Length==W.Count && W.Manipulation32[i] &&
            (W.Relation[i,j]==2 && W.Relation[j,i]==2 || W.Relation[i,j]==7 && W.Relation[j,i]==7) &&
            Shield(i)?.Contains(j)!=true && Shield(j)?.Contains(i)!=true &&
            !S.Garanties31.Any(g=>g.Active(W.Turn) && (g.Garant==i && g.Protege==j || g.Garant==j && g.Protege==i));
        bool Eligible32(int i,int j)=>Perimetre125.Mandats && Adversaire32(i,j) && W.Turn<=int.MaxValue-12 && S.Serial<int.MaxValue &&
            !S.Mandats32.Any(m=>m.Auteur==i && m.Cible==j && m.Etat==EtatMandat32.Ouvert) && Budget32(i);
        internal bool Autoriser32(int i,int j){
            if(!Eligible32(i,j) || !S.CanStore(S.SnapshotSequence))return false;
            S.BeginPayment();
            try{
                S.Mandats32.Add(new Mandat32{Id=++S.Serial,Auteur=i,Cible=j,Humain=W.Countries[i].Human,Debut=W.Turn+1,Fin=W.Turn+12});
                return true;
            }finally{S.EndPayment();}
        }
        internal bool Annuler32(int i,int j,int id){
            if(!Disponible32 || !S.CanStore(S.SnapshotSequence))return false;
            var a=S.Mandats32.Find(x=>x.Id==id && x.Auteur==i && x.Cible==j && x.Libre);
            if(a==null)return false;
            S.BeginPayment();
            try{a.Terminer(EtatMandat32.Annule,W.Turn);return true;}
            finally{S.EndPayment();}
        }
        internal void Publier32(Panel p){
            if(!Disponible32 || !W.Active(p.Who) || p.Who!=W.User)return;
            p.Clandestin32=Perimetre125.Mandats || S.Mandats32.Any(m=>m.Auteur==p.Who);
            if(!Raising(p.Who) && !MarketDebt(p.Who))p.Manque33=Manque33(p.Who);
            p.Manipulation32=W.Manipulation32.Length==W.Count && W.Manipulation32[p.Who];
            p.Cibles32=p.Links.Where(x=>Eligible32(p.Who,x.Empire)).Select(x=>x.Empire).ToArray();
            p.Mandats32=S.Mandats32.Where(x=>x.Auteur==p.Who).Select(x=>x.Resume()).ToArray();
        }
        // Une IA choisit ses cibles à la fin du traitement du tour, sans lire les missions
        // ni les villes étrangères. Le moteur reste seul responsable de son agent.
        internal void Idees32(){
            if(!Perimetre125.Mandats || !Disponible32 || S.LastTick!=W.Turn)return;
            for(int i=0;i<W.Count;i++){
                if(!W.Active(i) || W.Countries[i].Human)continue;
                for(int j=0;j<W.Count;j++){
                    if(!Adversaire32(i,j))continue;
                    bool guerre=W.Relation[i,j]==7;
                    bool hostile=guerre || Facing(i,j) || Sanction(i,j)>0 || Sanction(j,i)>0;
                    if(!hostile || Risk(i)<(guerre?30:55))continue;
                    Autoriser32(i,j);
                }
            }
        }
        internal bool Suivre32(Func<Dossier31,Func<bool>,bool> former){
            if(W.Turn!=S.Turn || S.LastTick!=W.Turn || !S.CanStore(S.SnapshotSequence))return false;
            bool modifie=false;
            foreach(var a in S.Mandats32){
                if(a.Etat!=EtatMandat32.Ouvert || S.Cash.Frozen)continue;
                // Une panne de lecture ne prouve pas une perte de droits. Un mandat libre
                // reste borné par sa date, une formation incertaine ne sera jamais payée.
                if(a.Libre && W.Turn<=a.Fin && Rules109.Enabled(Modules109.Support) &&
                    (!W.Rules.Inspected || W.Rules.Agents && !W.Rules.Peaceful && (!W.Capture32 ||
                     W.LectureImpossible33.Length==W.Count && W.LectureImpossible33[a.Auteur])))continue;
                bool valide=Adversaire32(a.Auteur,a.Cible) && a.Humain==W.Countries[a.Auteur].Human;
                if(a.Libre && valide && W.Turn<=a.Fin)continue;
                modifie=true;
                if(valide && a.Preuve!=null && a.Resolution==W.Turn && a.Debut<=W.Turn && W.Turn<=a.Fin){
                    var d=a.Restaurer(S.Game,W.Count,W.Bank.Raw(a.Auteur));
                    if(d!=null && ReglerFormation31(d,former,a))continue;
                }
                if(S.Cash.Frozen)break;
                S.BeginPayment();
                try{
                    S.Signaux33.Remove(a.Id);
                    a.Terminer(!valide?EtatMandat32.Suspendu:a.Libre?EtatMandat32.Expire:EtatMandat32.SansEffet,W.Turn);
                }finally{S.EndPayment();}
            }
            return modifie;
        }
    }
}
