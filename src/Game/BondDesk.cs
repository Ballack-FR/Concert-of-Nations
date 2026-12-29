using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        int bookId=-1,bookFirst;
        bool bookArchive;
        MarketDraft bondForm;
        void ResetMarket(){
            bondForm=null;bookId=-1;bookFirst=0;bookArchive=false;
        }
        void SelectBook(Panel p,BondView b){
            if(viaDiplomacy && (b==null || b.Issuer!=visit.Target || b.Issuer==p.Who))return;
            ChangeSheet();GUI.FocusControl(null);creditMode=2;page=0;message="";
            bookId=b?.Id??0;bondForm=null;
            if(b==null){bookArchive=false;bookFirst=0;}
        }
        static string AuctionLabel(BondView b){
            return L.F(b.Live?"BMOpen":b.Status==AuctionState.Placed?"BMPlaced":
                b.Status==AuctionState.Cancelled?"BMCancel":b.Status==AuctionState.Interrupted?"I071":"IssueFail109");
        }
        static string BorrowingFor(BondView b){
            return L.F(b.Use==Purpose.Investment?"BMWorks":b.Use==Purpose.Defence?"A004":
                b.Use==Purpose.Operations?"BMOperating":"A029");
        }
        void MarketHint(int x,int y,string caption){
            var box=new Rect(x,y,20,20);
            Help(box,caption,true);
        }
        void MarketFact(int x,int y,int width,string label,string value,bool shine=false){
            Caps(new Rect(x,y,width,21),label,Quiet,10,TextAnchor.MiddleCenter,.72f);
            Legend(new Rect(x,y+21,width,31),value,plain??regular,shine?Gold:White,17,.32f,TextAnchor.MiddleCenter,12);
        }
        // Invitations to invest and results are optional. Keep the red
        // notification and the inbox count reserved for actual decisions.
        void MarketDot(float x,float y){
            if(Event.current.type!=EventType.Repaint)return;
            var dot=new Rect(x-5,y-5,10,10);
            Tile(dot,Raised,5);
            Tile(new Rect(x-3.5f,y-3.5f,7,7),Gold,3.5f);
            var area=new Rect(x-11,y-11,22,22);
            if(area.Contains(Event.current.mousePosition))NameTip(area,L.F("BMSovereign"));
        }
        void MarketList(Panel p,BondView[] rows){
            MarketHint(288,184,L.F("LoanSplit"));
            Fill(43,211,266,1,Raised);
            if(rows.Length==0){
                Text(48,236,241,50,L.F(bookArchive?"IssueNone109":"BMEmpty"),Quiet,14);
                return;
            }
            bookFirst=ScrollRows(bookFirst,rows.Length,5,new Rect(34,214,293,289));
            for(int i=0;i<5 && i+bookFirst<rows.Length;i++){
                var b=rows[bookFirst+i];
                int y=217+i*57;
                var row=new Rect(36,y,274,54);
                if(Tap(row,"bond#"+b.Id+"#"+b.Issuer)){
                    SelectBook(p,b);return;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                if(b.Id==bookId){
                    Tile(new Rect(77,y,233,54),new Color32(104,126,150,144),3);
                    Fill(36,y+3,3,47,Brass);
                }
                if(i>0)Tile(new Rect(44,y-2,262,1),Color.white,0,thread);
                RegisterName(new Rect(46,y+1,254,30),b.Issuer,b.Id==bookId?Gold:White);
                string amount=Units(b.Raised>0?b.Raised:b.Target);
                SingleLine(new Rect(81,y+30,78,21),amount,plain??regular,White,12.7f);
                string state=b.Live?L.F("Turn",b.Close):AuctionLabel(b);
                Legend(new Rect(159,y+29,140,21),state,regular,b.Live?Gold:Quiet,12.5f,.28f,TextAnchor.MiddleRight,10.5f);
            }
        }
        void MarketHeading(Panel p,BondView b){
            // The crest is drawn on the native layer behind IMGUI. Leave
            // that part of the title strip free of paint, as in the registers.
            PaintedStrip107(5,new Rect(350,176,505,72),340);
            Fill(348,176,2,72,Brass);
            if(b==null){
                Text(361,186,291,32,L.F("IssueMine109"),White,19,true);
                Text(361,218,285,23,L.F("Rating",p.Rating),Gold,14,true);
            }else{
                RegisterName(new Rect(360,186,294,33),b.Issuer,White);
                SingleLine(new Rect(398,219,260,24),BorrowingFor(b),plain??regular,Gold,13);
            }
        }
        static string MarketReasons(Panel p,IssueBlock blocks){
            var reasons=new System.Collections.Generic.List<string>();
            void add(IssueBlock bit,string key){if((blocks & bit)!=0)reasons.Add(L.F(key));}
            if((blocks & IssueBlock.Pledge)!=0)reasons.Add(L.F("IssueHeld109",Units(p.Pledged),p.LastBidClose));
            add(IssueBlock.Closed,p.Exchange?"BMNeed":p.MarketCondition);
            add(IssueBlock.Live,"IssueCurrent109");
            add(IssueBlock.ThisTurn,"IssueSoon109");
            add(IssueBlock.Pending,"IssueWait109");
            add(IssueBlock.Rating,"IssueScore109");
            add(IssueBlock.Unstable,"IssueStability109");
            add(IssueBlock.Deficit,"IssueDeficit109");
            add(IssueBlock.Debt,"IssueDebt109");
            add(IssueBlock.Reserve,"IssueFree109");
            add(IssueBlock.Partner,"IssuePeer109");
            add(IssueBlock.Capacity,"IssueSize109");
            add(IssueBlock.Lenders,"IssueTwo109");
            return String.Join("   ·   ",reasons);
        }
        void MarketTerms(Panel p){
            if(bondForm==null || bondForm.Id!=0 || !bondForm.Current(p)){bondForm=new MarketDraft(p);confirmKey="";}
            MarketHeading(p,null);
            int end=p.Tier==1?5:p.Tier==2?10:20;
            if(!p.Exchange || !p.CanPublish || p.Issuance(end,0)<Bond.StartSize){
                Text(358,261,468,40,L.F("BMNeed"),Gold,16,true);
                Text(358,302,490,112,MarketReasons(p,p.IssueBlocks),Quiet,15);
                Text(358,419,446,39,L.F("LoanService",Units(p.Service)),Quiet,14);
                MarketHint(830,427,L.F("LoanSplit"));
                MarketHint(830,271,L.F(p.Exchange?"BMLots":Rules109.Enabled(Modules109.Credit)?"BondLocal":"NavMarket96"));
                return;
            }
            Text(349,254,143,25,L.F("B001"),Gold,14,true);
            Text(515,254,139,25,L.F("BMMin"),Gold,14,true);
            MarketHint(654,256,L.F("BMLots"));
            Legend(new Rect(691,254,164,25),L.F("BMCap")+" %",plain??regular,Gold,14,.2f,TextAnchor.MiddleLeft,11);
            string size=FieldText(349,281,149,bondForm.Amount,6);
            if(size!=bondForm.Amount){
                if(bondForm.Minimum==MarketDraft.MinimumFor(bondForm.Amount))bondForm.Minimum=MarketDraft.MinimumFor(size);
                bondForm.Amount=size;confirmKey="";
            }
            bondForm.Minimum=FieldText(515,281,159,bondForm.Minimum,6);
            bondForm.Rate=FieldText(691,281,164,bondForm.Rate,2);
            Text(349,321,135,34,L.F("B003"),Quiet,14,true);
            for(int j=0;j<3;j++){
                int term=5<<j;
                if(Button(485+j*61,322,54,32,Units(term),bondForm.Term==term,term<=end)){
                    bondForm.Term=term;confirmKey="";GUI.FocusControl(null);
                }
                if(bondForm.Term==term && Event.current.type==EventType.Repaint)
                    Fill(490+j*61,354,44,2,Gold);
            }
            int cap=p.Issuance(bondForm.Term,MarketDraft.Number(bondForm.Rate));
            Text(670,321,185,34,L.F("H095",Units(cap)),Gold,14,true,TextAnchor.MiddleRight);
            var order=bondForm.Read(p);
            if(order!=null){
                var loan=new Loan{Amount=order.Amount,Length=order.Periods,Percent=order.Rate};
                MarketFact(347,370,161,L.F("BMPeak"),Units(CreditReading.Peak(loan.Amount,loan.Length,loan.Percent)));
                MarketFact(515,370,157,L.F("VInterest"),Units(loan.Projected()-loan.Amount));
                MarketFact(683,370,173,L.F("VPayTotal"),Units(loan.Projected()),true);
                Help(new Rect(348,365,507,57),L.F("BMMaxCost"));
            }else Text(352,365,485,53,cap<Bond.StartSize && MarketDraft.Number(bondForm.Rate)>=0 &&
                MarketDraft.Number(bondForm.Rate)<=12?L.F("IssueSize109"):bondForm.Correction(p),Rust,14);
            Text(351,433,267,32,L.F("BMCloses",p.Turn+2),Quiet,14);
            Text(351,464,268,28,L.F("BMLots"),Quiet,12);
            MarketHint(610,441,L.F("BMRateHelp"));
            if(Command(647,438,208,38,L.F("BMPublish"),order!=null) && QueueDecision(p,order)){
                bondForm=null;bookId=0;bookFirst=0;GUI.FocusControl(null);
            }
        }
        void MarketOffer(Panel p,BondView b){
            if(bondForm==null || bondForm.Id!=b.Id || !bondForm.Current(p)){bondForm=new MarketDraft(p,b);confirmKey="";}
            if(b.Limit<Bond.Unit){
                Text(352,341,491,80,MarketReasons(p,b.Blocks),Quiet,14);
                Text(352,426,483,40,L.F("H095",0),Rust,15,true);
                return;
            }
            Text(350,334,161,29,L.F("B001"),Gold,14,true);
            Legend(new Rect(529,334,206,29),L.F("BMFloor")+" %",plain??regular,Gold,14,.2f,TextAnchor.MiddleLeft,11);
            MarketHint(834,338,L.F("BMRateHelp")+" "+L.F("IssueCost109",Units(b.Minimum)));
            bondForm.Amount=FieldText(350,364,160,bondForm.Amount,6);
            bondForm.Rate=FieldText(529,364,164,bondForm.Rate,2);
            MarketFact(702,349,151,L.F("BMShare"),Units(b.Limit));
            var order=bondForm.Read(p);
            Text(350,410,487,28,L.F("BMCloses",b.Close),Gold,14,true);
            Text(350,440,280,56,order==null?bondForm.Correction(p):L.F("BMReserve"),order==null?Rust:Quiet,13);
            if(Command(647,447,208,38,L.F("BMBid"),order!=null) && QueueDecision(p,order)){
                bondForm=null;GUI.FocusControl(null);
            }
        }
        void OpenTranche(Panel p,Loan loan){
            int peer=loan.Debtor==p.Who?loan.Creditor:loan.Debtor;
            if(viaDiplomacy && peer!=visit.Target)return;
            int first=bookFirst;
            if(SelectCredit(p,loan)){
                origineEmission127=loan.Issue;
                rangEmission127=first;
            }
        }
        void MarketResult(Panel p,BondView b,bool own){
            var held=p.Holding(b.Id);
            if(held.Parts.Length==0){
                Text(351,349,492,34,AuctionLabel(b),Gold,16,true);
                Text(351,394,492,61,L.F(b.Released?"BMReleased":"BMRateHelp"),Quiet,14);
                return;
            }
            string issue=held.Delinquent?L.F("H070"):held.Paused?L.F("H042"):
                held.Loss>0?L.F("H066",held.Loss):held.Refinanced?L.F("H050"):held.Balance==0?L.F("H072"):"";
            int capital=own?b.Raised:b.Award;
            if(held.Next>=0)MarketFact(348,342,175,L.F("BMNext",held.Next),Units(held.Due),true);
            else MarketFact(348,342,175,L.F("B003"),issue,true);
            MarketFact(527,342,152,L.F("VPaid"),Units(held.Paid));
            MarketFact(686,342,168,L.F("VBalance"),Units(held.Balance));
            if(held.Next>=0 && issue.Length>0)MarketHint(594,461,issue);
            var stats=new Rect(349,340,505,55);
            if(stats.Contains(Event.current.mousePosition)){
                string summary=L.F("VExpected")+"    ·    "+L.F("VInterest")+"  "+Units(held.Interest)+"    ·    "+
                    L.F(own?"VPayTotal":"VGainTotal")+"  "+Units(capital+held.Interest);
                NameTip(stats,summary);
            }
            Fill(349,400,505,1,Raised);
            if(own){
                Caps(new Rect(351,405,108,33),L.F("BMLenders"),Quiet,10,TextAnchor.MiddleLeft,.5f);
                int step=Math.Min(39,390/held.Parts.Length),d=Math.Min(step-1,31);
                for(int j=0;j<held.Parts.Length;j++){
                    var l=held.Parts[j];
                    if(!LiveContact(p,l.Creditor))continue;
                    var icon=new Rect(462+j*step,421-d/2,d,d);
                    if(Tap(icon,"bond-part#"+b.Id+"#"+l.Id)){OpenTranche(p,l);return;}
                    if(Event.current.type!=EventType.Repaint)continue;
                    if(!Medal(l.Creditor,icon))
                        Legend(icon,Units(l.Amount),regular,White,12,.2f,TextAnchor.MiddleCenter,9);
                    if(!icon.Contains(Event.current.mousePosition))continue;
                    string hint=NameOf(l.Creditor)+"   ·   "+L.F("B001")+"  "+Units(l.Amount);
                    if(l.Outstanding)hint+="   ·   "+L.Expanded(Terms.Payment(p,l));
                    else hint+="   ·   "+L.Report(l.Reason);
                    NameTip(icon,hint);
                }
            }else{
                Text(351,404,492,34,L.F("VQuota")+"   "+Units(b.Award)+"      ·      "+
                    L.F("VInterest")+"   "+Units(held.Interest),White,14);
            }
            var first=held.Parts.FirstOrDefault(l=>l.Outstanding && LiveContact(p,own?l.Creditor:l.Debtor))??
                held.Parts.FirstOrDefault(l=>LiveContact(p,own?l.Creditor:l.Debtor));
            if(Button(349,452,191,36,L.F("A013"),false,first!=null))OpenTranche(p,first);
            if(Button(665,452,190,36,L.F("A009")))Choose(p,2);
        }
        void MarketDetails(Panel p,BondView b){
            bool own=b.Issuer==p.Who;
            if(!own && !Bilateral(p,b.Issuer))return;
            MarketHeading(p,b);
            bool placed=b.Status==AuctionState.Placed;
            int volume=placed?b.Raised:b.Target;
            int rate=placed?b.Rate:b.Ceiling;
            MarketFact(348,255,162,L.F(placed?"BMVol":"B001"),Units(volume),true);
            MarketFact(514,255,169,L.F(placed?"BMRate":"BMCap"),Units(rate)+" %");
            MarketFact(691,255,163,L.F("B003"),Units(b.Term));
            string line=placed?AuctionLabel(b)+"    ·    "+L.F("Turn",b.Close):L.F("BMMin")+"   "+Units(b.Minimum);
            Text(351,306,276,24,line,placed?Gold:Quiet,13);
            Text(626,306,193,24,L.F("BMGrade")+"   "+(b.Grade==1?"I":b.Grade==2?"II":"III"),Quiet,13,true,TextAnchor.MiddleRight);
            MarketHint(833,307,L.F("BMRisks"));
            Fill(349,332,505,1,Raised);
            if(placed){MarketResult(p,b,own);return;}
            if(b.Live && !own && b.Offered==0)return;
            if(b.Live && !own){
                Text(350,341,500,40,L.F("IssueBid109",Units(b.Offered),b.Ask),Gold,16,true);
                Text(350,383,500,49,L.F("IssueUntil109",b.Close-1,b.Close),White,15);
            }else{
                Text(350,341,269,36,AuctionLabel(b),Gold,16,true);
                Text(620,341,235,36,b.Live?L.F("BMCloses",b.Close):L.F("Turn",b.Close),Quiet,14,false,TextAnchor.MiddleRight);
            }
            if(b.Live){
                if(own){
                    var loan=new Loan{Amount=b.Target,Length=b.Term,Percent=b.Ceiling};
                    MarketFact(348,378,162,L.F("BMPeak"),Units(CreditReading.Peak(b.Target,b.Term,b.Ceiling)));
                    MarketFact(515,378,156,L.F("VInterest"),Units(loan.Projected()-b.Target));
                    MarketFact(684,378,171,L.F("VPayTotal"),Units(loan.Projected()),true);
                }
                Text(555,438,257,55,L.F(own?"BMMaxCost":"BMReserve"),Quiet,13);
                MarketHint(833,454,own?L.F("BMRateHelp"):L.F("IssueCost109",Units(b.Minimum)));
                if(Button(349,447,181,37,L.F("A056"),false,b.Close>p.Turn))
                    SubmitOrder(p,new Order{Action=own?Act.CancelBond:Act.PullBid,Id=b.Id,Other=b.Issuer});
                return;
            }
            Text(350,389,495,61,BondOutcome116.Describe(b,Units(b.Minimum)),Quiet,14);
        }
        void MarketDesk(Panel p){
            int portrait=viaDiplomacy?visit.Target:-1;
            if(viaDiplomacy && portrait<0)return;
            var titles=p.MarketTitles(portrait);
            int next=bookId<0 || bookId==0 && !bookArchive && !viaDiplomacy?
                p.MarketSelection(bookId,portrait):bookId;
            var chosen=titles.FirstOrDefault(b=>b.Id==next);
            if(chosen!=null)bookArchive=!chosen.Live;
            bool open=Button(40,179,116,29,L.F("IssueLive109"),!bookArchive);
            bool archive=Button(161,179,118,29,L.F("IssuePast109"),bookArchive);
            if(open && bookArchive || archive && !bookArchive){
                bookArchive=archive;bookFirst=0;bookId=-1;chosen=null;bondForm=null;
                GUI.FocusControl(null);confirmKey="";
            }
            var rows=titles.Where(b=>b.Live!=bookArchive).ToArray();
            if(chosen==null && (bookArchive || viaDiplomacy || bookId!=0))chosen=rows.FirstOrDefault();
            if(chosen!=null && chosen.Id!=bookId)bookFirst=Rows.Reveal(0,Array.IndexOf(rows,chosen),5);
            bookId=chosen?.Id??0;
            int displayed=bookId;
            MarketList(p,rows);
            if(displayed!=bookId)return;
            Fill(334,183,1,320,Raised);
            if(chosen!=null)MarketDetails(p,chosen);
            
            else{
                PaintedStrip107(5,new Rect(350,176,505,72),340);
                Text(361,179,324,66,L.F("BMSovereign"),White,19,true);
                Text(355,270,480,66,L.F(
                    bookArchive?"IssueNone109":"BMEmpty"),Quiet,16);
            }
        }
    }
}
