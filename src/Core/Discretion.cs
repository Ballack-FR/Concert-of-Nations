using System;
using System.Linq;
namespace Concert {
    sealed partial class Council {
        bool MayReconsider(int i){
            return W.Active(i) && !W.Countries[i].Human && !W.Countries[i].Revolution && !Gov(i).Interim;
        }
        // The only balances used in a cancellation decision are the decision maker's own.
        long Cushion(int i){return Math.Max(10L,Math.Min(500L,-(long)W.Countries[i].Net+5L*W.Countries[i].Wars));}
        void BeforeRepayment(){
            for(int i=0;i<W.Count;i++){
                if(!MayReconsider(i))continue;
                var me=W.Countries[i];
                var policy=Gov(i).Policy;
                if(me.Deficit<Math.Max(2,Duration(2)) || me.Net>=0 ||
                   !(policy==Doctrine.Opportunism || policy==Doctrine.Independence || policy==Doctrine.Hegemony))continue;
                long cash=W.Bank.Raw(i)/1000;
                if(cash<=0 || cash>=Service(i)+Cushion(i))continue;
                var due=S.Loans.Where(l=>l.Debtor==i && !l.Standstill && l.Status==Phase.Current && l.Next<=W.Turn &&
                    (l.Program>0 || W.AtPeace(i,l.Creditor))).ToArray();
                if(due.Length==0 || cash>=due.Sum(l=>(long)l.Instalment()))continue;
                // A moratorium creates arrears. Choose one liability only and seek a negotiated exit.
                var cut=due.OrderBy(l=>l.Program>0?75:Priority(i,l.Creditor)).ThenByDescending(l=>l.Instalment()).First();
                if(Moratorium(i,cut.Id))
                    S.Note(cut.Creditor,i,"Prêt n° "+cut.Id+" • Moratoire pour préserver les dépenses vitales. Les arriérés restent dus.");
            }
        }
        void ReviewCommitments(){
            foreach(var l in S.Loans.Where(l=>l.Status==Phase.Waiting && l.Initiator==l.Debtor))
                if(!BorrowerStillWilling(l))Recall(l.Initiator,l.Id);
            foreach(var l in S.Loans.Where(l=>l.Status==Phase.Waiting && l.Initiator==l.Creditor)){
                int i=l.Creditor;
                if(MayReconsider(i) && Gov(i).Crisis && W.Bank.Raw(i)/1000L<l.Amount+Service(i)+Cushion(i))
                    Recall(i,l.Id);
            }
            foreach(var a in S.Aids.Where(a=>a.Status==Phase.Current && a.Exclusive)){
                if(!MayReconsider(a.To) || !W.AtPeace(a.From,a.To))continue;
                var g=Gov(a.To);
                if(g.Crisis || g.Policy!=Doctrine.Independence && g.Policy!=Doctrine.Opportunism)continue;
                if(Cost(a)>a.Amount && EndAid(a.To,a.Id))
                    S.Note(a.From,a.To,"Fin de l’aide n° "+a.Id+" • Le bénéficiaire reprend sa liberté de négociation.");
            }
            for(int i=0;i<W.Count;i++){
                if(!MayReconsider(i) || !Gov(i).Crisis)continue;
                long discretionary=W.Bank.Raw(i)/1000L-Service(i)-Cushion(i);
                foreach(var a in S.Aids.Where(a=>a.From==i && W.AtPeace(i,a.To) &&
                    (a.Status==Phase.Current || a.Status==Phase.Waiting && a.By==i)).OrderByDescending(a=>Priority(i,a.To)).ThenBy(a=>a.Id)){
                    if(discretionary>=a.Amount){discretionary-=a.Amount;continue;}
                    if(EndAid(i,a.Id))S.Note(i,a.To,"Fin de l’aide n° "+a.Id+" • Priorité aux dépenses intérieures en temps de crise.");
                }
            }
        }
        void DormantLeases(){
            if(W.Fields==null)return;
            foreach(var a in S.Leases.Where(l=>l.Status==Phase.Current && W.Turn-Math.Max(l.Start,l.Last)>=Math.Max(3,Duration(3)))){
                int who=-1;
                if(MayReconsider(a.Host)){
                    var g=Gov(a.Host);
                    if(g.Policy==Doctrine.Independence || g.Policy==Doctrine.Opportunism || g.Crisis || g.LastEnemy==a.Operator)who=a.Host;
                }
                if(who<0 && MayReconsider(a.Operator) && Gov(a.Operator).Crisis &&
                   Gov(a.Operator).Policy!=Doctrine.Loyalty && W.Bank.Raw(a.Operator)/1000L<a.Fee+Cushion(a.Operator))who=a.Operator;
                if(who>=0 && EndMine(who,a.Id))
                    S.Note(a.Operator,a.Host,"Fin de la concession n° "+a.Id+" • "+(W.Turn-Math.Max(a.Last,a.Start))+" tours d’inactivité.");
            }
        }
    }
}
