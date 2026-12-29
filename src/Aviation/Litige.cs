using Concert;
using System.Linq;
namespace ConcertStopovers.Natif {
    internal static partial class Liaison {
        // La signature engage les deux pays. Les vols déjà convenus gardent leur propre contrôle.
        static bool Negociable34(Council c,Demande offre)=>
            Droit(c,offre) && !c.LitigeMilitaire34(offre.Visiteur,offre.Hote);
    }
}
namespace Concert {
    sealed partial class Council {
        internal bool LitigeMilitaire34(int i,int j)=>Defiance33(i,j) || Defiance33(j,i);
    }
    sealed partial class Panel {
        // Seulement les incidents déjà visibles du siège et de cet interlocuteur.
        internal string MotifMilitaire34(int autre){
            if(autre<0 || !Incidents33.Any(x=>x.Autre(Who)==autre && x.Litige(Turn)))return null;
            return LibelleGarantie31.Choix(
                "Accord bloqué par un litige bilatéral",
                "Agreement blocked by a bilateral dispute",
                "Abkommen wegen bilateralem Streit blockiert",
                "Acuerdo bloqueado por una disputa bilateral",
                "Accordo bloccato da una disputa bilaterale",
                "Acordo bloqueado por disputa bilateral",
                "Spór dwustronny blokuje porozumienie",
                "Соглашение блокирует двусторонний спор",
                "İkili anlaşmazlık anlaşmayı engelliyor",
                "양국 간 분쟁으로 협정 보류",
                "双边争端导致协议暂停",
                "雙邊爭端導致協議暫停");
        }
    }
}
