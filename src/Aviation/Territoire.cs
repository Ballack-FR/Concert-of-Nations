namespace Concert {
    static class Territoire36 {
        // Vrai = capture attestée. Faux = autorité locale établie. Une lecture
        // incomplète interdit un nouveau chantier sans prouver une occupation.
        internal static bool? Occupation(object ville,object rattachement,object autorite,object hote,
            bool capture,object origine){
            if(ville==null || !ReferenceEquals(ville,rattachement))return null;
            if(capture)return true;
            if(hote==null || !ReferenceEquals(hote,autorite) || origine!=null)return null;
            return false;
        }
    }
}
