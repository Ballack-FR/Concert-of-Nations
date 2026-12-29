using System.Collections.Generic;
using System.Reflection;
using Amplitude.Mercury.UI;
using HarmonyLib;

namespace Concert {
    public sealed partial class Plugin {
        ManagementBanner management101;
        MenuBanner menu101;
        MandatoryBanner obligations101;
        static readonly FieldInfo mandatoryId101=AccessTools.Field(typeof(MandatoryBanner_Item),"mandatoryId");

        // The game pools these buttons. Only inspect the currently bound items,
        // never the sample or every child of the HUD.
        IEnumerable<MandatoryBanner_Item> Obligations101(){
            var center=PartOf<MandatoryBanner_Item>(obligations101,"centerItem");
            if(center!=null)yield return center;
            var around=PartOf<List<MandatoryBanner_Item>>(obligations101,"currentPeripheralItems");
            if(around!=null)foreach(var item in around)if(item!=null)yield return item;
            var extras=PartOf<MandatoryBanner_Extras>(obligations101,"extras");
            var more=PartOf<List<MandatoryBanner_Item>>(extras,"currentItems");
            if(more!=null)foreach(var item in more)if(item!=null)yield return item;
        }
    }
}
