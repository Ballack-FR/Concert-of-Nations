using System;
using System.Linq;
using UnityEngine;
using static Concert.LibelleGarantie31;

namespace Concert {
    // Zéro dans les anciens journaux, et pour un retrait ou une expiration.
    enum SortieCivile133 { Inconnue,Refus,Duree,Site,Annulation }

    sealed partial class Panel {
        internal AirProject[] Clos133=Array.Empty<AirProject>();
    }

    static class Reponse133 {
        internal static string Nouvelle=>Choix(
            "Préparer une autre offre","Prepare another offer","Neues Angebot vorbereiten",
            "Preparar otra oferta","Prepara un’altra offerta","Preparar outra oferta",
            "Przygotuj inną ofertę","Подготовить другое предложение","Yeni teklif hazırla",
            "다른 제안 준비","准备另一份提议","準備另一份提議");
        internal static string Verifier=>Choix(
            "Envoi impossible. Vérifiez le devis et le tour en cours.",
            "Could not send. Check the quote and the current turn.",
            "Senden fehlgeschlagen. Prüft den Kostenvoranschlag und die aktuelle Runde.",
            "No se pudo enviar. Comprueba el presupuesto y el turno actual.",
            "Invio non riuscito. Verifica il preventivo e il turno in corso.",
            "Falha no envio. Confira o orçamento e o turno atual.",
            "Wysyłka nie powiodła się. Sprawdź kosztorys i bieżącą turę.",
            "Не удалось отправить. Проверьте смету и текущий ход.",
            "Gönderilemedi. Maliyet tahminini ve mevcut turu kontrol edin.",
            "보내지 못했습니다. 견적과 현재 턴을 확인하세요.",
            "发送失败。请核对报价与当前回合。","傳送失敗。請核對報價與目前回合。");
        internal static string Incertaine=>Choix(
            "Réponse indisponible. Consultez vos dossiers avant tout nouvel envoi.",
            "Reply unavailable. Check your records before sending another offer.",
            "Antwort nicht verfügbar. Prüft eure Unterlagen vor einem neuen Angebot.",
            "Respuesta no disponible. Revisa tus expedientes antes de enviar otra oferta.",
            "Risposta non disponibile. Controlla le pratiche prima di un altro invio.",
            "Resposta indisponível. Consulte seus registros antes de enviar outra oferta.",
            "Brak odpowiedzi. Sprawdź dokumenty przed wysłaniem kolejnej oferty.",
            "Ответ недоступен. Проверьте свои дела перед отправкой нового предложения.",
            "Yanıta ulaşılamıyor. Yeni teklif göndermeden önce kayıtlarınızı inceleyin.",
            "응답을 확인할 수 없습니다. 다른 제안을 보내기 전에 기록을 확인하세요.",
            "暂时无法查看答复。再次发送前请核对档案。","暫時無法查看答覆。再次傳送前請核對檔案。");
        internal static string SansFrais=>Choix(
            "Aucun frais de construction.","No construction costs charged.","Keine Baukosten berechnet.",
            "No se han cobrado gastos de construcción.","Nessun costo di costruzione addebitato.",
            "Nenhum custo de construção foi cobrado.","Nie pobrano opłaty za budowę.",
            "Плата за строительство не взималась.","İnşaat ücreti alınmadı.","건설 비용이 청구되지 않았습니다.",
            "未收取建设费用。","未收取建設費用。");
        internal static string Livraison=>Choix(
            "Aéroport mis en service","Airport opened","Flughafen in Betrieb","Aeropuerto inaugurado",
            "Aeroporto aperto","Aeroporto inaugurado","Lotnisko otwarte","Аэропорт открыт",
            "Havalimanı açıldı","공항 개항","机场已启用","機場已啟用");
        internal static string Cloture(SortieCivile133 motif){
            switch(motif){
                case SortieCivile133.Refus:return L.F("H014");
                case SortieCivile133.Duree:return Choix(
                    "L’hôte refuse cette durée. Proposez un transit plus court.",
                    "The host declined this duration. Propose a shorter transit period.",
                    "Der Gastgeber lehnt die Laufzeit ab. Schlagt eine kürzere Transitdauer vor.",
                    "El anfitrión rechaza esta duración. Propón un tránsito más breve.",
                    "L’ospite rifiuta questa durata. Proponi un transito più breve.",
                    "O anfitrião recusou a duração. Proponha um trânsito mais curto.",
                    "Gospodarz odrzuca ten okres. Zaproponuj krótszy tranzyt.",
                    "Принимающая сторона отклонила срок. Предложите более короткий транзит.",
                    "Ev sahibi bu süreyi reddetti. Daha kısa bir geçiş süresi önerin.",
                    "유치국이 기간을 거절했습니다. 더 짧은 통행 기간을 제안하세요.",
                    "东道国拒绝了这一期限。请提议更短的通行期限。","地主國拒絕了這一期限。請提議更短的通行期限。");
                case SortieCivile133.Site:return Choix(
                    "L’hôte refuse ce site. Vérifiez le devis ou choisissez une autre case.",
                    "The host declined this site. Check the quote or choose another tile.",
                    "Der Gastgeber lehnt den Standort ab. Prüft die Kosten oder wählt ein anderes Feld.",
                    "El anfitrión rechaza el lugar. Revisa el presupuesto o elige otra casilla.",
                    "L’ospite rifiuta il sito. Verifica il preventivo o scegli un’altra casella.",
                    "O anfitrião recusou o local. Confira o orçamento ou escolha outra casa.",
                    "Gospodarz odrzuca lokalizację. Sprawdź kosztorys lub wybierz inne pole.",
                    "Принимающая сторона отклонила место. Проверьте смету или выберите другую клетку.",
                    "Ev sahibi bu alanı reddetti. Maliyeti kontrol edin veya başka bir kare seçin.",
                    "유치국이 이 부지를 거절했습니다. 견적을 확인하거나 다른 타일을 선택하세요.",
                    "东道国拒绝了这一选址。请核对报价或选择其他地块。","地主國拒絕了這個選址。請核對報價或選擇其他地塊。");
                case SortieCivile133.Annulation:return Choix(
                    "Construction annulée","Construction cancelled","Bau abgebrochen","Construcción cancelada",
                    "Costruzione annullata","Construção cancelada","Budowa anulowana","Строительство отменено",
                    "İnşaat iptal edildi","건설 취소","建设已取消","建設已取消");
                default:return L.F("AirClosed16");
            }
        }
    }

