using System;
using System.Linq;
using static Concert.Tip16;

namespace Concert {
    // Ces fiches utilisent seulement la projection publique du siège et le devis affiché.
    static partial class Civil128 {
        static string Lignes(string texte)=>texte.Replace(". ",".\n").Replace("。","。\n").TrimEnd();
        static string Nombre(long montant)=>Strong(Layout.Integer(montant));
        static string Hote(string nom)=>String.IsNullOrEmpty(nom)?null:L.F("OilHost")+"   "+Second37(nom);
        static string Blocage(string motif)=>String.IsNullOrEmpty(motif)?null:Gold(motif);
        static string Partage=>L.F("AirShare116")+"   "+Strong("0 %"+Entre+"90 %");
        internal static string Rubrique=>Card(Civil126.Titre,Passagers133,EscaleTexte122.Civil,Ouverture,Louer,Tarif);
        internal static string Dossiers(int nombre)=>Card(L.F("Dockets",nombre),nombre==0?Civil126.Vide:Passagers133,
            L.F("AirTransit16"),Ouverture,Louer,Tarif);

        // Le siège ne peut pas distinguer une piste masquée d'une piste déjà utilisée.
        internal static string Obstacle(Panel p,int cible,string repli){
            if(cible<0 || !p.Links.Any(x=>x.Empire==cible))return repli;
            if(p.Links.Any(x=>x.Empire==cible && x.Relation==7))return L.F("F043");
            int fin=p.Sessions.Where(h=>h.Reader==p.Who && h.Level>=2 && h.Closing<=p.Turn && p.Turn<h.Until &&
                (h.Bound && h.Target==cible || h.Target==p.Who && h.Parties.Contains(cible)))
                .Select(h=>h.Until).DefaultIfEmpty(0).Max();
            return fin==0?repli:L.F("LbCongress")+"   "+L.F("H145",fin-1);
        }
        internal static string Motif(Panel p,int cible,AccesAir35 acces){
            if(acces.Actif)return null;
            if(!p.AirRead || p.Civil35!=true || !p.AirSkilled)return acces.Note;
            return Obstacle(p,cible,acces.Note);
        }
        internal static string MotifLocation(Panel p,int cible,int nombre)=>
            nombre>0?null:!p.AirRead?L.F("AirRead151"):!p.HasHome?L.F("AirHome151"):
            Obstacle(p,cible,L.F(cible<0?"EmptyPort15":"AirPartner151"));

