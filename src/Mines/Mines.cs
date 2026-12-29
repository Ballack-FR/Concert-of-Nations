using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed class Mines34 {
        internal readonly int[] EnCours,Archives;
        internal Mines34(Panel p,DepositList livre){
            EnCours=livre.Leases.Where(i=>p.Leases[i].Active).ToArray();
            Archives=livre.Leases.Where(i=>!p.Leases[i].Active).ToArray();
        }
        internal static int Paire(int audience,int filtre)=>audience>=0?audience:filtre;
        // La sélection se réduit mais le joueur doit revoir les nouveaux totaux.
        internal static bool Actualiser(List<MinePick117> selection,IEnumerable<MinePick117> disponibles){
            int retires=selection.RemoveAll(a=>!disponibles.Any(a.Same));
            return retires==0 && selection.Count!=0;
        }
    }
}