    public sealed partial class Plugin {
        const int EnvoiImpossible133=-1, ReponseIncertaine133=-2;

        static bool MemeVille133(Panel p,AirPlot site,AirProject a)=>
            a.Guest==p.Who && a.Host==site.Host && a.City==site.City && a.Center==site.Center;

        void SuivreChantier133(Panel p){
            var o=draft117;
            var r=lastDecision;
            if(p.Generation!=o.Generation || p.Who!=o.Who || Peer109>=0 && Peer109!=o.Other){
                draft117=null;airDraft=null;gesture.Cancel();return;
            }
            int etat=Return117.Draft(p,o,r,Peer109);
            if(etat==AnswerSlip.Pending)return;
            airDraft.Dossier133=etat==AnswerSlip.Recorded && r.Projet133>0?r.Projet133:
                etat==AnswerSlip.Refused?EnvoiImpossible133:ReponseIncertaine133;
            draft117=null;gesture.Cancel();GUI.FocusControl(null);
        }

        bool RecuChantier133(Panel p,AirChoices plots){
            int id=airDraft.Dossier133;
            if(id==0 && draft117==null)return false;
            var site=airDraft.Selected;
            if(site.Guest!=p.Who || Peer109>=0 && Peer109!=site.Host || !LiveContact(p,site.Host)){
                EmptyCommerce(7,L.F("AirInvalid16"),Reponse133.Incertaine);return true;
            }
            if(!Bilateral(p,site.Host))return true;
            var a=id>0?p.AirProjects.Concat(p.AirDelivered).Concat(p.Clos133)
                .FirstOrDefault(x=>x.Id==id && MemeVille133(p,site,x)):null;
            int tuile=a?.Tile??site.Tile;
            string ville=AirCity(p,site.Host,site.City,site.Center);
            bool visible=!string.IsNullOrEmpty(ville) && InspectableAirTile(p,site.Host,site.City,site.Center,tuile);
            if(!visible)ville=L.F("AirInvalid16");
            int.TryParse(portLength,out int tours);
            var termes=new AirTerms116(a?.Cost??site.Cost,a?.HostPercent??airShare,a?.Duration??tours);
            var apports=a?.Supply??site.Supply;
            string etat,detail="";
            int date=-1;
            var accord=a!=null && a.Signed>=0?Array.Find(p.AccessDeals,x=>x.Project==a.Id &&
                x.Guest==a.Guest && x.Host==a.Host && x.Key==a.Key && x.Tile==a.Tile && x.Start==a.Signed):null;
            bool attente=a!=null && a.Pending(p.Turn);
            if(draft117!=null)etat=L.F("A045");
            else if(id==EnvoiImpossible133)etat=Reponse133.Verifier;
            else if(a!=null && a.End>=0 && a.Signed<0){
                etat=Reponse133.Cloture(a.Sortie133);date=a.End;detail=Civil128.Recu139d(p,a);
            }else if(attente){
                etat=a.Countered?L.F("A054"):L.F("AwaitReply116",Person(p,a.Host));
                date=a.Opened;detail=a.Countered?LastTurn(p,a.Opened+2):L.F("H145",a.Opened+2);
            }else if(accord!=null){
                etat=Reponse133.Livraison;date=a.Signed;
                detail=accord.Available?L.F("AirEnd16",accord.Until-1):L.F("H047");
            }else etat=Reponse133.Incertaine;
            string lieu=visible?ville+"    "+L.F("AirTile16",tuile):ville;
            FicheRecu133(p,site.Host,p.Who,lieu,termes,apports,date,etat,detail);
            // Aucun bouton sous l’ancien point de confirmation.
            bool ouvrir=attente || accord!=null;
            if(ouvrir && Command(45,454,207,37,L.F("F099"))){
                AirSheet117();
                if(attente)projectId=id;else portId=accord.Id;
                return true;
            }
            var choix=plots.Current(site)??Array.Find(plots.Cities,x=>AirportDraft.SameCity(x,site));
            if(draft117==null && (a!=null || id==EnvoiImpossible133) && choix!=null &&
                Command(265,454,260,37,Reponse133.Nouvelle)){
                airDraft=new AirportDraft(choix);gesture.Cancel();GUI.FocusControl(null);
            }
            return true;
        }
        void FicheRecu133(Panel p,int host,int guest,string lieu,AirTerms116 termes,AirContribution apports,int date,string etat,string detail){
            string aide=Tip16.Card(L.F("AirProject16"),lieu,L.F("C021"),etat+"\n"+detail,
                L.F("TooltipCost16"),AirCostsHint(termes.Cost,apports),L.F("B026"),L.F("RelRates",termes.Duration));
            AirHeading(p,host,lieu,guest,termes,apports,aide);
            SiteLine115(new Rect(45,300,310,30),date<0?"":L.F("Turn",date),plain??regular,Quiet,15,12);
            SiteLine115(new Rect(365,300,488,30),L.F("B026")+"    "+L.F("RelRates",termes.Duration),plain??regular,White,15,12);
            SiteLine115(new Rect(45,334,808,42),etat,plain??regular,Gold,18,12);
            SiteLine115(new Rect(45,380,808,38),detail,plain??regular,White,16,12);
            Help(new Rect(45,300,808,118),aide);Rule(435);
        }
        string LieuClos133(Panel p,AirProject a){
            string nom=AirCity(p,a.Host,a.City,a.Center);
            if(String.IsNullOrEmpty(nom))return L.F("AirInvalid16");
            return InspectableAirTile(p,a.Host,a.City,a.Center,a.Tile)?nom+"    "+L.F("AirTile16",a.Tile):nom;
        }
        static string EtatArchive134(Panel p,AirProject a){
            if(p.Who==a.Host && (a.Sortie133==SortieCivile133.Duree || a.Sortie133==SortieCivile133.Site))
                return L.F("H014");
            return Reponse133.Cloture(a.Sortie133);
        }
        void ArchiveCivile133(Panel p,AirProject a){
            FicheRecu133(p,a.Host,a.Guest,LieuClos133(p,a),new AirTerms116(a.Cost,a.HostPercent,a.Duration),
                a.Supply,a.End,EtatArchive134(p,a),Civil128.Recu139d(p,a));
        }
        bool LigneCloture133(Panel p,AirProject a,int y,int index){
            var zone=new Rect(40,y,822,51);
            if(Tap(zone,"recu-civil/"+a.Id)){
                OuvrirArchive134(a.Id);return true;
            }
            if(Event.current.type!=EventType.Repaint)return false;
            bool survol=zone.Contains(Event.current.mousePosition);
            if(survol)Tile(zone,new Color32(109,138,169,74),4);
            if(index>0)Rule(y-2);
            RolesProjet40(p,a,y);
            string lieu=LieuClos133(p,a);
            SiteLine115(new Rect(294,y,232,26),L.F("AirProject16"),plain??regular,Gold,15,12);
            SiteLine115(new Rect(294,y+26,232,23),lieu,regular,Quiet,12,11);
            bool refus=a.Sortie133==SortieCivile133.Duree || a.Sortie133==SortieCivile133.Site || a.Sortie133==SortieCivile133.Refus;
            SiteLine115(new Rect(544,y,264,25),a.Sortie133==SortieCivile133.Annulation?EtatArchive134(p,a):L.F(refus?"H014":"AirClosed16"),plain??regular,refus?Rust:White,14,12);
            SiteLine115(new Rect(544,y+25,264,25),L.F("Turn",a.End),regular,Quiet,13,11);
            Text(822,y,28,51,"›",Gold,21);
            if(survol && String.IsNullOrEmpty(helpText))
                Help(zone,Tip16.Card(L.F("AirProject16"),lieu,L.F("Turn",a.End),EtatArchive134(p,a)+"\n"+Reponse133.SansFrais));
            return false;
        }
    }
}
