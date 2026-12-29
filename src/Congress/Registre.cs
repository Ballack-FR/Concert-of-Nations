using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace Concert {
    sealed partial class Records {
        internal const int LimiteArchives132=64;
        // Absent des anciens journaux. Les règles continuent de consulter Resolutions seules.
        [JsonIgnore] internal List<Resolution> Archives132=new List<Resolution>();
        // Extension facultative de la même enveloppe que les relevés. Le corps comptable
        // reste identique et son plafond prime toujours sur les données de présentation.
        Envelope AjouterArchives132(Envelope bloc){
            var liste=Archives132;
            if(liste.Count==0)return bloc;
            bloc.ArchivesVotes132=JsonConvert.SerializeObject(liste,Settings);
            bloc.ControleVotes132=Hash(bloc.Checksum+bloc.ArchivesVotes132);
            if(Encoding.UTF8.GetByteCount(JsonConvert.SerializeObject(bloc,Settings))>MaxBytes)
                bloc.ArchivesVotes132=bloc.ControleVotes132=null;
            return bloc;
        }
        void RelireArchives132(Envelope bloc){
            if(String.IsNullOrEmpty(bloc.ArchivesVotes132) || bloc.ArchivesVotes132.Length>LimiteArchives132*512 ||
               bloc.ControleVotes132!=Hash(bloc.Checksum+bloc.ArchivesVotes132))return;
            try{
                Archives132=JsonConvert.DeserializeObject<List<Resolution>>(bloc.ArchivesVotes132,Settings);
                VerifierArchives132();
            }catch(Exception e) when(e is JsonException || e is InvalidDataException){
                Archives132=new List<Resolution>();
            }
        }
        void VerifierArchives132(){
            if(Archives132==null || Archives132.Count>LimiteArchives132)
                throw new InvalidDataException("Historique des sanctions invalide");
            VerifierScrutins132(Archives132,true);
            int precedent=0;
            foreach(var r in Archives132){
                if(r.Retired || r.ClosedCards!=null || r.Closing>Turn || precedent>0 && r.Id>=precedent)
                    throw new InvalidDataException("Scrutin archivé invalide");
                var actif=Resolutions.Find(x=>x.Id==r.Id);
                if(actif!=null && (r.Attacker!=actif.Attacker || r.Defender!=actif.Defender ||
                   r.Opened!=actif.Opened || r.WarStart!=actif.WarStart || r.Requester!=actif.Requester ||
                   !r.Votes.SequenceEqual(actif.Votes)))
                    throw new InvalidDataException("Scrutin archivé incohérent");
                precedent=r.Id;
            }
        }
    }

    sealed partial class Panel {
        internal Hearing[] Archives132=Array.Empty<Hearing>();
    }
    sealed partial class Hearing {
        internal int[][] Suffrages132=Array.Empty<int[]>();
    }

    sealed partial class Council {
        // Une clôture observée sur ce front, jamais une décision déduite d'un scrutin interrompu.
        // Une fois enregistrée, la lecture reste possible après la paix et la saisine suivante.
        void Consigner132(){
            if(S.Turn!=W.Turn)return;
            var archives=S.Archives132;
            foreach(var r in S.Resolutions){
                if(W.Turn<r.Closing || r.Retired ||
                   archives.Count==Records.LimiteArchives132 && archives[archives.Count-1].Id>=r.Id ||
                   archives.Exists(a=>a.Id==r.Id) || !SameWar(r))continue;
                var copie=new Resolution{Id=r.Id,Attacker=r.Attacker,Defender=r.Defender,Requester=r.Requester,
                    WarStart=r.WarStart,Opened=r.Opened,Votes=(int[])r.Votes.Clone(),
                    Dates136=(int[])r.Dates136?.Clone()};
                archives=archives.Concat(new[]{copie}).OrderByDescending(a=>a.Id).Take(Records.LimiteArchives132).ToList();
            }
            S.Archives132=archives;
        }
        // Aucun décompte provisoire. Seules les identités rencontrées sont projetées.
        void ProjeterVotes132(Hearing h,Resolution r,Func<int,bool> known){
            if(W.Turn<r.Closing || h.Reader<0 || h.Reader>=W.Count)return;
            var connus=Enumerable.Range(0,W.Count).Where(k=>r.Votes[k]!=Resolution.Outside && known(k)).ToArray();
            h.Suffrages132=Hearing.Choix132.Select(v=>connus.Where(k=>r.Votes[k]==v).ToArray()).ToArray();
        }
        Hearing[] LireArchives132(int me,Func<int,bool> known){
            var resultats=new List<Hearing>();
            foreach(var r in S.Archives132){
                if(W.Turn<r.Closing || !known(r.Attacker) || !known(r.Defender) ||
                   me!=r.Attacker && me!=r.Defender && r.Votes[me]==Resolution.Outside)continue;
                int niveau=r.Result();
                var h=new Hearing{Reader=me,Id=r.Id,Target=r.Attacker,Victim=r.Defender,Since=r.WarStart,
                    Requester=r.Requester>=0 && known(r.Requester)?r.Requester:-1,Closing=r.Closing,Until=r.Until,
                    MyVote=r.Votes[me],TourPersonnel136=r.Tour136(me),Level=niveau,Needed=Math.Max(2,r.Votes.Count(v=>v!=Resolution.Outside)/2+1),
                    Support=r.Votes.Count(v=>v>=Math.Max(1,niveau))};
                ProjeterVotes132(h,r,known);
                resultats.Add(h);
            }
            return resultats.ToArray();
        }
    }
}
