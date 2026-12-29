using System;
using System.Linq;
using System.Collections.Generic;
namespace Concert {
    readonly struct SupportLock {
        internal readonly int Until;
        readonly bool opposed,privateReason,reserved,indisponible;
        internal SupportLock(int until,bool opposed,bool hide,bool reserved=false,bool impossible=false){
            indisponible=impossible;
            Until=until;this.opposed=opposed;privateReason=hide;this.reserved=reserved;
        }
        internal string Refus136=>Until>0?L.F("LbCongress")+"\n"+L.F("H145",Until-1):Text;
        internal bool Blocked=>Until>0 || opposed || reserved || indisponible;
        internal string Text=>Until>0?L.F("LbCongress")+" · "+L.F("H145",Until-1):
            opposed?L.F(privateReason?"I018":"OpposedSupport115"):reserved?L.F("Reserved119"):indisponible?L.F("RelNo"):"";
    }
    sealed class Theatre {
        public int Client,Target,First,Since,Training,Science;
        public int[] Helpers=new int[0];
        public string Declaration="";
        public bool Partner,Indirect;
        internal SupportLock Support;
        internal bool Followed=false;
        internal bool CanRespond121;
    }
    sealed class DefenceBoard117 {
        internal int Target,Since;
        internal DefenceRow117[] Rows;
    }
    sealed class DefenceRow117 {
        internal int Helper;
        internal Appeal Call;
        internal string Fallback;
        internal string Status {
            get {
                var a=Call;
                if(a==null)return L.F(Fallback);
                switch(a.State){
                    case CallState.Asked:return L.F(a.PostedOnce?"I027":"RelWait");
                    case CallState.Offered:return L.F("I003");
                    case CallState.Posted:return L.F("I025");
                    case CallState.Fighting:return L.F(a.JoinedWarStart==-1?"C020":"I026");
                    case CallState.Sent:
                        if(a.Run!=null)return L.F(a.Run.Paused?"RelPause":a.Run.Live?"RelStatus":"RelEnd");
                        return L.F(a.Mode==Effort.Funds?"A076":a.Mode==Effort.Lessons?"C018":"C019");
                    default:return L.Report(a.Reason);
                }
            }
        }
        internal string Terms {
            get {
                var a=Call;
                if(a==null)return "—";
                if(a.Pending)return (a.Amount>0?Layout.Integer(a.Amount)+" · ":"")+L.Expanded(L.F("ReplyDate",a.Due));
                if(a.State==CallState.Sent){
                    if(a.Run!=null)return L.F("RelGiven",Layout.Integer(a.Spent),Layout.Integer(a.Amount));
                    if(a.Mode==Effort.Funds)return L.F("Received",Layout.Integer(a.Delivered));
                    return L.F("I015",a.Delivered,Layout.Integer(a.Spent));
                }
                return L.F("Turn",a.Changed);
            }
        }
    }
    sealed partial class Panel {
        internal bool[,] PactConflict117;
        internal bool PactBlocked117(params int[] members){
            if(PactConflict117==null)return false;
            for(int i=0;i<members.Length;i++)for(int j=0;j<i;j++)
                if(PactConflict117[members[i],members[j]])return true;
            return false;
        }
        internal DefenceBoard117[] Defence117=Array.Empty<DefenceBoard117>();
        public Pact[] Treaties=new Pact[0];
        public Appeal[] Appeals=new Appeal[0];
        internal readonly HashSet<(int,int)> SansMandat136=new HashSet<(int,int)>();
        internal readonly Dictionary<(int,int),SupportLock> RefusAppui136=new Dictionary<(int,int),SupportLock>();
        public Theatre[] Theatres=new Theatre[0];
        internal readonly List<Theatre> PactWars121=new List<Theatre>();
        // Information publique seulement, jamais une commande ni une dépêche.
        internal readonly List<Theatre> HorsPacte139=new List<Theatre>();
        internal static string ReglePacte139=>LibelleGarantie31.Choix(
            "Seules les attaques subies après l’adhésion des deux partenaires peuvent déclencher un appel.",
            "Only attacks suffered after both partners joined can trigger a call for help.",
            "Ein Hilferuf ist nur bei Angriffen nach dem Beitritt beider Partner möglich.",
            "Solo un ataque sufrido tras la adhesión de ambos socios puede dar lugar a una petición de ayuda.",
            "Solo gli attacchi subiti dopo l’adesione di entrambi i partner possono far scattare una richiesta.",
            "Só ataques sofridos após a adesão de ambos os parceiros podem gerar um pedido de ajuda.",
            "Tylko atak na sojusznika po przystąpieniu obu stron do paktu może wywołać wezwanie do pomocy.",
            "Призыв о помощи возможен лишь при нападении на союзника после вступления обоих в пакт.",
            "Yalnızca iki taraf da katıldıktan sonra uğranılan saldırılar yardım çağrısına yol açabilir.",
            "두 동맹국이 모두 가입한 뒤 공격받은 경우에만 지원 요청이 발생할 수 있습니다.",
            "只有在双方均加入条约后遭受攻击，才可能触发求援。",
            "只有在雙方均加入條約後遭受攻擊，才可能觸發求援。");
        internal static string DebutPacte139(Pact t,int i,int j)=>String.Format(LibelleGarantie31.Choix(
            "Protection à partir du tour {0}.",
            "Protection starts on turn {0}.",
            "Schutz ab Runde {0}.",
            "Protección a partir del turno {0}.",
            "Protezione dal turno {0}.",
            "Proteção a partir do turno {0}.",
            "Ochrona od tury {0}.",
            "Защита с хода {0}.",
            "Koruma {0}. turda başlar.",
            "{0}턴부터 보호됩니다.",
            "从第{0}回合起受保护。",
            "從第{0}回合起受保護。"),
            1L+Math.Max(t.Joined[i],t.Joined[j]));
        internal string MotifFront139(Pact t,Theatre f)=>f.First==f.Client?
            LibelleGarantie31.Choix(
            "Votre allié a attaqué.",
            "Your ally attacked first.",
            "Euer Verbündeter hat angegriffen.",
            "Tu aliado atacó primero.",
            "Il tuo alleato ha attaccato per primo.",
            "Seu aliado atacou primeiro.",
            "Twój sojusznik zaatakował pierwszy.",
            "Ваш союзник напал первым.",
            "İlk saldıran müttefikinizdi.",
            "동맹국이 먼저 공격했습니다.",
            "盟友先发起了进攻。",
            "盟友先發起了進攻。"):DebutPacte139(t,Who,f.Client);
        public string[] Restrictions=new string[0];
        public int[] Training=new int[0],Research=new int[0];
        public bool[] InstructorsUsed=new bool[0],ResearchUsed=new bool[0];
        public bool Called;
        internal int[] OpposedGifts=Array.Empty<int>();
        internal bool OpposedGift(int recipient)=>Array.IndexOf(OpposedGifts,recipient)>=0;
    }
    sealed partial class Council {
        bool PactOrder(Order o){
            switch(o.Action){
                case Act.FoundPact:return Assemble(o.Who,o.Other,o.Third)!=null;
                case Act.ExtendPact:return Enlarge(o.Who,o.Id,o.Other);
                case Act.SignPact:case Act.DenyPact:
                    return S.Pacts.Any(o.Scrutin139c) && Ratify(o.Who,o.Id,o.Action==Act.SignPact);
                case Act.LeavePact:return Withdraw(o.Who,o.Id);
                case Act.InviteWar:return EnvoiFront139c(o) && Call(o.Who,o.Other,o.Third)!=null;
                case Act.OfferProxy:return EnvoiFront139c(o) && Proxy(o.Who,o.Other,o.Third,(Effort)o.Rate,o.Amount)!=null;
                case Act.Intervene:case Act.ApproveProxy:case Act.DenyProxy:
                    if(!o.Reponse139c(S.Calls.Find(x=>x.Id==o.Id),W.Turn))return false;
                    return o.Action==Act.Intervene?Respond(o.Who,o.Id,(Effort)o.Rate,o.Amount):
                        Receive(o.Who,o.Id,o.Action==Act.ApproveProxy);
                default:return false;
            }
        }
        int MissionLimit(int who,int client,Effort kind){
            if(W.Response==null || !W.AtPeace(who,client))return 0;
            var m=W.Response.Preview(who,client,kind);
            return m==null || m.Mode!=kind?0:Math.Min(m.Limit,Mission.Cap(kind))*Mission.Price(kind);
        }
        SupportLock SupportBlock(int helper,int client,int enemy,bool hide=false,bool checkBudget=false){
            SanctionWindow(helper,client,out int until);
            return new SupportLock(until,BackedOpponent(helper,client,enemy),hide,checkBudget && SupportReserved(helper,client));
        }
        DefenceBoard117 DefenceProjection117(int client,int enemy,Front front,Pact pact,Appeal[] calls){
            // Use the entire visible history, including decisions outside the 80-card register.
            var decisions=calls.Where(a=>a.Client==client && a.Target==enemy && a.Start==front.Start &&
                a.First==front.First && (a.Treaty==pact.Id || S.GarantieAppel31(a) || a.Treaty==0 && a.Opened>=pact.Joined[a.Helper]))
                .ToLookup(a=>a.Helper);
            var rows=new List<DefenceRow117>();
            foreach(int helper in pact.Members.Where(h=>W.Met(client,h))){
                var call=decisions[helper].FirstOrDefault();
                string fallback=Neutrality117(helper,client,enemy);
                if(String.IsNullOrEmpty(fallback))
                    fallback=ConfirmedWar(helper,enemy)?"RelWar":AllowedContribution(client,helper,enemy)?"C037":"RelNo";
                rows.Add(new DefenceRow117{Helper=helper,Call=call?.Copy(),Fallback=fallback});
            }
            return new DefenceBoard117{Target=enemy,Since=front.Start,Rows=rows.ToArray()};
        }
        void ShowPacts(Panel p){
            int i=p.Who;
            if(Rules109.Enabled(Modules109.Aid))
                p.OpposedGifts=p.Links.Where(link=>ConflictingAid115(i,link.Empire)).Select(link=>link.Empire).ToArray();
            Publier34(p);PublierPacte39(p);p.PactConflict117=new bool[W.Count,W.Count];
            for(int a=0;a<W.Count;a++)if(a==i || W.Met(i,a))
                for(int b=0;b<a;b++)if(b==i || W.Met(i,b))
                    p.PactConflict117[a,b]=p.PactConflict117[b,a]=!Compatible117(a,b);
            p.Treaties=S.Pacts.Where(t=>t.Contains(i) || t.Voting && t.Voters.Contains(i)).Select(t=>t.Copy()).ToArray();
            var calls=S.Calls.Where(a=>(a.Helper==i || a.Client==i) && W.Met(i,a.Target) && W.Met(i,a.Helper==i?a.Client:a.Helper))
                .OrderByDescending(a=>a.Pending).ThenBy(a=>a.Pending?a.Due:0)
                .ThenBy(a=>a.Pending?a.Client:0).ThenBy(a=>a.Pending?a.Target:0)
                .ThenByDescending(a=>a.Run?.Live==true)
                .ThenByDescending(a=>a.Changed).ThenByDescending(a=>a.Id).ToArray();
            p.Appeals=calls.Where((a,k)=>k<80 || a.Pending || a.Run?.Live==true).Select(a=>a.Copy()).ToArray();
            // The payment register can outlive the 80 most recent diplomatic cards.
            // Retain only the known local party and closing reason for those older missions.
            foreach(var a in calls.Skip(80)){
                if(a.Pending || a.Run?.Live==true)continue;
                string key="support-"+a.Id;
                p.SupportHistory115[key]=a.Helper==i?a.Client:a.Helper;
                p.ClosedFlow115[key]=a.Reason;
            }
            p.Called=p.Treaties.Any(t=>t.Asked(i)) || p.Appeals.Any(a=>a.Helper==i && a.State==CallState.Asked || a.Client==i && a.State==CallState.Offered);
            foreach(var a in p.Appeals.Where(a=>a.State==CallState.Asked || a.State==CallState.Offered || a.Run?.Live==true))
            {
                a.Support=SupportBlock(a.Helper,a.Client,a.Target,i!=a.Helper,i==a.Helper && a.State==CallState.Asked);
                if(a.Client==i && a.State==CallState.Offered && !a.Support.Blocked && !AppuiDisponible139c(a))
                    a.Support=new SupportLock(0,false,true,impossible:true);
            }
            p.Restrictions=p.Appeals.Select(a=>a.Helper==i && a.State==CallState.Asked?LegalWar(a):a.Helper==i && a.Run?.Live==true?FrontDeclaration(i,a.Client,a.Target):"").ToArray();
            p.InstructorsUsed=p.Appeals.Select(a=>a.Helper==i && a.Run?.Live==true && S.Served(a,Effort.Lessons)).ToArray();
            p.ResearchUsed=p.Appeals.Select(a=>a.Helper==i && a.Run?.Live==true && S.Served(a,Effort.Science)).ToArray();
            p.Training=p.Appeals.Select((a,k)=>a.Helper==i && (a.State==CallState.Asked || a.Run?.Live==true && !p.InstructorsUsed[k])?MissionLimit(i,a.Client,Effort.Lessons):0).ToArray();
            p.Research=p.Appeals.Select((a,k)=>a.Helper==i && (a.State==CallState.Asked || a.Run?.Live==true && !p.ResearchUsed[k])?MissionLimit(i,a.Client,Effort.Science):0).ToArray();
            foreach(var a in p.Appeals.Where(a=>a.Helper==i && a.Run?.Live==true && Mandat39(i,a.Client,a.Target)))p.Avenants39.Add(a.Id);
            var board=new List<Theatre>();var ours=Shield(i);
            var defence=new List<DefenceBoard117>();
            for(int j=0;j<W.Count;j++){
                if(i!=j && !W.AtPeace(i,j))continue;
                for(int e=0;e<W.Count;e++){
                    if(!ConfirmedWar(j,e) || !W.Met(i,e))continue;
                    var f=W.Fronts[j,e];
                    var war=new Theatre{Client=j,Target=e,First=f.First,Since=f.Start};
                    if(j==i){
                        if(ours==null)continue;
                        if(f.First==e && !ours.Contains(e) && !InterventionWar(f,e,i)){
                            var attack=DefenceProjection117(i,e,f,ours,calls);
                            if(attack.Rows.Length>0)defence.Add(attack);
                        }
                        war.Helpers=ours.Members.Where(k=>AllowedContribution(i,k,e) && Pacte39(k,i,e,f) && !S.Calls.Any(a=>(a.Treaty==ours.Id || S.GarantieAppel31(a)) &&
                            a.Client==i && a.Target==e && a.Helper==k && a.Start==f.Start && !a.Unsolicited)).ToArray();
                        if(war.Helpers.Length==0)continue;
                    }else{
                        // Même fenêtre de trois tours qu’un appel. Une réponse ou une
                        // offre déjà enregistrée sur ce front remplace la dépêche.
                        bool recent=ours!=null && ours.Contains(j) && !ours.Contains(e) &&
                            f.Start>Math.Max(ours.Joined[i],ours.Joined[j]) && W.Turn-f.Start<3 &&
                            !calls.Any(a=>a.Helper==i && a.Client==j && a.Target==e &&
                                a.Start==f.Start && a.First==f.First);
                        if(recent && Mandat39(i,j,e))p.PactWars121.Add(war);
                        if(!AvailableSupportFront(i,j,e)){
                            if(ours!=null && ours.Contains(j) && !ours.Contains(e) &&
                                (f.First==j || f.Start<=Math.Max(ours.Joined[i],ours.Joined[j])) &&
                                !calls.Any(a=>a.Helper==i && a.Client==j && a.Target==e &&
                                    a.Start==f.Start && a.First==f.First))
                                p.HorsPacte139.Add(war);
                            // Seuls les partenaires et adversaires rencontrés passent le filtre du tableau.
                            if(EligibleFront(i,j,e)){
                                // Le budget d’une offre nouvelle est distinct du droit de gérer un avenant.
                                var blocage=SupportBlock(i,j,e,checkBudget:true);
                                if(blocage.Blocked)p.RefusAppui136[(j,e)]=blocage;
                                else if(!Mandat39(i,j,e))p.SansMandat136.Add((j,e));
                            }
                            continue;
                        }
                        war.Support=SupportBlock(i,j,e,checkBudget:true);
                        war.Partner=ours?.Contains(j)==true || W.Friends(i,j);
                        war.Indirect=!war.Support.Blocked && AllowedContribution(j,i,e,indirect:true);
                        if(!war.Indirect && !war.Support.Blocked)war.Support=new SupportLock(0,false,false,impossible:true);
                        war.Followed=FollowedFront(i,j,e);
                        war.Declaration=FrontDeclaration(i,j,e);
                        if(!war.Support.Blocked){
                            war.Science=MissionLimit(i,j,Effort.Science);war.Training=MissionLimit(i,j,Effort.Lessons);
                        }
                        if(recent)war.CanRespond121=S.Unchanged(S.CashSequence) &&
                            (String.IsNullOrEmpty(war.Declaration) || !war.Support.Blocked &&
                            (AffordSupport(i,j,1,1) || war.Science>=2 && AffordSupport(i,j,2,0) ||
                             war.Training>=5 && AffordSupport(i,j,5,0)));
                    }
                    board.Add(war);
                }
            }
            p.Theatres=board.ToArray();
            p.Defence117=defence.ToArray(); AfficherGaranties31(p);
        }
    }
}

