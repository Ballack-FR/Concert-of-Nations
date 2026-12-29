using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace Concert {
    sealed class Pact {
        public int Id,Founder,Opened,Start=-1,End=-1,Due,Applicant=-1,Proposer;
        public int[] Members=new int[0],Voters=new int[0],Yes=new int[0],Joined;
        public string Reason="";
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)] public Refus34 Refus34;
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)] public int[] Rejets34;
        [JsonIgnore] public bool Live {get{return Start>=0 && End<0;}}
        [JsonIgnore] public bool Voting {get{return End<0 && Voters.Length>0;}}
        public bool Contains(int i){return Live && Members.Contains(i);}
        public bool Asked(int i){return Voting && Voters.Contains(i) && !Yes.Contains(i);}
        public Pact Copy(){
            var p=(Pact)MemberwiseClone();p.Refus34=null;p.Rejets34=null;p.Members=Members.ToArray();p.Voters=Voters.ToArray();
            p.Yes=Yes.ToArray();p.Joined=Joined.ToArray();return p;
        }
        public bool Valid(int count,int serial,int turn){
            if(Id<1 || Id>serial || Founder<0 || Founder>=count || Opened<0 || Opened>turn || Start< -1 || Start>turn ||
                Start>=0 && Start<Opened || End< -1 || End>turn || End>=0 && End<Math.Max(Opened,Start) ||
                Members==null || Yes==null || Voters==null || Joined==null || Joined.Length!=count || Reason==null)return false;
            foreach(var group in new[]{Members,Voters,Yes})
                if(group.Length>10 || group.Any(i=>i<0 || i>=count) || group.Distinct().Count()!=group.Length)return false;
            if(Refus34!=null && !Refus34.Valide(this,count))return false;
            if(Rejets34!=null && (Start<0 || Rejets34.Length!=count || Rejets34.Any(t=>t!= -1 && (t<Start || t>turn || End>=0 && t>End))))return false;
            if(Live && Members.Length<3 || Members.Any(i=>Joined[i]<Start || Joined[i]>turn) ||
                !Live && Start<0 && Members.Length!=0 || End<0 && Start<0 && !Voting)return false;
            if(Voting && (Due<Opened || Voters.Length<3 || !Yes.Contains(Proposer) || Yes.Any(x=>!Voters.Contains(x)) ||
                Live && (Voters.Length!=Members.Length+1 || !Voters.Contains(Applicant) || Members.Any(x=>!Voters.Contains(x)))))return false;
            return true;
        }
    }
    sealed partial class Records {
        public List<Pact> Pacts=new List<Pact>();
        public List<Appeal> Calls=new List<Appeal>();
        partial void CheckTreaties(){
            if(Pacts==null || Calls==null || Pacts.Any(t=>t==null || !t.Valid(Count,Serial,Turn)) ||
                Pacts.GroupBy(t=>t.Id).Any(g=>g.Count()!=1) || Pacts.Where(t=>t.Live).SelectMany(t=>t.Members).GroupBy(x=>x).Any(g=>g.Count()!=1) ||
                Calls.Any(a=>a==null) || Calls.GroupBy(a=>a.Id).Any(g=>g.Count()!=1))throw new InvalidDataException("Accord de défense incohérent");
            ControlerGaranties31(); var log=Cash.Entries.ToLookup(r=>r.Id);
            var paid=new HashSet<string>();
            var missions=new Dictionary<int,int>();var replaced=new HashSet<int>();
            foreach(var a in Calls.OrderBy(r=>r.Id)){
                if(a.Run!=null){CheckPlan(a,log,paid,missions,replaced);continue;}
                string id="support-"+a.Id,refund="return-"+a.Id;
                if(!a.Valid(Count,Serial,Turn) || a.Treaty>0 && !GarantieAppel31(a) && !Pacts.Any(t=>t.Id==a.Treaty) ||
                    log[id].Count()!=(a.Spent>0?1:0) || log[id].Any(r=>r.Turn<a.Opened || r.From!=a.Helper || r.To!=(a.Mode==Effort.Funds?a.Client:Count+1) || r.Amount!=a.Spent) ||
                    log[refund].Count()!=(a.Refunded?1:0) || log[refund].Any(r=>r.Turn<a.Opened || r.From!=Count+1 || r.To!=a.Helper || r.Amount!=a.Spent) ||
                    a.State==CallState.Sent && (a.Spent<=0 || a.Refunded || a.Delivered!=a.Spent/Mission.Price(a.Mode)))
                    throw new InvalidDataException("Contribution militaire non justifiée");
                if(a.Mode==Effort.Lessons || a.Mode==Effort.Science){paid.Add(id);paid.Add(refund);}
            }
            if(Calls.Where(a=>a.Run?.Live==true).GroupBy(x=>new{x.Helper,x.Client}).Any(g=>g.Count()>1) ||
                Calls.Where(a=>a.State==CallState.Offered).GroupBy(x=>new{x.Helper,x.Client}).Any(g=>g.Count()>1) ||
                // Airport expenses on the same one-shot account are checked in CheckAirProjects.
                Cash.Entries.Any(r=>!r.Id.StartsWith("militaire-",StringComparison.Ordinal) && !r.Id.StartsWith("piste-",StringComparison.Ordinal) &&
                    (r.From==Count+1 || r.To==Count+1 || r.Id.StartsWith("relief-") ||
                    r.Id.StartsWith("instructors-") || r.Id.StartsWith("research-")) && !paid.Contains(r.Id)))
                throw new InvalidDataException("Frais de mission non justifiés");
        }
    }
    sealed partial class Council {
        Pact Shield(int i){return S.Pacts.Find(t=>t.Contains(i));}
        bool Available(int i,Pact current=null){
            return W.Active(i) && !S.Pacts.Any(t=>t!=current && (t.Contains(i) || t.Voting && t.Voters.Contains(i)));
        }
        bool Circle(int[] seats){
            return seats.Length>=3 && seats.Length<=10 && seats.Distinct().Count()==seats.Length &&
                seats.All(i=>W.Active(i) && seats.All(j=>i==j || W.AtPeace(i,j)));
        }
        // Stricter entry rules never dissolve an existing pact by themselves.
        bool Compatible117(int a,int b)=>W.AtPeace(a,b) && !Facing(a,b) && Sanction(a,b)<2;
        internal bool Admission117(int[] seats){
            if(seats==null || !Circle(seats))return false;
            for(int i=0;i<seats.Length;i++)for(int j=0;j<i;j++)
                if(!Compatible117(seats[i],seats[j]))return false;
            return true;
        }
        void Announce(Pact p,string reason){
            p.Reason=reason;
            foreach(int i in p.Members.Concat(p.Voters).Distinct())
                S.Note(i,i,"Pacte n° "+p.Id+" • "+reason);
        }
        void CloseBallot(Pact p,string why){
            Announce(p,why);
            if(!p.Live)p.End=W.Turn;
            p.Voters=p.Yes=new int[0];p.Applicant=-1;
        }
        public Pact Assemble(int who,int first,int second){
            if(!Rules109.Enabled(Modules109.Support))return null;
            var group=new[]{who,first,second};
            if(S.Turn!=W.Turn || !Admission117(group) || !group.All(i=>Available(i)) ||
                !Relance34(who,first,second))return null;
            var p=new Pact{Id=++S.Serial,Founder=who,Proposer=who,Opened=W.Turn,Due=W.Turn+3,
                Voters=group,Yes=new[]{who},Joined=Enumerable.Repeat(-1,W.Count).ToArray()};
            S.Pacts.Add(p);Announce(p,"Traité de défense soumis à ratification avant T"+p.Due);return p;
        }
        public bool Enlarge(int who,int id,int applicant){
            var p=S.Pacts.Find(x=>x.Id==id);
            if(p==null || S.Turn!=W.Turn || !p.Contains(who) || p.Voting || !Available(applicant) || Invitation34(p,applicant)>W.Turn)return false;
            var voters=p.Members.Concat(new[]{applicant}).ToArray();
            if(!Admission117(voters))return false;
            p.Applicant=applicant;p.Proposer=who;p.Voters=voters;p.Yes=new[]{who};p.Due=W.Turn+3;
            Announce(p,"Élargissement soumis à l’unanimité avant T"+p.Due);return true;
        }
        public bool Ratify(int who,int id,bool agree){
            var p=S.Pacts.Find(x=>x.Id==id);
            if(p==null || W.Turn!=S.Turn || !W.Active(who) || !p.Asked(who) || W.Turn>=p.Due)return false;
            if(!agree){Retenir34(p);CloseBallot(p,"Adhésion refusée");return true;}
            if(!Admission117(p.Voters) || !p.Voters.All(i=>Available(i,p))){CloseBallot(p,"Candidatures incompatibles");return false;}
            p.Yes=p.Yes.Concat(new[]{who}).ToArray();
            if(p.Yes.Length==p.Voters.Length){
                if(p.Start<0)p.Start=W.Turn;
                foreach(int i in p.Voters.Except(p.Members))p.Joined[i]=W.Turn;
                p.Members=p.Voters.ToArray();CloseBallot(p,"Garantie active • "+p.Members.Length+" signataires");
            }
            return true;
        }
        public bool Withdraw(int who,int id){
            return W.Active(who) && Retrait139i(who,id,true);
        }
        bool Retrait139i(int who,int id,bool volontaire){
            var t=S.Pacts.Find(p=>p.Id==id);
            if(t==null || S.Turn!=W.Turn || !t.Contains(who))return false;
            // Après la sortie, le mandat du pacte ne serait plus vérifiable.
            var refus=S.Calls.Where(a=>volontaire && a.Treaty==id && a.Run==null &&
                a.State==CallState.Asked && a.Helper==who && a.Defensive &&
                SameConflict(a) && ValidTeam(a.Client,a.Helper,a.Target)).ToArray();
            if(t.Voting)CloseBallot(t,"Élargissement interrompu");
            Announce(t,"Retrait d’un signataire");
            t.Members=t.Members.Where(i=>i!=who).ToArray();
            if(t.Members.Length<3){t.End=W.Turn;Announce(t,"Dissolution • moins de trois signataires");}
            foreach(var a in S.Calls.Where(a=>a.Treaty==id && a.Run==null &&
                (a.State==CallState.Asked || a.State==CallState.Offered) && (!t.Live || a.Helper==who || a.Client==who)))
                CrisisState(a,refus.Contains(a)?CallState.Refused:CallState.Closed,"Retrait du pacte");
            CheckSupport();
            return true;
        }
        public int Trust(int client,int patron){
            int score=0;
            foreach(var a in S.Calls){
                if(a.Client!=client || a.Helper!=patron || a.Changed<W.Turn-Duration(16))continue;
                if(a.State==CallState.Fighting)score+=23;
                if(a.State==CallState.Sent && a.Spent>0)score+=Math.Min(16,3+a.Spent/8);
                if(a.Breach)score-=22;
            }
            return Range(score-(Defiance33(client,patron)?20:0),-60,60);
        }
        partial void DefenceExposure(int client,int patron,ref int cover){
            var t=Shield(client);int trust=Trust(client,patron);
            if(t!=null && t.Contains(patron)){
                int safety=8+Math.Min(25,4*W.Countries[client].Wars+12/Math.Max(1,t.Members.Length-2));
                cover=Range(safety+trust,0,85);
            }else cover=Math.Max(0,trust/2);
        }
        bool AttaqueInterne139i(int attaquant,int victime){
            if(attaquant==victime)return false;
            // Comme pour une garantie, une lecture inverse ne doit pas contredire le front.
            var front=W.Fronts[victime,attaquant];
            if(front!=null)return ConfirmedWar(victime,attaquant) && AgressionGarantie31(victime,attaquant,front);
            return ConfirmedWar(attaquant,victime) && AgressionGarantie31(victime,attaquant,W.Fronts[attaquant,victime]);
        }
        void CheckPacts(){
            foreach(var t in S.Pacts.Where(p=>p.Voting || p.Live)){
                if(t.Voting && (W.Turn>=t.Due || !Admission117(t.Voters)))CloseBallot(t,"Ratification expirée ou relations rompues");
                if(!t.Live)continue;
                foreach(int i in t.Members.Where(i=>!W.Active(i)).ToArray())Retrait139i(i,t.Id,false);
                if(t.Live && !Circle(t.Members)){
                    // Un signataire peut défendre un front et en ouvrir un autre.
                    var agresseurs=t.Members.Where(i=>t.Members.Any(j=>AttaqueInterne139i(i,j))).ToArray();
                    foreach(int i in agresseurs)Retrait139i(i,t.Id,false);
                    if(t.Live && !Circle(t.Members)){Announce(t,"Rupture entre signataires • pacte dissous");t.End=W.Turn;}
                }
            }
        }
    }
}
