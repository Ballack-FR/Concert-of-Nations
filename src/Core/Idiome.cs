using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Concert {
    // All catalogues are packaged locally. The simulation keeps its original strings in saves.
    // Publication of an immutable catalogue is a single reference swap on the presentation thread.
    internal static class L {
        internal static readonly string[] Languages={"fr-FR","en-US","de-DE","es-ES","it-IT","pt-BR","pl-PL","ru-RU","tr-TR","ko-KR","zh-CN","zh-TW"};
        static readonly Regex argument=new Regex(@"\{([0-9])\}",RegexOptions.CultureInvariant);
        static readonly Regex spaces=new Regex(@"[ \u00a0\u202f]+",RegexOptions.CultureInvariant);
        static readonly Dictionary<string,string> source=Read("fr");
        static readonly Dictionary<string,string> labels=source.ToDictionary(x=>x.Value,x=>x.Key,StringComparer.Ordinal);
        static readonly Pattern[] history=source.Where(x=>(Regex.IsMatch(x.Key,"^[HI][0-9]{3}$") ||
            x.Key=="DealNumber" || x.Key=="TermNo" || x.Key=="PactNo" || x.Key=="ReplyDate" ||
            x.Key=="AirAccepted16") && x.Value.Contains("{"))
            .Select(x=>new Pattern(x.Key,x.Value,false)).ToArray();
        static readonly string[] commands=source.Keys.Where(k=>k.StartsWith("Q",StringComparison.Ordinal) && k!="Quota").ToArray();
        static volatile Language current=new Language("fr-FR");
        internal static string Code {get{return current.Code;}}
        internal static CultureInfo Culture {get{return current.Culture;}}
        internal static bool Cjk {get{string id=Code;return id=="zh-CN" || id=="zh-TW" || id=="ko-KR";}}
        internal static int Count {get{return current.Words.Count;}}
        internal static IEnumerable<string> Texts {get{return current.Words.Values;}}
        internal static IEnumerable<string> Examples {get{return commands;}}
        internal static object Identity {get{return current;}}
        static Dictionary<string,string> Read(string id){
            var words=new Dictionary<string,string>(StringComparer.Ordinal);
            using(var bytes=new MemoryStream(Convert.FromBase64String(Lexiques.Encoded(id)),false))
            using(var gzip=new GZipStream(bytes,CompressionMode.Decompress))
            using(var file=new StreamReader(gzip,new UTF8Encoding(false,true))){
                string line;
                while((line=file.ReadLine())!=null){
                    int at=line.IndexOf('\t');
                    if(at<1)throw new FormatException("Concert "+id);
                    words.Add(line.Substring(0,at),line.Substring(at+1).Replace(@"\n","\n"));
                }
            }
            return words;
        }
        internal static string Normalize(string language){
            string s=(language??"").Trim().Replace('_','-').ToLowerInvariant();
            switch(s){
                case "french":case "français":return "fr-FR";
                case "english":return "en-US";
                case "spanish":case "español":return "es-ES";
                case "german":case "deutsch":return "de-DE";
                case "italian":case "italiano":return "it-IT";
                case "polish":case "polski":return "pl-PL";
                case "russian":case "русский":return "ru-RU";
                case "brazilian":case "portuguese":case "portuguese (brazil)":case "brazilian portuguese":return "pt-BR";
                case "turkish":case "türkçe":return "tr-TR";
                case "korean":case "한국어":return "ko-KR";
                case "chinese":case "chinesesimplified":case "simplified chinese":case "schinese":case "简体中文":return "zh-CN";
                case "chinesetraditional":case "traditional chinese":case "tchinese":case "繁體中文":return "zh-TW";
            }
            if(s.StartsWith("zh-",StringComparison.Ordinal))
                return s.Contains("hant") || s.Contains("-tw") || s.Contains("-hk") || s.Contains("-mo")?"zh-TW":"zh-CN";
            foreach(var k in Languages)if(s==k.Substring(0,2) || s.StartsWith(k.Substring(0,3),StringComparison.Ordinal))return k;
            return "en-US";
        }
        internal static bool Select(string language){
            if(String.IsNullOrWhiteSpace(language))return false;
            string code=Normalize(language);
            if(code==Code)return false;
            current=new Language(code);
            return true;
        }
        sealed class Language {
            internal readonly string Code;
            internal readonly CultureInfo Culture;
            internal readonly Dictionary<string,string> Words;
            internal readonly Pattern[] Phrases;
            internal Language(string code){
                Code=code;Culture=CultureInfo.GetCultureInfo(code);
                Words=code=="fr-FR"?source:Read(code=="zh-TW"?"tw":code.Substring(0,2));
                Phrases=commands.Select(k=>new Pattern(k,Words[k],true)).ToArray();
            }
        }
        // ResourceName returns a canonical numbered resource if the game has no definition.
        internal static string ResourceFallback(string name){
            if(name==null || !name.StartsWith("Ressource ",StringComparison.Ordinal))return null;
            int id;
            if(!Int32.TryParse(name.Substring(10),NumberStyles.None,CultureInfo.InvariantCulture,out id) || id<1)return null;
            return F("ResourceNo",id);
        }
        internal static bool Known(string label){return label!=null && labels.ContainsKey(label);}
        // Exact lookup only on UI-owned captions. Never pass an empire name or text field through T.
        internal static string T(string label){
            string key;
            return label!=null && labels.TryGetValue(label,out key)?current.Words[key]:label;
        }
        static readonly Regex frenchTurn=new Regex(
            @"(?<![\p{L}\d])(?:(?<le>[Aa]vant|[Dd]epuis) |(?<du>[Aa]u début) de |(?<au>[Rr]eprise|[Cc]lôture|[Nn]ouvelle revue|Échéance|échéance) )?T(?<n>\d+)\b",
            RegexOptions.CultureInvariant);
        internal static string Expanded(string s){
            if(String.IsNullOrEmpty(s))return s;
            var lang=current;
            string marker=lang.Words["TurnShort"];
            if(marker.Length!=4 || !marker.EndsWith("{0}",StringComparison.Ordinal) || s.IndexOf(marker[0])<0)return s;
            // Expand only formatted notices. Player names are resolved separately.
            if(lang.Code=="fr-FR")return frenchTurn.Replace(s,m=>{
                var g=m.Groups;var turn=g["n"].Value;
                if(g["le"].Success)return g["le"].Value+" le tour "+turn;
                if(g["du"].Success)return g["du"].Value+" du tour "+turn;
                if(g["au"].Success)return g["au"].Value+" au tour "+turn;
                return String.Format(lang.Culture,lang.Words["Turn"],turn);
            });
            return Regex.Replace(s,@"(?<![\p{L}\d])"+Regex.Escape(marker.Substring(0,1))+@"(\d+)\b",
                m=>String.Format(lang.Culture,lang.Words["Turn"],m.Groups[1].Value));
        }
        internal static string Report(string original,Func<string,string> product=null){
            if(original!=null && original.Contains(Council.MotifOccupation36))original=original.Replace(Council.MotifOccupation36,Council.OccupationLocalisee36);
            return Expanded(H(original,product));
        }
        internal static string F(string key,params object[] values){
            var lang=current;
            if(key=="TurnShort")key="Turn";
            string text=String.Format(lang.Culture,lang.Words[key],values);
            switch(key){
                case "Mandate":case "ActiveSince":case "FrontStart":
                case "RuleScope":case "EndAt":case "PendingLetter":case "SoloChecked":return Expanded(text);
                default:return text;
            }
        }
        // Literal templates only. Numeric captures carry their index across any reordering.
        // An unknown old log entry remains readable and is never passed to the command parser.
        sealed class Pattern {
            readonly Regex test;
            readonly int count;
            internal readonly string Key;
            internal Pattern(string key,string template,bool command){
                Key=key;var b=new StringBuilder(@"\A");int start=0;
                template=Compact(template);
                foreach(Match m in argument.Matches(template)){
                    b.Append(Regex.Escape(template.Substring(start,m.Index-start)));
                    b.Append("(?<v").Append(m.Groups[1].Value).Append(">").Append(command?"[0-9]{1,8}":"[+-]?[0-9]{1,20}").Append(")");
                    count++;start=m.Index+m.Length;
                }
                b.Append(Regex.Escape(template.Substring(start))).Append(@"\z");
                test=new Regex(b.ToString(),RegexOptions.CultureInvariant|(command?RegexOptions.IgnoreCase:RegexOptions.None));
            }
            internal string Format(string text,string template){
                Match m=test.Match(text);if(!m.Success)return null;
                if(count==0)return template;
                var args=new object[count];
                for(int i=0;i<count;i++)args[i]=m.Groups["v"+i].Value;
                return String.Format(CultureInfo.InvariantCulture,template,args);
            }
        }
        static string Compact(string text){return spaces.Replace(text.Trim().Replace('’','\'')," ");}
        internal static string Command(string input){
            var lang=current;
            if(String.IsNullOrWhiteSpace(input) || input.Length>150 || input.Any(c=>Char.IsControl(c) || Char.IsSurrogate(c)))return "";
            if(lang.Code=="fr-FR")return input;
            string raw=Compact(input);
            foreach(var line in lang.Phrases){
                string canonical=line.Format(raw,source[line.Key]);
                if(canonical!=null)return canonical;
            }
            return "";
        }
        [ThreadStatic] static Language segmentLanguage;
        [ThreadStatic] static Dictionary<string,string> segments;
        static string Part(Language lang,string value){
            if(!ReferenceEquals(segmentLanguage,lang)){
                segments=new Dictionary<string,string>(StringComparer.Ordinal);
                segmentLanguage=lang;
            }
            string translated;
            if(segments.TryGetValue(value,out translated))return translated;
            translated=TranslatePart(lang,value);
            if(value.Length<300){
                if(segments.Count>=512)segments.Clear();
                segments[value]=translated;
            }
            return translated;
        }
        static string TranslatePart(Language lang,string value){
            if(value==Finances136.MotifDuo)return Finances136.Duo;
            string key;
            if(labels.TryGetValue(value,out key))return lang.Words[key];
            switch(value){
                case "Invalid":case "Paid":case "Duplicate":case "Poor":case "Conflict":case "RolledBack":case "Frozen":
                    key=value=="Invalid"?"Invalide":value=="Paid"||value=="Duplicate"?"Déjà réglé":value=="Poor"?"fonds insuffisants":
                        value=="Conflict"?"Conflit de paiement":value=="RolledBack"?"Paiement annulé":"Trésorerie suspendue";
                    return lang.Words[labels[key]];
            }
            if(!value.Any(Char.IsDigit))return CreditUI31.Motif(value,lang.Code)??value;
            string compact=Compact(value);
            foreach(var pattern in history){
                string result=pattern.Format(compact,lang.Words[pattern.Key]);
                if(result!=null)return result;
            }
            return value;
        }
        internal static string H(string text,Func<string,string> product=null){
            if(String.IsNullOrEmpty(text))return "";
            var lang=current;
            if(lang.Code=="fr-FR" && product==null && !text.StartsWith("Règlement interrompu • ",StringComparison.Ordinal))return text;
            // These notices are single translated sentences containing a separator.
            if(text==source["AirFailed16"] || text.StartsWith("Aéroport mis en service • ",StringComparison.Ordinal))
                return Part(lang,text);
            string[] parts=text.Split('•');
            bool mine=product!=null && parts.Length>=3 && parts[0].StartsWith("Concession n° ",StringComparison.Ordinal);
            for(int i=0;i<parts.Length;i++){
                string item=parts[i].Trim();
                parts[i]=mine && i==1?product(item):Part(lang,item);
            }
            return String.Join(" • ",parts);
        }
    }
}
