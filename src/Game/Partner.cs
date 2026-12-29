using System;
using System.Linq;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.UI;
using UnityEngine;
using Scene=Amplitude.Mercury.Presentation.Presentation;
namespace Concert {
    public sealed partial class Plugin {
        readonly EmbassyVisit visit=new EmbassyVisit();
        AvatarPortraitPanel localPortrait,otherPortrait;
        LetterTicket reading;
        ReplyNote filed;
        bool sendVisit;
        int bilateral=-1;
        // L’accueil de la partie n’autorise aucune action bilatérale.
        bool accueilAudience127;
        bool Accueil127(Permit token,Panel p)=>token!=null && viaDiplomacy && !atCongress &&
            (fault!=null || token.Shows(p) && p.Revision<0);
        void ResetVisit(){
            accueilAudience127=false;
            return117=null;draft117=null;
            mapReturn119=null;retryUntil119=0;record119=null;
            visit.Clear();sendVisit=false;bilateral=-1;answering=null;reading=null;filed=null;sideId=0;sideParty=-1;revisionForm.Cancel();
            gesture.Cancel();confirmKey="";
        }
        bool LiveContact(Panel p,int other){
            if(!EmbassyVisit.Known(p,other))return false;
            var data=Snapshots.GameSnapshot?.PresentationData;
            return data!=null && data.LocalEmpireInfo.EmpireIndex==p.Who && data.EmpireInfo!=null &&
                other<data.EmpireInfo.Length && data.EmpireInfo[other].EmpireIndex==other &&
                data.EmpireInfo[other].IsAlive && Introduced(other);
        }
        int measuredWidth,measuredHeight;
        Access.Box PortraitLane(){
            if(!viaDiplomacy)return default;
            try{
                var view=Amplitude.UI.UIHierarchyManager.Instance?.MainFullscreenView;
                if(view!=null){
                    Access.Box Measure(Amplitude.UI.UIComponent c)=>c==null || c.UITransform==null ||
                        !c.UITransform.VisibleGlobally?default:ToBox(view.StandardizedRectToScreenRect(c.UITransform.GlobalRect));
                    var left=Measure(myBacking);var right=Measure(theirBacking);
                    var top=Measure(header);
                    if(!left.Valid)left=Measure(localPortrait);
                    if(!right.Valid)right=Measure(otherPortrait);
                    var lane=DiplomacyTheme.Between(Screen.width,Screen.height,left,right,top);
                    if(measuredWidth!=Screen.width || measuredHeight!=Screen.height){
                        measuredWidth=Screen.width;measuredHeight=Screen.height;
                        Logger.LogInfo("CONCERT AUDIENCE • cadre "+ToRect(top)+" • bords "+(int)left.Right+" / "+(int)right.X+" • place "+ToRect(lane));
                    }
                    return lane;
                }
            }catch{ /* The game can release the presentation while the session is closing. */ }
            return DiplomacyTheme.Between(Screen.width,Screen.height,default,default,default);
        }
        int PairNow(Panel p){
            if(!viaDiplomacy || !ReadyWindow(relations) || partnerIndex==null || changingEmpire==null ||
               !Active(localPortrait) || !Active(otherPortrait))return -1;
            var data=Snapshots.GameSnapshot?.PresentationData;
            if(data==null || permit==null || !permit.Shows(p) || data.GameID!=permit.Id || data.CurrentTurn!=p.Turn)return -1;
            var cursor=Snapshots.DiplomaticCursorSnapshot?.PresentationData;
            if(cursor==null)return -1;
            var pair=EmbassyVisit.Pair(p,SwitchingPartner(),(int)partnerIndex.GetValue(relations),
                cursor.MyEmpireIndex,cursor.OtherEmpireIndex,localPortrait.EmpireIndex,otherPortrait.EmpireIndex);
            return pair>=0 && LiveContact(p,pair)?pair:-1;
        }
        bool Presentable(Panel p){
            if(mapReturn119!=null)return false;
            if(accueilAudience127)return Accueil127(permit,p);
            if(visit.Target<0)return !viaDiplomacy && !Showing(relations);
            return visit.Ready(p,PairNow(p));
        }
        bool DecisionAllowed(Panel p,Order command=null){
            if(!open || accueilAudience127 || fault!=null || p==null || p.Revision<0)return false;
            if(p!=panel){if(reading!=null)ReviewAgain();return false;}
            if(!Presentable(p))return false;
            var fresh=ReadPermit();
            if(fresh==null || !fresh.Shows(p) || !fresh.SameSeat(permit) || !ToolsPermit(false))return false;
            if(bilateral>=0 && (!LiveContact(p,bilateral) || viaDiplomacy && visit.Target!=bilateral))return false;
            if(filed!=null && (filed.Tab!=tab || filed.Page(p,out int mode)!=page || tab==8 && mode!=pactMode))return false;
            return reading==null || reading.Allows(p,visit,tab,page,bilateral,command?.Id);
        }
        // Reset terms, never the dossier chosen in the inbox, the register or a front.
        int draftParty=-1;
        void BindDraft(int other){
            if(other<0 || draftParty==other)return;
            draftParty=other;feedbackOrder=null;
            amount="25";periods="3";exclusive=false;
            principal="100";coupon="2";tenor="5";
            mineFee="5";mineLength="12";mineShare=75;
            aidContext="";contribution="25";restrictionLength="6";
            confirmKey="";confirmTurn=confirmRev=-1;revisionForm.Cancel();
            ResetLeaseView();ResetConversation();
            gesture.Cancel();GUIUtility.keyboardControl=0;
        }
        // Only a user click can request a change. Unity performs it in Update, never during layout.
        bool RequestVisit(Panel p,int other){
            if(!open || p!=panel || !Presentable(p) || !LiveContact(p,other))return false;
            if(visit.Target==other)return true;
            if(!visit.Begin(p,other,clock.ElapsedMilliseconds))return false;
            BindDraft(other);stance=-1;sendVisit=true;
            return true;
        }
        void FollowVisit(Permit token,bool blocked){
            if(!open){if(visit.Target>=0 || mapReturn119!=null)ResetVisit();return;}
            var p=panel;
            if(!blocked && mapReturn119!=null){FollowMap119(p,token);return;}
            if(blocked || (!visit.Waiting && !shortcut)){
                ResetVisit();open=false;return;
            }
            if(accueilAudience127){
                if(Accueil127(token,p))return;
                // Après activation, attacher exclusivement le portrait natif à jour.
                int target=viaDiplomacy && token.Shows(p)?PairNow(p):-1;
                if(target<0 || !visit.Attach(p,target)){open=false;ResetVisit();return;}
                accueilAudience127=false;fromPartner=target;OpenDesk();
            }
            if(visit.Target<0){
                if(viaDiplomacy || Showing(relations)){open=false;ResetVisit();}
                return;
            }
            try{
                if(!token.Shows(p) || !LiveContact(p,visit.Target)){open=false;return;}
                if(sendVisit){
                    sendVisit=false;
                    var fresh=ReadPermit();
                    var controller=Scene.PresentationCursorController;
                    if(fresh==null || !fresh.SameSeat(token) || !fresh.Shows(p)){open=false;return;}
                    if(controller==null || !controller.ChangeToDiplomaticCursor(visit.Target)){
                        if(return117?.GlobalMail==true)RequestMap119(p,return117,true);
                        else open=false;
                        return;
                    }
                }
                bool wasWaiting=visit.Waiting;
                var now=clock.ElapsedMilliseconds;
                if(return117?.GlobalMail==true && visit.TimedOut(p,now)){
                    RequestMap119(p,return117,true);return;
                }
                int state=visit.Observe(p,PairNow(p),now,Time.frameCount);
                if(state==EmbassyVisit.Close){open=false;return;}
                if(state==EmbassyVisit.Match && wasWaiting){
                    selected=fromPartner=visit.Target;
                    Logger.LogInfo("CONCERT AUDIENCE • portrait confirmé "+selected);
                    position=Rect.zero;
                    countryFirst=Rows.Reveal(countryFirst,Array.FindIndex(p.Links,l=>l.Empire==selected)+(tab==4?1:0),CountryRows);
                    gesture.Cancel();confirmKey="";
                }
            }catch(Exception e){
                Logger.LogWarning("CONCERT • audience interrompue • "+e.GetType().Name);open=false;
            }finally{if(!open)ResetVisit();}
        }
        // On the map the desk is neutral. In diplomacy a different record needs a new audience.
        bool Bilateral(Panel p,int other){
            bilateral=other;
            if(visit.Waiting)return false;
            if(!viaDiplomacy || other==visit.Target){BindDraft(other);return true;}
            People(254,261,405,48,Mark(other),White,20,true);
            if(Button(351,326,202,34,L.T("Ouvrir le dossier"),true,LiveContact(p,other)))
                RequestVisit(p,other);
            return false;
        }
        void SelectNeighbour(Panel p,int other){
            int credit=creditMode,mines=mineMode,defence=pactMode;
            bool imports=!mailView.Active && tab==9 && ruleMode==2,measures=!mailView.Active && tab==9 && ruleMode==1;
            ChangeSheet();ResetForms();ClearPreview();message="";
            if(mailView.Active)tab=5;
            BindDraft(other);bilateral=-1;selected=other;
            mineChoice=null;mineFirst=0;
            Choose(p,Air31.Page(tab,mines),false);
            if(tab==6){creditMode=credit;page=creditMode==2?0:CreditSeat(p);}
            if(tab==8)FocusDefence(p,other,defence);
            if(tab==10)mineMode=mines;
            if(imports)OpenImports99(other);
            else if(measures){ruleMode=1;page=Trade109.FirstIndex(p,other);}
            else if(tab==9){ruleMode=0;page=Math.Max(0,Array.FindIndex(p.Links,l=>l.Empire==other));}
            GUIUtility.keyboardControl=0;
        }
        void ChangeSheet(){FermerGuide128();garantieCible31=-1;lecteur122=-2;
            pendingFund119=null;record119=null;retryUntil119=0;
            return117=null;draft117=null;ResetMineBatch117();
            tradeId109=aidId109=0;
            feedbackOrder=null;ResetHearing();ResetPort();
            listKeys.Clear();dragButton=-1;ResetLeaseView();ResetCreditView();ResetSupport();
            answering=null;reading=null;filed=null;sideId=0;sideParty=-1;confirmKey="";gesture.Cancel();details=false;revisionForm.Cancel();
        }
        void FollowQuestion(Panel p){
            if(filed!=null){
                int k=filed.Page(p,out int mode);
                if(k<0 || filed.Tab!=tab || (tab==8 && mode!=pactMode)){
                    ChangeSheet();tab=3;page=0;GUI.FocusControl(null);return;
                }
                if(page!=k){page=k;confirmKey="";gesture.Cancel();GUI.FocusControl(null);}
            }
            if(reading==null)return;
            var item=reading.Resolve(p,false);
            bool same=item!=null && item.Tab==tab && (tab==1 ||
                tab==6 && creditMode==1 || tab==7 && fundMode==2 || tab==8 && pactMode==item.Mode ||
                tab==9 && ruleMode==(item.Mode==3?3:1) || tab==10 && mineMode==(item.IsAirport?2:1));
            if(!same){
                if(item==null && return117?.GlobalMail==true && viaDiplomacy){
                    RequestMap119(p,return117,false);return;
                }
                if(item==null && tab==10 && return117?.Tasks==true &&
                   (return117.Peer<0 || !viaDiplomacy || return117.Peer==Peer109)){
                    reading=null;
                    ReturnDecision117(p);
                    return;
                }
                int premier40=item==null && return117?.Mail==true && return117.Peer==Peer109?return117.First:0;
                ChangeSheet();
                if(item==null){
                    tab=viaDiplomacy?5:3;page=0;
                    if(!mailView.Active){ShowMail115(p,true);mailView.First=premier40;}
                }
                return;
            }
            if(page!=item.Index){
                if(gesture.Replaced(p))ReviewAgain();
                page=item.Index;confirmKey="";gesture.Cancel();
            }
        }
    }
}
