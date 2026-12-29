using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Concert.LibelleGarantie31;

namespace Concert {
    sealed partial class Panel {
        internal ArchiveAir134[] Archives134=Array.Empty<ArchiveAir134>();
    }

    // Un chantier livré n'a pas de date de clôture propre. Son transit fait foi.
    // Les identifiants des chantiers et des conventions partagent la même série.
    sealed class ArchiveAir134 {
        internal readonly AirProject Projet;
        internal readonly PortDeal Accord;
        internal int Id=>Projet?.Id??Accord.Id;
        internal int Fin=>Projet?.End??Accord.End;
        internal int Partenaire(int siege)=>Projet?.Partner(siege)??Accord.Partner(siege);
        ArchiveAir134(AirProject projet){Projet=projet;}
        internal readonly AirTerms116? Frais136;
        internal readonly int Population136,InfluenceRaw136;
        ArchiveAir134(PortDeal accord,Dictionary<int,AirProject> livres){
            Accord=accord.Copy();
            // Même rapprochement que le registre à la reprise. Ne pas conserver la ville.
            if(accord.Project>0 && accord.Start>=0 && accord.Key!=0 &&
                livres.TryGetValue(accord.Project,out var chantier) &&
                chantier.Guest==accord.Guest && chantier.Host==accord.Host &&
                chantier.Tile==accord.Tile && chantier.Key==accord.Key &&
                chantier.Signed==accord.Start && chantier.Duration==accord.Duration){
                Frais136=new AirTerms116(chantier.Cost,chantier.HostPercent,chantier.Duration);
                Population136=chantier.Supply.Population;
                InfluenceRaw136=chantier.Supply.InfluenceRaw;
            }
        }
        internal static ArchiveAir134[] Lire(Panel p,IEnumerable<PortDeal> accords,Dictionary<int,AirProject> livres)=>
            p.Clos133.Select(a=>new ArchiveAir134(a))
                .Concat(accords.Where(a=>a.End>=0).Select(a=>new ArchiveAir134(a,livres)))
                .OrderByDescending(a=>a.Fin).ThenByDescending(a=>a.Id).ToArray();
    }

    static class HistoriqueAir134 {
        internal static string Titre=>Choix(
            "Historique","History","Verlauf","Historial","Cronologia","Histórico",
            "Historia","История","Geçmiş","기록","历史记录","歷史紀錄");
        internal static string Contenu=>Choix(
            "Offres closes et accords terminés","Closed offers and ended agreements",
            "Abgeschlossene Angebote und beendete Abkommen","Ofertas cerradas y acuerdos finalizados",
            "Offerte chiuse e accordi conclusi","Ofertas encerradas e acordos terminados",
            "Zamknięte oferty i zakończone umowy","Закрытые предложения и завершённые соглашения",
            "Kapanan teklifler ve sona eren anlaşmalar","종료된 제안 및 협정","已结束的提案与协议","已結束的提案與協議");
        internal static string Aide=>Tip16.Card(Titre,Contenu);
        internal static string Vide=>Choix(
            "Aucun dossier clos","No closed files","Keine abgeschlossenen Vorgänge","No hay expedientes cerrados",
            "Nessuna pratica chiusa","Nenhum processo encerrado","Brak zamkniętych spraw","Нет закрытых дел",
            "Kapanan dosya yok","종료된 안건 없음","暂无已结束的事项","暫無已結束的事項");
        internal static string Fin(PortDeal a)=>a.Refus139d?L.F("H014"):a.Start<0?Choix(
            "Offre close","Offer closed","Angebot geschlossen","Oferta cerrada","Offerta chiusa",
            "Oferta encerrada","Oferta zamknięta","Предложение закрыто","Teklif kapandı","제안 종료","提案已结束","提案已結束"):Choix(
            "Accord terminé","Agreement ended","Abkommen beendet","Acuerdo finalizado","Accordo terminato",
            "Acordo encerrado","Umowa zakończona","Соглашение завершено","Anlaşma sona erdi","협정 종료","协议已结束","協議已結束");
        internal static string Loyers=>Choix(
            "Loyers versés","Rent paid","Gezahlte Miete","Alquiler pagado","Canone versato","Aluguel pago",
            "Zapłacony czynsz","Выплаченная аренда","Ödenen kira","지불한 임대료","已付租金","已付租金");
        internal static string Signature=>Choix(
            "Signature","Signed","Unterzeichnung","Firma","Firma","Assinatura","Podpisanie umowy",
            "Подписание","İmza","서명","签署","簽署");
    }

