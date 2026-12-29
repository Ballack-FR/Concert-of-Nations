using System;
using System.Linq;
using static Concert.LibelleGarantie31;

namespace Concert {
    // Réutiliser la disponibilité du moteur sans copier un traité tiers ni son bulletin.
    sealed partial class Council {
        void PublierPacte39(Panel p){
            p.Occupes39=new bool[W.Count];
            p.SansContact39=new bool[W.Count,W.Count];
            for(int i=0;i<W.Count;i++){
                if(i!=p.Who && !W.Met(p.Who,i))continue;
                p.Occupes39[i]=!Available(i);
                for(int j=0;j<i;j++)if(j==p.Who || W.Met(p.Who,j))
                    p.SansContact39[i,j]=p.SansContact39[j,i]=!W.Met(i,j);
            }
        }
    }

    sealed partial class Panel {
        internal bool[] Occupes39;
        internal bool[,] SansContact39;
        internal bool Engage39(int i)=>Occupes39!=null && i>=0 && i<Occupes39.Length && Occupes39[i];
        internal static string Occupe39=>Choix("Déjà engagé","Already committed","Bereits gebunden","Ya comprometido",
            "Già impegnato","Já comprometido","Już związany","Уже связан","Zaten bağlı","이미 참여 중","已有承诺","已有承諾");
        internal static string Engagement39=>Choix(
            "Autre pacte ou ratification en cours.","Another pact or ratification is in progress.",
            "Anderer Pakt oder laufende Abstimmung.","Otro pacto o ratificación en curso.",
            "Altro patto o ratifica in corso.","Outro pacto ou ratificação em curso.",
            "Inny pakt lub trwająca ratyfikacja.","Другой пакт или ратификация в процессе.",
            "Başka bir pakt veya devam eden oylama.","다른 조약에 가입했거나 비준 중입니다.",
            "已加入其他条约或正在批准条约。","已加入其他條約或正在批准條約。");
        internal static string Contact39=>Choix(
            "Les signataires doivent tous se connaître.","All signatories must have met each other.",
            "Alle Unterzeichner müssen einander kennen.","Todos los firmantes deben conocerse.",
            "Tutti i firmatari devono conoscersi.","Todos os signatários devem se conhecer.",
            "Wszyscy sygnatariusze muszą się znać.","Все участники должны знать друг друга.",
            "Tüm taraflar tanışmış olmalı.","모든 서명국이 서로 접촉한 상태여야 합니다.",
            "所有签署国必须已相互接触。","所有簽署國必須已相互接觸。");
        internal static string EtatPacte39(Pact t)=>t.Live && t.Reason=="Adhésion refusée"?Choix(
            "Élargissement refusé. Le pacte reste actif.","Expansion declined. The pact remains active.",
            "Erweiterung abgelehnt. Der Pakt bleibt in Kraft.","Ampliación rechazada. El pacto sigue vigente.",
            "Ampliamento rifiutato. Il patto rimane attivo.","Ampliação recusada. O pacto continua ativo.",
            "Odrzucono rozszerzenie. Pakt pozostaje w mocy.","Расширение отклонено. Пакт остаётся в силе.",
            "Genişleme reddedildi. Pakt yürürlükte.","확장이 거부됐습니다. 조약은 유지됩니다.",
            "扩员遭拒。条约仍然有效。","擴員遭拒。條約仍然有效。"):L.Report(t.Reason);
        bool Candidat39(int i)=>i!=Who && i>=0 && (Occupes39==null || i<Occupes39.Length) &&
            Links.Any(l=>l.Empire==i && l.Relation!=7);

        internal string Fondation39(int a,int b){
            if(a==b || !Candidat39(a) || !Candidat39(b))return L.F("C006");
            if(Engage39(Who) || Engage39(a) || Engage39(b))return Engagement39;
            if(SansContact39?[a,b]==true)return Contact39;
            string attente=Attente34(a,b);
            if(attente!="")return attente;
            return PactBlocked117(Who,a,b)?L.F("PactAdmission117"):"";
        }
        internal string Extension39(int id,int candidat){
            if(!Candidat39(candidat) || !Defence109.CanInvite(this,id,candidat))return L.F("F069");
            if(Engage39(candidat))return Engagement39;
            string attente=Invitation34(candidat);
            if(attente!="")return attente;
            int[] membres=Treaties.First(t=>t.Id==id).Members;
            if(membres.Any(m=>SansContact39?[m,candidat]==true))return Contact39;
            return PactBlocked117(membres.Concat(new[]{candidat}).ToArray())?L.F("PactAdmission117"):"";
        }
        // Trier sans supprimer les choix interdits. Chacun garde son motif consultable.
        internal Link[] Premiers39(Link[] candidats)=>candidats.OrderBy(a=>
            !candidats.Any(b=>a.Empire!=b.Empire && Fondation39(a.Empire,b.Empire)=="")).ToArray();
        internal Link[] Seconds39(Link[] candidats,int premier)=>candidats.Where(b=>b.Empire!=premier)
            .OrderBy(b=>Fondation39(premier,b.Empire)!="").ToArray();
    }
}
