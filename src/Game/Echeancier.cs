using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        int bookGroup,creditFirst,loanPick=-1,curveFirst=-1,curveLoan=-1;
        bool portfolio,statementOnly;
        LoanReturn109 creditReturn;
        int creditHighlight=-1;
        Order pendingCredit;
        int origineEmission127,rangEmission127;
        bool RetourEmission127(Panel p){
            if(origineEmission127<=0 || creditReturn==null || !creditReturn.Matches(p.LoanBook109(Peer109)))return false;
            int id=origineEmission127,first=rangEmission127;
            var rows=p.MarketTitles(Peer109).Where(b=>!b.Live).ToArray();
            int pos=Array.FindIndex(rows,b=>b.Id==id);
            if(pos<0)return false;
            ChangeSheet();GUI.FocusControl(null);
            creditMode=2;bookArchive=true;bookId=id;bookFirst=Rows.Reveal(first,pos,5);
            return true;
        }
        void ResetCreditView(){
            origineEmission127=rangEmission127=0;
            pendingCredit=null;creditReturn=null;creditHighlight=-1;
            bookGroup=creditFirst=0;loanPick=curveFirst=curveLoan=-1;
            portfolio=statementOnly=false;
        }
        void PortfolioList(Panel p,int group=0){
            int first=portfolio && bookGroup==group?creditFirst:0;
            ChangeSheet();GUI.FocusControl(null);creditMode=1;portfolio=true;bookGroup=group;
            creditFirst=first;page=0;message="";
        }
        void ReturnToLoans(Panel p,LoanBook109 book){
            var mark=creditReturn;
            if(mark==null || !mark.Matches(book)){PortfolioList(p);return;}
            PortfolioList(p,mark.Group);
            creditFirst=mark.First;creditHighlight=mark.Id;
            if(mark.Closed(book))message=L.F("ClosedLoan109");
            else{
                int pos=Array.IndexOf(book.Rows(bookGroup),book.Find(mark.Id));
                if(pos>=0)creditFirst=Rows.Reveal(creditFirst,pos,5);
            }
        }
        bool SelectCredit(Panel p,Loan a,LoanReturn109 parent=null){
            var book=p.LoanBook109(viaDiplomacy?visit.Target:-1);
            int index=book.Find(a.Id);
            if(index<0 || p.Loans[index]!=a)return false;
            int peer=a.Debtor==p.Who?a.Creditor:a.Debtor;
            if(parent!=null && (!parent.Matches(book) || parent.Group!=2 || parent.Id!=a.Previous))return false;
            var courrier136=parent==null?null:return117;
            var mark=parent??new LoanReturn109(book,portfolio?bookGroup:LoanBook109.Group(a),portfolio?creditFirst:0,a.Id);
            ChangeSheet();GUI.FocusControl(null);creditMode=1;page=index;loanPick=a.Id;creditReturn=mark;return117=courrier136;
            if(!p.Archived103(peer) && peer!=p.Institution)selected=peer;
            message="";return true;
        }
        void LoanRows(Panel p,LoanBook109 book){
            void Filter(int group,string name){
                string hint=TabHelp96.Finance(6,group,true,name);
                if(FinancePage(group,name,bookGroup==group,true,false,hint))PortfolioList(p,group);
            }
            Filter(0,L.F("A103")+"  "+book.Active.Length);
            Filter(1,L.F("LoanOffers")+"  "+book.Offers.Length);
            Filter(2,L.F("F011")+"  "+book.Archive.Length);
            Filter(3,L.F("LoanDue",book.Debts.Length));
            var ids=book.Rows(bookGroup);
            PaintedStrip107(1,new Rect(20,215,864,68),334);
            Text(44,217,402,32,L.F("LoanGraph")+"    "+Units(book.Lent),Quiet,14,true);
            Text(44,249,402,32,L.F("LoanToPay")+"    "+Units(book.Owed),Quiet,14,true);
            Help(new Rect(42,217,404,64),Guide128.Portefeuille());
            Rule(283);
            if(ids.Length==0){
                string empty=bookGroup==0 && book.Portrait>=0?L.F("NoLoan109",NameOf(book.Portrait)):L.F("LoanEmpty109");
                Text(42,295,811,73,empty,Quiet,16);return;
            }
            creditFirst=ScrollRows(creditFirst,ids.Length,5,new Rect(35,284,834,230));
            for(int j=0;j<5 && j+creditFirst<ids.Length;j++){
                var a=p.Loans[ids[creditFirst+j]];
                int y=286+j*45;bool owe=a.Debtor==p.Who;
                int peer=owe?a.Creditor:a.Debtor;
                var cell=new Rect(40,y,812,43);
                if(Tap(cell,"credit#"+a.Id)){SelectCredit(p,a);return;}
                if(Event.current.type!=EventType.Repaint)continue;
                if(a.Id==creditHighlight)Tile(cell,new Color32(174,142,88,58),4);
                if(cell.Contains(Event.current.mousePosition))Tile(cell,new Color32(109,138,169,74),4);
                if(j>0)Rule(y-1,45,802);
                HistoryName103(p,new Rect(45,y,207,43),peer,White);
                bool archived=LoanBook109.Group(a)==2;
                string direction=a.Program>0?L.T("Fonds"):a.Issue>0?L.F("Tranche109"):
                    a.Status==Phase.Waiting?L.F(a.Initiator==a.Creditor?"F056":"F057"):archived?"":L.F(owe?"VOwe":"VGet");
                string state=archived?LoanBook109.Result(a,p.Who):a.Status==Phase.Waiting?(a.Previous>0?L.T("Contre-offre"):L.T("En attente")):
                    a.WantsGrace?L.F("GraceSummary",a.Id):a.Status==Phase.Missed?p.RecoveryLine103(a):L.Expanded(Terms.Payment(p,a));
                int gap=a.Outstanding?p.LoanRoom104(a):0;
                if(gap>0)state=L.F("H070");
                if(direction.Length>0)SingleLine(new Rect(268,y,143,43),direction,plain??regular,Quiet,13);
                int start=direction.Length>0?413:268;
                if(archived && a.Status==Phase.Refused)state+="  ·  "+L.F("B001")+" "+Units(a.Amount);
                SingleLine(new Rect(start,y,(archived?814:673)-start,43),state,regular,gap>0 || a.Loss>0 || a.Status==Phase.Missed?Rust:White,13);
                if(!archived){
                    string amount=Units(a.Outstanding?a.Balance:a.Amount);
                    Legend(new Rect(679,y,108,43),amount,plain??regular,owe?Gold:White,15,.3f,TextAnchor.MiddleRight,12);
                    Icon(2,new Rect(796,y+12.5f,18,18),Gold);
                }
                Legend(new Rect(824,y,28,43),"›",plain??regular,White,21,0);
                if(String.IsNullOrEmpty(emblemTip))Help(cell,L.F("H049",a.Id)+"\n"+L.F("LoanTerms",a.Amount,a.Percent,a.Length,a.Projected())+
                    "\n"+(gap>0?p.RoomHint104(gap):state)+(a.Status==Phase.Missed?(gap>0?"\n"+p.RecoveryLine103(a):"")+"\n"+L.F("RecoveryTip103"):"")+"\n"+L.F("LoanDetails",a.Balance,a.InterestDue,a.Arrears,a.PrincipalPaid+a.InterestPaid)+Guide128.Retard(a));
            }
        }
        void LoanMetric(int x,string label,string n,string tip,bool accent){
            Caps(new Rect(x,257,219,24),label,Quiet,10.6f,TextAnchor.MiddleLeft,.72f);
            float at=Math.Min(x+224,x+9+RunWidth(medium??plain??regular,Layout.Caption(label),10.6f,.72f));
            Cue(at,260,tip);
            Legend(new Rect(x,278,219,30),n,plain??regular,accent?Gold:White,18,.3f,TextAnchor.MiddleLeft,14);
            if(n!="—")Icon(2,new Rect(x+8+RunWidth(plain??regular,n,18,.3f),285,17,17),Gold);
            Help(new Rect(x,279,239,30),tip);
        }
        string PointHint(Loan a,CreditPoint t,bool owe){
            string turn=L.F("Turn",t.Turn);
            if(t.Turn==a.Start)return turn+"    ·    "+L.F("B001")+"    "+Signed(t.Flow(a,owe));
            string status=t.Historical?L.F(owe?"LoanDebit":"LoanBooked",t.Turn):L.F("LoanPlanned",t.Turn);
            return status+"    "+Signed(t.Flow(a,owe))+"\n"+L.F("B001")+"    "+Units(t.Principal)+"    ·    "+
                L.F("VInterest")+"    "+Units(t.Interest)+"\n"+L.F("VBalance")+"    "+Units(t.Balance);
        }
        bool CurveSwitch(int x,int symbol,bool selected,string tip){
            var box=new Rect(x,318,38,27);
            bool hover=box.Contains(Event.current.mousePosition);
            if(selected || hover)Tile(box,new Color32(114,143,164,99),3);
            Icon(symbol,new Rect(x+9,321,21,21),selected || hover?Gold:White);Help(box,tip);
            return Tap(box,"curve#"+symbol);
        }
        CreditTrace lastTrace;
        Texture2D graphSurface;
        void RetireTrace(){
            if(graphSurface!=null)Destroy(graphSurface);
            graphSurface=null;lastTrace=null;
        }
        void DrawTrace(CreditPoint[] points,int start,int count,float left,float bottom){
            if(graphSurface==null || !lastTrace.Matches(points,start,count)){
                RetireTrace();
                var trace=new CreditTrace(points,start,count);
                graphSurface=new Texture2D(CreditTrace.Width,CreditTrace.Height,TextureFormat.RGBA32,false);
                graphSurface.wrapMode=TextureWrapMode.Clamp;graphSurface.filterMode=FilterMode.Bilinear;
                graphSurface.LoadRawTextureData(trace.Pixels());graphSurface.Apply(false,true);
                lastTrace=trace;
            }
            Tile(new Rect(left,bottom+CreditTrace.Margin-CreditTrace.Height,CreditTrace.Width,CreditTrace.Height),Color.white,0,graphSurface);
        }
        void LoanPlot(Panel p,Loan a,CreditCurve curve,bool owe){
            var nodes=curve.Points;
            int n=nodes.Length;
            bool list=statementOnly;
            if(curveFirst<0)curveFirst=list?Math.Max(0,curve.Current-1):Math.Max(0,curve.Current-2);
            int visible=list?4:8;
            curveFirst=ScrollRows(curveFirst,n,visible,new Rect(39,346,833,119));
            int count=Math.Min(n-curveFirst,visible);
            if(Event.current.type!=EventType.Repaint)return;
            if(list){
                void Column(int left,int width,string label){
                    Legend(new Rect(left,346,width,22),label,plain??regular,Quiet,12,.39f,TextAnchor.MiddleRight,10.6f);
                }
                SingleLine(new Rect(49,346,208,22),L.F("Turn","").Trim(),plain??regular,Quiet,12);
                Column(263,115,L.F("B001"));Column(385,120,L.F("VInterest"));
                Column(516,122,L.F("B003"));Column(647,200,L.F("VBalance"));
                Rule(368,44,804);
                for(int k=0;k<count;k++){
                    var t=nodes[curveFirst+k];int y=369+24*k;
                    bool firstPayment=t.Turn==a.Start;
                    string label=firstPayment?L.F("Turn",t.Turn):
                        t.Historical?L.F(owe?"LoanDebit":"LoanBooked",t.Turn):L.F("LoanPlanned",t.Turn);
                    var box=new Rect(42,y,812,24);
                    bool hot=box.Contains(Event.current.mousePosition);
                    if(hot || t.Turn==p.Turn)Tile(box,new Color32(109,138,169,74),2);
                    if(k>0)Rule(y-1,44,804);
                    SingleLine(new Rect(49,y,209,24),label,plain??regular,t.Historical?Gold:White,12.7f);
                    Text(263,y,115,24,firstPayment?"—":Units(t.Principal),White,13,false,TextAnchor.MiddleRight);
                    Text(385,y,120,24,firstPayment?"—":Units(t.Interest),Quiet,13,false,TextAnchor.MiddleRight);
                    Text(516,y,122,24,Signed(t.Flow(a,owe)),t.Historical?Gold:White,13,true,TextAnchor.MiddleRight);
                    Text(647,y,200,24,Units(t.Balance),White,13,false,TextAnchor.MiddleRight);
                    Help(box,PointHint(a,t,owe));
                }
                return;
            }
            if(count<2)return;
            const float bottom=434,first=95;
            Rule(bottom,first,CreditTrace.Width);
            DrawTrace(nodes,curveFirst,count,first,bottom);
            for(int k=0;k<count;k++){
                int rank=curveFirst+k;var t=nodes[rank];
                float x=first+lastTrace.X(k),y=bottom-lastTrace.Rise(k),w=Math.Min(99,lastTrace.X(1));
                var hover=new Rect(x-w/2,348,w,114);
                bool hit=hover.Contains(Event.current.mousePosition),current=t.Turn==p.Turn;
                Color ink=hit || current?Gold:White;
                if(hit)Tile(new Rect(x-.6f,353,1.2f,82),new Color32(239,210,155,100),0);
                if(current || hit)Tile(new Rect(x-7,y-7,14,14),new Color32(244,207,134,85),7);
                Tile(new Rect(x-3.8f,y-3.8f,7.6f,7.6f),ink,4);
                if(!t.Historical)Tile(new Rect(x-2.5f,y-2.5f,5,5),new Color32(38,63,92,255),3);
                Legend(new Rect(x-w/2,y-25,w,19),Units(t.Balance),plain??regular,ink,13,.4f,TextAnchor.MiddleCenter,11);
                Legend(new Rect(x-w/2,440,w,23),k==0?L.F("Turn",t.Turn):t.Turn.ToString(),current?plain??regular:regular,ink,12.5f,.28f);
                Help(hover,PointHint(a,t,owe));
            }
        }
        void LoanCard(Panel p,Loan a,bool owe,int other){
            var curve=a.Curve;
            if(a.Id!=curveLoan){curveFirst=-1;statementOnly=false;curveLoan=a.Id;}
            string title=(a.Issue>0?L.F("Tranche109")+" · ":"")+L.F(owe?"LoanFrom":"LoanTo",NameOf(other));
            string terms=L.F("LoanTermsBrief",Units(a.Amount),a.Percent,a.Length);
            bool painted=SceneBanner(ContractPicture105.Credit(a,p.Institution),other,title,terms,a.Program>0?Guide128.FicheFonds(a):Guide128.FichePret(a));
            int sign=owe?-1:1;
            LoanMetric(44,L.F("VBalance"),Units(a.Balance),CreditValueTip(p,a,L.F("LoanCost")),false);
            LoanMetric(322,curve.Current==0?L.F("VAtOnce"):L.F(owe?"LoanDebit":"LoanBooked",curve.PaidAt),
                Signed(curve.Points[curve.Current].Flow(a,owe)),PointHint(a,curve.Points[curve.Current],owe),true);
            LoanMetric(598,L.F("LoanPlanned",a.Next),Signed(sign*curve.Upcoming),PointHint(a,curve.Points[curve.Current+1],owe),false);
            Rule(312);
            string key=L.F(owe?"LoanToPay":"LoanGraph");
            int width=painted?271:455;
            SingleLine(new Rect(44,315,width,31),key,roman??medium??regular,White,16);
            Cue(Math.Min(49+width,55+RunWidth(roman??medium??regular,key,16,.32f)),322,L.F("LoanLegend"));
            if(painted){
                var line=new Rect(351,315,378,31);
                Legend(line,terms,plain??regular,White,13,.32f,TextAnchor.MiddleRight,11.5f);
                string hint=terms+"\n"+L.F("LoanInterest");
                Help(line,hint);Cue(736,322,a.Program>0?Guide128.FicheFonds(a):Guide128.FichePret(a));
            }
            if(CurveSwitch(769,15,!statementOnly,L.F("LoanLegend"))){statementOnly=false;curveFirst=-1;}
            if(CurveSwitch(817,16,statementOnly,TabHelp96.Card(L.F("B003"),"NavSchedule96"))){statementOnly=true;curveFirst=-1;}
            LoanPlot(p,a,curve,owe);Rule(466);
            int gap=p.LoanRoom104(a);
            if(gap>0){
                string warning=p.RoomHint104(gap);
                Text(44,466,360,46,warning,Rust,13);
                Help(new Rect(44,466,360,46),warning);
            }else SingleLine(new Rect(44,470,349,38),L.F("LoanLast",curve.Points.Last().Turn),plain??regular,Quiet,13.2f);
            if(Command(417,472,201,34,L.F("LoanDetailsKey"))){details=true;detailId=a.Id;}
            var book=p.LoanBook109(viaDiplomacy?visit.Target:-1);
            if(Command(631,472,222,34,L.F("LoanDue",book.Debts.Length)))PortfolioList(p,3);
        }
    }
}
