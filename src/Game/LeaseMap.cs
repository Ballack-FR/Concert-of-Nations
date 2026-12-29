using System;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Presentation;
using UnityEngine;
using Scene=Amplitude.Mercury.Presentation.Presentation;

namespace Concert {
    public sealed partial class Plugin {
        LeaseLocator leaseLocator;
        long leaseMapDeadline;

        // A known site does not confer line of sight on its territory or town.
        bool VisibleTerritory108(Panel p,int host,int tile,out TerritoryInfo region,out int poi){
            region=default;poi=-1;
            var data=Snapshots.GameSnapshot?.PresentationData;
            var sight=Scene.PresentationVisibilityController;
            if(p==null || permit==null || !permit.Shows(p) || data==null ||
               data.CurrentTurn!=p.Turn || data.GameID!=permit.Id || data.LocalEmpireInfo.EmpireIndex!=p.Who ||
               sight==null || tile<0 || host<0 || host!=p.Who && !LiveContact(p,host))return false;
            var tiles=data.LocalEmpireInfo.TileInfo.Data;
            if(tiles==null || tile>=tiles.Length || !sight.IsTileVisible(tile))return false;
            var cell=tiles[tile];
            var regions=data.TerritoryInfo.Data;
            if(regions==null || cell.TerritoryIndex<0 || cell.TerritoryIndex>=regions.Length)return false;
            region=regions[cell.TerritoryIndex];poi=cell.PointOfInterest;
            return region.TerritoryIndex==cell.TerritoryIndex && region.EmpireIndex==host;
        }
        string Place108(Panel p,int host,int tile){
            if(VisibleTerritory108(p,host,tile,out var region,out _)){
                if(region.IsOwnedByCity && AirSettlement(p,host,region.SettlementGUID,-1,tile,out var info)){
                    try{
                        var city=Dispatches.CleanName(info.EntityName.ToString());
                        if(city.Length>0)return city;
                    }catch(Exception){ /* A name can be unavailable during a presentation refresh. */ }
                }
                var name=Dispatches.CleanName(region.LocalizedName);
                if(name.Length>0)return name;
            }
            if(p!=null && p.Who==host)return L.T("Vous");
            string empire=Person(p,host);
            return empire==L.F("EmpireNo",host+1)?L.F("AirInvalid16"):empire;
        }
        bool MineVisible108(Panel p,int host,int tile,int pool,int resource){
            if(pool<0 || !VisibleTerritory108(p,host,tile,out _,out int poi) || poi==byte.MaxValue)return false;
            var world=Snapshots.WorldSnapshot?.PresentationData;
            if(world==null)return false;
            var deposits=world.ResourceDepositInfo.Data;
            if(deposits==null || pool>=deposits.Length)return false;
            var deposit=deposits[pool];
            return deposit.PoolAllocationIndex==pool && deposit.TileIndex==tile &&
                (int)deposit.Resource==resource && deposit.PointOfInterestIndex==poi;
        }

        bool LocateLease(Panel p,Lease a,int x,int y,int width)=>
            LocateMine108(p,a,null,x,y,width);
        bool LocateSite108(Panel p,Site s,int x,int y,int width)=>
            LocateMine108(p,null,s,x,y,width);
        bool LocateMine108(Panel p,Lease a,Site s,int x,int y,int width){
            int other=s!=null?s.Host:a.Party(p.Who);
            int host=s?.Host??a.Host,tile=s?.Tile??a.Tile,pool=s?.Pool??a.Pool,resource=s?.Resource??a.Resource;
            bool visible=LiveContact(p,other) && MineVisible108(p,host,tile,pool,resource);
            bool enabled=visible && SiteCameraAvailable(other) && (s!=null?s.Operator==p.Who:
                LeaseLocator.CanInspect(a,p.Turn) && !Array.Exists(p.Leases,l=>l.Tile==tile && l.Active && l.Id!=a.Id));
            var cell=new Rect(x,y,width,36);
            if(Event.current.type==EventType.Repaint && cell.Contains(Event.current.mousePosition))
                Help(cell,L.F(enabled?"AirView16":visible?"AirInvalid16":"MineHidden108")+"\n"+
                    Product(s!=null?s.Product:a.Product)+"    "+Place108(p,host,tile));
            if(!Command(x,y,width,36,L.F("VLocate"),enabled))return false;
            if(leaseLocator!=null || airPick!=null || !DecisionAllowed(p) || !MineVisible108(p,host,tile,pool,resource))return true;
            long now=clock.ElapsedMilliseconds;
            var locator=s!=null?new LeaseLocator(p,s,permit,now,viaDiplomacy):
                new LeaseLocator(p,a,permit,now,viaDiplomacy,reading,filed);
            if(s!=null?reading!=null || filed!=null || locator.CurrentSite(p)!=s:locator.Current(p)!=a)return true;
            leaseMapDeadline=now+3000;leaseLocator=locator;
            Logger.LogInfo("CONCERT CARTE • "+(s!=null?"gisement":"concession "+a.Id)+" • case "+tile+" • T"+p.Turn);
            gesture.Cancel();listKeys.Clear();confirmKey="";reviewUntil=0;GUI.FocusControl(null);
            return true;
        }

