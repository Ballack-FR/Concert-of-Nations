using System;
using System.Reflection;
using Amplitude.Framework;
using Amplitude.Mercury.Data.Simulation.Prerequisites;

namespace Concert {
    sealed partial class Native {
        static class Content {
            internal static readonly FieldInfo mask=Field(Sandbox,"DownloadableContents");
            internal static readonly int diplomacy=Convert.ToInt32(Enum.Parse(
                Field(typeof(DownloadableContentPrerequisite),"DownloadableContent").FieldType,"DiplomacyExpansionPack"));
        }
        // Keep the optional readers in separate types. A missing member must
        // never break loading a base campaign or paying for an existing contract.
        static class Congress {
            static readonly FieldInfo body=Field(Sandbox,"InternationalAncillary"),
                disabled=Field(body.FieldType,"IsInternationalDisabled"),
                civics=Field(body.FieldType,"IsCivicVoteUnlocked"),
                crisis=Field(body.FieldType,"IsCrisisVoteUnlocked");
            internal static CongressPhase Read(){
                object service=body.GetValue(null);
                if(service==null)return CongressPhase.Unknown;
                if((bool)disabled.GetValue(service))return CongressPhase.Disabled;
                return (bool)civics.GetValue(service) || (bool)crisis.GetValue(service)
                    ?CongressPhase.Open:CongressPhase.Waiting;
            }
        }
        static class Arbitration {
            static readonly FieldInfo crisis=Field(Affairs.live.FieldType,"Crisis");
            static readonly MethodInfo pending=Method(crisis.FieldType,"HasPendingInternationalCrisis");
            internal static bool Active(object row){
                object debate=crisis.GetValue(Affairs.live.GetValue(row));
                return debate!=null && (bool)pending.Invoke(debate,null);
            }
        }
        static class Intelligence {
            internal static readonly FieldInfo agent=Field(Sandbox,"AgentAncillary"),
                missions=Field(agent.FieldType,"InfiltrationInfoAllocator");
            internal static object Pool()=>missions.GetValue(agent.GetValue(null));
            internal static bool Available()=>agent.GetValue(null)!=null && Pool()!=null;
        }
        bool? Option(string name){
            try{
                var metadata=(IMetadataReader)sandbox;
                string value;
                bool present=metadata.TryGetMetadata(name,out value);
                return SessionRules.ReadOption(present,value);
            }catch(Exception){return null;}
        }
        SessionRules ReadSession(){
            int? contents=null;int number=-1;
            try{contents=(int)Content.mask.GetValue(null);number=Content.diplomacy;}
            catch(Exception e){ReadError="Contenus • "+e.GetBaseException().GetType().Name;}
            return SessionRules.Detect(contents,number,Option("GameOption_PeacefulMode"),
                Option("GameOption_VassalizationEnabled"),Congress.Read,Intelligence.Available);
        }
    }
}
