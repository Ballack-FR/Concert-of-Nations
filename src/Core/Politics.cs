using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
namespace Concert {
    enum Regime { Unknown, Council, Autocracy, Aristocracy, Republic, Monarchy, Absolute, Constitutional, SingleParty, Democracy, Oligarchy }
    enum Doctrine { Independence, Coalition, Regional, Solidarity, Loyalty, Expansion, Trade, Opportunism, Alignment, Neutrality, Principles, Revanche, Hegemony }

    sealed class Government {
        public Regime Rule;
        public Doctrine Policy;
        public int Term=1, Since, PreviousCities, PreviousCapital, LastLoss=-1, LastEnemy=-1, Defeats;
        public int Unrest, Calm, LastCrisis=-1, LastSuccession=-1, Observed=-1, PreviousEra, LastSwitch=-1;
        public bool Interim, Pending, Crisis, RevolutionEnded, Wear, DefeatCostly;
        public string Reason="Gouvernement en fonction";
        public string Direction="Mandat initial";
        public Government Copy(){return (Government)MemberwiseClone();}

        // Exact keys checked against the installed French localization, release 1.31.4851.
        static readonly string[] regimes={"Indéterminé","Petit conseil","Autocratie","Aristocratie","République","Monarchie","Monarchie absolue","Monarchie constitutionnelle","Parti unique","République démocratique","Oligarchie"};
        static readonly string[] doctrines={"Indépendance","Sécurité collective","Équilibre régional","Solidarité","Fidélité aux traités","Expansion","Ouverture commerciale","Opportunisme","Alignement protecteur","Neutralité","Défense des principes","Revanche","Hégémonie"};
        static readonly string[] aims={"Limiter la dépendance envers un seul partenaire","Mutualiser la défense et répartir son coût","Contenir un rival sans guerre lointaine","Secourir les partenaires fragiles","Honorer les garanties existantes","Accepter un risque offensif pour gagner du terrain","Garder les routes ouvertes et investir","Changer de camp pour une offre plus avantageuse","Obtenir la protection d’un partenaire puissant","Limiter les engagements de guerre","Privilégier les partenaires aux institutions proches","Se réarmer après une défaite","Attirer des clients par le crédit et les garanties"};
        public static string Label(Regime rule){return regimes[(int)rule];}
        public static string Label(Doctrine policy){return doctrines[(int)policy];}
        public static string Aim(Doctrine policy){return aims[(int)policy];}
        public static Regime Identify(IEnumerable<string> active){
            Regime result=Regime.Unknown;
            int depth=0;bool conflict=false;
            foreach(string k in active){
                if(String.IsNullOrEmpty(k) || k.Length!="Civics_Government02_Choice01".Length ||
                    !k.StartsWith("Civics_Government0",StringComparison.Ordinal) || k.Substring(19,8)!="_Choice0" ||
                    k[27]<'1' || k[27]>'2')continue;
                int branch=k[18]-'0';
                bool first=k[27]=='1';
                Regime choice;
                switch(branch){
                    case 2: choice=first?Regime.Council:Regime.Autocracy;break;
                    case 3: choice=first?Regime.Aristocracy:Regime.Republic;break;
                    case 4: choice=first?Regime.Aristocracy:Regime.Monarchy;break;
                    case 5: choice=first?Regime.Absolute:Regime.Constitutional;break;
                    case 6: choice=first?Regime.SingleParty:Regime.Democracy;break;
                    case 7: choice=first?Regime.Oligarchy:Regime.Democracy;break;
                    default:continue;
                }
                int priority=branch==2?1:branch<5?2:3;
                if(priority==depth && choice!=result)conflict=true;
                if(priority>depth){depth=priority;result=choice;conflict=false;}
            }
            return conflict?Regime.Unknown:result;
        }
    }

    sealed partial class Records {
        public Government[] Cabinets;
        partial void CheckPolitics(){
            // The first save format pre-dates mandates. They begin with the first observation.
            if(Cabinets==null)return;
            if(Cabinets.Length!=Count)throw new InvalidDataException("Nombre de mandats");
            foreach(var g in Cabinets){
                if(g==null)continue;
                if(g.Term<1 || g.Since<0 || g.Since>Turn || g.LastLoss>Turn || g.LastEnemy>=Count || g.LastEnemy< -1 ||
                   g.Observed>Turn || g.Defeats<0 || g.Calm<0 || g.Unrest<0 || g.Reason==null || g.Direction==null ||
                   !Enum.IsDefined(typeof(Regime),g.Rule) || !Enum.IsDefined(typeof(Doctrine),g.Policy))
                    throw new InvalidDataException("Mandat invalide");
            }
        }
        public void Lost(int who,int winner,int turn){
            if(who<0 || who>=Count || winner<0 || winner>=Count || who==winner || Cabinets==null || Cabinets[who]==null)return;
            var g=Cabinets[who];
            if(turn<g.LastLoss || (turn==g.LastLoss && winner==g.LastEnemy))return;
            g.LastEnemy=winner;g.LastLoss=turn;g.Defeats++;g.DefeatCostly=false;
        }
        public void Revolution(int who,bool start){
            if(who<0 || who>=Count || Cabinets==null || Cabinets[who]==null)return;
            var g=Cabinets[who];
            if(start)g.Interim=true;
            else if(g.Interim)g.RevolutionEnded=true;
        }
    }

