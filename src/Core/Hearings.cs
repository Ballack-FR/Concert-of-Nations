using System;
using System.Collections.Generic;
using System.Linq;
namespace Concert {
    // Projection for one seat. The ballot array never crosses into Unity.
    sealed partial class Hearing {
        internal int OriginalAttacker119=-1;
        internal int Requester=-1,Reader=-1;
        internal int Id,Target,Victim,Since,Closing,Until,Needed,MyVote,Level,Support,Strategic,AllImports,Luxe139;
        internal bool CanCall,CanVote,Bound;
        internal int[] Parties=new int[0];
        internal MandateImpact[] Effects=Array.Empty<MandateImpact>();
        static string Mark(int level)=>level==3?"III":level==2?"II":"I";
        internal string VisibleSignature(Panel p,int seat,int count,int signer,Func<int,bool> introduced){
            if(!EmpireLabels.Visible(p,seat,signer,count,introduced) ||
               !EmpireLabels.Visible(p,seat,Target,count,introduced))return "";
            return Signature(seat,signer);
        }
        internal string Signature(int who,int signer){
            if(who<0 || who!=Reader || Level<=0 || Array.IndexOf(Parties,signer)<0)return "";
            string text=L.F("Signed93",Mark(Level));
            if(who==signer && Bound)text=L.F("Vote15")+"   "+Mark(MyVote)+"    "+text;
            if(Level==1)return text+"\n"+VoteReading.Level(Level);
            var row=Effects.FirstOrDefault(e=>e.Signer==signer);
            return text+"\n"+(row==null?L.F("Private93"):row.Detail(Level));
        }
    }
    sealed partial class Panel {
        internal Hearing[] Sessions=new Hearing[0];
    }
    sealed partial class Council {
        bool OriginalWar(int actor,int victim){
            if(!Rules109.Enabled(Modules109.Congress) || !W.CongressOpen || !ConfirmedWar(actor,victim))return false;
            var front=W.Fronts[actor,victim];
            var other=W.Fronts[victim,actor];
            var support=InterventionFor(front,actor,victim);
            return front.First==actor && (support==null ||
                support.State==CallState.Fighting && support.First==support.Client) &&
                (other==null || other.First==actor && other.Start==front.Start);
        }
        // A rejection or an interrupted reading keeps the same six-turn
        // interval after the scheduled closing as an adopted mandate.
        bool ReferralPending(int actor,int victim){
            int start=W.Fronts[actor,victim].Start;
            return S.Resolutions.Any(r=>r.Attacker==actor && r.Defender==victim &&
                r.WarStart==start && W.Turn<r.Until);
        }
        bool MayCall(int who,int actor,int victim){
            return OriginalWar(actor,victim) && (who==victim || ThirdParty(who,actor,victim)) && !ReferralPending(actor,victim) &&
                Enumerable.Range(0,W.Count).Count(i=>ThirdParty(i,actor,victim))>=2;
        }
        bool CongressOrder(Order o){
            if(!OriginalWar(o.Other,o.Third) || W.Fronts[o.Other,o.Third].Start!=o.ConflictTurn)return false;
            if(o.Action==Act.Summon)return o.Id==0 && Convene(o.Other,o.Third,o.Who)>0;
            return o.Action==Act.Ballot && S.Resolutions.Any(r=>r.Id==o.Id && r.Attacker==o.Other &&
                r.Defender==o.Third && r.WarStart==o.ConflictTurn) && CastResolution(o.Id,o.Amount);
        }
        // Do not infer the decision of a human ruler, even when they are the victim.
        void ReferWars(){
            if(!W.CongressOpen)return;
            for(int i=0;i<W.Count;i++)for(int j=0;j<W.Count;j++){
                if(!OriginalWar(i,j) || InterventionWar(W.Fronts[i,j],i,j) || ReferralPending(i,j))continue;
                var trial=new Resolution{Attacker=i,Defender=j};
                int requester=!W.Countries[j].Human && !Gov(j).Interim?j:-1;
                // Les initiatives tierces attendent deux tours complets. Aucun délai
                // supplémentaire ne s'applique à une saisine explicite ou à la victime.
                if(requester<0){
                    int debut=W.Fronts[i,j].Start;
                    if(W.Turn-debut<=2 || S.Resolutions.Any(r=>r.Attacker==i && r.Defender==j &&
                        r.WarStart==debut && W.Turn-r.Until<2))continue;
                }
                for(int k=0;requester<0 && k<W.Count;k++)
                    if(!W.Countries[k].Human && ThirdParty(k,i,j) && AgentVote(k,trial)>=2)requester=k;
                if(requester>=0 && Convene(i,j,requester)>0)return;
            }
        }
        void ShowCongress(Panel p){
            if(!W.CongressOpen)return;
            int me=p.Who;
            bool known(int i)=>i==me || W.Met(me,i);
            var list=new List<Hearing>();
            for(int i=0;i<W.Count;i++)for(int j=0;j<W.Count;j++){
                if(!known(i) || !known(j) || !OriginalWar(i,j))continue;
                var r=S.Resolutions.Find(x=>x.Attacker==i && x.Defender==j && SameWar(x) && W.Turn<x.Until);
                if(r==null && !MayCall(me,i,j)){
                    if(!ReferralPending(i,j)){
                        if(me==j || ThirdParty(me,i,j))p.tiersInsuffisants132=true;
                        else p.roleExclu132=true;
                    }
                    continue;
                }
                if(r!=null && me!=i && me!=j && r.Votes[me]==Resolution.Outside)continue;
                int seats=r==null?Enumerable.Range(0,W.Count).Count(k=>ThirdParty(k,i,j)):r.Votes.Count(x=>x!=Resolution.Outside);
                var h=new Hearing{Reader=me,Target=i,Victim=j,Since=W.Fronts[i,j].Start,Needed=Math.Max(2,seats/2+1),
                    MyVote=r==null?Resolution.Outside:r.Votes[me],CanCall=r==null,
                    Requester=r==null?me:known(r.Requester)?r.Requester:-1};
                var support=InterventionFor(W.Fronts[i,j],i,j);
                if(support!=null && known(support.Client))h.OriginalAttacker119=support.Client;
                if(r!=null){
                    h.TourPersonnel136=r.Tour136(me);
                    h.Id=r.Id;h.Closing=r.Closing;h.Until=r.Until;
                    h.CanVote=W.Turn<r.Closing && h.MyVote==Resolution.Silent && ThirdParty(me,i,j);
                    if(W.Turn>=r.Closing){
                        ProjeterVotes132(h,r,known);
                        h.Level=InForce(r);
                        h.Bound=h.Level>0 && h.MyVote>=h.Level;
                        h.Support=r.Votes.Count(v=>v>=Math.Max(1,h.Level));
                        if(h.Level>0){
                            h.Parties=Enumerable.Range(0,W.Count).Where(k=>known(k) && r.Votes[k]>=h.Level).ToArray();
                            h.Effects=ShowEffects(me,h,r);
                        }
                    }
                }
                if(me!=i && (h.CanVote || h.CanCall || h.Bound)){
                    // A second mandate can outlast the first. Quote what it could
                    // withhold from this seat's contracts, including suspended ones.
                    foreach(var f in Imports(me,i)){
                        if(f.Category==1 || f.Category==2)h.AllImports+=Math.Max(0,f.Delivered);
                        if(f.Category==1)h.Luxe139+=Math.Max(0,f.Delivered);
                        if(f.Category==2)h.Strategic+=Math.Max(0,Math.Min(f.Delivered,f.Bought));
                    }
                }
                list.Add(h);
            }
            p.Archives132=LireArchives132(me,known);
            p.Sessions=list.OrderByDescending(x=>x.CanVote).ThenByDescending(x=>x.Victim==me)
                .ThenByDescending(x=>x.Id).ToArray();
        }
    }
}
