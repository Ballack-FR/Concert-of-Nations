using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;
using ConcertStopovers.Natif;
using TypeIA=Amplitude.Mercury.Data.AI.DistrictType;

namespace Concert {
    static class Chantier29 {
        static Native Partie(Council c,int guest,int host){
            var n=c?.W.AirWorks as Native;
            return n!=null && ReferenceEquals(c.W.Bank,n) && c.S.Turn==c.W.Turn && !c.S.Cash.Frozen &&
                Rules109.Enabled(Modules109.Airports) && c.W.AtPeace(guest,host) && c.Sanction(guest,host)<2?n:null;
        }
        internal static IEnumerable<AirPlot> Explore(Council c,int guest,int host)=>
            Partie(c,guest,host)?.Sites29(c,guest,host,0,-1)??Array.Empty<AirPlot>();
        internal static AirPlot Read(Council c,int guest,int host,ulong city,int tile)=>
            city==0 || tile<0?null:Partie(c,guest,host)?.Sites29(c,guest,host,city,tile).SingleOrDefault();

        // L'appelant détient BeginPayment jusqu'à l'inscription de la livraison.
        // La même autorisation est requise pour le joueur et pour chaque IA.
        internal static AirBuildResult Build(Council c,AirPlot plot,int id,int hostPercent,out ulong district){
            district=0;
            if(!Perimetre125.Chantiers || plot==null || plot.TerreLibre36!=true || !plot.ValidQuote || id<=0 || !AirProject.Terms(plot.Cost,hostPercent,2))return AirBuildResult.Failed;
            var n=Partie(c,plot.Guest,plot.Host);
            if(n==null || (c.S.CashSequence&1)==0 || id>c.S.Serial ||
                c.S.Projets29.Count(a=>a.Id==id && a.Pending(c.W.Turn) && a.SameSite(plot) &&
                    a.HostPercent==hostPercent && a.Duration==0 && !a.Countered && a.Key==0)!=1)return AirBuildResult.Failed;
            return n.Livrer29(c,plot.Copy(),id,hostPercent,out district);
        }
    }

    sealed partial class Native {
        static class Militaire29 {
            internal static readonly FieldInfo pistes=Field(Empire,"Airfields");
            internal static readonly MethodInfo valide=Method(SimType("ConstructibleHelper"),"IsValid",
                typeof(ConstructibleDefinition),Ground.city,typeof(int));
            static bool Observe(object empire,ExtensionDistrictDefinition plan){
                var liste=pistes.GetValue(empire);
                int n=(int)Aviation.count.GetValue(liste,null);
                for(int i=0;i<n;i++){
                    var piste=Aviation.item.GetValue(liste,new object[]{i});
                    if(piste!=null && ReferenceEquals(Aviation.owner.GetValue(piste,null),empire) &&
                        ReferenceEquals(Ground.label.GetValue(piste),plan))return true;
                }
                return false;
            }
            internal static ExtensionDistrictDefinition Plan(object empire){
                // Une catégorie IA différente ne disqualifie pas une définition dont
                // le registre Airfields du constructeur établit déjà la fonction.
                ExtensionDistrictDefinition observe=null;
                bool ambigu=false,plusieurs=false;
                ExtensionDistrictDefinition plan=null;
                foreach(var d in (ConstructibleDefinition[])AirportWorks.definitions.GetValue(null)){
                    var piste=d as ExtensionDistrictDefinition;
                    if(ReferenceEquals(piste,null) || piste is AirportDefinition || piste.IsObsolete ||
                        piste.IsScenarioObsolete ||
                        piste.UnitSpawnType!=UnitSpawnType.Air)continue;
                    if(Observe(empire,piste)){
                        if(!ReferenceEquals(observe,null) && !ReferenceEquals(observe,piste))plusieurs=true;
                        observe=piste;
                    }
                    if(piste.DistrictType!=TypeIA.AirField)continue;
                    if(!ReferenceEquals(plan,null) && !ReferenceEquals(plan,piste))ambigu=true;
                    plan=piste;
                }
                return !ambigu && !ReferenceEquals(plan,null)?plan:(plusieurs?null:observe);
            }
            internal static int Prix(ExtensionDistrictDefinition d,object ville,object hote,object visiteur,
                out AirContribution apport){
                apport=default;
                if(!d.CanBeBoughtOut ||
                    !(bool)AirportWorks.currency.Invoke(null,new object[]{hote,ville,AirportWorks.cash}) ||
                    (ConstructionFailureFlags)AirportWorks.initial.Invoke(null,new object[]{d,ville})!=ConstructionFailureFlags.None)
                    return 0;
                // Seules les dépenses instantanées passent à l'investisseur.
                // L'hôte doit satisfaire lui-même tous les prérequis matériels.
                const ConstructionFailureFlags frais=ConstructionFailureFlags.NotEnoughMoney |
                    ConstructionFailureFlags.NotEnoughPopulation | ConstructionFailureFlags.NotEnoughInfluence;
                var raisons=(ConstructionFailureFlags)AirportWorks.local.Invoke(null,new object[]{d,ville,-1});
                if((raisons & ~frais)!=ConstructionFailureFlags.None)return 0;
                var tresor=department.GetValue(hote);
                object[] args={ville,d};
                int pop=(int)AirportWorks.population.Invoke(tresor,args);
                int influence=((FixedPoint)AirportWorks.influence.Invoke(tresor,args)).Raw;
                int instant=((FixedPoint)AirportWorks.money.Invoke(tresor,args)).Raw;
                int rachat=((FixedPoint)AirportWorks.price.Invoke(tresor,args)).Raw;
                if(!AirSponsor.Quote(visiteur,pop,influence,out var origine))return 0;
                apport=new AirContribution{Population=pop,InfluenceRaw=influence,Source=origine};
                return apport.Valid && origine!=AirSurvey.Key(ville)?AirPrice.Money(rachat,instant):0;
            }
        }

