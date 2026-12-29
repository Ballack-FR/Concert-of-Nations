using System;
using System.Linq;
namespace Concert {
    // Motif et date restent dans Pact.Reason et Pact.End. Ne jamais rouvrir le scrutin.
    sealed class Vue34 {
        public int Siege=-1,A=-1,B=-1,Risque=-1,Menace=-1,LienA=-1,LienB=-1;
        internal bool Valide(int n)=>Siege>=0 && Siege<n && A>=0 && A<B && B<n && A!=Siege && B!=Siege &&
            Risque>=4 && Risque<=96 && Menace>=0 && Menace<n && LienA>=0 && LienB>=0 && LienA<=176 && LienB<=176;
    }
    sealed class Refus34 {
        public Vue34[] Vues;
        internal Vue34 Pour(int i)=>Array.Find(Vues,v=>v.Siege==i);
        internal bool Valide(Pact p,int n)=>p.Start<0 && p.End>=0 && p.Reason=="Adhésion refusée" &&
            p.Voters.Length==0 && p.Yes.Length==0 && Vues!=null && Vues.Length==3 && Vues.All(v=>v!=null && v.Valide(n)) &&
            Vues.Select(v=>v.Siege).Distinct().Count()==3 && Pour(p.Founder)!=null && Vues.All(v=>Pour(v.A)!=null && Pour(v.B)!=null);
    }
    sealed partial class Panel {
        internal int Prochaine34;
        internal int[,] Delais34;
        internal int[] Invitations34;
        string Pause34(int tour,string key)=>tour>Turn?L.F(key,tour):"";
        internal string Attente34(int a,int b)=>Pause34(Math.Max(Prochaine34,Delais34?[a,b]??0),"PactOffer147");
        internal string Invitation34(int j)=>Pause34(Invitations34?[j]??0,"PactInvite147");
    }
    sealed partial class Council {
        int PauseRefus34()=>Math.Max(4,Duration(8));
        int Echeance34(Pact p)=>Math.Max(p.Opened+Duration(12),p.End+PauseRefus34());
        int Prochaine34(int i)=>S.Pacts.Any(t=>t.Founder==i && t.Opened==W.Turn)?W.Turn+1:0;
        int Invitation34(Pact p,int j)=>p.Rejets34==null || p.Rejets34[j]<0?0:p.Rejets34[j]+PauseRefus34();
        void Publier34(Panel p){
            p.Prochaine34=Prochaine34(p.Who);
            p.Delais34=new int[W.Count,W.Count];
            foreach(var t in S.Pacts){
                var r=t.Refus34?.Pour(p.Who);
                if(r!=null && W.Met(p.Who,r.A) && W.Met(p.Who,r.B))
                    p.Delais34[r.A,r.B]=p.Delais34[r.B,r.A]=Math.Max(p.Delais34[r.A,r.B],Echeance34(t));
                if(t.Contains(p.Who) && t.Rejets34!=null)
                    p.Invitations34=Enumerable.Range(0,W.Count).Select(j=>W.Met(p.Who,j)?Invitation34(t,j):0).ToArray();
            }
        }
        // Chaque siège compare uniquement sa propre situation à celle du dernier refus.
        int Lien34(int i,int j){
            int garantie=S.Garanties31.Any(g=>g.Garant==j && g.Protege==i && g.Active(W.Turn) && RelationsGarantie31(i,j))?16:0;
            return 60+Trust(i,j)+(W.Friends(i,j)?40:0)+garantie;
        }
        int Menace34(int i)=>Enumerable.Range(0,W.Count).Count(e=>ConfirmedWar(i,e) && AgressionGarantie31(i,e,W.Fronts[i,e]));
        void Retenir34(Pact p){
            if(p.Live){
                if(p.Applicant<0 || p.Applicant>=W.Count)return;
                if(p.Rejets34==null)p.Rejets34=Enumerable.Repeat(-1,W.Count).ToArray();
                p.Rejets34[p.Applicant]=W.Turn;
                return;
            }
            if(p.Voters.Length!=3 || !p.Voters.Contains(p.Founder))return;
            p.Refus34=new Refus34{Vues=p.Voters.Select(i=>{
                var duo=p.Voters.Where(j=>j!=i).OrderBy(j=>j).ToArray();
                int a=duo[0],b=duo[1];
                return new Vue34{Siege=i,A=a,B=b,Risque=Risk(i),Menace=Menace34(i),LienA=Lien34(i,a),LienB=Lien34(i,b)};
            }).ToArray()};
        }
        // Prudence de la diplomatie autonome. N'utiliser que les scrutins auxquels ce siège a participé.
        bool Recul34(int i){
            int depuis=W.Turn-Math.Max(8,Duration(8));
            return S.Pacts.Where(p=>p.End>depuis && p.Refus34?.Pour(i)!=null).Skip(1).Any();
        }
        bool Relance34(int i,int j,int k){
            if(Prochaine34(i)>W.Turn)return false;
            int a=Math.Min(j,k),b=Math.Max(j,k);
            var t=S.Pacts.FindLast(x=>{
                var vue=x.Refus34?.Pour(i);
                return vue!=null && vue.A==a && vue.B==b;
            });
            if(t==null)return true;
            if(W.Turn<Echeance34(t))return false;
            if(W.Countries[i].Human)return true;
            var r=t.Refus34.Pour(i);
            int menace=Menace34(i),risque=Risk(i);
            int gain=Math.Max(Lien34(i,a)-r.LienA,Lien34(i,b)-r.LienB);
            return (menace>r.Menace || gain>=8) && risque+menace*12>=Math.Min(30,r.Risque);
        }
    }
}
