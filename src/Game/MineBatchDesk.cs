using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // Identities survive sorting. Any change to the terms invalidates the review.

        readonly Dictionary<int,MinePick117> batchRows117=new Dictionary<int,MinePick117>();
        readonly List<MinePick117> batch117=new List<MinePick117>();
        int batchFirst117;
        bool batchReview117,batchCounter117,batchSending117;

        void ResetMineBatch117(){
            batch117.Clear();batchRows117.Clear();batchFirst117=0;
            batchReview117=batchCounter117=batchSending117=false;
        }
        void MineBatchResult117(int succeeded,int count){
            if(!batchSending117)return; // The player may already have left the sheet.
            batchSending117=false;
            if(succeeded==count){ResetMineBatch117();page=0;mineChoice=null;}
            else if(succeeded>0){
                batch117.RemoveRange(0,succeeded);
                batchFirst117=0;
            }
        }
        void BatchChoices117(Panel p,IEnumerable<int> choices){
            batchRows117.Clear();
            foreach(int k in choices){
                var pick=new MinePick117(p,mineMode,k);
                if(pick.Eligible(p))batchRows117[k]=pick;
            }
        }
        int BatchRows117(Panel p,int[] choices){
            BatchChoices117(p,choices);
            batch117.RemoveAll(old=>!batchRows117.Values.Any(old.Same));
            if(batchRows117.Count<2 && batch117.Count==0){
                batchRows117.Clear();return DepositRows108;
            }
            var first=batch117.FirstOrDefault();
            var group=batchRows117.Values.Where(a=>a.Together(first)).ToArray();
            if(first==null && group.All(a=>a.Together(group[0])))first=group[0];
            Rule(445,20,848);
            if(first==null){
                SingleLine(new Rect(37,455,816,42),L.F("BatchHint117"),regular,Quiet,14);
                return 4;
            }
            RegisterName(new Rect(36,455,218,42),first.Partner,White);
            if(Button(265,455,220,42,L.F("BatchAll117")+" ("+group.Length+")",false,batch117.Count<group.Length)){
                batch117.Clear();batch117.AddRange(group);
            }
            if(Button(496,455,152,42,L.F("Cancel108"),false,batch117.Count>0))batch117.Clear();
            if(Button(659,455,207,42,L.F("F092")+" ("+batch117.Count+")",false,batch117.Count>0 && !MineBatchBusy117)){
                BindDraft(first.Partner);batchReview117=true;batchCounter117=false;batchFirst117=0;
                confirmKey="";message="";GUI.FocusControl(null);
            }
            return 4;
        }
        bool BatchRow117(Rect row,int k,string key){
            if(!batchRows117.ContainsKey(k))return Tap(row,key);
            if(Event.current.type!=EventType.Repaint)BatchCheck117(k,(int)row.y);
            return Tap(new Rect(row.x,row.y,654,row.height),key) || Tap(new Rect(814,row.y,54,row.height),key);
        }
        void BatchCheck117(int k,int y){
            if(!batchRows117.TryGetValue(k,out var pick))return;
            int index=batch117.FindIndex(pick.Same);
            bool enabled=pick.Together(batch117.FirstOrDefault()) && !MineBatchBusy117;
            if(CheckChoice(676,y+15,136,index>=0,L.F("BatchSelect117"),"batch#"+mineMode+"#"+pick.Partner+"#"+pick.Tile,enabled)){
                if(index>=0)batch117.RemoveAt(index);else batch117.Add(pick);
            }
        }
        void BatchReview117(Panel p,DepositList book,DispatchItem[] work){
            if(batchSending117){
                Text(42,271,811,48,L.F("I019"),Gold,16,true,TextAnchor.MiddleCenter);
                return;
            }
            BatchChoices117(p,mineMode==3?work.Where(q=>!q.IsAirport).Select(q=>q.Index):mineMode==0?book.Sites:book.Leases);
            if(!Mines34.Actualiser(batch117,batchRows117.Values)){
                batchReview117=false;confirmKey="";GUI.FocusControl(null);ReviewAgain();return;
            }
            var first=batch117[0];
            if(!Bilateral(p,first.Partner))return;
            bool proposing=first.Site!=null,build=first.Build;
            if(Back108(L.F(mineMode==3?"Tasks15":proposing?"Sites":"MySites",mineMode==3?work.Length:proposing?book.Sites.Length:new Mines34(p,book).EnCours.Length))){
                if(batchCounter117)batchCounter117=false;else batchReview117=false;
                confirmKey="";message="";GUI.FocusControl(null);return;
            }
            int count=batch117.Count;
            RegisterName(new Rect(40,175,268,36),first.Partner,White);
            SingleLine(new Rect(325,175,510,36),L.F(first.Direction<0?"OilOperator":"OilHost")+"    "+L.F(proposing?"Sites":"MySites",count),plain??regular,Gold,15);
            bool editing=proposing || batchCounter117;
            if(editing){
                SingleLine(new Rect(42,302,270,28),L.F("D019"),regular,Gold,14);
                mineFee=FieldText(42,331,252,mineFee,6);
                if(proposing){
                    SingleLine(new Rect(320,302,210,28),L.T("Durée en tours"),regular,Gold,14);
                    mineLength=FieldText(320,331,209,mineLength,2);
                }
                SingleLine(new Rect(556,302,288,28),L.F("D020"),regular,Gold,14);
                if(Button(556,331,296,33,L.F("ChangeShare",mineShare)))mineShare=mineShare%100+25;
            }
            int.TryParse(mineLength,out int n);
            bool amountOk=int.TryParse(mineFee,out int fee) && fee>=0 && fee<=100000;
            bool valid=!editing || amountOk && (!proposing || n>=2 && n<=60);
            int price=0;
            if(proposing && batch117.All(a=>a.Site.Transfer))valid&=OptionLine(365,-117,true,0,first.Cost,out price);
            long start=0,total=0,reserve=p.Pledged+p.MinePledged117(),licences=0;
            int retry=p.Turn,envois136=0;
            int visible=editing?2:4;
            batchFirst117=ScrollRows(batchFirst117,count,visible,new Rect(32,212,838,visible*44));
            for(int i=0;i<count;i++){
                var a=batch117[i];var l=a.Lease;var s=a.Site;
                int rate=editing?fee:l.Fee,duration=proposing?n:build?l.Remaining(p.Turn):l.Duration;
                int share=editing?mineShare:l.Share;
                bool envoi=!batchCounter117 || Commerce136.Modifie(l,rate,share,l.Price);
                if(envoi){
                    envois136++;
                    start+=a.Cost+(long)rate;total+=a.Cost+(long)rate*duration;licences+=proposing?price:l.Price;
                }
                if(proposing && valid)retry=Math.Max(retry,p.MineRetry(s,fee,n,mineShare,price));
                // Costs include the transfer to the host and the royalty if production starts.
                // An incoming counteroffer is not a commitment until the operator accepts it.
                if(i<batchFirst117 || i>=batchFirst117+visible)continue;
                int y=212+44*(i-batchFirst117);
                string name=Product(proposing?s.Product:l.Product)+"    "+Place108(p,proposing?s.Host:l.Host,a.Tile);
                string detail=L.F("H021",Units(a.Cost))+"    "+L.F("OilRate",Units(rate))+"    "+L.F("RelRates",duration)+"    "+L.F("OperatorShare",share);
                SiteLine115(new Rect(42,y,270,42),name,regular,White,14,12);
                SiteLine115(new Rect(325,y,520,42),envoi?detail:Commerce136.Inchangee,regular,envoi?Quiet:Gold,14,12);
                Help(new Rect(42,y,803,42),name+"\n"+detail+"\n"+(proposing?L.F("D022"):MineOfferLabel108(p,l)+"\n"+TransferTip(l)));
                Rule(y+42,42,803);
            }
            bool affordable=first.Direction>0 || start+reserve<=p.Raw/1000L;
            bool ready=valid && envois136>0 && affordable && retry<=p.Turn && !MineBatchBusy117;
            if(batchCounter117 && valid && envois136>0 && envois136<count)
                SiteLine115(new Rect(42,365,805,32),Commerce136.Selection,plain??regular,Gold,14,12);
            string summary=!valid?L.F("D023"):envois136==0?Commerce136.Modifier:retry>p.Turn?L.F("RetryMine16",retry):!affordable?MotifMine139.Budget(p.Raw,reserve,start):
                L.F("BatchSign117")+"   "+Signed(first.Direction*start)+"      "+L.F("VAidTotal")+"   "+Signed(first.Direction*total);
            SiteLine115(new Rect(42,399,766,39),summary,plain??regular,ready?Gold:Rust,16,12);
            string hint=summary+"\n"+L.F("D038")+"\n"+L.F("D022")+(licences>0?"\n"+L.F("OilCost",Units(licences)):"");
            Cue(826,410,hint);Help(new Rect(42,399,766,39),hint);
            if(editing)Help(new Rect(42,302,810,62),Tip16.Card(L.F(proposing?"Sites":"MySites",count),summary,L.F("TooltipTerms16"),L.F("D022")));
            string label=proposing?L.T("Soumettre la convention"):build?L.F("Build15"):batchCounter117?L.T("Contre-offre"):L.T("Accepter");
            if(Button(42,450,360,42,label+" ("+envois136+")",false,ready)){
                SendBatch117(p,proposing?Act.ProposeMine:build?Act.BuildMine:batchCounter117?Act.CounterMine:Act.AcceptMine,fee,n,price);
                return;
            }
            if(editing || build)return;
            if(Confirm(p,"batch-refuse-"+String.Join(",",batch117.Select(a=>a.Lease.Id.ToString()).ToArray()),414,450,186,42,L.T("Refuser"),!MineBatchBusy117)){
                SendBatch117(p,Act.DeclineMine,0,0,0);return;
            }
            if(batch117.All(a=>!a.Lease.Countered) && Button(612,450,240,42,L.T("Contre-offre"),false,!MineBatchBusy117)){
                mineFee=first.Lease.Fee.ToString();mineShare=first.Lease.Share;
                batchCounter117=true;confirmKey="";message="";GUI.FocusControl(null);
            }
        }
        void SendBatch117(Panel p,Act action,int fee,int duration,int licence){
            // Une licence groupée reste celle de chaque dossier. Préserver l'ordre des réponses partielles.
            var lignes=action==Act.CounterMine
                ?batch117.FindAll(a=>Commerce136.Modifie(a.Lease,fee,mineShare,a.Lease.Price))
                :batch117;
            if(lignes.Count==0)return;
            var orders=lignes.Select(a=>{
                var s=a.Site;
                if(s!=null)return new Order{Other=s.Host,Id=s.Pool,Amount=fee,Periods=duration,Share=mineShare,Price=licence,
                    Action=Act.ProposeMine,Estimate=s.Cost,ExpectedTile=s.Tile,ExpectedResource=s.Resource,ExpectedQuantity=s.Quantity};
                return new Order{Other=a.Partner,Id=a.Lease.Id,Action=action,Price=a.Lease.Price,
                    Amount=action==Act.CounterMine?fee:0,Share=action==Act.CounterMine?mineShare:0};
            }).ToArray();
            batchSending117=true;
            if(!SubmitMineBatch117(p,orders))batchSending117=false;
            else{
                if(lignes!=batch117){batch117.Clear();batch117.AddRange(lignes);}
                GUI.FocusControl(null);
            }
        }
    }
}
