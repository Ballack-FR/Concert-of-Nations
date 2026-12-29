using System.Collections.Generic;
namespace Concert {
    sealed class EmbassyLight121 {
        readonly HashSet<string> read=new HashSet<string>();
        readonly HashSet<int> lit=new HashSet<int>();
        Panel snapshot;
        int generation=-1,seat=-1;
        void Sync(Panel p){
            if(generation!=p.Generation || seat!=p.Who){
                generation=p.Generation;seat=p.Who;read.Clear();snapshot=null;
            }
        }
        static string Key(DispatchItem item)=>item.Other+"/"+item.Key;
        internal void Read(Panel p,IEnumerable<DispatchItem> rows){
            if(p==null || p.Revision<0 || rows==null)return;
            Sync(p);
            foreach(var item in rows)
                if(item.RequiresAction && !item.Institutional && read.Add(Key(item)))snapshot=null;
        }
        internal bool Lit(Panel p,int peer){
            if(peer<0 || p==null || p.Revision<0 || peer==p.Who)return false;
            Sync(p);
            if(p!=snapshot){
                lit.Clear();
                foreach(var item in Lobbies.LocalQuestions(Dispatches.For(p)))
                    if(!read.Contains(Key(item)))lit.Add(item.Other);
                snapshot=p;
            }
            return lit.Contains(peer);
        }
    }
}
