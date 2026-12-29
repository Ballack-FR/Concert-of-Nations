using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Concert.LibelleGarantie31;

namespace Concert {
    // Vue locale du tour, sans donnée de file, de stabilité, de trésorerie ou de recherche.
    enum EtatSite133 { Lecture, Centre, Terrain, Devis }
    readonly struct Ville133 {
        internal readonly int Hote,Centre;
        internal readonly ulong Ville;
        internal readonly EtatSite133 Etat;
        internal Ville133(int hote,ulong ville,int centre,EtatSite133 etat){
            Hote=hote;Ville=ville;Centre=centre;Etat=etat;
        }
    }
    sealed partial class Panel {
        internal Ville133[] Villes133;
    }
    // Une piste louée ne porte pas de nom de ville dans le journal.
    // Le rattachement exige la visibilité actuelle de la case et de son centre.
    readonly struct SituationVille139d {
        internal readonly AirProject Projet;
        internal readonly PortDeal Accord;
        internal int Id=>Projet?.Id??Accord?.Id??0;
        internal SituationVille139d(Panel p,int hote,ulong ville,int centre,Func<int,bool> visible){
            Projet=null;Accord=null;
            if(ville==0 || centre<0 || hote==p.Who)return;
            Projet=p.AirProjects.FirstOrDefault(a=>a.Guest==p.Who && a.Host==hote && a.City==ville &&
                a.Center==centre && a.Pending(p.Turn) && visible(a.Tile));
            if(Projet==null)Accord=p.AccessDeals.Where(a=>a.Guest==p.Who && a.Host==hote &&
                a.Current(p.Turn) && visible(a.Tile))
                .OrderByDescending(a=>a.Start<0).ThenByDescending(a=>a.Available).ThenByDescending(a=>a.Id).FirstOrDefault();
        }
        internal static bool Financable(Panel p,AirPlot devis){
            for(int part=90;part>=0;part-=10)
                if(AirProject.Terms(devis.Cost,part,6))
                    return AirportList.CanPayRent(p,devis.Cost-AirProject.Share(devis.Cost,part));
            return false;
        }
    }
    sealed partial class Native {
        readonly List<Ville133> villes133=new List<Ville133>();
        internal void PublierSites133(Panel p){
            if(p.AirRead && p.AirSkilled && localAirScan?.Guest==p.Who &&
               (villes133.Count>0 || localAirScan.Errors==0))
                p.Villes133=villes133.ToArray();
        }
    }

