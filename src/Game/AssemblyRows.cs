using System;
using UnityEngine;

namespace Concert {
    public sealed partial class Plugin {
        const int VisibleCases108=5;
        AssemblyRoll108 assemblyRoll108;
        AssemblyRoll108 Roll108(Panel p){
            if(assemblyRoll108==null || !assemblyRoll108.Current(p)){
                assemblyRoll108=new AssemblyRoll108(p);
                appels132=Array.FindAll(assemblyRoll108.Rows,row=>!row.Native && p.Sessions[row.Index].CanCall);
            }
            return assemblyRoll108;
        }
        void ChangeCase108(){
            int first=assemblyFirst,saved=premiereListe132;
            bool choix=choixFront132;
            ChangeSheet();page=0;assemblyFirst=first;
            choixFront132=choix;premiereListe132=saved;
            GUI.FocusControl(null);
        }
        bool BackToCases108(Panel p,bool native,int index){
            if(!BackAt108(43,!native && inPane98?118:180,L.F("List15")))return false;
            if(!native && !p.Sessions[index].CanCall)ListeComplete132();
            int row=Array.FindIndex(Lignes132(p),x=>x.Native==native && x.Index==index);
            if(row>=0)assemblyFirst=Rows.Reveal(assemblyFirst,row,VisibleCases108);
            ChangeCase108();
            return true;
        }
        void AssemblyHeader108(Panel p){
            if(Event.current.type!=EventType.Repaint || WideVote115(p))return;
            var roll=Roll108(p);
            void Counter(int x,int width,string label,int count,bool pending=false){
                if(x>43)Tile(new Rect(x-19,130,1,24),new Color32(193,208,217,69),0);
                Caps(new Rect(x,123,width-53,37),label,Quiet,11.3f,TextAnchor.MiddleLeft);
                Legend(new Rect(x+width-52,123,52,37),Units(count),roman??medium??regular,
                    pending && count>0?Gold:White,21,.35f,TextAnchor.MiddleRight,16);
            }
            Counter(43,196,L.F("A016"),p.Sessions.Length);
            Counter(277,174,L.F("E047"),p.Rulings.Length);
            Counter(489,311,L.F("VPending"),roll.Pending,true);
            if(caseRuling>=0)Cue(835,132,Aides128.Congres(true));
        }
        void CaseEmpire108(int id,int x,int y,string caption){
            var seal=new Rect(x,y+7,44,44);
            if(!MedalLeader132(id,seal))Icon(0,seal,Quiet);
            bool roleLong139=RunWidth(medium??plain??regular,Layout.Caption(caption),10.1f,.6f)>145;
            SingleLine(roleLong139?new Rect(x+49,y+1,146,23):new Rect(x+49,y+4,146,27),NameOf(id),roman??medium??regular,White,16);
            Caps(roleLong139?new Rect(x+49,y+24,146,34):new Rect(x+49,y+30,146,22),caption,Quiet,10.1f,TextAnchor.MiddleLeft,.6f);
            PlayerHover(new Rect(x,y+3,195,52),id);
        }
        void AssemblyList108(Panel p){
            if(ArchiveDesk132(p))return;
            if(Demander132(p))return;
            var rows=Lignes132(p);
            if(rows.Length==0){
                if(inPane98)LevelInfo100();
                else EmptyCommerce(4,L.F("C029"),L.F("CallHint151"));
                return;
            }
            assemblyFirst=ScrollRows(assemblyFirst,rows.Length,VisibleCases108,new Rect(39,215,831,300));
            int end=Math.Min(rows.Length,assemblyFirst+VisibleCases108);
            for(int at=assemblyFirst;at<end;at++){
                var row=rows[at];
                int y=216+60*(at-assemblyFirst);
                var area=new Rect(42,y,812,58);
                var r=row.Native?p.Rulings[row.Index]:null;
                var h=row.Native?null:p.Sessions[row.Index];
                string key=row.Native?"ruling#"+r.Id+"#"+r.Other:"conflict#"+h.Target+"#"+h.Victim+"#"+h.Since+"#"+h.Id;
                if(Tap(area,key)){
                    int other=row.Native?r.Other:VoteReading.Contact(p,h);
                    if(!viaDiplomacy || other==visit.Target || RequestVisit(p,other)){
                        ChangeCase108();
                        if(row.Native)caseRuling=r.Id;
                        else{SelectHearing(h);page=row.Index;}
                    }
                    return;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                bool hover=area.Contains(Event.current.mousePosition),pending=row.Due!=int.MaxValue;
                bool linked=at>assemblyFirst && row.Continues;
                bool next=at+1<rows.Length && rows[at+1].Continues;
                if(at>assemblyFirst)Rule(y-2,linked?363:42,linked?491:812);
                // Continue the target column between wars. Every victim still
                // owns a complete, independently clickable row.
                if(row.Continues || next){
                    int top=linked?y-2:y;
                    Tile(new Rect(43,top,308,y+58-top),new Color32(17,35,58,98),0);
                    Tile(new Rect(43,top,2,y+58-top),Brass,0);
                }
                if(hover)Tile(area,new Color32(109,138,169,74),4);
                Icon(4,new Rect(88,y+5,23,23),row.Native?Teal:Brass);
                Caps(new Rect(49,y+30,101,22),L.F(row.Native?"E047":"A016"),row.Native?Teal:Brass,10.5f);
                CaseEmpire108(row.Native?p.Who:h.Target,158,y,L.F(row.Native?(r.MustReply?"RulingLost15":"RulingWon15"):"Target16"));
                CaseEmpire108(row.Native?r.Other:h.Victim,366,y,L.F(row.Native?(r.MustReply?"RulingWon15":"RulingLost15"):"Victim16"));
                if(pending)Alert(571,y+29,"!",8);
                string state=row.Native?RulingText.Status(r):MotionText108.State(h,p.Turn);
                string when=row.Native?RulingText.When(r,p.Turn):MotionText108.When(h,p.Turn);
                if(!row.Native && !h.CanCall && h.Requester>=0 && h.Requester!=p.Who &&
                    (p.Who==h.Victim || p.Who==h.Target) && p.Turn<h.Closing)
                    when=VoteReading.Byline(h,id=>Person(p,id));
                Legend(new Rect(587,y+3,239,when.Length==0?52:26),state,plain??regular,White,14,.26f,TextAnchor.MiddleLeft,11);
                Legend(new Rect(587,y+29,239,26),when,plain??regular,pending?Gold:Quiet,13.3f,.26f,TextAnchor.MiddleLeft,11);
                Legend(new Rect(831,y,20,58),"›",plain??regular,hover?White:Gold,22,0);
                if(hover && String.IsNullOrEmpty(emblemTip))Help(area,row.Native?RulingHint(p,r):MotionHint(p,h)+(h.CanCall || h.Target==p.Who?"":"\n"+Saisine132.Delai(h.Until)));
            }
        }
    }
}
