using System;
using UnityEngine;

namespace Concert {
    sealed partial class Panel {
        // Diagnostic agrégé des seuls conflits visibles, sans liste de tiers ou de bulletins.
        internal bool tiersInsuffisants132,roleExclu132;
    }
    static class Saisine132 {
        static string T128(params string[] formes)=>formes[Math.Max(0,Array.IndexOf(L.Languages,L.Code))];
        internal static string Demande=>T128(
            "Demander des sanctions","Request sanctions","Sanktionen beantragen","Pedir sanciones",
            "Chiedi sanzioni","Pedir sanções","Wnioskuj o sankcje","Запросить санкции",
            "Yaptırım talep et","제재 요청","提议制裁","提議制裁");
        internal static string Delai(int tour)=>String.Format(T128(
            "Nouvelle demande au plus tôt au tour {0}.","Request again from turn {0} at the earliest.",
            "Neuer Antrag frühestens in Runde {0}.","Nueva solicitud a partir del turno {0}.",
            "Nuova richiesta dal turno {0}.","Novo pedido a partir do turno {0}.",
            "Kolejny wniosek najwcześniej w turze {0}.","Повторный запрос возможен с хода {0}.",
            "En erken {0}. turda yeniden isteyebilirsiniz.","{0}턴부터 다시 요청할 수 있습니다.",
            "最早可在第{0}回合再次提议。","最早可在第{0}回合再次提議。"),tour);
        // Pas de sélection arbitraire entre plusieurs conflits du joueur.
        internal static int Dossier139h(Panel p){
            int index=-1;
            for(int i=0;i<p.Sessions.Length;i++){
                var h=p.Sessions[i];
                if(h.CanCall || h.Id<=0 || h.Reader!=p.Who || h.Victim!=p.Who)continue;
                if(index>=0)return -1;
                index=i;
            }
            return index;
        }
        internal static string Motif(Panel p){
            if(p.Sessions.Length==1 && p.Sessions[0].Target!=p.Who)return Delai(p.Sessions[0].Until);
            if(p.Sessions.Length>1)return T128(
                "Le Congrès a déjà été saisi de ces guerres.","These wars are already before Congress.",
                "Der Kongress wurde für diese Kriege schon angerufen.","El Congreso ya recibió estas solicitudes.",
                "Il Congresso ha già ricevuto queste richieste.","O Congresso já recebeu estes pedidos.",
                "Te wojny zgłoszono już Kongresowi.","Эти войны уже вынесены на рассмотрение Конгресса.",
                "Bu savaşlar Kongreye zaten sunuldu.","이미 의회에 회부된 전쟁입니다.",
                "这些战争已提交议会。","這些戰爭已提交議會。");
            if(p.tiersInsuffisants132)return T128(
                "Il faut 2 empires tiers en paix avec les deux camps.","Two other empires must be at peace with both sides.",
                "Zwei weitere Reiche müssen mit beiden Seiten in Frieden sein.","Se necesitan 2 imperios en paz con ambos bandos.",
                "Servono 2 imperi in pace con entrambi i fronti.","São necessários 2 impérios em paz com ambos os lados.",
                "Potrzeba 2 imperiów żyjących w pokoju z obiema stronami.","Нужны 2 империи в мире с обеими сторонами.",
                "İki tarafla da barış içinde olan 2 imparatorluk gerekir.","양측과 평화 상태인 제삼국이 2곳 필요합니다.",
                "需要两个与交战双方都处于和平状态的第三方帝国。","需要兩個與交戰雙方都處於和平狀態的第三方帝國。");
            if(p.roleExclu132 || p.Sessions.Length==1 && p.Sessions[0].Target==p.Who)return T128(
                "Vous devez être la victime ou en paix avec les deux camps.","You must be the defender or at peace with both sides.",
                "Ihr müsst Verteidiger sein oder mit beiden Seiten in Frieden leben.","Debes ser la víctima o estar en paz con ambos bandos.",
                "Devi essere la vittima o in pace con entrambi i fronti.","Você deve ser a vítima ou estar em paz com os dois lados.",
                "Musisz być obrońcą lub żyć w pokoju z obiema stronami.","Вы должны быть жертвой или в мире с обеими сторонами.",
                "Savunan taraf veya iki tarafla da barış içinde olmalısınız.","피해국이거나 양측 모두와 평화 상태여야 합니다.",
                "你必须是受害方或与交战双方都处于和平状态。","你必須是受害方或與交戰雙方都處於和平狀態。");
            return L.F("C029");
        }
    }

