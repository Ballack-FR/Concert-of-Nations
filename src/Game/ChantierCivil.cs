using System;
using System.Reflection;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Data.Simulation.Prerequisites;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;

namespace Concert {
    sealed partial class Native : IAirWorks {
        // The simulation types are internal. Resolve the same validators and queue
        // used by the native buyout order, independently of the extractor permit.
        static class AirportWorks {
            static readonly Type helper=SimType("ConstructibleHelper"),definition=typeof(ConstructibleDefinition),
                job=Ground.array.FieldType.GetElementType(),science=Cooperation.science.FieldType;
            internal static readonly FieldInfo definitions=Field(Ground.works,"constructibleDefinitions"),
                districts=Field(Ground.world.GetNestedType("Maps",BindingFlags.Public|BindingFlags.NonPublic),"DistrictMap"),
                flags=Field(Ground.city,"CityFlags"),battles=Field(Sandbox,"BattleRepository"),
                key=Field(job,"ConstructionGUID"),asset=Field(job,"ConstructibleDefinition"),
                done=Field(job,"Completed"),bought=Field(job,"HasBeenBoughtOut"),
                invested=Field(job,"InvestedResource"),cost=Field(job,"Cost"),failure=Field(job,"FailureFlags"),
                provider=Field(job,"ProvidedByOtherEmpireIndex");
            internal static readonly MethodInfo unlock=Method(helper,"CheckUnlockPrerequisite",definition,Empire),
                technology=Method(science,"FindTechnologyIndexForConstructibleUnlock",typeof(StaticString)),
                forbidden=Method(science,"IsConstructibleForbidden",typeof(StaticString)),
                era=Method(helper,"CheckPrerequisite",typeof(EraPrerequisite),Empire),
                faction=Method(helper,"CheckPrerequisite",typeof(FactionPrerequisite),Empire),
                action=Method(helper,"CheckActionTypePrerequisite",definition,Empire),
                allowed=Method(helper,"CheckProhibitionPrerequisite",definition,Empire),
                unique=Method(helper,"CheckEmpireUnicityPrerequisite",definition,Empire),
                religion=Method(helper,"CheckReligionAffinityPrerequisite",typeof(StaticString),Empire),
                initial=Method(helper,"CheckPrerequisitesFor_Part1",definition,Ground.city),
                local=Method(helper,"CheckPrerequisitesFor_Part2",definition,Ground.city,typeof(int)),
                placement=MethodN(helper,"FillDistrictPlacementEvaluationFailureFlags",5),
                terrain=MethodN(helper,"CheckTilePrerequisite",4),
                battle=Method(battles.FieldType,"IsBattleOngoingAt",typeof(int)),
                queue=Method(Ground.works,"GetQueueFor",typeof(SimulationEntityGUID)),
                capacity=Method(Ground.works,"GetMaximumConstructionInQueue",Ground.queue),
                currency=MethodN(Ground.works,"CanUseCurrencyForConstructionBuyout",3),
                population=Method(Treasury,"GetConstructiblePopulationCost",Ground.city,definition),
                influence=Method(Treasury,"GetConstructibleInfluenceInstantCost",Ground.city,definition),
                money=Method(Treasury,"GetConstructibleMoneyInstantCost",Ground.city,definition),
                price=Method(Treasury,"GetBuyoutCost",Ground.city,definition);
            internal static readonly object regular=Enum.Parse(terrain.GetParameters()[3].ParameterType,"None"),
                cash=Enum.Parse(currency.GetParameters()[2].ParameterType,"Money"),
                append=Enum.Parse(Ground.add.GetParameters()[2].ParameterType,"AtEnd"),
                buy=Enum.Parse(Ground.pay.GetParameters()[2].ParameterType,"Money");

