using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
namespace Concert {
    internal enum EtatMandat32 { Ouvert, Annule, Expire, SansEffet, Forme, Suspendu }

    // Seulement des identifiants stables, jamais de référence au monde dans une sauvegarde.
    sealed class Naissance32 {
        public int Faction,Crise;
        public ulong Armee;
        public ulong[] Unites;
    }
    sealed class Mandat32 {
        public int Id,Auteur,Cible,Debut,Fin,Resolution=-1,Grade;
        public bool Humain;
        public EtatMandat32 Etat;
        public ulong Action,Agent,Escouade,District,Ville;
        public Naissance32 Preuve;
        // La même autorisation ne peut être engagée que par un seul appel au moteur.
        [Newtonsoft.Json.JsonIgnore] internal Dossier31 Capture;
        internal Mandat32 Resume()=>new Mandat32{Id=Id,Auteur=Auteur,Cible=Cible,Debut=Debut,Fin=Fin,
            Etat=Etat,Resolution=Resolution,Grade=Grade};
        internal bool Libre=>Etat==EtatMandat32.Ouvert && Action==0;
        internal void Terminer(EtatMandat32 etat,int tour){
            Etat=etat;Resolution=tour;Preuve=null;Capture=null;
        }
        internal Mission31 Identite(string partie)=>new Mission31(partie,Action,Agent,Escouade,District,Ville,Auteur,Cible);
        internal bool Correspond(Dossier31 d)=>Etat==EtatMandat32.Ouvert && Preuve!=null &&
            Identite(d.Mission.Partie).Equals(d.Mission) && Resolution==d.Tour &&
            Preuve.Crise==d.Crise && Preuve.Faction==d.Faction && Preuve.Armee==d.Armee &&
            Preuve.Unites.SequenceEqual(d.Recrues);
        internal Dossier31 Restaurer(string partie,int n,int solde){
            var p=Preuve;
            if(p==null || p.Crise<0 || p.Unites==null || p.Unites.Length>1024)return null;
            var m=Identite(partie);
            var d=Dossier31.Ouvrir(m,n,solde,0);
            return d!=null && d.Clore(m,Resolution,true,true,Ville,p.Faction,p.Armee,p.Unites,p.Unites.Length,1,p.Crise)?d:null;
        }
    }

    sealed partial class Records {
        public List<Mandat32> Mandats32=new List<Mandat32>();
        internal Dossier31 Ouvrir32(Mission31 m,int t,int solde){
            if(m.Partie!=Game || t<Turn || t>Turn+1L || !CanStore(SnapshotSequence) ||
                !Rules109.Enabled(Modules109.Support) || Mandats32.Any(x=>x.Action==m.Action) ||
                Formations31.Any(r=>r.Action==m.Action))return null;
            var a=Mandats32.Find(x=>x.Auteur==m.Auteur && x.Cible==m.Victime && x.Libre && x.Debut<=t && t<=x.Fin);
            if(a==null)return null;
            var d=Dossier31.Ouvrir(m,Count,solde,0);
            if(d==null)return null;
            BeginPayment();
            try{
                a.Action=m.Action;a.Agent=m.Agent;a.Escouade=m.Escouade;a.District=m.Cible;a.Ville=m.Ville;
                a.Resolution=t;a.Capture=d;
                return d;
            }finally{EndPayment();}
        }
        internal bool Observer32(Dossier31 d){
            if(d==null || d.Mission.Partie!=Game || d.Etat!=Etat31.Observe || d.Crise<0 ||
                d.Recrues.Length>1024 || !CanStore(SnapshotSequence))return false;
            var a=Mandats32.Find(x=>ReferenceEquals(x.Capture,d) && x.Resolution==d.Tour &&
                x.Identite(Game).Equals(d.Mission) && x.Preuve==null && x.Etat==EtatMandat32.Ouvert);
            if(a==null || Formations31.Any(r=>r.Armee==d.Armee) || Mandats32.Any(x=>x.Preuve?.Armee==d.Armee))return false;
            BeginPayment();
            try{
                a.Preuve=new Naissance32{Faction=d.Faction,Crise=d.Crise,Armee=d.Armee,Unites=(ulong[])d.Recrues.Clone()};
                a.Capture=null;
                return true;
            }finally{EndPayment();}
        }
        void ControlerMandats32(){
            var ids=new HashSet<int>();
            var actions=new HashSet<ulong>();
            var armees=new HashSet<ulong>();
            var ouverts=new HashSet<int>();
            var recus=Formations31.ToDictionary(r=>r.Action);
            if(Mandats32==null)throw new InvalidDataException("Mandats absents");
            foreach(var a in Mandats32){
                if(a==null || a.Id<1 || a.Id>Serial || !ids.Add(a.Id) || a.Auteur<0 || a.Auteur>=Count ||
                    a.Cible<0 || a.Cible>=Count || a.Auteur==a.Cible || a.Debut<1 || a.Debut>Turn+1L ||
                    (long)a.Fin-a.Debut!=11 || !Enum.IsDefined(typeof(EtatMandat32),a.Etat) ||
                    a.Resolution>Turn || a.Resolution< -1 || a.Action!=0 && (!actions.Add(a.Action) ||
                    Dossier31.Ouvrir(a.Identite(Game),Count,int.MaxValue,0)==null) ||
                    a.Action==0 && (a.Agent!=0 || a.Escouade!=0 || a.District!=0 || a.Ville!=0))
                    throw new InvalidDataException("Mandat incohérent");
                bool ouvert=a.Etat==EtatMandat32.Ouvert,forme=a.Etat==EtatMandat32.Forme;
                if(ouvert && (!ouverts.Add(32*a.Auteur+a.Cible) ||
                       (a.Action==0?a.Resolution!= -1:a.Resolution<a.Debut || a.Resolution>a.Fin)) ||
                    !ouvert && (a.Resolution<a.Debut-1 || a.Preuve!=null) ||
                    a.Etat==EtatMandat32.Expire && (a.Action!=0 || a.Resolution<=a.Fin) ||
                    a.Etat==EtatMandat32.Annule && a.Action!=0 ||
                    a.Etat==EtatMandat32.SansEffet && a.Action==0 ||
                    a.Preuve!=null && (a.Restaurer(Game,Count,int.MaxValue)==null || !armees.Add(a.Preuve.Armee) ||
                        Formations31.Any(recu=>recu.Armee==a.Preuve.Armee)) ||
                    !forme && (a.Grade!=0 || recus.ContainsKey(a.Action)) ||
                    forme && (a.Resolution<a.Debut || a.Resolution>a.Fin || !recus.TryGetValue(a.Action,out var r) ||
                        r.Auteur!=a.Auteur || r.Victime!=a.Cible || r.Tour!=a.Resolution || r.Grade/1000!=a.Grade))
                    throw new InvalidDataException("Preuve de formation incohérente");
            }
            if(Mandats32.Count(x=>x.Etat==EtatMandat32.Forme)!=recus.Count)
                throw new InvalidDataException("Reçu de formation sans mandat");
        }
    }
}
