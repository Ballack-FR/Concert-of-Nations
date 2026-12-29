using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Newtonsoft.Json;

namespace Concert {
    sealed partial class Records {
        public int Format=1;
        public string Game;
        public int Count,Turn;
        // Automatic saves can occur after the native turn increment but before the first simulation update.
        public int LastTick=-1;
        public Ledger Cash=new Ledger();
        public const int MaxBytes=16*1024*1024;
        public static Records New(string game,int count,int turn) {
            var r=new Records{Game=game,Count=count,Turn=turn};
            r.Check(game,count,turn);
            return r;
        }
        sealed class Envelope {
            public string Body,Checksum;
            [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
            public string ArchivesVotes132,ControleVotes132;
            [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
            public string Series132,Controle132;
            [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
            public object Soldes135;
            [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
            public object Depots136;
        }
        static readonly JsonSerializerSettings Settings=new JsonSerializerSettings{
            Culture=System.Globalization.CultureInfo.InvariantCulture,
            TypeNameHandling=TypeNameHandling.None, MaxDepth=32, CheckAdditionalContent=true,
            DateParseHandling=DateParseHandling.None, MetadataPropertyHandling=MetadataPropertyHandling.Ignore
        };
        static string Hash(string s) {
            using(var sha=SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-","");
        }
        partial void CheckAgreements();
        partial void CheckPolitics();
        partial void CheckLoans();
        partial void CheckFund();
        partial void CheckTreaties();
        partial void CheckTrade();
        void Check(string game,int n,int turn){
            Guid key;
            if(Format<1 || Format>3 || !Guid.TryParse(Game,out key) || key==Guid.Empty || Game!=game ||
                AuraSince< -1 || AuraSince>turn || Count!=n || Count<2 || Count>32 || Turn!=turn || turn<0 || LastTick>turn || LastTick< -1 || Cash==null)
                throw new InvalidDataException("Partie ou version incompatible");
            Cash.Check(n+2,turn);
            CheckAgreements();
            CheckMines();
            CheckPolitics();
            CheckLoans();
            CheckBonds();
            CheckFund();
            CheckTreaties();
            CheckTensions();
            CheckTrade();
            CheckObservations103();CheckResolutions();CheckPorts();CheckAirProjects();CheckProjets29();ControlerFormations31();ControlerMandats32();ControlerIncidents33();CheckRulings();
        }
        public string Pack(){
            int stamp=SnapshotSequence;
            if((stamp&1)!=0)throw new InvalidDataException("Règlement non terminé");
            Check(Game,Count,Turn);
            string body=JsonConvert.SerializeObject(this,Settings);
            string text=Emballer136(AjouterArchives132(new Envelope{Body=body,Checksum=Hash(body)}));
            if(Encoding.UTF8.GetByteCount(text)>MaxBytes)throw new InvalidDataException("Volume du journal excessif");
            if(SnapshotSequence!=stamp)throw new InvalidDataException("Règlement pendant la lecture du journal");
            return text;
        }
        public static Records Open(string packed,string game,int count,int turn){
            try {
                if(String.IsNullOrEmpty(packed) || Encoding.UTF8.GetByteCount(packed)>MaxBytes)throw new InvalidDataException("Taille du journal invalide");
                var block=JsonConvert.DeserializeObject<Envelope>(packed,Settings);
                if(block==null || String.IsNullOrEmpty(block.Body) || block.Checksum!=Hash(block.Body))throw new InvalidDataException("Journal altéré");
                var r=JsonConvert.DeserializeObject<Records>(block.Body,Settings);
                if(r==null)throw new InvalidDataException("Aucune donnée diplomatique");
                r.Check(game,count,turn);
                r.RelireArchives132(block);
                r.Relire132(block);
                r.RelireNet135(block);
                r.RelireDates136(block);
                return r;
            } catch(JsonException ex){throw new InvalidDataException("Journal illisible",ex);}
        }
    }
}
