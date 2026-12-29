namespace Concert {
    sealed partial class Lease {
        // Indication de la vue seulement. Une lecture impossible ne vaut pas capture.
        [Newtonsoft.Json.JsonIgnore] internal bool SolIncertain36;
    }
    sealed partial class Council {
        internal const string MotifOccupation36="Territoire sous occupation militaire";
        // Le motif de clôture est commun aux deux parties. Exploration et visibilité sont distinctes.
        internal static bool? OccupationPartagee36(bool? capture,bool visible)=>
            capture==true && !visible?(bool?)null:capture;
        static bool MineOccupee36(Lease a,Site f)=>
            !a.Built && a.Same(f) && f.Seen && f.Occupation36==true;
        internal static string OccupationLocalisee36=>LibelleGarantie31.Choix(
            MotifOccupation36,"Territory under military occupation","Gebiet unter militärischer Besatzung",
            "Territorio bajo ocupación militar","Territorio sotto occupazione militare","Território sob ocupação militar",
            "Terytorium pod okupacją wojskową","Территория под военной оккупацией","Askerî işgal altındaki bölge",
            "군사 점령 중인 영토","军事占领区","軍事佔領區");
    }
}
