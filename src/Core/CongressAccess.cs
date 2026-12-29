namespace Concert {
    internal static class CongressAccess {
        internal static bool InRoom(bool visible,bool congress,bool diplomacy)=>visible && congress && !diplomacy && Rules109.Enabled(Modules109.Congress|Modules109.Fund);
    }
}
