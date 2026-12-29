using System.Linq;

namespace Concert {
    // L'identité des contrats et des dépêches reste stable (10).
    // Seule la destination dans le salon distingue les deux bureaux.
    static class Air31 {
        internal const int Bureau=12, Taches=4;
        internal static int Page(DispatchItem item)=>item.IsAirport?Bureau:item.Tab;
        internal static int Page(int tab,int mode)=>tab==10 && (mode==2 || mode==Taches)?Bureau:tab;
        internal static string Titre(int tab,int mode)=>Page(tab,mode)==Bureau?Civil126.Titre:L.T(Lobbies.Pages[tab]);
        internal static DispatchItem[] Travail(Panel p,int partenaire,bool air)=>
            TradeWork.For(p,partenaire).Where(q=>q.IsAirport==air).ToArray();

    }
}
