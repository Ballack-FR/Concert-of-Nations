using ConcertStopovers.Natif;
using static Concert.Tip16;
using static Concert.LibelleGarantie31;

namespace Concert {
    // Ces cartes ne lisent que les valeurs de l’écran ou le brouillon en cours.
    static class Contenu36 {
        static string Nombre(long montant)=>Strong(Layout.Integer(montant));
        static string Nom(string nom,bool premier)=>string.IsNullOrWhiteSpace(nom)?"":premier?First37(nom):Second37(nom);
        static string Partie(string role,string nom,bool premier,int part,long valeur)=>
            L.F(role)+(string.IsNullOrWhiteSpace(nom)?"":" "+Nom(nom,premier))+"  "+Nombre(valeur)+" ("+part+" %)";
        static string Trajet(string visiteur,string hote){
            string a=Nom(visiteur,true),b=Nom(hote,false);
            if(a=="")return b;
            if(b=="")return a;
            string role=Choix("Visiteur","Visitor","Gast","Visitante","Ospite","Visitante",
                "Gość","Гость","Konuk","방문국","来访方","訪客");
            return role+" "+a+"\n"+L.F("OilHost")+" "+b;
        }
        // Ne pas découper les noms fournis par le jeu.
        static string Phrases(string texte)=>texte.Replace(". ",".\n").Replace("。","。\n").TrimEnd();
        static string Duree(int tours)=>Strong(L.F("RelRates",tours));
        static string Plage=>L.F("C062")+"  "+Gold("2–30");

        internal static string Mine(string exploitant,string hote,int cout,int taux,int quantite,int tours,int part){
            if(tours<2 || tours>60 || taux<0 || taux>100000 || quantite<1 || part<25 || part>100 || part%25!=0)
                return Card(L.F("D019"),L.F("D023"));
            long total=quantite*(long)tours,extrait=Terms.OperatorUnits(total,part);
            string production=Choix("Production","Output","Produktion","Producción","Produzione","Produção",
                "Produkcja","Добыча","Üretim","생산량","产量","產量");
            string bilan=production+"  "+quantite+" × "+Duree(tours)+" = "+Nombre(total)+"\n"+
                Partie("OilOperator",exploitant,true,part,extrait)+"\n"+Partie("OilHost",hote,false,100-part,total-extrait);
            if(total*part%100!=0)bilan+="\n"+L.F("D044");
            string limites=L.F("BuildCap",Nombre(cout+(long)taux),Gold(Layout.Integer(cout+taux*(long)tours)))
                .Replace("    /    ","\n").Replace("    "," ");
            return Card(L.F("VExpected"),bilan,L.F("TooltipCost16"),
                L.F("H021",Nombre(cout))+"\n"+L.F("D019")+"  "+Nombre(taux)+"\n"+limites+"\n"+Phrases(L.F("D022")));
        }

        internal static string Devis(string constructeur,string hote,int cout,int pourcent,string extras,bool militaire){
            int part=AirProject.Share(cout,pourcent);
            string details=L.F("AirCost16",Gold(Layout.Integer(cout)))+"\n"+
                Partie("AirBuilder116",constructeur,true,100-pourcent,cout-part);
            if(!string.IsNullOrWhiteSpace(extras))details+="\n"+extras.Trim().Replace("    ","\n");
            details+="\n"+Partie("OilHost",hote,false,pourcent,part);
            string effet=militaire?ProjetTexte29.Note:Choix(
                "Transit dès l’ouverture. L’hôte garde l’aéroport, sans la technologie.",
                "Transit starts on opening. The host keeps the airport but gains no technology.",
                "Transit ab Eröffnung. Der Gastgeber behält den Flughafen, erhält aber keine Technologie.",
                "Tránsito desde la apertura. El anfitrión conserva el aeropuerto sin recibir la tecnología.",
                "Transito dall’apertura. Il paese ospitante conserva l’aeroporto senza ricevere la tecnologia.",
                "Trânsito desde a abertura. O anfitrião mantém o aeroporto sem receber a tecnologia.",
                "Tranzyt od otwarcia. Gospodarz zachowuje lotnisko bez przejęcia technologii.",
                "Транзит с открытия. Аэропорт остаётся у хозяина без передачи технологии.",
                "Açılıştan itibaren geçiş. Havalimanı ev sahibinde kalır, teknoloji aktarılmaz.",
                "개항과 동시에 통행 가능. 유치국은 공항을 소유하지만 기술은 이전되지 않습니다.",
                "启用后即可通行。东道国保留机场，但不会获得相关科技。","啟用後即可通行。地主國保留機場，但不會獲得相關科技。");
            return Card(militaire?ProjetTexte29.Titre:L.F("AirProject16"),details,L.F("TooltipEffect16"),Phrases(effet));
        }

        internal static string Transit(int tours,int dernier,bool livre){
            string dates=tours<2 || tours>30 || dernier<0?Plage:
                Duree(tours)+"\n"+L.F(livre?"AirEnd16":"AirDate116",Gold(dernier.ToString()));
            return Card(L.F("Ports15"),dates,L.F("TooltipTerms16"),Phrases(L.F("AirScope94")));
        }

        internal static string Location(string visiteur,string hote,int loyer,int tours,int pret,int payes=0){
            if(tours<2 || tours>30 || pret==0 && (loyer<0 || loyer>100000))return Card(L.F("Rent15"),Plage+"\n"+Phrases(L.F("PortNeed15")));
            string trajet=Trajet(visiteur,hote);
            if(trajet!="")trajet+="\n";
            if(pret>0)return Card(L.F("H049",pret),trajet+Duree(tours),L.F("TooltipEffect16"),Phrases(L.F("PortLoan15")));
            string montant=L.F("Cap15",Gold(Layout.Integer((long)loyer*tours)));
            if(payes>0)montant+="\n"+L.F("H012",Nombre((long)loyer*payes));
            return Card(L.F("Rent15"),trajet+Nombre(loyer)+" × "+Duree(tours)+"\n"+montant,
                L.F("TooltipTerms16"),Phrases(L.F(loyer==0?"AirScope94":"RelPaused")));
        }

        internal static string Escale(string visiteur,string hote,Demande offre){
            string trajet=Trajet(visiteur,hote);
            if(trajet!="")trajet+="\n";
            long tours=offre==null?0:offre.Fin-(long)offre.Debut+1;
            string dates=tours<2 || tours>30?Plage:Duree((int)tours)+"\n"+
                L.F("OilRange",Strong(offre.Debut.ToString()),Gold(offre.Fin.ToString()));
            return Card(EscaleTexte122.Titre,trajet+dates,L.F("TooltipEffect16"),Phrases(EscaleTexte122.Regle));
        }
    }
}
