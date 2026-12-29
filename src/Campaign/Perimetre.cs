namespace Concert {
    // Ces portes ne s'appliquent qu'aux nouveaux engagements. Les options de la
    // campagne continuent de régir le service des droits déjà inscrits au journal.
    internal static class Perimetre125 {
        internal static bool Emissions => false;
        internal static bool Mandats => false;
        internal static bool Escales => false;
        internal static bool Chantiers => false;
    }
}
