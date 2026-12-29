using System;
using System.Collections;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Math=System.Math;
namespace Concert {
    sealed partial class Native {
        static class Training {
            internal static readonly Type unit=SimType("Unit"),army=SimType("Army");
            internal static readonly FieldInfo war=Field(Empire,"DepartmentOfDefense"),armies=Field(Empire,"Armies"),
                units=Field(SimType("UnitCollection"),"Units"),hire=Field(army,"MercenaryDurationInTurn"),
                xp=Field(unit,"Experience"),grade=Field(unit,"VeterancyLevel"),limit=Field(war.FieldType,"veterancyMaxLevel"),
                health=Field(unit,"HealthRatio"),number=Field(unit,"GUID");
            internal static readonly PropertyInfo count=Prop(armies.FieldType,"Count"),item=Prop(armies.FieldType,"Item"),
                size=Prop(units.FieldType,"Count"),at=Prop(units.FieldType,"Item"),busy=Prop(army,"IsLocked"),
                fighting=Prop(army,"IsLockedByBattle"),nation=Prop(army,"EmpireIndex");
            internal static readonly MethodInfo teach=Method(war.FieldType,"GiveExperienceToUnit",unit,typeof(FixedPoint));
        }
        static class Cooperation {
            internal static readonly Type tech=SimType("Technology");
            internal static readonly FieldInfo science=Field(Major,"DepartmentOfScience"),queue=Field(science.FieldType,"TechnologyQueue"),
                list=Field(queue.FieldType,"TechnologyIndices"),all=Field(science.FieldType,"Technologies"),rows=Field(all.FieldType,"Data"),
                cost=Field(tech,"Cost"),invested=Field(tech,"InvestedResource"),stage=Field(tech,"TechnologyState"),def=Field(tech,"TechnologyDefinition");
            internal static readonly MethodInfo gain=Method(science.FieldType,"GainResearch",typeof(FixedPoint),typeof(bool),typeof(bool));
            internal static Array Data(object dept){return (Array)rows.GetValue(all.GetValue(dept));}
            internal static int Progress(object tech){return ((FixedPoint)invested.GetValue(tech)).Raw;}
        }
        static int Veteran(object u){return ((EditableProperty)Training.grade.GetValue(u)).Value.Raw/1000;}
        object Student(int who){
            var troops=Training.armies.GetValue(At(who));
            int n=(int)Training.count.GetValue(troops,null);
            int top=(int)Training.limit.GetValue(null);
            object best=null;int grade=top;
            for(int i=0;i<n;i++){
                var a=Training.item.GetValue(troops,new object[]{i});
                if(a==null || (int)Training.nation.GetValue(a,null)!=who || (bool)Training.busy.GetValue(a,null) ||
                    (bool)Training.fighting.GetValue(a,null) || (int)Training.hire.GetValue(a)>0)continue;
                var group=Training.units.GetValue(a);
                int units=(int)Training.size.GetValue(group,null);
                for(int j=0;j<units;j++){
                    var u=Training.at.GetValue(group,new object[]{j});
                    if(u==null || ((EditableProperty)Training.health.GetValue(u)).Value.Raw<=0 || Veteran(u)>=grade)continue;
                    best=u;grade=Veteran(u);
                    if(grade==0)return u;
                }
            }
            return best;
        }
        Mission ResearchTarget(int sender,int client,out int i){
            i=-1;
            var office=Cooperation.science.GetValue(At(client));
            var donor=Cooperation.science.GetValue(At(sender));
            if(office==null || donor==null)return null;
            var q=Cooperation.queue.GetValue(office);
            if(q==null)return null;
            var chain=(IList)Cooperation.list.GetValue(q);
            if(chain==null || chain.Count==0)return null;
            i=(int)chain[0];
            var mine=Cooperation.Data(office);var theirs=Cooperation.Data(donor);
            if(i<0 || mine==null || theirs==null || i>=mine.Length || i>=theirs.Length)return null;
            var a=mine.GetValue(i);var b=theirs.GetValue(i);
            if(Convert.ToInt32(Cooperation.stage.GetValue(a))!=2 || Convert.ToInt32(Cooperation.stage.GetValue(b))!=3 ||
                !ReferenceEquals(Cooperation.def.GetValue(a),Cooperation.def.GetValue(b)))return null;
            int value=((FixedPoint)Cooperation.cost.GetValue(a)).Raw;
            int room=value-Cooperation.Progress(a);
            // Leave completion to the recipient's normal research pass.
            int max=Math.Min(Mission.Cap(Effort.Science),Math.Min(value/5000,(room-1)/1000));
            return max>0?new Mission{Mode=Effort.Science,Limit=max,Item="recherche "+i}:null;
        }
        public Mission Preview(int sender,int client,Effort mode){
            if(!MainTurn(sandbox) || !ReferenceEquals(sandbox,Current) || Online(sandbox) || sender==client)return null;
            int i;
            if(mode==Effort.Science)return ResearchTarget(sender,client,out i);
            if(mode!=Effort.Lessons || ((EditableProperty)Affairs.strength.GetValue(At(sender))).Value.Raw<1000)return null;
            object u=Student(client);
            return u==null?null:new Mission{Mode=mode,Item="unité "+Training.number.GetValue(u),Limit=Mission.Cap(mode)};
        }
        public Delivery Assist(int sender,int client,Mission offer,int quantity){
            var mission=Preview(sender,client,offer.Mode);
            if(mission==null || offer.Item!=mission.Item || quantity<1 || quantity>mission.Limit)return Delivery.Unavailable;
            FixedPoint amount=quantity;
            if(offer.Mode==Effort.Lessons){
                var u=Student(client);
                if(u==null || "unité "+Training.number.GetValue(u)!=offer.Item)return Delivery.Unavailable;
                var d=Training.war.GetValue(At(client));
                int veteran=Veteran(u),before=((FixedPoint)Training.xp.GetValue(u)).Raw;
                Changed=true;
                Training.teach.Invoke(d,new object[]{u,amount});
                int after=((FixedPoint)Training.xp.GetValue(u)).Raw;
                if(Veteran(u)>veteran || after-before==quantity*1000)return Delivery.Confirmed;
                return after==before && Veteran(u)==veteran?Delivery.Unavailable:Delivery.Uncertain;
            }
            int i;var target=ResearchTarget(sender,client,out i);
            if(target==null || target.Item!=mission.Item)return Delivery.Unavailable;
            var office=Cooperation.science.GetValue(At(client));
            int old=Cooperation.Progress(Cooperation.Data(office).GetValue(i));
            Changed=true;
            Cooperation.gain.Invoke(office,new object[]{amount,false,false});
            int applied=Cooperation.Progress(Cooperation.Data(office).GetValue(i))-old;
            return applied==quantity*1000?Delivery.Confirmed:applied==0?Delivery.Unavailable:Delivery.Uncertain;
        }
    }
}