    static partial class Civil128 {
        internal static string Reprise139d(int reprise)=>String.Format(L.Culture,Choix(
            "Nouvelle demande au tour {0}","New request on turn {0}","Neue Anfrage in Runde {0}",
            "Nueva solicitud en el turno {0}","Nuova richiesta al turno {0}","Novo pedido no turno {0}",
            "Nowy wniosek w turze {0}","Новый запрос на ходу {0}","Yeni talep için tur {0}",
            "{0}턴부터 다시 요청 가능","第{0}回合起可再次申请","第{0}回合起可再次申請"),reprise);
        internal static string Pause139d(Panel p,int hote){
            if(!p.Demandes139d.TryGetValue(hote,out var demande))return null;
            if(demande.Ouverte>0)return Choix(
                "Demande en cours","Request pending","Anfrage offen","Solicitud pendiente",
                "Richiesta in corso","Pedido pendente","Wniosek w toku","Запрос на рассмотрении",
                "Talep beklemede","요청 대기 중","申请待处理","申請待處理");
            return Reprise139d(demande.Reprise);
        }
        internal static string Recu139d(Panel p,AirProject a){
            int reprise=a.End+DemandeAir139d.Delai;
            return DemandeAir139d.Refus(a) && p.Turn<reprise && p.PaixAir139i.Contains(a.Partner(p.Who))?
                Reponse133.SansFrais+"    "+Reprise139d(reprise):Reponse133.SansFrais;
        }
        internal static string Etat139d(SituationVille139d ville){
            if(ville.Projet!=null)return ville.Projet.Countered?L.F("A054"):Choix(
                "Chantier proposé","Construction proposed","Bau vorgeschlagen","Obra propuesta",
                "Costruzione proposta","Obra proposta","Propozycja budowy","Предложено строительство",
                "İnşaat önerildi","건설 제안 중","建设提案待答复","建設提案待答覆");
            var bail=ville.Accord;
            if(bail==null)return null;
            if(bail.Start<0)return Choix(
                "Location proposée","Lease proposed","Miete vorgeschlagen","Alquiler propuesto",
                "Affitto proposto","Aluguel proposto","Propozycja najmu","Предложена аренда",
                "Kiralama önerildi","임대 제안 중","租用提案待答复","租用提案待答覆");
            if(!bail.Available)return L.F("H047");
            if(bail.Project>0)return Choix(
                "Transit actif","Transit active","Transit aktiv","Tránsito activo","Transito attivo",
                "Trânsito ativo","Aktywny tranzyt","Транзит разрешён","Geçiş etkin","통행권 유효","通行权生效中","通行權生效中");
            return Choix("Location active","Lease active","Miete aktiv","Alquiler activo","Affitto attivo",
                "Aluguel ativo","Aktywny najem","Аренда действует","Kiralama etkin","임대 중","租用中","租用中");
        }
    }
    static partial class Civil128 {
        internal static string Terrains133=>Choix(
            "Terrains possibles","Available sites","Bauplätze","Terrenos aptos",
            "Siti idonei","Locais disponíveis","Dostępne pola","Подходящие клетки",
            "Uygun araziler","건설 가능 타일","可用地块","可用地塊");
        internal static string Sites133=>Choix(
            "Villes et conditions de construction","Cities and building requirements",
            "Städte und Baubedingungen","Ciudades y requisitos de construcción",
            "Città e requisiti di costruzione","Cidades e condições de construção",
            "Miasta i warunki budowy","Города и условия строительства",
            "Şehirler ve inşaat koşulları","도시 및 건설 조건","城市与建造条件","城市與建造條件");
        static string Conditions133=>Choix(
            "Même entre alliés, le centre et le terrain doivent rester en vue. La stabilité de la ville et sa file de construction doivent permettre l’achat immédiat de l’aéroport.",
            "Even among allies, the city centre and tile must stay in view. City stability and the construction queue must allow an immediate airport buyout.",
            "Auch bei Verbündeten müssen Stadtzentrum und Feld sichtbar bleiben. Stabilität und Bauliste müssen den Sofortkauf des Flughafens erlauben.",
            "Incluso entre aliados, el centro y la casilla deben seguir visibles. La estabilidad y la cola de construcción deben permitir la compra inmediata del aeropuerto.",
            "Anche tra alleati, centro e casella devono restare visibili. Stabilità e coda di costruzione devono permettere l’acquisto immediato dell’aeroporto.",
            "Mesmo entre aliados, o centro e a casa devem ficar visíveis. A estabilidade e a fila de construção devem permitir a compra imediata do aeroporto.",
            "Nawet u sojusznika centrum miasta i pole muszą być widoczne. Stabilność i kolejka budowy muszą pozwalać na natychmiastowy zakup lotniska.",
            "Даже у союзника центр города и клетка должны оставаться в поле зрения. Стабильность и очередь строительства должны позволять немедленную покупку аэропорта.",
            "Müttefik olsanız bile şehir merkezi ve karo görünür kalmalı. İstikrar ve inşaat sırası, havalimanının hemen satın alınmasına izin vermeli.",
            "동맹이라도 도심과 타일이 계속 보여야 합니다. 도시 안정도와 건설 대기열이 공항을 즉시 구매할 수 있는 상태여야 합니다.",
            "即使是盟友，市中心和地块也必须保持可见。城市稳定度和建造队列须允许立即购买机场。",
            "即使是盟友，市中心與地塊也必須保持可見。城市穩定度與建造佇列須允許立即購買機場。");
        internal static string AideSite133(string hote,string ville,string motif)=>
            Tip16.Card(ville??Sites133,Hote(hote),L.F("I064"),Blocage(motif),
                L.F("TooltipTerms16"),Lignes(Conditions133)+"\n"+Sanctions,
                L.F("TooltipCost16"),Lignes(Paiement));
        internal static string Motif133(EtatSite133 etat){
            switch(etat){
                case EtatSite133.Centre:return Choix(
                    "Aucun centre-ville visible","No city centre in sight",
                    "Kein sichtbares Stadtzentrum","Ningún centro urbano visible",
                    "Nessun centro cittadino visibile","Nenhum centro urbano visível",
                    "Nie widać centrum miasta","Центров городов не видно",
                    "Görünür şehir merkezi yok","보이는 도심 없음","没有可见的市中心","沒有可見的市中心");
                case EtatSite133.Terrain:return Choix(
                    "Aucun terrain visible ne convient","No suitable tile in sight",
                    "Kein geeignetes Feld in Sicht","No hay terrenos visibles aptos",
                    "Nessuna casella visibile è idonea","Nenhuma casa visível é adequada",
                    "Brak odpowiedniego pola w zasięgu wzroku","Нет подходящих клеток в поле зрения",
                    "Uygun bir karo görünmüyor","보이는 적합한 타일 없음","没有可用的可见地块","沒有可用的可見地塊");
                case EtatSite133.Devis:return Choix(
                    "Aucun devis disponible ce tour","No quote available this turn",
                    "Diese Runde kein Angebot verfügbar","Sin presupuesto este turno",
                    "Nessun preventivo disponibile in questo turno","Sem orçamento neste turno",
                    "Brak wyceny w tej turze","В этом ходу смета недоступна",
                    "Bu tur maliyet teklifi yok","이번 턴에 견적 없음","本回合暂无报价","本回合暫無報價");
                default:return L.F("AirRead151");
            }
        }
    }

