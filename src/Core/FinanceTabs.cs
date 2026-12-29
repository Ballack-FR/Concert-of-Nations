using System;
namespace Concert {
    static class FinanceTabs {
        // Reserve the same track on list and detail pages. The fourth tab never jumps.
        internal static readonly Access.Box Back108=new Access.Box(30,126,34,34);
        internal static Access.Box Credit108(int index){
            return index<0 || index>=3?default:new Access.Box(76+194*index,120,190,45);
        }
        internal static Access.Box Area(int index,bool list=false){
            if(index<0 || index>=(list?4:3))return default;
            return list?new Access.Box(42+204*index,177,200,35):new Access.Box(42+206*index,120,202,45);
        }
        internal static Access.Box Commerce(int index,int count,bool back=false){
            if((count<2 || count>5) || index<0 || index>=count)return default;
            int stride=count==2?250:780/count;
            return new Access.Box(76+stride*index,120,stride-4,45);
        }
        // Keep counts with the final word and avoid a whole line for "(3)".
        internal static string[] Title108(string text,float width,Func<string,float> measure){
            if(measure(text)<=width)return new[]{text};
            float score=float.MaxValue;
            string[] best=null;
            for(int i=1;i<text.Length-1;i++){
                if(text[i]!=' ' || text[i-1]==' ')continue;
                string a=text.Substring(0,i),b=text.Substring(i+1).TrimStart();
                if(b.Length==0)continue;
                float left=measure(a),right=measure(b);
                if(left>width || right>width)continue;
                float cost=Math.Abs(left-right);
                if(b[0]=='(' || Char.IsDigit(b[0]))cost+=width;
                if(cost>=score)continue;
                best=new[]{a,b};score=cost;
            }
            return best??Layout.Lines(text,width,2,measure);
        }
        internal static Access.Box Underline(Access.Box area,float title){
            float width=Math.Min(area.W-20,Math.Max(52,title+19));
            return new Access.Box(area.X+(area.W-width)/2,area.Bottom-2,width,2);
        }
        internal static Access.Box Caption(Access.Box area,bool marked){
            int pad=marked?21:8;
            return new Access.Box(area.X+pad,area.Y+1,area.W-2*pad,area.H-4);
        }
    }
}
