using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Amplitude.Framework.Simulation;
namespace Concert {
    sealed partial class Native {
        internal static Type SimType(string name){return Type.GetType(Sim+name+", Amplitude.Mercury.Firstpass",true);}
        internal static bool OnThread(object box){return box!=null && (int)thread.GetValue(box)==Thread.CurrentThread.ManagedThreadId;}
        static class Institutions {
            static readonly FieldInfo development=Field(Major,"DepartmentOfDevelopment"),civics=Field(development.FieldType,"Civics"),
                data=Field(civics.FieldType,"Data"),status=Field(SimType("Civic"),"CivicStatus"),active=Field(SimType("Civic"),"ActiveChoiceName"),
                deficit=Field(Major,"ConsecutiveTurnEndedInMoneyDeficit"),speed=Field(Empire,"GameSpeedMultiplier"),
                cities=Field(Empire,"CityCount"),publicOrder=Field(Major,"SumOfPublicOrder"),settlements=Field(Empire,"SettlementCount"),
                capital=Field(Major,"Capital"),id=Field(capital.FieldType,"entityGuid");
            static readonly PropertyInfo revolution=Prop(development.FieldType,"IsInRevolution");
            static int Value(object e,FieldInfo f){return ((EditableProperty)f.GetValue(e)).Value.Raw;}
            internal static void Read(Frame w,Country b,object e){
                int multiplier=Value(e,speed);
                if(multiplier>=250 && multiplier<=4000)w.Speed=multiplier;
                b.Cities=Value(e,cities)/1000;
                b.Deficit=Value(e,deficit)/1000;
                int total=Value(e,settlements)/1000;
                if(total>0)b.Order=Math.Min(100,Math.Max(0,((Property)publicOrder.GetValue(e)).Value.Raw/1000/total));
                var seat=capital.GetValue(e);
                if(seat!=null)b.Capital=(int)id.GetValue(seat);
                var dev=development.GetValue(e);
                if(dev==null)return;
                b.Revolution=(bool)revolution.GetValue(dev,null);
                if(b.Revolution)return;
                var arr=(Array)data.GetValue(civics.GetValue(dev));
                if(arr==null)return;
                var choices=new List<string>();
                foreach(object law in arr)if(Convert.ToInt32(status.GetValue(law))==2)choices.Add(active.GetValue(law).ToString());
                b.Regime=Government.Identify(choices);
            }
        }
    }

    public sealed partial class Plugin {
        void HookInstitutions(){
            Hook(Native.SimType("SimulationEvent_SurrenderSigning"),"Raise",new[]{typeof(object),typeof(int),typeof(int),typeof(int)},null,nameof(SurrenderSigned));
            Hook(Native.SimType("SimulationEvent_RevolutionStateChanged"),"Raise",new[]{typeof(object),typeof(int),typeof(bool)},null,nameof(RegimeChanged));
        }
        static bool Observe(Plugin p){
            if(ReferenceEquals(p,null) || p.fault!=null || p.state==null || p.owner==null || !Native.OnThread(p.owner))return false;
            return ReferenceEquals(Native.Current,p.owner) && !Native.Online(p.owner) && p.state.Game==Native.Id(p.owner);
        }
        static void SurrenderSigned(int __2,int __3){
            var p=live;
            try{if(Observe(p))p.state.Lost(__3,__2,Native.Turn(p.owner));}
            catch(Exception e){if(!ReferenceEquals(p,null))p.Logger.LogWarning("Observation de la capitulation • "+e.Message);}
        }
        static void RegimeChanged(int __1,bool __2){
            var p=live;
            try{if(Observe(p))p.state.Revolution(__1,__2);}
            catch(Exception e){if(!ReferenceEquals(p,null))p.Logger.LogWarning("Observation de la révolution • "+e.Message);}
        }
    }
}
