using System;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        int membersFirst100;
        readonly LabelHover tribuneHover108=new LabelHover();
        void TribuneHint108(Panel p){
            var banner=ToRect(room100.Banner);
            var mouse=Event.current.mousePosition;
            bool ligne=ficheLigne128!=null && cibleLigne128.Contains(mouse);
            if(ligne)banner=cibleLigne128;
            else if(!banner.Contains(mouse))return;
            // The article has already drawn its own hints and reset their hover delay.
            // Keep the room's hover clock and clipping bounds independent of that group.
            var motion=CurrentVote115(p);
            string caption=ligne?ficheLigne128:motion!=null?MotionHint(p,motion):AgendaHint108(p);
            NameTip(banner,caption);
            HintLight();
            float opacity=tribuneHover108.Alpha(caption,banner.x,banner.y,Time.frameCount,clock.ElapsedMilliseconds);
            if(opacity<=0 || tipSheet==null || tipSheet.Rows.Count==0)return;
            var bounds=ligne?
                FreeHelp96.Place(new Access.Box(0,AgendaPane98.First,room100.Width,620-AgendaPane98.First),
                    ToBox(banner),mouse.x,mouse.y,tipSheet.Width,tipSheet.Height):
                room100.BannerTip(mouse.x,mouse.y,tipSheet.Width,tipSheet.Height);
            AfficherAide139(bounds,opacity,true);
        }
        static bool EmptySession100(Panel p)=>p.Sessions.Length==0 && p.Rulings.Length==0;
        void Article100(float x,float width,float y,float height){
            Plate(new Rect(x,y,width,height),Color.white,6,6,0,0,chamberTone100);
        }
        // Keep the hierarchy of Laws (roster and article) and Tenets (one column per effect).
        // The surrounding screen, its background and the lower controls belong to HUMANKIND.
        void TribunePage100(Panel p){
            ficheLigne128=null;
            bool paint=Event.current.type==EventType.Repaint;
            float w=room100.Width;
            bool normal=answering==null && sideId<=0;
            if(normal && tab==9 && EmptySession100(p)){
                if(paint){
                    var strip=ToRect(room100.Banner);
                    PaintedStrip107(7,strip);
                    Text(18,strip.y,strip.width*.5f-36,strip.height,L.F("A016"),White,20,true);
                    Article100(0,w,154,458);
                    Plate(new Rect(0,154,w,58),new Color32(16,31,53,168),6,6,0,0);
                    if(!archivesOuvertes132)SanctionLevels100(w);
                }
                return;
            }
            if(paint){
                var banner=ToRect(room100.Banner);
                PaintedStrip107(tab==7?6:7,banner);
                float textWidth=banner.width*.5f-36;
                var motion=CurrentVote115(p);
                if(motion!=null){
                    string title=L.F(motion.CanCall?"MotionCall16":"MotionUnknown16",Person(p,motion.Target));
                    string author=!motion.CanCall && motion.Requester>=0?VoteReading.Byline(motion,id=>Person(p,id)):L.F("Turn",p.Turn);
                    SingleLine(new Rect(32,banner.y+2,textWidth,28),title,roman??medium??regular,White,21);
                    SingleLine(new Rect(32,banner.y+29,textWidth,22),author,plain??regular,Gold,14);
                }else{
                    Legend(new Rect(18,banner.y+2,textWidth,28),L.F(tab==9?"A016":"B032"),medium??regular,White,18,.44f,TextAnchor.MiddleLeft);
                    Legend(new Rect(18,banner.y+28,textWidth,23),AgendaStatus108(p),plain??regular,Gold,14,.32f,TextAnchor.MiddleLeft);
                }
                float left=room100.Roster?246:0;
                Article100(left,w-left,154,458);
                Plate(new Rect(left,154,w-left,motion!=null?42:58),new Color32(16,31,53,168),6,6,0,0);
            }
            if(!normal || !room100.Roster || tab!=7 || fundMode!=0 || p.Era<5 && p.Quota==0)return;
            if(p.Capital<=0 || pendingFund119!=null || mailView.Active)return;
            var vue=new FundDisplay108(p,default);
            ListeCapital126(p,vue.Unseen,true);
        }
        void SanctionLevels100(float w){
            float col=(w-44)/3;
            for(int i=1;i<=3;i++){
                float x=(i-1)*(col+22);
                var area=new Rect(x,263,col,287);
                bool hot=area.Contains(Event.current.mousePosition);
                Article100(x,col,263,287);
                Tile(new Rect(x,263,col,29),new Color32(15,28,49,205),0);
                Caps(new Rect(x,263,col,29),L.F("A016")+"    "+LevelMark(i),White);
                Icon(i==1?2:i==2?18:4,new Rect(x+12,303,32,32),hot?White:Brass);
                Legend(new Rect(x+52,293,col-64,52),VoteReading.Level(i),plain??regular,
                    hot?Gold:White,15,.3f,TextAnchor.MiddleLeft);
                Tile(new Rect(x+col/2-84,346,168,1),Color.white,0,thread);
                Tile(new Rect(x+col/2-2,344.5f,4,4),Brass,2);
                SanctionChecks118(new Rect(x+14,353,col-28,144),i);
                KeptAgreements118(new Rect(x+14,502,col-28,42));
            }
            Legend(new Rect(10,551,w-20,15),L.F("Ceiling15"),regular,White,13.6f,.37f);
        }
        void LevelInfo100(){
            float width=(room100.Width-44)/3;
            for(int i=1;i<=3;i++)
                Help(new Rect((i-1)*(width+22)-room100.Article,223,width,287),SanctionList118.Hint(i));
        }
    }
}
