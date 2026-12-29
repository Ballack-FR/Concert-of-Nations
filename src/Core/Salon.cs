using System;
namespace Concert {
    // All three cards affect only the current setup. Remember the custom draft even
    // when it contains zero or eight choices. Only the bit set goes into the save.
    sealed class Salon110 {
        internal const Modules109 Public=Modules109.All & ~Modules109.Bonds;
        internal bool Explicit {get;private set;}
        internal static bool Crisis(Modules109 options)=>(options&Modules109.Congress)!=0;
        internal bool WarnCard(int i)=>i==0 || i==1 && Crisis(custom);
        internal static string RowHint(Modules109 option,bool enabled,string hint)=>
            option==Modules109.Congress && !enabled?Choix125.Manual:hint;
        internal static readonly Modules109[] Flags={
            Modules109.Aid,Modules109.Credit,Modules109.Fund,Modules109.Trade,
            Modules109.Congress,Modules109.Support,Modules109.Mines,Modules109.Airports
        };
        internal static readonly string[] Labels={
            "A007","LbCredit","LbFund","LbTrade","LbCongress","LbSupport","LbMines","Ports15"
        };
        internal static readonly string[] Hints={
            "LbAidHint","LbCreditHint","LbFundHint","LbTradeHint","LbCongressHint",
            "LbSupportHint","LbMinesHint","LbAirHint"
        };
        internal static readonly string[] Names={"LbFull","LbCustom","LbOff"};
        internal static int Profile(Modules109 value)=>(value&Public)==Public?0:(value&Public)==Modules109.None?2:1;
        internal int Preset {get;private set;}
        Modules109 custom=Public;
        internal Modules109 Value=>Preset==1?custom:Preset==2?Modules109.None:Public;
        // The column already names the preset. The panel lists the individual choices.
        internal string ColumnHint {
            get{
                if(!Explicit)return Choix125.StartHelp;
                var options=Value;
                int count=0;
                foreach(var flag in Flags)if((options&flag)!=0)count++;
                if(count==0)return L.F("LbInactive");
                return Choix125.Summary(count)+"\n"+Choix125.Scope+
                    (Crisis(options)?"\n"+L.F("RulingIntro15"):"");
            }
        }
        internal void Select(int preset){
            if(preset<0 || preset>=Names.Length)throw new ArgumentOutOfRangeException(nameof(preset));
            Preset=preset;
            Explicit=true;
        }
        internal void Set(int row,bool enabled){
            var flag=Flags[row];
            custom=enabled?Value|flag:Value&~flag;
            Select(1);
        }
        // Never mutate saved arrays, or discard another mod added after us.
        internal static T[] Insert<T>(T[] source,int at,T value) where T:class {
            var next=new T[source.Length+1];
            Array.Copy(source,next,at);
            next[at]=value;
            Array.Copy(source,at,next,at+1,source.Length-at);
            return next;
        }
        internal static T[] Remove<T>(T[] source,T value) where T:class {
            int at=Array.FindIndex(source,x=>ReferenceEquals(x,value));
            if(at<0)return source;
            var next=new T[source.Length-1];
            Array.Copy(source,next,at);
            Array.Copy(source,at+1,next,at,next.Length-at);
            return next;
        }
    }
}
