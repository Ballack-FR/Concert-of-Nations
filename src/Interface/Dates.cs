using System;
namespace Concert {
    sealed partial class Council {
        Docket Dates132(Docket dossier,Rescue r,int who){
            var me=dossier.Seats.Length==1?dossier.Seats[0]:null;
            bool clos=r.Stage!=Decision.Revision && r.Stage!=Decision.Ballot;
            if(clos && r.TourCloture132>=r.Opened && r.TourCloture132<=W.Turn)
                dossier.TourCloture132=r.TourCloture132.Value;
            if(me!=null && me.Vote!=0 && me.TourVote132>=r.Opened && me.TourVote132<r.Close && me.TourVote132<=W.Turn)
                dossier.TourPersonnel132=me.TourVote132.Value;
            // Une ancienne archive ne donne une date certaine que si la trace a survécu.
            // Le dernier vote ne clôt immédiatement que si tous les sièges ont voté.
            bool personnel=me!=null && me.Vote!=0 && dossier.TourPersonnel132<0;
            bool dernier=clos && dossier.TourCloture132<0 && r.Voted==r.Seats.Length;
            if(!personnel && !dernier)return dossier;
            const char separateurJournal='\u2022';
            string debut="Dossier n° "+r.Id+" "+separateurJournal+" vote ";
            string oui=debut+"favorable",non=debut+"défavorable";
            for(int i=S.History.Count-1;i>=0 && (personnel || dernier);i--){
                var e=S.History[i];
                if(e==null || e.A!=W.Count || e.Turn<r.Opened || e.Turn>=r.Close || e.Turn>W.Turn ||
                    (e.Message!=oui && e.Message!=non))continue;
                int sens=e.Message==oui?1:-1;
                if(!Array.Exists(r.Seats,s=>s.Empire==e.B && s.Vote==sens))continue;
                if(dernier){dossier.TourCloture132=e.Turn;dernier=false;}
                if(personnel && e.B==who){dossier.TourPersonnel132=e.Turn;personnel=false;}
            }
            return dossier;
        }
    }
}
