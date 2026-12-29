using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Concert {
    // All values are read from the player's own message. A language model may only suggest a topic.
    enum Intent { Unknown, Give, Ask, Loan, Borrow, Grace, Pact, Call, Funds, Lessons, Research, Mine, Boycott, Influence, Doctrine, Balance, Reasons, Welcome }
    static class French {
        internal const int Maximum=150;
        static readonly Regex extra=new Regex(@"[^a-z0-9 %°]");
        static readonly Regex whitespace=new Regex(@" +");
        static readonly Regex values=new Regex("[0-9]+");
        internal static string Clean(string raw){
            if(String.IsNullOrWhiteSpace(raw) || raw.Length>Maximum || raw.Any(c=>char.IsControl(c) || char.IsSurrogate(c)))return "";
            string s=raw.ToLowerInvariant().Trim().TrimEnd(' ','!','?','.').Replace('’','\'');
            // Hyphens in words are allowed, signed and decimal figures are not.
            if(Regex.IsMatch(s,@"[0-9][,.][0-9]|[-−+]\s*[0-9]|[0-9]\s*[-−+]|[/;:{}=<>\x5C#]|[0-9]\s+[0-9]"))return "";
            var clean=new StringBuilder();
            foreach(char c in s.Normalize(NormalizationForm.FormD)){
                // Known names are resolved before this step. Do not erase the
                // letters of an unknown name and leave a valid-looking seat.
                if(c>127 && char.IsLetterOrDigit(c))return "";
                if(CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark)clean.Append(c);
            }
            s=whitespace.Replace(extra.Replace(clean.ToString()," ")," ").Trim();
            if(Regex.IsMatch(s,@"\b(ne|pas|jamais|refuse|refuser|annuler|annule|aucun|aucune|rien|sans|sauf|ni|puis|mais|ou|et|guerre|confirmer|executer)\b"))return "";
            s=Regex.Replace(s,@"^(bonjour |merci de |svp |s il vous plait |je souhaite |je voudrais |nous souhaitons |j aimerais )+","");
            s=Regex.Replace(s,@" (?:svp|s il vous plait)$","");
            s=Regex.Replace(s,@"^(?:pourriez|pouvez) vous (?=verser |preter |donner |offrir |accorder )","me ");
            return Regex.Replace(s,@"^(?:pourriez|pouvez) vous ","");
        }
        internal static int[] Numbers(string text){
            var n=new List<int>();
            foreach(Match m in values.Matches(text)){
                int v;
                if(m.Length>8 || !int.TryParse(m.Value,NumberStyles.None,CultureInfo.InvariantCulture,out v) || n.Count>=4)return null;
                n.Add(v);
            }
            return n.ToArray();
        }
        static readonly KeyValuePair<Intent,Regex>[] syntax={
            Pattern(Intent.Give,@"(?:(?:je |nous )?(?:vous )?(?:offre|propose|proposons|offrons|verser|donner|donne|offrir|accorder|envoi|envoyer|proposer|verse) )?(?:(?:une |la )?(?:aide|subvention|allocation|don) (?:de )?)?N(?: (?:pieces|or|d or))?(?: (?:par|a chaque|chaque) tour)? (?:pendant|durant|pour|sur) N tours?(?: (?:exclusifs?|avec exclusivite))?"),
            Pattern(Intent.Ask,@"(?:(?:je |nous )?(?:vous )?(?:demander|demande|demandons|sollicite|solliciter|recevoir)|(?:me |nous )?(?:verser|versez|donner|donnez|accorder|accordez|offrir|offrez)(?: moi| nous)?|aidez moi)(?: (?:une )?(?:subvention|aide)(?: de)?)? N(?: (?:pieces|or|d or))?(?: par tour)? (?:pendant|durant|pour|sur) N tours?(?: avec exclusivite)?"),
            Pattern(Intent.Loan,@"(?:(?:je |nous )?(?:vous )?(?:prete|preter|pretons)|pret|(?:je )?(?:vous )?(?:offre|propose|proposer) (?:un )?pret(?: de)?) N a N ?% (?:sur|pendant|pour|en) N (?:tours?|echeances?)"),
            Pattern(Intent.Borrow,@"(?:(?:je |nous )?(?:emprunter|emprunte|empruntons|emprunt)|pretez (?:moi|nous)|(?:me |nous )preter|(?:demander|demande|je demande|je vous demande|obtenir) (?:un )?pret(?: de)?) N a N ?% (?:sur|pendant|pour|en) N (?:tours?|echeances?)"),
            Pattern(Intent.Grace,@"(?:reporter (?:le )?pret|demander (?:un )?report (?:du )?pret|report(?: du pret)?) (?:n° ?|numero )?N"),
            Pattern(Intent.Pact,@"(?:(?:proposer|former|signer|fondons|creer|fonder|conclure|je propose) (?:un )?)?pacte(?: de defense| defensif)? avec (?:l )?(?:empire )?N"),
            Pattern(Intent.Call,@"(?:appel|appeler mon allie|demander (?:votre |une )?intervention) contre (?:l )?(?:empire )?N"),
            Pattern(Intent.Funds,@"(?:financer|financement|soutien financier|soutenir|verser|financer la defense)(?: de)? N contre (?:l )?(?:empire )?N"),
            Pattern(Intent.Lessons,@"(?:instructeurs|formation|mission militaire)(?: pour)? N contre (?:l )?(?:empire )?N"),
            Pattern(Intent.Research,@"(?:recherche|technologie|mission scientifique)(?: pour)? N contre (?:l )?(?:empire )?N"),
            Pattern(Intent.Mine,@"(?:exploiter|exploitons|concession|mine|exploiter chez vous)(?: (?:la )?tuile)? N (?:pour|a) N(?: par tour)? (?:pendant|sur|pour) N tours? (?:avec )?N ?%(?: pour (?:nous|moi|l exploitant))?"),
            Pattern(Intent.Boycott,@"(?:boycott|boycotter|je boycotte|refuser les achats de)(?: (?:les|des))? (?:produits de luxe|ressources strategiques|toutes les ressources) (?:pendant|pour|sur) N tours?"),
            Pattern(Intent.Influence,@"(?:influence|dependance|relations|nos liens|quelle est (?:mon|ma|notre|votre) (?:influence|dependance)|parlez moi de (?:notre influence|nos relations)|que represente notre alliance)"),
            Pattern(Intent.Doctrine,@"(?:doctrine|vos objectifs|votre regime|quelle est votre (?:doctrine|politique|ambition)|quels sont vos objectifs|parlez moi de votre doctrine)"),
            Pattern(Intent.Balance,@"(?:bilan|dettes?|nos accords|nos engagements|que vous dois je|quels sont nos accords)"),
            Pattern(Intent.Reasons,@"(?:pourquoi|pourquoi ce refus|derniere decision|historique|dernier accord)"),
            Pattern(Intent.Welcome,@"(?:bonjour|salut|aide|aidez moi|que proposez vous|que pouvons nous negocier)"),
        };
        static KeyValuePair<Intent,Regex> Pattern(Intent item,string source){
            return new KeyValuePair<Intent,Regex>(item,new Regex("^(?:"+source.Replace("N","[0-9]+")+")$",RegexOptions.CultureInvariant));
        }
        internal static Intent Classify(string s){
            if(string.IsNullOrEmpty(s))return Intent.Unknown;
            if(char.IsDigit(s[0]))return Intent.Unknown;
            foreach(var pair in syntax)if(pair.Value.IsMatch(s))return pair.Key;
            return Intent.Unknown;
        }
    }
}
