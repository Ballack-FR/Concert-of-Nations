using System;
using System.Reflection;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;

namespace Concert {
    sealed partial class Native {
        static class Transit133 {
            static readonly Type groupe=SimType("UnitCollection"),armee=SimType("Army");
            internal static readonly FieldInfo position=Field(groupe,"WorldPosition"),
                capacites=Field(groupe,"UnitTagAsAbilityAvailability");
            internal static readonly MethodInfo intrusion=Method(SimType("DepartmentOfDefense"),
                    "IsArmyTrespassing",armee,typeof(int)),
                invisible=Method(SimType("StealthAncillary"),"IsCollectionInvisible",groupe,Major),
                droit=Method(Affairs.foreign.FieldType,"HasDiplomaticAbilityWith",
                    typeof(int),typeof(DiplomaticAbility),typeof(bool)),
                verifier=Method(SimType("ArmyActionHelper"),"FillUseAirportArmyFailures",
                    armee,typeof(ArmyActionFailureFlags).MakeByRefType());
        }

        // Seule la dérogation liée à la piste dépend de ce contrôle. Lire le
        // groupe effectif à chaque validation, y compris pour un ordre direct.
        static bool Passage133(object army,object district){
            var n=portBank;
            if(n==null || army==null || district==null)return false;
            int guest=(int)Aviation.army.GetValue(army,null);
            object host=Aviation.owner.GetValue(district,null);
            int h=(int)index.GetValue(host);
            if(guest<0 || guest>=n.Count || guest==h)return false;
            // Ambition reste une intrusion au sens du contrôle d'accès.
            if(Convert.ToInt32(Transit133.intrusion.Invoke(null,new object[]{army,Aviation.Tile(district)}))!=0)
                return false;
            object office=Affairs.foreign.GetValue(n.At(guest));
            if((bool)Transit133.droit.Invoke(office,new object[]{h,DiplomaticAbility.CrossTerritory,false}))
                return true;
            // L'étiquette d'un seul diplomate ou d'un espion découvert ne
            // suffit pas. Le groupe entier doit être admis chez cet hôte.
            var tags=(UnitTagAvailability[])Transit133.capacites.GetValue(army);
            int diplomate=(int)UnitTagAsAbility.Diplomat;
            return tags!=null && tags.Length>diplomate && tags[diplomate]==UnitTagAvailability.EveryUnit ||
                (bool)Transit133.invisible.Invoke(null,new[]{army,host});
        }

        // Quand le contrôle diplomatique interrompt le départ, le moteur
        // n'examine ni le carburant ni le groupe. Après le carburant, reprendre
        // sa propre vérification du mouvement, de l'intrusion et du verrouillage.
        static ArmyActionFailureFlags VerifierGroupe133(object army){
            object[] args={army,ArmyActionFailureFlags.None};
            Transit133.verifier.Invoke(null,args);
            return (ArmyActionFailureFlags)args[1];
        }
    }

    static partial class Civil128 {
        internal static string Passagers133=>LibelleGarantie31.Choix(
            "En paix, le groupe doit être composé de diplomates ou rester invisible pour l’hôte, espions compris. Si une alliance ou l’ouverture des frontières donne le droit de passage, toute armée apte au vol peut passer.",
            "At peace, the entire group must be diplomats or stay hidden from the host, spies included. If an alliance or open borders grant passage, any army fit to fly can travel.",
            "Im Frieden muss die Gruppe nur aus Diplomaten bestehen oder verborgen bleiben, auch mit Spionen. Gewähren Bündnis oder offene Grenzen Durchzug, darf jede flugberechtigte Armee reisen.",
            "En paz, todo el grupo debe ser diplomático o permanecer oculto al anfitrión, espías incluidos. Si una alianza o las fronteras abiertas dan paso, puede viajar cualquier ejército apto para volar.",
            "In pace il gruppo deve avere solo diplomatici o restare invisibile all’ospite, spie comprese. Se un’alleanza o i confini aperti permettono il passaggio, può volare ogni esercito idoneo.",
            "Em paz, o grupo deve ter só diplomatas ou ficar oculto do anfitrião, incluindo espiões. Se uma aliança ou as fronteiras abertas derem passagem, pode viajar qualquer exército apto a voar.",
            "W czasie pokoju grupa musi składać się z dyplomatów lub pozostać ukryta, także ze szpiegami. Gdy sojusz lub otwarte granice dają prawo przejścia, może lecieć każda uprawniona armia.",
            "В мирное время в группе должны быть только дипломаты либо вся группа, включая шпионов, должна быть скрыта. Если союз или открытые границы дают право прохода, может лететь любая пригодная к перелёту армия.",
            "Barışta grup yalnızca diplomatlardan oluşmalı veya casuslar dâhil gizli kalmalıdır. İttifak veya açık sınırlar geçiş hakkı verirse uçuşa uygun her ordu geçebilir.",
            "평화 시에는 전원이 외교관이거나 첩자를 포함한 부대 전체가 상대에게 보이지 않아야 합니다. 동맹이나 국경 개방으로 통행권을 얻으면 항공 이동이 가능한 모든 군대가 통과할 수 있습니다.",
            "和平时期，部队必须全部由外交官组成，或全员对东道国隐形，包括间谍。若同盟或开放边境赋予通行权，所有符合空运条件的军队均可通行。",
            "和平時期，部隊必須全部由外交官組成，或全員對地主國隱形，包括間諜。若同盟或開放邊境賦予通行權，所有符合空運條件的軍隊均可通行。");
    }
}
