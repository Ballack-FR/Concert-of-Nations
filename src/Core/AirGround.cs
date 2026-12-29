namespace Concert {
    // World.FreeConstructionInfo can leave a reference to a released slot.
    // A reference alone does not identify a live construction.
    static class AirGroundRule {
        internal static bool Free(int index,bool known,bool inQueue)=>
            index==-1 || index>=0 && known && !inQueue;

        // A normal exploitation is the city's automatic use of the land.
        // Never replace a developed district, or trust conflicting tile data.
        internal static bool Eligible(ulong mapped,ulong actual,bool ordinary,bool sameSite,bool poi)=>
            mapped==actual && (mapped==0 || ordinary && sameSite && !poi);
    }
}
