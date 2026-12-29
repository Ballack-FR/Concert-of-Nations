using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Concert {
    enum EtatIncident33 { Decouverte, Protestation, Classe, Repare, Refuse, Expire }
    sealed class Incident33 {
        public int Id,Parrain,Victime,Ouverture,Limite,Resolution=-1,Demande=-1;
        public EtatIncident33 Etat;
        internal bool PaiementPossible;
        internal const int Montant=Dossier31.CoutBrut/1000;
        internal string Cle=>"reparation33-"+Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
        internal int Autre(int i)=>i==Parrain?Victime:i==Victime?Parrain:-1;
        internal bool Attend(int i)=>Etat==EtatIncident33.Decouverte?i==Victime:Etat==EtatIncident33.Protestation && i==Parrain;
        internal bool Accepte(int i,Act action)=>Attend(i) && (i==Victime?
            action==Act.Protester33 || action==Act.Classer33:action==Act.Reparer33 || action==Act.Refuser33);
        internal bool Litige(int tour)=>Etat==EtatIncident33.Protestation && tour>=Demande && tour<=Limite+12L ||
            (Etat==EtatIncident33.Refuse || Etat==EtatIncident33.Expire) && tour>=Resolution && tour-Resolution<12;
        internal Incident33 Copie(bool possible){
            var x=(Incident33)MemberwiseClone();x.PaiementPossible=possible;return x;
        }
    }
    sealed partial class Records {
        // Un signal peut arriver avant le premier passage de la simulation du tour.
        // On réutilise la clé du mandat. Aucun objet du monde ne passe dans le journal.
        public List<int> Signaux33=new List<int>();
        public List<Incident33> Incidents33=new List<Incident33>();
        internal bool Signaler33(Mission31 m,int t){
            if(m.Partie!=Game || t<Turn || t>Turn+1L || t>int.MaxValue-5 ||
               !Rules109.Enabled(Modules109.Support) || !CanStore(SnapshotSequence))return false;
            var a=Mandats32.Find(x=>x.Action!=0 && x.Resolution==t && x.Identite(Game).Equals(m) &&
                (x.Etat==EtatMandat32.Ouvert || x.Etat==EtatMandat32.Forme));
            if(a==null || Signaux33.Contains(a.Id) || Incidents33.Any(x=>x.Id==a.Id))return false;
            BeginPayment();
            try{Signaux33.Add(a.Id);return true;}finally{EndPayment();}
        }
        void ControlerIncidents33(){
            if(Signaux33==null || Incidents33==null)throw new InvalidDataException("Dossiers absents");
            var mandats=Mandats32.ToDictionary(a=>a.Id);
            var ids=new HashSet<int>();
            foreach(int id in Signaux33)
                if(!ids.Add(id) || !mandats.TryGetValue(id,out var m) || m.Action==0 || m.Resolution<0 ||
                    m.Resolution>int.MaxValue-5 || m.Etat!=EtatMandat32.Ouvert && m.Etat!=EtatMandat32.Forme)
                    throw new InvalidDataException("Signal sans mission");
            var recus=Cash.Entries.Where(r=>r.Id.StartsWith("reparation33-",StringComparison.Ordinal)).ToLookup(r=>r.Id);
            int payes=0;
            foreach(var x in Incidents33){
                if(x==null || !ids.Add(x.Id) || !mandats.TryGetValue(x.Id,out var a) ||
                    a.Etat!=EtatMandat32.Forme || a.Auteur!=x.Parrain || a.Cible!=x.Victime ||
                    x.Ouverture!=a.Resolution || x.Ouverture>int.MaxValue-5 ||
                    !Enum.IsDefined(typeof(EtatIncident33),x.Etat) ||
                    (x.Etat==EtatIncident33.Decouverte || x.Etat==EtatIncident33.Classe?
                        x.Demande!= -1:x.Demande<x.Ouverture || x.Demande>x.Ouverture+2 || x.Demande>Turn) ||
                    x.Limite!=(x.Demande<0?x.Ouverture:x.Demande)+2 ||
                    (x.Etat==EtatIncident33.Decouverte || x.Etat==EtatIncident33.Protestation?
                        x.Resolution!= -1:x.Resolution>Turn || x.Resolution<(x.Demande<0?x.Ouverture:x.Demande) ||
                        (x.Etat==EtatIncident33.Expire?x.Resolution!=x.Limite+1:x.Resolution>x.Limite)))
                    throw new InvalidDataException("Incident incohérent");
                if(x.Etat!=EtatIncident33.Repare)continue;
                payes++;
                var r=recus[x.Cle].FirstOrDefault();
                if(r==null || r.From!=x.Parrain || r.To!=x.Victime || r.Turn!=x.Resolution ||
                   r.Amount!=Incident33.Montant || recus[x.Cle].Count()!=1)throw new InvalidDataException("Réparation non vérifiée");
            }
            if(payes!=recus.Count)throw new InvalidDataException("Réparation orpheline");
        }
    }
    sealed partial class Panel {
        internal Incident33[] Incidents33=Array.Empty<Incident33>();
        internal bool Solvable33;
    }
}
