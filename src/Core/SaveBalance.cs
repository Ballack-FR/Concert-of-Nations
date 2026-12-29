using System;
using System.Linq;
namespace Concert {
    // Read one local stock, in thousandths. No repair, commands or separate persistence.
    internal sealed class SaveBalance {
        internal readonly int Raw,Turn;
        internal readonly int? ReceiptTurn;
        internal readonly long? Paid,Gap;
        SaveBalance(int raw,int turn,int who,Receipt last){
            Raw=raw;Turn=turn;
            if(last==null)return;
            ReceiptTurn=last.Turn;
            bool from=last.From==who;
            Paid=(from?-1000L:1000L)*last.Amount;
            Gap=(long)raw-(from?last.DebitAfter:last.CreditAfter);
        }
        internal static SaveBalance Read(Records s,Permit ticket,IBank bank,object world,int who,int generation){
            if(world==null || s==null || ticket==null || bank==null || !ReferenceEquals(ticket.World,world) ||
               ticket.Generation!=generation || ticket.Id!=s.Game || ticket.Turn!=s.Turn ||
               who!=ticket.Local || who<0 || who>=s.Count || bank.Count!=s.Count)return null;
            var last=s.Cash.Entries.LastOrDefault(r=>r.To==who || r.From==who);
            return new SaveBalance(bank.Raw(who),s.Turn,who,last);
        }
    }
}
