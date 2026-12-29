using System;
using Box=Concert.Access.Box;
namespace Concert {
    internal struct Tribune100 {
        internal float Top,Scale,Left,Width,Article;
        internal bool Roster;
        internal bool Valid=>Scale>0;
        internal float Right=>Left+Width*Scale;
        internal float Bottom=>Top+(620-AgendaPane98.First)*Scale;
        // The illustration and its hint belong to the full room, outside the 904-unit article.
        internal Box Banner=>new Box(0,AgendaPane98.First,Width,54);
        internal static Box WindowBanner=>new Box(20,AgendaPane98.First,864,54);
        internal Box BannerTip(float x,float y,float width,float height)=>
            FreeHelp96.Place(new Box(0,AgendaPane98.First,Width,620-AgendaPane98.First),Banner,x,y,width,height);
        internal static Tribune100 Fit(AgendaPane98 pane,int w,int h,Box view,float firstButton,bool members){
            if(!pane.Valid || !view.Valid || w<=0 || h<=0)return default;
            float limit=Math.Min(firstButton-view.Y,view.H-Math.Min(view.H*.19f,146))*h/view.H-5;
            float scale=Math.Min(pane.Scale,(limit-pane.Top)/(620-AgendaPane98.First));
            if(scale<.64f)return default;
            float width=Math.Min(1376,(w-32)/scale);
            if(width<904)return default;
            bool roster=members && width>=1160;
            float pad=Math.Max(0,Math.Min(17*scale,limit-pane.Top-526*scale));
            return new Tribune100{
                Scale=scale,Top=pane.Top+pad,Left=(w-width*scale)/2,Width=width,
                Article=(width-904+(roster?246:0))/2,Roster=roster
            };
        }
        // Only measured native controls in the bottom part of this view.
        internal static bool Allows(Box view,Box b,float x,float y)=>
            view.Valid && b.Valid && b.Y>=view.Y+view.H*.65f && b.W<=view.W*.20f && b.H<=view.H*.30f &&
            x>=view.X && x<view.Right && y>=view.Y && y<view.Bottom &&
            x>=b.X && x<b.Right && y>=b.Y && y<b.Bottom;
    }
}