    public sealed partial class Plugin {
        bool historique134;
        int archiveId134,premiereArchive134;

        void OuvrirArchive134(int id){
            int ancre=premiereArchive134;
            AirSheet117();archiveId134=id;premiereArchive134=ancre;
        }
        bool ArchiveLisible139i(Panel p,int autre){
            if(!p.Archived103(autre))return LiveContact(p,autre);
            return !viaDiplomacy && p==panel && permit!=null && permit.Shows(p);
        }
        void BureauArchives134(Panel p,int cible){
            var lignes=cible<0?p.Archives134:p.Archives134.Where(x=>x.Partenaire(p.Who)==cible).ToArray();
            if(archiveId134!=0){
                var choix=Array.Find(lignes,x=>x.Id==archiveId134);
                if(choix==null || !ArchiveLisible139i(p,choix.Partenaire(p.Who)) || Back108(HistoriqueAir134.Titre)){
                    // Si une autre réponse est arrivée entre-temps, retrouver la première ligne par identité.
                    int premier=Array.FindIndex(lignes,x=>x.Id==premiereArchive134);
                    AirSheet117();
                    if(premier>=0)portFirst=premier;
                    return;
                }
                if(!p.Archived103(choix.Partenaire(p.Who)) && !Bilateral(p,choix.Partenaire(p.Who)))return;
                if(choix.Projet!=null)ArchiveCivile133(p,choix.Projet);
                else AccordClos134(p,choix);
                return;
            }
            int total=lignes.Length;
            var board=new AirBoard108(total);
            BandeAir122(new Rect(20,174,864,board.BannerHeight),3,"air-history",false,HistoriqueAir134.Titre,
                total==0?HistoriqueAir134.Vide:HistoriqueAir134.Contenu,HistoriqueAir134.Aide,informatif:true);
            if(total==0)return;
            portFirst=ScrollRows(portFirst,total,board.Visible,new Rect(35,board.Top,840,board.Height));
            premiereArchive134=lignes[portFirst].Id;
            for(int i=0;i<board.Visible && i+portFirst<total;i++){
                var choix=lignes[portFirst+i];
                int y=board.Row(i);
                if(!ArchiveLisible139i(p,choix.Partenaire(p.Who))){
                    SiteLine115(new Rect(47,y,760,51),L.F("AirInvalid16"),regular,Quiet,15,12);
                    continue;
                }
                if(choix.Projet!=null?LigneCloture133(p,choix.Projet,y,i):LigneAccordClos134(p,choix.Accord,y,i))return;
            }
        }

