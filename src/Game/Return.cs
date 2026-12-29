using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        Return117 return117;
        Order draft117;

        string Destination117(Panel p){
            if(return117?.Mail==true)return L.F("VMail");
            if(return117?.Garantie125==true)return LibelleGarantie31.Titre;
            if(return117?.Board40==true)return L.F("Board117");
            if(tab==8 && (pactMode==1 || pactMode==2))return SupportFor(p).Title(pactMode==2);
            if(tab==10){
                if(return117?.Tasks==true){
                    int remaining=Air31.Travail(p,return117.Peer,mineMode==2).Length;
                    if(remaining>0)return L.F("Tasks15",remaining);
                }
                if(mineMode==2)return Civil39;
            }
            return Air31.Titre(tab,mineMode);
        }
        void ReturnDecision117(Panel p){
            var origin=return117;
            if(viaDiplomacy && tab==10 && origin?.Tasks==true && origin.Peer<0){
                RequestMap119(p,origin,false,Air31.Page(tab,mineMode));return;
            }
            if(origin?.GlobalMail==true && viaDiplomacy){
                RequestMap119(p,origin,false);return;
            }
            if(tab==6 && origin?.Mail!=true && creditReturn!=null){
                if(!RetourEmission127(p))ReturnToLoans(p,p.LoanBook109(Peer109));return;
            }
            int mode=mineMode,defence=pactMode;
            Choose(p,Air31.Page(tab,mode));
            if(tab==10){
                if(mode==1 && origin?.Tasks==true && !viaDiplomacy)audienceHost115=origin.Peer;
                int filtre=mode==1?Mines34.Paire(Peer109,audienceHost115):Peer109;
                mineMode=origin?.Commerce(mode,Air31.Travail(p,filtre,mode==2).Length)??mode;
                if(origin!=null && !origin.Mail && (!origin.Tasks || mineMode==3 || mineMode==Air31.Taches)){
                    if(mineMode==2){portFirst=origin.First;registreCivil39=origin.Civil40;}
                    else mineFirst=origin.First;
                }
            }else if(tab==6){
                portfolio=true;creditMode=1;
                if(origin!=null && !origin.Mail)creditFirst=origin.First;
            }else if(tab==8){
                if(origin?.Garantie125==true && viaDiplomacy && origin.Peer==Peer109 && !visit.Waiting){
                    pactMode=0;garantieCible31=Peer109;position136=origin.Position136;return117=origin.Courrier125;
                    return;
                }
                if(origin?.Board40==true && !viaDiplomacy){
                    int rang=System.Array.FindIndex(p.Defence117,b=>b.Target==origin.BoardTarget40 && b.Since==origin.BoardSince40);
                    pactMode=0;showBoard117=rang>=0;
                    if(rang>=0){boardFront117=rang;boardFirst117=origin.First;}
                    return;
                }
                pactMode=defence;frontList=true;
                if(origin!=null && !origin.Mail)frontFirst=origin.First;
            }
            if(origin?.Mail==true){
                ShowMail115(p,true);mailView.First=origin.First;
            }
        }
        void ReturnMine117(Panel p){
            if(return117!=null)ReturnDecision117(p);
            else MineList(mineMode,true);
        }
        bool SubmitDraft117(Panel p,Order order){
            if(draft117!=null || !SubmitOrder(p,order))return false;
            draft117=order;GUI.FocusControl(null);return true;
        }
        void FollowDraft117(Panel p){
            if(draft117==null)return;
            if(draft117.Action==Act.ProposeAirport && airPlanning && airDraft!=null){
                SuivreChantier133(p);return;
            }
            int state=Return117.Draft(p,draft117,lastDecision,Peer109);
            if(state==AnswerSlip.Pending)return;
            draft117=null;
            if(state!=AnswerSlip.Recorded || tab!=10)return;
            // Only close the form once this exact order is present in the new panel.
            if(mineMode==0){
                ChangeSheet();mineChoice=null;page=0;
            }else if(mineMode==2)ReturnAirport117(p);
            GUI.FocusControl(null);
        }
    }
}
