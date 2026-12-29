using System;
using System.Linq;
using UnityEngine;
using UiGame=Amplitude.Mercury.Interop.Snapshots;

namespace Concert {
    sealed partial class Hearing {
        internal static readonly int[] Choix132={0,1,2,3,Resolution.Silent};
    }

    static partial class Guide128 {
        internal static string Total132()=>T128(
            "Voix pour au Congrès","Congress votes in favour","Ja im Kongress","Votos a favor en el Congreso",
            "Voti a favore al Congresso","Votos a favor no Congresso","Głosy za w Kongresie","За в Конгрессе",
            "Kongrede lehte oy","의회 찬성표","议会赞成票","議會贊成票");
        internal static string Cumul132()=>T128(
            "Le total inclut les voix des empires inconnus. Chaque voix soutient aussi les niveaux inférieurs.",
            "The total includes unknown empires. Each vote also supports all lower levels.",
            "Unbekannte Reiche zählen mit. Jede Stimme unterstützt auch alle niedrigeren Stufen.",
            "El total incluye a los imperios desconocidos. Cada voto también apoya los niveles inferiores.",
            "Il totale include gli imperi sconosciuti. Ogni voto sostiene anche i livelli inferiori.",
            "O total inclui impérios desconhecidos. Cada voto também apoia os níveis inferiores.",
            "Suma obejmuje nieznane imperia. Każdy głos popiera też niższe poziomy.",
            "Учтены и неизвестные империи. Каждый голос поддерживает и более низкие уровни.",
            "Bilinmeyen imparatorluklar dahildir. Her oy alt seviyeleri de destekler.",
            "미확인 제국의 표도 포함됩니다. 각 표는 하위 단계도 지지합니다.",
            "总数包括未知帝国的票。每票也支持所有较低等级。","總數包括未知帝國的票。每票也支持所有較低等級。");
        internal static string Historique132()=>T128(
            "Historique des votes","Voting history","Abstimmungsverlauf","Historial de votos",
            "Storico dei voti","Histórico de votos","Historia głosowań","История голосований",
            "Oylama geçmişi","투표 내역","投票记录","投票紀錄");
        internal static string AucunVote132()=>T128(
            "Aucun scrutin clos à consulter.","No completed votes to show.","Keine abgeschlossenen Abstimmungen.",
            "No hay votaciones cerradas.","Nessuna votazione conclusa.","Nenhuma votação encerrada.",
            "Brak zakończonych głosowań.","Нет завершённых голосований.","Tamamlanmış oylama yok.",
            "종료된 투표가 없습니다.","暂无已结束的投票。","暫無已結束的投票。");
        internal static string Contre132()=>T128(
            "Contre","Against","Dagegen","En contra","Contro","Contra","Przeciw","Против","Karşı","반대","反对","反對");
        internal static string Adoption132()=>T128(
            "Sanctions adoptées","Sanctions adopted","Sanktionen beschlossen","Sanciones aprobadas",
            "Sanzioni approvate","Sanções aprovadas","Przyjęte sankcje","Санкции приняты",
            "Yaptırımlar kabul edildi","제재 채택","已通过制裁","已通過制裁");
        internal static string SansVote132()=>T128(
            "N’a pas voté","Did not vote","Nicht abgestimmt","Sin votar","Non ha votato","Não votou",
            "Bez głosu","Не голосовали","Oy vermedi","미투표","未投票","未投票");
        internal static string Visibles132()=>T128(
            "Votes des empires rencontrés","Votes of known empires","Stimmen bekannter Reiche",
            "Votos de imperios conocidos","Voti degli imperi conosciuti","Votos dos impérios conhecidos",
            "Głosy znanych imperiów","Голоса известных империй","Tanıdığınız imparatorlukların oyları",
            "알려진 제국의 표","已接触帝国的投票","已接觸帝國的投票");
    }

