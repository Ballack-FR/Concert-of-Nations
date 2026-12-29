using System;
using System.Linq;
namespace Concert {
    static class Terms {
        public static long OperatorUnits(long units,int share){
            return (units*share+99L)/100;
        }
        public static string Production(int quantity,int turns,int share){
            if(quantity<1 || turns<1 || turns>60 || share<25 || share>100 || share%25!=0)return "";
            long total=quantity*(long)turns,received=OperatorUnits(total,share);
            string rounding=total*share%100==0?"" : " ("+L.T("arrondi en faveur de l’exploitant")+")";
            return L.F("OutputSplit",total,received,total-received).Replace("    /    ","    ")+rounding;
        }
        public static string Cost(int construction,int fee,int turns){
            return L.F("BuildCap",construction+fee,construction+fee*(long)turns);
        }
        public static bool Interrupted(Panel p,Loan l){
            if(l.Creditor==p.Institution || l.Program>0)return false;
            if(l.Interrompu139)return true;
            int other=l.Creditor==p.Who?l.Debtor:l.Creditor;
            return !p.Links.Any(x=>x.Empire==other && x.Relation!=7);
        }
        public static string Payment(Panel p,Loan l){
            if(!l.Outstanding)return "";
            if(Interrupted(p,l))return L.T("Versements suspendus");
            if(l.Status==Phase.Missed)return L.F("DefaultBalance",l.Payoff());
            if(l.Standstill)return L.F(l.Arrears>0 || l.InterestDue>0?"B066":"CreditStandstill147");
            return L.F("NextPayment",l.Next,l.Instalment());
        }
        public static string PactDeadline(bool asked,int due,string reason){
            return asked && due>0?L.F("VLast",due-1):L.Report(reason);
        }
        public static string Deadline(string reason,bool pending,int due){
            string limit="avant T"+due;
            return L.H(reason)+(pending && !reason.Contains(limit)?"    •    "+L.F("ReplyDate",due):"");
        }
    }
}
