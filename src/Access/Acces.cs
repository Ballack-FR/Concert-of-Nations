namespace Concert {
    // Une intention d’ouverture peut traverser une nouvelle projection du même tour.
    // Elle ne transporte ni ordre ni autorisation de décision.
    sealed class Acces35 {
        Permit origine;
        int partenaire;
        long debut;
        Access.Box zone;
        internal bool Attente {get;private set;}
        internal void Annuler(){origine=null;Attente=false;}
        internal void Appuyer(Permit local,int autre,Access.Box cadre){
            Annuler();
            if(local==null || autre<0 || autre==local.Local || !cadre.Valid)return;
            origine=local;partenaire=autre;zone=cadre;
        }
        bool MemeCible(Permit local,int autre)=>origine!=null && origine.SameSeat(local) &&
            origine.Turn==local.Turn && autre==partenaire;
        internal void Relacher(Permit local,int autre,Access.Box cadre,long maintenant){
            if(Attente || !MemeCible(local,autre) || !zone.Equals(cadre)){Annuler();return;}
            debut=maintenant;Attente=true;
        }
        internal int Prendre(Permit local,Panel vue,int autre,int confirme,long maintenant){
            if(!Attente)return -1;
            if(!MemeCible(local,autre) || confirme>=0 && confirme!=autre || !local.Shows(vue) || vue.Revision<0 ||
               maintenant<debut || maintenant-debut>=2400){Annuler();return -1;}
            if(confirme<0 || !EmbassyVisit.Known(vue,autre))return -1;
            Annuler();
            return autre;
        }
        // Sur la rangée fixe, le panneau inférieur peut reprendre un pixel
        // au survol. Réserver aussi les deux pixels de séparation de HitAbove.
        internal static Access.Box Zone(Access.Box cadre,float decalage)=>decalage==0 && cadre.H>=23
            ?new Access.Box(cadre.X,cadre.Y,cadre.W,cadre.H-3):cadre;
    }
}
