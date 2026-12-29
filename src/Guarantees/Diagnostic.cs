using System.Collections.Generic;
using System.Linq;
namespace Concert {
    enum Motif125 { Libre, Pacte, Occupé, Paix, Litige, Tension, Sanction, Indisponible }
    sealed partial class Panel {
        // Une seule cause par interlocuteur déjà visible. Aucun empire tiers dans la projection.
        internal readonly Dictionary<int,Motif125> Motifs125=new Dictionary<int,Motif125>();
    }
    sealed partial class Council {
        Motif125 Droit125(int i,int j,bool declaration){
            if(declaration && (!Rules109.Enabled(Modules109.Support) || S.Turn!=W.Turn ||
               S.Serial==int.MaxValue || W.Turn>int.MaxValue-12))return Motif125.Indisponible;
            if(Shield(i)?.Contains(j)==true)return Motif125.Pacte;
            if(!W.AtPeace(i,j))return Motif125.Paix;
            if(LitigeMilitaire34(i,j))return Motif125.Litige;
            if(Facing(i,j))return Motif125.Tension;
            if(Sanction(i,j)!=0)return Motif125.Sanction;
            if(declaration && S.Garanties31.Any(g=>g.Active(W.Turn) && (g.Garant==i || g.Garant==j && g.Protege==i)))
                return Motif125.Occupé;
            return Motif125.Libre;
        }
        void Diagnostic125(Panel p){
            foreach(var x in p.Links){
                int j=x.Empire;
                var g=p.Garanties31.FirstOrDefault(a=>a.Garant==j || a.Protege==j);
                p.Motifs125[j]=g==null?Droit125(p.Who,j,true):Droit125(g.Garant,g.Protege,false);
            }
            p.Garantissables31=p.Links.Where(x=>p.Motifs125[x.Empire]==Motif125.Libre &&
                !p.Garanties31.Any(g=>g.Garant==x.Empire || g.Protege==x.Empire)).Select(x=>x.Empire).ToArray();
        }
    }
}