            // A second candidate makes the requested type ambiguous. Never fall
            // back to a military airfield or to a guessed localized name.
            internal static AirportDefinition Blueprint(){
                AirportDefinition found=null;
                foreach(var d in (ConstructibleDefinition[])definitions.GetValue(null)){
                    var airport=d as AirportDefinition;
                    if(ReferenceEquals(airport,null) || airport.IsObsolete || airport.IsScenarioObsolete)continue;
                    if(!ReferenceEquals(found,null))return null;
                    found=airport;
                }
                return found;
            }
            internal static bool Skilled(ExtensionDistrictDefinition d,object guest)=>Maitrise35(d,guest)==true;
            internal static bool? Maitrise35(ExtensionDistrictDefinition d,object guest){
                if(ReferenceEquals(d,null) || d.IsObsolete || d.IsScenarioObsolete || d is AirportDefinition && !d.NeedToBeUnlocked)return null;
                if(
                    !(bool)unlock.Invoke(null,new object[]{d,guest}))return false;
                var office=Cooperation.science.GetValue(guest);
                int i=(int)technology.Invoke(office,new object[]{d.Name});
                var rows=Cooperation.Data(office);
                if(i<0 || i>=rows.Length)return null;
                return (TechnologyStates)Cooperation.stage.GetValue(rows.GetValue(i))==TechnologyStates.Completed;
            }
            // IsValid(def, city, tile) folds the host's scientific unlock into
            // IsValid(def, empire). Keep each other empire rule on the owner.
            // No change to a definition, a research list or a global validator.
            internal static bool Allowed(AirportDefinition d,object host){
                object[] pair={d,host};
                return !(bool)forbidden.Invoke(Cooperation.science.GetValue(host),new object[]{d.Name}) &&
                    (bool)era.Invoke(null,new object[]{d.EraPrerequisite,host}) &&
                    (bool)faction.Invoke(null,new object[]{d.FactionPrerequisite,host}) &&
                    (bool)action.Invoke(null,pair) && (bool)allowed.Invoke(null,pair) && (bool)unique.Invoke(null,pair) &&
                    (bool)religion.Invoke(null,new object[]{d.ReligionAffinityPrerequisite.ElementName,host});
            }
            internal static bool Place(ExtensionDistrictDefinition d,object city,AirPlot plot){
                var state=(CityFlags)flags.GetValue(city);
                if((state & (CityFlags.Besieged|CityFlags.Captured|CityFlags.DistrictCenterBeingRansacked|
                    CityFlags.DistrictCenterBeingStolen|CityFlags.DistrictCenterBeingRazed))!=0 ||
                    (bool)battle.Invoke(battles.GetValue(null),new object[]{plot.Tile}))return false;
                object[] args={plot.Tile,d,plot.Host,(SimulationEntityGUID)plot.City,DistrictPlacementFailureFlags.None};
                placement.Invoke(null,args);
                return (DistrictPlacementFailureFlags)args[4]==DistrictPlacementFailureFlags.None &&
                    (bool)terrain.Invoke(null,new object[]{d,city,plot.Tile,regular});
            }
            internal static int Price(AirportDefinition d,object city,object host,object guest,AirportScan scan,
                out AirContribution supply){
                supply=default;
                if(scan!=null)scan.Prices++;
                if(!d.CanBeBoughtOut){if(scan!=null)scan.NoBuyout++;return 0;}
                if(!(bool)currency.Invoke(null,new object[]{host,city,cash})){
                    if(scan!=null)scan.NoCurrency++;
                    return 0;
                }
                var first=(ConstructionFailureFlags)initial.Invoke(null,new object[]{d,city});
                if(first!=ConstructionFailureFlags.None){
                    if(scan!=null){scan.CityRefusals++;scan.FirstFlags|=first;}
                    return 0;
                }
                var treasury=department.GetValue(host);
                object[] args={city,d};
                int people=(int)population.Invoke(treasury,args);
                int culture=((FixedPoint)influence.Invoke(treasury,args)).Raw;
                int instant=((FixedPoint)money.Invoke(treasury,args)).Raw;
                var reasons=(ConstructionFailureFlags)local.Invoke(null,new object[]{d,city,-1});
                bool allowed=AirInputs.Check(d,guest,host,reasons,out bool strategic,out var blocked);
                if(scan!=null){
                    if(people!=0)scan.WithPopulation++;
                    if(culture!=0)scan.WithInfluence++;
                    if(instant!=0)scan.WithMoney++;
                    if(blocked!=ConstructionFailureFlags.None){scan.LocalRefusals++;scan.LocalFlags|=blocked;}
                }
                if(!allowed)return 0;
                if(!AirSponsor.Quote(guest,people,culture,out ulong source)){
                    if(scan!=null)scan.SponsorRefusals++;
                    return 0;
                }
                supply=new AirContribution{Population=people,InfluenceRaw=culture,Source=source,Strategic=strategic};
                if(!supply.Valid || supply.Source==AirSurvey.Key(city))return 0;
                int raw=((FixedPoint)price.Invoke(treasury,args)).Raw;
                int units=AirPrice.Money(raw,instant);
                if(units==0 && scan!=null)scan.BadAmount++;
                return units;
            }

