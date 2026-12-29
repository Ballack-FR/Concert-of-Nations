using System;
using ConcertStopovers.Natif;
using static Concert.LibelleGarantie31;

namespace Concert {
    sealed partial class Panel {
        internal Motif39 Trajet39;
        internal bool LecturePlan39;
    }
    // Ne publier ni le nombre de pistes cachées, ni le détail des recherches de l'hôte.
    enum Motif39 { Aucun,Partenaire,Visible,Reserve,Controle,Occupation,Portee,Mouvement,Plan,Devis }
    static class Pistes39 {
        internal static void Retenir(Panel p,Motif39 motif){
            if(p!=null && p.Trajet39<motif)p.Trajet39=motif;
        }
        internal static Motif39 Refus(EtatPistes e){
            if(e==null || !e.Visible || !e.ServiceAccueil || !e.ServiceOrigine)return Motif39.Controle;
            if(e.TerreOrigine36!=true || e.TerreAccueil36!=true)return Motif39.Occupation;
            if(!e.Portee)return Motif39.Portee;
            return !e.Mobile || !e.Libre || e.MouvementEpuise?Motif39.Mouvement:Motif39.Controle;
        }
        internal static string Note(Motif39 motif){
            switch(motif){
                case Motif39.Partenaire:return Choix(
                    "Aucun partenaire admissible en paix","No eligible partner at peace","Kein geeigneter Partner im Frieden",
                    "Sin socio apto en paz","Nessun partner idoneo in pace","Nenhum parceiro elegível em paz",
                    "Brak dostępnego partnera w pokoju","Нет подходящего мирного партнёра","Barışta uygun ortak yok",
                    "평화 상태인 적격 상대 없음","没有合适的和平伙伴","沒有合適的和平夥伴");
                case Motif39.Visible:return Choix(
                    "Aucune piste militaire étrangère libre en vue","No free foreign military airfield in sight","Kein freier fremder Militärflugplatz sichtbar",
                    "Ninguna pista militar extranjera libre a la vista","Nessuna pista militare estera libera in vista","Nenhuma pista militar estrangeira livre à vista",
                    "Nie widać wolnego obcego lotniska wojskowego","Не видно свободных иностранных военных аэродромов","Görünürde boş yabancı askerî pist yok",
                    "시야 내 비어 있는 외국 군용 비행장 없음","视野内无空闲外国军用机场","視野內無空閒外國軍用機場");
                case Motif39.Reserve:return Choix(
                    "Piste ou escadrille déjà réservée","Runway or squadron already reserved","Piste oder Staffel bereits reserviert",
                    "Pista o escuadrilla ya reservada","Pista o squadriglia già prenotata","Pista ou esquadrão já reservado",
                    "Pas lub eskadra już zarezerwowane","Полоса или эскадрилья уже занята","Pist veya filo zaten ayrılmış",
                    "활주로 또는 비행대가 이미 예약됨","跑道或中队已被预订","跑道或中隊已被預訂");
                case Motif39.Controle:return Choix(
                    "Piste ou escadrille non vérifiée","Runway or squadron unverified","Piste oder Staffel nicht bestätigt",
                    "Pista o escuadrilla sin verificar","Pista o squadriglia non verificata","Pista ou esquadrão sem verificação",
                    "Pas lub eskadra bez potwierdzenia","Полоса или эскадрилья не проверена","Pist veya filo doğrulanamadı",
                    "활주로 또는 비행대 확인 불가","无法核实跑道或中队","無法核實跑道或中隊");
                case Motif39.Occupation:return Choix(
                    "Contrôle du terrain à confirmer","Territorial control unconfirmed","Gebietskontrolle unbestätigt",
                    "Control territorial sin confirmar","Controllo del territorio non confermato","Controle territorial não confirmado",
                    "Niepotwierdzona kontrola terenu","Контроль территории не подтверждён","Bölge kontrolü doğrulanamadı",
                    "영토 통제 확인 불가","领土控制权未确认","領土控制權未確認");
                case Motif39.Portee:return Choix(
                    "Piste libre hors de portée de l’escadrille","Free airfield beyond squadron range","Freier Flugplatz außer Reichweite der Staffel",
                    "Pista libre fuera del alcance de la escuadrilla","Pista libera fuori portata dello squadrone","Pista livre fora do alcance do esquadrão",
                    "Wolny pas poza zasięgiem eskadry","Свободная полоса вне радиуса эскадрильи","Boş pist filonun menzili dışında",
                    "빈 활주로가 비행대 항속 거리 밖에 있음","空闲跑道超出中队航程","空閒跑道超出中隊航程");
                case Motif39.Mouvement:return Choix(
                    "Escadrille au repos et mouvement complet requis","Idle squadron with full movement required","Freie Staffel mit voller Bewegung benötigt",
                    "Se necesita una escuadrilla inactiva con movimiento completo","Serve una squadriglia libera con movimento completo","É preciso um esquadrão livre com movimento total",
                    "Potrzebna wolna eskadra z pełnym ruchem","Нужна свободная эскадрилья с полным ходом","Boşta ve tam hareketli filo gerekli",
                    "이동력이 가득 찬 대기 중 비행대 필요","需要移动力充足的待命中队","需要移動力充足的待命中隊");
                case Motif39.Plan:return Choix(
                    "Prérequis de l’aérodrome militaire non vérifiés","Military airfield requirements unverified","Anforderungen für Militärflugplatz ungeklärt",
                    "Requisitos del aeródromo militar sin verificar","Requisiti aeroporto militare non verificati","Requisitos do aeródromo militar não verificados",
                    "Niepotwierdzone wymagania lotniska wojskowego","Требования военного аэродрома не проверены","Askerî havaalanı koşulları doğrulanamadı",
                    "군용 비행장 요건 확인 불가","军用机场条件未核实","軍用機場條件未核實");
                case Motif39.Devis:return Choix(
                    "Technologie des deux empires et terrain valide requis","Both empires need the technology and a valid site","Technik in beiden Reichen und Bauplatz nötig",
                    "Ambos imperios necesitan la tecnología y un sitio válido","Servono la tecnologia in entrambi gli imperi e un sito idoneo","Tecnologia nos dois impérios e terreno válido necessários",
                    "Potrzebna technologia obu państw i dobra lokalizacja","Нужны технология у обеих держав и подходящий участок","İki devlette de teknoloji ve uygun bir alan gerekli",
                    "두 제국 모두 기술 필요, 적합한 부지 필요","双方均需相应科技及可用地块","雙方均需相應科技及可用地塊");
                default:return null;
            }
        }
    }
}
