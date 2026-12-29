using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Concert {
    sealed partial class Records {
        // Une ligne par siège actif et éligible. Après l'identifiant viennent les
        // soldes de LastTick, LastTick-1 et LastTick-2, sans franchir de lacune.
        [JsonIgnore] volatile int[][] nets135;
        const int LimiteNet135=2147484; // Int32 natif en millièmes, arrondi à l'unité.
        static bool NetValide135(int n)=>n>=-LimiteNet135 && n<=LimiteNet135;

        internal void OublierNet135(){nets135=null;}
        internal void ObserverNet135(Frame w,int precedent){
            var avant=precedent==Turn-1?nets135:null;
            var lignes=new List<int[]>(Count);
            for(int i=0;i<Count;i++){
                var p=w.Countries[i];
                if(!w.Active(i) || p.Era<5 || !p.IncomeRaw.HasValue || !NetValide135(p.Net))continue;
                var passe=avant==null?null:Array.Find(avant,r=>r[0]==i);
                int n=passe==null?0:Math.Min(2,passe.Length-1);
                var ligne=new int[2+n];
                ligne[0]=i;ligne[1]=p.Net;
                if(n>0)Array.Copy(passe,1,ligne,2,n);
                lignes.Add(ligne);
            }
            nets135=lignes.Count==0?null:lignes.ToArray();
        }

        internal int NetPrudent135(int siege,int tour,int net){
            var lignes=nets135;
            if(lignes==null || tour<=0 || siege<0 || siege>=Count || !NetValide135(net))return net;
            int debut=tour==LastTick?2:tour-1==LastTick?1:0;
            if(debut==0)return net;
            var ligne=Array.Find(lignes,r=>r[0]==siege);
            if(ligne==null || debut>=ligne.Length)return net;
            long somme=net;
            int n=1;
            for(int j=debut;j<ligne.Length && n<3;j++){
                somme+=ligne[j];n++;
            }
            long marge=Math.Max(10L,Math.Abs((long)net)/2);
            return (int)Math.Max(net-marge,Math.Min((long)net,somme/n));
        }

        // L'enveloppe existante garde la priorité, séries et archives comprises.
        // Seule la copie locale de l'enveloppe reçoit l'extension facultative.
        string Emballer135(Envelope bloc){
            string base132=Emballer132(bloc);
            var lignes=nets135;
            if(lignes==null)return base132;
            string texte=JsonConvert.SerializeObject(lignes,Settings);
            bloc.Soldes135=Hash(bloc.Checksum+texte)+texte;
            string complet=JsonConvert.SerializeObject(bloc,Settings);
            return Encoding.UTF8.GetByteCount(complet)<=MaxBytes?complet:base132;
        }

        void RelireNet135(Envelope bloc){
            string brut=bloc.Soldes135 as string;
            if(LastTick<0 || brut==null || brut.Length<=64 || brut.Length>64+Count*34+2)return;
            string texte=brut.Substring(64);
            if(brut.Substring(0,64)!=Hash(bloc.Checksum+texte))return;
            try{
                var lignes=JsonConvert.DeserializeObject<int[][]>(texte,Settings);
                if(lignes==null || lignes.Length==0 || lignes.Length>Count ||
                   JsonConvert.SerializeObject(lignes,Settings)!=texte)return;
                int dernier=-1;
                foreach(var ligne in lignes){
                    if(ligne==null || ligne.Length<2 || ligne.Length>4 || ligne.Length-2>LastTick ||
                       ligne[0]<=dernier || ligne[0]>=Count)return;
                    dernier=ligne[0];
                    for(int i=1;i<ligne.Length;i++)if(!NetValide135(ligne[i]))return;
                }
                nets135=lignes;
            }catch(Exception e) when(e is JsonException || e is OverflowException || e is FormatException){
                // Une extension illisible ne remet pas en cause le journal financier.
            }
        }
    }
}
