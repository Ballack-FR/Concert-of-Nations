using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        readonly Texture2D[] paintings=new Texture2D[3];
        bool details;
        string helpText;
        int detailId;
        void Help(Rect rect,string caption,bool mark=false,bool live=false){
            var ev=Event.current;
            if(ev.type!=EventType.Repaint)return;
            if(mark && !string.IsNullOrWhiteSpace(caption)){
                float light=rect.Contains(ev.mousePosition)?hintMotion.Read(ToBox(rect),caption,Time.frameCount,clock.ElapsedMilliseconds):0;
                Tile(rect,Color.Lerp(Raised,new Color32(85,109,140,237),light),rect.height/2);
                Tile(rect,Color.Lerp(Brass,White,light),rect.height/2,null,1+light*.4f);
                var face=plain??regular;
                if(face==null || !face.Question133(rect,White))Legend(rect,"?",face,White,12,0);
            }
            if(!rect.Contains(ev.mousePosition) || string.IsNullOrEmpty(caption))return;
            helpText=caption;
            var anchor=rect;anchor.y+=offsetY-40;
            if(String.IsNullOrEmpty(emblemTip) || mark)NameTip(anchor,caption,live);
        }
        void Hint(){
            if(Event.current.type==EventType.Repaint)ShowNameTip();
        }
        string ReplyTitle(Panel p,DispatchItem item){if(item.IsIncident33)return LibelleVolet32.Onglet;if(item.IsProjet29)return ProjetTexte29.Titre;if(item.IsEscale122)return EscaleTexte122.Titre;
            if(item.IsPactWar)return L.F("C001")+" · "+L.F("RelWar");
            if(item.IsRuling)return L.F("E047")+" · "+L.F(p.Rulings[item.Index].MustReply?"RulingLost15":"RulingWon15");
            if(item.Tab==9 && item.Mode==3)return L.F("A016");
            if(item.IsAirport)return item.IsProject?L.F("AirProject16"):Location39;
            if(item.Tab==1)return L.F(p.Aids[item.Index].To==p.Who?"F048":"F002");
            if(item.Tab==6)return L.F(p.Loans[item.Index].WantsGrace?"F061":p.Loans[item.Index].Previous>0?"A054":p.Loans[item.Index].Debtor==p.Who?"F056":"F057");
            if(item.Tab==10 && item.Mode==3)return Product(p.Leases[item.Index].Product);
            if(item.Tab==10 && item.Index>=0 && item.Index<p.Leases.Length)return MineOfferLabel108(p,p.Leases[item.Index]);
            if(item.Tab==8 && item.Mode==0)return L.T("Défense collective");
            if(item.Tab==8)return p.Appeals[item.Index].State==CallState.Asked?
                L.F("RelCall",NameOf(item.Other)):L.F("RelMore");
            return L.T(Lobbies.Pages[item.Tab]);
        }
        bool OpenQuestion(Panel p,DispatchItem item,bool inGui=true){
            if(!open || p==null || p!=panel || item==null || !item.ForPartner(Peer109) || !(item.Institutional?Agenda16.Enabled(item.Tab):EnabledTab(Air31.Page(item))))return false;
            var letter=new LetterTicket(p,item);
            if(item.Institutional)return RequestAgenda116(p,letter.Resolve(p,true));
            var origin=mailView.Active?new Return117(true,false,mailView.First,Peer109):
                !inGui && Peer109<0?new Return117(true,false,0):null;
            item=letter.Open(p,RequestVisit);
            if(item==null){
                if(origin!=null && mailView.Active)retryUntil119=clock.ElapsedMilliseconds+8000;
                return false;
            }
            selected=item.Other;
            Choose(p,Air31.Page(item),inGui);
            if(origin!=null)return117=origin;
            inbox.Sync(p);inbox.ReadVisible(new[]{item});embassyLight121.Read(p,new[]{item});
            if(item.IsIncident33){
                reading=null;filed=null;OuvrirIncident33(item.Id);
                return true;
            }
            if(item.IsProjet29){
                reading=null;filed=null;mineMode=2;OuvrirProjet29(p,item.Index);
                if(origin!=null)return117=origin;
                return true;
            }
            if(item.IsEscale122){
                reading=null;filed=null;mineMode=2;OuvrirEscale122(p);escale122.Ouvert=item.Id;
                if(origin!=null)return117=origin;
                return true;
            }
            page=item.Index;reading=letter;
            switch(item.Tab){
                case 6:creditMode=1;break;
                case 8:pactMode=item.Mode;supportPick=item.Mode==2?item.Id:-1;
                    frontPick=item.War;frontList=false;break;
                case 9:ruleMode=1;break;
                case 10:mineMode=item.IsAirport?2:1;break;
            }
            return true;
        }
        void TurnQuestion(ref int cursor,int index,bool record){
            if(record){
                var item=LetterTicket.ForPage(drawing,tab,index,ruleMode,Peer109);
                if(item!=null && !atCongress){OpenQuestion(drawing,item);return;}
                ChangeSheet();
            }
            cursor=index;
        }
        void Figure(int x,string title,string amount,bool primary){
            Caps(new Rect(x,313,256,26),title,Quiet,10.3f);
            Text(x,337,256,34,amount,primary?Gold:White,21,true,TextAnchor.MiddleCenter);
        }
    }
}
