using System;
using System.Collections.Generic;
using System.Reflection;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;
using Math=System.Math;

namespace Concert {
    sealed partial class Native : ILectureCivile139 {
        static class AirSurvey {
            internal static readonly FieldInfo cities=Field(Empire,"Settlements"),status=Field(Ground.city,"SettlementStatus"),
                key=Field(Ground.city,"GUID"),position=Field(Ground.city,"WorldPosition"),region=Field(Ground.city,"Region"),
                indices=Field(SimType("Region"),"TerritoryIndices"),territories=Field(Ground.world,"Territories"),
                tiles=Field(SimType("Territory"),"TileIndexes");
            internal static readonly PropertyInfo count=Prop(cities.FieldType,"Count"),item=Prop(cities.FieldType,"Item");
            internal static ulong Key(object city)=>(SimulationEntityGUID)key.GetValue(city);
            internal static int Center(object city){
                var at=(WorldPosition)position.GetValue(city);
                return at.IsWorldPositionValid()?at.ToTileIndex():-1;
            }
        }
        static bool AirCityMatches(object city,object host,ulong guid){
            return city!=null && host!=null && guid!=0 && AirSurvey.Key(city)==guid &&
                (SettlementStatuses)AirSurvey.status.GetValue(city)==SettlementStatuses.City &&
                ReferenceEquals(Entity(Ground.land.GetValue(city)),host);
        }
        bool AirPartners(int guest,int host){
            if(guest==host || guest<0 || host<0 || guest>=Count || host>=Count)return false;
            bool Peace(int i,int j){
                var empire=At(i);
                if(!(bool)alive.GetValue(empire))return false;
                var pair=((Array)relations.GetValue(empire)).GetValue(j);
                int state=Convert.ToInt32(stance.GetValue(pair));
                return state>=2 && state<7;
            }
            return Peace(guest,host) && Peace(host,guest);
        }
        static int[] AirOrigins(object empire){
            var ports=Aviation.airports.GetValue(empire);
            var result=new List<int>();
            int n=(int)Aviation.count.GetValue(ports,null);
            for(int k=0;k<n;k++){
                var d=Aviation.item.GetValue(ports,new object[]{k});
                if(d!=null && ReferenceEquals(Aviation.owner.GetValue(d,null),empire) && Aviation.Usable(d))
                    result.Add(Aviation.Tile(d));
            }
            return result.ToArray();
        }
        AirPlot AirEstimate(int guest,int host,ulong key,int center,int tile,TileInfo info,int[] origins,AirportScan scan,out bool panne){
            var plot=new AirPlot{Guest=guest,Host=host,City=key,Center=center,Tile=tile,Visible=true};
            QuoteAirport(plot,scan,out panne);
            if(!plot.Valid || !plot.Skilled || plot.Cost<=0)return null;
            int distance=0;
            foreach(int from in origins){
                int d=WorldPosition.GetTileIndexDistance(from,tile);
                if(distance==0 || d<distance)distance=d;
            }
            // Estimate only from visible terrain. A riverside tile close to the city
            // competes with urban growth. Do not query hidden yields or resources.
            int land=(info.HasRiver()?30:0)+(info.HasPOI()?45:0)+
                Math.Max(0,30-5*WorldPosition.GetTileIndexDistance(center,tile));
            plot.Distance=distance;plot.LandValue=Math.Min(100,land);
            return plot;
        }