    public sealed partial class Plugin {
        bool choixFront132;
        int premiereListe132;
        AssemblyRoll108.Row[] appels132=Array.Empty<AssemblyRoll108.Row>();
        void ListeComplete132(){
            if(choixFront132)assemblyFirst=premiereListe132;
            choixFront132=false;
        }
        AssemblyRoll108.Row[] Lignes132(Panel p){
            var roll=Roll108(p);
            if(appels132.Length==0)ListeComplete132();
            return choixFront132?appels132:roll.Rows;
        }
        bool AccesCongres132(Panel p){
            var h=CurrentVote115(p);
            bool large=WideVote115(p);
            float x=large?room100.Width:Width;
            int y=large?122:126;
            Cue(x-94,y+8,h==null?Aides128.Congres(p.Rulings.Length>0):MotionHint(p,h));
            return OuvrirGuide128(p,Sujet128.Congres,h==null || h.CanCall || h.CanVote?0:1,new Rect(x-67,y,34,34));
        }
        bool Demander132(Panel p){
            Lignes132(p);
            if(choixFront132){
                if(BackAt108(42,174,L.F("List15"))){ListeComplete132();return true;}
                Legend(new Rect(88,173,520,37),Saisine132.Demande,roman??medium??regular,White,17,.24f,TextAnchor.MiddleLeft);
                return false;
            }
            int n=appels132.Length;
            int suivi=n==0?Saisine132.Dossier139h(p):-1;
            string libelle=suivi>=0?L.F("F099"):Saisine132.Demande;
            bool actif=(n>0 || suivi>=0) && queued==null && !visit.Waiting && !viaDiplomacy;
            if(Command(42,173,237,37,libelle,actif)){
                if(n==1 || suivi>=0){
                    int index=suivi>=0?suivi:appels132[0].Index;
                    ChangeCase108();SelectHearing(p.Sessions[index]);page=index;
                }else{
                    premiereListe132=assemblyFirst;
                    assemblyFirst=0;choixFront132=true;
                }
                return true;
            }
            if(Event.current.type==EventType.Repaint){
                if(suivi>=0){
                    var dossier=p.Sessions[suivi];
                    string etat=MotionText108.State(dossier,p.Turn);
                    string date=p.Turn<dossier.Closing?L.F("BMCloses",dossier.Closing):
                        dossier.Level>0?L.F("H145",dossier.Until-1):Saisine132.Delai(dossier.Until);
                    Legend(new Rect(291,170,325,43),etat,plain??regular,Gold,14,.25f,TextAnchor.MiddleLeft,11);
                    Help(new Rect(42,170,574,43),Tip16.Card(libelle,MotionHint(p,dossier),
                        L.F("TooltipTerms16"),date));
                    return false;
                }
                string indication=n==0?Saisine132.Motif(p):n==1?MotionTitle(p,p.Sessions[appels132[0].Index]):L.F("Dockets",n);
                Legend(new Rect(291,170,325,43),indication,plain??regular,n==0?Quiet:Gold,14,.25f,TextAnchor.MiddleLeft,11);
                if(n==0 && p.Sessions.Length==1){
                    var h=p.Sessions[0];
                    indication=MotionTitle(p,h)+"\n"+indication;
                }
                Help(new Rect(42,170,574,43),Tip16.Card(Saisine132.Demande,indication,
                    L.F("TooltipTerms16"),Aides128.Regle("CallHint151")));
            }
            return false;
        }
    }
}
