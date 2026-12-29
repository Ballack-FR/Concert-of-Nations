using System;
using System.Collections.Generic;
using System.Linq;
using ConcertStopovers.Natif;
using Newtonsoft.Json;
namespace ConcertStopovers.Natif {
    public enum Choix { Proposer, Accepter, Rappeler, Contrer }
}
namespace Concert {
    sealed partial class Records {
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
        internal Dossier Escale122;
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
        internal List<Dossier> Escales122;
    }

    public sealed partial class Plugin {
        // Interface du pilote d'essai, sur le fil de simulation, sans raccourci de jeu.
        public static bool EssaiEscale122(int acteur,bool ia,Demande offre,Choix decision){
            var p=live;
            if(ReferenceEquals(p,null) || !p.ready || p.fault!=null || p.invalidSave || p.state==null ||
               !ReferenceEquals(p.owner,Native.Current) || p.owner==null || !Native.MainTurn(p.owner) ||
               Native.Online(p.owner) || !p.worldBound || p.state.Game!=Native.Id(p.owner))return false;
            var w=new Native(p.owner).Inspect(Native.Turn(p.owner));
            if(!w.Active(acteur) || w.Countries[acteur].Human==ia || (!ia && acteur!=w.User))return false;
            Liaison.Lier(p.owner,p.state,s=>p.Logger.LogInfo(s));
            return Liaison.Decider(new Council(p.state,w),acteur,offre,decision);
        }
        partial void OnRestored(string name,Records records){
            Liaison.Effacer();
            Liaison.Lier(owner,records,s=>Logger.LogInfo(s));
            if(records.Escales122?.Any(d=>d.Protege)==true)Liaison.Installer();
        }
        // Même bureau fermé, laisser au moteur le temps de répondre à un billet,
        // sans relancer en boucle les demandes en attente du joueur ou d'une piste.
        internal bool suiviEscale122;
        partial void Exercise(Council c){
            suiviEscale122=false;
            try{
                Liaison.Lier(owner,c.S,s=>Logger.LogInfo(s));
                var avant=Liaison.Tous.ToDictionary(d=>d,d=>(d.Phase,d.Terrain,d.Repondant,d.D.Fin,reprise:Liaison.Reprise(d)));
                Liaison.Actualiser(c);
                Liaison.Piloter(c);
                bool changement=avant.Count!=(c.S.Escales122?.Count??0);
                foreach(var d in Liaison.Tous){
                    bool nouveau=!avant.TryGetValue(d,out var ancien);
                    bool transition=nouveau || ancien.Phase!=d.Phase;
                    changement|=transition || ancien.Terrain!=d.Terrain || ancien.Repondant!=d.Repondant ||
                        ancien.Fin!=d.D.Fin || ancien.reprise!=Liaison.Reprise(d);
                    suiviEscale122|=d.EnCours ||
                        d.Phase==ConcertStopovers.Natif.Phase.Offre && !c.W.Countries[d.Repondant].Human ||
                        transition && (d.Phase==ConcertStopovers.Natif.Phase.Reserve ||
                            d.Phase==ConcertStopovers.Natif.Phase.Repli && !d.AttentePiste);
                }
                if(changement)revision++;
            }catch(Exception e){
                Logger.LogWarning("Concert • contrôle des escales interrompu • "+e.GetBaseException().Message);
            }
        }
    }
}
