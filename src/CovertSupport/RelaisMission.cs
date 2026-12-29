using System;
using Amplitude.Mercury.Data.Simulation;
namespace Concert {
    public sealed partial class Plugin {
        // Appelé sur le fil de simulation pendant TurnBegin. Lire l'autorisation
        // déjà prise au tour précédent, sans interroger les futurs résultats.
        internal static Records Journal32(object monde){
            var p=live;
            if(ReferenceEquals(p,null) || !p.ready || p.invalidSave || p.excluded109 || p.fault!=null ||
                !Native.Capture32.Active || monde==null || !ReferenceEquals(monde,p.owner) ||
                !ReferenceEquals(monde,Native.Current) || !Native.OnThread(monde) || Native.Online(monde) ||
                !Rules109.Enabled(Modules109.Support) || p.state==null || p.state.Game!=Native.Id(monde) ||
                p.state.Count!=Native.Size(monde) || !p.state.CanStore(p.state.SnapshotSequence))return null;
            return p.state;
        }
    }
    sealed partial class Native {
        internal void LireDroits32(Frame w){
            if(!Capture32.Active || !Rules109.Enabled(Modules109.Support) || !w.Rules.Inspected ||
               !w.Rules.Agents || w.Rules.Peaceful)return;
            try{
                var disponible=Method(SimType("AgentAncillary"),"IsInfiltrationActionUnlockedFor",Major,typeof(InfiltrationType));
                var droits=new bool[w.Count];
                w.LectureImpossible33=new bool[w.Count];
                for(int i=0;i<droits.Length;i++){
                    if(!w.Active(i))continue;
                    try{droits[i]=(bool)disponible.Invoke(null,new object[]{At(i),InfiltrationType.ManipulateCity});}
                    catch(Exception){w.LectureImpossible33[i]=true;}
                }
                w.Manipulation32=droits;
                w.Capture32=true;
            }catch(Exception){w.Capture32=false;}
        }
        internal static Dossier31 Conseiller32(Mission31 mission){
            object monde=Current;
            var s=Plugin.Journal32(monde);
            if(s==null || mission.Auteur<0 || mission.Auteur>=s.Count || mission.Victime<0 ||
                mission.Victime>=s.Count || s.Mandats32.Count==0)return null;
            var n=new Native(monde);
            return s.Ouvrir32(mission,Turn(monde),n.Raw(mission.Auteur));
        }
        internal static void Regler32(Dossier31 d){
            object monde=Current;
            var s=Plugin.Journal32(monde);
            if(s!=null && d!=null && d.Tour==Turn(monde))s.Observer32(d);
        }
    }
}