namespace Concert {
    // Un élargissement réutilise le numéro du pacte. Deux guerres successives
    // peuvent opposer les mêmes empires et laisser inchangé le texte du brouillon.
    sealed partial class Order {
        // Le même identifiant sert d'abord à répondre, puis à modifier le plan accepté.
        // Cet indicateur appartient au clic, sans changement du registre sauvegardé.
        internal bool Avenant139c=false;
        internal bool Scrutin139c(Pact t)=>t!=null && t.Id==Id && t.Proposer==Other && t.Applicant==Third;
        internal bool Front139c(int debut,int premier)=>ConflictTurn==debut && Aggressor==premier;
        internal bool Gestion139c(Panel p,Appeal a,int index){
            bool donneur=a.Helper==Who,actif=a.Run?.Live==true;
            if(a.Id!=Id || !donneur && Who!=a.Client || (donneur?a.Client:a.Helper)!=Other ||
               a.Target!=Third || !Front139c(a.Start,a.First))return false;
            if(Action==Act.StopSupport)return actif || donneur && a.State==CallState.Offered && a.Run!=null;
            if(!donneur)return false;
            if(Action==Act.JoinFront)return actif && index<p.Restrictions.Length && String.IsNullOrEmpty(p.Restrictions[index]);
            bool revision=p.Appeals.Any(x=>x.Run?.Previous==a.Id && x.State==CallState.Offered);
            if(Action==Act.Support)return !a.Support.Blocked &&
                (Avenant139c?actif && !revision && p.Avenants39.Contains(Id):a.State==CallState.Asked && p.Turn<a.Due);
            if(!actif || revision)return false;
            if(Action==Act.PauseSupport)return !a.Run.Paused;
            return Action==Act.ResumeSupport && a.Run.Paused && !a.Support.Blocked &&
                (p.Raw>=a.Run.Money*1000L || a.Run.Last==p.Turn || a.Run.Started==p.Turn);
        }
        internal bool Reponse139c(Appeal a,int tour){
            if(a==null || a.Id!=Id || a.Target!=Third || !Front139c(a.Start,a.First) ||
               tour<a.Opened || tour>=a.Due || Periods!=0 || Xp!=0 || Tech!=0)return false;
            if(Action==Act.Intervene){
                if(a.State!=CallState.Asked || Who!=a.Helper || Other!=a.Client)return false;
                var mode=(Effort)Rate;
                if(mode==Effort.Decline || mode==Effort.Fight)return Amount==0 && (mode!=Effort.Fight || !a.PostedOnce);
                return Amount>0 && Amount%Mission.Price(mode)==0 && Amount/Mission.Price(mode)<=Mission.Cap(mode);
            }
            return a.State==CallState.Offered && Who==a.Client && Other==a.Helper &&
                (Action==Act.ApproveProxy || Action==Act.DenyProxy) && Amount==0 && Rate==0;
        }
    }

