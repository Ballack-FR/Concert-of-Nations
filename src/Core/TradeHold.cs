using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Concert {
    // Transient effects belong to a specific exchange object, not just its pair
    // of empires. A replacement route starts with its own native effects.
    sealed class TradeHold16<T> where T:class {
        sealed class Identity:IEqualityComparer<T> {
            public bool Equals(T x,T y)=>ReferenceEquals(x,y);
            public int GetHashCode(T value)=>RuntimeHelpers.GetHashCode(value);
        }
        readonly HashSet<T> detached=new HashSet<T>(new Identity());
        readonly HashSet<T> changing=new HashSet<T>(new Identity());
        internal bool Held(T account,bool active)=>!active || detached.Contains(account);
        internal void Update(T account,bool active,bool stop,Action<T,bool> apply){
            // Never undo a native blockade or resurrect a destroyed route. Once
            // the game replaces its descriptor, our previous effect is obsolete.
            if(account==null || changing.Contains(account))return;
            if(!active){detached.Remove(account);return;}
            if(stop==detached.Contains(account))return;
            // A reentrant, interrupted or uncertain change must never be repeated.
            changing.Add(account);
            apply(account,stop);
            if(stop)detached.Add(account);else detached.Remove(account);
            changing.Remove(account);
        }
    }
}