            // NotifyEndedConstruction scans the entire queue. Append last and
            // refuse if another job could also finish in the same pass.
            internal static bool Clear(object queue,int tile,out object[] before){
                var works=Ground.items.GetValue(queue);
                int n=(int)Ground.length.GetValue(works);
                var jobs=(Array)Ground.array.GetValue(works);
                before=new object[n];
                for(int i=0;i<n;i++){
                    object j=jobs.GetValue(i);
                    if(((WorldPosition)Ground.target.GetValue(j)).ToTileIndex()==tile || (bool)done.GetValue(j) ||
                        (bool)bought.GetValue(j) || (FixedPoint)invested.GetValue(j)>=(FixedPoint)cost.GetValue(j))return false;
                    // Construction is a struct. GetValue boxed an independent copy.
                    before[i]=j;
                }
                return true;
            }
            internal static bool CheckJobs(object queue,object[] before,ExtensionDistrictDefinition d,int tile,bool added){
                var works=Ground.items.GetValue(queue);
                if((int)Ground.length.GetValue(works)!=before.Length+(added?1:0))return false;
                var jobs=(Array)Ground.array.GetValue(works);
                // Native revalidation can change cost, failure flags and resource
                // access. It cannot spend production or buy another job for us.
                for(int i=0;i<before.Length;i++){
                    var previous=before[i];var current=jobs.GetValue(i);
                    if(!key.GetValue(previous).Equals(key.GetValue(current)) ||
                        ((FixedPoint)invested.GetValue(previous)).Raw!=((FixedPoint)invested.GetValue(current)).Raw ||
                        (bool)bought.GetValue(previous)!=(bool)bought.GetValue(current) || (bool)done.GetValue(current))return false;
                }
                if(!added)return true;
                var j=jobs.GetValue(before.Length);
                return ReferenceEquals(asset.GetValue(j),d) && ((WorldPosition)Ground.target.GetValue(j)).ToTileIndex()==tile &&
                    (int)provider.GetValue(j)==-1 && !(bool)done.GetValue(j) && !(bool)bought.GetValue(j) &&
                    (ConstructionFailureFlags)failure.GetValue(j)==ConstructionFailureFlags.None &&
                    AirGround.Slot(Ground.map.GetValue(null),tile,j);
            }
        }

        // A Native instance lasts one inspection. Only the catalogue lookup
        // is shared between Explore and the independent reads before Build.
        readonly Lazy<AirportDefinition> airportPlan=new Lazy<AirportDefinition>(AirportWorks.Blueprint);

        // One Explore pass only. Placement is always per tile.
        sealed class AirportScan {
            internal readonly int Guest;
            internal int GroundRejected,PlaceRejected,HostRejected,QueueRejected,CostRejected,Errors;
            internal int Placements133,Prices,NoBuyout,NoCurrency,CityRefusals,LocalRefusals,WithPopulation,WithInfluence,WithMoney,BadAmount;
            internal ConstructionFailureFlags FirstFlags,LocalFlags;
            internal object City;
            internal int Price,SponsorRefusals;
            internal AirContribution Supply;
            internal AirportScan(int guest){Guest=guest;}
        }

