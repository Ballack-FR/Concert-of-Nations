namespace Concert {
    static class TradeTitle99 {
        internal static string Read(Product item,string title){
            if(!string.IsNullOrWhiteSpace(title)){
                title=title.Trim();
                if(title[0]!='%' && !Technical(title))return title;
            }
            return L.F("ResourceNo",item.Id+1);
        }
        internal static bool Technical(string value){
            string key=value.Replace("_","").Replace(" ","");
            if(key.StartsWith("Resource",System.StringComparison.OrdinalIgnoreCase))key=key.Substring(8);
            if(key.EndsWith("Title",System.StringComparison.OrdinalIgnoreCase))key=key.Substring(0,key.Length-5);
            int start=key.StartsWith("Strategic",System.StringComparison.OrdinalIgnoreCase)?9:
                key.StartsWith("Luxury",System.StringComparison.OrdinalIgnoreCase)?6:-1;
            return start>=0 && start<key.Length && int.TryParse(key.Substring(start),out _);
        }
    }
}
