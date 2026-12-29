using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Reflection;
using System.Threading;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;
using HarmonyLib;

namespace Concert {
    sealed partial class Native {
        internal static class Detection33 {
            // Les références sont éphémères. Le journal est seul habilité à comparer
            // la mission entière au mandat et à exiger le reçu de formation.
            sealed class Resolution {
                internal object Monde,Armee,Ville,Quartier,Action;
                internal int Tour,Case;
                internal InfiltrationInfo Info;
                internal List<ulong> Agents;
                internal bool Refus;
            }
            [ThreadStatic] static Resolution enCours;
            static ConditionalWeakTable<object,Resolution> recentes=new ConditionalWeakTable<object,Resolution>();
            static volatile Harmony actif;
            static MethodInfo debut,signal,ordre;
            static class Champs {
                internal static readonly Type manipulation=SimType("ArmyManipulateCityAction"),
                    ville=SimType("Settlement"),quartier=SimType("District");
                internal static readonly FieldInfo id=Field(manipulation,"GUID"),cible=Field(manipulation,"Target"),
                    armee=Field(SimType("ArmyAction"),"Entity"),ligne=Field(manipulation,"InfiltrationInfoIndex"),
                    ordre=Field(Training.army,"InfiltrationInfoIndex"),groupe=Field(Training.unit,"UnitCollection"),
                    cite=Field(quartier,"Settlement"),empire=Field(ville,"Empire"),
                    position=Field(Training.army,"WorldPosition"),tuile=Field(quartier,"WorldPosition");
            }

