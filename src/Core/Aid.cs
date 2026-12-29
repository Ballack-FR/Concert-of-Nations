using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
namespace Concert {
    enum Phase { Waiting, Current, Done, Refused, Ended, Expired, Missed, Replaced }

    sealed class Aid {
        public int Id,From,To,By,Amount,Periods,Opened,Paid,Parent,Last=-1;
        public bool Exclusive;
        public GrantPurpose Purpose;
        public int Effect=-1;
        public Phase Status;
        public string Reason="";
        [JsonIgnore] internal string Obstacle139;
        public Aid Copy(){return (Aid)MemberwiseClone();}
        [JsonIgnore] public int Respondent {get{return By==From?To:From;}}
        [JsonIgnore] public string Key {get{return "a-"+Id;}}
        [JsonIgnore] public bool Live {get{return Status==Phase.Current || Status==Phase.Waiting;}}
    }

    sealed partial class Records {
        public List<Aid> Aids=new List<Aid>();
        partial void CheckAgreements() {
            if(Serial<0 || Aids==null || History==null || History.Count>400 ||
               History.Any(e=>e==null || e.Message==null || e.Turn>Turn)) throw new InvalidDataException("Historique invalide");
            var ids=new HashSet<int>();
            var payments=Cash.Entries.ToLookup(e=>e.Id);
            foreach(var a in Aids){
                if(a==null || a.Id<1 || a.Id>Serial || !ids.Add(a.Id) || !Enum.IsDefined(typeof(Phase),a.Status) ||
                   !Enum.IsDefined(typeof(GrantPurpose),a.Purpose) || a.Effect < -1 || a.Effect>100 ||
                   a.Effect>=0 && (a.Paid==0 || a.Effect%5!=0) ||
                   !Ledger.Valid(a.Key,a.Opened,a.From,a.To,a.Amount,Count) || a.Opened>Turn ||
                   (a.By!=a.From && a.By!=a.To) || a.Periods<1 || a.Periods>30 ||
                   a.Paid<0 || a.Paid>a.Periods || a.Paid!=payments[a.Key].Count() ||
                   a.Last!=payments[a.Key].Select(e=>e.Turn).DefaultIfEmpty(-1).Max() ||
                   payments[a.Key].Any(e=>e.From!=a.From || e.To!=a.To || e.Amount!=a.Amount || e.Turn<a.Opened) ||
                   a.Status==Phase.Current && (a.Paid==0 || a.Paid>=a.Periods) ||
                   a.Status==Phase.Done && a.Paid!=a.Periods || a.Status==Phase.Waiting && a.Paid!=0)
                    throw new InvalidDataException("Subvention incohérente");
            }
        }
    }

