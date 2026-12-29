using System;
using System.Linq;
using UnityEngine;
using static Concert.SupportTabs;
namespace Concert {
    public sealed partial class Plugin {
        int supportPick=-1,frontFirst=0,editOffer=-1;
        Theatre frontPick;
        SupportTabs supportTabs;
        SupportTabs SupportFor(Panel p){
            int other=viaDiplomacy?visit.Target:-1;
            if(supportTabs==null || supportTabs.Source!=p || supportTabs.Other!=other)
                supportTabs=new SupportTabs(p,other);
            return supportTabs;
        }
        string aidContext="";
        bool fundChecked=true,trainChecked,scienceChecked,frontList;
        string contribution="25";
        int instalments=3;
        void ResetSupport(){choixIncident33=0;
            showBoard117=null;boardFront117=boardFirst117=0;
            supportTabs=null;frontPick=null;
            supportPick=editOffer=-1;frontFirst=0;frontList=false;aidContext="";contribution="25";
            fundChecked=true;trainChecked=scienceChecked=false;instalments=3;
        }
        void FocusDefence(Panel p,int other,int command=-1){
            var book=supportTabs=new SupportTabs(p,other);
            frontPick=null;supportPick=-1;page=0;frontList=false;
            pactMode=command>=0?command:book.ActiveCall>=0?2:1;
            if(pactMode==0)return;
            if(pactMode==2 && book.ActiveCall>=0){
                page=book.ActiveCall;supportPick=p.Appeals[page].Id;
            }else if(pactMode==1 && book.Fronts.Length>0){
                page=book.Fronts[0];frontPick=p.Theatres[page];
            }else frontList=true;
        }
        void WarBanner(Panel p,int client,int enemy,bool partner,int since,bool history=false,bool followed=false,bool garantie=false){
            if(Event.current.type!=EventType.Repaint)return;
            var a=ResolveEmblem(p,client);var b=ResolveEmblem(p,enemy);
            Fond35(new Rect(20,114,864,101));
            var field=new Rect(93,114,718,101);
            DrawContractArt105(4,field);
            Tile(field,Color.white,0,frontShade);
            Color own=a.Valid?a.Primary:Gold,rival=b.Valid?b.Primary:Gold;
            Tile(new Rect(20,114,432,101),own,0,crestEdge);
            Tile(new Rect(452,114,432,101),rival,0,crestRight);
            TwinName(client,42,139,318,garantie?LibelleGarantie31.Beneficiaire33:L.F(partner?"RelAlly":"RelPower"),false,42);
            TwinName(enemy,545,139,314,L.F("RelEnemy"),true,42);
            Icon(12,new Rect(followed?409:430,123,44,44),Gold);
            if(followed)Icon(19,new Rect(463,128,34,34),Gold);
            var flag=new Rect(354,168,196,31);
            Caps(flag,history?L.F("Turn",since):L.F("RelWar"),White,10.2f);
            Help(new Rect(354,119,196,88),followed?L.F("IntelFront")+"\n"+L.F("IntelDetail",p.Turn)+"\n"+L.F("RelStarted",since):L.F("RelStarted",since));
            Rule(214,20,864);
        }
        Order DefenceOrder(Act action,int id,int other,int enemy,int start,int first){
            return new Order{Action=action,Id=id,Other=other,Third=enemy,ConflictTurn=start,Aggressor=first};
        }
        void FrontsExclus139(Panel p,int other){
            var t=p.Treaties.FirstOrDefault(x=>x.Contains(p.Who) && (other<0 || x.Contains(other)));
            if(t==null)return;
            Text(43,303,806,49,Panel.ReglePacte139,Quiet,14);
            var lignes=p.HorsPacte139.Where(f=>other<0 || f.Client==other).OrderByDescending(f=>f.Since).ToArray();
            if(lignes.Length==0)return;
            frontFirst=ScrollRows(frontFirst,lignes.Length,3,new Rect(29,354,847,156));
            for(int j=0;j<3 && j+frontFirst<lignes.Length;j++){
                var f=lignes[j+frontFirst];
                int y=354+52*j;
                if(j>0)Rule(y-1);
                RegisterName(new Rect(43,y,173,50),f.Client,White);
                Icon(12,new Rect(222,y+14,21,21),Gold);
                RegisterName(new Rect(252,y,173,50),f.Target,White);
                SingleLine(new Rect(436,y,108,50),L.F("Turn",f.Since),plain??regular,Gold,13);
                Text(551,y,277,50,p.MotifFront139(t,f),Quiet,13);
                Help(new Rect(436,y,392,50),Tip16.Card(L.F("RelStarted",f.Since),p.MotifFront139(t,f)));
            }
        }
        void SupportRoster(Panel p,bool calls){
            var book=SupportFor(p);
            var rows=calls?book.Calls:book.Fronts;
            int count=rows.Length;
            if(FinancePage(0,book.Title(false),!calls,tip:Guide128.Aide(Sujet128.Coalition,1,1),commerce:2)){
                if(calls)ShowSupportRoster(1);
                return;
            }
            int pending=book.Pending;
            string appels139=book.Calls.Length>0?SupportTabs.CallHint(pending):
                Tip16.Card(Guide128.Livre(Sujet128.Coalition)[0].Titre,Panel.ReglePacte139,
                    LibelleGarantie31.Titre,Aides128.Chiffres(Guide128.Livre(Sujet128.Coalition)[2].Details[1]));
            if(FinancePage(1,book.Title(true),calls,news:!calls && pending>0,
                tip:appels139,commerce:2)){
                if(!calls)ShowSupportRoster(2);
                return;
            }
            BandeRegistre134(4,174,60,book.Title(calls));
            if(count==0){
                Text(43,260,774,42,L.T(calls?"Aucun appel enregistré.":"Aucun front admissible"),White,19,true);
                Cue(834,272,calls?appels139:Guide128.Aide(Sujet128.Coalition,1,1));
                FrontsExclus139(p,book.Other);return;
            }
            frontFirst=ScrollRows(frontFirst,count,5,new Rect(29,236,847,277));
            for(int j=0;j<5 && j+frontFirst<count;j++){
                int index=rows[j+frontFirst],y=240+54*j;
                var a=calls?p.Appeals[index]:null;
                var f=calls?null:p.Theatres[index];
                int who=calls?Ally(p,a):f.Client,enemy=calls?a.Target:f.Target;
                var row=new Rect(39,y,819,51);
                if(Tap(row,"front#"+who+"#"+enemy+"#"+(calls?a.Id:f.Since))){
                    int premier=frontFirst;ChangeSheet();frontFirst=premier;page=index;frontList=false;
                    if(calls)supportPick=a.Id;else frontPick=f;
                    GUI.FocusControl(null);return;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                if(row.Contains(Event.current.mousePosition))Tile(row,new Color32(112,144,167,68),3);
                if(j>0)Rule(y-2);
                RegisterName(new Rect(45,y,202,50),calls?a.Client:who,White);Icon(12,new Rect(263,y+14,21,21),Gold);
                RegisterName(new Rect(314,y,196,50),enemy,White);
                string label=calls?PlanTitle(a):f.Client==p.Who?L.F("C033"):L.F("RelHelp",NameOf(who));
                if(calls && a.Client==p.Who && a.Helper!=p.Who)label=NameOf(who)+"    "+label;
                var restriction=calls?a.Support:f.Support;
                if(restriction.Blocked)label=restriction.Text;
                bool seen=f!=null && f.Followed;
                if(seen)Icon(19,new Rect(520,y+12,26,26),Gold);
                SiteLine115(new Rect(seen?554:521,y,seen?251:284,50),label,plain??regular,calls && a.Pending?Gold:Quiet,13.3f,restriction.Blocked && label==L.F("RelNo")?13f:13.3f);
                if(calls && SupportTabs.NeedsReply(p,a))
                    Alert(824,y+25,"!",7);
                else Legend(new Rect(824,y,28,50),"›",plain??regular,White,21,0);
                if(String.IsNullOrEmpty(emblemTip))Help(row,restriction.Blocked?restriction.Text:
                    calls?L.Report(a.Reason):seen?L.F("IntelFront")+"\n"+L.F("IntelDetail",p.Turn):L.F("Turn",f.Since));
            }
        }
        string PlanTitle(Appeal a){
            if(a.Run==null)return L.Report(a.Reason);
            if(a.State==CallState.Offered)return L.F("I003");
            if(a.Run.Paused)return L.F("RelPause");
            if(a.Run.Live)return L.F("RelStatus");
            if(a.Run.Stage==RunStage.Complete)return L.F("RelEnd");
            return L.Report(a.Reason);
        }
        void FrontChoice(Panel p){
            if(!frontList && (page=SupportFor(p).FrontIndex(frontPick))<0)ShowSupportRoster(1);
            if(frontList){SupportRoster(p,false);return;}
            var f=p.Theatres[page];
            if(f.Client==p.Who){
                if(f.Helpers.Length==0){ShowSupportRoster(1);return;}
                BackToFronts(p,1);
                if(frontList)return;
                PaintedStrip107(4,new Rect(20,114,864,78));
                RegisterName(new Rect(43,132,119,42),f.Client,White);
                Icon(12,new Rect(174,140,26,26),Gold);
                RegisterName(new Rect(215,132,228,42),f.Target,White);
                Rule(191,20,864);
                People(43,240,607,35,L.F("FrontStart",f.Since,Mark(f.First)),Gold,15,true);
                if(!viaDiplomacy)Stepper(42,303,167,f.Helpers.Length,ref fieldAdvisor);
                int helper=viaDiplomacy?visit.Target:f.Helpers[fieldAdvisor];
                People(224,298,600,42,Mark(helper),White,16,true);
                Text(42,357,802,63,L.F("C032"),Quiet,15);
                if(PartyButton(p,helper,42,448,364,42,L.F("C033"),false)){
                    if(SubmitOrder(p,DefenceOrder(Act.InviteWar,0,helper,f.Target,f.Since,f.First)))
                        ShowSupportRoster(2);
                }
                return;
            }
            if(Bilateral(p,f.Client))ComposeSupport(p,null,f);
        }
        void BudgetLine(long total,bool valid,string detail,bool low=false){
            Tile(new Rect(40,413,821,39),new Color32(115,142,171,47),3);
            SingleLine(new Rect(51,414,295,36),L.F("RelAmount"),plain??regular,White,14);
            if(Event.current.type==EventType.Repaint)Cue(63+Math.Min(286,RunWidth(plain??regular,L.F("RelAmount"),14,.32f)),423,detail);
            if(low)SingleLine(new Rect(382,414,259,36),L.F("VNoCash"),plain??regular,Rust,12.5f);
            Legend(new Rect(652,413,166,38),Units(total),plain??regular,valid?White:Rust,17,.4f,TextAnchor.MiddleRight,13);
            Icon(2,new Rect(829,423,20,20),Gold);
            Help(new Rect(648,413,206,38),detail);
        }
        void KindCost(int y,long n){
            if(n<=0)return;
            Legend(new Rect(663,y,156,32),Units(n),plain??regular,White,15,.34f,TextAnchor.MiddleRight,12);
            Icon(2,new Rect(830,y+7,19,19),Gold);
        }
        int Adjust(int n,int step){
            int increment=n>=10000?1000:n>=1000?100:n>=100?10:n>=20?5:1;
            return Math.Max(1,Math.Min(Ledger.Limit,n+step*increment));
        }
        void DefenceTabs(Panel p,bool airPending){
            var rubriques=FicheVolet32.Rubriques(p,visit.Waiting?-1:Peer109);
            const int pas=276;
            int debut=(Width-rubriques.Length*pas)/2+5;
            for(int rang=0;rang<rubriques.Length;rang++){
                int j=rubriques[rang],x=debut+rang*pas;
                var b=new Rect(x,98,pas-10,45);
                bool active=tab==8 && (j==3?pactMode==3:j==0?pactMode==1 || pactMode==2:pactMode==0);
                string title=j==3?LibelleVolet32.Onglet:j==0?L.F("RelMore"):viaDiplomacy?Libelle125.Accords:L.F("RelGroup");
                if(Tap(b,title)){
                    if(tab!=8)Choose(p,8);
                    else ChangeSheet();
                    page=0;GUI.FocusControl(null);
                    if(j==3)OuvrirIncident33(0);
                    else if(j==1)pactMode=0;
                    else if(viaDiplomacy && !active)FocusDefence(p,visit.Target);
                    else{
                        if(!active)pactMode=SupportFor(p).ActiveCall>=0?2:1;
                        frontList=true;
                    }
                    return;
                }
                SubTabLight(b,title,active,9);
                Icon(j==3?19:j==0?3:1,new Rect(x+10,109,23,23),active?Gold:Silk);
                Caps(new Rect(x+38,100,pas-63,40),title,active?Gold:White,10.6f);
                if(!active && (j==3?FicheVolet32.EnAttente(p,Peer109):j==1?Defence109.Pending(p,Peer109):SupportFor(p).Pending>0))
                    Alert(x+pas-17,107,"!",7);
                if(b.Contains(Event.current.mousePosition))Help(b,j==3?LibelleVolet32.Dossier34:j==1 && viaDiplomacy?
                    Tip16.Card(title,L.F("C013"),LibelleGarantie31.Titre,LibelleGarantie31.Aide34):TabHelp96.Defence(j));
            }
        }
        void ShowSupportRoster(int mode){
            int premier=mode==pactMode?frontFirst:0;
            ChangeSheet();pactMode=mode;frontList=true;page=0;frontFirst=premier;GUI.FocusControl(null);
        }
        void BackToFronts(Panel p,int mode){
            bool mail=return117?.Mail==true,tableau=return117?.Board40==true || return117?.Garantie125==true;
            string destination=mail || tableau?Destination117(p):SupportFor(p).Title(mode==2);
            if(RetourLibelle40(678,225,182,destination,false)){
                if(mail || tableau){ReturnDecision117(p);frontList=true;}
                else ShowSupportRoster(mode);
                return;
            }
            
        }
        void SupportHeader(Panel p,int mode,string caption,string tip){
            var face=roman??medium??regular;
            SingleLine(new Rect(42,219,565,43),caption,face,White,19.5f);
            if(Event.current.type==EventType.Repaint)
                Cue(51+Math.Min(564,RunWidth(face,caption,19.5f,.32f)),231,Tip16.Card(caption,tip));
            Rule(263);
            BackToFronts(p,mode);
        }
        string AidPeriods(int count)=>count==1?L.F("RelOne"):L.F("RelRates",count);
        void SupportPiece(int y,int kind,string caption,string tip,int cost,int points,bool served,ref bool flag){
            bool available=points>0;
            tip=Aides128.Mission(caption,tip,available,cost,points);
            if(!available)flag=false;
            if(CheckChoice(42,y,269,flag,"","aid-"+kind,available))flag=!flag;
            var ink=available?White:Quiet;
            Icon(kind,new Rect(70,y+5,23,23),available?Gold:Quiet);
            SingleLine(new Rect(102,y,205,32),caption,plain??regular,ink,14);
            string value=available?L.F(kind==14?"RelUnit":"RelTech",points):served?L.F("RelDone"):"—";
            SingleLine(new Rect(340,y,280,32),value,plain??regular,ink,13.4f);
            if(Event.current.type==EventType.Repaint)
                Cue(348+Math.Min(278,RunWidth(plain??regular,value,13.4f,.32f)),y+7,tip);
            Help(new Rect(41,y,270,33),tip);
            if(flag)KindCost(y,cost*points);
        }
        void ComposeSupport(Panel p,Appeal a,Theatre f){
            int client=a?.Client??f.Client,enemy=a?.Target??f.Target,first=a?.First??f.First,start=a?.Start??f.Since;
            bool edit=a?.Run!=null;
            bool pact=a==null?f.Partner:a.Treaty>0 || a.NativeAlly || a.Run?.Alliance==true;
            string key=p.Generation+"/"+p.Turn+"/"+client+"/"+enemy+"/"+start+"/"+first+"/"+(a?.Id??0);
            if(key!=aidContext){
                aidContext=key;trainChecked=scienceChecked=false;fundChecked=true;
                contribution=edit && a.Run.Money>0?a.Run.Money.ToString():"25";
                instalments=edit?Math.Max(1,a.Run.Remaining):3;
                confirmKey="";
            }
            bool taught=edit && p.InstructorsUsed[page],studied=edit && p.ResearchUsed[page];
            int lessons=taught?0:Math.Min(Mission.Cap(Effort.Lessons),(a==null?f.Training:p.Training[page])/5);
            int science=studied?0:Math.Min(Mission.Cap(Effort.Science),(a==null?f.Science:p.Research[page])/2);
            var restriction=a==null?f.Support:a.Support;
            WarBanner(p,client,enemy,pact,start,false,f!=null && f.Followed,a!=null && p.SousGarantie33.Contains(a.Id));
            SupportHeader(p,a==null?1:2,L.F("RelHelp",NameOf(client)),edit?L.F("RelEdits"):
                L.F("RelConsent")+(a==null?"":"\n"+L.Expanded(L.F("ReplyDate",a.Due))));
            if(frontList)return;
            if(restriction.Blocked){
                Text(43,303,810,90,restriction.Text,Rust,16,true);
                Command(616,469,244,38,L.F("AidPropose"),false);
                Help(new Rect(616,469,244,38),restriction.Text);
                if(edit){
                    if(Command(42,469,165,38,L.F("X040"))){editOffer=-1;aidContext="";confirmKey="";}
                }else if(a!=null)AskedWar(p,a);
                else FormalButton(p,0,client,enemy,start,first,f.Declaration,42,469,238);
                return;
            }
            if(CheckChoice(42,274,269,fundChecked,"","aid-cash"))fundChecked=!fundChecked;
            Icon(2,new Rect(70,278,23,23),Gold);
            SingleLine(new Rect(102,274,205,32),L.F("A076"),plain??regular,White,14);
            Help(new Rect(41,274,270,32),Tip16.Card(L.F("A090"),L.F("VPer"),L.F("TooltipTerms16"),L.F("RelConsent")));
            int per=0;
            if(fundChecked){
                contribution=FieldText(372,273,97,contribution,7);
                int.TryParse(contribution,out per);
                if(Command(337,274,32,31,"‹",per>1)){per=Adjust(per,-1);contribution=per.ToString();GUI.FocusControl(null);}
                if(Command(472,274,32,31,"›",per<Ledger.Limit)){per=Adjust(per,1);contribution=per.ToString();GUI.FocusControl(null);}
                Legend(new Rect(503,273,23,32),"×",plain??regular,White,16,0);
                if(Command(524,274,32,31,"‹",instalments>1))instalments--;
                if(Command(645,274,32,31,"›",instalments<12))instalments++;
                Legend(new Rect(556,274,89,31),AidPeriods(instalments),plain??regular,White,13,.3f,TextAnchor.MiddleCenter,11);
                KindCost(274,(long)per*instalments);
            }
            Rule(313);
            SupportPiece(322,14,L.F("C018"),L.F(lessons>0 || taught?"RelTeacher":"RelNoLesson"),5,lessons,taught,ref trainChecked);
            Rule(361);
            SupportPiece(370,13,L.F("C019"),L.F(science>0 || studied?"RelResearch":"RelNoStudy"),2,science,studied,ref scienceChecked);
            var run=new SupportRun{Money=per,Periods=fundChecked?instalments:0,
                Training=trainChecked?lessons:0,Research=scienceChecked?science:0};
            bool low=run.Terms && (long)run.Initial*1000>p.Raw;
            bool valid=run.Terms && !low;
            BudgetLine(Math.Max(0,run.MaxCost),valid,run.Terms?L.F("RelBill",Units(run.Initial))+"\n"+L.F("RelEvery"):
                L.F("RelCap",Units(Ledger.Limit)),low);
            Rule(461,20,864);
            if(Command(616,469,244,38,L.F("AidPropose"),valid)){
                var o=DefenceOrder(Act.Support,a?.Id??0,client,enemy,start,first);
                o.Avenant139c=edit;o.Amount=run.Money;o.Periods=run.Periods;o.Xp=run.Training;o.Tech=run.Research;
                if(SubmitOrder(p,o) && answering==null){
                    if(return117?.Board40==true || return117?.Mail==true || return117?.Garantie125==true)ReturnDecision117(p);
                    else {ShowSupportRoster(2);feedbackOrder=o;}
                }
                return;
            }
            Help(new Rect(616,469,244,38),!run.Terms?L.F("RelCap",Units(Ledger.Limit)):
                low?L.F("VNoCash"):edit?L.F("RelEdits"):L.F("RelConsent"));
            if(edit){
                if(Command(42,469,165,38,L.F("X040"))){editOffer=-1;aidContext="";confirmKey="";}
            }else if(a!=null)AskedWar(p,a);
            else FormalButton(p,0,client,enemy,start,first,f.Declaration,42,469,238);
        }
        void FormalButton(Panel p,int id,int client,int enemy,int start,int first,string why,int x,int y,int width){
            bool legal=string.IsNullOrEmpty(why);
            if(Confirm(p,"war-front-"+client+"-"+enemy+"-"+start+"-"+id,x,y,width,38,L.F("RelJoin"),legal))
                SubmitOrder(p,DefenceOrder(Act.JoinFront,id,client,enemy,start,first));
            Help(new Rect(x,y,width,38),legal?Tip16.Card(L.F("RelJoin"),L.F("C039"),L.F("TooltipTerms16"),Guide128.Livre(Sujet128.Coalition)[1].Details[2]):Tip16.Card(L.F("RelJoin"),Tip16.Gold(L.Report(why))));
        }
        string AidSummary(Appeal a){
            var r=a.Run;
            if(r==null)return L.Expanded(Terms.Deadline(a.Reason,a.Pending,a.Due));
            var bits=new System.Collections.Generic.List<string>();
            if(r.Money>0)bits.Add(Units(r.Money)+" × "+AidPeriods(r.Periods));
            if(r.Training>0)bits.Add(L.F("RelUnit",r.Training));
            if(r.Research>0)bits.Add(L.F("RelTech",r.Research));
            return String.Join("    ·    ",bits.ToArray());
        }
        void AnswerAid(Panel p,Appeal a){
            if(Command(42,469,220,38,L.F("A051"),!a.Support.Blocked))SubmitOrder(p,DefenceOrder(Act.ApproveProxy,a.Id,a.Helper,a.Target,a.Start,a.First));
            else if(Command(274,469,220,38,L.F("A052")))SubmitOrder(p,DefenceOrder(Act.DenyProxy,a.Id,a.Helper,a.Target,a.Start,a.First));
            if(a.Support.Blocked)Help(new Rect(42,469,220,38),a.Support.Text);
        }
        void ManagedPlan(Panel p,Appeal a,bool donor){
            var r=a.Run;
            bool waiting=a.State==CallState.Offered;
            bool replacing=p.Appeals.Any(s=>s.Run?.Previous==a.Id && s.State==CallState.Offered);
            int other=Ally(p,a);
            string title=L.F(donor?"RelHelp":"RelDonor",NameOf(other));
            WarBanner(p,a.Client,a.Target,donor && (a.Treaty>0 || r.Alliance || a.NativeAlly),a.Start,!CurrentRun(a),garantie:p.SousGarantie33.Contains(a.Id));
            SupportHeader(p,2,title,r.Paused?L.F("RelPaused")+"\n"+L.F("Reserved119"):L.F("RelEvery"));
            if(frontList)return;
            var name=waiting && donor?L.F("RelWait"):PlanTitle(a);
            SingleLine(new Rect(44,269,382,42),name,plain??regular,Gold,15);
            string dates=waiting?L.F("ReplyDate",a.Due):r.Periods>0?L.F("RelCount",r.Paid,r.Periods):L.F("RelAlone");
            Legend(new Rect(463,270,391,40),L.Expanded(dates),plain??regular,White,14,.32f,TextAnchor.MiddleRight,12);
            for(int j=0;j<3;j++){
                int y=311+j*32;
                int units=j==0?r.Money:j==1?r.Training:r.Research;
                if(units==0)continue;
                Icon(j==0?2:j==1?14:13,new Rect(43,y+5,23,23),Gold);
                SingleLine(new Rect(74,y,224,31),L.F(j==0?"A076":j==1?"C018":"C019"),plain??regular,White,14);
                string body=j==0?Units(units)+" × "+AidPeriods(r.Periods):L.F(j==1?"RelUnit":"RelTech",units);
                if(!waiting && j>0 && (j==1?r.Worked:r.Researched)==0)body=L.F("RelFailed");
                SingleLine(new Rect(322,y,319,31),body,plain??regular,White,13.4f);
                if(waiting || j==0 || (j==1?r.Worked:r.Researched)>0)
                    KindCost(y,j==0?units*r.Periods:j==1?units*5:units*2);
                Help(new Rect(42,y,812,31),L.F(j==0?"RelEvery":j==1?"RelTeacher":"RelResearch"));
            }
            if(a.Support.Blocked){
                SingleLine(new Rect(44,412,807,41),a.Support.Text,plain??regular,Rust,14);
                Help(new Rect(44,412,807,41),a.Support.Text);
            }else if(waiting)BudgetLine(r.MaxCost,true,L.F("RelEvery"));
            else{
                Tile(new Rect(41,413,818,40),new Color32(115,142,171,47),3);
                SingleLine(new Rect(53,414,502,36),L.F("RelGiven",Units(a.Spent),Units(a.Amount)),plain??regular,White,14);
                if(a.Delivered>0)Legend(new Rect(556,414,287,36),L.F(donor?"H076":"Received",Units(a.Delivered)),plain??regular,Gold,14,.32f,TextAnchor.MiddleRight,12);
                Help(new Rect(41,413,818,40),L.Report(a.Reason));
            }
            if(waiting && !donor){AnswerAid(p,a);return;}
            if(!waiting && !r.Live)return;
            if(r.Live && donor){
                bool canResume=!replacing && (!r.Paused || !a.Support.Blocked &&
                    (p.Raw>=r.Money*1000L || r.Last==p.Turn || r.Started==p.Turn));
                if(Command(42,469,181,38,L.F(r.Paused?"OilPlay":"OilPause"),canResume))
                    SubmitOrder(p,DefenceOrder(r.Paused?Act.ResumeSupport:Act.PauseSupport,a.Id,other,a.Target,a.Start,a.First));
                Help(new Rect(42,469,181,38),r.Paused && a.Support.Blocked?a.Support.Text:
                    replacing?L.F("RelEdits"):!canResume?Tresor40(p,r.Money,L.F("OilPlay")):
                    r.Paused?L.F("RelResume"):L.F("RelPaused"));
                if(Command(233,469,193,38,L.F("RelEdit"),p.Avenants39.Contains(a.Id) && !replacing && !a.Support.Blocked)){
                    editOffer=a.Id;aidContext="";confirmKey="";
                }
                Help(new Rect(233,469,193,38),a.Support.Blocked?a.Support.Text:L.F("RelEdits"));
                FormalButton(p,a.Id,other,a.Target,a.Start,a.First,p.Restrictions[page],436,469,194);
            }
            if(Command(640,469,220,38,L.F(waiting?"A056":"RelStop")))
                SubmitOrder(p,DefenceOrder(Act.StopSupport,a.Id,other,a.Target,a.Start,a.First));
        }
        void CallBook(Panel p){
            if(!frontList && (page=SupportFor(p).CallIndex(supportPick))<0){
                if(return117?.Board40==true || return117?.Mail==true || return117?.Garantie125==true){ReturnDecision117(p);return;}
                ShowSupportRoster(2);
            }
            if(frontList){SupportRoster(p,true);return;}
            var a=p.Appeals[page];
            if(!Bilateral(p,Ally(p,a)))return;
            supportPick=a.Id;
            bool donor=a.Helper==p.Who;
            if(donor && (a.State==CallState.Asked || a.Id==editOffer && a.Run?.Live==true && p.Avenants39.Contains(a.Id))){
                ComposeSupport(p,a,null);return;
            }
            if(a.Run!=null){ManagedPlan(p,a,donor);return;}
            WarBanner(p,a.Client,a.Target,donor && (a.Treaty>0 || a.NativeAlly),a.Start,!a.Pending,garantie:p.SousGarantie33.Contains(a.Id));
            SupportHeader(p,2,L.F(donor?"RelHelp":"RelDonor",NameOf(Ally(p,a))),L.F("C013"));
            if(frontList)return;
            People(43,277,806,43,L.F("SupportParties",Mark(a.Helper),Mark(a.Client),Mark(a.Target)),Gold,15,true);
            Text(43,328,805,54,a.Support.Blocked?a.Support.Text:AidSummary(a),a.Support.Blocked?Rust:White,15);
            // Sans plan, Delivered compte des points pour une mission et de l'argent pour un don.
            if(a.Amount>0)Text(43,390,801,43,L.F("EffortBudget",MethodName(a.Mode),Units(a.Amount))+
                (a.Delivered>0?"    "+L.F(a.Mode==Effort.Lessons?"RelUnit":
                    a.Mode==Effort.Science?"RelTech":donor?"H076":"Received",Units(a.Delivered)):""),White,15,true);
            if(!donor && a.State==CallState.Offered)AnswerAid(p,a);
            else if(a.NativeAlly)Cue(835,466,Tip16.Card(L.F("RelAlly"),L.F("C046")));
        }
    }
}
