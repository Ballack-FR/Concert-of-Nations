using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // The tab itself is the hit target. It never leases a native command button.
        bool FinancePage(int index,string title,bool active,bool list=false,bool news=false,string tip=null,int commerce=0,bool back=false){
            var box=tab==7 && !list && commerce==0?OngletFonds132(index):commerce>0?FinanceTabs.Commerce(index,commerce,back):tab==6 && !list?FinanceTabs.Credit108(index):FinanceTabs.Area(index,list);
            bool scrutin=tab==9 && ruleMode==3 && commerce>0;
            if(scrutin)box=new Access.Box(42+189*index,120,185,45);
            var hit=new Rect(box.X,box.Y,box.W,box.H);
            bool tapped=Tap(hit,title,false,(list?"list/":"finance/")+index);
            if(Event.current.type!=EventType.Repaint)return tapped;
            float light=ControlLight(hit,title);
            bool hover=light>0;
            bool down=hover && PressedHere(hit,title);
            var name=FinanceTabs.Caption(box,news);
            var face=medium??plain??regular;
            float size=list?10.3f:10.8f,spacing=list?.60f:.84f;
            string full=Layout.Caption(title);
            float Measure(string s)=>RunWidth(face,s,9.5f,spacing*9.5f/size);
            string shown=full;
            float width=RunWidth(face,full,size,spacing);
            if(width>name.W-2 && Measure(full)>name.W-2){
                var lines=FinanceTabs.Title108(full,name.W-2,Measure);
                shown=String.Join("\n",lines);
                width=0;
                foreach(string line in lines)width=Math.Max(width,Measure(line));
            }
            var ink=active?Gold:hover?White:list?Silk:White;
            if(index==0)Rule(box.Bottom-1,box.X,scrutin?189*commerce-4:commerce==2?496:commerce>=3?776:list?812:tab==6?578:614);
            else Tile(new Rect(box.X-2.5f,hit.center.y-7,1,14),new Color32(200,215,230,65),0);
            if(hover)Tile(hit,down?new Color32(19,38,61,146):new Color32(128,157,184,(byte)(45*light)),2);
            Legend(new Rect(name.X,name.Y,name.W,name.H),shown,face,ink,size,spacing,TextAnchor.MiddleCenter,9.5f);
            if(active || hover){
                var bar=FinanceTabs.Underline(box,width);
                float span=bar.W*(active?1:.6f+.4f*light);
                Tile(new Rect(bar.X+(bar.W-span)/2,bar.Y,span,bar.H),active?Gold:Silk,0,thread);
            }
            if(news)MarketDot(box.Right-11,box.Y+9);
            if(hover && String.IsNullOrEmpty(tip))tip=TabHelp96.Finance(tab,index,list,title);
            if(hover && (shown.EndsWith("…",StringComparison.Ordinal) || !String.IsNullOrEmpty(tip)))
                Help(hit,!shown.EndsWith("…",StringComparison.Ordinal) || Tip16.Titled(tip)?tip:String.IsNullOrEmpty(tip)?title:title+"\n"+tip);
            return tapped;
        }
    }
}
