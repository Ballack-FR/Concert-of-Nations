using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed class DispatchItem {
        public int Tab,Id,Last,Other,Mode,Index;
        internal const int AirportProject=6;
        internal bool IsProject=>Tab==10 && Mode==AirportProject;
        internal bool IsAirport=>Tab==10 && (Mode==4 || IsProject || IsEscale122 || IsProjet29);
        internal bool IsIncident33=>Tab==8 && Mode==3;
        internal bool IsProjet29=>Tab==10 && Mode==8;
        internal bool IsEscale122=>Tab==10 && Mode==7;
        internal bool IsRuling=>Tab==9 && Mode==4;
        internal int Candidat139c=-1;
        internal Theatre War;
        internal bool IsPactWar=>War!=null;
        internal bool Institutional=>Tab==7 || Tab==9 && (Mode==3 || IsRuling);
        internal bool ForPartner(int partner)=>partner<0 || !Institutional && Other==partner;
        internal Hearing Ballot(Panel p){
            if(Tab!=9 || Mode!=3 || p==null || !p.Congress || Index<0 || Index>=p.Sessions.Length)return null;
            var h=p.Sessions[Index];
            if(h.Id!=Id || VoteReading.Contact(p,h)!=Other || !h.CanVote || h.Closing-1!=Last || Last<p.Turn)return null;
            return p.Links.Any(x=>x.Empire==Other) && p.Links.Any(x=>x.Empire==h.Target) && p.Links.Any(x=>x.Empire==h.Victim)?h:null;
        }
        // A suspended deadline can move at every observation. A notice in the
        // desk retains its identity until its state changes, independently of locale.
        internal string Information;
        internal bool RequiresAction=>Information==null;
        public string Key {get{return IsPactWar?"war/"+War.Client+"/"+War.Target+"/"+War.Since+"/"+War.First+"/"+Mode:
            Tab+"/"+Id+"/"+Mode+"/"+(Information??Last.ToString())+(Candidat139c<0?"":"/"+Candidat139c);}}
    }
    static class RulingText {
        internal static bool Active(RulingNotice r)=>!r.Applied && !r.Checking && !r.Blocked && !r.Uncertain;
        internal static bool NeedsReply(RulingNotice r)=>r.MustReply && Active(r);
        // Suspended decisions have no live deadline. Applied penalties can lack
        // an absolute end turn, in which case only the remaining turns count.
        internal static bool Visible(RulingNotice r,int turn)=>r.Applied?
            r.Remaining>0 && (r.Last==0 || r.Last>=turn):!Active(r) || r.Last>=turn;
        internal static string StatusKey(RulingNotice r)=>r.Applied?"RulingDone15":r.Checking?"RulingCheck15":
            r.Uncertain?"RulingUncertain129":r.Blocked?"RulingBlocked15":r.MustReply?"RulingDefault15":"RulingWait15";
        internal static string Status(RulingNotice r)=>r.Uncertain?Demandes129.Crise:L.F(StatusKey(r));
        internal static string Detail(RulingNotice r)=>r.Uncertain?Demandes129.Verifier:r.Applied?L.F("RulingTrust15",r.Loss):
            L.F(r.Checking?"RulingPending15":r.Blocked?BlockedNotice(r.Cause):r.MustReply?"RulingChoice15":"RulingOther15");
        static string BlockedNotice(RulingCause cause)=>cause==RulingCause.Claims?"RulingClaims151":
            cause==RulingCause.Law?"RulingLaw151":cause==RulingCause.Other?"RulingOtherCase151":"RulingPause15";
        internal static string When(RulingNotice r,int turn){
            if(r.Applied)return r.Remaining==1?L.F("RelOne"):L.F("RelRates",r.Remaining);
            if(!Active(r))return "";
            if(!r.MustReply)return L.F("H145",r.Last);
            return r.Last==turn?L.F("VUrgent"):L.F("VLast",r.Last);
        }
    }
    static class Dispatches {
        // Only actual decisions count towards the action markers. Mail also includes notices.
        internal static DispatchItem[] For(Panel p,int partner=-1)=>Collect(p,false,partner);
        internal static DispatchItem[] Mail(Panel p,int partner=-1)=>Collect(p,true,partner);
        static DispatchItem[] Collect(Panel p,bool includeInformation,int partner){
            if(p==null || p.Revision<0)return new DispatchItem[0];
            var bag=new List<DispatchItem>();
            Func<int,bool> known=i=>p.Links.Any(x=>x.Empire==i);
            Action<int,int,int,int,int,int> add=(tab,id,last,other,mode,index)=>{
                if(last>=p.Turn && (known(other) || tab==7 && other==p.Institution))
                    bag.Add(new DispatchItem{Tab=tab,Id=id,Last=last,Other=other,Mode=mode,Index=index});
            };
            int me=p.Who;
            foreach(var dossier in p.Incidents33)
                if(dossier.Attend(me))add(8,dossier.Id,dossier.Limite,dossier.Autre(me),3,-1);
                else if(includeInformation && dossier.Victime==me && dossier.Demande>=0 && dossier.Resolution==p.Turn && known(dossier.Parrain))
                    bag.Add(new DispatchItem{Tab=8,Mode=3,Index=-1,Id=dossier.Id,Last=p.Turn,Other=dossier.Parrain,Information="issue33"});
            foreach(var vol in p.Escales122)
                if(vol.Signable && vol.Offre!=null && vol.Repondant==me)
                    add(10,vol.Numero,vol.Offre.Fin-1,FicheEscale122.Autre(vol.Offre,me),7,-1);
            for(int j=0;j<p.Projets29.Length;j++){
                var chantier=p.Projets29[j];
                if(chantier.Host==me && chantier.Pending(p.Turn))
                    add(10,chantier.Id,chantier.Opened+2,chantier.Guest,8,j);
            }
            for(int i=0;i<p.Aids.Length;i++){
                var a=p.Aids[i];
                if(a.Status==Phase.Waiting && a.Respondent==me && Brief.Of(p,a).Choix139)add(1,a.Id,a.Opened+1,a.By,0,i);
            }
            for(int i=0;i<p.Loans.Length;i++){
                var l=p.Loans[i];
                if(l.Status==Phase.Waiting && l.Respondent==me && Brief.Of(p,l).Choix139)add(6,l.Id,l.Opened+2,l.Initiator,1,i);
                if(l.WantsGrace && l.Creditor==me && !Terms.Interrupted(p,l))add(6,l.Id,l.GraceRequest+2,l.Debtor,1,i);
            }
            for(int i=0;i<p.Dockets.Length;i++){
                var d=p.Dockets[i];
                if(!p.FundUnavailable && !d.RevisionBloquee139 && d.Stage==Decision.Revision && d.Borrower==me)add(7,d.Id,d.Close-1,p.Institution,2,i);
                if(p.CanVote && p.Vote139(d))
                    add(7,d.Id,d.Close-1,d.Borrower,2,i);
            }
            foreach(var t in p.Treaties)if(Defence109.Asked(p,t,-1) && known(t.Proposer) && t.Voters.All(x=>x==me || known(x)))
                bag.Add(new DispatchItem{Tab=8,Id=t.Id,Last=t.Due-1,Other=t.Proposer,Candidat139c=t.Applicant});
            foreach(var war in p.PactWars121){
                if(!known(war.Client) || !known(war.Target))continue;
                int index=war.CanRespond121?Array.IndexOf(p.Theatres,war):-1;
                // Les ordres volontaires partent sans identifiant d’appel.
                if(index>=0 || includeInformation)bag.Add(new DispatchItem{Tab=8,Id=0,Other=war.Client,
                    Mode=index>=0?1:0,Index=Math.Max(0,index),War=war,Last=int.MaxValue,
                    Information=index>=0?null:"war"});
            }
            for(int i=0;i<p.Appeals.Length;i++){
                var a=p.Appeals[i];if(!known(a.Target))continue;
                if(a.Helper==me && a.State==CallState.Asked)add(8,a.Id,a.Due-1,a.Client,2,i);
                if(a.Client==me && a.State==CallState.Offered)add(8,a.Id,a.Due-1,a.Helper,2,i);
            }
            for(int i=0;i<p.Sessions.Length;i++){
                var h=p.Sessions[i];
                if(h.CanVote && known(h.Target) && known(h.Victim))add(9,h.Id,h.Closing-1,VoteReading.Contact(p,h),3,i);
            }
            if(p.Congress)for(int i=0;i<p.Rulings.Length;i++){
                var r=p.Rulings[i];
                if(r.Other==me || !known(r.Other) || !RulingText.Visible(r,p.Turn))continue;
                if(RulingText.NeedsReply(r))add(9,r.Id,r.Last,r.Other,4,i);
                else if(includeInformation)bag.Add(new DispatchItem{Tab=9,Id=r.Id,Last=r.Last,
                    Other=r.Other,Mode=4,Index=i,Information=RulingText.StatusKey(r)});
            }
            for(int i=0;i<p.AccessDeals.Length;i++){
                var a=p.AccessDeals[i];
                if(a.Start<0 && a.Host==me && a.Obstacle129==BlocageCivil129.Aucun)
                    add(10,a.Id,a.Until-1,a.Guest,4,i);
            }
            for(int i=0;i<p.AirProjects.Length;i++){
                var a=p.AirProjects[i];
                if(a.Respondent==me && a.Pending(p.Turn) && a.Obstacle129==BlocageCivil129.Aucun &&
                    (new AirTerms116(a.Cost,a.HostPercent,a.Duration).CanPay(p,a.Host) ||
                     !a.Countered && a.HostPercent>0 && AirProject.Terms(a.Cost,0,a.Duration)))
                    add(10,a.Id,a.Opened+2,a.Partner(me),DispatchItem.AirportProject,i);
            }
            for(int i=0;i<p.Embargoes.Length;i++){
                var r=p.Embargoes[i];
                foreach(var q in r.Partners)if(q.Who==me && q.Answer==0 && known(r.Target))
                    add(9,r.Id,q.DernierTour136(r.Until),r.Issuer,1,i);
            }
            for(int i=0;i<p.Leases.Length;i++){
                var a=p.Leases[i];
                if(a.Status==Phase.Waiting && a.Respondent==me && !a.SolIncertain36 &&
                    (a.Blocage139==BlocageMine139.Aucun || a.Blocage139==BlocageMine139.Indisponible &&
                     !a.Countered && !a.TermsChanged && MineOffer16.Fresh(a)))
                    add(10,a.Id,a.Opened+2,a.Operator==me?a.Host:a.Operator,1,i);
                else if(a.NearEnd(p.Turn)){
                    if(includeInformation && known(a.Party(me)))
                        bag.Add(new DispatchItem{Tab=10,Id=a.Id,Last=a.Through,Other=a.Party(me),Mode=3,
                            Index=i,Information="end/"+a.Through});
                }
            }
            return bag.Where(q=>q.ForPartner(partner)).OrderByDescending(q=>q.RequiresAction).ThenBy(q=>q.Last).ThenBy(q=>q.Id).ToArray();
        }
        internal static string Label(int index,Func<int,string> persona,IEnumerable<int> known){
            return PlayerLabel(index,persona,known,false);
        }
        internal static string FullLabel(int index,Func<int,string> persona,IEnumerable<int> known){
            return PlayerLabel(index,persona,known,true);
        }
        internal static string CleanName(string raw){
            string name=(raw??"").Trim();
            if(name.Length==0)return "";
            if(name.Any(ch=>char.IsControl(ch) || ch=='<' || ch=='>'))
                name=new string(name.Where(ch=>!char.IsControl(ch) && ch!='<' && ch!='>').ToArray()).Trim();
            return name.StartsWith("%",StringComparison.Ordinal)?"":name;
        }
        static string PlayerLabel(int index,Func<int,string> persona,IEnumerable<int> known,bool full){
            string Name(int i){
                string name=CleanName(persona(i));
                if(full)return name;
                var info=new System.Globalization.StringInfo(name);
                return info.LengthInTextElements>20?info.SubstringByTextElements(0,19)+"…":name;
            }
            string text=Name(index);
            if(text.Length==0)return L.F("EmpireNo",index+1);
            return known.Any(i=>i!=index && string.Equals(Name(i),text,StringComparison.OrdinalIgnoreCase))?
                text+" · "+(index+1):text;
        }
        internal static string ExpenseTitle(Receipt r)=>r.Id!=null && r.Id.StartsWith("piste-",StringComparison.Ordinal)
            ?L.F("AirPaid16"):null;
        internal static string Transfer(Receipt r,Func<int,string> name){
            // Only settled receipts reach the panel. The remote balances have been redacted.
            string units=Layout.Integer(r.Amount);
            return name(r.From)+"    −"+units+"\n"+(ExpenseTitle(r)??name(r.To)+"    +"+units);
        }
        internal static int[] Forecast(Loan l){
            if(l.Status!=Phase.Current || l.Standstill || l.Arrears!=0 || l.InterestDue!=0 || l.Length<1 || l.Length>40 ||
               l.Period<0 || l.Period>=l.Length || l.Balance!=l.Amount-l.Period*(l.Amount/l.Length))return new int[0];
            var a=l.Copy();var plan=new List<int>();
            while(a.Period<a.Length){
                plan.Add(a.Instalment());a.Balance-=a.Amount/a.Length;a.Period++;
            }
            return plan.ToArray();
        }
        internal static bool Producing(Lease a,int turn){
            return a.Status==Phase.Current && a.Built && !a.Paused && a.Last==turn && a.Quantity>0 &&
                   a.Reason!=null && a.Reason.StartsWith("En service • ",StringComparison.Ordinal);
        }
    }
}
