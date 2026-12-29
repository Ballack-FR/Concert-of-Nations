using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        const int CountryRows=10;
        int Peer109=>viaDiplomacy?visit.Target:-1;
        int stance=-1,countryFirst;
        static string Leader(int id,Government g){
            if(g.Interim)return L.T("Gouvernement provisoire");
            string[] first={"Ari","Sor","Nal","Tal","Osh","Mal","Elo","Dom","Saf","Idr","Ves","Al","Zen","Lor","Min","Kei"};
            string[] last={"an","iel","ir","ia","im","a","en","aya","o","anë","on","ei","ar","ène","am","i"};
            return first[(id*5+g.Term*3)%first.Length]+last[(id*7+g.Term/4+g.Term*3)%last.Length];
        }
        void Choose(Panel p,int id,bool inGui=true,bool institution=false){
            if(institution?!Agenda16.Enabled(id):!EnabledTab(id))return;
            ChangeSheet();
            if(tab==11 && tab!=id)ClearPreview();
            if(tab==2 || id==2)ResetReceipts();
            tab=id==Air31.Bureau?10:id;page=0;stance=-1;confirmKey="";details=false;
            mailView.Show(false);audienceHost115=-1;archives34=false;
            int at=Array.FindIndex(p.Links,l=>l.Empire==selected);
            countryFirst=Rows.Reveal(0,at+(id==4?1:0),CountryRows);
            if(id==6){
                ResetMarket();
                creditMode=1;
            }
            if(id==7)fundMode=p.CanVote || p.Dockets.Any(d=>d.Stage==Decision.Revision)?2:0;
            if(id==8){
                if(Defence109.Pending(p,Peer109))pactMode=0;
                else if(viaDiplomacy)FocusDefence(p,visit.Target);
                else{
                    pactMode=SupportFor(p).ActiveCall>=0?2:1;
                    frontList=true;
                }
            }
            if(id==9){
                ruleMode=Trade109.DefaultPage(p,Peer109);
                if(ruleMode==1)page=Trade109.FirstIndex(p,Peer109);
            }
            if(id==Air31.Bureau){mineMode=2;mineFirst=0;mineChoice=null;} if(id==10){
                var book=new DepositList(p,viaDiplomacy?visit.Target:-1);
                mineMode=Air31.Travail(p,Peer109,false).Length>0?3:book.Sites.Length==0 && book.Leases.Length>0?1:0;
                mineFirst=0;mineChoice=null;
            }
            if(at>=0 && id==1)page=Math.Max(0,Array.FindIndex(p.Aids,a=>a.From==selected || a.To==selected));
            if(at>=0 && id==6)page=CreditSeat(p);
            if(at>=0 && id==9 && ruleMode==0)page=at;
            if(inGui)GUI.FocusControl(null);message="";
        }
        void OpenDomestic(Panel p,int id){
            if(id==4 && Lobbies.Actionable(p,4)){
                selected=p.Who;Choose(p,4);return;
            }
            if(id==10)Choose(p,10);
        }
        void OpenWork(Panel p,DispatchItem item){
            if(item==null || viaDiplomacy && item.Other!=visit.Target)return;
            var origin=new Return117(false,tab==10 && (mineMode==3 || mineMode==Air31.Taches),mineFirst,mineMode==3?Mines34.Paire(Peer109,audienceHost115):Peer109);
            if(item.Mode!=TradeWork.Build){
                if(OpenQuestion(p,item))return117=origin;
                return;
            }
            int k=item.Index;
            if(k<0 || k>=p.Leases.Length || p.Leases[k].Id!=item.Id || !TradeWork.Construction(p,p.Leases[k]))return;
            int host=p.Leases[k].Host;
            if(item.Other!=host)return;
            selected=host;Choose(p,10);mineMode=1;page=k;
            return117=origin;
            mineChoice=new DepositChoice(p,1,k);
        }
        void Tabs(Panel p){
            int peer=Peer109;
            var questions=Lobbies.LocalQuestions(Dispatches.For(p,peer));
            bool Pending(int k)=>Lobbies.Actionable(p,k,questions,peer);
            bool warning=p.Links.Any(l=>(peer<0 || l.Empire==peer) && l.Warning.HasValue);
            bool market=Rules109.Enabled(Modules109.Bonds) && p.MarketNewsFor(peer);
            int group=mailView.Group(Air31.Page(tab,mineMode));
            int count=Lobbies.Groups.Count(g=>g.Any(EnabledTab)),slot=0;
            int step=730/count,start=(Width-count*step)/2;
            if(!NativeTabs)Fill(0,90,Width,1.2f,Brass);
            for(int i=0;i<Lobbies.Groups.Length;i++){
                if(!Lobbies.Groups[i].Any(EnabledTab))continue;
                int x=start+slot++*step;
                Rect b=new Rect(x,61,step+1,30);
                bool news=i==1 && market && !Lobbies.Groups[i].Any(k=>EnabledTab(k) && Pending(k));
                int target=news?6:Lobbies.First(i,Pending,EnabledTab);
                bool hit=Tap(b,Lobbies.Names[i],navigation:news?"market":"group/"+target);
                bool active=i==group,over=b.Contains(Event.current.mousePosition);
                if(!ShowTab(i,active,over,b,Lobbies.Names[i])){
                    float left=i==0?15:0,right=i==4?15:0;
                    Plate(b,active?new Color32(41,63,90,255):over?new Color32(88,111,137,231):new Color32(43,63,87,130),left,right,0,0);
                    Plate(b,Brass,left,right,0,0,null,1);
                    if(active){
                        Fill(x+1,89,step-1,2.4f,new Color32(41,63,90,255));
                        Fill(x+31,89.5f,step-62,1.5f,White);
                    }
                    Legend(b,L.T(Lobbies.Names[i]),roman??medium??regular,active || over?White:Gold,15.4f,.42f,TextAnchor.MiddleCenter,12.4f);
                }
                if(over)Help(b,TabHelp96.Group(i));
                if(!active && (i==0 && warning || Lobbies.Groups[i].Any(k=>EnabledTab(k) && Pending(k))))Alert(x+step-8,61,"!");
                else if(!active && i==1 && market)MarketDot(x+step-8,63);
                if(hit && !active){
                    LocalSection(p,target);
                    if(news)creditMode=2;
                }
            }
            if(mailView.Active){
                string destination=Air31.Titre(tab,mineMode);
                if(RetourLibelle40(36,104,811,destination,true))ShowMail115(p,false);
                
                return;
            }
            group=Lobbies.Group(Air31.Page(tab,mineMode));
            var ids=Lobbies.Groups[group];
            int total=ids.Count(k=>EnabledTab(k));
            int width=total==3?211:group==1?316:246;
            int pos=(Width-total*width)/2;
            if(group==2){DefenceTabs(p,Pending(Air31.Bureau));return;}
            foreach(int k in ids.Where(x=>EnabledTab(x))){
                Rect b=new Rect(pos+4,98,width-8,45);
                bool active=Air31.Page(tab,mineMode)==k && !(k==9 && ruleMode==3);
                if(Tap(b,Lobbies.Pages[k],navigation:Lobbies.Pages[k]) && !active)LocalSection(p,k);
                if(b.Contains(Event.current.mousePosition))Help(b,TabHelp96.Page(k));
                SubTabLight(b,Lobbies.Pages[k],active,8);
                int marker=k==4?0:k==6?5:k==0?2:k==9?4:k==10 || k==5 || k==Air31.Bureau?7:k==11?6:k<=3?5:1;
                Icon(marker,new Rect(pos+18,110,21,21),active?Gold:Silk);
                Caps(new Rect(pos+44,100,width-62,40),(k==Air31.Bureau?Civil39:L.T(Lobbies.Pages[k])),active?Gold:White,10.6f);
                if(!active && (Pending(k) || k==4 && warning))Alert(pos+width-14,108,"!",7);
                else if(!active && k==6 && market)MarketDot(pos+width-14,108);
                pos+=width;
            }
        }
        static bool EnabledTab(int index)=>VisiblePages109.Tab(index);
        bool EmpireChoice(int y,int id,bool active,bool pending,out bool audience139){
            // Le portrait et le nom ont deux destinations distinctes depuis la carte.
            bool separer=!viaDiplomacy && id!=drawing.Who;
            var seal=new Rect(33,y-1,32,32);
            audience139=separer && Tap(seal,"audience/"+id);
            var box=separer?new Rect(65,y,200,30):new Rect(33,y-1,232,32);
            bool hover=box.Contains(Event.current.mousePosition);
            string name=NameOf(id);
            string key=name+"#"+id;
            bool click=Tap(box,key) || audience139;
            var textBox=new Rect(68,y,197,30);
            if(active || hover){
                Plate(textBox,Color.white,3,2,2,3,active?copper:blue);
                float light=ControlLight(box,key);
                if(light>0)Tile(textBox,PressedHere(box,key)?new Color32(16,33,52,108):new Color32(171,201,223,(byte)(36*light)),3);
                Plate(textBox,active?Gold:White,3,2,2,3,null,.82f);
            }else{
                Fill(72,y+31,187,.65f,new Color32(220,227,235,49));
            }
            if(!MedalLeader132(id,seal))Icon(id==drawing.Who?0:1,new Rect(40,y+6,18,18),active?White:Gold);
            if(id!=drawing.Who && !viaDiplomacy && Event.current.type==EventType.Repaint && seal.Contains(Event.current.mousePosition)){
                NameTip(seal,L.F("VAudience")+"     ·     "+NameOf(id));
            }
            if(pending)Alert(61,y+4,"!",6.4f);
            SingleLine(new Rect(76,y,184,30),name,active?plain??regular:regular,White,13.4f);
            PlayerHover(textBox,id);
            return click;
        }
        Link Countries(Panel p,bool includeMe){
            if(viaDiplomacy){
                var peer=p.Links.FirstOrDefault(l=>l.Empire==visit.Target);
                if(visit.Waiting || peer==null)return null;
                selected=bilateral=peer.Empire;
                BindDraft(selected);
                Caps(new Rect(28,119,242,25),L.F("Countries",1),White,10.3f);
                EmpireChoice(154,selected,true,peer.Warning.HasValue || Lobbies.LocalQuestions(Dispatches.For(p,selected)).Length!=0,out _);
                return peer;
            }
            int extra=includeMe?1:0;
            int n=p.Links.Length+extra;
            countryFirst=ScrollRows(countryFirst,n,CountryRows,new Rect(27,149,252,357));
            if(!includeMe || selected!=p.Who){
                if(!p.Links.Any(l=>l.Empire==selected))selected=includeMe?p.Who:n>0?p.Links[0].Empire:-1;
            }
            Caps(new Rect(28,119,242,25),L.F("Countries",n),White,10.3f);
            var questions=Lobbies.LocalQuestions(Dispatches.For(p));
            for(int k=0;k<CountryRows;k++){
                int j=countryFirst+k;
                if(j>=n)break;
                int who=extra==1 && j==0?p.Who:p.Links[j-extra].Empire;
                int y=154+35*k;
                bool danger=who!=p.Who && p.Links[j-extra].Warning.HasValue;
                bool domestic=who==p.Who && Lobbies.Actionable(p,4,questions);
                if(EmpireChoice(y,who,selected==who,domestic || danger || questions.Any(q=>q.ForPartner(who)),out bool audience139)){
                    ChangeSheet();stance=-1;page=0;
                    if(audience139){
                        if(RequestVisit(p,who)){
                            if(visit.Waiting)return null;
                            selected=who;
                        }
                    }else selected=who;
                }
            }
            if(n==0){
                if(tab==5 || tab==11)BandeauRelation134(tab==5?8:21,-1,L.T(Lobbies.Pages[tab]));
                Text(312,178,510,60,L.T("Les négociations s’ouvrent après le premier contact."),Quiet);return null;}
            if(selected!=p.Who){
                if(viaDiplomacy && selected!=visit.Target)selected=visit.Target;
                bilateral=selected;
            }
            BindDraft(selected);
            return p.Links.FirstOrDefault(l=>l.Empire==selected);
        }
        // Même colonne que la fiche de droite. Le titre reste sur le fond uni.
        void BandeauRelation134(int picture,int id,string title,Link dialogue=null){
            if(Event.current.type!=EventType.Repaint)return;
            var zone=new Rect(288,114,596,54);
            Fond35(zone);
            // Cadrer la main sur la carte, les deux épistoliers ou la tribune.
            float span=picture==8?208:picture==21?255:420;
            SceneRight107(picture,new Rect(zone.xMax-span,zone.y,span,zone.height));
            Rule(zone.yMax-1,zone.x,zone.width);
            int x=id>=0 && MedalLeader132(id,new Rect(307,123,36,36))?352:307;
            int width=(dialogue==null?576:550)-x;
            var name=new Rect(x,dialogue==null?117:116,width,dialogue==null?48:27);
            if(id>=0)PlayerHover(name,id);
            SiteLine115(name,title,roman??medium??regular,White,19,14);
            if(dialogue!=null)
                SiteLine115(new Rect(x,143,width,22),Status(dialogue.Relation),plain??regular,
                    dialogue.Relation==7?Rust:Teal,14,12);
        }
        void Mandates(Panel p){
            var l=Countries(p,true);
            if(visit.Waiting || l==null && (viaDiplomacy || selected!=p.Who))return;
            var g=selected==p.Who?p.Home:l.Leadership;
            BandeauRelation134(9,selected,selected==p.Who?L.F("VCabinet"):NameOf(selected));
            Help(new Rect(827,70,21,21),Leader(selected,g)+"\n"+L.T("Les accords et les dettes engagent l’État. Une nouvelle direction peut les renégocier."),true);
            Text(307,170,553,25,L.F("Mandate",L.T(Government.Label(g.Rule)),g.Term,g.Since),Gold,15,true);
            Text(307,196,547,43,Lobbies.MandateContext(g),g.Crisis?Rust:Quiet);
            Text(307,249,543,28,L.F("CurrentPolicy",L.T(Government.Label(g.Policy))),White,15,true);
            Help(new Rect(307,169,542,26),Tip16.Card(Leader(selected,g),L.T("Les accords et les dettes engagent l’État. Une nouvelle direction peut les renégocier.")));
            Help(new Rect(307,247,542,32),Tip16.Card(L.T(Government.Label(g.Policy)),L.T(Government.Aim(g.Policy)),L.F("A012"),L.F("InfWeight93")));
            bool choosing=selected==p.Who && g.Pending && !g.Interim;
            if(choosing && (stance<0 || stance==(int)g.Policy))
                Text(307,281,546,45,L.F("E053"),Gold);
            else Text(307,281,546,45,L.T(Government.Aim(g.Policy)),Quiet);
            if(l!=null && l.Warning.HasValue){
                Fill(307,334,540,1,Raised);
                Icon(3,new Rect(307,351,26,26),Gold);
                Text(346,348,450,31,L.F("Dipl01"),Gold,16,true);
                Text(346,383,485,36,L.T(Tension.Reason(l.Warning.Value)),White,15);
                Help(new Rect(812,353,21,21),L.F("Dipl21"),true);
                Help(new Rect(307,347,495,36),Tip16.Card(L.F("Dipl01"),L.F("Dipl21")));
            }
            if(l!=null && l.Followed){
                int y=l.Warning.HasValue?437:347;
                Rule(y-10,307,538);
                Icon(19,new Rect(307,y+3,28,28),Gold);
                SingleLine(new Rect(347,y,493,34),L.F("IntelBorder"),plain??regular,White,14);
                Help(new Rect(307,y,536,34),L.F("IntelDetail",p.Turn));
            }
            if(choosing){
                Fill(307,334,540,1,Raised);
                if(stance<0)stance=(int)g.Policy;
                if(Button(307,353,43,33,"‹"))stance=(stance+12)%13;
                Text(355,353,440,33,L.T(Government.Label((Doctrine)stance))+"    "+(stance+1)+"/13",Gold,16,true,TextAnchor.MiddleCenter);
                if(Button(802,353,44,33,"›"))stance=(stance+1)%13;
                Text(307,390,540,49,L.T(Government.Aim((Doctrine)stance)),Quiet);
                if(Button(307,451,540,40,L.T("Confirmer pour ce mandat"),true))SubmitOrder(p,new Order{Action=Act.Orient,Amount=stance,Other=p.Who});
            }
        }
        static readonly int[] sphereIcons={2,5,3,18};
        void Spheres(Panel p){
            var l=Countries(p,false);if(l==null || Event.current.type!=EventType.Repaint)return;
            var mouse=Event.current.mousePosition;
            var focus=InfluenceFocus.At(mouse.x,mouse.y);
            var position=l.Relation==7?default(Stake94):new Stake94(p,l.Empire);
            bool estimate=focus.Part==InfluencePart.Estimate,weight=focus.Part==InfluencePart.Weight;
            bool mine=focus.Part==InfluencePart.Mine,partner=focus.Part==InfluencePart.Partner;
            if(focus.Part!=InfluencePart.None){
                var cell=ToRect(focus.Bounds);
                if(focus.Row>=0)Tile(new Rect(InfluenceFocus.Left,cell.y,InfluenceFocus.Right-InfluenceFocus.Left,cell.height),Raised,3);
                Tile(cell,new Color32(97,118,145,86),3);
                string tip=focus.Hint(l,NameOf(l.Empire));
                if(focus.Row==0 && position.HasPayments)tip+="\n"+position.FundingHint();
                if(focus.Row==1 && (position.Owed>0 || position.Held>0))
                    tip+="\n"+Tip16.Card(null,null,L.F("VBalance"),position.CreditLines());
                if(focus.Row==3 && (position.Paid>0 || position.Received>0))
                    tip+="\n"+position.MineHint();
                Help(cell,tip);
            }
            BandeauRelation134(8,l.Empire,NameOf(l.Empire));
            Text(307,170,440,24,Layout.Caption(L.F("InfEstimated16")),estimate?White:Teal,14,true);
            Text(752,170,80,24,InfluenceFocus.Percent(l.Influence),estimate?White:Teal,15,true,TextAnchor.MiddleRight);
            int height=estimate?8:6;
            Tile(new Rect(307,202-height/2,525,height),Raised,3);
            if(l.Influence>0)Tile(new Rect(307,202-height/2,525*l.Influence/100f,height),Teal,3);
            Text(307,210,194,44,L.F("InfAdjusted16"),weight?White:Quiet,14,weight);
            Text(507,210,240,44,L.F("F009")+"    "+L.T(Government.Label(l.Leadership.Policy)),weight?Gold:Quiet,14,false,TextAnchor.MiddleRight);
            Text(752,210,80,44,InfluenceFocus.Percent(l.Resistance),weight?White:Quiet,15,true,TextAnchor.MiddleRight);
            Caps(new Rect(307,258,154,26),L.T("Dépendance"),White,10.3f,TextAnchor.MiddleLeft);
            Caps(new Rect(461,258,181,26),L.T("La vôtre"),Gold,10.3f);
            Caps(new Rect(653,258,200,26),L.T("La sienne, estimée"),Teal,10.3f);
            for(int k=0;k<4;k++){
                int y=InfluenceFocus.First+2+InfluenceFocus.Step*k;
                bool row=k==focus.Row,compare=row && focus.Part==InfluencePart.Both;
                Icon(sphereIcons[k],new Rect(307,y+5,18,18),row?White:Silk);
                Text(330,y,128,28,InfluenceFocus.Topic(k),White,13,row);
                Meter(464,y,130,l.Need[k],Gold,compare || mine && (row || focus.Row<0));
                Meter(663,y,130,l.PartnerNeed[k],Teal,compare || partner && (row || focus.Row<0));
            }
            Fill(307,423,544,1,Raised);
            if(position.HasTransit){
                var rights=new Rect(307,428,542,29);
                SingleLine(new Rect(307,428,410,29),L.F("TransitRights94"),plain??regular,White,14);
                Legend(new Rect(721,428,120,29),Units(position.Away+position.Home),plain??regular,Gold,15,.3f,TextAnchor.MiddleRight,12);
                if(rights.Contains(mouse))Help(rights,position.TransitHint(NameOf(l.Empire)));
                Text(307,459,541,50,rights.Contains(mouse)?L.F("AirPower94"):focus.Advice(p,l,position),Quiet,13);
            }else Text(307,432,541,54,focus.Advice(p,l,position),focus.Row>=0?White:Quiet,14);
            Help(new Rect(827,70,21,21),Tip16.Card(L.F("A012"),L.F("A086"),L.F("A073"),L.F("InfBase93")),true);
        }
        void Meter(int x,int y,int length,int value,Color color,bool hover){
            int height=hover?7:5,top=y+14-height/2;
            Tile(new Rect(x,top,length,height),Raised,2.5f);
            if(value>0)Tile(new Rect(x,top,length*value/100f,height),color,2.5f);
            Text(x+length,y,54,28,InfluenceFocus.Percent(value),hover?color:White,13,true,TextAnchor.MiddleRight);
        }
        bool SubmitOrder(Panel p,Order o){
            if(!DecisionAllowed(p))return false;
            o.Generation=p.Generation;o.Turn=p.Turn;o.Who=p.Who;o.Revision=p.Revision;
            return o.FigerMine139(p) && QueueDecision(p,o);
        }
    }
}
