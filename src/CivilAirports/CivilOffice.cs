using System;
using System.Linq;
using UnityEngine;
using static Concert.LibelleGarantie31;

namespace Concert {
    static class Civil126 {
        internal static string Titre=>Choix("Aéroports civils","Civil airports","Zivilflughäfen","Aeropuertos civiles",
            "Aeroporti civili","Aeroportos civis","Lotniska cywilne","Гражданские аэропорты",
            "Sivil havaalanları","민간 공항","民用机场","民用機場");
        internal static string Vide=>Choix("Aucun accord aérien en cours","No current air agreements",
            "Keine laufenden Luftfahrtabkommen","Sin acuerdos aéreos vigentes","Nessun accordo aereo in corso",
            "Nenhum acordo aéreo em vigor","Brak aktywnych umów lotniczych","Нет действующих авиасоглашений",
            "Yürürlükte hava anlaşması yok","진행 중인 항공 협정 없음","暂无生效的航空协议","暫無生效的航空協議");
        internal static string Propriete=>Choix(
            "L’hôte garde l’aéroport. Votre transit commence à l’ouverture.",
            "The host owns the airport. Your transit starts when it opens.",
            "Der Gastgeber behält den Flughafen. Euer Transit beginnt bei Eröffnung.",
            "El anfitrión conserva el aeropuerto. Tu tránsito empieza en la apertura.",
            "L’ospite mantiene l’aeroporto. Il transito inizia all’apertura.",
            "O anfitrião fica com o aeroporto. Seu trânsito começa na abertura.",
            "Port należy do gospodarza. Tranzyt rozpoczyna się w dniu otwarcia.",
            "Аэропорт останется у владельца территории. Транзит начнётся с открытия.",
            "Havalimanı ev sahibinde kalır. Geçiş hakkınız açılışta başlar.",
            "공항은 유치국이 소유합니다. 개항 시 통행이 시작됩니다.",
            "机场归东道国所有，启用后您即可通行。","機場歸地主國所有，啟用後您即可通行。");
        internal static string Suivi=>Choix("Suivi militaire","Military records","Militärakten","Expedientes militares",
            "Registro militare","Registro militar","Akta wojskowe","Военные дела","Askerî kayıtlar","군사 기록","军事档案","軍事檔案");
        internal static string Arret=>Choix("Les nouveaux accords militaires sont suspendus.",
            "New military agreements are suspended.","Neue Militärabkommen sind ausgesetzt.",
            "Se han suspendido los nuevos acuerdos militares.","I nuovi accordi militari sono sospesi.",
            "Novos acordos militares estão suspensos.","Nowe umowy wojskowe są wstrzymane.",
            "Заключение новых военных соглашений приостановлено.","Yeni askerî anlaşmalar askıya alındı.",
            "신규 군사 협정 체결이 중단되었습니다.","暂停签订新的军事协议。","暫停簽訂新的軍事協議。");
        internal static string Payeur=>LibelleGarantie31.Choix("Payeur","Payer","Zahler","Pagador","Pagante","Pagador","Płatnik","Плательщик","Ödeyen","지불자","付款方","付款方");
        internal static string Role(PortDeal a,int who)=>L.T("Vous")+"   "+
            (who==a.Host?L.F("OilHost"):a.Project>0?L.F("AirBuilder116"):a.Rent>0?Payeur:L.F("RelPower"));
        internal static PortDeal Signe(Panel p,Order o){
            if(o==null || o.Id<=0 || p.Turn!=o.Turn || p.Generation!=o.Generation || p.Who!=o.Who ||
                o.Action!=Act.SignPort && o.Action!=Act.AcceptAirport)return null;
            return Array.Find(p.AccessDeals,a=>a.Start==o.Turn && a.Current(p.Turn) && a.Tile==o.ExpectedTile &&
                (a.Guest==p.Who || a.Host==p.Who) && a.Partner(p.Who)==o.Other &&
                (o.Action==Act.SignPort?a.Id==o.Id && a.Key==o.AirKey && a.Project==0 && a.Host==p.Who:
                    a.Project==o.Id && a.Duration==o.Periods));
        }
        internal static string Loyer(PortDeal a,int who)=>
            (who==a.Host?"+":"−")+Layout.Integer(a.Rent)+"   "+L.F("Daily15");
    }
    public sealed partial class Plugin {
        int hote126,case126;
        bool suivi126;
        static bool Anciens126(Panel p,int cible)=>
            p.Escales122.Any(x=>x.Phase!=ConcertStopovers.Natif.Phase.Fini && FicheEscale122.Visible(p,x,cible)) ||
            p.Projets29.Any(x=>cible<0 || x.Partner(p.Who)==cible);

        // Seuls les dossiers qui existaient déjà sont proposés, à part du civil.
        void AnciensBureau126(Panel p,int cible){
            var vols=p.Escales122.Where(x=>x.Phase!=ConcertStopovers.Natif.Phase.Fini && FicheEscale122.Visible(p,x,cible)).ToArray();
            var pistes=p.Projets29.Where(x=>cible<0 || x.Partner(p.Who)==cible).ToArray();
            int total=vols.Length+pistes.Length;
            if(total==0){MineList(2);return;}
            SiteLine115(new Rect(45,180,808,35),Civil126.Suivi,roman??medium??regular,White,21,15);
            SiteLine115(new Rect(45,216,808,33),Civil126.Arret,plain??regular,Gold,15,12);
            portFirst=ScrollRows(portFirst,total,4,new Rect(35,264,840,220));
            for(int i=0;i<4 && i+portFirst<total;i++){
                int k=i+portFirst, y=266+55*i;
                var vol=k<vols.Length?vols[k]:null;
                var piste=vol==null?pistes[k-vols.Length]:null;
                var ligne=new Rect(40,y,822,51);
                if(Tap(ligne,vol==null?"old-project/"+piste.Id:"old-flight/"+vol.Numero)){
                    if(vol==null)OuvrirProjet29(p,Array.IndexOf(p.Projets29,piste));
                    else{OuvrirEscale122(p);escale122.Ouvert=vol.Numero;}
                    suivi126=true;return;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                if(ligne.Contains(Event.current.mousePosition))Tile(ligne,new Color32(109,138,169,74),4);
                if(i>0)Rule(y-2);
                int autre=vol==null?piste.Partner(p.Who):FicheEscale122.Autre(vol.Offre,p.Who);
                TwinName(autre,47,y+1,332,vol==null?ProjetTexte29.Titre:EscaleTexte122.Titre,false,32);
                string lieu=vol==null?VilleProjet29(p,piste):Place108(p,vol.Offre.Hote,vol.Offre.Accueil);
                string etat=vol!=null?EscaleTexte122.Etat(vol,p.Who):piste.Pending(p.Turn)?
                    LastTurn(p,piste.Opened+2):piste.Signed>=0 && piste.End<0?ProjetTexte29.Livre:L.F("AirClosed16");
                SiteLine115(new Rect(396,y,410,25),lieu,plain??regular,White,16,12);
                SiteLine115(new Rect(396,y+25,410,24),etat,regular,Gold,14,12);
                Text(822,y,28,51,"›",Gold,21);
            }
        }
    }
}
