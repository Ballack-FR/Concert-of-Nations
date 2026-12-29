using System.Collections.Generic;

namespace Concert {
    // The envelope owns only its selection and scroll position. Leave the underlying
    // tab, dossier, draft and partner untouched until the player chooses a letter.
    sealed class MailView115 {
        internal bool Active {get;private set;}
        internal int First;
        internal void Show(bool value){Active=value;First=0;}
        internal int Section(int tab)=>Active?-1:tab;
        internal int Group(int tab)=>Active?-1:Lobbies.Group(tab);
        internal static bool OnOpening(Panel p,int partner=-1)=>
            partner<0 && Dispatches.For(p).Length!=0;
    }

    static class EntryHelp115 {
        internal static string Congress()=>Agenda16.Both?L.F("AgendaHint16"):
            Agenda16.Enabled(9)?TabHelp96.Agenda(0):Agenda16.Enabled(7)?TabHelp96.Agenda(1):"";

        internal static string Embassy(int relation){
            var labels=new List<string>();
            void Include(Modules109 flag,string key){
                if(Rules109.Enabled(flag))labels.Add(L.F(key));
            }
            if(relation>=2 && relation<=6){
                Include(Modules109.Aid,"A007");
                Include(Modules109.Credit,"LbCredit");
                Include(Modules109.Support,"RelMore");
                Include(Modules109.Mines,"LbMines");
                Include(Modules109.Airports,"Ports15");
            }
            if(relation>=2 && relation<=7)Include(Modules109.Trade,"LbTrade");
            string body=L.F("NavRelations96");
            if(labels.Count>0)body+="\n"+string.Join("   ·   ",labels);
            return Tip16.Card(L.F("A001"),body);
        }
    }
}
