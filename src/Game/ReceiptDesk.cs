using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        OrderRecord119 record119;
        bool OrderRecord119(Panel p){
            var record=record119;
            if(record==null || record.Tab!=tab)return false;
            string title=L.T(Lobbies.Pages[tab]);
            BandeRegistre134(tab==2?5:21,114,62,title,92);
            if(BackAt108(44,131,title)){
                if(viaDiplomacy)RequestMap119(p,null,false,tab);
                else Choose(p,tab);
                return true;
            }
            int i=record.Find(p);
            if(i<0)Text(44,209,796,67,L.F("F088"),Quiet,16);
            else if(tab==2){
                ReceiptLine(p,i,212,false);
                var r=p.Receipts[i];
                Text(45,282,794,43,L.T("Trésor")+"    "+Stock(Brief.Before(p,r).Value)+"    →    "+
                    Stock(Brief.After(p,r).Value),Gold,17,true);
            }else{
                var e=p.Events[i];
                Text(44,202,245,30,L.F("Turn",e.Turn),Quiet,15);
                HistoryName103(p,new Rect(44,236,245,43),e.A==p.Who?e.B:e.A,Gold);
                string report=L.Report(e.Message,Product);
                Text(312,198,526,141,report,White,16);
                Help(new Rect(312,198,526,141),report);
            }
            if(return117?.Mail==true && Button(553,442,281,34,L.T("Retour")+" · "+L.F("VMail"),true))
                ReturnDecision117(p);
            return true;
        }
        ReceiptIndex receiptIndex;
        ReceiptSlice receiptSlice,receiptDirection;
        ReceiptChoices.Option[] receiptOptions;
        FlowTrace receiptTrace;
        readonly Texture2D[] flowSurfaces=new Texture2D[3];
        static readonly Color FlowBlue=new Color32(105,209,246,255);
        FlowKind flowKind;
        int flowParty=-1,flowDirection,flowPicker,flowFirst;
        bool flowChart,flowDaily,refreshTrace;
        bool byContract115;
        ContractFlow115[] contractRows115;
        string openFlow115;
        int detailFirst115;
        void RetireFlowTrace(){
            for(int i=0;i<flowSurfaces.Length;i++){
                if(flowSurfaces[i]!=null)Destroy(flowSurfaces[i]);
                flowSurfaces[i]=null;
            }
            receiptTrace=null;
        }
        void ResetReceipts(){
            receiptIndex=null;receiptOptions=null;receiptSlice=receiptDirection=null;RetireFlowTrace();flowChart=flowDaily=false;
            contractRows115=null;byContract115=false;openFlow115=null;detailFirst115=0;
            flowPicker=flowFirst=flowDirection=0;flowParty=-1;flowKind=FlowKind.All;
        }
        void RefreshReceiptFilter(){
            contractRows115=null;openFlow115=null;detailFirst115=0;
            receiptOptions=null;receiptSlice=receiptDirection=null;RetireFlowTrace();flowPicker=flowFirst=page=0;listKeys.Clear();gesture.Cancel();dragButton=-1;
            GUI.FocusControl(null);
        }
        static string FlowTitle(FlowKind kind){
            switch(kind){
                case FlowKind.All:return L.F("Types15");
                case FlowKind.Aid:return L.T("Subventions");
                case FlowKind.Loan:return L.T("Prêts");
                case FlowKind.Market:return L.F("BMShort");
                case FlowKind.Concession:return L.T("Concessions");
                case FlowKind.Fund:return L.T("Fonds");
                case FlowKind.Support:return L.F("RelMore");
                case FlowKind.Transport:return L.F("Ports15");
                case FlowKind.Training:return L.F("C018");
                case FlowKind.Research:return L.F("C019");
                default:return L.F("Other15");
            }
        }
        bool FlowFilter(Rect cell,string key,string title,bool active,bool expand=false,int player=-1,int count=-1){
            if(Tap(cell,"receipt#"+key))return true;
            if(Event.current.type!=EventType.Repaint)return false;
            bool hover=cell.Contains(Event.current.mousePosition);
            if(hover || active)Tile(cell,new Color32(123,150,179,(byte)(hover?70:39)),3);
            var label=new Rect(cell.x+9,cell.y,cell.width-(expand?38:count>=0?112:18),cell.height);
            var color=active?Gold:White;
            if(player>=0)HistoryName103(receiptIndex.Source,label,player,color);
            else if(player==ReceiptIndex.AirportWorks){
                string works=L.F("AirPaid16");
                SingleLine(label,works,plain??regular,color,14);
                Help(label,works);
            }
            else if(key=="list" || key=="contracts" || key=="chart")
                Legend(label,title,plain??regular,color,14,.25f,TextAnchor.MiddleCenter,12);
            else SingleLine(label,title,plain??regular,color,14);
            if(count>=0)Legend(new Rect(cell.xMax-96,cell.y,86,cell.height),count.ToString(),plain??regular,
                active?Gold:Quiet,13,.3f,TextAnchor.MiddleRight,10);
            if(hover){
                string info=TabHelp96.Flow(key,player>=0?NameOf(player):title);
                if(!String.IsNullOrEmpty(info))Help(cell,info);
            }
            if(expand)Text(cell.xMax-24,cell.y,19,cell.height,active?"−":"+",Gold,16,true,TextAnchor.MiddleCenter);
            if(active)Tile(new Rect(cell.x+4,cell.yMax-2,cell.width-8,1.5f),Gold,0,thread);
            return false;
        }
        bool FlowSelector(Rect cell,int picker){
            bool names=picker==2;
            if(names?flowParty!=-1:flowKind!=FlowKind.All){
                var clear=new Rect(cell.xMax-30,cell.y,30,cell.height);
                cell.width-=30;
                if(Tap(clear,"receipt#clear#"+picker)){
                    if(names)flowParty=-1;else flowKind=FlowKind.All;
                    RefreshReceiptFilter();return true;
                }
                if(Event.current.type==EventType.Repaint){
                    bool hover=clear.Contains(Event.current.mousePosition);
                    if(hover)Tile(clear,new Color32(123,150,179,70),3);
                    Cross(clear,hover?White:Gold);
                    Help(clear,L.F(names?"Partners15":"Types15"));
                }
            }
            string title=names?L.F("Partners15"):FlowTitle(flowKind);
            if(!FlowFilter(cell,names?"name":"type",title,flowPicker==picker,true,names?flowParty:-1))return false;
            flowPicker=flowPicker==picker?0:picker;
            receiptOptions=null;flowFirst=-1;listKeys.Clear();return true;
        }
        void FlowChoices(ReceiptIndex index){
            bool names=flowPicker==2;
            if(receiptOptions==null)receiptOptions=names?ReceiptChoices.Partners(index,flowKind,flowDirection,Introduced):
                ReceiptChoices.Types(index,flowParty,flowDirection);
            // Garder Tous en tête. Les neuf empires tiennent sous ce choix sans défilement.
            const int visible=10;
            int n=receiptOptions.Length,step=Math.Min(48,310/Math.Min(n,visible));
            bool Selected(ReceiptChoices.Option item)=>names?item.Partner==flowParty:item.Kind==flowKind;
            if(flowFirst<0)flowFirst=Rows.Reveal(0,Array.FindIndex(receiptOptions,Selected)-1,visible-1);
            flowFirst=ScrollRows(flowFirst,n-1,visible-1,new Rect(34,201,844,312));
            for(int j=0;j<visible && j+flowFirst<n;j++){
                var item=receiptOptions[j==0?0:j+flowFirst];
                string title=names?L.F("Partners15"):FlowTitle(item.Kind);
                var box=new Rect(46,202+j*step,805,Math.Min(44,step-2));
                if(FlowFilter(box,"option#"+flowPicker+"#"+(names?item.Partner:(int)item.Kind),title,
                    Selected(item),false,names?item.Partner:-1,item.Count)){
                    flowParty=item.Partner;flowKind=item.Kind;
                    RefreshReceiptFilter();return;
                }
            }
        }
        bool FlowTotal(int x,int width,int sign,string title,long value,Color color){
            var box=new Rect(x,201,width,28);
            bool active=flowDirection==sign,available=active || sign==0 || value!=0;
            if(available && Tap(box,"direction#"+sign)){
                flowDirection=active?0:sign;
                RefreshReceiptFilter();return true;
            }
            if(Event.current.type!=EventType.Repaint)return false;
            if(box.Contains(Event.current.mousePosition)){
                if(available)Tile(box,new Color32(128,157,184,47),3);
                string tip=L.F(sign==0?"FlowNet93":sign==1?"FlowIn93":"FlowOut93");
                if(sign==0)tip+="\n"+Units(receiptSlice.Received)+" − "+Units(receiptSlice.Spent)+" = "+Tip16.Strong(Signed(value));
                Help(box,Tip16.Card(title+"    "+Signed(value),tip));
            }
            if(active)Tile(new Rect(x+6,box.yMax-1,width-12,1),Gold,0);
            SingleLine(new Rect(x+6,201,width*.53f,28),title,regular,Quiet,13);
            Legend(new Rect(x+width*.54f,201,width*.46f-7,28),Signed(value),plain??regular,available?color:Quiet,15,.28f,TextAnchor.MiddleRight,11);
            return false;
        }
        void ReceiptDesk(Panel p){
            if(receiptIndex==null || !ReferenceEquals(receiptIndex.Source,p)){
                if(receiptIndex!=null && (receiptIndex.Source.Generation!=p.Generation || receiptIndex.Source.Who!=p.Who))
                    ResetReceipts();
                contractRows115=null;receiptIndex=new ReceiptIndex(p);receiptOptions=null;receiptSlice=receiptDirection=null;refreshTrace=true;
                if(flowParty!=-1 && !ReceiptChoices.Known(p,flowParty,Introduced)){
                    flowParty=-1;RefreshReceiptFilter();
                }
            }
            BandeRegistre134(5,114,54,L.T(Lobbies.Pages[2]));
            if(FlowSelector(new Rect(43,169,184,30),1) || FlowSelector(new Rect(231,169,231,30),2))return;
            if(FlowFilter(new Rect(470,169,98,30),"list",L.F("List15"),!flowChart && !byContract115 && flowPicker==0)){
                byContract115=flowChart=false;RefreshReceiptFilter();return;
            }
            if(FlowFilter(new Rect(571,169,143,30),"contracts",L.F("FlowContract115"),byContract115 && flowPicker==0)){
                byContract115=true;flowChart=false;RefreshReceiptFilter();return;
            }
            if(FlowFilter(new Rect(717,169,111,30),"chart",L.F("Chart15"),flowChart && flowPicker==0)){
                byContract115=false;flowChart=true;RefreshReceiptFilter();return;
            }
            var gap=Brief.SinceLast(p);
            string hint=L.F("Flows15");
            if(gap.HasValue)hint+="\n"+L.F("VSince",Change(gap.Value));
            Cue(838,174,hint);
            Rule(200);
            if(flowPicker!=0){FlowChoices(receiptIndex);return;}
            if(receiptSlice==null)receiptSlice=receiptIndex.Select(flowKind,flowParty,0);
            var all=receiptSlice;
            if(FlowTotal(42,266,1,L.F("In15"),all.Received,FlowBlue) ||
               FlowTotal(313,266,-1,L.F("Out15"),-all.Spent,Gold) ||
               FlowTotal(584,271,0,L.F("Net15"),all.Net,Silk))return;
            if(receiptDirection==null)receiptDirection=flowDirection==0?all:receiptIndex.Select(flowKind,flowParty,flowDirection);
            var rows=receiptDirection;
            Rule(230);
            if(rows.Indices.Length==0){
                if(receiptTrace!=null)RetireFlowTrace();
                listKeys.Clear();
                Text(48,303,797,68,p.Receipts.Length==0?L.T("Aucun versement confirmé."):L.F("NoFlow15"),Quiet,16,false,TextAnchor.MiddleCenter);
                return;
            }
            if(flowChart){listKeys.Clear();DrawFlows(rows);return;}
            if(byContract115){DrawContracts115(p,rows);return;}
            page=ScrollRows(page,rows.Indices.Length,5,new Rect(30,232,850,283));
            for(int i=0;i<5 && page+i<rows.Indices.Length;i++){
                int y=236+i*56;
                if(i>0)Rule(y-4);
                ReceiptLine(p,rows.Indices[page+i],y);
            }
        }
        void DrawContracts115(Panel p,ReceiptSlice rows){
            if(contractRows115==null)contractRows115=ContractFlow115.Group(p,rows);
            var active=openFlow115==null?null:Array.Find(contractRows115,x=>x.Key==openFlow115);
            if(active!=null){
                if(BackAt108(44,244,L.F("FlowContract115"))){
                    openFlow115=null;listKeys.Clear();return;
                }
                ContractLine115(p,active,236,true);
                var items=active.Rows.Indices;
                detailFirst115=ScrollRows(detailFirst115,items.Length,4,new Rect(30,289,850,226));
                for(int i=0;i<4 && i+detailFirst115<items.Length;i++){
                    int y=293+56*i;
                    Rule(y-4);ReceiptLine(p,items[detailFirst115+i],y);
                }
                return;
            }
            openFlow115=null;
            page=ScrollRows(page,contractRows115.Length,5,new Rect(30,232,850,283));
            for(int i=0;i<5 && page+i<contractRows115.Length;i++){
                var item=contractRows115[page+i];
                int y=236+i*56;
                var area=new Rect(42,y,812,51);
                if(Tap(area,"flow#"+item.Key)){
                    openFlow115=item.Key;detailFirst115=0;listKeys.Clear();return;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                if(i>0)Rule(y-4);
                if(area.Contains(Event.current.mousePosition))Tile(area,new Color32(109,138,169,56),3);
                ContractLine115(p,item,y,false);
            }
        }
        void ContractLine115(Panel p,ContractFlow115 item,int y,bool detail){
            if(Event.current.type!=EventType.Repaint)return;
            var first=p.Receipts[item.Rows.Indices[0]];
            int x=detail?87:46;
            string title=item.SupportPartner>=0?L.F("RelMore"):item.Site==null?ReceiptTitle(p,first):Product(item.Site.Product);
            string state=item.Ended>=0?L.F("H102",item.Ended):string.IsNullOrEmpty(item.Reason)?"":L.Report(item.Reason,Product);
            string date=L.F("Turn",item.Last);
            int other=item.SupportPartner>=0?item.SupportPartner:first.From==p.Who?first.To:first.From;
            string expense=Dispatches.ExpenseTitle(first);
            if(expense!=null)SingleLine(new Rect(x,y,265-x,50),expense,plain??regular,White,14);
            else HistoryName103(p,new Rect(x,y,265-x,50),other,White);
            SingleLine(new Rect(274,y,230,25),title,plain??regular,Gold,15);
            SingleLine(new Rect(274,y+25,230,24),state==""?L.F("FlowLast115")+"  "+date:state,regular,Quiet,12);
            // Three milestones, not a time scale. The last marker stays hollow if no due date is known.
            Tile(new Rect(524,y+13,156,1),Silk,0);
            void MarkDate(int at,int turn,Color ink){
                Tile(new Rect(at-4,y+9,9,9),ink,4.5f);
                if(turn<0)Tile(new Rect(at-2,y+11,5,5),Raised,2.5f);
                Legend(new Rect(at-34,y+19,68,29),turn<0?"—":Units(turn),plain??regular,ink,13,.25f,TextAnchor.MiddleCenter,10);
            }
            MarkDate(524,item.First,Quiet);MarkDate(602,item.Last,Gold);MarkDate(680,item.Next,item.Next<0?Quiet:White);
            Legend(new Rect(716,y,detail?132:107,51),Signed(item.Rows.Net),plain??regular,item.Rows.Net<0?Gold:White,16,.22f,TextAnchor.MiddleRight,11);
            if(!detail)Text(829,y,24,51,"›",Gold,20);
            var box=new Rect(272,y,582,51);
            if(box.Contains(Event.current.mousePosition)){
                string history=L.F("FlowFirst115")+"    "+L.F("Turn",item.First)+"\n"+L.F("FlowLast115")+"    "+date;
                if(item.Next>=0)history+="\n"+L.F("FlowNext115")+"    "+L.F("Turn",item.Next);
                Help(box,Tip16.Card(title,history+(state==""?"":"\n"+state),L.F("Net15"),
                    Units(item.Rows.Received)+" − "+Units(item.Rows.Spent)+" = "+Signed(item.Rows.Net)));
            }
        }
        void DrawFlows(ReceiptSlice rows){
            if(FlowFilter(new Rect(44,231,149,24),"running",L.F("Running15"),!flowDaily)){
                if(flowDaily){flowDaily=false;RetireFlowTrace();}return;
            }
            if(FlowFilter(new Rect(196,231,149,24),"daily",L.F("Daily15"),flowDaily)){
                if(!flowDaily){flowDaily=true;RetireFlowTrace();}return;
            }
            if(Event.current.type!=EventType.Repaint)return;
            // Une nouvelle publication du panneau ne change pas forcément les reçus.
            if(receiptTrace==null || refreshTrace){
                var next=rows.Curve(!flowDaily);
                if(receiptTrace==null || !receiptTrace.Matches(next)){
                    RetireFlowTrace();
                    receiptTrace=new FlowTrace(next);
                }
                refreshTrace=false;
            }
            var trace=receiptTrace;
            var curve=trace.Curve;
            if(curve.Turns.Length==0)return;
            const float bottom=FlowTrace.Bottom,top=bottom-FlowTrace.HeightOfPlot,start=FlowTrace.Left,span=FlowTrace.Span;
            int range=curve.Last-curve.First;
            float X(int turn)=>start+trace.X(turn);
            float Y(long value)=>bottom-trace.Rise(value);
            var mouse=Event.current.mousePosition;
            var selected=trace.Highlight(mouse.x,mouse.y,flowDirection);
            bool hover=new Rect(start-5,top-5,span+10,bottom-top+10).Contains(mouse);
            int turnAt=hover?trace.TurnAt(mouse.x-start):curve.Last;
            var focus=curve.At(turnAt);
            foreach(long value in trace.Ticks){
                float y=Y(value);
                if(value==0)Tile(new Rect(start-7,y-.75f,span+14,1.5f),new Color32(226,232,242,160),0);
                else Rule(y,start,span);
                Legend(new Rect(39,y-12,96,24),Signed(value),plain??regular,value==0?Silk:Quiet,12,.2f,TextAnchor.MiddleRight,9);
            }
            int labels=Math.Min(8,range);
            for(int i=0;i<=labels;i++){
                int t=curve.First+(int)((long)range*i/Math.Max(1,labels));
                Legend(new Rect(X(t)-36,456,72,25),t.ToString(),plain??regular,Quiet,12,.2f,TextAnchor.MiddleCenter,9);
            }
            if(hover)Tile(new Rect(X(turnAt)-.5f,top,1,bottom-top),new Color32(205,219,235,132),0);
            // Le tracé, le curseur et les graduations suivent ensemble la matrice de la fenêtre.
            Color Ink(FlowLine line)=>line==FlowLine.Received?FlowBlue:line==FlowLine.Paid?Gold:Silk;
            void Trace(FlowLine line){
                bool hot=selected==line;
                var ink=Ink(line);
                if(selected.HasValue && !hot)ink.a*=.62f;
                if(range>0){
                    var surface=flowSurfaces[(int)line];
                    if(surface==null){
                        surface=flowSurfaces[(int)line]=new Texture2D(FlowTrace.Width,FlowTrace.Height,TextureFormat.RGBA32,false);
                        surface.wrapMode=TextureWrapMode.Clamp;surface.filterMode=FilterMode.Bilinear;
                        surface.LoadRawTextureData(trace.Pixels(line));surface.Apply(false,true);
                    }
                    // Renforcer le tracé autour de son axe en réutilisant le même masque.
                    void Stroke(float dx,float dy)=>Tile(new Rect(start-FlowTrace.Margin+dx,top-FlowTrace.Margin+dy,
                        FlowTrace.Width,FlowTrace.Height),ink,0,surface);
                    if(hot){Stroke(-1,0);Stroke(1,0);Stroke(0,-1);Stroke(0,1);}
                    Stroke(0,0);
                }
                float px=X(turnAt),py=Y(focus.Value(line));
                float radius=hot || line==FlowLine.Net?5:line==FlowLine.Paid?4:3;
                Tile(new Rect(px-radius,py-radius,2*radius,2*radius),ink,radius);
                if(hot)Tile(new Rect(px-2.5f,py-2.5f,5,5),new Color32(19,38,61,255),2.5f);
            }
            if(flowDirection==0 && selected!=FlowLine.Net)Trace(FlowLine.Net);
            if(flowDirection<=0 && selected!=FlowLine.Paid)Trace(FlowLine.Paid);
            if(flowDirection>=0 && selected!=FlowLine.Received)Trace(FlowLine.Received);
            if(selected.HasValue)Trace(selected.Value);
            string date=L.F("Turn",turnAt);
            Legend(new Rect(355,231,482,24),range==0?date:L.F("OilRange",curve.First,curve.Last),
                plain??regular,Quiet,13,.2f,TextAnchor.MiddleRight,10);
            // La légende décrit le point désigné. Les boutons du haut gardent les totaux de tous les tours.
            string caption="";
            Legend(new Rect(42,482,128,26),date,plain??regular,Silk,13,.2f,TextAnchor.MiddleLeft,10);
            void Key(FlowLine line,string key){
                var bounds=FlowTrace.LegendBox(line,flowDirection);
                if(!bounds.Valid)return;
                var cell=ToRect(bounds);
                bool hot=selected==line;
                var ink=Ink(line);
                string text=L.F(key)+"    "+Signed(focus.Value(line));
                if(hot)Tile(cell,new Color(ink.r,ink.g,ink.b,.14f),3);
                float height=hot?5:3;
                Tile(new Rect(cell.x+3,cell.center.y-height/2,15,height),ink,1);
                Legend(new Rect(cell.x+23,cell.y,cell.width-26,cell.height),text,plain??regular,ink,13,.2f,TextAnchor.MiddleLeft,10);
                if(hover)caption+=(caption.Length==0?"":"\n")+(hot?Tip16.Strong(text):text);
            }
            Key(FlowLine.Received,"In15");
            Key(FlowLine.Paid,"Out15");
            Key(FlowLine.Net,"Net15");
            if(hover)Help(new Rect(mouse.x-3,mouse.y-3,6,6),Tip16.Card(date+"    "+L.F(flowDaily?"Daily15":"Running15"),caption),live:true);
        }
    }
}
