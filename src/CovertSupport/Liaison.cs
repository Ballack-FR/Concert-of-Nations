using System;
using System.Collections.Generic;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;
using Amplitude.Mercury.Data.Simulation;

namespace Concert {
    sealed partial class Native {
        internal static class Rebelles31 {
            static readonly Type minor=SimType("MinorEmpire"), city=SimType("Settlement");
            static readonly FieldInfo guid=Field(SimType("SimulationEntity"),"GUID"),
                owner=Field(Training.army,"Empire"), parent=Field(Training.unit,"UnitCollection"),
                proprietor=Field(city,"Empire"), crisis=Field(city,"CrisisInfoIndex"),
                source=Field(minor,"CrisisInfoIndex"), power=Field(Training.unit,"CombatStrength"),
                manager=Field(Sandbox,"MinorFactionManager"),
                allocator=Field(manager.FieldType,"SettlementCrisisAllocator"),
                formula=Field(Training.war.FieldType,"UnitVeterancyThresholdRpnName"),
                repo=Field(Sandbox,"SimulationEntityRepository");
            static readonly MethodInfo resolve=Method(repo.FieldType,"TryGetSimulationEntity",
                typeof(SimulationEntityGUID), SimType("ISimulationEntity").MakeByRefType());

            static object Link(FieldInfo f, object e) => Prop(f.FieldType,"Entity").GetValue(f.GetValue(e),null);
            static ulong IdOf(object e) => (SimulationEntityGUID)guid.GetValue(e);
            static object Entity(ulong key, Type kind) {
                object[] args={(SimulationEntityGUID)key,null};
                return key!=0 && (bool)resolve.Invoke(repo.GetValue(null),args) &&
                       kind.IsInstanceOfType(args[1]) && IdOf(args[1])==key ? args[1] : null;
            }

            // À relever dans le contexte exact de TrySpawnCrisisArmy, avant puis après.
            internal static HashSet<ulong> Inventaire(object faction) {
                if(!minor.IsInstanceOfType(faction)) return null;
                var list=Training.armies.GetValue(faction);
                var result=new HashSet<ulong>();
                int n=(int)Training.count.GetValue(list,null);
                for(int i=0;i<n;i++) {
                    var a=Training.item.GetValue(list,new object[]{i});
                    if(!ReferenceEquals(Link(owner,a),faction) || IdOf(a)==0 || !result.Add(IdOf(a))) return null;
                }
                return result;
            }

            static bool MemeCrise(SettlementCrisisInfo info, Mission31 mission, int position, int faction) =>
                info.IsActive && info.PoolAllocationIndex==position && info.MinorEmpireIndex==faction &&
                info.SourceEmpireIndex==mission.Victime && (ulong)info.SettlementGUID==mission.Ville;

            // Le moteur peut désactiver la crise sans changer les indices de la ville et de la faction.
            static bool CriseActive(Mission31 mission, int position, int faction) {
                var service=manager.GetValue(null);
                if(service==null || position<0) return false;
                var crises=(PoolAllocator<SettlementCrisisInfo>)allocator.GetValue(service);
                return crises!=null && position<crises.Capacity && MemeCrise(crises[position],mission,position,faction);
            }

            internal static bool Clore(Dossier31 d, Mission31 mission, int tour, object ville,
                object faction, object armee, HashSet<ulong> avant, SettlementCrisisInfo info,
                int effectif, int observations, bool succes) {
                var apres=succes ? Inventaire(faction) : null;
                int position=info.PoolAllocationIndex;
                if(avant==null || apres==null || !apres.IsSupersetOf(avant) || apres.Count!=avant.Count+1 ||
                    !Training.army.IsInstanceOfType(armee) || !city.IsInstanceOfType(ville) ||
                    !ReferenceEquals(Link(owner,armee),faction) || !(bool)alive.GetValue(faction) ||
                    !MemeCrise(info,mission,position,(int)index.GetValue(faction)) || IdOf(ville)!=mission.Ville ||
                    (int)index.GetValue(Link(proprietor,ville))!=mission.Victime ||
                    (int)crisis.GetValue(ville)!=position || (int)source.GetValue(faction)!=position ||
                    !CriseActive(mission,position,info.MinorEmpireIndex))
                    return d.Clore(mission,tour,false,false,0,-1,0,null,0,0);
                var group=Training.units.GetValue(armee);
                int n=(int)Training.size.GetValue(group,null);
                var ids=new ulong[n];
                for(int j=0;j<n;j++) ids[j]=IdOf(Training.at.GetValue(group,new object[]{j}));
                ulong id=IdOf(armee);
                return d.Clore(mission,tour,succes,apres.Contains(id) && !avant.Contains(id),IdOf(ville),
                    info.MinorEmpireIndex,id,ids,effectif,observations,position);
            }

