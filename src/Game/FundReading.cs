using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // Whole rows respond to the pointer, without acquiring a command or a tab gesture.
        void FundHighlight(Rect area){
            float light=ControlLight(area,"Fund");
            if(light>0)Tile(area,new Color32(175,206,227,(byte)(31*light)),3);
        }
        void FundFact(int x,string label,string value,string hint,Color tone){
            var box=new Rect(x,275,202,60);
            var caption=Rows.Fit(Layout.Caption(label),193,t=>RunWidth(medium??plain??regular,t,9.5f,.72f));
            Caps(new Rect(x+3,277,196,22),caption,Quiet,10.2f,TextAnchor.MiddleCenter,.72f);
            Legend(new Rect(x+3,300,196,32),value,plain??regular,tone,16,.3f,TextAnchor.MiddleCenter,11);
            Help(box,hint);
        }
        void FundAmount(int x,string key,int n,bool gold,string tip,int width=196){
            var box=new Rect(x,169,width,46);
            string caption=L.F(key);
            Caps(new Rect(x+3,170,width-6,19),caption,Quiet,10.5f,TextAnchor.MiddleCenter,.85f);
            Legend(new Rect(x,188,width,27),(width==196?Units(n):n.ToString("N0",L.Culture)),plain??regular,gold?Gold:White,17,.4f);
            Help(box,Tip16.Card(caption,Tip16.Strong((width==196?Units(n):n.ToString("N0",L.Culture)))+"\n"+tip));
        }
        void FundOverview(Panel p,bool ring=false){
            bool grand=ring && GrandeTribune128;
            int start=grand?376:ring?236:42, step=grand?119:ring?155:206, width=grand?118:ring?150:196;
            FundAmount(start+0*step,"VReserve",p.Reserve,false,L.F("PoolBalance"),width);
            FundAmount(start+1*step,"VFree",p.Free,true,L.F("PoolFree",Tip16.Strong(Units(p.Reserved)),Tip16.Strong(Units(p.Exiting)),Tip16.Strong(Units(p.Buffer)))+"\n"+L.F("B039"),width);
            FundAmount(start+2*step,"VLoans",p.FundLoans,false,L.F("PoolBalance")+"\n"+p.Risk103+"\n"+L.F("RecoveryTip103"),width);
            FundAmount(start+3*step,"VQuota",p.Quota,false,L.F("PoolOwn")+"\n"+L.F("FundLimits103")+"\n"+L.F("VWeights")+"\n"+(p.Quota>0?p.ExitHint103+"\n":"")+L.F("FundEffect101"),width);
            Tile(new Rect(start,ring?214:219,853-start,1),Color.white,1,thread);
        }
        void FundBar(int x,decimal amount,decimal mark,bool met,string label,string value,string hint){
            const int w=240;
            FundHighlight(new Rect(x-3,313,w+6,68));
            Color tone=met?Gold:White;
            Caps(new Rect(x,313,w,22),label,Quiet,10.3f,TextAnchor.MiddleLeft);
            Legend(new Rect(x,335,w,31),value,plain??regular,tone,17,.3f,TextAnchor.MiddleLeft,13);
            Tile(new Rect(x,369,w,4),Raised,2);
            if(amount>0)Tile(new Rect(x,369,w*Mathf.Clamp01((float)amount),4),met?Gold:Silk,2);
            if(mark>0)Tile(new Rect(x+w*Math.Min((float)mark,1f)-1,364,2,14),White,1);
            Help(new Rect(x-3,313,w+6,68),Tip16.Card(label,Tip16.Strong(value)+"\n"+hint));
        }
    }
}
