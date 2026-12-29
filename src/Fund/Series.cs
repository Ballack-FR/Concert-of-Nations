using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace Concert {
    // Un seul siège. Aucun chiffre d'un autre empire dans le relevé sauvegardé.
    sealed class Releve132 {
        public readonly int Who,Turn,Reserve,Capital,Rating;
        [JsonConstructor]
        internal Releve132(int who,int turn,int reserve,int capital,int rating){
            Who=who;Turn=turn;Reserve=reserve;Capital=capital;Rating=rating;
        }
    }

    sealed partial class Records {
        internal const int Horizon132=256;
        // Écriture par remplacement. Une sauvegarde peut lire la version précédente
        // en entier, jamais un tableau en cours de modification.
        [JsonIgnore] volatile Releve132[] observations132;
        internal void Observer132(Panel p){
            if(p==null || p.Revision<0 || p.Turn!=Turn || p.Who<0 || p.Who>=Count ||
               !Rules109.Enabled(Rules109.Debt))return;
            bool fonds=Rules109.Enabled(Modules109.Fund) && (p.Era>=5 || p.Quota>0);
            int reserve=fonds?p.Reserve:-1,capital=fonds?p.Capital:-1;
            var old=observations132??Array.Empty<Releve132>();
            int end=old.Length;
            if(end>0){
                var last=old[end-1];
                if(last.Who!=p.Who || last.Turn>Turn)end=0;
                else if(last.Turn==Turn){
                    if(last.Reserve==reserve && last.Capital==capital && last.Rating==p.Rating){
                        p.Releves132=old;return;
                    }
                    end--;
                }
            }
            int start=0;
            while(start<end && old[start].Turn<=Turn-Horizon132)start++;
            var next=new Releve132[end-start+1];
            Array.Copy(old,start,next,0,end-start);
            next[next.Length-1]=new Releve132(p.Who,Turn,reserve,capital,p.Rating);
            observations132=next;
            p.Releves132=next;
        }

        // Extension facultative de l'enveloppe, hors du corps comptable. Une
        // adjudication qui teste Pack() conserve exactement le même budget.
        string Emballer132(Envelope block){
            var rows=observations132;
            if(rows!=null){
                block.Series132=JsonConvert.SerializeObject(rows,Settings);
                block.Controle132=Hash(block.Checksum+block.Series132);
                string full=JsonConvert.SerializeObject(block,Settings);
                if(Encoding.UTF8.GetByteCount(full)<=MaxBytes)return full;
                block.Series132=block.Controle132=null;
            }
            return JsonConvert.SerializeObject(block,Settings);
        }
        void Relire132(Envelope block){
            if(string.IsNullOrEmpty(block.Series132) || block.Series132.Length>Horizon132*128 ||
               block.Controle132!=Hash(block.Checksum+block.Series132))return;
            Releve132[] rows;
            try{rows=JsonConvert.DeserializeObject<Releve132[]>(block.Series132,Settings);}
            catch(JsonException){return;}
            if(rows==null || rows.Length==0 || rows.Length>Horizon132)return;
            int prior=-1;
            foreach(var r in rows){
                if(r==null || r.Who<0 || r.Who>=Count || r.Who!=rows[0].Who ||
                   r.Turn<=prior || r.Turn>Turn || r.Rating<0 || r.Rating>100 ||
                   r.Reserve< -1 || r.Reserve>int.MaxValue/1000 || r.Capital< -1 ||
                   r.Capital>FundRule16.MaxReserve || (r.Capital<0)!=(r.Reserve<0))return;
                prior=r.Turn;
            }
            observations132=rows;
        }
    }

    sealed class Point132 {
        internal readonly int Turn,Reserve,Capital;
        readonly Dictionary<int,int> notes=new Dictionary<int,int>();
        internal Point132(int turn,Releve132 r=null){
            Turn=turn;Reserve=r?.Reserve??-1;Capital=r?.Capital??-1;
            if(r!=null)notes.Add(r.Who,r.Rating);
        }
        // Zéro est une mesure. Une absence n'est jamais un zéro.
        internal int Rating(int empire)=>notes.TryGetValue(empire,out int n)?n:-1;
        internal void Publier(Docket d){
            if(!notes.ContainsKey(d.Borrower))notes.Add(d.Borrower,d.Score);
        }
    }

    sealed partial class Panel {
        internal Releve132[] Releves132=Array.Empty<Releve132>();
        Point132[] courbes132;
        internal Point132[] Series132=>courbes132??(courbes132=Courbes132());
        Point132[] Courbes132(){
            if(Releves132.Length==0)return Array.Empty<Point132>();
            var byTurn=new SortedDictionary<int,Point132>();
            foreach(var r in Releves132)if(r.Who==Who)byTurn.Add(r.Turn,new Point132(r.Turn,r));
            // Le Fonds date la note à la demande ou à la révision acceptée.
            // Les dossiers de ce panneau sont déjà triés par priorité et par
            // identifiant décroissant. Ne jamais prolonger la note sur les jours suivants.
            if(Quota>0)foreach(var d in Dockets){
                if(d.Borrower==Who || d.Stage==Decision.Revision || d.Close<3 ||
                   !d.Seats.Any(s=>s.Empire==Who) || !Links.Any(l=>l.Empire==d.Borrower))continue;
                int turn=d.Close-3;
                if(turn<=Turn-Records.Horizon132 || turn>Turn)continue;
                if(!byTurn.TryGetValue(turn,out var point))byTurn.Add(turn,point=new Point132(turn));
                point.Publier(d);
            }
            return byTurn.Values.ToArray();
        }
    }
}
