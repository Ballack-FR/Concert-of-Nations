namespace Concert {
    static class ContractPicture105 {
        internal static int Mine(Lease a)=>Mine(a.Resource,a.Product);
        // Use the definition exposed to this seat. An index alone may refer to a modded resource.
        internal static int Mine(int resource,string product){
            const int warehouse=13;
            if(string.IsNullOrWhiteSpace(product))return warehouse;
            string key=product.Trim().Replace("_","").ToUpperInvariant();
            if(key.StartsWith("RESOURCE",System.StringComparison.Ordinal))key=key.Substring(8);
            switch(key){
                case "STRATEGIC01":return resource==0?12:warehouse;
                case "STRATEGIC02":return resource==1?0:warehouse;
                case "STRATEGIC03":return resource==2?14:warehouse;
                case "STRATEGIC04":return resource==3?14:warehouse;
                case "STRATEGIC05":return resource==4?11:warehouse;
                case "STRATEGIC06":return resource==5?2:warehouse;
                case "STRATEGIC07":return resource==6?10:warehouse;
                case "STRATEGIC08":return resource==7?10:warehouse;
                case "HORSE":case "HORSES":case "CHEVAUX":return 12;
                case "COPPER":case "CUIVRE":return 0;
                case "IRON":case "FER":case "COAL":case "CHARBON":return 14;
                case "SALTPETER":case "SALTPETRE":case "SALPÊTRE":case "SALPETRE":return 11;
                case "OIL":case "PETROLEUM":case "PÉTROLE":case "PETROLE":return 2;
                case "ALUMINUM":case "ALUMINIUM":case "URANIUM":return 10;
                default:return warehouse;
            }
        }
        internal static int Credit(Loan a,int institution){
            if(a.Program!=0 || a.Creditor==institution)return 6;
            return a.Issue!=0?5:1;
        }
    }
}
