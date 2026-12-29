using System;

namespace Concert {
    [Flags]
    public enum Modules109 {
        None=0, Aid=1, Credit=2, Bonds=4, Fund=8, Trade=16, Congress=32,
        Support=64, Mines=128, Airports=256, All=511
    }

    public static class Rules109 {
        public const Modules109 Debt=Modules109.Credit|Modules109.Bonds|Modules109.Fund;
        public const Modules109 Sanctions=Modules109.Trade|Modules109.Congress;
        public static volatile Modules109 Active=Modules109.All;
        public static bool Enabled(Modules109 options)=>(Active & options)!=0;

        internal static Modules109 Required(Act act){
            if(act>=Act.Impose && act<=Act.DeclineBoycott)return Modules109.Trade;
            if(act>=Act.Protester33 && act<=Act.Refuser33 || act==Act.Autoriser32 || act==Act.Annuler32 || act==Act.Garantie31 || act>=Act.FoundPact && act<=Act.DenyProxy || act>=Act.Support && act<=Act.JoinFront)return Modules109.Support;
            if(act>=Act.JoinFund && act<=Act.OpposeFund)return Modules109.Fund;
            if(act>=Act.Lend && act<=Act.RecallLoan || act==Act.Buyout)return Modules109.Credit;
            // Debt management remains available on bond tranches and Fund instalments.
            if(act>=Act.RequestGrace && act<=Act.DenyGrace)return Modules109.Credit|Modules109.Bonds;
            if(act==Act.FreezeLoan || act==Act.CureLoan)return Debt;
            if(act>=Act.ProposeMine && act<=Act.EndMine || act>=Act.ExtendMine && act<=Act.DenyExtension ||
                act==Act.RenewMine)return Modules109.Mines;
            if(act==Act.Orient)return Modules109.All;
            if(act>=Act.Offer && act<=Act.End)return Modules109.Aid;
            if(act>=Act.FloatBond && act<=Act.CancelBond)return Modules109.Bonds;
            if(act==Act.Summon || act==Act.Ballot)return Modules109.Congress;
            if(act>=Act.RequestPort && act<=Act.CounterAirport || act==Act.Escale122 || act==Act.Projet29)return Modules109.Airports;
            return Modules109.None;
        }
    }
}
