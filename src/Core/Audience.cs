using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    sealed class Example {
        public readonly string Name,Text;
        public readonly bool Sites;
        public Example(string title,string text,bool sites=false){Name=title;Text=text;Sites=sites;}
    }
    static class Audience {
        // Never ask the presentation service for a name outside the player's own contacts.
        internal static string Name(Panel p,int empire,Func<int,string> display){
            var link=p.Links.FirstOrDefault(x=>x.Empire==empire && x.Relation>=2 && x.Relation<=7);
            if(link==null || empire==p.Who)return "";
            string value=Dispatches.CleanName(display==null?link.Name:display(empire));
            if(display!=null && value==L.F("EmpireNo",empire+1))return "";
            return value;
        }
        // Only a complete localized phrase can bind a name. Never pass the name
        // itself through the number parser (e.g. a leader called Louis XIV).
        internal static string Command(Panel p,string raw,Func<int,string> display=null){
            if(String.IsNullOrWhiteSpace(raw) || raw.Length>French.Maximum || raw.Any(Char.IsControl))return "";
            if(!Rules109.Enabled(Modules109.Support))return L.Command(raw);
            string found=null;
            foreach(var link in p.Links){
                string name=Name(p,link.Empire,display);
                if(name.Length==0 || !raw.Contains(name))continue;
                string command=null;
                int id=link.Empire+1;
                if(raw==L.F("TalkPact115",name))command=L.F("QPact",id);
                else if(raw==L.F("TalkCall115",name))command=L.F("QCall",id);
                else foreach(string kind in new[]{"Funds","Lessons","Research"}){
                    string pattern=L.F("Talk"+kind+"115","\u001f",name);
                    int at=pattern.IndexOf('\u001f'),length=raw.Length-pattern.Length+1;
                    if(at<0 || length<1 || length>8 || !raw.StartsWith(pattern.Substring(0,at),StringComparison.Ordinal) ||
                        !raw.EndsWith(pattern.Substring(at+1),StringComparison.Ordinal))continue;
                    string amount=raw.Substring(at,length);
                    if(amount.All(c=>c>='0' && c<='9'))command=L.F("Q"+kind,amount,id);
                    break;
                }
                if(command==null)continue;
                if(found!=null)return ""; // Ambiguous names cannot select an empire.
                found=command;
            }
            string original=L.Command(raw);
            if(found==null)return original;
            string named=L.Command(found),numeric=French.Clean(original);
            var oldIntent=French.Classify(numeric);
            if(oldIntent!=Intent.Unknown){
                // An empire can have a name such as "l’empire 3". The legacy
                // command and the name must agree before either can be used.
                string resolved=French.Clean(named);
                var previous=French.Numbers(numeric);
                var current=French.Numbers(resolved);
                if(oldIntent!=French.Classify(resolved) || previous==null || current==null ||
                   !previous.SequenceEqual(current))return "";
            }
            return named;
        }
        // Suggestions are editable, entirely local, and restricted to observations on this panel.
        internal static Example[] Examples(Panel p,int other,bool audience=false,Func<int,string> display=null){
            var list=new List<Example>();
            var l=p.Links.FirstOrDefault(x=>x.Empire==other);
            if(l==null || l.Relation<2 || l.Relation>7 || other==p.Who)return list.ToArray();
            bool aid=Dialogue.Available(Intent.Give,audience) && l.Relation!=7 && !l.AidSanction129;
            bool support=Dialogue.Available(Intent.Funds,audience);
            int cash=Math.Max(0,p.Raw/1000);
            bool give=aid && cash>=1 && !p.OpposedGift(other) && p.Aide136(l,true)==null;
            bool ask=aid && p.Aide136(l,false)==null;
            if(l.Relation!=7){
                if(give)
                    list.Add(new Example(L.T("Subvention"),L.F("QGive",Math.Min(25,cash),3)));
                if(ask)
                    list.Add(new Example(L.T("Demande d’aide"),L.F("QAsk",20,4)));
                if(Dialogue.Available(Intent.Loan,audience)){
                    if(cash>=5 && p.Pret136(other,true)==null)list.Add(new Example(L.T("Prêt"),L.F("QLoan",Math.Min(100,cash),2,5)));
                    if(p.Pret136(other,false)==null)list.Add(new Example(L.T("Emprunt"),L.F("QBorrow",100,3,5)));
                }
                var loan=p.Loans.FirstOrDefault(x=>x.Creditor==other && x.Debtor==p.Who && x.Program==0 && x.Outstanding && x.GraceRequest<0 && !x.GraceUsed);
                if(loan!=null && Dialogue.Available(Intent.Grace,audience))list.Add(new Example(L.T("Report"),L.F("QGrace",loan.Id)));
                if(Dialogue.Available(Intent.Mine,audience)){
                    int count=p.Sites.Count(f=>f.Operator==p.Who && f.Host==other && (f.Eligible() || f.Reusable()));
                    if(count>0)list.Add(new Example(L.F("Sites",count),L.F("NavSites96"),true));
                }
                string Third(int id){
                    if(id==other)return "";
                    string name=Name(p,id,display);
                    return name.Length==0 || p.Links.Any(x=>x.Empire!=id &&
                        String.Equals(name,Name(p,x.Empire,display),StringComparison.OrdinalIgnoreCase))?"":name;
                }
                var ally=Dialogue.Available(Intent.Pact,audience)?p.Links.FirstOrDefault(x=>Third(x.Empire)!="" && p.Fondation39(other,x.Empire)==""):null;
                if(ally!=null && !p.Treaties.Any(x=>x.Live || x.Voting))
                    list.Add(new Example(L.T("Pacte"),L.F("TalkPact115",Third(ally.Empire))));
                var call=p.Theatres.FirstOrDefault(f=>f.Client==p.Who && f.Helpers.Contains(other) && Third(f.Target)!="");
                if(support && call!=null)list.Add(new Example(L.T("Appel"),L.F("TalkCall115",Third(call.Target))));
                var front=p.Theatres.FirstOrDefault(f=>f.Client==other && f.Indirect && Third(f.Target)!="");
                if(support && front!=null){
                    string target=Third(front.Target);
                    if(cash>=1)list.Add(new Example(L.T("Soutien indirect"),L.F("TalkFunds115",Math.Min(25,cash),target)));
                    if(cash>=5 && front.Training>=5)list.Add(new Example(L.T("Instructeurs"),L.F("TalkLessons115",5,target)));
                    if(cash>=2 && front.Science>=2)list.Add(new Example(L.T("Recherche"),L.F("TalkResearch115",2,target)));
                }
            }
            list.Add(new Example(L.T("Influence"),L.T("Quelle est mon influence ?")));
            list.Add(new Example(L.T("Doctrine"),L.T("Quels sont vos objectifs ?")));
            if(Dialogue.Available(Intent.Balance,audience))list.Add(new Example(L.T("Encours"),L.T("Que vous dois-je ?")));
            list.Add(new Example(L.T("Historique"),L.T("Dernier accord")));
            if(Dialogue.Available(Intent.Boycott,audience) && p.Goods.Length>0 && !p.Embargoes.Any(r=>r.Issuer==p.Who && r.Target==other && r.Kind==Measure.Boycott)){
                list.Add(new Example(L.T("Sanction"),L.F("QBoycott",4)));
                list.Add(new Example(L.T("Boycott du luxe"),L.F("QLuxury",4)));
                list.Add(new Example(L.T("Boycott général"),L.F("QAll",4)));
            }
            if(give)list.Add(new Example(L.T("Subvention exclusive"),L.F("QExclusive",Math.Min(25,cash),3)));
            if(ask)list.Add(new Example(L.T("Demande exclusive"),L.F("QRequestExclusive",20,4)));
            return list.ToArray();
        }
    }
    sealed class ReplyNote {
        public readonly int Turn,Generation,Who,Other,Letter,Tab,Id;
        public readonly string Heading,Body;
        public ReplyNote(Order cmd,int id,int tab,string heading,string body){
            Generation=cmd.Generation;Turn=cmd.Turn;Who=cmd.Who;Other=cmd.Other;
            Letter=cmd.Letter;Tab=tab;Id=id;Heading=heading;Body=body;
        }
        // One detail page per agreement. Never backfill a vanished contract with a neighbour.
        internal int Page(Panel p,out int mode){
            mode=0;
            if(Id<=0 || !Matches(p,Other,Letter))return -1;
            switch(Tab){
                case 1:return Array.FindIndex(p.Aids,a=>a.Id==Id);
                case 6:mode=1;return Array.FindIndex(p.Loans,l=>l.Id==Id);
                case 9:mode=1;return Array.FindIndex(p.Embargoes,r=>r.Id==Id);
                case 10:mode=1;return Array.FindIndex(p.Leases,a=>a.Id==Id);
                case 8:
                    int k=Array.FindIndex(p.Appeals,a=>a.Id==Id);
                    if(k>=0){mode=2;return k;}
                    var pact=p.Treaties.FirstOrDefault(t=>t.Asked(p.Who))??p.Treaties.FirstOrDefault();
                    return pact!=null && pact.Id==Id?0:-1;
                default:return -1;
            }
        }
        public bool Matches(Panel p,int other,int request){
            return p!=null && p.Generation==Generation && p.Who==Who && p.Turn>=Turn && Other==other && Letter==request;
        }
    }
    sealed partial class Council {
        internal DecisionResult LastResult{get;private set;}
        public bool Apply(Order command,int generation,int revision,out ReplyNote reply){
            int start=S.Cash.Entries.Count;
            // The last voter may close the ballot during Decide and erase its voter list.
            bool voting=command!=null && (command.Action==Act.SignPact || command.Action==Act.DenyPact) &&
                command.Who==W.User && S.Pacts.Exists(t=>t.Id==command.Id && t.Asked(command.Who));
            var previous119=S.History.LastOrDefault();
            bool ok=Execute(command,generation,revision);
            command?.Identify119(S,previous119);
            int key=ok?(command.Action==Act.RequestGrace?command.Id:S.Serial):0;
            if(ok && !command.MarketAction)Decide();
            LastResult=DecisionResult.Capture(command,ok,S,start,key,W.User,voting);
            reply=command!=null && command.Letter>0?Reply(command,key):null;
            return ok;
        }
        ReplyNote Reply(Order cmd,int id){
            if(id<=0)return new ReplyNote(cmd,0,3,L.T("Proposition caduque"),L.T("Envoi refusé. Vérifiez le tour, les partenaires, les engagements et les fonds disponibles."));
            int tab=3;
            string heading=L.T("Réponse"),body=L.T("Dossier transmis. Consultez le journal.");
            switch(cmd.Action){
                case Act.Offer:case Act.Request:{
                    tab=1;
                    var a=S.Aids.Find(x=>x.Id==id);if(a==null)break;
                    var counter=S.Aids.Find(x=>x.Parent==id);
                    if(counter!=null){
                        id=counter.Id;heading=L.T("Contre-offre");
                        body=L.F("AidRevised",counter.Amount,counter.Periods);
                    }else if(a.Paid>0){
                        heading=L.T("Accord conclu");body=L.Report(a.Reason)+"    •    "+L.F(a.From==cmd.Who?"YouPaid":"YouGot",a.Amount);
                    }else{
                        body=String.IsNullOrEmpty(a.Reason)?L.T("Réponse attendue."):L.Report(a.Reason);
                        if(a.Status==Phase.Refused && a.Exclusive)body+=" "+L.T("Votre exclusivité est en concurrence avec les autres aides.");
                    }
                    break;
                }
                case Act.Borrow:case Act.Lend:case Act.RequestGrace:{
                    tab=6;
                    var a=S.Loans.Find(x=>x.Id==id);if(a==null)break;
                    var counter=S.Loans.Find(x=>x.Previous==id);
                    if(counter!=null){heading=L.T("Contre-offre");id=counter.Id;body=L.Report(counter.Reason)+"    •    "+L.T("Votre accord est requis.");}
                    else{body=L.Report(a.Reason);if(cmd.Action!=Act.RequestGrace && a.Start>=0)heading=L.T("Crédit accordé");}
                    break;
                }
                case Act.ProposeMine:{
                    tab=10;var a=S.Leases.Find(x=>x.Id==id);if(a==null)break;
                    body=L.Report(a.Reason);if(a.Countered)heading=L.T("Contre-offre");
                    if(a.Built && !a.Reopened)body=L.F("H031")+"    •    "+body;
                    break;
                }
                case Act.FoundPact:{
                    tab=8;var pact=S.Pacts.Find(x=>x.Id==id);if(pact!=null)body=L.Report(pact.Reason);break;
                }
                case Act.InviteWar:case Act.OfferProxy:{
                    tab=8;var a=S.Calls.Find(x=>x.Id==id);
                    if(a!=null)body=L.Report(a.Reason)+(a.Spent>0?"    •    "+L.F("Committed",a.Spent):"");break;
                }
                case Act.Impose:tab=9;heading=L.T("Mesure en vigueur");body=L.F("BlockedUntil",W.Turn+cmd.Periods);break;
            }
            return new ReplyNote(cmd,id,tab,heading+"    ·    "+L.F("DealNumber",id),body);
        }
    }
}