        bool LigneAccordClos134(Panel p,PortDeal a,int y,int index){
            var zone=new Rect(40,y,822,51);
            if(Tap(zone,"accord-clos/"+a.Id)){OuvrirArchive134(a.Id);return true;}
            if(Event.current.type!=EventType.Repaint)return false;
            bool survol=zone.Contains(Event.current.mousePosition);
            if(survol)Tile(zone,new Color32(109,138,169,74),4);
            if(index>0)Rule(y-2);
            string lieu=Place108(p,a.Host,a.Tile);
            int autre=a.Partner(p.Who);
            SiteLine115(new Rect(47,y,230,25),Person(p,autre),plain??regular,White,15,12);
            SiteLine115(new Rect(47,y+25,230,24),Civil126.Role(a,p.Who),regular,Quiet,14,12);
            SiteLine115(new Rect(294,y,232,26),Type39(a),plain??regular,Gold,15,12);
            SiteLine115(new Rect(294,y+26,232,23),lieu,regular,Quiet,12,11);
            SiteLine115(new Rect(544,y,264,25),HistoriqueAir134.Fin(a),plain??regular,White,14,12);
            SiteLine115(new Rect(544,y+25,264,25),L.F("Turn",a.End),regular,Quiet,13,11);
            Text(822,y,28,51,"›",Gold,21);
            if(survol && String.IsNullOrEmpty(helpText))
                Help(zone,Tip16.Card(Type39(a),lieu,HistoriqueAir134.Fin(a),L.F("Turn",a.End)));
            return false;
        }
        void AccordClos134(Panel p,ArchiveAir134 archive){
            var a=archive.Accord;
            PaintedStrip107(3,new Rect(20,174,864,74),74);
            TwinName(a.Partner(p.Who),44,187,382,Place108(p,a.Host,a.Tile),congres133:true);
            Rule(248);
            SiteLine115(new Rect(45,261,380,38),Type39(a),roman??medium??regular,Gold,19,14);
            SiteLine115(new Rect(435,261,418,38),HistoriqueAir134.Fin(a)+"    "+L.F("Turn",a.End),plain??regular,White,16,12);
            string role=a.Project>0?L.F("AirBuilder116"):Civil128.Role(0,a.Rent);
            SiteLine115(new Rect(45,310,380,35),role+"    "+Person(p,a.Guest),plain??regular,White,15,12);
            SiteLine115(new Rect(435,310,418,35),L.F("OilHost")+"    "+Person(p,a.Host),plain??regular,White,15,12);
            if(a.Start>=0)SiteLine115(new Rect(45,357,808,35),HistoriqueAir134.Signature+"    "+L.F("Turn",a.Start),plain??regular,Quiet,15,12);
            else SiteLine115(new Rect(45,357,808,35),L.F("B026")+"    "+L.F("RelRates",a.Duration),plain??regular,Quiet,15,12);
            if(a.Project>0){
                if(!archive.Frais136.HasValue)return;
                var frais=archive.Frais136.Value;
                SiteLine115(new Rect(45,405,808,35),L.F("AirCost16",Units(frais.Cost)),plain??regular,Gold,16,12);
                var partConstructeur=new Rect(45,448,344,35);
                SiteLine115(partConstructeur,L.F("AirBuilder116")+"    "+Units(frais.GuestCost),plain??regular,White,15,12);
                if(archive.Population136>0 || archive.InfluenceRaw136>0){
                    var apports=new AirContribution{Population=archive.Population136,InfluenceRaw=archive.InfluenceRaw136};
                    string aide=Tip16.Card(L.F("AirBuilder116"),AirCostsHint(frais.GuestCost,apports));
                    Cue(399,456,aide);
                    Help(partConstructeur,aide);
                }
                SiteLine115(new Rect(435,448,418,35),L.F("OilHost")+"    "+Units(frais.HostCost),plain??regular,White,15,12);
                return;
            }
            SiteLine115(new Rect(45,405,380,35),PortTariff(a),plain??regular,Gold,15,12);
            if(a.Refus139d && p.Turn<a.End+DemandeAir139d.Delai && p.PaixAir139i.Contains(a.Partner(p.Who)))
                SiteLine115(new Rect(45,448,808,35),Civil128.Reprise139d(a.End+DemandeAir139d.Delai),plain??regular,White,15,12);
            if(a.Start>=0 && a.Rent>0)
                SiteLine115(new Rect(435,405,418,35),HistoriqueAir134.Loyers+"    "+Units((long)a.Rent*a.Paid),plain??regular,White,15,12);
        }
    }
}
