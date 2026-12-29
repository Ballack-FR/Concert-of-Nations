using System;
namespace Concert {
    // The local copies already carry validated settlements. Keep separate the
    // price of an optional technology sale and amounts on the initial schedule.
    internal static class DealValue95 {
        internal static decimal? Unit(Lease a,int who){
            if(who<0 || a==null || (who!=a.Operator && who!=a.Host) || !a.Built ||
                a.Shipped<=0 || a.Shipped>a.Output)return null;
            return (decimal)a.TotalCost/a.Shipped;
        }
        internal static bool Interest(Loan a,int who,out int planned,out decimal share){
            planned=0;share=0;
            if(who<0 || a==null || (who!=a.Creditor && who!=a.Debtor) ||
                a.Start<0 || a.Amount<=0 || a.Length<=0)return false;
            planned=a.Projected()-a.Amount;
            share=100m*a.InterestPaid/a.Amount;
            return true;
        }
        internal static string Number(decimal value,IFormatProvider locale){
            if(value>0 && value<.01m)return "< "+.01m.ToString("0.00",locale);
            return decimal.Round(value,2,MidpointRounding.AwayFromZero).ToString("0.##",locale);
        }
    }
}
