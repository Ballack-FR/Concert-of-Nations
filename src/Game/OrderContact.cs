using System;
using System.Linq;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // A request sent to a third party gets its own audience instead of reusing the original portrait.
        int sideId,sideParty=-1;
        bool NamedOrder(Panel p,Order o){
            if(!DecisionAllowed(p,o) || viaDiplomacy && OrderContact.Collective109(o.Action) || !OrderContact.Allows(p,o,viaDiplomacy?visit.Target:-1,i=>LiveContact(p,i))){
                confirmKey="";message="La situation a changé. Examinez à nouveau la proposition avant tout envoi.";
                return false;
            }
            return true;
        }
        bool PartyButton(Panel p,int other,int x,int y,int w,int h,string label,bool active=false,int secondaryId=0){
            if(!viaDiplomacy || visit.Target==other)return Button(x,y,w,h,label,active);
            if(Button(x,y,w,h,L.F("VAudience"),true,LiveContact(p,other)) && RequestVisit(p,other) && secondaryId>0){
                ChangeSheet();sideId=secondaryId;sideParty=other;
                GUI.FocusControl(null);
            }
            return false;
        }
        void ThirdParty(Panel p){
            if(tab==9){Invitation139d(p);return;}
            if(!viaDiplomacy || visit.Target!=sideParty || !LiveContact(p,sideParty)){Choose(p,3);return;}
            bilateral=sideParty;
            bool available=p.Links.Any(x=>x.Empire==sideParty && x.Relation!=7);
            int original=-1;
            if(tab==6){
                var l=p.Loans.FirstOrDefault(x=>x.Id==sideId && x.Debtor==p.Who && x.Outstanding &&
                    x.Program==0 && x.Replaces==0 && x.Creditor!=sideParty);
                if(l==null || !LiveContact(p,l.Creditor)){Choose(p,3);return;}
                original=l.Creditor;
                People(91,126,755,36,L.F("Buyout",Mark(sideParty)),White,20,true);
                PaintedStrip107(ContractPicture105.Credit(l,p.Institution),new Rect(43,187,816,87));
                Text(58,207,362,49,L.F("Refinance",Units(l.Payoff())),Gold,20,true);
                People(48,283,791,40,Mark(sideParty)+"   →   "+Mark(original),White,17,true);
                Text(48,323,787,42,L.T("Le repreneur paie l’ancien prêteur, intérêts compris."),Quiet,14);
                Refinance(p,l,sideParty,available && !Terms.Interrupted(p,l),true);
            }else{ChangeSheet();return;}
            if(sideId>0 && BackAt108(45,127,NameOf(original)) && RequestVisit(p,original)){
                details=true;detailId=sideId;page=Array.FindIndex(p.Loans,l=>l.Id==sideId);
                sideId=0;sideParty=-1;
            }
        }
    }
}