        internal static string Financement(string hote,string motif,string titre=null){
            string technique=L.F("AirSkill16");
            string requis=(motif==technique?"":technique+"\n")+Lignes(Chantier)+"\n"+Sanctions;
            return Card(titre??EscaleTexte122.Civil,Hote(hote),
                L.F("I064"),Blocage(motif),L.F("TooltipTerms16"),requis,
                L.F("TooltipCost16"),Partage+"\n"+Lignes(Paiement),
                L.F("TooltipEffect16"),L.F("AirTransit16")+"   "+Gold(Duree)+"\n"+Lignes(Ouverture));
        }
        internal static string ConditionsLocation=>L.Code=="fr-FR"?
            "Les deux empires doivent être en paix et disposer chacun d’un aéroport en service. La piste de l’hôte doit être visible et vous ne devez pas déjà y avoir un accès complet. "+Sanctions:L.F("AirHint151");
        internal static string Location(string hote,string motif,string lieu=null){
            string nom=Hote(hote);
            if(!String.IsNullOrEmpty(lieu) && lieu!=hote)nom+="\n"+lieu;
            return Card(Louer,nom,L.F("I064"),Blocage(motif),
                L.F("TooltipTerms16"),Lignes(ConditionsLocation),
                L.F("TooltipCost16"),Gold(PlageLoyer)+"\n"+Lignes(Tarif),
                L.F("TooltipEffect16"),Strong(Duree)+"\n"+Lignes(L.F("Shared15")));
        }
        static string Reponse(string qui,int fin)=>fin<0?null:
            L.F("AwaitReply116",qui)+"\n"+Gold(L.F("H145",fin));
        static string Dates(PortDeal a)=>Strong(L.F("OilRange",a.Start,a.Until-1))+
            (a.Available?"":"\n"+Gold(L.F("H047")));
        static string Lieu(string lieu,string hote)=>String.IsNullOrEmpty(lieu) || lieu==hote?"":lieu+"\n";
        internal static string Role(int pret,int loyer)=>pret==0 && loyer>0?Civil126.Payeur:L.F("RelPower");
        internal static string Bail(string visiteur,string hote,string lieu,int loyer,int tours,int pret,
            PortDeal accord=null,string blocage=null,bool saisieValide=true){
            bool valide=saisieValide && tours>=2 && tours<=30 && (pret>0 || loyer>=0 && loyer<=100000);
            string roles=Lieu(lieu,hote)+Role(pret,loyer)+"   "+First37(visiteur)+"\n"+Hote(hote);
            string cout=pret>0?L.F("H049",pret)+"\n"+L.F("PortLoan15"):!valide?null:
                L.F("Rent15")+"   "+Nombre(loyer)+" × "+L.F("RelRates",tours)+"\n"+
                L.F("Cap15",Gold(Layout.Integer((long)loyer*tours)));
            if(accord!=null && accord.Paid>0)cout+="\n"+L.F("H012",Nombre((long)loyer*accord.Paid));
            string duree=accord!=null && accord.Start>=0?Dates(accord):valide?Strong(L.F("RelRates",tours)):null;
            return Card(Louer,roles,L.F("I064"),Blocage(blocage),
                L.F("C021"),accord!=null && accord.Start<0?Reponse(Second37(hote),accord.Until-1):null,
                L.F("TooltipCost16"),cout,L.F("B026"),duree,
                L.F("TooltipEffect16"),Lignes(L.F("Shared15"))+"\n"+Passagers133);
        }
        internal static string Devis(string constructeur,string hote,string lieu,AirTerms116 termes,string apports,
            int tour,int limite=-1,string repondant=null,PortDeal accord=null,string titre=null,string motif=null,string trajet=null){
            string ligne(string role,string nom,int part,int somme)=>L.F(role)+"   "+nom+
                (termes.Cost>0?"   "+Nombre(somme)+" ("+part+" %)":"");
            string noms=Lieu(lieu,hote)+ligne("AirBuilder116",First37(constructeur),100-termes.HostPercent,termes.GuestCost)+
                "\n"+ligne("OilHost",Second37(hote),termes.HostPercent,termes.HostCost);
            string cout=termes.Cost>0?L.F("AirCost16",Gold(Layout.Integer(termes.Cost))):null;
            if(!String.IsNullOrEmpty(apports))cout+="\n"+L.F("AirBuilder116")+"   "+apports.Replace("    ","\n");
            int fin=termes.Last(tour);
            string duree=accord!=null?Dates(accord):fin<0?Duree:
                Strong(L.F("RelRates",termes.Duration))+"\n"+L.F("AirDate116",Gold(fin.ToString()));
            return Card(titre??L.F(accord==null?"AirProject16":"AirTransit16"),noms,
                L.F("I064"),Blocage(motif),L.F("C021"),Reponse(repondant,limite),
                L.F("TooltipCost16"),cout,L.F("B026"),duree,
                L.F("TooltipEffect16"),Lignes(Ouverture)+"\n"+Passagers133+(String.IsNullOrEmpty(trajet)?"":"\n"+trajet));
        }
        internal static string Trajet(Panel p,AirPlot a){
            if(!p.AirRead || a==null || !a.Visible || !a.Valid || a.Guest!=p.Who || a.Host==p.Who)return null;
            string distance=p.HasHome && a.Distance>0?L.F("AirRange94",Layout.Integer(a.Distance)):"";
            string cle=a.ShortFuel?"AirFuel95":a.GeneralAccess?"AirGeneral95":
                p.HasHome && a.Distance>0 && a.Distance<8?"AirClose95":null;
            return cle==null?distance:(distance==""?"":distance+"\n")+L.F(cle);
        }
    }
}
