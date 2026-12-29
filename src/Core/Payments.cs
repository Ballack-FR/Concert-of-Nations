using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;

namespace Concert {
    // All values returned by Raw are thousandths of a money unit. Native changes use whole units.
    interface IBank { int Count{get;} int Raw(int who); void Add(int who,int units); }
    enum Outcome { Invalid, Paid, Duplicate, Poor, Conflict, RolledBack, Frozen }

    sealed class Receipt {
        public string Id;
        public int Turn, From, To, Amount, DebitBefore, DebitAfter, CreditBefore, CreditAfter;
        internal Receipt Local(int user){
            if(user!=From && user!=To)return null;
            return new Receipt{Id=Id,Turn=Turn,From=From,To=To,Amount=Amount,
                DebitBefore=From==user?DebitBefore:0,DebitAfter=From==user?DebitAfter:0,
                CreditBefore=To==user?CreditBefore:0,CreditAfter=To==user?CreditAfter:0};
        }
        public bool Valid(int count,int now) {
            return Ledger.Valid(Id,Turn,From,To,Amount,count) && Turn<=now &&
                DebitAfter>=0 && (long)DebitBefore-DebitAfter==Amount*1000L &&
                (long)CreditAfter-CreditBefore==Amount*1000L;
        }
    }

    sealed class Ledger {
        public bool Frozen;
        public List<Receipt> Entries=new List<Receipt>();
        [JsonIgnore] readonly Dictionary<string,Receipt> index=new Dictionary<string,Receipt>(StringComparer.Ordinal);
        public const int Limit=2000000;
        internal static bool Valid(string id,int turn,int from,int to,int units,int count) {
            return !String.IsNullOrWhiteSpace(id) && id.Length<=80 && turn>=0 && from!=to &&
                from>=0 && from<count && to>=0 && to<count && units>0 && units<=Limit;
        }
        static string Key(string id,int turn) {return turn.ToString(CultureInfo.InvariantCulture)+":"+id;}
        internal int Paid(string id,int turn)=>index.TryGetValue(Key(id,turn),out var r)?r.Amount:0;
        public void Check(int count,int turn) {
            index.Clear();
            if(Entries==null)throw new InvalidDataException("Journal manquant");
            foreach(var r in Entries){
                if(r==null || !r.Valid(count,turn) || index.ContainsKey(Key(r.Id,r.Turn)))
                    throw new InvalidDataException("Reçu invalide ou dupliqué");
                index.Add(Key(r.Id,r.Turn),r);
            }
        }
        // Never undo a third-party change. Compensate only a precisely identified native delta.
        static bool Restore(IBank bank,int who,int balance,int delta){
            try {
                int observed=bank.Raw(who);
                if(observed==balance) return true;
                if(observed!=balance+delta*1000L) return false;
                bank.Add(who,-delta);
                return bank.Raw(who)==balance;
            } catch {return false;}
        }
        public Outcome Pay(IBank bank,string id,int turn,int from,int to,int units) {
            if(Frozen)return Outcome.Frozen;
            if(!Valid(id,turn,from,to,units,bank.Count))return Outcome.Invalid;
            if(index.Count!=Entries.Count) Check(bank.Count,turn);
            string key=Key(id,turn);
            Receipt prior;
            if(index.TryGetValue(key,out prior))return prior.From==from && prior.To==to && prior.Amount==units ? Outcome.Duplicate : Outcome.Conflict;
            int a=bank.Raw(from), b=bank.Raw(to);
            long raw=units*1000L;
            if(a<raw)return Outcome.Poor;
            if((long)b+raw>int.MaxValue)return Outcome.Invalid;
            var r=new Receipt{Id=id,Turn=turn,From=from,To=to,Amount=units,DebitBefore=a,CreditBefore=b};
            bool creditAttempted=false;
            try {
                bank.Add(from,-units);
                if(bank.Raw(from)!=a-raw || bank.Raw(to)!=b) throw new InvalidOperationException("Débit inattendu");
                creditAttempted=true;
                bank.Add(to,units);
                r.DebitAfter=bank.Raw(from);
                r.CreditAfter=bank.Raw(to);
                if(!r.Valid(bank.Count,turn))throw new InvalidOperationException("Crédit inattendu");
            } catch {
                // Refund the payer only when the other side is known to have no gain.
                // A coincident credit before our own attempt is never ours to reverse.
                if(Restore(bank,to,b,creditAttempted?units:0) && Restore(bank,from,a,-units)) return Outcome.RolledBack;
                Frozen=true;
                return Outcome.Frozen;
            }
            Entries.Add(r);
            index.Add(key,r);
            return Outcome.Paid;
        }
    }
}
