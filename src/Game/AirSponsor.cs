using System;
using System.Reflection;
using System.Threading;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury.Simulation;

namespace Concert {
    sealed partial class Native {
        // One synchronous purchase. No simulation reference is retained by the contract.
        sealed class AirSponsor {
            static readonly FieldInfo capital=Field(Major,"Capital"),seat=Field(Ground.city,"IsCapital"),
                interior=Field(Empire,"DepartmentOfTheInterior"),stock=Field(Major,"InfluenceStock"),
                population=Field(Ground.city,"Population"),queued=Field(Ground.city,"QueuedPopulation"),
                invested=Field(Ground.city,"InvestedPopulation"),
                cultureOwner=Field(Ground.culture.FieldType,"majorEmpire"),interiorOwner=Field(interior.FieldType,"majorEmpire");
            static readonly MethodInfo consume=Method(interior.FieldType,"CanSettlementConsumePopulation",Ground.city),
                invest=Method(interior.FieldType,"InvestPopulation",Ground.city,typeof(int),typeof(bool),typeof(bool)),
                pay=Method(Ground.culture.FieldType,"Pay",typeof(FixedPoint)),
                exact=Method(typeof(FixedPoint),"FixedPointFromRawValue",typeof(int));

            static int Amount(FieldInfo field,object owner)=>((EditableProperty)field.GetValue(owner)).Value.Raw;
            static bool Active(object empire){
                if(!Major.IsInstanceOfType(empire) || !(bool)alive.GetValue(empire))return false;
                int i=(int)index.GetValue(empire);
                return i>=0 && i<Size(Current) && ReferenceEquals(((Array)majors.GetValue(Current)).GetValue(i),empire);
            }
            static bool Viable(object guest,object city,ulong id){
                if(!AirCityMatches(city,guest,id) || !(bool)seat.GetValue(city))return false;
                var office=interior.GetValue(guest);
                int center=AirSurvey.Center(city);
                var state=(CityFlags)AirportWorks.flags.GetValue(city);
                return center>=0 && office!=null && ReferenceEquals(interiorOwner.GetValue(office),guest) &&
                    Convert.ToUInt64(consume.Invoke(office,new object[]{city}))==0 &&
                    (state & (CityFlags.DistrictCenterBeingRansacked|CityFlags.DistrictCenterBeingStolen|
                        CityFlags.DistrictCenterBeingRazed))==0 &&
                    !(bool)AirportWorks.battle.Invoke(AirportWorks.battles.GetValue(null),new object[]{center});
            }
            static FixedPoint Influence(int raw)=>(FixedPoint)exact.Invoke(null,new object[]{raw});
            internal static bool Quote(object guest,int people,int influenceRaw,out ulong source){
                source=0;
                if(!OnThread(Current) || Online(Current) || !Active(guest) || people<0 || influenceRaw<0)return false;
                if(influenceRaw>0){
                    var culture=Ground.culture.GetValue(guest);
                    if(culture==null || !ReferenceEquals(cultureOwner.GetValue(culture),guest) ||
                        Influence(influenceRaw).Raw!=influenceRaw)return false;
                }
                int free=0;
                var cost=new AirContribution{Population=people,InfluenceRaw=influenceRaw};
                if(people>0){
                    var city=Entity(capital.GetValue(guest));
                    if(city==null)return false;
                    cost.Source=AirSurvey.Key(city);
                    if(!Viable(guest,city,cost.Source))return false;
                    // InvestedPopulation was already subtracted from Population by the game.
                    int count=Amount(population,city),reserved=Amount(queued,city);
                    if(reserved<0 || count<reserved || Amount(invested,city)<0)return false;
                    free=(count-reserved)/1000;
                }
                if(!cost.Available(free,Amount(stock,guest)))return false;
                source=cost.Source;
                return true;
            }

            sealed class Snapshot {
                internal readonly object Empire,City;
                internal readonly int People,Influence;
                readonly ulong id;
                readonly int reserved,committed,cash;
                internal Snapshot(object empire,object city){
                    Empire=empire;City=city;
                    Influence=Amount(stock,empire);cash=Amount(balance,empire);
                    if(city==null)return;
                    id=AirSurvey.Key(city);
                    People=Amount(population,city);
                    reserved=Amount(queued,city);committed=Amount(invested,city);
                }
                internal int PeopleNow=>City==null?0:Amount(population,City);
                internal int InfluenceNow=>Amount(stock,Empire);
                internal bool Intact()=>Active(Empire) && Amount(balance,Empire)==cash &&
                    (City==null || AirCityMatches(City,Empire,id) && Amount(queued,City)==reserved &&
                        Amount(invested,City)==committed);
                internal bool Unchanged()=>Intact() && PeopleNow==People && InfluenceNow==Influence;
            }
            readonly object box;
            readonly Snapshot payer,owner;
            readonly AirContribution supply;
            int used;
            AirSponsor(object guest,object host,object city,AirContribution supply){
                box=Current;this.supply=supply;
                payer=new Snapshot(guest,supply.Population==0?null:Entity(capital.GetValue(guest)));
                owner=new Snapshot(host,city);
            }
            internal static AirSponsor Prepare(object guest,object host,object city,AirContribution supply){
                try{
                    if(!supply.Valid || !OnThread(Current) || !MainTurn(Current) || Online(Current) ||
                        ReferenceEquals(guest,host) || !Active(host) || city==null)return null;
                    ulong destination=AirSurvey.Key(city);
                    if(destination==supply.Source || !AirCityMatches(city,host,destination) ||
                        !Quote(guest,supply.Population,supply.InfluenceRaw,out var source) || source!=supply.Source)return null;
                    return new AirSponsor(guest,host,city,supply);
                }catch(Exception){return null;}
            }
            bool Live()=>ReferenceEquals(box,Current) && MainTurn(box) && !Online(box) &&
                (payer.City==null || ReferenceEquals(Entity(capital.GetValue(payer.Empire)),payer.City));
            internal bool Pay(){
                if(Interlocked.Exchange(ref used,1)!=0)return false;
                try{
                    if(!Live() || !payer.Unchanged() || !owner.Unchanged() ||
                        !Quote(payer.Empire,supply.Population,supply.InfluenceRaw,out var source) ||
                        source!=supply.Source)return false;
                    if(supply.InfluenceRaw>0){
                        pay.Invoke(Ground.culture.GetValue(payer.Empire),new object[]{Influence(supply.InfluenceRaw)});
                        SimulationController.RefreshAll();
                        if(!Live() || !owner.Unchanged() || !payer.Intact() || payer.PeopleNow!=payer.People ||
                            payer.InfluenceNow!=payer.Influence-supply.InfluenceRaw)return false;
                    }
                    if(supply.Population>0){
                        if(!Viable(payer.Empire,payer.City,source))return false;
                        // wasQueued=false, isInstant=true as in a native instant population buyout.
                        invest.Invoke(interior.GetValue(payer.Empire),new object[]{payer.City,supply.Population,false,true});
                        SimulationController.RefreshAll();
                    }
                    return Live() && payer.Intact() && owner.Intact() &&
                        supply.Settled(payer.People,payer.PeopleNow,payer.Influence,payer.InfluenceNow,
                            owner.People,owner.PeopleNow,owner.Influence,owner.InfluenceNow);
                }catch(Exception){return false;}
            }
        }
    }
}
