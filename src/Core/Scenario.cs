using System;
using System.IO;
namespace Concert {
    // Only a new built-in scenario changes its campaign ID after loading the template.
    static class Scenario114 {
        internal static Modules109 Options(bool hasJournal,Modules109? stored,Modules109? choice,
            object origin,object session){
            if(hasJournal)throw new InvalidDataException("Le modèle contient un journal Concert lié à une autre campagne");
            if(stored.HasValue)return stored.Value;
            return origin!=null && ReferenceEquals(origin,session) && choice.HasValue?choice.Value:Salon110.Public;
        }

        internal static bool Bind(ref bool pending,ref string game,string current){
            if(pending){
                if(game==current)return false;
                if(!Guid.TryParse(current,out var id) || id==Guid.Empty)
                    throw new InvalidDataException("Identité du nouveau scénario invalide");
                game=current;
                pending=false;
            }
            if(game!=current)throw new InvalidDataException("Identité des options Concert incohérente");
            return true;
        }
    }
}
