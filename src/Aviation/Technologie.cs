using System;
namespace Concert {
    sealed partial class Native : ITechnologie35 {
        // Ne remonter que la maîtrise du siège local. La technologie de l’hôte
        // reste une condition du devis, sans détail sur les recherches étrangères.
        bool? ITechnologie35.Maitrise35(int empire,bool militaire){
            try{
                if(!portsInstalled || Sidelined() || empire!=Local(sandbox) || empire<0 || empire>=Count)return null;
                var plan=militaire?Militaire29.Plan(At(empire)):airportPlan.Value;
                return AirportWorks.Maitrise35(plan,At(empire));
            }catch(Exception e){
                ReadError="Prérequis aérien • "+e.GetBaseException().Message;
                return null;
            }
        }
    }
}
