using System;
using Amplitude.Mercury.UI.Helpers;
using Amplitude.Mercury.Data.Simulation;

namespace Concert {
    public sealed partial class Plugin {
        static readonly System.Reflection.FieldInfo resourceText99=
            HarmonyLib.AccessTools.Field(typeof(Amplitude.Mercury.Utils),"TextUtils");

        // Match ResourceItem.UpdateUIMapper. The second argument is required:
        // the one-argument overload would also name undiscovered resources.
        string TradeProduct99(Product product){
            string label=null;
            try{
                var game=infoHelper?.GetValue(null) as GameUtils;
                var text=resourceText99?.GetValue(null) as TextUtils;
                if(game!=null && text!=null && drawing!=null && product.Id>=0){
                    ref var local=ref game.GetCurrentEmpireInfo();
                    if(local.EmpireIndex==drawing.Who && local.ResourceInfo!=null && product.Id<local.ResourceInfo.Length){
                        var mapper=game.Resources.GetUIMapper((ResourceType)product.Id,ref local);
                        if(mapper!=null && !String.IsNullOrEmpty(mapper.Title))label=text.Localize(mapper.Title,false);
                    }
                }
            }catch(Exception){ /* A missing mod label must not break the list. */ }
            return TradeTitle99.Read(product,label);
        }
    }
}