        // A Native instance lives for one simulation frame. Do not reuse a quote
        // from another seat, sandbox, turn or decision.
        readonly Dictionary<int,List<AirPlot>> airChoices=new Dictionary<int,List<AirPlot>>();
        AirportScan localAirScan;
        int visibleCities,examinedTiles;
        internal string AirSurveyReport(Panel p){
            var scan=localAirScan;
            if(scan==null || scan.Guest!=p.Who || !airChoices.TryGetValue(p.Who,out var offered))return null;
            return "CONCERT DEVIS • tour "+p.Turn+" • villes visibles "+visibleCities+
                " • cases examinées "+examinedTiles+" • terrain "+scan.GroundRejected+
                " • placement "+scan.PlaceRejected+" • hôte "+scan.HostRejected+
                " • file "+scan.QueueRejected+" • prix "+scan.CostRejected+
                " • erreurs "+scan.Errors+" • devis "+offered.Count+" • proposés "+p.AirPlots.Length+
                " • calculs de prix "+scan.Prices+" • rachat interdit "+scan.NoBuyout+" • monnaie refusée "+scan.NoCurrency+
                " • ville "+scan.CityRefusals+" ("+scan.FirstFlags+") • population "+scan.WithPopulation+
                " • influence "+scan.WithInfluence+" • argent immédiat "+scan.WithMoney+
                " • prérequis "+scan.LocalRefusals+" ("+scan.LocalFlags+") • apports indisponibles "+scan.SponsorRefusals+
                " • montant invalide "+scan.BadAmount;
        }
        IEnumerable<AirPlot> IAirWorks.Explore(int guest){
            if(!portsInstalled || Sidelined() || guest<0 || guest>=Count)return Array.Empty<AirPlot>();
            if(airChoices.TryGetValue(guest,out var found))return found;
            var choices=airChoices[guest]=new List<AirPlot>();
            try{
                if(!((IAirWorks)this).Skilled(guest))return choices;
                var scan=new AirportScan(guest);
                bool localSeat=guest==Local(sandbox);
                if(localSeat){localAirScan=scan;visibleCities=examinedTiles=0;}
                var visitor=At(guest);
                var origins=AirOrigins(visitor);
                var tiles=((ArrayWithFrame<TileInfo>)Ground.tiles.GetValue(visitor)).Data;
                var territories=(Array)AirSurvey.territories.GetValue(Grid);
                var seen=(Func<int,int,bool>)Delegate.CreateDelegate(typeof(Func<int,int,bool>),
                    Ground.visible.GetValue(null),Aviation.visible);
                // Visit only attached territories of visible cities in countries
                // at peace. Hidden tiles never enter the expensive quotation pass.
                for(int h=0;h<Count;h++){
                    if(!AirPartners(guest,h))continue;
                    var host=At(h);
                    var cities=AirSurvey.cities.GetValue(host);
                    int n=(int)AirSurvey.count.GetValue(cities,null);
                    for(int i=0;i<n;i++){
                        var city=AirSurvey.item.GetValue(cities,new object[]{i});
                        if(city==null)continue;
                        ulong key=AirSurvey.Key(city);
                        if(!AirCityMatches(city,host,key))continue;
                        int center=AirSurvey.Center(city);
                        if(center<0 || center>=tiles.Length || !seen(center,guest) || !ReferenceEquals(CityAt(center),city))continue;
                        var region=Entity(AirSurvey.region.GetValue(city));
                        if(region==null)continue;
                        int placements=scan.Placements133,erreurs=scan.Errors;
                        if(localSeat)visibleCities++;
                        foreach(int id in (IEnumerable<int>)AirSurvey.indices.GetValue(region)){
                            var territory=territories.GetValue(id);
                            foreach(int tile in (int[])AirSurvey.tiles.GetValue(territory)){
                                if(tile<0 || tile>=tiles.Length || tile==center || !seen(tile,guest) ||
                                   tiles[tile].TerritoryIndex!=id)continue;
                                // The same occupation and queue checks run in the
                                // quote, on signature and immediately before purchase.
                                if(localSeat)examinedTiles++;
                                var plot=AirEstimate(guest,h,key,center,tile,tiles[tile],origins,scan,out _);
                                if(plot!=null)choices.Add(plot);
                            }
                        }
                        if(localSeat)villes133.Add(new Ville133(h,key,center,
                            scan.Errors!=erreurs?EtatSite133.Lecture:
                            scan.Placements133==placements?EtatSite133.Terrain:EtatSite133.Devis));
                    }
                }
            }catch(Exception e){
                choices.Clear();
                if(localAirScan?.Guest==guest){localAirScan.Errors++;villes133.Clear();}
                ReadError="Carte aérienne ("+e.GetBaseException().GetType().Name+")";
            }
            return choices;
        }
        // A missing quote can mean fog, a busy queue or a lost prerequisite.
        // Only a visible, identified change of owner releases the pending site.
        bool IAirWorks.Transferred(AirProject project){
            try{
                if(!portsInstalled || Sidelined())return false;
                int guest=project.Guest,tile=project.Tile;
                var tiles=((ArrayWithFrame<TileInfo>)Ground.tiles.GetValue(At(guest))).Data;
                if(tiles==null || tile<0 || tile>=tiles.Length || !Aviation.Visible(tile,guest))return false;
                var city=CityAt(tile);
                if(city==null)return false;
                var host=Entity(Ground.land.GetValue(city));
                if(host==null || !Major.IsInstanceOfType(host) || !(bool)alive.GetValue(host))return false;
                int owner=(int)index.GetValue(host);
                return owner>=0 && owner<Count && owner!=project.Host && ReferenceEquals(host,At(owner));
            }catch(Exception e){ReadError="Propriétaire du site aérien ("+e.GetBaseException().GetType().Name+")";return false;}
        }
        AirPlot IAirWorks.Read(int guest,int host,ulong city,int tile)=>
            Lire139(guest,host,city,tile,out _,out _);
        public AirPlot Lire139(int guest,int host,ulong city,int tile,out bool? libre,out bool panne){
            libre=null;panne=false;
            try{
                if(!portsInstalled || Sidelined() || tile<0 || city==0 || !AirPartners(guest,host))return null;
                var visitor=At(guest);
                var tiles=((ArrayWithFrame<TileInfo>)Ground.tiles.GetValue(visitor)).Data;
                var sight=Ground.visible.GetValue(null);
                bool Seen(int at)=>at>=0 && at<tiles.Length && (bool)Aviation.visible.Invoke(sight,new object[]{at,guest});
                if(tile>=tiles.Length)return null;
                if(!Seen(tile)){panne=true;return null;}
                var owner=CityAt(tile);
                if(!AirCityMatches(owner,At(host),city))return null;
                int center=AirSurvey.Center(owner);
                if(center==tile || center<0 || center>=tiles.Length)return null;
                if(!Seen(center)){panne=true;return null;}
                if(!ReferenceEquals(CityAt(center),owner))return null;
                var plot=AirEstimate(guest,host,city,center,tile,tiles[tile],AirOrigins(visitor),null,out panne);
                // Ce relevé est réservé aux cases et centres visibles. Un sol libre
                // ne suffit pas à valider un prix dont la lecture a échoué.
                libre=plot==null?!Occupation36(owner,At(host),tile):plot.TerreLibre36;
                if(!libre.HasValue)panne=true;
                return plot;
            }catch(Exception e){panne=true;ReadError="Case aérienne ("+e.GetBaseException().GetType().Name+")";return null;}
        }
    }
}
