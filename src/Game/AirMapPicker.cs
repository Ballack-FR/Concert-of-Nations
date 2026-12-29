using System;
using System.Reflection;
using Amplitude.Framework;
using Amplitude.Framework.Input;
using Amplitude.Mercury;
using Amplitude.Mercury.Data.Simulation;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Presentation;
using UnityEngine;
using Scene=Amplitude.Mercury.Presentation.Presentation;

namespace Concert {
    public sealed partial class Plugin {
        // Keep all localized names on the presentation thread. The simulation
        // sends immutable identifiers, never a UI string from another seat.
        bool AirSettlement(Panel p,int host,ulong city,int center,int tile,out SettlementInfo info){
            info=default;
            var data=Snapshots.GameSnapshot?.PresentationData;
            var sight=Scene.PresentationVisibilityController;
            if(p==null || permit==null || !permit.Shows(p) || data==null || data.CurrentTurn!=p.Turn ||
               data.GameID!=permit.Id || data.LocalEmpireInfo.EmpireIndex!=p.Who ||
               city==0 || sight==null || data.SettlementInfo.Data==null)return false;
            var tiles=data.LocalEmpireInfo.TileInfo.Data;
            var regions=data.TerritoryInfo.Data;
            if(tiles==null || regions==null)return false;
            int Index(int at){
                if(at<0 || at>=tiles.Length || !sight.IsTileVisible(at))return -1;
                int id=tiles[at].TerritoryIndex;
                if(id<0 || id>=regions.Length || regions[id].SettlementGUID!=city ||
                    !regions[id].IsOwnedByCity)return -1;
                return regions[id].SettlementIndex;
            }
            int index;
            if(center>=0)index=Index(center);
            else if(!data.TryGetIndexForSettlement(city,out index))return false;
            if(index<0 || index>=data.SettlementInfo.Length || tile>=0 && Index(tile)!=index)return false;
            info=data.SettlementInfo.Data[index];
            return info.PoolAllocationIndex==index && info.SimulationEntityGUID==city && info.EmpireIndex==host &&
                !info.IsCaptured && info.SettlementStatus==SettlementStatuses.City && (center>=0?info.TileIndex==center:Index(info.TileIndex)==index);
        }
        bool AirShown(Panel p,AirPlot plot){
            return p!=null && plot!=null && plot.Guest==p.Who && plot.Tile>=0 && plot.Center>=0 &&
                plot.Valid && plot.Visible && plot.Skilled && plot.Cost>0 && plot.Supply.Valid &&
                AirSettlement(p,plot.Host,plot.City,plot.Center,plot.Tile,out _);
        }
        string AirCity(Panel p,int host,ulong city,int center=-1){
            if(p==null || host!=p.Who && !LiveContact(p,host) ||
               !AirSettlement(p,host,city,center,-1,out var info))return "";
            try{return Dispatches.CleanName(info.EntityName.ToString());}
            catch(Exception){return "";}
        }