    public sealed partial class Plugin {
        readonly struct LigneSite133 {
            internal readonly ulong Cle;
            internal readonly int Hote,Centre;
            internal readonly AirPlot Devis;
            internal readonly string Ville,Motif;
            internal LigneSite133(int hote,AirPlot devis,string ville=null,string motif=null,ulong cle=0,int centre=-1){
                Hote=hote;Devis=devis;Cle=devis?.City??cle;Centre=devis?.Center??centre;Ville=ville;Motif=motif;
            }
        }
        LigneSite133[] Inventaire133(Panel p,int target,AirPlot[] choix){
            var lignes=new List<LigneSite133>();
            foreach(var lien in p.Links.Where(x=>target<0 || x.Empire==target)){
                int h=lien.Empire;
                if(!LiveContact(p,h))continue;
                int debut=lignes.Count;
                foreach(var a in choix.Where(x=>x.Host==h))lignes.Add(new LigneSite133(h,a));
                string obstacle=Civil128.Obstacle(p,h,null);
                if(obstacle==null && p.Villes133!=null){
                    foreach(var v in p.Villes133){
                        if(v.Hote!=h || choix.Any(a=>a.Host==h && a.City==v.Ville) ||
                            !AirSettlement(p,h,v.Ville,v.Centre,-1,out _))continue;
                        string nom=AirCity(p,h,v.Ville,v.Centre);
                        if(String.IsNullOrEmpty(nom))continue;
                        lignes.Add(new LigneSite133(h,null,nom,Civil128.Motif133(v.Etat),v.Ville,v.Centre));
                    }
                }
                if(lignes.Count==debut){
                    var etat=p.Villes133==null?EtatSite133.Lecture:EtatSite133.Centre;
                    lignes.Add(new LigneSite133(h,null,null,obstacle??Civil128.Motif133(etat)));
                }
            }
            // Une première ville de chaque empire avant ses autres villes.
            // Tous les devis utilisables précèdent les explications sans action.
            return lignes.GroupBy(l=>new {l.Hote,disponible=l.Devis!=null})
                .SelectMany(g=>g.Select((ligne,rang)=>new {ligne,rang}))
                .OrderByDescending(x=>x.ligne.Devis!=null).ThenBy(x=>x.rang)
                .Select(x=>x.ligne).ToArray();
        }
        bool retourVilles139d;
        bool LigneVille139d(Panel p,LigneSite133 ligne,AirChoices plots,int y,int i){
            int h=ligne.Hote;
            var a=ligne.Devis;
            string nom=ligne.Cle==0?null:AirCity(p,h,ligne.Cle,ligne.Centre);
            bool connue=!String.IsNullOrEmpty(nom);
            var etat=connue?new SituationVille139d(p,h,ligne.Cle,ligne.Centre,
                t=>InspectableAirTile(p,h,ligne.Cle,ligne.Centre,t)):default;
            bool devis=connue && a!=null;
            bool dossier=etat.Id!=0;
            var gauche=new Rect(40,y,492,51);
            var droite=new Rect(534,y,328,51);
            var tout=new Rect(40,y,822,51);
            var ouvrir=dossier && devis?gauche:tout;
            var proposer=dossier && devis?droite:tout;
            if(dossier && Tap(ouvrir,"air-ville-dossier/"+h+"/"+ligne.Cle+"/"+etat.Id)){
                int rang=cityFirst117;
                AirSheet117();retourVilles139d=true;cityFirst117=rang;
                if(etat.Projet!=null)projectId=etat.Id;else portId=etat.Id;
                gesture.Cancel();return true;
            }
            if(devis && Tap(proposer,"air-city#"+h+"#"+a.City+"#"+a.Tile+"#"+a.Cost+"#"+etat.Id)){
                airDraft=new AirportDraft(a);airShare=0;portLength="6";
                gesture.Cancel();GUI.FocusControl(null);return true;
            }
            if(Event.current.type!=EventType.Repaint)return false;
            var souris=Event.current.mousePosition;
            bool versDossier=dossier && ouvrir.Contains(souris),versDevis=devis && proposer.Contains(souris);
            if(versDossier || versDevis)Tile(versDossier?ouvrir:proposer,new Color32(109,138,169,74),4);
            if(i>0)Rule(y-2);
            RegisterName(new Rect(47,y,203,51),h,White);
            var police=plain??regular;
            string pause=Civil128.Pause139d(p,h);
            string raison=pause??ligne.Motif??L.F("AirInvalid16");
            if(connue)SiteLine115(new Rect(265,y,239,dossier?25:51),nom,police,Gold,16,12);
            if(dossier){
                SiteLine115(new Rect(265,y+25,239,24),Civil128.Etat139d(etat),police,White,14,11);
                Text(505,y,25,51,"›",Gold,21);
            }
            if(devis){
                Icon(2,new Rect(542,y+3,20,20),Gold);
                Legend(new Rect(569,y,242,25),L.F("AirCost16",Units(a.Cost)),police,White,15,.3f,TextAnchor.MiddleRight,12);
                bool moyens=SituationVille139d.Financable(p,a);
                Legend(new Rect(541,y+25,270,24),moyens?Civil128.Terrains133+"   "+Units(plots.Terrains133(a)):L.F("H010"),
                    regular,moyens?Quiet:Rust,13,.3f,TextAnchor.MiddleRight,11);
                Text(822,y,28,51,"›",Gold,21);
                if(versDevis && String.IsNullOrEmpty(helpText))
                    Help(proposer,Civil128.Devis(Person(p,a.Guest),Person(p,h),nom,
                        new AirTerms116(a.Cost,0,6),AirExtras(a.Supply),p.Turn,
                        motif:AirportList.CanPayRent(p,a.Cost)?null:moyens?L.F("AirFunds96"):L.F("H010"),
                        trajet:Civil128.Trajet(p,a)));
            }else{
                var zone=connue?new Rect(540,y,308,51):new Rect(265,y,583,51);
                Legend(zone,raison,regular,Quiet,14,.32f,TextAnchor.MiddleLeft,11);
                if(!dossier && tout.Contains(souris) && String.IsNullOrEmpty(helpText))
                    Help(tout,Civil128.AideSite133(Person(p,h),nom,raison));
            }
            if(versDossier && String.IsNullOrEmpty(helpText))
                Help(ouvrir,etat.Projet!=null?AirProjectHint(p,etat.Projet):AideAccord40(p,etat.Accord));
            return false;
        }
    }
}
