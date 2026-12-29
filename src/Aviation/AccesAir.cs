using System;
using System.Linq;
using static Concert.LibelleGarantie31;

namespace Concert {
    interface ITechnologie35 {
        bool? Maitrise35(int empire,bool militaire);
    }
    sealed partial class Panel {
        internal bool? Civil35,Militaire35,Pacifique35,Escadrille35;
        internal int CibleProjet35=-2;
    }
    // Une flèche ouvre un dossier visible ou un choix effectivement disponible.
    // Les décisions sont ensuite revalidées dans la simulation comme pour les IA.
    readonly struct AccesAir35 {
        internal readonly bool Actif;
        internal readonly string Note;
        AccesAir35(string note,bool actif=false){Note=note;Actif=actif;}
        static string Inconnu=>L.F("AirRead151");
        static string Technologie=>Choix(
            "Technologie de l’aérodrome militaire requise","Military airfield technology required",
            "Technologie für Militärflugplätze erforderlich","Se requiere tecnología de aeródromos militares",
            "Richiesta tecnologia per aeroporti militari","Necessária tecnologia de aeródromos militares",
            "Wymagana technologia lotnisk wojskowych","Нужна технология военных аэродромов",
            "Askerî havaalanı teknolojisi gerekli","군용 비행장 기술 필요","需要军用机场技术","需要軍用機場技術");
        static string Escadrille=>Choix(
            "Escadrille requise sur un aérodrome national","Squadron required at a domestic airfield",
            "Staffel auf eigenem Flugplatz erforderlich","Se necesita una escuadrilla en un aeródromo propio",
            "Serve una squadriglia su un proprio aeroporto militare","É preciso um esquadrão em aeródromo próprio",
            "Potrzebna eskadra na własnym lotnisku","Нужна эскадрилья на своём аэродроме",
            "Kendi havaalanında bir filo gerekli","자국 비행장에 비행대 필요","需要驻扎在本国机场的飞行中队","需要駐紮在本國機場的飛行中隊");
        static string SansTrajet=>Choix(
            "Aucun trajet militaire disponible","No military route available","Keine militärische Flugroute verfügbar",
            "No hay rutas militares disponibles","Nessuna rotta militare disponibile","Nenhuma rota militar disponível",
            "Brak dostępnej trasy wojskowej","Нет доступных военных маршрутов","Uygun askerî rota yok",
            "이용 가능한 군용 항로 없음","暂无可用的军用航线","暫無可用的軍用航線");
        internal static string SansDevis=>Choix(
            "Aucun devis militaire disponible","No military construction quote available",
            "Kein Angebot für einen Militärflugplatz verfügbar","No hay presupuestos para aeródromos militares",
            "Nessun preventivo per aeroporti militari","Nenhum orçamento para aeródromos militares",
            "Brak wyceny budowy lotniska wojskowego","Нет сметы на строительство военного аэродрома",
            "Askerî havaalanı için teklif yok","군용 비행장 건설 견적 없음","暂无军用机场建设报价","暫無軍用機場建設報價");
        static string Blocage(Panel p,int cible){
            if(!p.Pacifique35.HasValue)return Inconnu;
            if(p.Pacifique35.Value)return Choix(
                "Indisponible en mode pacifique","Unavailable in peaceful mode","Im friedlichen Modus nicht verfügbar",
                "No disponible en modo pacífico","Non disponibile in modalità pacifica","Indisponível no modo pacífico",
                "Niedostępne w trybie pokojowym","Недоступно в мирном режиме","Barışçıl modda kullanılamaz",
                "평화 모드에서는 이용 불가","和平模式下不可用","和平模式下無法使用");
            // Seules les signatures et relations déjà publiées au siège justifient un motif précis.
            if(cible>=0 && p.Links.Any(x=>x.Empire==cible)){
                if(p.Links.Any(x=>x.Empire==cible && x.Relation==7))return L.F("RelWar");
                if(p.Sessions.Any(h=>h.Reader==p.Who && h.Level>0 && h.Closing<=p.Turn && p.Turn<h.Until &&
                    (h.Target==cible && h.Bound || h.Target==p.Who && h.Parties.Contains(cible))))
                    return Choix("Accord bloqué par les sanctions du Congrès","Agreement blocked by Congress sanctions",
                        "Abkommen durch Kongresssanktionen blockiert","Acuerdo bloqueado por sanciones del Congreso",
                        "Accordo bloccato dalle sanzioni del Congresso","Acordo bloqueado por sanções do Congresso",
                        "Sankcje Kongresu blokują umowę","Санкции Конгресса блокируют соглашение",
                        "Kongre yaptırımları anlaşmayı engelliyor","의회 제재로 협정 불가","大会制裁阻止了协议","大會制裁阻止了協議");
            }
            return p.MotifMilitaire34(cible);
        }
        static bool Site(Panel p,int cible,AirPlot x,Func<AirPlot,bool> visible)=>
            x!=null && x.Guest==p.Who && x.Host!=p.Who && (cible<0 || x.Host==cible) &&
            x.ValidQuote && x.Valid && x.Skilled && x.Visible && visible(x);
        internal static AccesAir35 Civil(Panel p,int cible,Func<AirPlot,bool> visible){
            if(!p.AirRead || !p.Civil35.HasValue)return new AccesAir35(Inconnu);
            if(!p.AirSkilled || !p.Civil35.Value)return new AccesAir35(L.F("AirSkill16"));
            bool choix=p.AirPlots.Any(x=>Site(p,cible,x,visible));
            return new AccesAir35(L.F(choix?"AirTransit16":"AirNone16"),choix);
        }
        internal static AccesAir35 Escale(Panel p,int cible){
            var dossier=p.Escales122.FirstOrDefault(x=>FicheEscale122.Visible(p,x,cible));
            if(dossier!=null)return new AccesAir35(EscaleTexte122.Etat(dossier,p.Who),true);
            string raison=Blocage(p,cible);
            if(raison!=null)return new AccesAir35(raison);
            var carte=p.Carte122;
            if(carte==null || carte.Cible!=cible || !p.Escadrille35.HasValue)return new AccesAir35(Inconnu);
            if(!carte.Compatible)return new AccesAir35(EscaleTexte122.Incompatible);
            if(!p.Escadrille35.Value)return new AccesAir35(Escadrille);
            bool choix=carte.Trajets.Any(d=>d.Visiteur==p.Who && d.Hote!=p.Who && d.Debut==p.Turn &&
                (cible<0 || d.Hote==cible));
            return new AccesAir35(choix?EscaleTexte122.Existant:(Pistes39.Note(p.Trajet39)??SansTrajet),choix);
        }
        internal static AccesAir35 Chantier(Panel p,int cible,Func<AirPlot,bool> visible){
            if(p.Projets29.Any(x=>(x.Guest==p.Who || x.Host==p.Who) && (cible<0 || x.Partner(p.Who)==cible)))
                return new AccesAir35(L.F("F099"),true);
            string raison=Blocage(p,cible);
            if(raison!=null)return new AccesAir35(raison);
            if(!p.Projets29Lus || p.CibleProjet35!=cible)return new AccesAir35(Inconnu);
            if(!p.Militaire35.HasValue)return new AccesAir35(p.LecturePlan39?Pistes39.Note(Motif39.Plan):Inconnu);
            if(!p.Militaire35.Value)return new AccesAir35(Technologie);
            bool choix=p.Sites29.Any(x=>Site(p,cible,x,visible));
            return new AccesAir35(choix?ProjetTexte29.Note:(p.LecturePlan39?Pistes39.Note(Motif39.Devis):SansDevis),choix);
        }
    }
}
namespace ConcertStopovers.Natif {
    internal static partial class Liaison {
        // Un visiteur immobilise la piste, sans fournir d’escadrille au pays hôte.
        internal static bool? EscadrilleLocale35(Site122[] sites){
            if(sites.Any(x=>x.Groupe!=0 && x.Nationale35==true))return true;
            if(sites.Any(x=>x.Groupe!=0 && !x.Nationale35.HasValue))return null;
            return false;
        }
    }
}