        bool IAirWorks.Skilled(int guest){
            if(!portsInstalled || Sidelined() || guest<0 || guest>=Count || !(bool)alive.GetValue(At(guest)))return false;
            try{return AirportWorks.Skilled(airportPlan.Value,At(guest));}
            catch(Exception e){ReadError="Technologie aéroportuaire ("+e.GetBaseException().GetType().Name+")";return false;}
        }
        void QuoteAirport(AirPlot plot,AirportScan scan,out bool panne){
            panne=false;
            plot.TerreLibre36=null;plot.Valid=false;plot.Cost=0;plot.Skilled=false;plot.Supply=default;
            if(!portsInstalled || Sidelined() || !plot.Visible || plot.Guest==plot.Host || plot.City==0 ||
                plot.Host<0 || plot.Host>=Count || plot.Guest<0 || plot.Guest>=Count || plot.Tile<0){
                if(scan!=null)scan.GroundRejected++;
                return;
            }
            try{
                var d=airportPlan.Value;
                var guest=At(plot.Guest);var host=At(plot.Host);
                if(ReferenceEquals(d,null) || !(bool)alive.GetValue(guest) || !(bool)alive.GetValue(host)){
                    if(scan!=null)scan.HostRejected++;
                    return;
                }
                plot.Skilled=scan==null?AirportWorks.Skilled(d,guest):scan.Guest==plot.Guest;
                if(!plot.Skilled){if(scan!=null)scan.HostRejected++;return;}
                int tile=plot.Tile;
                if(!AirGround.Slot(Grid,tile)){if(scan!=null)scan.QueueRejected++;return;}
                var city=CityAt(tile);
                if(!(bool)Aviation.visible.Invoke(Ground.visible.GetValue(null),new object[]{tile,plot.Guest}) ||
                    !AirCityMatches(city,host,plot.City) || !AirGround.Read(Grid,city,host,tile,out _)){
                    if(scan!=null)scan.GroundRejected++;
                    return;
                }
                plot.TerreLibre36=true; // AirGround.Read vient de contrôler cette case.
                if(!AirportWorks.Place(d,city,plot)){if(scan!=null)scan.PlaceRejected++;return;}
                if(scan!=null)scan.Placements133++;
                if(!AirportWorks.Allowed(d,host)){if(scan!=null)scan.HostRejected++;return;}
                var office=Ground.industry.GetValue(host);
                var q=Entity(Ground.projects.GetValue(city));
                if(q==null || !ReferenceEquals(q,AirportWorks.queue.Invoke(office,new object[]{(SimulationEntityGUID)plot.City})) ||
                    !AirportWorks.Clear(q,tile,out var jobs) || jobs.Length>=(int)AirportWorks.capacity.Invoke(office,new object[]{q})){
                    if(scan!=null)scan.QueueRejected++;
                    return;
                }
                if(scan!=null && ReferenceEquals(scan.City,city)){
                    plot.Cost=scan.Price;plot.Supply=scan.Supply;plot.Valid=plot.Cost>0;
                    if(!plot.Valid)scan.CostRejected++;
                    return;
                }
                plot.Cost=AirportWorks.Price(d,city,host,guest,scan,out plot.Supply);
                if(scan!=null){scan.City=city;scan.Price=plot.Cost;scan.Supply=plot.Supply;}
                plot.Valid=plot.Cost>0;
                if(!plot.Valid && scan!=null)scan.CostRejected++;
            }catch(Exception e){
                panne=true;
                if(scan!=null)scan.Errors++;
                ReadError="Devis aéroportuaire ("+e.GetBaseException().GetType().Name+")";
            }
        }

