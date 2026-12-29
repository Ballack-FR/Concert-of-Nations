using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        int pactMode,secondFlag,fieldAdvisor;
        bool? showBoard117;
        int boardFront117,boardFirst117;
        void DefenceTable117(Panel p){
            int before=boardFront117;
            Stepper(359,183,174,p.Defence117.Length,ref boardFront117);
            if(before!=boardFront117)boardFirst117=0;
            var front=p.Defence117[boardFront117];
            int decalage137=Medal(front.Target,new Rect(43,176,26,26))?34:0;
            var cible137=new Rect(43+decalage137,175,305-decalage137,27);
            SiteLine115(cible137,L.F("BoardAttack117",NameOf(front.Target)),plain??regular,White,14,12);
            if(String.IsNullOrEmpty(helpText))PlayerHover(cible137,front.Target);
            SingleLine(new Rect(43,202,305,20),L.F("RelStarted",front.Since),plain??regular,Quiet,12);
            Tile(new Rect(40,224,818,34),new Color32(115,142,171,47),3);
            SingleLine(new Rect(48,224,212,34),L.F("For15"),plain??regular,Gold,13);
            SingleLine(new Rect(275,224,295,34),L.F("C021"),plain??regular,Gold,13);
            SingleLine(new Rect(585,224,246,34),L.F("BoardTerms117"),plain??regular,Gold,13);
            boardFirst117=ScrollRows(boardFirst117,front.Rows.Length,5,new Rect(29,260,847,248));
            for(int j=0;j<5 && j+boardFirst117<front.Rows.Length;j++){
                int y=261+49*j;
                var row=front.Rows[j+boardFirst117];var a=row.Call;
                var box=new Rect(40,y,818,47);
                int index=a==null?-1:SupportFor(p).CallIndex(a.Id);
                if(index>=0 && Tap(box,"defence117#"+a.Id)){
                    var origine40=new Return117(false,false,boardFirst117){BoardTarget40=front.Target,BoardSince40=front.Since};
                    ChangeSheet();pactMode=2;page=index;supportPick=a.Id;return117=origine40;
                    GUI.FocusControl(null);return;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                if(index>=0 && box.Contains(Event.current.mousePosition))Tile(box,new Color32(112,144,167,68),3);
                if(j>0)Rule(y-1);
                RegisterName(new Rect(48,y,212,47),row.Helper,White);
                var ink=a==null?Quiet:a.Pending?Gold:a.State==CallState.Sent || a.State==CallState.Fighting?White:Rust;
                SingleLine(new Rect(275,y,295,47),row.Status,plain??regular,ink,13.4f);
                SingleLine(new Rect(585,y,237,47),row.Terms,plain??regular,White,13.4f);
                if(index>=0)Legend(new Rect(824,y,28,47),"›",plain??regular,White,21,0);
                string detail=a==null?row.Status:L.Report(a.Reason);
                if(a?.Run!=null)detail+="\n"+AidSummary(a);
                Help(new Rect(269,y,587,47),Tip16.Card(NameOf(row.Helper),detail+"\n"+row.Terms));
            }
        }
        void Pacts(Panel p){
            if(!Rules109.Enabled(Modules109.Support))return;
            if(pactMode==3){
                if(viaDiplomacy && !visit.Waiting && Volet32(p,visit.Target))return;
                pactMode=0;
            }
            if(pactMode==1){FrontChoice(p);return;}
            if(pactMode==2){CallBook(p);return;}
            var notice=reading?.Resolve(p,false);
            if(notice?.IsPactWar==true){
                var war=notice.War;
                WarBanner(p,war.Client,war.Target,true,war.Since);
                People(43,222,808,42,L.F("FrontStart",war.Since,Mark(war.First)),Gold,16,true);
                Text(43,292,808,68,L.F("RelNo"),Quiet,16);
                return;
            }
            if(viaDiplomacy){
                if(!visit.Waiting && visit.Target>=0)Accords125(p,visit.Target);
                return;
            }
            PaintedStrip107(16,new Rect(20,114,864,58));
            Icon(3,new Rect(41,132,27,27),Gold);
            bool available=p.Defence117.Length>0;
            SiteLine115(new Rect(80,125,351,40),L.F("C001"),roman??medium??regular,White,19,14);
            var aidePacte=Aides128.Pacte(L.F("C001"));
            Help(new Rect(42,125,389,40),aidePacte);
            Rule(171,20,864);
            Cue(828,190,aidePacte);
            var t=Defence109.Ballot(p,-1)??Defence109.Shared(p,-1);
            if(t!=null && t.Asked(p.Who) && !Bilateral(p,t.Proposer))return;
            var partners=p.Links.Where(x=>x.Relation!=7 && (t==null || !t.Members.Contains(x.Empire))).ToArray();
            if(t==null){
                Text(42,183,751,47,L.T("Fonder un pacte de défense"),White,21,true);
                Text(42,234,811,68,Guide128.Livre(Sujet128.Coalition)[1].Accroche,Quiet,15);
                Help(new Rect(42,183,751,47),Tip16.Card(L.F("C004"),L.F("C008"),L.F("TooltipEffect16"),L.F("C013")));
                if(partners.Length<2){Text(42,342,810,46,L.T("Il faut deux autres empires rencontrés et en paix."),Gold,15);return;}
                partners=p.Premiers39(partners);
                int premier39=page;
                Stepper(42,328,173,partners.Length,ref page,true);
                if(page!=premier39)secondFlag=0;
                People(232,326,585,37,Mark(partners[page].Empire)+(p.Engage39(partners[page].Empire)?"    "+Panel.Occupe39:""),White,15,true);
                var more=p.Seconds39(partners,partners[page].Empire);
                Stepper(42,375,173,more.Length,ref secondFlag);
                People(232,373,585,37,Mark(more[secondFlag].Empire)+(p.Engage39(more[secondFlag].Empire)?"    "+Panel.Occupe39:""),White,15,true);
                string attente=p.Fondation39(partners[page].Empire,more[secondFlag].Empire);
                bool blocked=attente.Length>0;
                if(blocked)Help(new Rect(42,447,373,40),Tip16.Card(L.F("C004"),attente));
                if(Button(42,447,373,40,L.T("Solliciter les deux signatures"),true,!blocked))
                    SubmitOrder(p,new Order{Action=Act.FoundPact,Other=partners[page].Empire,Third=more[secondFlag].Empire});
                Text(435,435,418,61,blocked?attente:L.T("Accord unanime. Un seul pacte par empire. Les trois partenaires doivent être en paix."),Quiet,13);return;
            }
            bool voting=t.Voting && p.Turn<t.Due;
            bool tableau137=available && t.Contains(p.Who);
            if(tableau137){
                bool visible=showBoard117??!voting;
                if(Command(551,180,254,38,visible?(voting?L.F("C011"):L.F("PactNo",t.Id)):L.F("Board117"))){
                    confirmKey="";showBoard117=!visible;GUI.FocusControl(null);return;
                }
                if(visible){DefenceTable117(p);return;}
            }
            if(voting){Ballot(p,t,tableau137);return;}
            SiteLine115(new Rect(42,180,tableau137?485:751,38),L.F("PactNo",t.Id)+"    "+
                (t.Live?L.F("ActiveSince",t.Start):L.T("Ratification")),roman??medium??regular,White,19,14);
            var visibles=t.Members.Where(j=>j==p.Who || p.Links.Any(x=>x.Empire==j)).ToArray();
            int colonnes=Math.Max(1,visibles.Length<=5?visibles.Length:(visibles.Length+1)/2);
            int largeur=816/colonnes,hauteur=visibles.Length>5?32:60;
            for(int i=0;i<visibles.Length;i++)
                RegisterName(new Rect(42+i%colonnes*largeur,222+i/colonnes*hauteur,largeur-8,hauteur),visibles[i],Gold);
            Text(42,289,811,36,Panel.EtatPacte39(t),White,15,true);
            Text(42,332,756,51,Panel.ReglePacte139,Quiet,14);
            Help(new Rect(823,348,19,19),Guide128.Aide(Sujet128.Coalition,1,0),true);
            Help(new Rect(42,332,756,51),Tip16.Card(L.F("A078"),L.F("C013"),L.F("A073"),L.F("InfGuard93")));
            if(!t.Contains(p.Who))return;
            if(!t.Voting && partners.Length>0 && t.Members.Length<10){
                Stepper(42,394,161,partners.Length,ref page,true);
                People(219,386,360,46,Mark(partners[page].Empire),White,15,true);
                int guest=partners[page].Empire;
                string report34=p.Extension39(t.Id,guest);
                bool incompatible=report34.Length>0;
                if(incompatible)Help(new Rect(587,391,264,37),report34.Length>0?report34:L.F("PactAdmission117"));
                if(Button(587,391,264,37,p.Invitation34(guest).Length>0?L.F("H145",p.Invitations34[guest]-1):L.T("Inviter au pacte"),false,!incompatible))SubmitOrder(p,new Order{Action=Act.ExtendPact,Id=t.Id,Other=partners[page].Empire});
            }
            Help(new Rect(42,451,280,38),Guide128.Aide(Sujet128.Coalition,0,2));
            if(Confirm(p,"exit-"+t.Id,42,451,280,38,L.T("Quitter le pacte")))SubmitOrder(p,new Order{Action=Act.LeavePact,Id=t.Id});
            if(t.Members.Length==3)Text(339,449,510,43,L.T("Votre départ entraînera la dissolution du pacte."),Rust,13);
        }
        static string MethodName(Effort k){
            switch(k){
                case Effort.Funds:return L.T("Financement");
                case Effort.Lessons:return L.T("Instructeurs");
                case Effort.Science:return L.T("Recherche");
                case Effort.Fight:return L.T("Entrée en guerre");
                default:return L.T("Réponse");
            }
        }
        void AskedWar(Panel p,Appeal a){
            string why=p.Restrictions[page];bool legal=String.IsNullOrEmpty(why);
            if(Confirm(p,"war-"+a.Id,42,469,237,38,L.F("RelJoin"),legal))
                SubmitOrder(p,new Order{Action=Act.Intervene,Id=a.Id,Other=a.Client,Third=a.Target,ConflictTurn=a.Start,Aggressor=a.First,Rate=(int)Effort.Fight});
            Help(new Rect(42,469,237,38),legal?Tip16.Card(L.F("RelJoin"),L.F("C039"),L.F("TooltipTerms16"),Guide128.Livre(Sujet128.Coalition)[1].Details[2]):Tip16.Card(L.F("RelJoin"),Tip16.Gold(L.Report(why))));
            if(Command(289,469,210,38,L.F("C042")))
                SubmitOrder(p,new Order{Action=Act.Intervene,Id=a.Id,Other=a.Client,Third=a.Target,ConflictTurn=a.Start,Aggressor=a.First,Rate=(int)Effort.Decline});
            Help(new Rect(289,469,210,38),Tip16.Card(L.F("C042"),L.F("C046")));
        }
    }
}