        AirPick airPick;
        bool InspectableAirTile(Panel p,int host,ulong city,int center,int tile){
            return p!=null && (host==p.Who || LiveContact(p,host)) && center>=0 && tile>=0 &&
                AirSettlement(p,host,city,center,tile,out _);
        }
        bool AirOfferVisible(Panel p,AirProject project){
            return project!=null && project.Pending(p.Turn) && (p.Who==project.Host || p.Who==project.Guest) &&
                LiveContact(p,project.Partner(p.Who)) &&
                InspectableAirTile(p,project.Host,project.City,project.Center,project.Tile);
        }
        void ViewAirOffer(Panel p,AirProject project){
            if(airPick!=null || projectId!=project.Id || !DecisionAllowed(p) ||
               !AirOfferVisible(p,project) || (viaDiplomacy?visit.Target!=project.Partner(p.Who):!atMap))return;
            var view=new AirPick(p,project,permit,tab,page,selected,viaDiplomacy,clock.ElapsedMilliseconds,reading);
            if(!view.Current(p,airDraft))return;
            airPick=view;
            gesture.Cancel();listKeys.Clear();confirmKey="";reviewUntil=0;GUI.FocusControl(null);
        }
        void CancelAirPick(){
            if(airPick==null)return;
            mapPan.Reset();airPick=null;gesture.Cancel();confirmKey="";position=Rect.zero;
        }
        void BeginAirPick(Panel p,AirPlot site){
            if(airPick!=null || !AirPick.SameQuote(site,airDraft?.Selected) || !DecisionAllowed(p) ||
               !AirShown(p,site) || !LiveContact(p,site.Host) ||
               viaDiplomacy && visit.Target!=site.Host || !viaDiplomacy && !atMap)return;
            airPick=new AirPick(p,airDraft,permit,tab,page,selected,viaDiplomacy,clock.ElapsedMilliseconds);
            gesture.Cancel();listKeys.Clear();confirmKey="";reviewUntil=0;GUI.FocusControl(null);
        }
        AirPlot AirCandidate(Panel p,int tile){
            var site=airPick.Site;
            foreach(var plot in p.AirPlots)if(plot.Tile==tile && plot.Host==site.Host && plot.City==site.City &&
                plot.Center==site.Center && AirShown(p,plot))return plot;
            return null;
        }
        bool AirContext(Panel p){
            var a=airPick;
            if(a==null || !open || fault!=null || inputs==null || !UnityEngine.Application.isFocused ||
               !a.Current(p,airDraft) || !a.Seat.SameSeat(permit) ||
               a.Section!=tab || a.Page!=page || a.Selected!=selected || !LiveContact(p,a.Partner))return false;
            var fresh=ReadPermit();
            if(!a.Seat.SameSeat(fresh) || !fresh.Shows(p))return false;
            if(a.Contrat!=null){
                if(reading!=null){
                    var lettre=reading.Resolve(p,false);
                    if(lettre==null || !lettre.IsAirport || lettre.IsProject || lettre.IsEscale122 ||
                        lettre.IsProjet29 || lettre.Id!=portId || lettre.Other!=a.Partner)return false;
                }
                return mineMode==2 && Visible39(p,a.Contrat);
            }
            if(a.Inspecting)return projectId==a.ProjectId && mineMode==2 &&
                InspectableAirTile(p,a.Site.Host,a.Site.City,a.Site.Center,a.Site.Tile);
            return AirPick.SameQuote(a.Site,AirCandidate(p,a.Site.Tile));
        }
        void EndAirPick(Panel p,AirPlot choice=null,bool retourSansRepere=false){
            var a=airPick;
            if(!a.Inspecting){
                bool current=atMap && p==panel && Presentable(p) && AirContext(p);
                CancelAirPick();
                if(!current || !a.Finish(p,airDraft,choice,RequestVisit,PickedAirPlot))open=false;
                return;
            }
            var result=choice==null && atMap && Presentable(p) && (retourSansRepere || AirContext(p))?
                a.ReturnToOffer(p,()=>panel,RequestVisit):AirReturn.Closed;
            if(result==AirReturn.Deferred)return;
            CancelAirPick();
            if(result==AirReturn.Closed){open=false;return;}
            if(a.Letter!=null){
                var item=a.Letter.Resolve(p,false);
                if(item==null || !item.IsProject || item.Id!=a.ProjectId || item.Other!=a.Partner){
                    open=false;return;
                }
                reading=a.Letter;page=item.Index;
            }
        }
        bool UpdateAirPick(Panel p){
            var a=airPick;
            if(a==null)return false;
            try{
                // HideFrame cancels gestures. It must not run between a map
                // press and release while the default cursor is active.
                if(!a.Closing)HideFrame();
                if(!AirContext(p)){
                    // Le brouillard peut revenir pendant l’inspection. Sortir sans marqueur,
                    // en conservant la fiche si le même siège et le même dossier existent.
                    bool garder=a.Inspecting && a.Centered && atMap && open && fault==null && inputs!=null &&
                        UnityEngine.Application.isFocused && p==panel && Presentable(p) && a.Seat.SameSeat(permit) &&
                        a.Seat.SameSeat(ReadPermit()) && a.Section==tab && mineMode==2 && a.Page==page &&
                        a.Selected==selected && LiveContact(p,a.Partner) && a.Current(p,airDraft);
                    if(garder)EndAirPick(p,retourSansRepere:true);
                    else{if(a.Inspecting)open=false;CancelAirPick();}
                    return true;
                }
                var cursor=Scene.PresentationCursorController;
                var camera=Scene.PresentationCameraController;
                if(cursor==null || camera==null){if(a.Inspecting)open=false;CancelAirPick();return true;}
                if(ShortcutPressed() || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonUp(1))
                    a.CancelRequested=true;
                if(!a.Closing){
                    if(a.CancelRequested || (a.Embassy?PairNow(p)!=a.Partner:!atMap)){CancelAirPick();return true;}
                    a.Closing=true;
                    if(a.Embassy || !(cursor.CurrentCursor is DefaultCursor))cursor.ChangeToDefaultCursor(true);
                    // Comme pour les gisements, suspendre uniquement l’audience.
                    // La dépêche, le devis et l’origine précise survivent à la carte.
                    visit.Clear();sendVisit=false;bilateral=fromPartner=-1;
                    return true;
                }
                if(!atMap || !Presentable(p) || !(cursor.CurrentCursor is DefaultCursor)){
                    if(a.Centered || clock.ElapsedMilliseconds-a.Started>3000){CancelAirPick();open=false;}
                    return true;
                }
                if(a.CancelRequested){EndAirPick(p);return true;}
                if(!a.Centered){
                    camera.CenterCameraAt(a.Site.Tile);
                    a.Centered=true;
                }
            }catch(Exception e){AirPickProblem(e);}
            return true;
        }
        void AirPickProblem(Exception e){
            if(airPick?.Inspecting==true)open=false;
            CancelAirPick();
            Logger.LogWarning("Sélection sur carte • "+e.GetBaseException().GetType().Name);
        }