        bool Session29(Council c)=>portsInstalled && !Sidelined() && MainTurn(sandbox) &&
            Turn(sandbox)==c.W.Turn && c.W.Turn==c.S.Turn && !c.S.Cash.Frozen;

        // Lecture ponctuelle à la signature. Aucun devis d'une prévisualisation
        // antérieure n'autorise une modification de la ville.
        internal AirPlot[] Sites29(Council c,int guest,int host,ulong city,int tile){
            var choix=new List<AirPlot>();
            try{
                if(!Session29(c) || !AirPartners(guest,host))return Array.Empty<AirPlot>();
                
                var visiteur=At(guest);var hote=At(host);var d=Militaire29.Plan(visiteur);
                if(!AirportWorks.Skilled(d,visiteur) || !AirportWorks.Skilled(d,hote))return Array.Empty<AirPlot>();
                var cases=((ArrayWithFrame<TileInfo>)Ground.tiles.GetValue(visiteur)).Data;
                var territoires=(Array)AirSurvey.territories.GetValue(Grid);
                var villes=AirSurvey.cities.GetValue(hote);
                var service=Ground.industry.GetValue(hote);
                var visible=(Func<int,int,bool>)Delegate.CreateDelegate(typeof(Func<int,int,bool>),
                    Ground.visible.GetValue(null),Aviation.visible);
                bool Vue(int t)=>t>=0 && t<cases.Length && visible(t,guest);
                int n=(int)AirSurvey.count.GetValue(villes,null);
                var vus=new HashSet<int>();
                for(int i=0;i<n;i++){
                    var ville=AirSurvey.item.GetValue(villes,new object[]{i});
                    if(ville==null)continue;
                    ulong cle=AirSurvey.Key(ville);
                    if(city!=0 && cle!=city || !AirCityMatches(ville,hote,cle))continue;
                    int centre=AirSurvey.Center(ville);
                    if(!Vue(centre) || !ReferenceEquals(CityAt(centre),ville))continue;
                    var region=Entity(AirSurvey.region.GetValue(ville));
                    var file=Entity(Ground.projects.GetValue(ville));
                    if(region==null || file==null || !ReferenceEquals(file,
                        AirportWorks.queue.Invoke(service,new object[]{(SimulationEntityGUID)cle})) ||
                        !AirportWorks.Clear(file,int.MinValue,out var jobs) ||
                        jobs.Length>=(int)AirportWorks.capacity.Invoke(service,new object[]{file}))continue;
                    var reserves=new HashSet<int>(jobs.Select(j=>((WorldPosition)Ground.target.GetValue(j)).ToTileIndex()));
                    int prix=Militaire29.Prix(d,ville,hote,visiteur,out var apport);
                    if(prix<=0)continue;
                    foreach(int id in (IEnumerable<int>)AirSurvey.indices.GetValue(region)){
                        foreach(int t in (int[])AirSurvey.tiles.GetValue(territoires.GetValue(id))){
                            if(tile>=0 && t!=tile || centre==t || reserves.Contains(t) || !Vue(t) || cases[t].TerritoryIndex!=id ||
                                !ReferenceEquals(CityAt(t),ville) || !AirGround.Slot(Grid,t) ||
                                !AirGround.Read(Grid,ville,hote,t,out _) || Liaison.Reserve(t) ||
                                c.S.AirProjects.Any(a=>a.Tile==t && a.Pending(c.W.Turn)))continue;
                            var p=new AirPlot{Guest=guest,Host=host,City=cle,Center=centre,Tile=t,Cost=prix,
                                Visible=true,Valid=true,Skilled=true,TerreLibre36=true,Supply=apport};
                            if(!AirportWorks.Place(d,ville,p) ||
                                !(bool)Militaire29.valide.Invoke(null,new object[]{d,ville,t}))continue;
                            if(!vus.Add(t))return Array.Empty<AirPlot>();
                            p.LandValue=System.Math.Min(100,(cases[t].HasRiver()?30:0)+(cases[t].HasPOI()?45:0)+
                                System.Math.Max(0,30-5*WorldPosition.GetTileIndexDistance(centre,t)));
                            choix.Add(p);
                        }
                    }
                }
                return choix.OrderBy(p=>p.Tile).ToArray();
            }catch(Exception e){
                ReadError="Devis militaire • "+e.GetBaseException().Message;
                return Array.Empty<AirPlot>();
            }
        }

