using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace Concert {
    sealed partial class Resolution {
        // Une ancienne voix peut être certaine sans que son tour le soit.
        [JsonIgnore] internal int[] Dates136;
        internal bool Deposer136(int siege,int niveau,int tour){
            if(tour<Opened || tour>=Closing || niveau<0 || niveau>3 ||
               siege<0 || siege>=Votes.Length || Votes[siege]!=Silent)return false;
            if(Dates136==null)Dates136=Enumerable.Repeat(-1,Votes.Length).ToArray();
            Votes[siege]=niveau;
            Dates136[siege]=tour;
            return true;
        }
        internal int? Tour136(int siege){
            if(Dates136==null || Votes[siege]<0 || Dates136[siege]<Opened || Dates136[siege]>=Closing)return null;
            return Dates136[siege];
        }
    }

    sealed partial class Hearing {
        internal int? TourPersonnel136;
    }

    sealed partial class Records {
        // Un scrutin peut figurer à la fois parmi les mandats et dans les archives.
        // L'identifiant est suivi d'un tour par siège. -1 ne crée aucun bulletin.
        string Emballer136(Envelope bloc){
            string precedent=Emballer135(bloc);
            var scrutins=bloc.ArchivesVotes132==null?Resolutions:Resolutions.Concat(Archives132);
            var lignes=scrutins.Where(r=>r.Dates136!=null).GroupBy(r=>r.Id)
                .Select(g=>new[]{g.Key}.Concat(g.First().Dates136).ToArray()).ToArray();
            if(lignes.Length==0)return precedent;
            string texte=JsonConvert.SerializeObject(lignes,Settings);
            bloc.Depots136=Hash(bloc.Checksum+bloc.ControleVotes132+texte)+texte;
            string complet=JsonConvert.SerializeObject(bloc,Settings);
            return Encoding.UTF8.GetByteCount(complet)<=MaxBytes?complet:precedent;
        }

        void RelireDates136(Envelope bloc){
            string brut=bloc.Depots136 as string;
            int max=Resolutions.Count+Archives132.Count;
            if(brut==null || brut.Length<=64 || brut.Length>66+max*(2+11*(1+Count)))return;
            string texte=brut.Substring(64);
            if(brut.Substring(0,64)!=Hash(bloc.Checksum+bloc.ControleVotes132+texte))return;
            try{
                var lignes=JsonConvert.DeserializeObject<int[][]>(texte,Settings);
                if(lignes==null || lignes.Length>max || lignes.Any(l=>l==null || l.Length!=Count+1) ||
                   lignes.Select(l=>l[0]).Distinct().Count()!=lignes.Length ||
                   JsonConvert.SerializeObject(lignes,Settings)!=texte)return;
                var scrutins=Resolutions.Concat(Archives132).ToLookup(r=>r.Id);
                foreach(var ligne in lignes){
                    var r=scrutins[ligne[0]].FirstOrDefault();
                    if(r==null)return;
                    for(int i=0;i<Count;i++){
                        int t=ligne[i+1];
                        if(t!=-1 && (r.Votes[i]<0 || t<r.Opened || t>=r.Closing || t>Turn))return;
                    }
                }
                // Ne publier aucune ligne avant validation de l'ensemble.
                foreach(var ligne in lignes)
                    foreach(var r in scrutins[ligne[0]])r.Dates136=ligne.Skip(1).ToArray();
            }catch(Exception e) when(e is JsonException || e is OverflowException || e is FormatException){
                // Les choix et le journal restent lisibles sans les dates.
            }
        }
    }

    static partial class Guide128 {
        internal static string Depot136(Panel p,Hearing h){
            if(h.Reader!=p.Who || p.Who<0 || h.CanCall || h.MyVote==Resolution.Outside)return "";
            if(h.MyVote==Resolution.Silent)return p.Turn<h.Closing?"":T128(
                "Vous n’avez pas voté.","You did not vote.","Ihr habt nicht abgestimmt.","No votaste.",
                "Non hai votato.","Você não votou.","Nie oddano głosu.","Вы не голосовали.",
                "Oy kullanmadınız.","투표하지 않았습니다.","你未投票。","你未投票。");
            if(!h.TourPersonnel136.HasValue)return T128(
                "Tour de votre vote inconnu","Your voting turn is unknown","Runde Eurer Stimmabgabe unbekannt",
                "Se desconoce en qué turno votaste","Turno del tuo voto sconosciuto","Turno do seu voto desconhecido",
                "Tura oddania głosu nieznana","Ход вашего голосования неизвестен","Oy verdiğiniz tur bilinmiyor",
                "투표한 턴을 알 수 없습니다.","你的投票回合未知。","你的投票回合未知。");
            return String.Format(T128(
                "Vous avez voté au tour {0}.","You voted on turn {0}.","Ihr habt in Runde {0} abgestimmt.",
                "Votaste en el turno {0}.","Hai votato al turno {0}.","Você votou no turno {0}.",
                "Głos oddano w turze {0}.","Вы проголосовали на ходу {0}.","{0}. turda oy kullandınız.",
                "{0}턴에 투표했습니다.","你在第{0}回合投票。","你在第{0}回合投票。"),h.TourPersonnel136.Value);
        }
    }
}
