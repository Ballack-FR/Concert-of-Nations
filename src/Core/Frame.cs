using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed class Venture {internal ulong Id=0; internal int Price=0,PriceAtClose=0,Turns=0,Income=0;}
    sealed class Country {
        internal string Name="";
        internal bool Alive=true, Human=false;
        internal Regime Regime=Regime.Unknown;
        internal int Cities=0, Order=-1, Deficit=0, Capital=0;
        internal bool Revolution=false;
        internal int Forces=0,Era=0, Traits=0, Net=0, Wars=0;
        internal int AuraStock103=-1;
        internal int? IncomeRaw=null,Fame=null;
        internal bool Has(int flag){return (Traits & flag)!=0;}
    }
    sealed partial class Frame {
        public readonly Country[] Countries;
        public readonly int[,] Relation;
        // Instantané de la relation orientée en guerre, jamais publié ni sauvegardé.
        internal readonly byte[,] TradeRights139h;
        internal const byte Passage139h=4, Indisponible139h=128;
        public readonly IBank Bank;
        public int Turn, Speed=1000;
        internal Func<int,Venture[]> Projects=null;
        public IFields Fields=null;
        public IMarket Market=null;
        public IIntervention Response=null;
        public readonly Front[,] Fronts;
        public readonly Dispute[,] Disputes;
        int? boundSeat;
        public int User {get{
            if(boundSeat.HasValue){
                int seat=boundSeat.Value;
                return Active(seat) && Countries[seat].Human?seat:-1;
            }
            int only=-1;
            for(int i=0;i<Count;i++)if(Active(i) && Countries[i].Human){
                if(only>=0)return -1;
                only=i;
            }
            return only;
        }}
        internal Frame ForSeat(int seat){
            if(!Active(seat) || !Countries[seat].Human)return null;
            var view=(Frame)MemberwiseClone();
            view.boundSeat=seat;
            return view;
        }
        public int Count {get{return Countries.Length;}}
        public Frame(IBank bank,int turn,int? localSeat=null) {
            boundSeat=localSeat;
            Bank=bank;Turn=turn;
            Countries=Enumerable.Range(0,bank.Count).Select(i=>new Country{Name="Empire "+(i+1)}).ToArray();
            TradeRights139h=new byte[bank.Count,bank.Count];
            Relation=new int[bank.Count,bank.Count];Fronts=new Front[bank.Count,bank.Count];
            Disputes=new Dispute[bank.Count,bank.Count];
        }
        public bool Active(int i){return i>=0 && i<Count && Countries[i].Alive;}
        public bool Met(int a,int b){return a!=b && Active(a) && Active(b) && Relation[a,b]>=2 && Relation[a,b]<=7 && Relation[b,a]>=2 && Relation[b,a]<=7;}
        public bool AtPeace(int a,int b){return Met(a,b) && Relation[a,b]!=7 && Relation[b,a]!=7;}
        public bool Friends(int a,int b){return AtPeace(a,b) && (Relation[a,b]==3 || Relation[a,b]==4 || Relation[a,b]==5);}
    }
    sealed class Notice {
        public int Turn,A,B;
        public string Message;
        [Newtonsoft.Json.JsonIgnore] internal object Order119;
        public Notice Copy(){return (Notice)MemberwiseClone();}
    }
    sealed partial class Records {
        public int Serial;
        public List<Notice> History=new List<Notice>();
        public void Note(int a,int b,string message){
            History.Add(new Notice{Turn=Turn,A=a,B=b,Message=message});
            if(History.Count>400)History.RemoveRange(0,History.Count-400);
        }
    }

    sealed partial class Council {
        public readonly Records S;
        public readonly Frame W;
        public Council(Records state,Frame view) {
            if(view.Count!=state.Count || view.Turn<state.Turn)throw new InvalidOperationException("Contexte périmé");
            S=state; W=view;
        }
    }
}