            internal static Mesure31 Lire(Dossier31 d, out object defense, out object u, out FixedPoint dose) {
                defense=null; u=null; dose=FixedPoint.Zero;
                var a=Entity(d.Armee,Training.army);
                var ville=Entity(d.Mission.Ville,city);
                if(a==null || ville==null || (int)Training.nation.GetValue(a,null)!=d.Faction ||
                    (bool)Training.busy.GetValue(a,null) || (bool)Training.fighting.GetValue(a,null) ||
                    (int)Training.hire.GetValue(a)>0 ||
                    (int)index.GetValue(Link(proprietor,ville))!=d.Mission.Victime) return default;
                var faction=Link(owner,a);
                if(!minor.IsInstanceOfType(faction) || !(bool)alive.GetValue(faction) ||
                    (int)index.GetValue(faction)!=d.Faction || (int)source.GetValue(faction)!=d.Crise ||
                    (int)crisis.GetValue(ville)!=d.Crise || !CriseActive(d.Mission,d.Crise,d.Faction) ||
                    Inventaire(faction)?.Contains(d.Armee)!=true) return default;
                u=Entity(d.Unite,Training.unit);
                if(u==null || !ReferenceEquals(Link(parent,u),a) ||
                    ((EditableProperty)Training.health.GetValue(u)).Value.Raw<=0) return default;
                var group=Training.units.GetValue(a);
                int n=(int)Training.size.GetValue(group,null), count=0;
                for(int i=0;i<n;i++) if(ReferenceEquals(Training.at.GetValue(group,new object[]{i}),u)) count++;
                defense=Training.war.GetValue(faction);
                if(count!=1 || defense==null) return default;
                int grade=((EditableProperty)Training.grade.GetValue(u)).Value.Raw;
                int maximum=(int)Training.limit.GetValue(null);
                var xp=(FixedPoint)Training.xp.GetValue(u);
                var seuil=grade/1000>=maximum ? FixedPoint.Zero :
                    SimulationController.ExecuteRpnDefintion((StaticString)formula.GetValue(null),
                        (BaseSimulationEntity)u,null,null);
                dose=seuil-xp;
                return new Mesure31(IdOf(a),IdOf(u),d.Faction,grade,maximum,xp.Raw,seuil.Raw,
                    ((Property)power.GetValue(u)).Value.Raw,true);
            }
        }

        internal static Mission31 MissionRebelle31(string partie, InfiltrationInfo i) =>
            i.InfiltrationType!=InfiltrationType.ManipulateCity ? default :
                new Mission31(partie,i.ActionGuid,i.UnitGUID,i.ArmyGUID,i.TargetGUID,i.SettlementGUID,
                    i.ArmyEmpireIndex,i.TargetEmpireIndex);

        // Le règlement tient le verrou de sauvegarde pendant la formation et la relecture.
        internal bool FormerRebelle31(Dossier31 d, Func<bool> sousGarde) {
            if(d==null || sousGarde==null || !ReferenceEquals(sandbox,Current) || !MainTurn(sandbox) ||
                Online(sandbox)) return false;
            object office=null, recruit=null;
            FixedPoint dose=FixedPoint.Zero;
            int who=d.Mission.Auteur;
            return d.Former(Id(sandbox),Turn(sandbox),()=>Raw(who),
                ()=>Rebelles31.Lire(d,out office,out recruit,out dose), montant=>{
                    if(dose.Raw!=montant || montant<=0) throw new InvalidOperationException();
                    Changed=true;
                    Training.teach.Invoke(office,new object[]{recruit,dose});
                    SimulationController.RefreshAll();
                },()=>ReferenceEquals(sandbox,Current) && MainTurn(sandbox) && !Online(sandbox)
                    && Turn(sandbox)==d.Tour && (bool)alive.GetValue(At(who))
                    && (bool)alive.GetValue(At(d.Mission.Victime)) && sousGarde());
        }
    }
}
