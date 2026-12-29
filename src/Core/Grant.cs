using System;
using System.Linq;
namespace Concert {
    // Default keeps pre-0.11 contracts and player-authored offers valid.
    enum GrantPurpose { None, Appeal, Defence, Recovery, Routes, Balance, Repayment, Influence }
    sealed class GrantPlan {
        internal GrantPurpose Purpose;
        internal int Amount,Periods,Merit;
        internal bool Exclusive;
        internal static string Label(GrantPurpose purpose){
            switch(purpose){
                case GrantPurpose.Appeal:return "Répondre à une demande d’aide";
                case GrantPurpose.Defence:return "Soutenir un allié en guerre";
                case GrantPurpose.Recovery:return "Stabiliser un partenaire en crise";
                case GrantPurpose.Routes:return "Sécuriser un approvisionnement";
                case GrantPurpose.Balance:return "Contenir un adversaire commun";
                case GrantPurpose.Repayment:return "Rendre un service reçu";
                case GrantPurpose.Influence:return "Gagner de l’influence";
                default:return "";
            }
        }
    }
    sealed partial class Council {
        long Committed(int payer,int except=0){
            long aid=S.Aids.Where(a=>a.Id!=except && a.From==payer &&
                (a.Status==Phase.Current || a.Status==Phase.Waiting && a.By==payer))
                .Sum(a=>(long)a.Amount*(a.Periods-a.Paid));
            long rent=S.Ports.Where(a=>a.Guest==payer && a.Id!=except && a.Current(W.Turn))
                .Sum(a=>(long)a.Rent*(a.Start<0?a.Duration:Math.Max(0,a.Until-W.Turn-(a.Last==W.Turn?1:0))));
            return rent+aid+S.Loans.Where(l=>l.Id!=except && l.Creditor==payer && l.Initiator==payer &&
                l.Status==Phase.Waiting).Sum(l=>(long)l.Amount)
                +S.Calls.Where(a=>a.Id!=except && a.Helper==payer && a.Run?.Live==true && !a.Run.Paused)
                    .Sum(a=>(long)a.Run.Money*a.Run.Remaining)
                +S.Calls.Where(a=>a.Id!=except && a.Helper==payer && a.State==CallState.Offered).Sum(a=>(long)a.Amount);
        }
        // A cash proxy, a subsidy and a working-capital offer can address the same
        // shortage. Check a donor's own commitments only. A specific request can
        // still be assessed on its merits and assistance in kind remains possible.
        bool AlreadyHelping(int payer,int client){
            int since=W.Turn-Math.Max(3,Duration(5));
            return S.Calls.Any(a=>a.Helper==payer && a.Client==client && a.Mode==Effort.Funds &&
                    (a.Pending || a.Run?.Live==true || a.Changed>=since && (a.State==CallState.Sent || a.Unsolicited))) ||
                S.Aids.Any(a=>a.From==payer && a.To==client && (a.Live || a.Paid>0 && a.Last>=since)) ||
                S.Loans.Any(l=>l.Creditor==payer && l.Debtor==client && l.Replaces==0 &&
                    (l.Status==Phase.Waiting || l.Start>=0 && l.Start>=since));
        }
        // Only the donor's own commitments count. A request from a rival is
        // not a promise, and a loan is not a military alignment. Paid grants
        // still count on their last turn. Missions expire with their front.
        bool MilitaryCommitment115(Appeal a,int helper,int client,int enemy){
            return a.Helper==helper && a.Client==client && a.Target==enemy && SameConflict(a) &&
                (a.State==CallState.Offered && W.Turn<a.Due || a.State==CallState.Posted ||
                 a.State==CallState.Fighting || a.State==CallState.Sent);
        }
        bool ConflictingAid115(int payer,int payee){
            if(!Rules109.Enabled(Modules109.Support) || !W.Met(payer,payee))return false;
            // Legacy saves may already have both. Keep the existing grant and
            // suspend its opposing military payments, without changing past receipts.
            if(S.Aids.Any(a=>a.From==payer && a.To==payee && a.Status==Phase.Current))return false;
            return S.Calls.Any(a=>MilitaryCommitment115(a,payer,a.Client,payee));
        }
        bool BackedOpponent(int helper,int client,int enemy){
            if(!W.Met(helper,enemy) || !ConfirmedWar(client,enemy))return false;
            return S.Aids.Any(a=>a.From==helper && a.To==enemy &&
                    (a.Status==Phase.Current || a.Paid>0 && a.Last==W.Turn ||
                     a.Status==Phase.Waiting && a.By==helper && W.Turn<a.Opened+2)) ||
                S.Calls.Any(a=>MilitaryCommitment115(a,helper,enemy,client));
        }
        bool VoluntaryConflict(int helper,int client,int enemy){
            return BackedOpponent(helper,client,enemy) ||
                W.Fronts[client,enemy].First==client && AvoidOffence(helper);
        }
        bool AnsweredOnFront(int helper,int client,int enemy){
            return S.Calls.Any(a=>a.Helper==helper && a.Client==client && a.Target==enemy &&
                (a.Unsolicited || a.State==CallState.Sent || a.State==CallState.Fighting) && SameConflict(a));
        }
        long OutstandingFavour(int payer,int client){
            // Only paid instalments inside the memory window. A reciprocal grant
            // settles an earlier favour and cannot itself start a new chain.
            int since=W.Turn-Duration(12);
            var pair=S.Aids.Where(a=>a.Paid>0 && a.Last>=since &&
                (a.From==payer && a.To==client && a.Purpose==GrantPurpose.Repayment ||
                 a.From==client && a.To==payer && a.Purpose!=GrantPurpose.Repayment)).ToArray();
            if(pair.Length==0)return 0;
            var ids=new System.Collections.Generic.HashSet<string>(pair.Select(a=>a.Key));
            return S.Cash.Entries.Where(r=>r.Turn>=since && ids.Contains(r.Id))
                .Sum(r=>r.From==payer?-(long)r.Amount:r.Amount);
        }
        bool AvoidOffence(int payer){
            var me=W.Countries[payer];var policy=Gov(payer).Policy;
            return me.Has(16) || policy==Doctrine.Neutrality ||
                Risk(payer)<55 && !me.Has(8) && policy!=Doctrine.Loyalty;
        }
        // Only bilateral dealings, public crises, known conflicts and observed political effects.
        // The donor cannot inspect a foreign cash balance, income or hidden objectives.
        internal GrantPlan PlanGrant(int payer,int client,int budget,bool asked=false){
            if(budget<=0 || !W.AtPeace(payer,client) || Facing(payer,client) || W.Countries[payer].Human ||
               Gov(payer).Crisis || Gov(payer).Interim || !asked && AlreadyHelping(payer,client))return null;
            var me=W.Countries[payer];var them=W.Countries[client];var g=Gov(payer);
            int priority=Priority(payer,client),race=Rivalry(payer,client);
            bool friend=W.Friends(payer,client) || Shield(payer)?.Contains(client)==true;
            bool danger=them.Wars>0, distress=Gov(client).Crisis;
            var paid=S.Aids.LastOrDefault(a=>a.From==payer && a.To==client && a.Paid>0);
            var prior=S.Aids.LastOrDefault(a=>a.From==payer && a.To==client && a.By==payer &&
                (a.Status==Phase.Refused || a.Status==Phase.Expired || a.Status==Phase.Ended));
            if(!asked && prior!=null && W.Turn-prior.Opened<Duration(16))return null;
            if(paid!=null && W.Turn-paid.Last<Math.Max(3,Duration(7)))return null;
            long favour=OutstandingFavour(payer,client);
            bool returned=favour>0 && (paid==null || S.Aids.Any(a=>a.From==client && a.To==payer && a.Paid>0 &&
                a.Last>paid.Last && a.Purpose!=GrantPurpose.Repayment));
            // A leader knows who attacked a known neighbour. An alliance is
            // not a blank cheque to attack another ally or draw in a neutral.
            bool offensive=false,defensive=false,againstAlly=false;
            for(int j=0;j<W.Count;j++){
                if(!W.Met(payer,j) || !ConfirmedWar(client,j))continue;
                danger=true;
                if(BackedOpponent(payer,client,j))return null;
                if(W.Fronts[client,j].First==client){
                    offensive=true;
                    if(W.Friends(payer,j) || Shield(payer)?.Contains(j)==true)againstAlly=true;
                }else defensive=true;
            }
            if(againstAlly || offensive && !defensive && AvoidOffence(payer))return null;
            bool shared=false;
            for(int j=0;j<W.Count && !shared;j++)if(W.Met(payer,j) && ConfirmedWar(client,j) &&
                W.Fronts[client,j].First==j && !W.Friends(payer,j) && Shield(payer)?.Contains(j)!=true)
                shared=ConfirmedWar(payer,j) || g.LastEnemy==j && g.LastLoss>=0 || Rivalry(payer,j)>=15;
            int access=SupplyDependence(payer,client);
            bool vulnerable=danger || distress;
            GrantPurpose motive=GrantPurpose.None;
            int benefit=0;
            if(shared && priority>=-5){motive=GrantPurpose.Balance;benefit=58;}
            else if(friend && danger){motive=GrantPurpose.Defence;benefit=52;}
            else if(vulnerable && access>=25){motive=GrantPurpose.Routes;benefit=32+access/3;}
            else if(distress && (friend || me.Has(2) || g.Policy==Doctrine.Solidarity)){
                motive=GrantPurpose.Recovery;benefit=41;
            }else if(returned && (friend || me.Has(8) || priority>10)){motive=GrantPurpose.Repayment;benefit=32;}
            else if(asked && priority>=10 && (paid==null || paid.Effect>0 || paid.Purpose==GrantPurpose.None)){
                motive=GrantPurpose.Appeal;benefit=26;
            }else if(!asked && budget>=3 && !me.Has(64) && (me.Has(2) || g.Policy==Doctrine.Hegemony ||
                     friend && (me.Has(8) || g.Policy==Doctrine.Coalition)) &&
                     (friend || priority>=10 || g.Policy==Doctrine.Hegemony && race==0 && priority>=0)){
                // One modest overture. A follow-up requires a measurable return and room to gain.
                if(paid!=null && (paid.Effect<5 || W.Turn-paid.Last<Duration(14)))return null;
                if(S.Aids.Any(a=>a.From==payer && a.To==client && a.Purpose==GrantPurpose.Influence &&
                   (a.Status==Phase.Expired || a.Status==Phase.Refused) && a.Opened>=W.Turn-Duration(30)))return null;
                if(!friend && race>0 || race>=15 || S.Aids.Any(a=>a.From==payer && a.To==client && a.Live))return null;
                motive=GrantPurpose.Influence;benefit=paid==null?14:20+Math.Min(12,paid.Effect/2);
            }
            if(motive==GrantPurpose.None || asked && !FinanceWilling(payer,client))return null;
            if(!asked && (motive==GrantPurpose.Defence || motive==GrantPurpose.Balance) &&
               S.Calls.Any(a=>a.Helper==payer && a.Client==client && a.Mode==Effort.Funds && SameConflict(a)))return null;
            // Do not renew subsidies simply because a long war is still open.
            if(paid!=null && paid.Purpose==motive && paid.Effect==0 && !returned && !shared &&
               W.Turn-paid.Last<Duration(24))return null;
            int merit=benefit+priority/3-race/2-(me.Wars>0?14:0)-(me.Has(1)?6:0);
            // Only a discretionary bid for influence depends on the Congress response.
            if(motive==GrantPurpose.Influence)merit-=RulingLoss(payer,client);
            if(merit<16)return null;
            int periods=motive==GrantPurpose.Influence || motive==GrantPurpose.Repayment?2:3;
            int amount=Math.Min(500,budget);
            if(motive==GrantPurpose.Influence)amount=Math.Max(1,amount/(paid==null?3:2));
            else if(motive==GrantPurpose.Repayment)
                amount=Math.Min(amount,(int)Math.Min(500L,favour/periods));
            if(amount<1 || !asked && amount<Range(Math.Max(me.Era,them.Era),1,5))return null;
            return new GrantPlan{Purpose=motive,Amount=amount,Periods=periods,Merit=merit,
                Exclusive=!friend && motive==GrantPurpose.Influence && g.Policy==Doctrine.Hegemony && !me.Has(2)};
        }
    }
}