        AirBuildResult IAirWorks.Build(AirPlot plot,out ulong district){
            district=0;
            bool attempted=false;
            try{
                if(plot==null || !portsInstalled || Sidelined() || !MainTurn(sandbox))return AirBuildResult.Failed;
                var fresh=Lire139(plot.Guest,plot.Host,plot.City,plot.Tile,out _,out bool panne);
                if(panne)return AirBuildResult.LectureImpossible139;
                if(fresh==null || !fresh.Valid || !fresh.Visible || !fresh.Skilled || fresh.Host!=plot.Host ||
                    fresh.Guest!=plot.Guest || fresh.City!=plot.City || fresh.Center!=plot.Center || fresh.Tile!=plot.Tile ||
                    fresh.Cost!=plot.Cost || fresh.Cost<=0 || !fresh.Supply.Same(plot.Supply))return AirBuildResult.Failed;
                var d=airportPlan.Value;
                var host=At(plot.Host);var city=CityAt(plot.Tile);
                var office=Ground.industry.GetValue(host);var q=Entity(Ground.projects.GetValue(city));
                var ports=Aviation.airports.GetValue(host);
                int n=(int)Aviation.count.GetValue(ports,null);
                if(ReferenceEquals(d,null) || !AirportWorks.Clear(q,plot.Tile,out var before) ||
                    !AirCityMatches(city,host,plot.City) || !AirGround.Slot(Grid,plot.Tile) ||
                    !AirGround.Read(Grid,city,host,plot.Tile,out var original))return AirBuildResult.Failed;
                var sponsor=AirSponsor.Prepare(At(plot.Guest),host,city,fresh.Supply);
                if(sponsor==null)return AirBuildResult.Failed;
                // No reservation of inhabitants and no automatic payment by the host.
                object[] add={q,d,AirportWorks.append,new WorldPosition(plot.Tile),FixedPoint.Zero,0,FixedPoint.Zero,-1};
                object[] queue={q};
                attempted=Changed=true;
                airChoices.Clear();
                Ground.add.Invoke(office,add);
                if(!AirportWorks.CheckJobs(q,before,d,plot.Tile,true) || !ReferenceEquals(city,CityAt(plot.Tile)) ||
                    !AirCityMatches(city,host,plot.City) || AirSurvey.Center(city)!=plot.Center ||
                    !AirGround.Read(Grid,city,host,plot.Tile,out var current) || current!=original)return AirBuildResult.Uncertain;
                // The ledger already charged the agreed shares. Buyout only annotates
                // the job. The game's separate host Pay must never be invoked.
                Ground.pay.Invoke(office,new object[]{q,before.Length,AirportWorks.buy,(FixedPoint)plot.Cost});
                Ground.notify.Invoke(office,queue);
                Ground.clean.Invoke(office,queue);
                Ground.apply.Invoke(office,queue);
                SimulationController.RefreshAll();
                if(!AirportWorks.CheckJobs(q,before,d,plot.Tile,false) || !AirGround.Slot(Grid,plot.Tile) ||
                    !ReferenceEquals(city,CityAt(plot.Tile)) ||
                    !AirCityMatches(city,host,plot.City) || AirSurvey.Center(city)!=plot.Center)return AirBuildResult.Uncertain;
                var built=Ground.getDistrict.Invoke(city,new object[]{plot.Tile});
                ports=Aviation.airports.GetValue(host);
                if(built==null || !ReferenceEquals(Aviation.owner.GetValue(built,null),host) ||
                    !ReferenceEquals(Ground.label.GetValue(built),d) || Aviation.Tile(built)!=plot.Tile ||
                    !Aviation.Usable(built) || Aviation.Key(built)==0 || (original!=0 && Aviation.Key(built)!=original) ||
                    (int)Aviation.count.GetValue(ports,null)!=n+1)
                    return AirBuildResult.Uncertain;
                for(int i=0;i<=n;i++)if(ReferenceEquals(Aviation.item.GetValue(ports,new object[]{i}),built)){
                    // Settle only a proven delivery, still within the receipt lock.
                    // A discrepancy after native mutation must never trigger a retry.
                    if(!TerreLibre36(city,host,plot.Tile) || !sponsor.Pay())return AirBuildResult.Uncertain;
                    district=Aviation.Key(built);
                    return AirBuildResult.Built;
                }
                return AirBuildResult.Uncertain;
            }catch(Exception e){
                ReadError="Chantier aéroportuaire ("+e.GetBaseException().GetType().Name+")";
                return attempted?AirBuildResult.Uncertain:AirBuildResult.Failed;
            }
        }
    }
}
