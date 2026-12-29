using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using Amplitude;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury;
using Math=System.Math;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Data.Simulation.Prerequisites;

namespace Concert {
    sealed partial class Native : IFields,ICampSurvey117 {
        IEnumerable<Camp117> ICampSurvey117.Settlements117(){
            // FoundationTurn is set when construction starts, not on completion.
            for(int i=0;i<Count;i++){
                var host=At(i);
                if(host==null || !(bool)alive.GetValue(host))continue;
                var cities=AirSurvey.cities.GetValue(host);
                int n=(int)AirSurvey.count.GetValue(cities,null);
                for(int j=0;j<n;j++){
                    var city=AirSurvey.item.GetValue(cities,new object[]{j});
                    if(city==null)continue;
                    var status=(SettlementStatuses)AirSurvey.status.GetValue(city);
                    if(status!=SettlementStatuses.None)
                        yield return new Camp117(AirSurvey.Key(city),status==SettlementStatuses.BeingSettled);
                }
            }
        }
        internal static MethodInfo Method(Type t,string name,params Type[] args){
            return Find(t,name,c=>c.GetMethod(name,Declared,null,args,null));
        }
        internal static MethodInfo MethodN(Type t,string name,int n){
            return t.GetMethods(BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)
                .Single(x=>x.Name==name && x.GetParameters().Length==n);
        }
        internal static object Entity(object reference){
            return reference==null?null:Prop(reference.GetType(),"Entity").GetValue(reference,null);
        }
        static class Ground {
            internal static readonly Type world=SimType("World"),city=SimType("Settlement"),dist=SimType("District"),
                resources=SimType("DepartmentOfResources"),works=SimType("DepartmentOfIndustry"),queue=SimType("ConstructionQueue");
            internal static readonly FieldInfo map=Field(Sandbox,"World"),pool=Field(world,"ResourceDepositInfo"),
                construction=Field(world,"ConstructionInfoMap"),jobs=Field(world,"ConstructionInfo"),templates=Field(world,"ExtractorDefinitionPerResourceType"),
                definitions=Field(resources,"ResourceDefinitionByResourceType"),visible=Field(Sandbox,"VisibilityController"),
                land=Field(city,"Empire"),bits=Field(Major,"Bits"),tiles=Field(Major,"TileInfo"),
                culture=Field(Major,"DepartmentOfCulture"),resource=Field(Empire,"DepartmentOfResources"),
                industry=Field(Empire,"DepartmentOfIndustry"),projects=Field(city,"ConstructionQueue"),
                items=Field(queue,"Constructions"),length=Field(items.FieldType,"Length"),array=Field(items.FieldType,"Data"),
                target=Field(array.FieldType.GetElementType(),"WorldPosition"),product=Field(dist,"ResourceAccessProduced"),
                affiliation=Field(resources,"Empire"),abilities=Field(Major,"ExoticAbilityFlags"),label=Field(dist,"DistrictDefinition");
            internal static readonly MethodInfo getCity=Method(world,"TryGetSettlementAt",typeof(int),city.MakeByRefType()),
                getDistrict=Method(city,"GetDistrictAt",typeof(int)),unlocked=Method(resources,"IsResourceExtractionUnlocked",typeof(ResourceType)),
                getCategory=Method(resources,"GetResourceCategory",typeof(ResourceType)),
                seen=Method(visible.FieldType,"IsWorldPositionExplored",typeof(int),typeof(int)),
                invest=MethodN(culture.FieldType,"ComputeResourceDepositInvestmentInfos",5),
                cost=MethodN(works,"GetProductionCost",4),add=MethodN(works,"AddConstruction",8),
                pay=MethodN(works,"BuyoutConstruction",4),notify=Method(works,"NotifyEndedConstruction",queue),
                clean=Method(works,"CleanConstructionQueue",queue),apply=Method(works,"ApplyCityFlagsAfterConstruction",queue),
                refresh=Method(resources,"UpdateResourceExploitationCount",typeof(ResourceType),typeof(bool)),
                read=Method(Empire,"GetResourceAccessCount",typeof(ResourceType)),
                access=Method(resources,"GetResourceAccess",typeof(ResourceType)),
                proof=Method(SimType("ConstructibleHelper"),"CheckPrerequisite",typeof(ResourceAccessPrerequisite[]),Empire);
        }
        internal static int Category(int r){
            if(r<0 || r>=64)return 0;
            return (int)(ResourceCategory)Ground.getCategory.Invoke(null,new object[]{(ResourceType)r});
        }
        object Grid {get{return Ground.map.GetValue(null);}}
        PoolAllocator<ResourceDepositInfo> Deposits {get{return (PoolAllocator<ResourceDepositInfo>)Ground.pool.GetValue(Grid);}}
        object CityAt(int tile){
            object[] arg={tile,null};
            return (bool)Ground.getCity.Invoke(Grid,arg)?arg[1]:null;
        }
        static object Template(object grid,ResourceType r){
            var choices=(Array)Ground.templates.GetValue(grid);
            return choices==null || choices.Length<=(int)r?null:choices.GetValue((int)r);
        }
        static bool VisibleTo(object empire,int tile){
            var info=((ArrayWithFrame<TileInfo>)Ground.tiles.GetValue(empire)).Data;
            return info!=null && tile>=0 && tile<info.Length && info[tile].PointOfInterest!=byte.MaxValue &&
                (bool)Ground.seen.Invoke(Ground.visible.GetValue(null),new object[]{tile,Ground.bits.GetValue(empire)});
        }
        readonly Dictionary<int,List<Site>> offered=new Dictionary<int,List<Site>>();
        readonly Dictionary<int,bool> unlockedResources=new Dictionary<int,bool>();
        bool Skilled(int empire,ResourceType r){
            int key=empire*64+(int)r;bool ok;
            if(!unlockedResources.TryGetValue(key,out ok)){
                ok=(bool)Ground.unlocked.Invoke(Ground.resource.GetValue(At(empire)),new object[]{r});
                unlockedResources.Add(key,ok);
            }
            return ok;
        }
        internal static string ResourceName(int r){
            var defs=(ResourceDefinition[])Ground.definitions.GetValue(null);
            if(r<0 || r>=defs.Length || ReferenceEquals(defs[r],null))return "Ressource "+(r+1);
            return defs[r].Name.ToString();
        }
        public IEnumerable<Site> Explore(int who){
            List<Site> sites;
            if(offered.TryGetValue(who,out sites))return sites;
            sites=offered[who]=new List<Site>();
            var deposits=Deposits;
            for(int i=0;i<deposits.Capacity;i++){
                var d=deposits[i];
                if(d.PoolAllocationIndex!=i || d.State!=ResourceDepositStates.None || d.NumberOfProvidedAccess<=0 ||
                    (int)d.Resource<0 || (int)d.Resource>=64 || !Skilled(who,d.Resource))continue;
                Site f=Survey(who,d,false);
                // Council verifies the expired concession before exposing an existing site.
                if(f!=null && (f.Eligible() || f.Reusable()))sites.Add(f);
            }
            return sites;
        }
        public Site Read(Lease a){
            var dep=Deposits;
            if(a.Pool<0 || a.Pool>=dep.Capacity)return null;
            var current=dep[a.Pool];
            if(current.PoolAllocationIndex!=a.Pool || current.TileIndex!=a.Tile || (int)current.Resource!=a.Resource)return null;
            return Survey(a.Operator,current,a.Built || a.Origin!=0,a.Host,a.Built);
        }
        Site Survey(int who,ResourceDepositInfo d,bool managing,int expectedHost=-1,bool enService36=false){
            int tile=d.TileIndex;
            object actor=At(who);
            bool seen=VisibleTo(actor,tile);
            if(!managing && !seen)return null;
            object city=CityAt(tile); if(city==null)return null;
            object host=Entity(Ground.land.GetValue(city));
            if(host==null || !Major.IsInstanceOfType(host))return null;
            int ownerIndex=(int)index.GetValue(host);
            if(ownerIndex<0 || ownerIndex>=Count || !(bool)alive.GetValue(host))return null;
            // Exploration alone is not proof of transfer. A visible new owner
            // suffices even if the deposit is no longer eligible for investment.
            if(expectedHost>=0 && expectedHost!=ownerIndex){
                if(!seen || !Aviation.Visible(tile,who))return null;
                return new Site{Pool=d.PoolAllocationIndex,Tile=tile,Resource=(int)d.Resource,
                    Host=ownerIndex,Operator=who,Seen=true};
            }
            if(ownerIndex==who)return null;
            // Une reprise en attente doit être vérifiée même quand la mine existe déjà.
            if(!enService36){
                bool? occupation=Occupation36(city,host,tile);
                if(occupation!=false)return new Site{Pool=d.PoolAllocationIndex,Tile=tile,Resource=(int)d.Resource,
                    Host=ownerIndex,Operator=who,Seen=seen,
                    Occupation36=Council.OccupationPartagee36(occupation,seen && Aviation.Visible(tile,who))};
            }
            object district=Ground.getDistrict.Invoke(city,new object[]{tile});
            var def=district==null?null:Ground.label.GetValue(district) as ExtensionDistrictDefinition;
            bool installed=!ReferenceEquals(def,null) && def.ExtractResource;
            // An installed extractor can supply a new agreement, never a construction job.
            int production=installed && d.State==ResourceDepositStates.None?
                Math.Max(0,((Property)Ground.product.GetValue(district)).Value.Raw/1000):0;
            var status=(SettlementStatuses)AirSurvey.status.GetValue(city);
            var f=new Site{Pool=d.PoolAllocationIndex,Tile=tile,Resource=(int)d.Resource,Product=ResourceName((int)d.Resource),
                Settlement117=AirSurvey.Key(city),Settling117=status==SettlementStatuses.BeingSettled || status==SettlementStatuses.None,
                Host=ownerIndex,Operator=who,Seen=seen,Skilled=Skilled(who,d.Resource),HostTech=Skilled(ownerIndex,d.Resource),
                Merchant=(Convert.ToUInt64(Ground.abilities.GetValue(actor))&2048UL)!=0,
                Built=installed,Produced=production,Quantity=d.NumberOfProvidedAccess};
            f.Transfer=CanIncludeOil(f);
            if(managing || installed)return f;
            if(f.Settling117)return null;
            if(!f.Skilled || d.State!=ResourceDepositStates.None || d.NumberOfProvidedAccess<=0)return null;
            var tileQueue=(int[])Ground.construction.GetValue(Grid);
            if(tileQueue==null || tile<0 || tile>=tileQueue.Length)return null;
            int queued=tileQueue[tile];
            if(queued>=0){
                var jobs=(PoolAllocator<ConstructionInfo>)Ground.jobs.GetValue(Grid);
                if(queued>=jobs.Capacity || jobs[queued].IsInQueue)return null;
            }
            var extractor=Template(Grid,d.Resource);
            if(extractor==null || Entity(Ground.projects.GetValue(city))==null)return null;
            // Native site validation in the operator's technological and exploration context.
            // Bilateral works are funded in money. No affinity stock, research or requisites are edited.
            object[] args={d.PoolAllocationIndex,FixedPoint.Zero,0,0,new ResourceDepositInvestmentInfo()};
            Ground.invest.Invoke(Ground.culture.GetValue(actor),args);
            var info=(ResourceDepositInvestmentInfo)args[4];
            f.Permit=info.InvestmentType==ResourceDepositInvestmentOutcomeType.BuildExtractorForOtherMajor &&
                info.TileIndex==tile && info.OtherEmpireIndex==f.Host && info.ResourceType==d.Resource &&
                (long)info.FailureFlags==0 && (long)info.AffinityFailureFlags==0;
            if(!f.Permit)return null;
            var cost=(FixedPoint)Ground.cost.Invoke(null,new object[]{host,city,extractor,tile});
            f.Cost=Math.Max(10,(int)Math.Ceiling(cost.Raw/1000m));
            return f;
        }
        public bool Build(Site s){
            if(!MainTurn(sandbox) || !ReferenceEquals(Current,sandbox) || Online(sandbox))return false;
            var dep=Deposits;
            var f=s.Pool>=0 && s.Pool<dep.Capacity?Survey(s.Operator,dep[s.Pool],false):null;
            if(f==null || !f.Eligible() || f.Host!=s.Host || f.Pool!=s.Pool || f.Cost!=s.Cost || f.Quantity!=s.Quantity || f.Resource!=s.Resource || f.Tile!=s.Tile)return false;
            var city=CityAt(s.Tile);
            var company=Ground.industry.GetValue(At(s.Host));
            var queue=Entity(Ground.projects.GetValue(city));
            var works=Ground.items.GetValue(queue);
            int i=(int)Ground.length.GetValue(works);
            var list=(Array)Ground.array.GetValue(works);
            for(int j=0;j<i;j++){
                if(((WorldPosition)Ground.target.GetValue(list.GetValue(j))).ToTileIndex()==s.Tile)return false;
            }
            var asset=Template(Grid,(ResourceType)s.Resource);
            var append=Enum.ToObject(Ground.add.GetParameters()[2].ParameterType,1);
            var money=Enum.ToObject(Ground.pay.GetParameters()[2].ParameterType,1);
            Changed=true;
            Ground.add.Invoke(company,new object[]{queue,asset,append,new WorldPosition(s.Tile),FixedPoint.Zero,0,FixedPoint.Zero,-1});
            works=Ground.items.GetValue(queue);
            list=(Array)Ground.array.GetValue(works);
            if((int)Ground.length.GetValue(works)!=i+1 || ((WorldPosition)Ground.target.GetValue(list.GetValue(i))).ToTileIndex()!=s.Tile)
                throw new InvalidOperationException("File du chantier modifiée");
            // BuyoutConstruction annotates the job. The only money movement was the confirmed works payment.
            Ground.pay.Invoke(company,new object[]{queue,i,money,(FixedPoint)s.Cost});
            Ground.notify.Invoke(company,new object[]{queue});
            Ground.clean.Invoke(company,new object[]{queue});
            Ground.apply.Invoke(company,new object[]{queue});
            SimulationController.RefreshAll();
            var installed=Survey(s.Operator,dep[s.Pool],true,enService36:true);
            if(installed==null || installed.Host!=s.Host || !installed.Built)throw new InvalidOperationException("Extracteur non confirmé après le chantier");
            offered.Clear();
            return true;
        }
        // Physical production remains attached to the district. The lease changes the allocation at
        // the two native read points, without granting a technology or altering a district descriptor.
        sealed class Allocation {
            internal int Operator,Host,Resource,Due,Reserved;
        }
        static readonly Dictionary<int,Allocation> rights=new Dictionary<int,Allocation>();
        static object fieldOwner;
        internal static void ClearFields(){fieldOwner=null;rights.Clear();}
        static bool ActiveFields(){
            var box=fieldOwner;
            return box!=null && ReferenceEquals(box,Current) && OnThread(box) && !Online(box) && rights.Count>0;
        }
        static int Held(int i,int r){
            int n=0;
            foreach(var row in rights.Values)if(row.Host==i && row.Resource==r)n+=row.Reserved;
            return n;
        }
        static int Given(int i,int r){
            int n=0;
            foreach(var row in rights.Values)if(row.Operator==i && row.Resource==r)n+=row.Due;
            return n;
        }
        internal static void RemoveAssigned(object empire,int r,ref FixedPoint total){
            if(!ActiveFields())return;
            int n=Held((int)index.GetValue(empire),r);
            if(n>0)total=total>(FixedPoint)n?total-(FixedPoint)n:FixedPoint.Zero;
        }
        internal static void AddAssigned(object agency,int r,ref FixedPoint total){
            if(!ActiveFields())return;
            int n=Given((int)index.GetValue(Ground.affiliation.GetValue(agency)),r);
            if(n>0)total+=(FixedPoint)n;
        }
        internal int Supply(int who,int resourceId){
            return ((FixedPoint)Ground.read.Invoke(At(who),new object[]{(ResourceType)resourceId})).Raw;
        }
        internal bool CanUse(int who,int resourceId){
            var requirement=new ResourceAccessPrerequisite[]{new ResourceAccessPrerequisite{Resource=(ResourceType)resourceId}};
            return (bool)Ground.proof.Invoke(null,new object[]{requirement,At(who)});
        }
        int Effective(int who,int r){
            return ((FixedPoint)Ground.access.Invoke(Ground.resource.GetValue(At(who)),new object[]{(ResourceType)r})).Raw;
        }
        void RefreshAccess(int who,int r){
            Ground.refresh.Invoke(Ground.resource.GetValue(At(who)),new object[]{(ResourceType)r,true});
            Changed=true;
        }
        public bool Allocate(Lease a,int held,int due){
            if(!MainTurn(sandbox) || !ReferenceEquals(sandbox,Current) || Online(sandbox) || due<0 || held<due)return false;
            if(!ReferenceEquals(fieldOwner,sandbox)){ClearFields();fieldOwner=sandbox;}
            Allocation old;
            rights.TryGetValue(a.AllocationKey,out old);
            if(old==null && held==0)return true;
            // A new operator may inherit the installation's reservation only after
            // the former operator's delivery has been revoked on expiry.
            if(old!=null && old.Operator!=a.Operator && old.Due!=0)return false;
            if(old!=null && old.Operator==a.Operator && old.Reserved==held && old.Due==due &&
                (due==0 || Supply(a.Operator,a.Resource)>=due*1000))return true;
            int prior=Effective(a.Operator,a.Resource);
            if(held==0)rights.Remove(a.AllocationKey);
            else rights[a.AllocationKey]=new Allocation{Host=a.Host,Operator=a.Operator,Resource=a.Resource,Due=due,Reserved=held};
            RefreshAccess(a.Host,a.Resource);
            RefreshAccess(a.Operator,a.Resource);
            SimulationController.RefreshAll();
            int expected=prior+(due-(old==null?0:old.Due))*1000;
            return expected==Supply(a.Operator,a.Resource) && expected==Effective(a.Operator,a.Resource) &&
                Supply(a.Host,a.Resource)==Effective(a.Host,a.Resource) && (due==0 || CanUse(a.Operator,a.Resource));
        }
    }

    public sealed partial class Plugin {
        void HookDeposits(){
            var empire=Native.SimType("Empire");
            Hook(empire,"GetProducedResourceAccessCount",new[]{typeof(ResourceType)},null,nameof(NetProduction));
            Hook(empire,"GetProducedResourceAccessCount",new[]{typeof(int)},null,nameof(NetProductionIndex));
            Hook(Native.SimType("DepartmentOfResources"),"GetResourceAccess",new[]{typeof(ResourceType)},null,nameof(MineAccess));
        }
        static void NetProduction(object __instance,ResourceType __0,ref FixedPoint __result){Native.RemoveAssigned(__instance,(int)__0,ref __result);}
        static void NetProductionIndex(object __instance,int __0,ref FixedPoint __result){Native.RemoveAssigned(__instance,__0,ref __result);}
        static void MineAccess(object __instance,ResourceType __0,ref FixedPoint __result){
            Native.HoldImports(__instance,__0,ref __result);
            Native.AddAssigned(__instance,(int)__0,ref __result);
        }
    }
}
