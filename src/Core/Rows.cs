using System;
using System.Globalization;
using System.Linq;

namespace Concert {
    // Unity can replay an IMGUI window several times. One list owns the keyboard
    // only while it can scroll and its last eligible paint is still current.
    sealed class ListKeys {
        int painted=-2,held;
        long repeatAt;
        internal bool Recent(int frame){return painted==frame || painted==frame-1;}
        internal void Clear(){painted=-2;held=0;}
        internal int Step(int frame,long now,int pressed,int down){
            if(painted==frame)return 0;
            if(!Recent(frame))held=0;
            painted=frame;
            if(pressed!=0){
                held=pressed==1 || pressed==-1?pressed:0;
                repeatAt=now+350;
                return pressed;
            }
            if(down!=held)held=0;
            if(held==0 || now<repeatAt)return 0;
            repeatAt=now+90;
            return held;
        }
    }

    static class Rows {
        internal static int Move(int first,int delta,int count,int visible){
            return (int)Math.Max(0L,Math.Min((long)first+delta,Math.Max(0,count-visible)));
        }
        internal static int Reveal(int first,int index,int visible){
            return Math.Max(0,Math.Max(index-visible+1,Math.Min(index,first)));
        }
        internal static int At(float position,int count,int visible){
            return (int)Math.Round(Math.Min(1,Math.Max(0,position))*Math.Max(0,count-visible));
        }
        internal static string Fit(string value,float width,Func<string,float> measure){
            string caption=(value??"").Replace('\r',' ').Replace('\n',' ').Replace('\t',' ');
            if(width<=0 || caption.Length==0)return "";
            if(measure(caption)<=width)return caption;
            if(measure("…")>width)return "";
            var starts=StringInfo.ParseCombiningCharacters(caption);
            int lo=0,hi=starts.Length;
            while(lo+1<hi){
                int mid=(lo+hi)/2;
                if(measure(caption.Substring(0,starts[mid])+"…")<=width)lo=mid;
                else hi=mid;
            }
            return caption.Substring(0,starts[lo]).TrimEnd()+"…";
        }
    }

    // A row can move when the next snapshot arrives. Reopen only the same record.
    sealed class DepositChoice {
        readonly Site site;
        readonly Lease contract;
        internal DepositChoice(Panel p,int mode,int index){
            if(mode==0)site=p.Sites[index].Copy();
            else contract=p.Leases[index].Copy();
        }
        internal int Find(Panel p,DepositList book,int mode){
            if(mode==0 && site!=null){
                foreach(int i in book.Sites){
                    var s=p.Sites[i];
                    if(site.Pool==s.Pool && site.Tile==s.Tile && site.Host==s.Host &&
                        site.Operator==s.Operator && site.Resource==s.Resource)return i;
                }
            }else if(mode==1 && contract!=null){
                foreach(int i in book.Leases){
                    var l=p.Leases[i];
                    if(contract.Id==l.Id && contract.Host==l.Host && contract.Operator==l.Operator)return i;
                }
            }
            return -1;
        }
    }

    // Index into the original panel. Tickets and orders never use a filtered row number.
    sealed class DepositList {
        internal readonly int[] Sites,Leases;
        internal DepositList(Panel p,int other,int siteHost=-1){
            Sites=Enumerable.Range(0,p.Sites.Length).Where(i=>{
                var s=p.Sites[i];
                return s.Operator==p.Who && (other<0 || s.Host==other) && (siteHost<0 || s.Host==siteHost);
            }).ToArray();
            Leases=Enumerable.Range(0,p.Leases.Length).Where(i=>{
                var l=p.Leases[i];
                return l.Operator==p.Who && (other<0 || l.Host==other)
                    || l.Host==p.Who && (other<0 || l.Operator==other);
            }).ToArray();
        }
        internal int Resolve(int mode,int absolute,bool pinned){
            var choices=mode==0?Sites:Leases;
            if(Array.IndexOf(choices,absolute)>=0)return absolute;
            return pinned || choices.Length==0?-1:choices[0];
        }
    }
}
