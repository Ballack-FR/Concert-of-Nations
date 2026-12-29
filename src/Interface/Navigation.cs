namespace Concert {
    public sealed partial class Plugin {
        // Même durée de validité que Confirm. Ne jamais effacer le résultat
        // d'un ordre arrivé entre la lecture du message et son retrait.
        void VerifierConfirmation136(Panel p){
            var siege=permit;
            if(!string.IsNullOrEmpty(confirmKey) && p!=null && p.Turn==confirmTurn && p.Revision==confirmRev &&
                siege!=null && siege.Shows(p) && p.Generation==hudGeneration && fault==null)return;
            AnnulerConfirmation136();
        }

        // L'autorisation native peut changer entre deux projections du même tour.
        void AnnulerConfirmation136(){
            if(!string.IsNullOrEmpty(confirmKey)){
                confirmKey="";
                gesture.Cancel();
            }
            confirmTurn=confirmRev=-1;
            const string invite="Cliquez à nouveau sur Confirmer pour valider cette décision.";
            if(message==invite){
#pragma warning disable 0420 // CompareExchange assure déjà l'accès atomique à ce champ volatile.
                System.Threading.Interlocked.CompareExchange(ref message,"",invite);
#pragma warning restore 0420
            }
        }

        // Les redessins de la fiche de changement doivent laisser vivre
        // l'appui sur Retour et sur les onglets traités avant la fiche.
        void RevoirPage136(int index){
            if(page>=0 && index<0){
                confirmKey="";gesture.Cancel();revisionForm.Cancel();
            }
            page=index;
        }

        // Une transition arrivée à échéance ne relance jamais la fenêtre.
        // Seule l'ouverture normale depuis la carte consomme cette position.
        Permit retourCourrier136;
        bool ConserverCourrier136(Panel p){
            var siege=retourCourrier136;
            var actuel=permit;
            if(siege==null)return false;
            if(fault!=null || viaDiplomacy || UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Escape) ||
                !UnityEngine.Application.isFocused || !siege.SameSeat(actuel) || !siege.Shows(p) || actuel.Turn!=p.Turn){
                retourCourrier136=null;
                return false;
            }
            return true;
        }
        bool ReprendreCourrier136(Panel p){
            if(!ConserverCourrier136(p) || !atMap || !shortcut || fromPartner>=0)return false;
            retourCourrier136=null;
            ShowMail115(p,true);
            mailView.First=Rows.Move(agendaFirst40,0,Dispatches.Mail(p).Length,5);
            ReviewAgain();agendaNotice40=reviewUntil;
            return true;
        }
    }
}
