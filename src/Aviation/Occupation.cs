using System;
using System.Reflection;
using Amplitude.Mercury.Simulation;
namespace Concert {
    sealed partial class Native {
        static class Souverainete36 {
            internal static readonly FieldInfo ville=Field(Ground.dist,"Settlement");
            internal static readonly FieldInfo origine=Field(Ground.city,"OriginalEmpire");
            internal static readonly FieldInfo etat=Field(Ground.city,"CityFlags");
        }

        // TryGetSettlementAt passe par le territoire de la case puis la région.
        // On ne déduit jamais la légitimité du seul drapeau de l’occupant.
        internal static bool? Occupation36(object city,object host,int tile){
            if(city==null || tile<0)return null;
            try{
                object[] args={tile,null};
                if(!(bool)Ground.getCity.Invoke(Ground.map.GetValue(null),args))return null;
                var flags=(CityFlags)Souverainete36.etat.GetValue(city);
                return Territoire36.Occupation(city,args[1],Entity(Ground.land.GetValue(city)),host,
                    (flags&CityFlags.Captured)!=0,Entity(Souverainete36.origine.GetValue(city)));
            }catch(Exception){return null;}
        }
        static bool? BailLibre36(object district,object host,int tile){
            try{return !Occupation36(Entity(Souverainete36.ville.GetValue(district)),host,tile);}
            catch(Exception){return null;}
        }
        internal static bool TerreLibre36(object city,object host,int tile)=>Occupation36(city,host,tile)==false;
    }
}
