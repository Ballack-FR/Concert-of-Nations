namespace Concert {
    sealed partial class Native {
        internal static bool Decouvert33(Mission31 mission){
            var monde=Current;
            var s=Plugin.Journal32(monde);
            return s!=null && Detection33.Active && s.Signaler33(mission,Turn(monde));
        }
    }
}
