using System.Collections.Generic;
using System.Linq;
namespace Concert {
    // Keep global indices for letters, orders and filed proposals. A restriction
    // on a third-party corridor remains map context, never a bilateral dossier.
    readonly struct Trade109 {
        internal readonly int[] Active,Invitations;
        internal Trade109(Panel p,int partner){
            var active=new List<int>();
            var invitations=new List<int>();
            for(int i=0;i<p.Embargoes.Length;i++){
                var r=p.Embargoes[i];
                if(!r.Effective(p.Turn))continue;
                var pending=r.Issuer==p.Who?null:r.Partners.FirstOrDefault(v=>v.Who==p.Who && v.Answer==0);
                if(pending!=null){
                    if((partner==-1 || partner==r.Issuer) && EmbassyVisit.Known(p,r.Target) &&
                        EmbassyVisit.Known(p,r.Issuer) && pending.Since+2>=p.Turn)
                        invitations.Add(i);
                }else if(partner==-1 || r.Issuer==p.Who && r.Target==partner || r.Target==p.Who && r.Issuer==partner)
                    active.Add(i);
            }
            Active=active.ToArray();Invitations=invitations.ToArray();
        }
        internal static int FirstIndex(Panel p,int partner){
            var view=new Trade109(p,partner);
            return view.Invitations.Length>0?view.Invitations[0]:view.Active.Length>0?view.Active[0]:-1;
        }
        internal static int DefaultPage(Panel p,int partner)=>FirstIndex(p,partner)>=0?1:0;
        internal int Resolve(Panel p,int id,bool invitation){
            foreach(int i in invitation?Invitations:Active)if(p.Embargoes[i].Id==id)return i;
            return -1;
        }
    }
}