        internal AirBuildResult Livrer29(Council c,AirPlot p,int id,int part,out ulong district){
            district=0;
            var s=c.S;
            int stamp=s.CashSequence;
            bool tentative=false;
            AirBuildResult Gel(){s.Cash.Frozen=true;return AirBuildResult.Uncertain;}
            try{
                if(!p.SameQuote(Chantier29.Read(c,p.Guest,p.Host,p.City,p.Tile)))return AirBuildResult.Failed;
                
                var hote=At(p.Host);var visiteur=At(p.Guest);var d=Militaire29.Plan(visiteur);var ville=CityAt(p.Tile);
                var service=Ground.industry.GetValue(hote);var file=Entity(Ground.projects.GetValue(ville));
                var pistes=Militaire29.pistes.GetValue(hote);
                int n=(int)Aviation.count.GetValue(pistes,null);
                int civils=(int)Aviation.count.GetValue(Aviation.airports.GetValue(hote),null);
                if(ReferenceEquals(d,null) || !AirCityMatches(ville,hote,p.City) ||
                    !AirportWorks.Clear(file,p.Tile,out var avant) || !AirGround.Slot(Grid,p.Tile) ||
                    !AirGround.Read(Grid,ville,hote,p.Tile,out var initial) ||
                    !LecturePistes.Inventaire(p.Host,out var anciens) || anciens.Any(x=>x.Case==p.Tile))
                    return AirBuildResult.Failed;
                var apport=AirSponsor.Prepare(visiteur,hote,ville,p.Supply);
                int coutHote=AirProject.Share(p.Cost,part),coutVisiteur=p.Cost-coutHote;
                int a=Raw(p.Guest),b=Raw(p.Host);
                string recu="militaire-"+id,second="militaire-hote-"+id;
                if(apport==null || coutVisiteur<=0 || part>0 && coutHote<=0 ||
                    a<(coutVisiteur+(long)c.Promised(p.Guest))*1000 ||
                    coutHote>0 && b<(coutHote+(long)c.Promised(p.Host))*1000 ||
                    s.Cash.Entries.Any(x=>x.Id==recu || x.Id==second) ||
                    s.CashSequence!=stamp || !Session29(c))return AirBuildResult.Failed;

                // Le rachat marque uniquement notre construction. Aucune ponction
                // automatique de monnaie, de population ou d'influence de l'hôte.
                object[] ajout={file,d,AirportWorks.append,new WorldPosition(p.Tile),FixedPoint.Zero,0,FixedPoint.Zero,-1};
                object[] args={file};
                tentative=Changed=true;
                airChoices.Clear();
                Ground.add.Invoke(service,ajout);
                if(!AirportWorks.CheckJobs(file,avant,d,p.Tile,true) ||
                    !ReferenceEquals(ville,CityAt(p.Tile)) || !AirCityMatches(ville,hote,p.City) ||
                    !AirGround.Read(Grid,ville,hote,p.Tile,out var sol) || sol!=initial)return Gel();
                Ground.pay.Invoke(service,new object[]{file,avant.Length,AirportWorks.buy,(FixedPoint)p.Cost});
                Ground.notify.Invoke(service,args);
                Ground.clean.Invoke(service,args);
                Ground.apply.Invoke(service,args);
                SimulationController.RefreshAll();

                var construit=Ground.getDistrict.Invoke(ville,new object[]{p.Tile});
                if(!Session29(c) || s.CashSequence!=stamp || !AirportWorks.CheckJobs(file,avant,d,p.Tile,false) ||
                    !AirGround.Slot(Grid,p.Tile) || !ReferenceEquals(ville,CityAt(p.Tile)) ||
                    !AirCityMatches(ville,hote,p.City) || AirSurvey.Center(ville)!=p.Center ||
                    construit==null || !ReferenceEquals(Ground.label.GetValue(construit),d) ||
                    !ReferenceEquals(Aviation.owner.GetValue(construit,null),hote) ||
                    !ReferenceEquals(Entity(Field(Ground.dist,"Settlement").GetValue(construit)),ville) ||
                    Aviation.Tile(construit)!=p.Tile || !Aviation.Usable(construit) ||
                    (int)Aviation.count.GetValue(Aviation.airports.GetValue(hote),null)!=civils)return Gel();
                ulong cle=Aviation.Key(construit);
                pistes=Militaire29.pistes.GetValue(hote);
                if(cle==0 || initial!=0 && cle!=initial || s.Projets29.Any(x=>x.Key==cle) ||
                    s.Ports.Any(x=>x.Key==cle) || (int)Aviation.count.GetValue(pistes,null)!=n+1)return Gel();
                int trouves=0;
                for(int i=0;i<=n;i++){
                    var piste=Aviation.item.GetValue(pistes,new object[]{i});
                    if(ReferenceEquals(piste,construit))trouves++;
                    else if(piste==null || Aviation.Tile(piste)==p.Tile || Aviation.Key(piste)==cle)return Gel();
                }
                if(trouves!=1 || !LecturePistes.Inventaire(p.Host,out var apres) ||
                    !apres.Any(x=>x.Case==p.Tile && x.Piste==cle && x.Groupe==0) ||
                    anciens.Any(x=>!apres.Any(y=>x.Case==y.Case && x.Piste==y.Piste && x.Groupe==y.Groupe)) ||
                    !TerreLibre36(ville,hote,p.Tile) || Raw(p.Guest)!=a || Raw(p.Host)!=b || !apport.Pay())return Gel();

                // La réception précède les deux débits. L'argent disparaît dans
                // un compte de dépense, sans subvention ni droit de transit civil.
                var depense=new Expense(this);
                var paiements=new Ledger();
                int compte=Count+1;
                if(!Session29(c) || s.CashSequence!=stamp || Raw(p.Guest)!=a || Raw(p.Host)!=b ||
                    paiements.Pay(depense,recu,s.Turn,p.Guest,compte,coutVisiteur)!=Outcome.Paid ||
                    Raw(p.Host)!=b || coutHote>0 &&
                    paiements.Pay(depense,second,s.Turn,p.Host,compte,coutHote)!=Outcome.Paid ||
                    Raw(p.Guest)!=a-coutVisiteur*1000L || Raw(p.Host)!=b-coutHote*1000L ||
                    depense.Raw(compte)!=p.Cost*1000L || s.CashSequence!=stamp)return Gel();
                s.Cash.Entries.AddRange(paiements.Entries);
                s.Cash.Check(Count+2,s.Turn);
                district=cle;
                return AirBuildResult.Built;
            }catch(Exception e){
                ReadError="Chantier militaire • "+e.GetBaseException().Message;
                return tentative?Gel():AirBuildResult.Failed;
            }
        }
    }
}
