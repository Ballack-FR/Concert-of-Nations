using System;
using System.Reflection;
using System.Collections.Generic;
using Amplitude.Mercury.Data.Simulation;
namespace Concert {
    sealed partial class Native : IOil {
        static class Petroleum {
            internal static readonly FieldInfo queue=Field(Cooperation.tech,"IsInQueue"),
                unlocks=Field(Cooperation.tech,"UnlockInfo"),
                kind=Field(unlocks.FieldType.GetElementType(),"UnlockType"),
                name=Field(unlocks.FieldType.GetElementType(),"UnlockElementName");
            internal static readonly MethodInfo unlock=Method(Cooperation.science.FieldType,"UnlockTechnology",typeof(int));
            internal static bool Matches(object technology,string product){
                var entries=unlocks.GetValue(technology) as Array;
                if(entries==null)return false;
                foreach(var e in entries){
                    if(Convert.ToInt32(kind.GetValue(e))==3 && name.GetValue(e).ToString()==product)return true;
                }
                return false;
            }
        }
        // Per native snapshot. Do not retain game agency references between turns.
        readonly Dictionary<int,int> oilIndex=new Dictionary<int,int>();
        int PetroleumIndex(int empire,Array rows,string name){
            int index;
            if(oilIndex.TryGetValue(empire,out index))return index;
            index=-1;
            for(int i=0;i<rows.Length;i++){
                var tech=rows.GetValue(i);
                if(tech==null || Cooperation.def.GetValue(tech)==null || !Petroleum.Matches(tech,name))continue;
                if(index>=0){index=-1;break;}
                index=i;
            }
            return oilIndex[empire]=index;
        }
        AccessRight OilStatus(int from,int to,int res,string product,out int position){
            position=-1;
            try{
                if(!Lease.Oil(res,product) || !MainTurn(sandbox) || !ReferenceEquals(Current,sandbox) ||
                    Online(sandbox) || from==to || product!=ResourceName(res) || !Skilled(from,(ResourceType)res))
                    return AccessRight.Unavailable;
                if(Skilled(to,(ResourceType)res))return AccessRight.Known;
                var giver=Cooperation.Data(Cooperation.science.GetValue(At(from)));
                var receiver=Cooperation.Data(Cooperation.science.GetValue(At(to)));
                int source=PetroleumIndex(from,giver,product);
                position=PetroleumIndex(to,receiver,product);
                if(source<0 || position<0)return AccessRight.Unavailable;
                var a=giver.GetValue(source);var b=receiver.GetValue(position);
                if(!ReferenceEquals(Cooperation.def.GetValue(a),Cooperation.def.GetValue(b)) ||
                    Convert.ToInt32(Cooperation.stage.GetValue(a))!=3)return AccessRight.Unavailable;
                int state=Convert.ToInt32(Cooperation.stage.GetValue(b));
                if(state==3)return AccessRight.Known;
                if((bool)Petroleum.queue.GetValue(b))return AccessRight.Studying;
                return state==2?AccessRight.Ready:state==1 || state==0?AccessRight.Locked:AccessRight.Unavailable;
            }catch{return AccessRight.Unavailable;}
        }
        bool CanIncludeOil(Site f){
            if(f.HostTech || !Lease.Oil(f.Resource,f.Product))return false;
            int k;
            var status=OilStatus(f.Operator,f.Host,f.Resource,f.Product,out k);
            return status==AccessRight.Ready || status==AccessRight.Locked;
        }
        public AccessRight CheckOil(Lease a){
            int k;return OilStatus(a.Operator,a.Host,a.Resource,a.Product,out k);
        }
        public Delivery TeachOil(Lease a){
            int k;
            if(a.Price<=0 || !a.Built || a.Paused || !a.Active || Turn(sandbox)!=a.Through+1 ||
                OilStatus(a.Operator,a.Host,a.Resource,a.Product,out k)!=AccessRight.Ready)return Delivery.Unavailable;
            var agency=Cooperation.science.GetValue(At(a.Host));
            Changed=true;
            Petroleum.unlock.Invoke(agency,new object[]{k});
            unlockedResources.Remove(a.Host*64+a.Resource);
            offered.Clear();
            return Convert.ToInt32(Cooperation.stage.GetValue(Cooperation.Data(agency).GetValue(k)))==3 &&
                Skilled(a.Host,(ResourceType)a.Resource)?Delivery.Confirmed:Delivery.Uncertain;
        }
    }
}
