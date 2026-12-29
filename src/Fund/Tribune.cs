using System;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        Hemicycle126 hemicycle126;
        static readonly string[] delai126={"Tours restants","Turns left","Runden übrig","Turnos restantes","Turni restanti","Turnos restantes","Pozostałe tury","Осталось ходов","Kalan tur","남은 턴","剩余回合","剩餘回合"};
        static readonly string[] clos126={"Scrutin clos","Vote closed","Abgeschlossen","Votación cerrada","Voto chiuso","Votação encerrada","Głosowanie zakończone","Голосование закрыто","Oylama kapandı","투표 종료","投票结束","投票結束"};
        static readonly string[] accord126={"Approuvé","Approved","Genehmigt","Aprobado","Approvato","Aprovado","Przyjęto","Одобрено","Onaylandı","승인","已通过","已通過"};
        static readonly string[] refus126={"Refusé","Rejected","Abgelehnt","Rechazado","Respinto","Recusado","Odrzucono","Отказано","Reddedildi","부결","已否决","已否決"};
        static readonly string[] arret126={"Arrêté","Stopped","Gestoppt","Detenido","Interrotto","Interrompido","Wstrzymano","Остановлено","Durduruldu","중단","已停止","已停止"};
        static readonly string[] nonExprime126={"Sans bulletin","Uncast","Nicht abgegeben","Sin emitir","Non espressi","Sem voto","Bez głosu","Не голосовали","Kullanılmadı","미투표","未投票","未投票"};
        void Tribune126(Panel p,Docket d,FundReading v){
            int i=EscaleTexte122.Langue(L.Code);
            bool live=d.Stage==Decision.Ballot;
            string yes=L.F("VYes"),no=against30[i],pending=live?pending30[i]:nonExprime126[i];
            long now=clock.ElapsedMilliseconds;
            scrutin126.Fractions(d,now,out double y,out double n);
            bool moving=scrutin126.Progress(now)<1 && d.Power>0;
            string finalYes=Selection126.Percent(d.Yes,d.Power),finalNo=Selection126.Percent(d.No30,d.Power);
            string ratio=moving?Selection126.Rate131((decimal)y*100):finalYes;
            string against=moving?Selection126.Rate131((decimal)n*100):finalNo;
            string rest=Selection126.Percent(d.Power-d.Yes-d.No30,d.Power);
            string participation=L.F("VotesCount",d.Voted,d.Eligible)+"\n"+L.F("VQuorum")+"   "+Tip16.Strong(d.Quorum.ToString(L.Culture));
            string camps=yes+"   "+Tip16.Gold(finalYes)+"\n"+no+"   "+Tip16.Strong(finalNo);
            if(d.Power>d.Yes+d.No30)camps+="\n"+pending+"   "+rest;
            string hint=Tip16.Card(L.F("I061"),participation,L.F("VMajority"),camps,L.F("VVoice"),L.F("VWeights"));
            // L'arc peut monter entre le nom du demandeur et le montant. Le
            // sceau est centré sur sa base, comme dans les Lois du Congrès.
            if(d.Power>0){
                if(hemicycle126==null || fundArc30==null){
                    hemicycle126=new Hemicycle126();
                    fundArc30=new Texture2D(Hemicycle126.Width,Hemicycle126.Radius,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
                }
                if(hemicycle126.Paint(y,n)){
                    fundArc30.LoadRawTextureData(hemicycle126.Pixels);
                    fundArc30.Apply(false,false);
                }
                var arc=new Rect(245,176,410,205);
                GUI.DrawTexture(arc,fundArc30);
                Eclat131(p,d,v,arc,moving,now);
                // Les coins transparents recouvrent le nom, le « ? » et le montant.
                Help(new Rect(321,176,250,42),hint);
                Help(new Rect(245,218,410,163),hint);
            }
            Aile126(p,d,45,1,yes,ratio,Gold,finalYes);
            Aile126(p,d,661,-1,no,against,White,finalNo);
            bool uncast=d.Power>d.Yes+d.No30;
            string label=moving && v.OwnWeight.HasValue?"+"+PoidsScrutin140.Taux(v.OwnWeight.Value):
                live || uncast?pending+"   "+rest:clos126[i];
            if(!live && !moving && d.TourCloture132>=0){
                string date=L.F("Turn",d.TourCloture132);
                if(!uncast)label=date;
                hint=Tip16.Card(clos126[i],Tip16.Gold(date)+"\n"+participation,L.F("VMajority"),camps);
            }
            var caption=new Rect(377,298,146,26);
            Legend(caption,label,plain??regular,Silk,14,.2f,TextAnchor.MiddleCenter,10);
            Help(caption,hint);
            var seal=new Rect(398,329,104,104);
            Tile(seal,new Color32(80,85,110,225),52);
            Tile(new Rect(403,334,94,94),new Color32(26,29,53,255),47);
            Tile(new Rect(403,334,94,94),Brass,47,null,1.1f);
            if(moving && !live){
                Legend(new Rect(408,362,84,38),scrutin126.Side131>0?yes:no,plain??regular,White,14,.2f,TextAnchor.MiddleCenter,10);
            }else if(live){
                Legend(new Rect(418,345,64,43),Math.Max(0,d.Close-p.Turn).ToString(L.Culture),
                    plain??regular,Gold,32,.24f);
                Legend(new Rect(412,388,76,22),delai126[i],plain??regular,White,12,.1f,TextAnchor.MiddleCenter,9.5f);
            }else{
                bool failed=d.Stage==Decision.Denied || d.Stage==Decision.Stopped;
                string outcome=d.Stage==Decision.Denied?refus126[i]:d.Stage==Decision.Stopped?arret126[i]:accord126[i];
                Legend(new Rect(408,362,84,38),outcome,roman??medium??regular,failed?Rust:Gold,18,.18f,TextAnchor.MiddleCenter,11);
            }
            Help(seal,hint);

            var me=d.Seats.Length==1?d.Seats[0]:null;
            bool hasWeight=me!=null && v.OwnWeight.HasValue;
            if(hasWeight){
                string own=PoidsScrutin140.Taux(v.OwnWeight.Value);
                string myCamp=me.Vote>0?yes:me.Vote<0?no:pending;
                if(me.Vote!=0 && d.TourPersonnel132>=0)myCamp+="    "+L.F("Turn",d.TourPersonnel132);
                Color ink=me.Vote>0?Gold:me.Vote<0?White:Silk;
                Legend(new Rect(45,385,342,24),L.F("VVoice")+"   "+own,plain??regular,White,15,.18f,TextAnchor.MiddleCenter,11);
                Legend(new Rect(45,409,342,24),myCamp,plain??regular,ink,14,.18f,TextAnchor.MiddleCenter,11);
                string detail=PoidsScrutin140.Fiche(d,v);
                Help(new Rect(45,385,342,48),detail);
                Cue(359,387,detail);
            }
            var quorum=new Rect(514,385,341,hasWeight?24:48);
            Legend(quorum,L.F("VQuorum")+"   "+d.Quorum+"     "+d.Voted+"/"+d.Eligible,
                plain??regular,v.QuorumMet?Gold:White,15,.22f,TextAnchor.MiddleCenter,11);
            string admission=PoidsScrutin140.Quorum(d);
            Help(quorum,admission);
            Cue(827,hasWeight?387:399,admission);
            var majority=hasWeight?new Rect(514,409,341,24):new Rect(45,385,342,48);
            Legend(majority,L.F("VMajority"),plain??regular,v.Majority?Gold:Quiet,14,.22f,TextAnchor.MiddleCenter,11);
            Help(majority,hint);
        }

        void Aile126(Panel p,Docket d,int x,int vote,string title,string rate,Color ink,string confirmed){
            var area=new Rect(x,225,194,154);
            FundHighlight(area);
            Caps(new Rect(x,229,194,25),title,ink,13,TextAnchor.MiddleCenter,1.1f);
            Legend(new Rect(x,254,194,45),rate,plain??regular,ink,31,.26f,TextAnchor.MiddleCenter,18);
            int count=0;
            string names="";
            foreach(var seat in d.Known126)if(seat.Vote==vote){
                count++;
                // Laisser la composition répartir les listes longues selon la largeur réelle.
                names+=(names==""?"":d.Known126.Length>16?", ":"\n")+(p.Archived103(seat.Empire)?
                    L.F("HistoryGone103",HistoryPerson103(p,seat.Empire)):NameOf(seat.Empire));
            }
            string hint=Tip16.Card(title,(vote>0?Tip16.Gold(confirmed):Tip16.Strong(confirmed))+(names==""?"":"\n"+names));
            Help(area,hint);
            int k=0;
            foreach(var seat in d.Known126)if(seat.Vote==vote){
                Disposition133.Place(count,k++,out float left,out float top,out float size);
                SceauDeVote126(p,seat,x+left,top,size);
            }
        }
        void SceauDeVote126(Panel p,Sceau126 seat,float x,float y,float size){
            var box=new Rect(x,y,size,size);
            if(p.Archived103(seat.Empire)){
                Icon(17,box,Quiet);
                Help(box,Tip16.Card(L.F("HistoryGone103",HistoryPerson103(p,seat.Empire)),L.F("HistoryTip103")));
                return;
            }
            if(!MedalVote132(seat.Empire,box)){
                Icon(0,box,Quiet);
                PlayerHover(box,seat.Empire);
            }
        }
    }
}
