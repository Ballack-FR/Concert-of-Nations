using System;
using System.Collections;
using System.Reflection;
using System.Threading;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;

namespace Concert {
    sealed partial class Native {
        internal static partial class Capture32 {
            static class Lecture {
                internal static readonly Type manipulation=SimType("ArmyManipulateCityAction"),
                    spawner=SimType("CrisisMinorFactionSpawner"), ville=SimType("Settlement"),
                    mineur=SimType("MinorEmpire");
                static readonly Type quartier=SimType("District"), service=SimType("AgentAncillary");
                static readonly FieldInfo cible=Field(manipulation,"Target"), armee=Field(manipulation,"Entity"),
                    mission=Field(manipulation,"InfiltrationInfoIndex"), cle=Field(manipulation,"GUID"),
                    controleur=Field(Sandbox,"ActionController"), actions=Field(controleur.FieldType,"processingActions"),
                    agent=Field(Training.unit,"TagAsAbilities"), groupe=Field(Training.unit,"UnitCollection"),
                    infiltration=Field(Training.army,"InfiltrationInfoIndex"), cite=Field(quartier,"Settlement"),
                    proprietaire=Field(ville,"Empire"), autre=Field(service,"ManipulateCityOthersStatus"),
                    crise=Field(ville,"CrisisInfoIndex"), gestion=Field(Sandbox,"MinorFactionManager"),
                    createur=Field(gestion.FieldType,"CrisisHumanSpawner");
                static readonly MethodInfo statut=Method(service,"GetManipulateCityStatusForDistrict",quartier);

                internal static bool Locale(object monde) => monde!=null && ReferenceEquals(monde,Current) &&
                    (int)thread.GetValue(monde)==Thread.CurrentThread.ManagedThreadId && !Online(monde);

                // L'action native et l'entrée du pool doivent se désigner mutuellement.
                static bool Unique(object action, ulong id) {
                    if(id==0 || (ulong)(ActionGUID)cle.GetValue(action)!=id)return false;
                    int n=0;
                    foreach(var a in (IEnumerable)actions.GetValue(controleur.GetValue(null))) {
                        if(a==null || (ulong)(ActionGUID)cle.GetValue(a)!=id)continue;
                        if(!ReferenceEquals(a,action) || ++n!=1)return false;
                    }
                    return n==1;
                }

                // AllocateInfiltrationInfo laisse UnitGUID à zéro pour un quartier.
                // Reprendre le filtre de GiveInfiltrationExperienceGainFor sur une copie.
                static SimulationEntityGUID Agent(object escouade, SimulationEntityGUID attendu) {
                    var unites=Training.units.GetValue(escouade);
                    int n=(int)Training.size.GetValue(unites,null);
                    var id=SimulationEntityGUID.Zero;
                    for(int i=0;i<n;i++) {
                        var u=Training.at.GetValue(unites,new object[]{i});
                        if(!((bool[])agent.GetValue(u))[(int)UnitTagAsAbility.ManipulateCity])continue;
                        var valeur=(SimulationEntityGUID)Training.number.GetValue(u);
                        if(attendu!=SimulationEntityGUID.Zero && attendu!=valeur)continue;
                        if(id!=SimulationEntityGUID.Zero || valeur==SimulationEntityGUID.Zero ||
                            !ReferenceEquals(Entity(groupe.GetValue(u)),escouade) ||
                            ((EditableProperty)Training.health.GetValue(u)).Value.Raw<=0)return SimulationEntityGUID.Zero;
                        id=valeur;
                    }
                    return id;
                }

                internal static Mission31 Lire(object action,object monde,int tour,out object settlement) {
                    settlement=null;
                    if(!Locale(monde) || tour!=Turn(monde))return default;
                    int emplacement=(int)mission.GetValue(action);
                    var pool=(PoolAllocator<InfiltrationInfo>)Intelligence.Pool();
                    if(emplacement<0 || emplacement>=pool.Capacity)return default;
                    var ligne=pool[emplacement];
                    if(ligne.PoolAllocationIndex!=emplacement || ligne.InfiltrationType!=InfiltrationType.ManipulateCity ||
                       ligne.TurnCompleted!=tour || ligne.InfiltrationTurnsRemaining>0 || !Unique(action,ligne.ActionGuid))
                        return default;
                    for(int k=0;k<pool.Capacity;k++) {
                        if(k==emplacement)continue;
                        var autreLigne=pool[k];
                        if(autreLigne.PoolAllocationIndex==k && autreLigne.ActionGuid==ligne.ActionGuid)return default;
                    }
                    var district=cible.GetValue(action);
                    var escouade=armee.GetValue(action);
                    settlement=Entity(cite.GetValue(district));
                    if((SimulationEntityGUID)Training.number.GetValue(district)!=ligne.TargetGUID ||
                       (SimulationEntityGUID)Training.number.GetValue(settlement)!=ligne.SettlementGUID ||
                       (SimulationEntityGUID)Training.number.GetValue(escouade)!=ligne.ArmyGUID ||
                       (int)infiltration.GetValue(escouade)!=emplacement ||
                       (int)Training.nation.GetValue(escouade,null)!=ligne.ArmyEmpireIndex ||
                       (int)index.GetValue(Entity(proprietaire.GetValue(settlement)))!=ligne.TargetEmpireIndex ||
                       (StaticString)statut.Invoke(null,new object[]{district})!=(StaticString)autre.GetValue(null))
                        return default;
                    ligne.UnitGUID=Agent(escouade,ligne.UnitGUID);
                    return ligne.UnitGUID==SimulationEntityGUID.Zero ? default : MissionRebelle31(Id(monde),ligne);
                }

                internal static bool MemeCrise(Portee p,SettlementCrisisInfo info) =>
                    info.IsActive && info.PoolAllocationIndex>=0 && info.PoolAllocationIndex==(int)crise.GetValue(p.Ville) &&
                    info.SourceEmpireIndex==p.Mission.Victime && (ulong)info.SettlementGUID==p.Mission.Ville &&
                    ReferenceEquals(p.Createur,createur.GetValue(gestion.GetValue(null)));
            }
        }
    }
}