            internal static bool Active=>actif!=null;
            static HarmonyMethod Crochet(string nom)=>new HarmonyMethod(typeof(Detection33),nom);
            internal static void Installer(Harmony h){
                if(Active)return;
                ordre=SimType("ArmyAction").GetMethod("OnEntityActionStart",Declared,null,Type.EmptyTypes,null);
                debut=SimType("InfiltrationArmyAction").GetMethod("OnNewTurnBegin",Declared,null,Type.EmptyTypes,null);
                signal=SimType("SimulationEvent_AgentDiscovered").GetMethod("Raise",Declared,null,
                    new[]{typeof(object),Training.unit,Major,Champs.ville},null);
                if(ordre==null || ordre.IsStatic || ordre.ReturnType!=typeof(void) ||
                    debut==null || debut.IsStatic || debut.ReturnType!=typeof(void) ||
                    signal==null || !signal.IsStatic || signal.ReturnType!=typeof(void))
                    throw new MissingMethodException("Découverte de mission incompatible");
                try{
                    h.Patch(ordre,prefix:Crochet(nameof(AvantOrdre33)));
                    h.Patch(signal,postfix:Crochet(nameof(ApresSignal33)));
                    h.Patch(debut,prefix:Crochet(nameof(AvantResolution33)),finalizer:Crochet(nameof(FinResolution33)));
                    actif=h;
                }catch{Retirer(h);throw;}
            }
            static void Retirer(Harmony h){
                foreach(var m in new[]{debut,signal,ordre}){
                    try{h.Unpatch(m,HarmonyPatchType.All,h.Id);}catch(Exception){}
                }
            }
            internal static void Desactiver(){
                var h=actif;
                actif=null;
                enCours=null;
                recentes=new ConditionalWeakTable<object,Resolution>();
                if(h!=null)Retirer(h);
            }
            static bool Local(object monde)=>monde!=null && ReferenceEquals(monde,Current) &&
                (int)thread.GetValue(monde)==Thread.CurrentThread.ManagedThreadId && !Online(monde);
            static ulong Cle(object entite)=>(SimulationEntityGUID)Training.number.GetValue(entite);
            static PoolAllocator<InfiltrationInfo> Pool()=>(PoolAllocator<InfiltrationInfo>)Intelligence.Pool();
            static bool Identique(Resolution r,InfiltrationInfo i){
                var a=r.Info;
                return i.PoolAllocationIndex==r.Case && i.InfiltrationType==InfiltrationType.ManipulateCity &&
                    i.ArmyGUID==a.ArmyGUID && i.ArmyEmpireIndex==a.ArmyEmpireIndex &&
                    i.TargetGUID==a.TargetGUID && i.TargetEmpireIndex==a.TargetEmpireIndex &&
                    i.SettlementGUID==a.SettlementGUID && i.UnitGUID==a.UnitGUID &&
                    Cle(r.Armee)==(ulong)a.ArmyGUID && Cle(r.Quartier)==(ulong)a.TargetGUID &&
                    Cle(r.Ville)==(ulong)a.SettlementGUID && ReferenceEquals(Entity(Champs.cite.GetValue(r.Quartier)),r.Ville) &&
                    (int)Training.nation.GetValue(r.Armee,null)==a.ArmyEmpireIndex &&
                    (int)index.GetValue(Entity(Champs.empire.GetValue(r.Ville)))==a.TargetEmpireIndex;
            }
            // Même un ordre annulé ensuite rompt le lien avec l'opération précédente.
            static void AvantOrdre33(object __instance){
                if(!Active)return;
                try{
                    if(!Local(Current))return;
                    var armee=Champs.armee.GetValue(__instance);
                    recentes.Remove(armee);
                    if(enCours!=null && ReferenceEquals(enCours.Armee,armee))enCours.Refus=true;
                }catch(Exception){}
            }
            static void AvantResolution33(object __instance,bool __runOriginal,out Resolution __state){
                __state=null;
                if(!Active)return;
                if(enCours!=null){enCours.Refus=true;return;}
                try{
                    var monde=Current;
                    if(!Local(monde))return;
                    int t=Turn(monde);
                    if(!__runOriginal || !Champs.manipulation.IsInstanceOfType(__instance))return;
                    int k=(int)Champs.ligne.GetValue(__instance);
                    var armee=Champs.armee.GetValue(__instance);
                    recentes.Remove(armee);
                    var pool=Pool();
                    if(k<0 || k>=pool.Capacity || (int)Champs.ordre.GetValue(armee)!=k)return;
                    var info=pool[k];
                    if(info.ActionGuid==0 || info.ActionGuid!=(ulong)(ActionGUID)Champs.id.GetValue(__instance) ||
                       info.InfiltrationTurnsRemaining!=1 || info.TurnCompleted!=-1)return;
                    var quartier=Champs.cible.GetValue(__instance);
                    var r=new Resolution{Monde=monde,Action=__instance,Tour=t,Case=k,Info=info,
                        Armee=armee,Quartier=quartier,Ville=Entity(Champs.cite.GetValue(quartier))};
                    if(Identique(r,info))__state=enCours=r;
                }catch(Exception){}
            }
            static bool Transmettre(Resolution r,ulong agent){
                var i=r.Info;
                return Decouvert33(new Mission31(Id(r.Monde),i.ActionGuid,agent,i.ArmyGUID,i.TargetGUID,
                    i.SettlementGUID,i.ArmyEmpireIndex,i.TargetEmpireIndex));
            }
            // Après la réussite, OnNewTurnBegin efface les indices et ActionGuid.
            // La preuve tardive exige la même ligne, un effet vivant et aucune
            // nouvelle infiltration de cette armée, dans ce même tour uniquement.
            static bool Achevee(Resolution r,bool tardive){
                if(!ReferenceEquals(r.Monde,Current) || r.Tour!=Turn(r.Monde) ||
                    (int)Champs.ordre.GetValue(r.Armee)!=-1)return false;
                var pool=Pool();
                var i=pool[r.Case];
                if(i.ActionGuid!=0 || i.TurnCompleted!=r.Tour || i.InfiltrationTurnsRemaining>0 ||
                   !Identique(r,i))return false;
                if(!tardive)return true;
                if(i.InfiltratedEffectTurnsRemaining<=0 ||
                    !Equals(Champs.position.GetValue(r.Armee),Champs.tuile.GetValue(r.Quartier)))return false;
                for(int k=0;k<pool.Capacity;k++){
                    var autre=pool[k];
                    if(k!=r.Case && autre.PoolAllocationIndex==k && autre.ArmyGUID==i.ArmyGUID)return false;
                }
                return true;
            }
            static void ApresSignal33(object __0,object __1,object __2,object __3,bool __runOriginal){
                if(!Active || !__runOriginal)return;
                try{
                    if(!Local(Current) || __0==null || !ReferenceEquals(__0,Intelligence.agent.GetValue(null)) ||
                        !ReferenceEquals(__2,Entity(Champs.empire.GetValue(__3))))return;
                    var armee=Entity(Champs.groupe.GetValue(__1));
                    var agent=Cle(__1);
                    var r=enCours;
                    if(r==null)recentes.TryGetValue(armee,out r);
                    if(r==null || r.Refus || agent==0 || !ReferenceEquals(r.Armee,armee) ||
                        !ReferenceEquals(r.Ville,__3) || ((ulong)r.Info.UnitGUID!=0 && (ulong)r.Info.UnitGUID!=agent))return;
                    if(enCours==null){
                        if(!Achevee(r,true) || Transmettre(r,agent))recentes.Remove(armee);
                    }else{
                        // AgentAncillary signale chaque agent. UnitGUID vaut souvent
                        // zéro pour un quartier. Seul le mandat désigne le bon agent.
                        if(r.Agents==null)r.Agents=new List<ulong>();
                        if(!r.Agents.Contains(agent))r.Agents.Add(agent);
                    }
                }catch(Exception){}
            }
            static void FinResolution33(Resolution __state,Exception __exception,bool __runOriginal){
                var r=__state;
                if(r==null || !ReferenceEquals(r,enCours))return;
                try{
                    if(!Active || __exception!=null || !__runOriginal || r.Refus || !Local(r.Monde) ||
                       (int)Champs.ligne.GetValue(r.Action)!=-1 || !Achevee(r,false))return;
                    if(r.Agents!=null){
                        foreach(ulong agent in r.Agents)if(Transmettre(r,agent))return;
                        r.Agents=null;
                    }
                    r.Action=null;
                    recentes.Add(r.Armee,r);
                }catch(Exception){}
                finally{enCours=null;}
            }
        }
    }
}
