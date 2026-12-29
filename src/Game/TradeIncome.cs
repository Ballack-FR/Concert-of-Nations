using System;
using System.Collections.Generic;
using System.Reflection;
using Amplitude.Mercury.Interop;
namespace Concert {
    sealed partial class Native {
        static class TradeNotices {
            internal static readonly FieldInfo agency=Field(Empire,"DepartmentOfCommunication"),
                list=Field(agency.FieldType,"Notifications");
        }
        internal TradeIncome Sales(int local){
            try{
                if(local<0 || local>=Count || Local(sandbox)!=local)return null;
                object office=TradeNotices.agency.GetValue(At(local));
                if(office==null)return null;
                var records=TradeNotices.list.GetValue(office) as List<Notification>;
                if(records==null || records.Count>4096)return null;
                var income=new TradeIncome();
                foreach(var message in records){
                    var sale=message as Notification<ResourceTradedNotificationData>;
                    if(sale!=null)income.Record(sale.NotificationId,sale.Data.SellerGain.Raw);
                }
                return income;
            }catch(Exception){return null;} // Optional diagnostic. Never affect the ledger.
        }
    }
    public sealed partial class Plugin {
        // The native save may happen before the local seat is published for the new turn.
        // On a transition omit the amount. This observation must never reject a save.
        void RecordSavedBalance(object box){
            try{
                SaveBalance reading=null;
                if(Native.OnThread(box) && ReferenceEquals(Native.Current,box))
                    reading=SaveBalance.Read(state,permit,new Native(box),box,Native.Local(box),
                        System.Threading.Volatile.Read(ref generation));
                if(reading==null){Logger.LogInfo("CONCERT SOLDE • contexte local indisponible");return;}
                Logger.LogInfo("CONCERT SOLDE • sauvegarde tour "+reading.Turn+" • millièmes • solde "+reading.Raw+
                    " • dernier mouvement "+(reading.Paid?.ToString()??"—")+" • tour du reçu "+
                    (reading.ReceiptTurn?.ToString()??"—")+" • depuis reçu "+(reading.Gap?.ToString()??"—"));
            }catch(Exception){ /* Optional observation. Do not influence persistence. */ }
        }
        void PublishReport(Panel next,Native bank){
            var previous=panel;
            next.Sales=bank.Sales(next.Who);
            bank.PublierSites133(next);
            panel=next;
            if(previous==null || previous.Turn!=next.Turn || previous.Generation!=next.Generation){
                var report=bank.AirSurveyReport(next);
                if(report!=null)Logger.LogInfo(report);
            }
            if(previous==null || previous.Turn!=next.Turn || previous.Revision!=next.Revision){
                int eligible=0,pending=0;
                foreach(var h in next.Sessions){if(h.CanCall)eligible++;if(h.CanVote)pending++;}
                Logger.LogInfo("CONCERT ACCÈS • tour "+next.Turn+" • fronts à soumettre "+eligible+
                    " • votes ouverts "+pending+" • aéroport chez vous "+(next.AirRead?next.HasHome.ToString():"?")+
                    " • sites proposés "+next.Airfields.Length+" • dossiers de transit "+next.AccessDeals.Length);
            }
            if(TradeIncome.Changed(previous,next)){
                // Local amounts only. No player name, save identifier or access to other treasuries.
                var sales=next.Sales;
                Logger.LogInfo("CONCERT COMMERCE • tour "+next.Turn+" • millièmes • solde "+next.Raw+
                    " • ventes notifiées "+sales.Count+" • total "+sales.Gain+" • dernière "+sales.Last+
                    " • depuis reçu "+(Brief.SinceLast(next)?.ToString()??"—"));
            }
        }
    }
}