    public sealed partial class Plugin {
        bool archivesOuvertes132;
        int archivePremier132,archiveChoisi132,archiveLecteur132,archiveGeneration132;
        void FermerArchives132(){
            archivesOuvertes132=false;
            archivePremier132=archiveChoisi132=0;
        }
        bool VisibleArchive132(Panel p,int id){
            var jeu=UiGame.GameSnapshot?.PresentationData;
            return jeu?.EmpireInfo!=null &&
                EmpireLabels.Visible(p,jeu.LocalEmpireInfo.EmpireIndex,id,jeu.EmpireInfo.Length,Introduced) &&
                jeu.EmpireInfo[id].EmpireIndex==id && jeu.EmpireInfo[p.Who].EmpireIndex==p.Who;
        }
        bool Lisible132(Panel p,Hearing h)=>h.Reader==p.Who && !h.CanCall && p.Turn>=h.Closing &&
            VisibleArchive132(p,h.Target) && VisibleArchive132(p,h.Victim);
        void TableauVotes132(Panel p,Hearing h,Rect zone,bool actif){
            if(Event.current.type!=EventType.Repaint || h.Reader!=p.Who || !Lisible132(p,h) ||
               h.Suffrages132.Length!=Hearing.Choix132.Length)return;
            var groupes=h.Suffrages132.Select(g=>g.Where(id=>VisibleArchive132(p,id)).ToArray()).ToArray();
            const int parLigne=15;
            int lignes=groupes.Sum(g=>Math.Max(1,(g.Length+parLigne-1)/parLigne));
            float pas=zone.height/lignes,y=zone.y;
            float libelle=actif?132:239;
            int colonnes=Math.Max(1,Math.Min(parLigne,groupes.Max(g=>g.Length)));
            float cote=Math.Min(Disposition133.Diametre,Math.Min(pas-3,(zone.width-libelle)/colonnes-4));
            for(int i=0;i<groupes.Length;i++){
                int niveau=Hearing.Choix132[i];
                var empires=groupes[i];
                float hauteur=pas*Math.Max(1,(empires.Length+parLigne-1)/parLigne);
                var ligne=new Rect(zone.x,y,zone.width,hauteur);
                bool retenu=h.Level>0 && niveau==h.Level;
                if(retenu)Tile(ligne,new Color32(62,80,103,170),2);
                else if(i!=0)Rule(y,zone.x,zone.width);
                string voix=niveau==Resolution.Silent?Guide128.SansVote132():niveau==0?Guide128.Contre132():LevelMark(niveau);
                var marque=new Rect(zone.x+7,y,libelle-13,hauteur);
                Legend(marque,voix,niveau>0?roman??regular:plain??regular,retenu?Gold:White,
                    niveau>0?17:14,.25f,TextAnchor.MiddleLeft,11);
                if(marque.Contains(Event.current.mousePosition)){
                    if(niveau>0)Help(marque,SanctionList118.Hint(niveau));
                    else Help(marque,voix+"\n"+Guide128.Visibles132());
                }
                for(int n=0;n<empires.Length;n++){
                    int id=empires[n];
                    var cell=new Rect(zone.x+libelle+n%parLigne*(cote+4),y+(n/parLigne)*pas+(pas-cote)/2,cote,cote);
                    if(!MedalVote132(id,cell))Icon(0,cell,Quiet);
                    if(id==p.Who)Tile(new Rect(cell.x,cell.yMax,cell.width,1.3f),Gold,0);
                    if(!cell.Contains(Event.current.mousePosition))continue;
                    string detail=PlayerTip(id)+"\n"+voix;
                    if(actif && h.Level>0 && niveau>=h.Level){
                        var jeu=UiGame.GameSnapshot?.PresentationData;
                        if(jeu?.EmpireInfo==null)continue;
                        string signature=h.VisibleSignature(p,jeu.LocalEmpireInfo.EmpireIndex,jeu.EmpireInfo.Length,id,Introduced);
                        if(signature.Length>0)detail+="\n"+signature;
                    }
                    NameTip(cell,detail);
                }
                y+=hauteur;
            }
        }
        bool ArchiveDesk132(Panel p){
            if(archivesOuvertes132 && (archiveGeneration132!=p.Generation || archiveLecteur132!=p.Who))
                FermerArchives132();
            string titre=Guide128.Historique132();
            if(!archivesOuvertes132){
                if(!Command(630,173,224,37,titre))return false;
                archiveGeneration132=p.Generation;
                archiveLecteur132=p.Who;
                archivesOuvertes132=true;
                return true;
            }
            var dossiers=p.Archives132.Where(h=>Lisible132(p,h)).ToArray();
            int numero=Array.FindIndex(dossiers,h=>h.Id==archiveChoisi132);
            if(numero<0)archiveChoisi132=0;
            if(BackAt108(42,174,numero<0?L.F("List15"):titre)){
                if(numero<0)FermerArchives132();
                else{
                    archivePremier132=Rows.Reveal(archivePremier132,numero,5);
                    archiveChoisi132=0;
                }
                return true;
            }
            bool paint=Event.current.type==EventType.Repaint;
            if(paint)Legend(new Rect(89,172,303,38),titre,roman??medium??regular,Gold,19,.3f,TextAnchor.MiddleLeft);
            if(numero>=0){
                if(paint)FicheArchive132(p,dossiers[numero]);
                return true;
            }
            if(dossiers.Length==0){
                if(paint)Legend(new Rect(42,275,812,70),Guide128.AucunVote132(),plain??regular,Quiet,16,.25f);
                return true;
            }
            archivePremier132=ScrollRows(archivePremier132,dossiers.Length,5,new Rect(39,216,831,280));
            for(int i=archivePremier132;i<Math.Min(dossiers.Length,archivePremier132+5);i++){
                var h=dossiers[i];
                int y=216+56*(i-archivePremier132);
                var ligne=new Rect(42,y,812,54);
                if(Tap(ligne,"archives132/"+h.Id)){
                    archiveChoisi132=h.Id;
                    return true;
                }
                if(!paint)continue;
                bool survol=ligne.Contains(Event.current.mousePosition);
                if(survol)Tile(ligne,new Color32(109,138,169,74),4);
                Rule(y,42,812);
                Legend(new Rect(45,y,108,54),L.F("Turn",h.Closing),plain??regular,Quiet,14,.25f,TextAnchor.MiddleLeft,11);
                PartiesArchive132(p,h,y);
                Legend(new Rect(602,y,221,54),Decision132(h),plain??regular,h.Level>0?Gold:White,15,.3f,TextAnchor.MiddleLeft,11);
                Legend(new Rect(831,y,20,54),"›",plain??regular,survol?White:Gold,22,0);
            }
            return true;
        }
        string Decision132(Hearing h)=>h.Level>0?Guide128.Adoption132()+"    "+LevelMark(h.Level):L.F("Lost15");
        void PartiesArchive132(Panel p,Hearing h,int y){
            void Partie(int x,int id,string role){
                Caps(new Rect(x,y,205,20),role,Quiet,10.6f,TextAnchor.MiddleLeft);
                SingleLine(new Rect(x,y+20,205,30),Person(p,id),plain??regular,White,16);
                PlayerHover(new Rect(x,y,205,50),id);
            }
            Partie(157,h.Target,L.F("Target16"));
            Partie(378,h.Victim,L.F("Victim16"));
        }
        void FicheArchive132(Panel p,Hearing h){
            if(h.Requester>=0 && VisibleArchive132(p,h.Requester)){
                var auteur=new Rect(398,172,241,38);
                SingleLine(auteur,L.F("Requester16")+"    "+Person(p,h.Requester),plain??regular,White,14);
                PlayerHover(auteur,h.Requester);
            }
            Legend(new Rect(647,172,207,38),L.F("BMCloses",h.Closing),plain??regular,White,16,.24f,TextAnchor.MiddleRight,12);
            Rule(214,42,812);
            Legend(new Rect(45,217,108,54),L.F("RelStarted",h.Since),plain??regular,Quiet,13,.24f,TextAnchor.MiddleLeft,11);
            PartiesArchive132(p,h,217);
            Legend(new Rect(602,217,247,54),Decision132(h),plain??regular,h.Level>0?Gold:White,16,.26f,TextAnchor.MiddleLeft,11);
            Rule(272,42,812);
            Legend(new Rect(42,275,303,40),Guide128.Visibles132(),plain??regular,Quiet,14,.24f,TextAnchor.MiddleLeft,11);
            var total=new Rect(350,275,267,40);
            Legend(total,Guide128.Total132()+"    "+Units(h.Support),plain??regular,White,14,.24f,TextAnchor.MiddleCenter,11);
            Help(total,Tip16.Card(Guide128.Total132(),Guide128.Cumul132()));
            Legend(new Rect(624,275,230,40),L.F("Majority15",h.Needed),plain??regular,Gold,14,.24f,TextAnchor.MiddleRight,11);
            string depot=Guide128.Depot136(p,h);
            int haut=317;
            if(depot.Length>0){
                if(h.MyVote>=0)depot+="    "+(h.MyVote==0?Guide128.Contre132():MotionText108.Recorded(h));
                Legend(new Rect(42,haut,812,24),depot,plain??regular,Gold,14,.24f,TextAnchor.MiddleLeft,11);
                haut+=24;
            }
            TableauVotes132(p,h,new Rect(42,haut,812,503-haut),false);
        }
    }
}
