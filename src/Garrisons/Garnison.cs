using System;
using System.Collections.Generic;
using System.Linq;

namespace Concert {
    // Ces diagnostics sont tous bloquants. Aucun ordre ni accord supplémentaire.
    internal enum AvisGarnison33 { Incoherent, ImmobiliseeSansParticipation, RefusNatif, MauvaisCamp, PretImpose }

    internal sealed class Garnison33 {
        internal readonly string Partie;
        internal readonly int Garantie,Garant,Hote;
        internal readonly ulong Ville,Armee;
        readonly HashSet<ulong> soldats;
        internal Garnison33(string partie,int garantie,int garant,int hote,ulong ville,ulong armee,ulong[] unites){
            Partie=partie; Garantie=garantie; Garant=garant; Hote=hote; Ville=ville; Armee=armee;
            if(unites==null || unites.Length==0)return;
            var ids=new HashSet<ulong>(unites);
            if(ids.Count==unites.Length && !ids.Contains(0) && !ids.Contains(ville) && !ids.Contains(armee))
                soldats=ids;
        }
        internal static bool Temoin(ulong bataille,List<ulong> verrous,bool attaque,bool defense)=>
            !attaque && !defense && bataille!=0 && verrous!=null && verrous.Count==1 && verrous[0]==bataille;
        internal bool Valide=>!string.IsNullOrWhiteSpace(Partie) && Garantie>0 && Garant!=Hote &&
            Ville!=0 && Armee!=0 && Ville!=Armee && soldats!=null;
        internal bool MemeEffectif(ulong[] vus)=>Valide && vus!=null && soldats.Count==vus.Length && soldats.SetEquals(vus);
    }

    sealed partial class Council {
        // Une garantie seule n'autorise ni intervention ni changement de camp.
        internal AvisGarnison33 DiagnosticGarnison33(Garnison33 m,out int refus){
            refus=-1;
            if(m==null || !m.Valide || !W.MilitaryInitiatives || !Rules109.Enabled(Modules109.Support) ||
               S.Game!=m.Partie || W.Turn!=S.Turn || !W.Active(m.Garant) || !W.Active(m.Hote))
                return AvisGarnison33.Incoherent;
            var g=S.Garanties31.Find(x=>x.Id==m.Garantie);
            if(g==null || g.Garant!=m.Garant || g.Protege!=m.Hote || !g.Active(W.Turn) ||
               !RelationsGarantie31(m.Garant,m.Hote) || Shield(m.Garant)?.Contains(m.Hote)==true)
                return AvisGarnison33.Incoherent;

            // Une ville ne doit pas servir de prétexte pour choisir arbitrairement
            // entre deux fronts. Une ambiguïté doit être levée avant lecture.
            int ennemi=-1;
            foreach(var a in S.Calls){
                if(!g.Justifie(a) || a.State!=CallState.Fighting || a.Mode!=Effort.Fight ||
                   !a.PostedOnce || !a.JoinedWarStart.HasValue || a.JoinedWarStart.Value<a.Opened ||
                   a.JoinedWarStart.Value>W.Turn || !W.Active(a.Target) || a.Target==m.Garant || a.Target==m.Hote)continue;
                int e=a.Target;
                var front=W.Fronts[m.Hote,e];
                var secours=W.Fronts[m.Garant,e];
                if(front==null || secours==null || front.Start!=a.Start || secours.Start!=a.JoinedWarStart ||
                   W.Relation[m.Hote,e]!=7 || W.Relation[e,m.Hote]!=7 ||
                   W.Relation[m.Garant,e]!=7 || W.Relation[e,m.Garant]!=7 ||
                   !AgressionGarantie31(m.Hote,e,front))continue;
                if(ennemi!=-1)return AvisGarnison33.Incoherent;
                ennemi=e;
            }
            var natif=W.Bank as Native;
            if(ennemi<0 || natif==null)return AvisGarnison33.Incoherent;
            return natif.LireGarnison33(m,W.Turn,ennemi,out refus);
        }
    }
}