        // As in PresentationCursorController.UpdateCursor, use the terrain service.
        // CurrentHighlightedPosition alone retains its old value on a missed ray.
        static class AirPointer {
            const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
            static readonly FieldInfo service=typeof(PresentationCursorController).GetField("terrainPickingService",Flags),
                covered=typeof(PresentationCursorController).GetField("mouseCovered",Flags);
            static readonly MethodInfo pick=service.FieldType.GetMethod("ScreenPositionToHexagonOffsetCoords",
                new[]{typeof(Vector2),typeof(Amplitude.Hexagon.OffsetCoords).MakeByRefType()});
            internal static bool Free(){
                var cursor=Scene.PresentationCursorController;
                return cursor!=null && cursor.CurrentCursor is DefaultCursor && !(bool)covered.GetValue(cursor);
            }
            internal static int Tile(){
                var cursor=Scene.PresentationCursorController;
                var input=Services.GetService<IInputService>();
                if(cursor==null || input==null || !(cursor.CurrentCursor is DefaultCursor) || (bool)covered.GetValue(cursor))return -1;
                var terrain=service.GetValue(cursor);
                object[] args={input.MousePosition,null};
                if(terrain==null || !(bool)pick.Invoke(terrain,args))return -1;
                var at=new WorldPosition((Amplitude.Hexagon.OffsetCoords)args[1]);
                return at.IsWorldPositionValid() && at==cursor.CurrentHighlightedPosition?at.ToTileIndex():-1;
            }
        }
        bool DrawAirPick(Panel p){
            var a=airPick;
            if(a==null)return false;
            if(!open || !a.Centered || !atMap || !Presentable(p) || !a.Current(p,airDraft))return true;
            int depth=GUI.depth;
            try{
                if(a.Inspecting?!AirContext(p):!AirShown(p,a.Site))return true;
                GUI.depth=-200;
                var ev=Event.current;
                float width=Mathf.Min(Screen.width-32,864);
                var box=new Rect((Screen.width-width)/2,Screen.height-161,width,114);
                var back=new Rect(box.xMax-width*.27f,box.y+21,width*.25f,44);
                var card=ToRect(FreeHelp96.MapCard(ToBox(box)));
                bool click=MapPointer96(card,ev);
                if(a.Inspecting){
                    DrawAirOffer(p,a,box,ev);
                    return true;
                }
                if(GUI.Button(back,GUIContent.none,GUIStyle.none)){EndAirPick(p);return true;}
                if(ev.type!=EventType.Repaint && ev.type!=EventType.MouseDown && ev.type!=EventType.MouseUp)return true;
                int hoverTile=card.Contains(ev.mousePosition)?-1:AirPointer.Tile();
                var here=hoverTile<0?null:AirCandidate(p,hoverTile);
                if(ev.type==EventType.Repaint){
                    MapDirections96(box);
                    a.Preview=here;
                    DrawAirPreview96(p,a,hoverTile,here,card,ev.mousePosition);
                    string name=AirCity(p,a.Site.Host,a.Site.City,a.Site.Center);
                    Tile(box,new Color32(23,43,65,247),5);
                    Tile(box,Color.white,5,shade);
                    Tile(box,Brass,5,null,1);
                    float x=box.x+18,y=box.y+6,w=back.x-x-12;
                    if(reviewUntil>clock.ElapsedMilliseconds)
                        Legend(new Rect(x,y,w,28),L.F("F088"),plain??regular,Gold,13,.3f,TextAnchor.MiddleLeft,10);
                    else Legend(new Rect(x,y,w,28),L.F("AirPick16")+"    "+name,roman??medium,White,18,.4f,TextAnchor.MiddleLeft,12);
                    if(here==null){
                        Legend(new Rect(x,y+31,w,42),L.F(hoverTile<0 || Scene.PresentationVisibilityController?.IsTileVisible(hoverTile)!=true?
                            "AirFog96":"AirInvalid16"),plain??regular,Quiet,15,.3f,TextAnchor.MiddleLeft,11);
                    }else{
                        Legend(new Rect(x,y+28,w*.38f,25),L.F("AirValid96"),plain??regular,Gold,15,.3f,TextAnchor.MiddleLeft,11);
                        Icon(2,new Rect(x+w*.38f,y+31,19,19),Gold);
                        Legend(new Rect(x+w*.38f+25,y+28,w*.62f-25,25),L.F("AirCost16",Units(here.Cost)),
                            plain??regular,White,15,.3f,TextAnchor.MiddleLeft,11);
                        Legend(new Rect(x,y+53,w,24),AirSplitLine(here.Cost,airShare),plain??regular,White,14,.3f,TextAnchor.MiddleLeft,11);
                        string extra=AirExtras(here.Supply);
                        Legend(new Rect(x,y+77,width-36,25),extra==""?L.F("AirTransit16"):extra,
                            plain??regular,Gold,14,.3f,TextAnchor.MiddleLeft,10);
                    }
                    bool hover=back.Contains(ev.mousePosition);
                    Tile(back,Color.white,4,hover?copper:blue);
                    Tile(back,hover?White:Brass,4,null,1);
                    Caps(back,L.F("AirCancel16"),White,10.6f);
                }else if(ev.button==0){
                    if(ev.type==EventType.MouseDown){
                        reviewUntil=0;
                        a.Press(p,click?here:null,gesture,clock.ElapsedMilliseconds);
                    }else{
                        bool changed=gesture.Replaced(panel);
                        bool take=a.Release(p,click?here:null,gesture);
                        if(changed)ReviewAgain();
                        else if(take && p==panel)EndAirPick(p,here);
                    }
                    ev.Use();
                }
            }catch(Exception e){AirPickProblem(e);}
            finally{GUI.depth=depth;}
            return true;
        }
    }
}
