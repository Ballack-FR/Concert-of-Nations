using System;
using Box=Concert.Access.Box;

namespace Concert {
    // This is a reading of the same visible quote as the click handler. No
    // extra legal placements, survey or inference from a missing quote.
    internal readonly struct AirPreview96 {
        internal readonly bool Known,Valid;
        internal readonly string Key;
        AirPreview96(bool visible,bool valid,string key){Known=visible;Valid=valid;Key=key;}
        internal static AirPreview96 Read(Panel p,AirPlot city,int tile,bool visible,bool local,AirPlot quote,
            Func<AirPlot,bool> shown=null,int hostPercent=0){
            if(tile<0 || !visible || p==null || city==null || city.Guest!=p.Who)
                return new AirPreview96(false,false,"AirFog96");
            if(!local){
                foreach(var a in p.AirPlots)if(a!=null && a.Visible && a.Valid && a.Guest==p.Who &&
                    a.Tile==tile && a.Host==city.Host && a.City!=city.City && shown!=null && shown(a))
                    return new AirPreview96(true,false,"AirOther96");
                return new AirPreview96(true,false,"AirCity96");
            }
            if(tile==city.Center)return new AirPreview96(true,false,"AirCenter96");
            if(quote==null || quote.Tile!=tile || !quote.Valid || !quote.Visible || !quote.Skilled ||
                !quote.ValidQuote || quote.Host!=city.Host || quote.Guest!=p.Who ||
                quote.City!=city.City || quote.Center!=city.Center)
                return new AirPreview96(true,false,"AirGround96");
            int cost=quote.Cost-AirProject.Share(quote.Cost,hostPercent);
            return new AirPreview96(true,true,AirportList.CanPayRent(p,cost)?"AirChoose96":"AirFunds96");
        }
        internal string Reason(string city)=>Key=="AirCity96"?
            (String.IsNullOrWhiteSpace(city)?L.F("AirFog96"):L.F(Key,city)):L.F(Key);
    }

    // Standalone hints live in screen coordinates, outside the fixed desk.
    static class FreeHelp96 {
        internal static Box MapCard(Box card)=>new Box(card.X,card.Y,card.W,card.H+29);
        internal static Box Place(Box view,Box panel,float mx,float my,float width,float height){
            const int gap=18;
            if(!(width>0 && height>0) || !view.Valid || width+16>view.W || height+16>view.H)return default;
            float left=view.X+8,right=view.Right-8-width,top=view.Y+8,bottom=view.Bottom-8-height;
            Box Try(float x,float y){
                var rect=new Box(Math.Max(left,Math.Min(right,x)),Math.Max(top,Math.Min(bottom,y)),width,height);
                return (panel.Valid && rect.Conflicts(panel)) ||
                    (mx>=rect.X-3 && mx<=rect.Right+3 && my>=rect.Y-3 && my<=rect.Bottom+3)?default:rect;
            }
            float side=mx+gap<=right?mx+gap:mx-width-gap;
            var fit=Try(side,my+gap);
            if(!fit.Valid)fit=Try(side,my-height-gap);
            if(!fit.Valid && panel.Valid)fit=Try(side,panel.Y-height-8);
            if(!fit.Valid && panel.Valid)fit=Try(side,panel.Bottom+8);
            if(!fit.Valid)fit=Try(mx-width*.5f,my-height-gap);
            if(!fit.Valid)fit=Try(mx-width*.5f,my+gap);
            return fit;
        }
        // Half-open intervals ensure a shared vertex counts once.
        internal static bool Span(float[] x,float[] y,float line,out float left,out float right){
            left=float.PositiveInfinity;right=float.NegativeInfinity;
            for(int i=0,j=5;i<6;j=i++){
                if((y[i]>line)==(y[j]>line))continue;
                float at=x[i]+(line-y[i])*(x[j]-x[i])/(y[j]-y[i]);
                left=Math.Min(at,left);right=Math.Max(at,right);
            }
            return right>left;
        }
    }
}
