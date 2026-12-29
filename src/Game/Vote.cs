using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        readonly VoteDraft115 voteDraft115=new VoteDraft115();

        void VoteDesk115(Panel p,Hearing h){
            bool wide=WideVote115(p);
            int width=wide?(int)room100.Width:Width;
            int span=width-84,left=span*55/100,divider=42+span*59/100;
            var vote=voteDraft115.Read(p,h);
            bool paint=Event.current.type==EventType.Repaint;
            if(paint){
                if(wide)VoteHeader115(p,h,width);
                else{
                    SingleLine(new Rect(93,179,767,36),MotionTitle(p,h),roman??medium??regular,Gold,18);
                    TwinName(h.Target,42,216,286,L.F("Target16"));
                    TwinName(h.Victim,576,216,286,L.F("Victim16"),true);
                    WarLabel119(p,h,new Rect(332,216,240,48));
                }
            }
            int top=wide?221:269,first=wide?286:317,step=wide?51:41;
            if(paint){
                Rule(top-5,42,span);
                Tile(new Rect(divider,top+9,1,428-top),new Color32(193,208,217,69),0);
                Tile(new Rect(divider-2,(top+432)/2,5,5),Gold,2);
                string heading=vote.Open?L.F("VoteMax115"):MotionText108.State(h,p.Turn);
                bool titleOnly=vote.Preview && !vote.Open;
                Legend(new Rect(42,top,left,titleOnly?first-top:wide?34:24),heading,roman??medium??regular,White,wide?20:17,.32f,TextAnchor.MiddleLeft,13);
                int y=top+(wide?34:24);
                if(vote.Closed){
                    Legend(new Rect(42,y,divider-62,20),Guide128.Visibles132(),plain??regular,Quiet,13,.24f,TextAnchor.MiddleLeft,11);
                    TableauVotes132(p,h,new Rect(42,y+21,divider-62,419-y),true);
                }
                else if(!titleOnly){
                    string note=vote.Open?L.F("VoteLower115"):L.F("H101");
                    Legend(new Rect(42,y,left,first-y),note,plain??regular,Quiet,wide?14:13,.28f,TextAnchor.MiddleLeft,11);
                }
                VoteEffects115(vote,Person(p,h.Target),divider+24,top,width-42);
            }
            if(!vote.Closed)for(int i=1;i<=3;i++)
                if(VoteRow115(p,h,vote,i,new Rect(42,first+(i-1)*step,left,step-5)))return;
            Rule(443,42,span);
            VoteActions115(p,h,vote,width);
        }
        void WarLabel119(Panel p,Hearing h,Rect area){
            if(h.OriginalAttacker119<0){
                Legend(area,L.F("RelStarted",h.Since),plain??regular,Gold,15,.3f);
                return;
            }
            var date=new Rect(area.x,area.y,area.width,19);
            Legend(date,L.F("RelStarted",h.Since),plain??regular,Gold,13,.25f);
            Legend(new Rect(area.x,date.yMax,area.width,area.height-19),L.F("Coattacker119",Person(p,h.OriginalAttacker119)),
                plain??regular,White,12,.24f,TextAnchor.MiddleCenter,11);
            if(area.Contains(Event.current.mousePosition))Help(area,MotionHint(p,h));
        }
        void VoteHeader115(Panel p,Hearing h,int width){
            int middle=width/2,wings=middle-186;
            void Empire(int id,int x,bool right,string role){
                var align=right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft;
                Caps(new Rect(x+(right?0:45),114,wings-45-(right?65:0),42),role,Quiet,11.3f,align);
                int edge=right?x+wings-42:x;
                var medal=new Rect(edge,165,42,42);
                if(!MedalLeader132(id,medal))Icon(0,medal,Quiet);
                Legend(new Rect(x+(right?0:51),157,wings-51,58),Person(p,id),roman??medium??regular,White,20,.32f,align,13);
                PlayerHover(new Rect(x,157,wings,58),id);
            }
            Empire(h.Target,42,false,L.F("Target16"));
            Empire(h.Victim,width-42-wings,true,L.F("Victim16"));
            Caps(new Rect(middle-132,114,264,42),L.F("VoteAtWar115"),Gold,11.3f);
            WarLabel119(p,h,new Rect(middle-113,157,226,58));
            Rule(186,middle-141,22);Rule(186,middle+119,22);
            Tile(new Rect(middle-120,184,5,5),Gold,2);Tile(new Rect(middle+115,184,5,5),Gold,2);
        }
        bool VoteRow115(Panel p,Hearing h,VoteView115 vote,int level,Rect area){
            bool canSelect=vote.Preview && queued==null;
            if(canSelect && Tap(area,"vote/"+h.Id+"/"+level,false)){
                voteDraft115.Select(p,h,level);
                return true;
            }
            if(Event.current.type!=EventType.Repaint)return false;
            bool selected=vote.Level==level,hover=area.Contains(Event.current.mousePosition);
            Tile(area,selected?new Color32(62,80,103,236):hover && canSelect?
                new Color32(62,80,103,150):new Color32(19,24,44,86),2);
            if(selected)Tile(area,Gold,2,null,1);
            var ink=selected?Gold:White;
            Legend(new Rect(area.x,area.y,48,area.height),LevelMark(level),roman??regular,ink,18,.25f);
            float right=area.xMax-35;
            bool estimable=h.Reader==p.Who && p.Who!=h.Victim && p.Who!=h.Target &&
                (vote.Open || vote.CanRefer && vote.Preview);
            int perte=level==3?h.AllImports:level==2?h.Strategic:0;
            string quantite=perte>0?"−"+Units(perte):"0";
            if(estimable && level>1){
                var cost=new Rect(right-60,area.y,60,area.height);
                Legend(cost,quantite,plain??regular,Quiet,14,.2f,TextAnchor.MiddleRight,11);
                if(cost.Contains(Event.current.mousePosition)){
                    Help(cost,Importations139(h,level,quantite,Person(p,h.Target)));
                    hover=false;
                }
                right-=65;
            }
            Legend(new Rect(area.x+49,area.y,right-area.x-49,area.height),VoteReading.Level(level),
                plain??regular,ink,15,.24f,TextAnchor.MiddleLeft,11);
            if(selected)Icon(11,new Rect(area.xMax-28,area.center.y-10,20,20),Gold);
            if(hover)Help(area,SanctionList118.Describe119(level,vote,estimable?"    "+Guide128.TitreImport139()+"    "+quantite:""));
            return false;
        }
        static string Importations139(Hearing h,int niveau,string quantite,string cible){
            var niveaux=Guide128.Livre(Sujet128.Congres)[0].Libelles;
            string titre=Guide128.TitreImport139()+"    "+LevelMark(niveau)+"    "+quantite;
            string detail=Guide128.UnitesImport139()+"\n"+Guide128.SourceImport139()+"    "+Tip16.Strong(cible);
            string plafond=niveaux[1]+"    "+Units(h.Strategic);
            string ajoute=niveau==3?Guide128.AutresImport139()+"    "+Units(h.AllImports-h.Strategic-h.Luxe139)
                +"\n"+Guide128.LuxeImport139()+"    "+Units(h.Luxe139):"";
            if(quantite=="0")detail+="\n"+Guide128.SansImport139();
            string total=niveaux[2]+"    "+Units(h.Strategic)+" + "+Units(h.AllImports-h.Strategic-h.Luxe139)
                +" + "+Units(h.Luxe139)+" = "+Units(h.AllImports);
            return Tip16.Card(titre,detail,plafond,Guide128.PlafondImport139(),
                total,ajoute,"",Guide128.DejaImport139());
        }
        void VoteEffects115(VoteView115 vote,string target,int x,int y,int end){
            int width=end-x;
            string heading=vote.Level>0?L.F("VoteImpact115",LevelMark(vote.Level)):L.F(vote.Closed?"A016":"Vote15");
            bool compact=y>221;
            int header=compact?19:28;
            Caps(new Rect(x,y,width,header),heading,Gold,11.6f,TextAnchor.MiddleLeft);
            var effect=new Rect(x,y,width,400-y);
            if(vote.Level>0){
                SanctionChecks118(new Rect(x,y+header,width,compact?90:114),vote.Level);
                if(!compact)KeptAgreements118(new Rect(x,365,width,35));
                else{
                    Rule(379,x,width);
                    Legend(new Rect(x,380,width,20),L.F("KeptShort118"),plain??regular,White,12,.24f,TextAnchor.MiddleLeft,10.5f);
                }
                if(effect.Contains(Event.current.mousePosition))Help(effect,SanctionList118.Describe119(vote.Level,vote));
            }else{
                Legend(new Rect(x,y+header,width,effect.height-header),VoteReading.Summary(0,target),
                    plain??regular,White,15,.28f,TextAnchor.MiddleLeft);
            }
            var gauge=vote.Majority;
            string needed=L.F("Majority15",gauge.Goal);
            if(vote.Closed)needed=L.F("VYes")+"    "+Units(gauge.Support.Value)+"    /    "+needed;
            Legend(new Rect(x,401,width,vote.Closed?32:39),needed,plain??regular,Gold,15,.28f,TextAnchor.MiddleLeft,11.5f);
            // Do not infer hidden ballots. Empty seals only show the distance to the threshold.
            if(vote.Closed && gauge.Goal>0 && gauge.Marks<=16){
                for(int i=0;i<gauge.Marks;i++){
                    int size=i+1==gauge.Goal?8:5;
                    Tile(new Rect(x+5+i*14-size*.5f,437-size*.5f,size,size),i<gauge.Support.Value?Gold:Quiet,3);
                }
            }
            Help(new Rect(x,401,width,42),SanctionList118.Context119(vote));
        }
        // Informational marks only. The left-hand rows remain the sole level selector.
        void SanctionChecks118(Rect area,int level){
            var rows=SanctionList118.Rows(level);
            float step=area.height/6;
            for(int i=0;i<rows.Length;i++){
                var ink=i<rows.Length-2?Quiet:Gold;
                float y=area.y+i*step;
                float size=step<16?14:16;
                Icon(11,new Rect(area.x,y+(step-size)/2,size,size),ink);
                Legend(new Rect(area.x+21,y,area.width-21,step),rows[i],plain??regular,ink,
                    step>=19?14:13,.24f,TextAnchor.MiddleLeft,11);
            }
        }
        void KeptAgreements118(Rect area){
            Rule(area.y,area.x,area.width);
            var title=new Rect(area.x,area.y+1,area.width,16);
            Caps(title,L.F("Kept118"),Quiet,10.2f,TextAnchor.MiddleLeft,.64f);
            Legend(new Rect(area.x,title.yMax,area.width,area.yMax-title.yMax),L.F("KeptShort118"),
                plain??regular,White,12.5f,.24f,TextAnchor.MiddleLeft,10.5f);
        }
        void VoteActions115(Panel p,Hearing h,VoteView115 vote,int width){
            int end=width-42,yes=(width-84)*31/100,no=(width-84)*21/100,start=end-yes-no-12;
            bool ready=queued==null;
            if(h.CanCall){
                Legend(new Rect(42,445,end-yes-54,61),L.F("Preview119"),regular,Quiet,13,.27f,TextAnchor.MiddleLeft,11);
                if(Command(end-yes,455,yes,42,L.F("Call15"),ready))SubmitOrder(p,MotionOrder(h,Act.Summon,0));
                Help(new Rect(end-yes,455,yes,42),Tip16.Card(L.F("Call15"),Aides128.Regle("CallHint151"),L.F("TooltipTerms16"),Aides128.Chiffres(Guide128.Livre(Sujet128.Congres)[1].Details[0])));return;
            }
            string when=vote.Closed && vote.Level>0?L.F("H145",h.Until-1):L.F("BMCloses",h.Closing);
            if(vote.Closed){
                if(vote.Level>0)Legend(new Rect(42,446,start-54,24),when,plain??regular,Quiet,14,.25f,TextAnchor.MiddleLeft,11);
                Legend(new Rect(42,vote.Level>0?470:447,start-54,vote.Level>0?33:53),
                    h.Target==p.Who?VoteReading.Byline(h,id=>Person(p,id)):Saisine132.Delai(h.Until),
                    plain??regular,Gold,14,.25f,TextAnchor.MiddleLeft,11);
            }else Legend(new Rect(42,449,start-54,51),when,plain??regular,Quiet,15,.28f,TextAnchor.MiddleLeft,12);
            if(!vote.Closed)Help(new Rect(42,449,start-54,51),Tip16.Card(when,Tip16.Gold(L.F("H145",h.Closing-1)),L.F("TooltipTerms16"),Aides128.Chiffres(Guide128.Livre(Sujet128.Congres)[1].Details[0])));
            else if(vote.Level>0)Help(new Rect(42,449,start-54,51),Guide128.Aide(Sujet128.Congres,1,2));
            if(vote.Open){
                if(Command(start,455,no,42,LevelMark(0),ready)){SendVote115(p,h,0);return;}
                Help(new Rect(start,455,no,42),Tip16.Card(L.F("A016"),VoteReading.Hint(0),L.F("TooltipEffect16"),Guide128.Livre(Sujet128.Congres)[1].Details[1]));
                if(Command(end-yes,455,yes,42,L.F("VoteFor115",LevelMark(vote.Level)),ready))
                    SendVote115(p,h,vote.Level);
                Help(new Rect(end-yes,455,yes,42),SanctionList118.Describe119(vote.Level,vote));
            }else if(vote.Closed && h.MyVote==Resolution.Silent && Event.current.type==EventType.Repaint){
                Legend(new Rect(start,448,end-start,56),Guide128.Depot136(p,h),plain??regular,Quiet,15,.28f,TextAnchor.MiddleLeft,12);
            }else if(vote.Recorded && Event.current.type==EventType.Repaint){
                // Le reçu est un bulletin, centré entre la date et le choix.
                const float diametre=Disposition133.Diametre;
                var seal=new Rect(start,476-diametre/2,diametre,diametre);
                if(!MedalVote132(p.Who,seal)){
                    Icon(11,seal,Gold);
                    PlayerHover(seal,p.Who);
                }
                float texte=seal.xMax+12;
                string choice=L.F("Vote15")+"    "+MotionText108.Recorded(h);
                if(vote.Closed && h.Bound)choice+="       "+L.F("Rules",LevelMark(vote.Level));
                Legend(new Rect(texte,448,end-texte,28),Guide128.Depot136(p,h),plain??regular,Gold,15,.28f,TextAnchor.MiddleLeft,12);
                Legend(new Rect(texte,476,end-texte,28),choice,plain??regular,White,14,.28f,TextAnchor.MiddleLeft,11);
            }
        }
    }
}
