using System;
using System.Collections.Generic;
using System.Text;
using static Concert.Tip16;
namespace Concert {
    // Ces aides ne décident ni de l'admissibilité ni du résultat d'un ordre.
    static class Aides128 {
        static string Conditions=>L.F("TooltipTerms16");
        static string Effets=>L.F("TooltipEffect16");
        static string Cout=>L.F("TooltipCost16");

        // Chiffres des règles localisées uniquement. Un nom ou une saisie n'entre jamais ici.
        internal static string Regle(string key)=>Chiffres(L.F(key));
        internal static string Chiffres(string texte){
            int i=0;
            while(i<texte.Length && !Char.IsDigit(texte[i]))i++;
            if(i==texte.Length)return texte;
            var b=new StringBuilder(texte.Length+10);
            b.Append(texte,0,i);
            while(i<texte.Length){
                if(!Char.IsDigit(texte[i])){b.Append(texte[i++]);continue;}
                int debut=i++;
                while(i<texte.Length){
                    char c=texte[i];
                    if(Char.IsDigit(c)){i++;continue;}
                    if(i+1<texte.Length && (c==',' || c=='.' || Char.IsWhiteSpace(c)) && Char.IsDigit(texte[i+1])){i++;continue;}
                    if(Char.IsWhiteSpace(c) && i+1<texte.Length && texte[i+1]=='%')i++;
                    if(texte[i]=='%')i++;
                    break;
                }
                b.Append(Gold(texte.Substring(debut,i-debut)));
            }
            return b.ToString();
        }

        internal static string Empire(string texte){
            int pos=texte.IndexOf('\n');
            return pos<0?Card(texte,null):Card(texte.Substring(0,pos),Strong(texte.Substring(pos+1)));
        }
        internal static string Seuil=>L.Code=="fr-FR"?"Aide d’urgence dès l’ère industrielle avec 2 membres actifs":Layout.Label(L.F("VFundDoor"));
        internal static string Solde(bool recu,string montant){
            if(L.Code=="fr-FR")return "Prêt soldé avec "+montant+(recu?" d’intérêts perçus":" d’intérêts versés");
            return Layout.Label(L.F(recu?"Received109":"Paid109",montant));
        }
        internal static string Rejet=>L.Code=="fr-FR"?"Action refusée":L.F("I062");
        internal static string Accuse=>L.Code=="fr-FR"?"Décision enregistrée":Layout.Label(L.F("A046"));
        // Libellés de la vue seulement. Le calcul du plafond est fourni par le Fonds.
        internal static string Fonds(string key,params object[] values){
            if(L.Code!="fr-FR")return Layout.Label(L.F(key,values));
            string format;
            switch(key){
                case "FundPair117":return "À deux, seul un prêt d’urgence est possible avec l’accord de l’autre membre.";
                case "FundSuggested118":format="Montant conseillé   {0}";break;
                case "FundCompare118":format="Demande   {0}    Plafond   {1}    Soumis au vote   {2}";break;
                case "FundBounds118":
                    format="Le montant le plus bas détermine le plafond.\nRéserves disponibles   {0}\nDeux fois votre part   {1}\nCinq fois votre capacité de remboursement   {2}\nMaximum   {3}";break;
                case "FundCapital118":
                    format="Plafond lié au capital actif   {1} ({0} %, minimum 100)\nDeux membres actifs   15 %\nTrois ou quatre membres   20 %\nCinq membres ou plus   25 %";break;
                default:return L.F(key,values);
            }
            return String.Format(L.Culture,format,values);
        }
        internal static string Groupe(int i,string title){
            // Les rubriques suivent les options de la partie. Les emprunts publics ne sont plus proposés.
            var fiches=new List<string>();
            foreach(int k in Lobbies.Groups[i]){
                if(!VisiblePages109.Tab(k))continue;
                fiches.Add(k==12?Civil126.Titre:L.T(Lobbies.Pages[k]));
                string key=k==0?"NavGrants96":k==1?"NavAid96":k==2?"NavReceipts96":k==3?"NavJournal96":
                    k==6?(Rules109.Enabled(Modules109.Credit)?"NavProposal96":"NavPortfolio96"):
                    k==9?"LbTradeHint":k==10?"LbMinesHint":"LbAirHint";
                fiches.Add(L.F(key));
            }
            return fiches.Count==0?"":Card(title,"",fiches.ToArray());
        }
        internal static string Gisement(string title){
            var blocs=L.F("D014").Split(new[]{"\n\n"},StringSplitOptions.RemoveEmptyEntries);
            string paiement=L.Code=="fr-FR"?"L’exploitant paie les travaux à la seconde signature.":L.F("D025");
            return Card(title,"",Conditions,blocs[0],Cout,paiement+"\n"+Strong(L.F("D022")),
                Effets,blocs.Length>1?blocs[1]:null);
        }
        internal static string Pacte(string title)=>Card(title,"",Conditions,L.F("C008"),
            Effets,L.F("VProtect")+"\n"+L.F("C013"));
        internal static string Mission(string title,string details,bool available,int cost,int points){
            if(!available)return Card(title,details);
            return Card(title,details,Cout,L.F("RelAlone")+"\n"+
                Layout.Integer(points)+" × "+Layout.Integer(cost)+" = "+Gold(Layout.Integer((long)points*cost)));
        }
        internal static string Congres(bool crise)=>Card(L.F("A016"),"",Conditions,Regle("CallHint151"),
            L.F("E047"),crise?L.F("RulingIntro15"):"");
        internal static string Interets()=>Card(L.F("VInterest"),L.F("LoanInterest"),
            L.F("B003"),Regle("F053"));
        internal static string Prevision(string next,string interest)=>Card(L.F("VExpected"),
            L.F("VNext")+"  "+Gold(next)+"\n"+L.F("VInterest")+"  "+Strong(interest),
            L.F("B003"),L.F("LoanCost"));
        internal static string Echeances()=>Card(L.F("B003"),L.F("LoanCost"),Conditions,L.F("B010"));
        internal static string Impayes()=>Card(L.F("B003"),L.F("B010"),
            Effets,L.F("RecoveryTip103"));
        internal static string Mesure(string dates,string effect)=>Card(L.F("LbTrade"),
            effect,L.F("C062"),(String.IsNullOrEmpty(dates)?"":Gold(dates)+"\n")+Regle("C067"));
        internal static string Duree()=>Card(L.F("C062"),Regle("C067"));
        internal static string Tranches(string title)=>Card(title,L.F("PoolJoin"),L.F("BMShare"),
            Regle("FundLimits103"),L.F("A016"),L.F("FundFreeze103"));
    }
}
