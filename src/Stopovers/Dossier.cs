using System;
using System.Linq;
using Newtonsoft.Json;
namespace ConcertStopovers.Natif {
    internal enum Phase { Offre, Reserve, Aller, Stationne, Repli, Retour, Fini, Gel }

    [JsonObject(MemberSerialization.OptIn,ItemRequired=Required.Always)]
    internal sealed class Dossier {
        [JsonProperty] internal Demande D {get;private set;}
        [JsonProperty] internal Phase Phase {get;private set;}
        [JsonProperty] internal ulong Depart {get;private set;}
        [JsonProperty] internal ulong Piste {get;private set;}
        // La demande signée reste immuable. Une piste de secours ne vaut que pour la restitution.
        [JsonProperty(Required=Required.Default,NullValueHandling=NullValueHandling.Ignore)]
        int? secours;
        [JsonProperty(Required=Required.Default,DefaultValueHandling=DefaultValueHandling.Ignore)]
        ulong abri;
        internal bool AttentePiste=>secours==-1;
        internal int Terrain=>secours??D.Origine;
        internal ulong Identifiant=>secours.HasValue?abri:Depart;
        internal Demande Trajet {
            get {
                if(!secours.HasValue)return D;
                var vol=D.Copie();vol.Origine=Terrain;return vol;
            }
        }
        [JsonProperty] ulong[] unites;
        [JsonProperty] int tour;
        [JsonProperty] bool rappel;
        [JsonProperty] int refusRetour=-1;
        [JsonProperty("NumeroDossier",Required=Required.Default,DefaultValueHandling=DefaultValueHandling.Ignore)]
        internal int Numero {get;set;}
        [JsonProperty(Required=Required.Default,DefaultValueHandling=DefaultValueHandling.Ignore)]
        internal bool ContreOffre {get;private set;}
        internal int Repondant=>ContreOffre?D.Visiteur:D.Hote;
        // Aucun ticket d’une session précédente n’autorise un déplacement.
        internal uint Ticket {get;private set;}
        internal bool Applique {get;private set;}
        internal bool EnCours=>Phase==Phase.Aller || Phase==Phase.Retour;
        internal bool Protege=>Phase!=Phase.Offre && Phase!=Phase.Fini;
        internal bool Reserve(int site)=>Protege && site>=0 && (site==Terrain || site==D.Accueil);
        internal int Destination=>Phase==Phase.Aller?D.Accueil:Phase==Phase.Retour?Terrain:-1;
        internal bool Contient(ulong u)=>unites!=null && Array.IndexOf(unites,u)>=0;
        internal bool Commun(Dossier autre)=>unites.Any(autre.Contient);
        internal int DernierTour=>tour;
        static bool DemandeValide(Demande d)=>d!=null && !string.IsNullOrWhiteSpace(d.Partie) &&
            d.Visiteur>=0 && d.Hote>=0 && d.Hote!=d.Visiteur && d.Groupe!=0 && d.Debut>=0 &&
            d.Origine>=0 && d.Accueil>=0 && d.Origine!=d.Accueil && d.Fin>d.Debut && d.Fin-d.Debut<30;
        static bool Effectif(ulong[] u)=>u!=null && u.Length>0 && !u.Contains(0UL) && u.Distinct().Count()==u.Length;
        bool Escadrille(EtatPistes e)=>e!=null && e.Tour>=tour && e.Groupe==D.Groupe && e.EmpireGroupe==D.Visiteur &&
            e.Accueil==Piste && Effectif(e.Unites) &&
            e.Unites.Length==unites.Length && e.Unites.All(Contient);
        bool Attache(EtatPistes e,bool chezHote)=>Escadrille(e) && !AttentePiste &&
            e.Origine==Identifiant && e.ProprietaireOrigine==D.Visiteur &&
            e.Position==(chezHote?D.Accueil:Terrain) && e.LienGroupe==(chezHote?Piste:Identifiant) &&
            e.OccupantAccueil==(chezHote?D.Groupe:0UL) && e.OccupantOrigine==(chezHote?0UL:D.Groupe);
        internal bool AuSol=>Phase==Phase.Stationne || Phase==Phase.Repli;
        internal void PertePiste(){
            if(!AuSol)return;
            Rappeler();secours=-1;abri=0;
        }
        internal bool Reaffecter(int site,ulong id,EtatPistes e){
            if(Phase!=Phase.Repli || site<0 || site==D.Accueil || id==0 || id==Piste ||
               !Escadrille(e) || e.Position!=D.Accueil || e.LienGroupe!=Piste || e.OccupantAccueil!=D.Groupe ||
               e.Origine!=id || e.ProprietaireOrigine!=D.Visiteur || e.OccupantOrigine!=0 ||
               !e.DepartLibre36 || !e.Visible || !e.Portee)return false;
            secours=site;abri=id;tour=e.Tour;return true;
        }
        bool AccueilValide(EtatPistes e)=>e.ProprietaireAccueil==D.Hote && e.TerreAccueil36==true && e.ServiceAccueil;
        bool Possible(EtatPistes e,bool retour,bool autorise)=>Attache(e,retour) && e.Mobile && !e.MouvementEpuise && e.Libre &&
            e.Portee && e.Visible && e.DepartLibre36 && (retour || (autorise && !rappel &&
            e.Tour>=D.Debut && e.Tour<D.Fin && AccueilValide(e)));
        internal static Dossier Proposer(Demande d,int auteur,EtatPistes e,bool autorise){
            if(!Concert.Perimetre125.Escales || !DemandeValide(d) || auteur!=d.Visiteur || !autorise || e==null || e.Tour!=d.Debut ||
                e.Origine==0 || e.Accueil==0 || e.Origine==e.Accueil || !Effectif(e.Unites))return null;
            var res=new Dossier{D=d.Copie(),Depart=e.Origine,Piste=e.Accueil,unites=e.Unites.ToArray(),tour=e.Tour};
            return res.Possible(e,false,true)?res:null;
        }
        internal bool Signable(EtatPistes e)=>Phase==Phase.Offre && Possible(e,false,true);
        internal bool Contrer(int auteur,int fin,EtatPistes e,bool autorise){
            // Une seule révision. Les deux échéances doivent encore permettre le départ.
            if(!Concert.Perimetre125.Escales || !autorise || ContreOffre || auteur!=D.Hote || !Signable(e) ||
               fin==D.Fin || fin<=e.Tour || fin-D.Debut>=30)return false;
            var contre=D.Copie();
            contre.Fin=fin;
            D=contre;ContreOffre=true;tour=e.Tour;
            return true;
        }
        internal bool Signer(int auteur,EtatPistes e,bool autorise){
            if(!Concert.Perimetre125.Escales || Phase!=Phase.Offre || auteur!=Repondant || !Possible(e,false,autorise))return false;
            tour=e.Tour;Phase=Phase.Reserve;return true;
        }
        [JsonProperty(Required=Required.Default,DefaultValueHandling=DefaultValueHandling.Ignore)]
        internal bool Refusee {get;private set;}
        internal void Rejeter(){if(Phase==Phase.Offre){Refusee=true;Rappeler();}}
        internal void Rappeler(){
            rappel=true;
            if(Phase==Phase.Offre || Phase==Phase.Reserve)Phase=Phase.Fini;
            if(Phase==Phase.Stationne)Phase=Phase.Repli;
        }
        internal bool Preparer(EtatPistes e,bool autorise){
            if(EnCours || Phase==Phase.Gel || Phase==Phase.Fini || e==null || e.Tour<tour)return false;
            tour=e.Tour;
            if(Phase==Phase.Offre){if(!autorise || !Signable(e))Rappeler();return false;}
            bool retour=Phase!=Phase.Reserve;
            if(!retour && (!autorise || tour>=D.Fin || e.TerreOrigine36!=true || !AccueilValide(e) || !Attache(e,false))){
                Rappeler();return false;
            }
            if(retour && !Attache(e,true))return Geler();
            if(retour && (!autorise || !AccueilValide(e) || tour>D.Fin))Rappeler();
            if(retour && (Phase!=Phase.Repli || e.Tour<=refusRetour) || !Possible(e,retour,autorise))return false;
            Phase=retour?Phase.Retour:Phase.Aller;Ticket=0;Applique=false;return true;
        }
        internal bool Lier(uint ticket){
            if(!EnCours || Ticket!=0 || ticket==0)return false;
            Ticket=ticket;return true;
        }
        internal bool Correspond(uint ticket,ulong groupe,int acteur,int destination)=>EnCours && !Applique &&
            ticket!=0 && Ticket==ticket && D.Visiteur==acteur && D.Groupe==groupe && Destination==destination;
        internal bool Revalider(EtatPistes e,bool autorise)=>EnCours && !Applique && Ticket!=0 && e!=null &&
            e.Tour==tour && Possible(e,Phase==Phase.Retour,autorise);
        internal bool Traite(EtatPistes e){
            if(!EnCours || Ticket==0 || Applique || !Attache(e,Phase==Phase.Aller) || e.Tour!=tour ||
                e.Mobile || !e.MouvementEpuise || !e.Libre || !e.DepartLibre36 || (Phase==Phase.Aller && !AccueilValide(e)))return Geler();
            Applique=true;return true;
        }
        // Même si le district national disparaît, un refus certain, sans application,
        // n'autorise qu'une nouvelle recherche. Le prochain vol exigera toutes les preuves.
        internal bool RetourRefuse(int maintenant,EtatPistes e){
            if(Phase!=Phase.Retour || Applique || Ticket==0 || maintenant<tour ||
               e!=null && (!Escadrille(e) || e.Position!=D.Accueil || e.LienGroupe!=Piste ||
                    e.OccupantAccueil!=D.Groupe || e.OccupantOrigine==D.Groupe))return Geler();
            tour=refusRetour=maintenant;Ticket=0;Phase=Phase.Repli;
            PertePiste();return true;
        }
        internal bool RefusConfirme(EtatPistes e){
            // Le jeu confirme un refus avant mouvement. Un retour refusé conserve ses deux réservations.
            if(!EnCours || Applique || Ticket==0 || !Attache(e,Phase==Phase.Retour))return Geler();
            tour=e.Tour;Ticket=0;
            if(Phase==Phase.Retour){Phase=Phase.Repli;refusRetour=tour;}
            else Phase=Phase.Fini;
            return true;
        }
        internal bool Clore(EtatPistes e,bool valide){
            if(!EnCours || !valide || !Applique || !Attache(e,Phase==Phase.Aller))return Geler();
            Phase=Phase==Phase.Aller?(rappel?Phase.Repli:Phase.Stationne):Phase.Fini;
            tour=e.Tour;Ticket=0;Applique=false;return true;
        }
        internal bool Geler(){Phase=Phase.Gel;return false;}
        internal bool Coherent(string partie,int n)=>Numero>=0 && DemandeValide(D) && D.Partie==partie && D.Hote<n &&
            D.Visiteur<n && Depart!=0 && Piste!=0 && Depart!=Piste && tour>=D.Debut &&
            (secours==null?abri==0:rappel && (AttentePiste?abri==0 && (Phase==Phase.Repli || Phase==Phase.Gel):
                Terrain>=0 && Terrain!=D.Accueil && abri!=0 && abri!=Piste &&
                (Phase==Phase.Repli || Phase==Phase.Retour || Phase==Phase.Fini || Phase==Phase.Gel))) &&
            Effectif(unites) && Enum.IsDefined(typeof(Phase),Phase);
        internal bool Reprendre(string partie,int n,EtatPistes e){
            if(!Coherent(partie,n) || EnCours || Phase==Phase.Gel)return Geler();
            if(Phase==Phase.Fini)return true;
            if(Phase==Phase.Offre || Phase==Phase.Reserve){
                // Aucun ordre en vol. Une ancienne offre ne doit jamais verrouiller une piste.
                if(!Attache(e,false) || !AccueilValide(e))Rappeler();
                return true;
            }
            if(!Attache(e,Phase==Phase.Stationne || Phase==Phase.Repli))return Geler();
            return true;
        }
    }
}