        bool LocatedMine108(Panel p,out int other,out Site site,out Lease a){
            other=-1;site=null;a=null;
            if(!open || fault!=null || inputs==null || !Application.isFocused || tab!=10 || mineMode!=leaseLocator.Mode ||
                !leaseLocator.Seat.SameSeat(permit))return false;
            var fresh=ReadPermit();
            if(!leaseLocator.Seat.SameSeat(fresh) || !fresh.Shows(p))return false;
            if(mineMode==0){
                site=leaseLocator.CurrentSite(p);
                if(site==null)return false;
                other=site.Host;
                return MineVisible108(p,other,site.Tile,site.Pool,site.Resource);
            }
            a=leaseLocator.Current(p);
            if(a==null)return false;
            other=a.Party(p.Who);
            return LiveContact(p,other) && MineVisible108(p,a.Host,a.Tile,a.Pool,a.Resource);
        }
        void CloseLeaseMap(bool restore=false){
            mapPan.Reset();leaseLocator=null;gesture.Cancel();confirmKey="";position=Rect.zero;
            if(!restore){ResetVisit();open=false;}
        }
        void EndLeaseMap(Panel p){
            var result=leaseLocator.Return(p,()=>panel,RequestVisit,out int index);
            if(result==LeaseReturn.Deferred)return;
            if(result!=LeaseReturn.Restored){CloseLeaseMap();return;}
            page=index;mineChoice=new DepositChoice(p,mineMode,index);
            Logger.LogInfo("CONCERT CARTE • retour "+(mineMode==0?"au gisement "+p.Sites[index].Tile:
                "à la concession "+p.Leases[index].Id)+" • T"+p.Turn);
            CloseLeaseMap(true);
        }
        bool UpdateLeaseLocator(Panel p){
            var view=leaseLocator;
            if(view==null)return false;
            try{
                if(!view.Closing)HideFrame();
                var camera=Scene.PresentationCameraController;
                var cursor=Scene.PresentationCursorController;
                if(!LocatedMine108(p,out int other,out _,out _) || camera==null || cursor==null){CloseLeaseMap();return true;}
                if(ShortcutPressed() || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonUp(1))view.CancelRequested=true;
                if(!view.Closing){
                    if(view.Embassy?PairNow(p)!=other:!atMap){CloseLeaseMap();return true;}
                    if(view.CancelRequested){CloseLeaseMap(true);return true;}
                    view.Closing=true;
                    if(view.Embassy || !(cursor.CurrentCursor is DefaultCursor))cursor.ChangeToDefaultCursor(true);
                    // Suspend only the audience. Keep the letter, reply and counter-offer draft.
                    visit.Clear();sendVisit=false;bilateral=fromPartner=-1;
                    return true;
                }
                if(!atMap || !Presentable(p) || !(cursor.CurrentCursor is DefaultCursor)){
                    if(view.Centered || clock.ElapsedMilliseconds>leaseMapDeadline)CloseLeaseMap();
                    return true;
                }
                if(view.CancelRequested){EndLeaseMap(p);return true;}
                if(!view.Centered){
                    camera.CenterCameraAt(view.Tile);
                    view.Center(clock.ElapsedMilliseconds);
                }
            }catch(Exception e){LeaseMarkerError(e);}
            return true;
        }
        void LeaseMarkerError(Exception e){
            CloseLeaseMap();
            Logger.LogWarning("Localisation du gisement • "+e.GetBaseException().GetType().Name);
        }
        bool DrawLeaseLocator(Panel p){
            var view=leaseLocator;
            if(view==null)return false;
            if(!view.Centered || view.CancelRequested || !atMap || !Presentable(p))return true;
            int depth=GUI.depth;
            try{
                if(!LocatedMine108(p,out int other,out var site,out var a)){CloseLeaseMap();return true;}
                GUI.depth=-200;
                Skin();Ramps();
                float width=Mathf.Min(Screen.width-32,864);
                var box=new Rect((Screen.width-width)/2,Screen.height-161,width,114);
                MapPointer96(ToRect(FreeHelp96.MapCard(ToBox(box))),Event.current);
                if(!SiteControls(box,Event.current,()=>EndLeaseMap(p),()=>view.Centered=false))return true;
                string resource=Product(site!=null?site.Product:a.Product);
                string location=Place108(p,site?.Host??a.Host,view.Tile);
                if(view.Marked(clock.ElapsedMilliseconds))ShowSiteMarker(view.Tile,box,resource);
                string terms=site!=null?resource+" × "+Units(site.Quantity)+(site.Built?"    "+L.F("OilMore"):""):
                    a.Status==Phase.Expired?L.F("OilExpired"):
                    L.F("OilRate",Units(a.Fee))+"    "+L.F("H023",a.Share);
                SiteDetails(box,resource+"    "+location,Person(p,other),terms);
            }catch(Exception e){LeaseMarkerError(e);}
            finally{GUI.depth=depth;}
            return true;
        }
    }
}