    sealed partial class Council {
        // Un seul motif public sur la copie du joueur. Aucun autre contrat n'est publié.
        Aid VueAide139(Aid accord,int siege){
            var a=accord.Copy();
            if(a.Status!=Phase.Waiting || a.Respondent!=siege)return a;
            if(!W.AtPeace(a.From,a.To))a.Obstacle139="B015";
            else if(ConflictingAid115(a.From,a.To))a.Obstacle139="I007";
            else if(siege==a.From && S.Aids.Any(v=>Brief.Replaces(a,v)))a.Obstacle139="H015";
            return a;
        }
        public Aid Offer(int who,int payer,int payee,int amount,int periods,bool exclusive=false){
            return Terms(who,payer,payee,amount,periods,exclusive,null);
        }
        public Aid Counter(int who,int id,int amount,int periods,bool exclusive){
            var a=S.Aids.Find(v=>v.Id==id);
            if(a==null || a.Parent!=0 || a.Status!=Phase.Waiting || a.Respondent!=who || !Fresh(a))return null;
            return Terms(who,a.From,a.To,amount,periods,exclusive,a);
        }
        Aid Terms(int who,int payer,int payee,int amount,int periods,bool exclusive,Aid previous){
            if(!Rules109.Enabled(Modules109.Aid))return null;
            if(W.Turn!=S.Turn || !S.Unchanged(S.CashSequence) || Sanction(payer,payee)>0 || !W.AtPeace(payer,payee) ||
               ConflictingAid115(payer,payee) || (who!=payer && who!=payee) ||
               periods<1 || periods>30 || amount<1 || amount>Ledger.Limit || exclusive && periods<2 ||
               (payer==who && W.Bank.Raw(payer)<amount*1000L) ||
               S.Aids.Any(a=>a!=previous && a.From==payer && a.To==payee && (a.Live || a.Opened==S.Turn || a.Last==S.Turn))) return null;
            var proposal=new Aid{Id=++S.Serial,From=payer,To=payee,By=who,Amount=amount,Periods=periods,Opened=S.Turn,Exclusive=exclusive};
            if(previous!=null){
                proposal.Parent=previous.Id;proposal.Purpose=previous.Purpose;
                Finish(previous,Phase.Replaced,"Contre-proposition n° "+proposal.Id);
            }
            S.Aids.Add(proposal);
            S.Note(payer,payee,"N° "+proposal.Id+" • "+(who==payer?"Offre":"Demande")+" de "+amount+" × "+periods+(exclusive?" avec exclusivité":""));
            return proposal;
        }
        void Finish(Aid a,Phase result,string reason){
            a.Status=result; a.Reason=reason;
            S.Note(a.From,a.To,"N° "+a.Id+" • "+reason);
        }
        bool Fresh(Aid a) {
            if(!W.AtPeace(a.From,a.To)){Finish(a,Phase.Ended,"Interruption des relations");return false;}
            if(a.Status==Phase.Waiting && W.Turn>=a.Opened+2){Finish(a,Phase.Expired,"Offre expirée");return false;}
            return true;
        }
        bool Installment(Aid a,Aid[] replaced=null,int before=0) {
            if(!S.Unchanged(S.CashSequence) || Sanction(a.From,a.To)>0 || a.Last>=W.Turn || ConflictingAid115(a.From,a.To))return false;
            S.BeginPayment();
            try{
                var result=S.Cash.Pay(W.Bank,a.Key,S.Turn,a.From,a.To,a.Amount);
                if(result!=Outcome.Paid){
                    Finish(a,Phase.Missed,result==Outcome.Poor?"Impayé • fonds insuffisants":"Règlement interrompu • "+result);
                    return false;
                }
                a.Paid++;a.Last=S.Turn;
                bool done=a.Paid==a.Periods;
                Finish(a,done?Phase.Done:Phase.Current,a.Amount+" versés • "+a.Paid+"/"+a.Periods+(done?" • terminé":""));
                if(replaced!=null){
                    foreach(var previous in replaced)Finish(previous,Phase.Replaced,"Remplacée par une nouvelle offre");
                    if(a.Periods>1)a.Effect=Math.Max(0,DiplomaticBand(Pressure(a.To,a.From))-before);
                }
                return true;
            }finally{S.EndPayment();}
        }
        public bool Answer(int who,int id,bool agree) {
            var a=S.Aids.Find(v=>v.Id==id);
            if(a==null || a.Status!=Phase.Waiting || a.Respondent!=who || S.Turn!=W.Turn || !S.Unchanged(S.CashSequence) || !Fresh(a))return false;
            if(!agree){Finish(a,Phase.Refused,"Proposition refusée");return true;}
            if(ConflictingAid115(a.From,a.To)){Finish(a,Phase.Refused,"Front ou alliance modifié");return false;}
            var incompatible=S.Aids.Where(v=>Brief.Replaces(a,v)).ToArray();
            // The recipient must be able to consent to a change of patron.
            if(incompatible.Length>0 && who!=a.To){Finish(a,Phase.Refused,"Accord à renégocier avec le bénéficiaire");return false;}
            int before=a.Periods>1?DiplomaticBand(Pressure(a.To,a.From)):0;
            return Installment(a,incompatible,before);
        }
        public bool EndAid(int who,int id) {
            var a=S.Aids.Find(v=>v.Id==id);
            if(a==null || !a.Live || (who!=a.From && who!=a.To) || S.Turn!=W.Turn ||
               a.Status==Phase.Waiting && (a.By!=who || W.Turn>=a.Opened+2))return false;
            Finish(a,Phase.Ended,a.Status==Phase.Current?"Résiliation pour les échéances futures":"Proposition retirée");
            return true;
        }
        public int Value(Aid deal,int cost){return (deal.Amount-cost)*(deal.Periods-deal.Paid);}
        public int Leverage(int client,int patron) {
            if(!W.AtPeace(client,patron))return 0;
            int flow=0,other=0;
            foreach(var a in S.Aids){
                if(a.Status!=Phase.Current || a.To!=client || a.Paid==0 || a.Last<W.Turn-1)continue;
                if(a.From==patron) flow+=a.Amount;
                else other+=a.Amount;
            }
            if(flow==0)return 0;
            long resources=Math.Max(0,W.Countries[client].Net)+Math.Max(0,W.Bank.Raw(client))/5000L;
            return (int)Math.Max(1,100L*flow/(flow+other+resources+1));
        }
        public bool Tick(bool automatic=true){
            if(!Rules109.Enabled(Modules109.All))return false;
            if(S.Game==null || S.Count!=W.Count || W.Turn<S.Turn || W.Turn<=S.LastTick || !S.Unchanged(S.CashSequence))return false;
            if(!S.BeginTurn115())return false;
            try{return ProcessTurn115(automatic);}
            // An unhandled failure after LastTick cannot be retried safely. Ordinary
            // refusals and compensated bank failures return normally and remain playable.
            catch{S.Cash.Frozen=true;throw;}
            finally{S.EndTurn115();}
        }
        bool ProcessTurn115(bool automatic){
            int dernierTour31=S.LastTick; S.LastTick=S.Turn=W.Turn;
            if(FundOpen109)S.ObserverNet135(W,dernierTour31);
            else S.OublierNet135();
            EcheancesGaranties31(dernierTour31);
            if(Rules109.Enabled(Modules109.Congress))ServiceMandates();
            ObserveSeats103(true);
            if(Rules109.Enabled(Modules109.Bonds)){
                if(Industrial)S.ExchangeOpened=true;
                if(S.Bonds.Count>0)RecheckOwners();
            }
            if(Rules109.Enabled(Rules109.Debt)){
                if(automatic)BeforeRepayment();
                // The three sources of credit share a single atomic settlement.
                S.BeginPayment();
                try{ClearCredit();}finally{S.EndPayment();}
            }
            if(FundOpen109)ServiceFund();
            ObserveGovernments();
            // Les mandats déjà votés précèdent le règlement. Les nouvelles décisions
            // tiennent compte de la crise et du gouvernement constatés ensuite.
            if(automatic && Rules109.Enabled(Modules109.Congress)){
                ReferWars();
                VoteAgents();
            }
            if(automatic && !S.Cash.Frozen && Rules109.Enabled(Modules109.Aid|Modules109.Credit))ReviewCommitments();
            if(Rules109.Enabled(Modules109.Aid))foreach(var a in S.Aids.Where(v=>v.Live).ToArray()){
                if(Fresh(a) && a.Status==Phase.Current && a.Last<W.Turn)Installment(a);
            }
            if(Rules109.Enabled(Modules109.Trade))ServiceTrade();
            else if(Rules109.Enabled(Modules109.Congress))RefreshTrade();
            if(Rules109.Enabled(Modules109.Mines)){
                ReconcileMines(nextTurn:true);
                if(automatic && !S.Cash.Frozen)DormantLeases();
            }
            ObserveWars();
            if(!S.Cash.Frozen && Rules109.Enabled(Modules109.Support))ServiceSupport(automatic);
            if(Rules109.Enabled(Modules109.Bonds))ClearBonds();
            if(Rules109.Enabled(Modules109.Airports)){MaintainPorts(true);ExpireAirports();}
            if(automatic && !S.Cash.Frozen){
                if(Rules109.Enabled(Modules109.Support)){ConsiderDisputes();TreatyIdeas();}
                if(Rules109.Enabled(Modules109.Trade))TradeIdeas();
                if(Rules109.Enabled(Modules109.Support))ProxyIdeas();
                if(Rules109.Enabled(Modules109.Bonds))MarketIdeas();
                if(FundOpen109)FundIdeas();
                if(Rules109.Enabled(Modules109.Credit|Modules109.Bonds))CreditIdeas();
                if(Rules109.Enabled(Modules109.Aid))Initiatives();
                if(Rules109.Enabled(Modules109.Mines))MineIdeas();
                if(Rules109.Enabled(Modules109.Airports)){AirportIdeas();AirBuildIdeas();}
                Decide();
            }
            return true;
        }
    }
}