    sealed partial class Council {
        bool EnvoiFront139c(Order o){
            int client=o.Action==Act.InviteWar?o.Who:o.Other;
            if(o.Id!=0 || !ConfirmedWar(client,o.Third))return false;
            var f=W.Fronts[client,o.Third];
            return o.Front139c(f.Start,f.First);
        }

        // L’écran du bénéficiaire ne reçoit ni solde étranger ni liste de cibles.
        // Un obstacle passager ne vaut jamais refus de l'offre par le bénéficiaire.
        bool AppuiDisponible139c(Appeal a){
            if(W.Turn>=a.Due || !SameConflict(a) || !EligibleFront(a.Helper,a.Client,a.Target))return false;
            if(a.Run==null)return CanAssist(a.Helper,a.Client,a.Mode,a.Amount);
            var r=a.Run;
            return r.Stage==RunStage.Proposed && SupportValid(a) &&
                (r.Previous==0 || S.Calls.Any(x=>x.Id==r.Previous && x.Run?.Paused==true && SupportValid(x))) &&
                MoyensAppui139c(a);
        }
        bool MoyensAppui139c(Appeal a)=>AffordSupport(a.Helper,a.Client,a.Run.Initial,a.Run.Money) &&
            CheckTargets(a.Helper,a.Client,a.Run);

        bool Invitation139c(Rule r,int siege)=>r!=null && r.Attend139c(siege,W.Turn) &&
            W.AtPeace(siege,r.Issuer) && W.Met(r.Issuer,r.Target) && InteretCommercial139h(siege,r)==true;
    }
}
