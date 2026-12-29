using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed partial class Panel {
        // Les versements acquis restent gérables, seuls les nouveaux avenants sont filtrés.
        internal readonly HashSet<int> Avenants39=new HashSet<int>();
    }
    sealed partial class Council {
        bool Pacte39(int aide,int client,int ennemi,Front front){
            var t=Shield(aide);
            return t!=null && t.Contains(client) && !t.Contains(ennemi) &&
                front.Start>System.Math.Max(t.Joined[aide],t.Joined[client]);
        }
        bool Mandat39(int aide,int client,int ennemi,Appeal appel=null){
            if(!Rules109.Enabled(Modules109.Support) || !W.AtPeace(aide,client) || !ConfirmedWar(client,ennemi))return false;
            var f=W.Fronts[client,ennemi];
            if(!AgressionGarantie31(client,ennemi,f))return false;
            if(Pacte39(aide,client,ennemi,f))return true;
            if(!RelationsGarantie31(aide,client))return false;
            // L'appel ouvert à temps garde son délai, même après l'adhésion au pacte.
            if(appel!=null && appel.Pending && S.GarantieAppel31(appel) && AppelCompatible31(appel,f))return true;
            // Un pacte commun suspend la garantie, y compris sur un front antérieur.
            return Shield(aide)?.Contains(client)!=true &&
                S.Garanties31.Any(g=>g.Garant==aide && g.Protege==client && g.Active(W.Turn) && f.Start>g.Signature);
        }
    }
}
