using System;
using System.Collections.Generic;
using System.Linq;
using Amplitude.Mercury;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Sandbox;
using Amplitude.Mercury.Simulation;
using Concert;
using Vol=Amplitude.Mercury.Interop.OrderFlyTo;

namespace ConcertStopovers.Natif {
    internal static partial class Liaison {
        static object monde;
        static Records registre;
        // Le journal persiste les conventions, jamais les billets de la session native.
        static readonly Dictionary<Dossier,PostOrderTicket> billets=new Dictionary<Dossier,PostOrderTicket>();
        static readonly HashSet<Dossier> reprises=new HashSet<Dossier>();
        static Dossier dossier=>registre?.Escales122?.LastOrDefault();
        internal static IEnumerable<Dossier> Tous=>registre?.Escales122!=null && Plugin.Solo144(monde) ? registre.Escales122:Enumerable.Empty<Dossier>();
        internal static bool Reprise(Dossier d)=>reprises.Contains(d);
        internal static bool Reserve(int tile)=>Tous.Any(d=>d.Reserve(tile));
        internal static bool Active=>Tous.Any(d=>d.Protege);

        // Une offre évite la double négociation, sans bloquer les ordres natifs.
        // Après réaffectation, seule la nouvelle piste nationale est retenue.
        static bool Pris(Dossier d,int site,ulong piste=0)=>
            site>=0 && (d.Terrain==site || d.D.Accueil==site) ||
            piste!=0 && (d.Identifiant==piste || d.Piste==piste);
        internal static bool Libre(Demande offre)=>offre!=null && !Tous.Any(d=>d.Phase!=Phase.Fini &&
            (d.D.Groupe==offre.Groupe || Pris(d,offre.Origine) || Pris(d,offre.Accueil)));
        static bool Conflit(Dossier a,Dossier b)=>a.Phase!=Phase.Fini && b.Phase!=Phase.Fini &&
            (a.D.Groupe==b.D.Groupe || Pris(a,b.Terrain,b.Identifiant) || Pris(a,b.D.Accueil,b.Piste) || a.Commun(b));
        static Action<string> tracer;
        static string dernier;
        static void Noter(string choix){
            if(choix==dernier)return;
            dernier=choix;
            tracer?.Invoke("Escales • "+choix);
        }
        internal static void Effacer(){
            consultation=-1;monde=null;registre=null;billets.Clear();reprises.Clear();cadre=null;dernier=null;tracer=null;
        }
        internal static void Lier(object box,Records r,Action<string> trace){
            if(!ReferenceEquals(monde,box) || !ReferenceEquals(registre,r)){
                Effacer();
                // Import unique des anciens journaux, y compris avant le compteur.
                var ancien=r.Escale122;
                if(r.NumeroEscale122<0 || ancien!=null && r.Escales122!=null)
                    throw new InvalidOperationException("Journal ambigu");
                if(ancien!=null){
                    if(!ancien.Coherent(r.Game,r.Count) || ancien.Numero!=0)
                        throw new InvalidOperationException("Ancienne convention invalide");
                    ancien.Numero=r.NumeroEscale122=System.Math.Max(1,r.NumeroEscale122);
                    r.Escales122=new List<Dossier>{ancien};r.Escale122=null;
                }
                if(r.Escales122!=null){
                    int precedent=0;
                    foreach(var d in r.Escales122){
                        if(d==null || !d.Coherent(r.Game,r.Count) || d.Numero<=precedent || d.Numero>r.NumeroEscale122 ||
                           reprises.Any(autre=>Conflit(autre,d))){
                            reprises.Clear();
                            throw new InvalidOperationException("Identité ou réservation en conflit");
                        }
                        precedent=d.Numero;
                        if(d.Phase!=Phase.Fini)reprises.Add(d);
                    }
                }
                monde=box;registre=r;tracer=trace;
            }
        }
        static bool Session()=>monde!=null && ReferenceEquals(monde,Native.Current) && Native.MainTurn(monde) &&
            !Native.Online(monde) && registre!=null && registre.Game==Native.Id(monde) && registre.Count==Native.Size(monde);
        static bool Droit(Council c,Demande offre){
            int a=offre.Visiteur,b=offre.Hote;
            if(!Rules109.Enabled(Modules109.Airports) || c.W.Rules.Peaceful || c.S.Game!=offre.Partie || !c.W.AtPeace(a,b) ||
               !Compatibilite122.Autorise(a,b))return false;
            foreach(var restriction in new[]{c.RestrictionsFor(a,b),c.RestrictionsFor(b,a)})
                if(restriction.Freezes(Coop15.Transport) || restriction.Freezes(Coop15.MilitaryAid))return false;
            return true;
        }
        static bool AutorisationCourante(Dossier d){
            if(d.Phase==Phase.Retour)return true; // uniquement le retrait vers le terrain national
            var banque=new Native(monde);
            var vue=banque.Inspect(Native.Turn(monde));
            return Droit(new Council(registre,vue),d.D);
        }
        internal static bool Decider(Council c,int acteur,Demande offre,Choix choix){
            if(!Perimetre125.Escales && choix!=Choix.Rappeler)return false;
            if(!Session() || c.S.Cash.Frozen || offre==null || !ReferenceEquals(c.S,registre) || !c.W.Active(acteur) ||
                offre.Partie!=registre.Game || c.W.Turn!=Native.Turn(monde))return false;
            if(choix==Choix.Proposer){
                if(!Libre(offre) || !Negociable34(c,offre) ||
                   !LecturePistes.Lire(offre,out var e))return false;
                var proposition=Dossier.Proposer(offre,acteur,e,true);
                if(proposition==null || registre.NumeroEscale122==int.MaxValue || Tous.Any(x=>Conflit(x,proposition)))return false;
                proposition.Numero=++registre.NumeroEscale122;
                if(registre.Escales122==null)registre.Escales122=new List<Dossier>();
                registre.Escales122.Add(proposition);
                Noter("proposition reçue • "+proposition.Numero);return true;
            }
            var cible=Tous.FirstOrDefault(x=>x.Phase!=Phase.Fini && x.D.Groupe==offre.Groupe);
            if(cible==null || cible.Phase==Phase.Gel || Reprise(cible))return false;
            var d=cible.D;
            if(d.Origine!=offre.Origine || d.Accueil!=offre.Accueil || d.Groupe!=offre.Groupe ||
               d.Debut!=offre.Debut || choix!=Choix.Contrer && d.Fin!=offre.Fin || d.Visiteur!=offre.Visiteur || d.Hote!=offre.Hote)return false;
            if(choix==Choix.Rappeler && (acteur==d.Hote || acteur==d.Visiteur)){
                if(acteur==cible.Repondant && cible.Phase==Phase.Offre){cible.Rejeter();Noter("offre refusée");}
                else{cible.Rappeler();Noter("retrait demandé");}
                return true;
            }
            if(cible.Phase!=Phase.Offre || acteur!=cible.Repondant || !Negociable34(c,d) || !LecturePistes.Lire(d,out var etat))return false;
            if(choix==Choix.Contrer)return cible.Contrer(acteur,offre.Fin,etat,true);
            if(choix!=Choix.Accepter)return false;
            Installer();
            return cible.Signer(acteur,etat,true);
        }
        static bool Perdu(Dossier d,EtatPistes e)=>e==null?
            LecturePistes.Indisponible(d.D.Visiteur,d.Terrain,d.Identifiant):
            e.Origine!=d.Identifiant || e.ProprietaireOrigine!=d.D.Visiteur || e.OccupantOrigine!=0;
        static bool LireRetour(Dossier d,int tour,out EtatPistes e){
            e=null;
            bool lu=!d.AttentePiste && LecturePistes.Lire(d.Trajet,out e);
            if(!d.AuSol)return lu;
            if(!d.AttentePiste){
                if(Perdu(d,e))d.PertePiste();
                else if(!lu || d.Phase!=Phase.Repli || e.DepartLibre36 && e.Portee && e.Visible)return lu;
                // Une fermeture temporaire ne fait perdre la réservation que si
                // une autre piste a été vérifiée et que le retour est déjà demandé.
            }
            if(!LecturePistes.Inventaire(d.D.Visiteur,out var terrains))return lu && !d.AttentePiste;
            foreach(var terrain in terrains){
                if(terrain.Groupe!=0 || terrain.Case==d.D.Accueil ||
                   Tous.Any(x=>x!=d && x.Phase!=Phase.Fini && Pris(x,terrain.Case,terrain.Piste)))continue;
                var trajet=d.D.Copie();trajet.Origine=terrain.Case;
                if(LecturePistes.Lire(trajet,out var etat) && etat.Tour==tour &&
                   d.Reaffecter(terrain.Case,terrain.Piste,etat)){
                    e=etat;Noter("piste nationale de repli réservée");return true;
                }
            }
            return lu && !d.AttentePiste;
        }
        internal static void Actualiser(Council c){
            if(!Session() || !ReferenceEquals(registre,c.S) || registre.Escales122==null)return;
            // Conserver les conclusions du tour et le dernier reçu pour le journal.
            var dernierRecu=dossier;
            registre.Escales122.RemoveAll(x=>x!=dernierRecu && x.Phase==Phase.Fini && x.DernierTour<c.W.Turn);
            foreach(var d in registre.Escales122){
                if(d.Phase==Phase.Fini)continue;
                try{ActualiserDossier(c,d);}
                catch(Exception ex){
                    if(d.Phase==Phase.Offre)d.Rappeler();
                    else if(d.Protege)d.Geler();
                    Noter("suspension de l’escale "+d.Numero+" • "+ex.GetBaseException().Message);
                }finally{
                    if(!d.EnCours)billets.Remove(d);
                    if(d.Phase==Phase.Fini || d.Phase==Phase.Gel)reprises.Remove(d);
                }
            }
        }
        static void ActualiserDossier(Council c,Dossier d){
            if(d.Protege)Installer();
            if(d.Phase==Phase.Gel){Noter("dossier gelé, aucun renvoi");return;}
            billets.TryGetValue(d,out var ticket);
            if(!LireRetour(d,c.W.Turn,out var e)){
                if(d.Phase==Phase.Retour && !Reprise(d) && ticket!=null && !d.Applique && Perdu(d,null)){
                    if(!ticket.IsDone && c.W.Turn==d.DernierTour)return;
                    if(ticket.IsDone && (ticket.Result==PostOrderResponse.Invalid || ticket.Result==PostOrderResponse.Rejected)){
                        d.RetourRefuse(c.W.Turn,null);return;
                    }
                }
                if(d.AttentePiste){Noter("repli en attente d’une piste nationale");return;}
                if(d.Phase==Phase.Offre || d.Phase==Phase.Reserve)d.Rappeler();
                else d.Geler();
                Noter("état illisible, aucun ordre");return;
            }
            if(reprises.Remove(d)){
                if(!d.Reprendre(registre.Game,registre.Count,e)){Noter("reprise non confirmée");return;}
            }
            if(d.EnCours){
                if(ticket==null || !ticket.IsDone){
                    if(e.Tour>d.DernierTour){d.Geler();Noter("billet non résolu");}
                    return;
                }
                var resultat=ticket.Result;
                if(resultat==PostOrderResponse.Invalid || resultat==PostOrderResponse.Rejected){
                    if(d.Phase==Phase.Retour && Perdu(d,e)){d.RetourRefuse(c.W.Turn,e);return;}
                    Noter(d.RefusConfirme(e)?"vol refusé sans déplacement":"refus ambigu, dossier gelé");
                    return;
                }
                if(!d.Clore(e,resultat==PostOrderResponse.Valid)){Noter("résultat du vol non confirmé");return;}
                Noter(d.Phase==Phase.Fini?"retour confirmé":"stationnement confirmé");
                return;
            }
            if(!d.Preparer(e,Droit(c,d.D))){Noter(d.Phase.ToString());return;}
            try{
                var ordre=new Vol(new SimulationEntityGUID(d.D.Groupe),new WorldPosition(d.Destination));
                ticket=SandboxManager.PostAndTrackOrder(ordre,d.D.Visiteur);
                var billet=(IBillet)ordre;
                if(ticket==null || billet.TargetEmpireIndex!=d.D.Visiteur ||
                   billets.Any(x=>x.Key.Ticket==billet.TicketNumber || ReferenceEquals(x.Value,ticket)) ||
                   !d.Lier(billet.TicketNumber)){
                    d.Geler();Noter("billet inconnu");return;
                }
                billets.Add(d,ticket);
                Noter("ordre en attente • "+d.Phase);
            }catch(Exception ex){d.Geler();Noter("envoi incertain • "+ex.GetBaseException().Message);}
        }
    }
}