    sealed partial class Council {
        static int Range(int n,int a=0,int b=100){return Math.Max(a,Math.Min(n,b));}
        public int Duration(int baseTurns){return Math.Max(1,(baseTurns*Range(W.Speed,250,4000)+500)/1000);}
        public Government Gov(int who){
            if(S.Cabinets==null)S.Cabinets=new Government[W.Count];
            if(S.Cabinets[who]!=null)return S.Cabinets[who];
            var c=W.Countries[who];
            var g=new Government{Since=W.Turn,Rule=c.Regime,PreviousEra=c.Era,PreviousCities=c.Cities,
                Pending=c.Human,Interim=c.Revolution};
            S.Cabinets[who]=g;
            g.Policy=Initial(who,c);
            return g;
        }
        Doctrine Initial(int i,Country c){
            if(c.Has(32) && (c.Has(128) || c.Has(256)))return Doctrine.Expansion;
            if(c.Has(8))return Doctrine.Loyalty;
            if(c.Has(65536))return Doctrine.Independence;
            if(c.Has(2))return Doctrine.Solidarity;
            if(c.Has(4))return Doctrine.Opportunism;
            if(c.Has(16))return c.Has(8192)?Doctrine.Trade:Doctrine.Neutrality;
            if(c.Has(32768))return Doctrine.Coalition;
            if(c.Has(32))return Doctrine.Regional;
            if(c.Has(131072))return Doctrine.Alignment;
            if(c.Has(2048))return Doctrine.Principles;
            // Do not use String.GetHashCode, which depends on the runtime.
            int seed=Guid.Parse(S.Game).ToByteArray()[0];
            return (Doctrine)((seed+i*7)%13);
        }
        public bool Choose(int who,Doctrine d){
            if(!W.Active(who) || !W.Countries[who].Human || who!=W.User || W.Turn!=S.Turn || !Enum.IsDefined(typeof(Doctrine),d))return false;
            var g=Gov(who);
            if(!g.Pending || g.Interim)return false;
            if(g.Direction==Government.Aim(g.Policy))g.Direction=Government.Aim(d);
            g.Pending=false;g.Policy=d;
            S.Note(who,who,"Orientation choisie • "+Government.Label(d));
            return true;
        }
        public int Risk(int i){
            var b=W.Countries[i];var g=Gov(i);
            int risk=45+(b.Has(128)?21:0)-(b.Has(64)?21:0)+(b.Has(32)?12:0)-(b.Has(16)?15:0)+(b.Has(256)?8:0);
            if(g.Policy==Doctrine.Expansion || g.Policy==Doctrine.Revanche || g.Policy==Doctrine.Hegemony)risk+=16;
            if(g.Policy==Doctrine.Neutrality || g.Policy==Doctrine.Trade)risk-=14;
            if(g.Crisis)risk-=42;
            if(g.Interim)risk-=23;
            return Range(risk,4,96);
        }
        partial void CreditExposure(int client,int patron,ref int credit);
        partial void DefenceExposure(int client,int patron,ref int cover);
        partial void TradeExposure(int client,int patron,ref int supply,ref bool byAir);
        public int[] Dependence(int client,int patron)=>Dependence(client,patron,out _);
        int[] Dependence(int client,int patron,out bool byAir){
            byAir=false;
            int flow=Leverage(client,patron),credit=0,cover=0,supply=0;
            if(W.AtPeace(client,patron)){
                flow=Math.Max(flow,IncomeExposure95(client,patron));
                CreditExposure(client,patron,ref credit);
                DefenceExposure(client,patron,ref cover);
                TradeExposure(client,patron,ref supply,ref byAir);
            }
            return new[]{flow,credit,cover,supply};
        }
        public int Clout(int client,int patron)=>Clout(Dependence(client,patron));
        static int Clout(int[] parts){
            int high=parts.Max();
            return Math.Min(95,high+(parts.Sum()-high)/3);
        }
        static int DiplomaticBand(int n){return Range((n+4)/5*5);}
        public int Pressure(int client,int patron)=>W.AtPeace(client,patron)?WeightedClout(client,patron,Clout(client,patron)):0;
        int WeightedClout(int client,int patron,int clout){
            if(!W.AtPeace(client,patron))return 0;
            var g=Gov(client);var c=W.Countries[client];
            int weight=60+(c.Has(8)?16:0)-(c.Has(65536)?17:0)+(c.Has(131072)?9:0)-(c.Has(4)?12:0);
            if(g.Policy==Doctrine.Independence || g.Policy==Doctrine.Hegemony)weight-=25;
            if(g.Policy==Doctrine.Alignment || g.Policy==Doctrine.Loyalty)weight+=15;
            if(g.LastEnemy==patron && W.Turn-g.LastLoss<=Duration(8))weight-=35;
            return clout*Range(weight,8,100)/100;
        }
        public bool FinanceWilling(int actor,int recipient){
            var g=Gov(actor);
            return W.AtPeace(actor,recipient) && !Facing(actor,recipient) && !g.Crisis && !g.Interim && Priority(actor,recipient)>=10;
        }
        partial void CreditCrisis(int who,ref bool distress);
        void ObserveGovernments(){
            for(int i=0;i<W.Count;i++){
                var b=W.Countries[i]; if(!b.Alive)continue;
                var g=Gov(i);
                if(g.Observed==W.Turn)continue;
                g.Observed=W.Turn;
                if(b.Revolution){
                    if(!g.Interim || g.Direction!="Intérim révolutionnaire")S.Note(i,i,"Intérim révolutionnaire • engagements conservés");
                    g.Interim=true;g.Direction="Intérim révolutionnaire";continue;
                }
                bool end=g.Interim || g.RevolutionEnded;
                bool change=b.Regime!=Regime.Unknown && g.Rule!=Regime.Unknown && b.Regime!=g.Rule;
                if(b.Regime!=Regime.Unknown || end)g.Rule=b.Regime;
                g.Interim=g.RevolutionEnded=false;
                bool fall=g.LastLoss>=0 && W.Turn-g.LastLoss<=Duration(3);
                // The native seat identifier can be reassigned to every empire on reload.
                // Keep the legacy field readable but require a real drop in the city count.
                if(fall && g.PreviousCities>b.Cities)g.DefeatCostly=true;
                bool debt=false;CreditCrisis(i,ref debt);
                bool unable=b.Deficit>=Duration(2) || debt;
                bool danger=fall && g.DefeatCostly || unable || b.Wars>0 && b.Cities==0 && g.PreviousCities>0;
                g.Unrest=b.Order>=0 && b.Order<30?g.Unrest+1:0;
                bool revolt=g.Unrest>=Math.Max(2,Duration(2));
                bool prior=g.Crisis;
                if(danger || revolt){
                    g.LastCrisis=W.Turn;g.Crisis=true;g.Calm=0;
                    g.Direction=unable?"Renégocier et préserver la trésorerie":fall?"Se replier et rechercher un accord":"Rétablir l’ordre public";
                }else if(g.Crisis && ++g.Calm>=Math.Max(2,Duration(2))){
                    g.Crisis=false;g.Wear=false;g.Direction="Reprise après stabilisation";
                }
                if(prior!=g.Crisis)S.Note(i,i,(g.Crisis?"Crise • ":"Sortie de crise • ")+g.Direction);
                int causes=(fall && g.DefeatCostly?1:0)+(revolt?1:0)+(unable?1:0);
                bool replace=causes>=2 && !g.Wear && (g.LastSuccession<0 || W.Turn-g.LastSuccession>=Duration(3));
                if(end || change || replace){
                    g.Term++;g.Since=W.Turn;g.LastSuccession=W.Turn;g.Wear=g.Crisis;
                    g.Reason=end?"Fin de révolution":change?"Réforme institutionnelle":"Crise politique";
                    g.Pending=b.Human;
                    if(!g.Pending){
                        if(fall && (b.Has(262144) || b.Has(32) && b.Has(128)))g.Policy=Doctrine.Revanche;
                        else if(b.Has(8))g.Policy=Doctrine.Loyalty;
                        else if(unable || b.Has(65536))g.Policy=b.Has(65536)?Doctrine.Independence:Doctrine.Trade;
                        else if(g.Rule==Regime.Democracy || g.Rule==Regime.Republic)g.Policy=Doctrine.Coalition;
                        else if(g.Rule==Regime.Absolute || g.Rule==Regime.SingleParty)g.Policy=Doctrine.Hegemony;
                        else g.Policy=fall?Doctrine.Neutrality:Initial(i,b);
                    }
                    g.Direction=g.Crisis?g.Direction:Government.Aim(g.Policy);
                    S.Note(i,i,"Mandat "+g.Term+" • "+g.Reason+" • "+(g.Pending?"orientation à choisir":Government.Label(g.Policy)));
                }
                if(b.Era!=g.PreviousEra && !g.Crisis && g.Term>0 && !end && !change)g.Direction="Nouvelle ère • réévaluation des partenaires";
                g.PreviousCities=b.Cities;g.PreviousCapital=0;g.PreviousEra=b.Era;
            }
        }
    }
}
