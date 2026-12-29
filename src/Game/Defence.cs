using UnityEngine;
using System.Linq;
namespace Concert {
    public sealed partial class Plugin {
        void CoalitionAudience109(Panel p,int other){
            var ballot=Defence109.Ballot(p,other);
            if(ballot!=null){
                if(Bilateral(p,other))Ballot(p,ballot,false);
                return;
            }
            var shared=Defence109.Shared(p,other);
            var own=Defence109.Shared(p,-1);
            bool invite=own!=null && Defence109.CanInvite(p,own.Id,other);
            People(43,190,809,43,Mark(other),White,19,true);
            Rule(240);
            if(shared!=null){
                Text(43,256,806,39,L.F("PactNo",shared.Id)+"    "+L.F("ActiveSince",shared.Start),Gold,17,true);
                Text(43,305,805,35,Panel.DebutPacte139(shared,p.Who,other),Gold,15);
                Text(43,341,805,55,Panel.ReglePacte139,White,14);
                Text(43,399,805,76,L.F("C013"),Quiet,14);
            }else if(invite){
                Text(43,255,805,41,L.F("C015")+"    "+L.F("PactNo",own.Id),Gold,17,true);
                Text(43,315,805,73,Guide128.Livre(Sujet128.Coalition)[1].Accroche,White,15);
                string report34=p.Extension39(own.Id,other);
                bool incompatible=report34.Length>0;
                Text(43,406,470,55,report34.Length>0?report34:L.F(incompatible?"PactAdmission117":"VUnanimous"),Quiet,14);
                Help(new Rect(535,413,315,40),incompatible?Tip16.Card(L.F("C015"),Tip16.Gold(report34)):Guide128.Aide(Sujet128.Coalition,0,1));
                if(Button(535,413,315,40,L.F("C015"),true,!incompatible))
                    SubmitOrder(p,new Order{Action=Act.ExtendPact,Id=own.Id,Other=other});
            }else{
                Text(43,256,805,41,L.F("B051"),Gold,17,true);
                Text(43,313,805,74,Guide128.Livre(Sujet128.Coalition)[1].Accroche,Quiet,15);
            }
        }
    }
}
