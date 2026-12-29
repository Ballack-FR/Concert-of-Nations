using System;

namespace Concert {
    sealed partial class Council {
        internal int Horizon135(int who,bool programme){
            int h=programme?(W.Speed<1000?4:W.Speed<1500?5:6):(W.Speed<1000?2:3);
            return Math.Min(programme?6:3,h+(W.Countries[who].Wars>0?1:0));
        }

        // Hypothèse de règlement à date. L'échéance initiale inclut les arriérés.
        // On ne modifie ni le prêt, ni ses coupons, ni le calendrier du moteur.
        long[] Calendrier135(int who,int horizon){
            var sommes=new long[horizon];
            foreach(var l in S.Loans){
                if(l.Debtor!=who || !l.Outstanding || l.Program==0 && !W.AtPeace(who,l.Creditor))continue;
                int t=Math.Max(0,l.Next-W.Turn-1);
                if(t>=horizon)continue;
                sommes[t]+=l.Instalment();
                if(l.Status==Phase.Missed || l.Period+1>=l.Length)continue;
                int pas=l.Amount/l.Length;
                int reste=Math.Max(0,l.Balance-l.Arrears-pas);
                for(int k=l.Period+1;++t<horizon && reste>0 && k<l.Length;k++){
                    int part=k+1==l.Length?reste:Math.Min(pas,reste);
                    sommes[t]+=part+(long)l.Coupon(k,reste);
                    reste-=part;
                }
            }
            return sommes;
        }

        // Les deux premières tranches ont le même montant entier. Tout reliquat
        // reste à la dernière. On mesure le manque avant le financement envisagé.
        internal static long Total135(long trou,int parts){
            return parts==3?trou:3*((trou+parts-1)/parts);
        }

        // Simple conseil privé. L'admissibilité, le plafond et l'ordre restent ceux du Fonds.
        internal int Conseil135(int who,bool programme,int limite){
            int minimum=FundRule16.Minimum(programme);
            if(limite<minimum || !W.Active(who))return 0;
            int net=W.Countries[who].Net,service=Service(who);
            long cash=W.Bank.Raw(who)/1000L;
            long manque=FundThreshold(net,service)-cash;
            if(manque<FundRule16.Minimum(false))return 0;
            int h=Horizon135(who,programme);
            long prudent=S.NetPrudent135(who,W.Turn,net);
            long libre=Math.Max(0L,prudent-service);
            // Un quart du flux libre par tour supplémentaire, au plus la moitié du manque.
            long marge=Math.Min(manque/2,libre*(h-1)/4);
            long besoin=manque+marge;
            long solde=cash,coussin=Math.Max(50L,prudent);
            var echeances=Calendrier135(who,h);
            for(int t=0;t<h;t++){
                solde+=prudent-echeances[t];
                // Le programme ne livre qu'un tiers par tranche, à deux tours d'intervalle.
                int facteur=programme?(t<2?1:t<4?2:3):3;
                long trou=Math.Max(0L,coussin-solde);
                besoin=Math.Max(besoin,Total135(trou,facteur));
            }
            // Ne pas amplifier une demande si même la première échéance existante
            // est hors de portée, si le flux libre est nul ou après une perte récente.
            int memoire=2*Duration(15);
            bool incident=FundLossHistory(who,out int dernier)>0 && W.Turn-dernier<memoire;
            // Une régularisation après trois impayés rétablit l'accès, sans
            // justifier immédiatement une marge supplémentaire sur le conseil.
            if(!incident)foreach(var l in S.Loans){
                if(l.Program>0 && l.Debtor==who && l.Misses>=3 && l.Last>=0 && W.Turn-l.Last<memoire){
                    incident=true;break;
                }
            }
            if(libre==0 || cash+prudent<service || incident){
                long reference=programme?Math.Max(30L,Math.Abs((long)net)*2+service/2):manque;
                besoin=Math.Min(besoin,reference);
            }
            return (int)Math.Min(limite,Math.Max(minimum,besoin));
        }
    }
}
