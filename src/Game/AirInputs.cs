using System;
using System.Reflection;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Simulation;

namespace Concert {
    sealed partial class Native {
        static class AirInputs {
            const ConstructionFailureFlags paid=ConstructionFailureFlags.NotEnoughMoney |
                ConstructionFailureFlags.NotEnoughPopulation | ConstructionFailureFlags.NotEnoughInfluence;
            const ConstructionFailureFlags access=ConstructionFailureFlags.NotEnoughStrategicOrLuxuryResources |
                ConstructionFailureFlags.NotEnoughStrategicResources;
            static readonly MethodInfo supremacy=Method(SimType("ConstructibleHelper"),
                "CheckResourceSupremacyPrerequisite",typeof(ResourceType[]),Major,
                typeof(bool).MakeByRefType(),typeof(bool).MakeByRefType());

            // Part2 checks the host. Only instant expenses move to the sponsor.
            // In particular, NeedMorePopulation is a condition on the city itself.
            internal static bool Check(AirportDefinition d,object guest,object host,ConstructionFailureFlags reasons,
                out bool strategic,out ConstructionFailureFlags blocked){
                strategic=false;
                blocked=reasons & ~paid;
                if(ReferenceEquals(d,null) || !Major.IsInstanceOfType(guest) || !Major.IsInstanceOfType(host) ||
                    ReferenceEquals(guest,host)){
                    blocked|=ConstructionFailureFlags.Undefined;
                    return false;
                }
                var requirements=d.ResourceAccessPrerequisites;
                if(requirements==null || requirements.Length==0)return blocked==ConstructionFailureFlags.None;
                var definitions=(ResourceDefinition[])Ground.definitions.GetValue(null);
                var inputs=new AirMaterials();
                foreach(var requirement in requirements){
                    int r=(int)requirement.Resource;
                    if(definitions==null || r<0 || r>=definitions.Length || ReferenceEquals(definitions[r],null)){
                        blocked|=ConstructionFailureFlags.Undefined;
                        return false;
                    }
                    // Keep the original threshold and the game's resource access calculation.
                    var single=new[]{requirement};
                    bool available=(bool)Ground.proof.Invoke(null,new object[]{single,host});
                    bool required=definitions[r] is StrategicResourceDefinition;
                    inputs.Check(required,available,required && (bool)Ground.proof.Invoke(null,new object[]{single,guest}));
                }
                // Part2 uses the same flags for access and supremacy. Only replace
                // a proven strategic access failure, never a production requirement.
                strategic=inputs.Strategic;
                bool failure=(blocked & access)==access;
                bool luxury=(blocked & ConstructionFailureFlags.NotEnoughLuxuryResources)!=0;
                bool supremacyMet=failure && (bool)supremacy.Invoke(null,
                    new object[]{d.ResourceSupremacyPrerequisite,host,false,false});
                if(inputs.CanReplace(failure,luxury,supremacyMet))
                    blocked&=~access;
                if(inputs.SponsorMissing)blocked|=access;
                if(inputs.OtherMissing)blocked|=ConstructionFailureFlags.NotEnoughStrategicOrLuxuryResources;
                return blocked==ConstructionFailureFlags.None;
            }
        }
    }
}
