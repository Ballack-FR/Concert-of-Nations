namespace Concert {
    static class VisiblePages109 {
        internal static bool Tab(int index){
            switch(index){
                case 0:case 1:return Rules109.Enabled(Modules109.Aid);
                case 6:return Rules109.Enabled(Rules109.Debt);
                case 7:return Rules109.Enabled(Modules109.Fund);
                case 8:return Rules109.Enabled(Modules109.Support);
                case 9:return Rules109.Enabled(Modules109.Trade);
                case 10:return Rules109.Enabled(Modules109.Mines); case 12:return Rules109.Enabled(Modules109.Airports);
                default:return index>=0 && index<=11;
            }
        }
    }
}
