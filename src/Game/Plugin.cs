using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using Amplitude.Framework;
using Amplitude.Framework.Session;
using Amplitude.Framework.Storage;
using Amplitude.Mercury.Game;
using Amplitude.Mercury.Interop;
using Amplitude.Serialization;
using BepInEx;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;
using Clock=System.Diagnostics.Stopwatch;

namespace Concert {
    [BepInPlugin("local.concert.nations","Concert des nations",Edition.Version)]
    public sealed partial class Plugin : BaseUnityPlugin {
        bool invalidSave;
        int warnedGeneration=-1;
        static Plugin live;
        Harmony harmony;
        static readonly Clock clock=Clock.StartNew();
        volatile Permit permit,lastSeat;
        volatile Panel panel;
        readonly object reponses138=new object();
        volatile string message="";
        volatile string fault;
        volatile bool open;
        Order queued;
        int activation=-1, generation=1, revision;
        bool ready,allowMilitaryInitiatives;
        long lastCheck, lastScan;
        // Only the simulation thread owns these mutable records.
        object owner;
        // Début S144
        volatile object boundSession144;
        object inputEpoch144;
        volatile object saveEpoch144=new object();
        sealed class SaveScope144 {
            internal object Session,Epoch;
            internal int Sequence;
        }
        object Session144(object box){
            var session=Native.LocalSession144(box);
            var expected=boundSession144;
            return session!=null && (owner==null || ReferenceEquals(owner,box)) &&
                (expected==null || ReferenceEquals(expected,session))?session:null;
        }
        internal static bool Solo144(object box){
            var p=live;
            return !ReferenceEquals(p,null) && p.ready && !p.excluded109 && p.Session144(box)!=null;
        }
        bool HudSolo144(){
            var seat=lastSeat;
            return ready && seat!=null && seat.Session!=null && ReferenceEquals(seat.Session,Session144(seat.World));
        }
        // Conserver le veto d'un appui local pendant le changement d'empire,
        // sans le prolonger sur le premier clic d'une autre session.
        bool InputSolo144(){
            var session=boundSession144;
            return ready && ReferenceEquals(inputEpoch144,saveEpoch144) && (!excluded109 || invalidSave) &&
                (lastSeat!=null ? HudSolo144() :
                session!=null && ReferenceEquals(session,Session144(owner)));
        }
        bool CanSave144(object box,SaveScope144 scope){
            return scope!=null && ReferenceEquals(scope.Epoch,saveEpoch144) &&
                ReferenceEquals(scope.Session,Session144(box)) && (!excluded109 || invalidSave);
        }
        internal static object ActiveEpoch144 {
            get{var p=live;return ReferenceEquals(p,null)?null:p.saveEpoch144;}
        }
        internal static bool OwnedWorld144(object box,object epoch){
            var p=live;
            return !ReferenceEquals(p,null) && p.ready && !p.excluded109 && p.boundSession144!=null &&
                ReferenceEquals(p.owner,box) && ReferenceEquals(p.saveEpoch144,epoch) && p.Session144(box)!=null;
        }
        bool CanTick144(Native bank,Permit seat){
            return bank.CanPublish144() && Native.MainTurn(seat.World) &&
                ReferenceEquals(seat.World,owner) && ReferenceEquals(seat.Session,boundSession144) &&
                seat.Generation==Volatile.Read(ref generation);
        }
        // Fin S144
        Records state;
        string slot;
        volatile bool worldBound;
        int loggedTurn=-1,loggedTracking;
        sealed class Fingerprint {public string path{get;set;}public string sha256{get;set;}}
        static string ValidateBuild(){
            using(var src=typeof(Plugin).Assembly.GetManifestResourceStream("build-fingerprints.json"))
            using(var reader=new StreamReader(src)){
                var list=JsonConvert.DeserializeObject<Fingerprint[]>(reader.ReadToEnd());
                if(list==null || list.Length!=20)return "Manifeste absent ou invalide";
                var paths=new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
                bool hasLoader=false,hasHarmony=false;
                foreach(var e in list){
                    if(e==null || String.IsNullOrEmpty(e.path) || !paths.Add(e.path))return "Invalid build reference";
                    hasLoader|=e.path==BuildReference.Bep;
                    hasHarmony|=e.path==BuildReference.Patch;
                }
                if(!hasLoader || !hasHarmony)return "Missing loader reference";
                foreach(var e in list){
                    Assembly loaded=e.path==BuildReference.Bep?typeof(BaseUnityPlugin).Assembly:
                        e.path==BuildReference.Patch?typeof(Harmony).Assembly:null;
                    string error=BuildReference.Error(Paths.GameRootPath,e.path,e.sha256,loaded);
                    if(error!=null)return error;
                }
                return null;
            }
        }
        void Hook(Type type,string method,Type[] args,string before,string after){
            var original=AccessTools.Method(type,method,args)??throw new MissingMethodException(type.FullName,method);
            harmony.Patch(original,before==null?null:new HarmonyMethod(typeof(Plugin),before),after==null?null:new HarmonyMethod(typeof(Plugin),after));
        }
        // Implemented by the isolated test build only. Calls and their arguments are omitted from Concert.dll.
        partial void Pulse(int phase,int turn,bool tick=false,Order cmd=null);
        partial void Probe(bool start);
        partial void BeforeBoot(ref bool allow);
        partial void OnCheck();
        partial void AdmitSlot(string title,string container,ref bool allow);
        partial void Exercise(Council c);
        partial void OnStored(string title,Records records);
        partial void OnRestored(string name,Records records);
        partial void OpenDesk();
        partial void DrawDesk(Panel p);
        void Awake(){
            try {
                bool allow=true;
                BeforeBoot(ref allow);
                if(!allow){enabled=false;return;}
                string error=ValidateBuild();
                if(error!=null){
                    enabled=false;
                    Logger.LogError("CONCERT INIT ERROR "+error);
                    return;
                }
                harmony=new Harmony("local.concert.nations");
                Preferences();
                allowMilitaryInitiatives=Config.Bind("Diplomatie","InitiativesMilitaires",true,
                    "Permettre aux IA de demander une guerre formelle pour une revendication persistante. Les choix natifs et les appels alliés restent indépendants.").Value;
                Hook(Native.Sandbox,"Load",new[]{typeof(IStorageContainerReadHandle),typeof(GameSaveMetadata)},nameof(Clear),nameof(Loaded));
                Hook(Native.Sandbox,"Save",new[]{typeof(string),typeof(IStorageContainerWriteHandle),typeof(SerializationFormat),typeof(GameSaveDescriptor)},nameof(Saving),nameof(Saved));
                Hook(Native.Manager,"ReleaseSandbox",Type.EmptyTypes,nameof(Clear),null);
                Hook(Native.Main,"Run",Type.EmptyTypes,nameof(Run),null);
                HookInstitutions();HookDeposits();HookWars();HookTrade();HookAir();HookRulings();HookAura102();
                BindTurnButton();
                HookLobby110();
                HookEmbassy();HookTradeHold();HookEmbassyQueue();HookEmbassyPanel();
                try{Hook(typeof(Amplitude.Mercury.UI.ResourceDepositPin),"Refresh",Type.EmptyTypes,null,nameof(RememberPin));}
                catch(Exception e){Logger.LogWarning("Repère de concession indisponible • "+e.Message);}
                try{Hook(typeof(Amplitude.Mercury.Presentation.PresentationCameraMover),
                        "GetBaseKeyboardAndControllerMove",Type.EmptyTypes,null,nameof(ReserveListAxis));}
                catch(Exception e){listAxisFailed=true;Logger.LogWarning("Défilement clavier indisponible • "+e.Message);}
                try{Hook(typeof(Amplitude.Mercury.Presentation.PresentationCameraMover),
                        "GetActionMouseGrabbing",Type.EmptyTypes,null,nameof(MapDrag96));}
                catch(Exception e){Logger.LogWarning("Glisser sur la carte indisponible • "+e.Message);}
                try{Native.Capture32.Installer(harmony);Native.Detection33.Installer(harmony);}
                catch(Exception e){
                    Native.Capture32.Desactiver();
                    Logger.LogWarning("CONCERT • formation indisponible • "+e.GetBaseException().Message);
                }
                live=this;ready=true;
                Logger.LogInfo("CONCERT INIT • "+Edition.Version+" • "+hotkey+" • solo • délai du Congrès "+rulingHooks);
            } catch(Exception e){
                ready=false;enabled=false;
                Native.Detection33.Desactiver();Native.Capture32.Desactiver(); if(ReferenceEquals(live,this))live=null;
                try{harmony?.UnpatchSelf();}catch(Exception rollback){Logger.LogWarning(rollback);}
                Logger.LogError("CONCERT INIT ERROR "+e);
            }
        }
        void OnDestroy(){
            if(!ReferenceEquals(live,this))return;
            // CurrentWorld vérifie encore le propriétaire, le fil et la session locale.
            Native.ClearTradeHold();
            Native.Detection33.Desactiver();Native.Capture32.Desactiver(); live=null;ready=false;
            try{
                Native.ArmAir(false);Native.ClearEmbassies();ReleaseInput();UnloadSalon110();DetachTools();DropEntries();
                ClearEmblemMasks100();
                foreach(var t in paintings)if(t!=null)Destroy(t);
                if(textureEclat139!=null)Destroy(textureEclat139);
                if(fundArc30!=null)Destroy(fundArc30); foreach(var t in contractArt105)if(t!=null)Destroy(t);
                ClearSkin();
            }finally{
                try{harmony?.UnpatchSelf();}catch(Exception e){Logger.LogWarning(e);}
            }
        }
        static void Clear(){
            var p=live;
            if(ReferenceEquals(p,null))return;
            p.saveEpoch144=new object();
            Interlocked.Increment(ref p.generation);
            ConcertStopovers.Natif.Liaison.Effacer(); p.lecteur122=-2; p.suiviEscale122=false; p.ClearSettings109();
            Native.ClearTradeHold();
            p.aura102=null;p.ClearRulings();Native.ClearFields();Native.ClearOrders();Native.ClearTrade();Native.ClearAir();p.waitingOrder=false;Interlocked.Exchange(ref p.eventQueued,0);
            p.permit=p.lastSeat=null;p.worldBound=false;p.panel=null;
            Interlocked.Exchange(ref p.queued,null);Interlocked.Exchange(ref p.activation,-1);
            p.loggedTurn=-1;p.loggedTracking=0;lock(p.reponses138){p.reply=null;p.lastDecision=null;p.message="";}p.minePending117=null;p.state=null;p.owner=null;p.boundSession144=null;p.slot=null;p.fault=null;p.invalidSave=false;p.open=false;
            p.lastScan=0;p.revision=0;
        }
        void Block(string step,Exception e){
            if(fault!=null)return;
            fault="Suspension • "+step;
            Native.ClearAir();Native.ClearEmbassies();worldBound=false;
            Logger.LogError("CONCERT BLOCK "+step+" "+e);
        }
        static void Loaded(object __instance,IStorageContainerReadHandle __0,GameSaveMetadata __1){
            var p=live;
            if(ReferenceEquals(p,null))return;
            try {
                p.excluded109=true;
                var session=Native.LocalSession144(__instance,out var unknown);
                if(session==null || !__1.IsSoloSave){
                    p.lobbyChoice109.Clear();
                    // Un journal potentiellement perdu ne devient jamais une campagne vierge.
                    if(unknown && __1.IsSoloSave && ReferenceEquals(__instance,Native.Current)){
                        p.owner=__instance;
                        throw new InvalidDataException();
                    }
                    return;
                }
                p.boundSession144=session;
                var choice=p.lobbyChoice109.TakeConfirmed(out var origin,out var chosen);
                bool allow=true;
                string container=__1.StorageContainerInfo.Name;
                p.AdmitSlot(__1.Title,container,ref allow);
                if(!allow)return;
                p.owner=__instance; p.slot=container;
                string game=Native.Id(__instance);
                var journal=Journal.Read(k=>__0.ContainsData(k),k=>__0.OpenDataRead(k),game,Native.Size(__instance),Native.Turn(__instance));
                var stored=Settings109.Read(k=>__0.ContainsData(k),k=>__0.OpenDataRead(k),game,journal!=null);
                p.confirmed125=journal==null && Settings109.Confirmed(k=>__0.ContainsData(k),k=>__0.OpenDataRead(k),game,stored);
                p.RestoreScenario114(__instance,game,journal!=null,stored,choice,origin,chosen);
                p.state=journal;
                p.excluded109=false;
                if(p.state!=null){
                    p.OnRestored(container,p.state);
                    if(Rules109.Enabled(Modules109.Fund) && p.auraReady102 && p.state.AuraSince>=0 && !p.state.Cash.Frozen)
                        p.aura102=new Aura102(p.state);
                }
                p.Logger.LogInfo("CONCERT LOAD T"+__1.Turn+" • reçus "+(p.state==null?"aucun journal":p.state.Cash.Entries.Count.ToString()));
            }catch(Exception e){p.invalidSave=true;p.Block("chargement",e);}
        }
        // If a settlement overlaps the native snapshot, never pair the preceding
        // balances with the next register (or the other way round).
        static void Saving(object __instance,out SaveScope144 __state){
            __state=null;
            var p=live;
            if(ReferenceEquals(p,null) || p.excluded109 && !p.invalidSave)return;
            var epoch=p.saveEpoch144;
            var session=p.Session144(__instance);
            if(session==null){
                if(p.state!=null && ReferenceEquals(p.owner,__instance))p.Logger.LogWarning("CONCERT • écriture impossible");
                return;
            }
            var records=p.state;
            __state=new SaveScope144{Session=session,Epoch=epoch,Sequence=records==null?-1:records.SnapshotSequence};
        }
        static void Saved(object __instance,string __0,IStorageContainerWriteHandle __1,GameSaveDescriptor __3,SaveScope144 __state){
            var p=live;
            if(ReferenceEquals(p,null) || __3!=null || __state==null)return;
            if(!p.CanSave144(__instance,__state)){
                p.Logger.LogWarning("CONCERT • écriture impossible");
                return;
            }
            bool lost=false;
            void RequireScope(){
                if(!lost && p.CanSave144(__instance,__state))return;
                lost=true;
                throw new InvalidOperationException();
            }
            Action<string,byte[]> put=(name,data)=>{
                RequireScope();
                using(var stream=__1.OpenDataWrite(name)){
                    RequireScope();
                    stream.Write(data,0,data.Length);
                }
            };
            bool attempted=false;
            try {
                if(p.invalidSave){if(ReferenceEquals(p.owner,__instance)){attempted=true;Journal.Write(null,put);}return;}
                if(!p.BindSettings109(__instance))return;
                RequireScope();
                if(p.state==null){
                    if(p.legacy109)return;
                    attempted=true;
                    Settings109.Write(p.settingsGame109,Rules109.Active,null,put,__state.Sequence,Edition.Presence,p.confirmed125);
                    return;
                }
                if(!p.state.CanStore(__state.Sequence))throw new InvalidDataException("Sauvegarde pendant un règlement");
                if(Native.Id(__instance)!=p.state.Game)throw new InvalidDataException("Identité de sauvegarde incohérente");
                int turn=Native.Turn(__instance);
                if(turn<p.state.Turn)throw new InvalidDataException("Tour incohérent");
                p.state.Turn=turn;
                attempted=true;Settings109.Write(p.settingsGame109,Rules109.Active,p.state,put,__state.Sequence,Edition.Presence);
                p.Logger.LogInfo("CONCERT STORED T"+turn+" • reçus "+p.state.Cash.Entries.Count);
                p.RecordSavedBalance(__instance);
                p.OnStored(__0,p.state);
            } catch(Exception e){
                if(lost || !p.CanSave144(__instance,__state)){
                    p.Logger.LogWarning("CONCERT • écriture impossible");
                    return;
                }
                if(!attempted)try{Journal.Write(null,put);}catch(Exception mark){p.Logger.LogError("CONCERT • marquage impossible "+mark);}
                if(p.fault!=null)p.Logger.LogError("CONCERT • écriture impossible "+e);
                p.Block("écriture de la sauvegarde",e);
            }
        }
        // Confirm the local player through the public presentation data, independently of the simulator.
        Permit ReadPermit()=>ReadPermit138(out _);
        Permit ReadPermit138(out object session138){
            session138=null;
            int seq=Volatile.Read(ref generation);
            object box=Native.Current;
            var session=Session144(box);
            if(session==null || excluded109 && !invalidSave)return null;
            // Une image en retard suspend l'accès sans annuler les gestes de cette session.
            session138=session;
            var snap=Snapshots.GameSnapshot;
            if(snap==null || !snap.Enabled || !snap.HasBeenRefreshedSinceStarted)return null;
            var d=snap.PresentationData;
            if(d==null || d.EmpireInfo==null)return null;
            int local=d.LocalEmpireInfo.EmpireIndex;
            if(local<0 || local>=d.EmpireInfo.Length || d.EmpireInfo[local].EmpireIndex!=local){
                session138=null;
                return null;
            }
            if(String.IsNullOrEmpty(d.GameID))return null;
            return new Permit(box,d.GameID,d.CurrentTurn,local,seq,clock.ElapsedMilliseconds,session);
        }
        void Update(){
            Entretien139e();
            if(!ready)return;
            try{
                if(clock.ElapsedMilliseconds-lastCheck>=200 || lastSeat!=null && !HudSolo144()){
                    lastCheck=clock.ElapsedMilliseconds;
                    CheckLanguage();
                    object session138=null;
                    var next=Rules109.Active==Modules109.None?null:ReadPermit138(out session138);
                    var previous=lastSeat;
                    if(previous!=null && (previous.Generation!=Volatile.Read(ref generation) ||
                        (next!=null ? !next.SameSeat(previous) : !ReferenceEquals(previous.Session,session138)))){
                        // Developer tools may change the local human without advancing the turn.
                        permit=lastSeat=null;
                        // Révoquer aussi le permis déjà lu par Run et les panneaux encore en calcul.
                        Interlocked.CompareExchange(ref generation,previous.Generation+1,previous.Generation);
                        open=false;panel=null;presentation=-1;fromPartner=-1;
                        ReleaseInput();afterMenu.Cancel();gesture.Cancel();HideEntries();HideFrame();
                        Interlocked.Exchange(ref activation,-1);Interlocked.Exchange(ref queued,null);
                        lock(reponses138){reply=null;lastDecision=null;minePending117=null;message="";}ResetForms();
                        Logger.LogInfo("CONCERT OUTILS • changement d’empire • dossier fermé");
                    }
                    if(next!=null && next.Generation!=Volatile.Read(ref generation))
                        next=lastSeat==null?ReadPermit():null;
                    if(next!=null)lastSeat=next;
                    permit=next;
                    OnCheck();
                }
                FollowGroup117();
                CheckWindows();
                SuivreAcces35();
                FollowAgenda116();
                ApplyNavigation98();
                if(UpdateLeaseLocator(panel))return;
                if(UpdateAirPick(panel))return;
                if(permit!=null && ShortcutPressed()){
                    if(open)open=false;
                    else if(shortcut)Reveal();
                }
                if(open && Input.GetKeyDown(KeyCode.Escape)){
                    if(pageGuide128>=0){FermerGuide128();gesture.Cancel();}
                    else open=false;
                }
            }catch(Exception e){permit=null;Block("interface",e);}
        }
        void OnGUI(){
            if(!ready)return;
            var ticket=permit;
            if(ticket==null || !HudSolo144() || Rules109.Active==Modules109.None)return;
            var p=panel;
            if(!ticket.Shows(p))p=null;
            if(DrawLeaseLocator(p))return;
            if(DrawAirPick(p))return;
            Probe(true);
            if(open){if(Presentable(p))DrawDesk(p);}
            else{
                if(Event.current.type==EventType.Repaint && (agendaVisible || showEntry))PaintEntryHint96();
                try{PaintMail(p);}catch(Exception e){MailFault(e);}
                if(!pinFailed)try{MarkConcessions(p);}catch(Exception e){pinFailed=true;Logger.LogWarning("Carte • "+e.GetType().Name);}
            }
            Probe(false);
        }
        // Recheck the live host and its geometry after animation and layout, before rendering.
        void LateUpdate(){
            if(!ready || permit!=null && !HudSolo144())return;
            try{
                if(!open || permit==null || !Presentable(panel))HideFrame();
                DisplayEntry();
                SyncPane98();
                try{ShowMail();}catch(Exception e){MailFault(e);}
            }
            catch(Exception e){EntryError(e);}
        }
        static void Run(){
            var p=live;
            if(ReferenceEquals(p,null))return;
            if(p.fault!=null){
                // Block can originate on the UI thread. Only unwind the route
                // effects here, while the owning simulation is still available.
                if(Native.OwnsTrade(p.owner) && Native.OnThread(p.owner)){
                    try{Native.ClearTradeHold();}
                    catch(Exception error){p.Logger.LogWarning("Rétablissement des routes • "+error.GetBaseException().Message);}
                    finally{Native.ClearTrade();}
                }
                return;
            }
            var seatPermit=p.permit;
            if(seatPermit==null || !p.HudSolo144())return;
            bool pending=Volatile.Read(ref p.queued)!=null || Volatile.Read(ref p.activation)>=0;
            bool routine=!pending && !p.suiviEscale122 && !p.LectureEscaleDemandee122() && !p.waitingOrder && Volatile.Read(ref p.eventQueued)==0 && seatPermit.Shows(p.panel);
            long now=clock.ElapsedMilliseconds;
            if(!p.gesture.ScanDue(now,p.lastScan,pending,routine && !p.actualiser35,p.open))return;
            p.lastScan=now;
            try{p.Step(seatPermit);}catch(Exception e){p.Block("simulation",e);}
        }
        void Step(Permit seatPermit) {
            var box=Native.Current;
            if(box==null || seatPermit.Session==null || !ReferenceEquals(seatPermit.Session,Session144(box)) ||
                !seatPermit.Match(box,Native.Id(box),Native.Turn(box),Native.Local(box),Volatile.Read(ref generation),
                clock.ElapsedMilliseconds,Native.Online(box),Native.MainTurn(box)))return;
            if(owner!=null && !ReferenceEquals(owner,box))return;
            bool allowed=true;
            AdmitSlot(null,slot,ref allowed);
            if(!allowed || !BindSettings109(box) || Rules109.Active==Modules109.None)return;
            Pulse(0,seatPermit.Turn);
            var bank=new Native(box);
            var view=bank.Inspect(seatPermit.Turn);
            if(!CanTick144(bank,seatPermit))return;
            bank.LireDroits32(view);
            view.MilitaryInitiatives=allowMilitaryInitiatives;
            if(view.User!=seatPermit.Local || !view.Active(seatPermit.Local)){
                // Même numéro d'empire, mais perte explicite du contrôle humain.
                // Une fois le bureau vidé, ne plus révoquer à chaque relevé.
                if(view.Active(seatPermit.Local) && !view.Countries[seatPermit.Local].Human &&
                   (panel!=null || open || Volatile.Read(ref queued)!=null || Volatile.Read(ref activation)>=0))
                    Interlocked.CompareExchange(ref generation,seatPermit.Generation+1,seatPermit.Generation);
                return;
            }
            if(state==null){
                int request138=Volatile.Read(ref activation);
                if(seatPermit.Generation!=Volatile.Read(ref generation))return;
                if(!confirmed125 && (Interlocked.CompareExchange(ref activation,-1,request138)!=request138 ||
                    request138!=seatPermit.Generation)) {
                    var accueil127=panel;
                    if(!seatPermit.Shows(accueil127) || accueil127.Revision>=0)
                        panel=new Panel{Who=view.User,Turn=seatPermit.Turn,Generation=seatPermit.Generation,Revision=-1};
                    return;
                }
                if(seatPermit.Generation!=Volatile.Read(ref generation))return;
                state=Records.New(seatPermit.Id,view.Count,seatPermit.Turn);
                owner=box;
                Logger.LogInfo("CONCERT ACTIVE T"+seatPermit.Turn);
            }
            if(state.Game!=seatPermit.Id || state.Count!=view.Count || state.Turn>seatPermit.Turn)throw new InvalidDataException("Identité de partie modifiée");
            Pulse(1,seatPermit.Turn);
            var c=new Council(state,view);
            bool seatsChanged=false;
            if(Rules109.Enabled(Modules109.Fund) && auraReady102 && view.CongressOpen && state.LastTick<seatPermit.Turn){
                for(int i=0;i<view.Count;i++)if(view.Active(i))view.Countries[i].AuraStock103=bank.AuraBase102(i);
            }
            try{
                if(!CanTick144(bank,seatPermit))return;
                int prev=state.Cash.Entries.Count;
                bool eventPending=Interlocked.Exchange(ref eventQueued,0)!=0;
                bool tick=c.Tick();
                bool invitationsChanged=!tick && Rules109.Enabled(Modules109.Trade) && c.CloseWarInvitations139g();
                if(c.Suivre32(bank.FormerRebelle31))revision++;
                if(c.Suivre33())revision++;
                if(tick)c.Idees32();
                if(!tick && state.Bonds.Count>0 && c.RecheckOwners())revision++;
                if(!tick && (eventPending || waitingOrder || !worldBound)){
                    c.ObserveWars();
                    if(c.CrisisChanged)c.Decide();
                }
                if(!tick){
                    bool mandatesChanged=c.ServiceMandates();
                    seatsChanged=c.ObserveSeats103();
                    if(seatsChanged)revision++;
                    c.MaintainPorts(false);
                    if(mandatesChanged)revision++;
                    if(worldBound && (mandatesChanged || seatsChanged && state.Resolutions.Count>0))
                        c.RefreshTrade(true);
                }
                if(!tick){
                    if(!worldBound)c.RefreshTrade();
                    bool changed=worldBound?c.CheckFormerSites():c.ReconcileMines();
                    if(changed){
                        revision++;
                        Logger.LogInfo("CONCERT CONCESSIONS • offres devenues sans objet • T"+seatPermit.Turn);
                    }
                }
                int closedAgreements=Rules109.Enabled(Modules109.Congress)?bank.EndEmbassyAgreements(state):0;
                if(closedAgreements>0){
                    revision++;
                    Logger.LogInfo("CONCERT CONGRÈS III • T"+seatPermit.Turn+" • accords et offres clos "+closedAgreements);
                }
                bool verdictChanged=Rules109.Enabled(Modules109.Congress) && FollowRulings(c,bank);
                Pulse(2,seatPermit.Turn);
                // Ne jamais retirer l'ordre d'une génération plus récente.
                var pending138=Volatile.Read(ref queued);
                var cmd=pending138!=null && seatPermit.Generation==Volatile.Read(ref generation) &&
                    ReferenceEquals(Interlocked.CompareExchange(ref queued,null,pending138),pending138) &&
                    seatPermit.Generation==Volatile.Read(ref generation) ? pending138:null;
                if(tick && cmd==null)lock(reponses138)if(seatPermit.Generation==Volatile.Read(ref generation))message="";
                int groupResult117=0;
                if(cmd?.Action==Act.Projet29){
                    bool valide=cmd.Generation==seatPermit.Generation && cmd.Revision==revision && cmd.Turn==c.W.Turn &&
                        cmd.Turn==c.S.Turn && cmd.Who==c.W.User && c.W.Active(cmd.Who) && c.W.Countries[cmd.Who].Human &&
                        !state.Cash.Frozen && c.S.Unchanged(c.S.CashSequence) && Rules109.Enabled(Modules109.Airports) && c.TraiterProjet29(cmd);
                    lock(reponses138)if(seatPermit.Generation==Volatile.Read(ref generation))message=valide?"":"La situation a changé. Examinez à nouveau la proposition avant tout envoi.";
                }else if(cmd?.Action==Act.Escale122){
                    bool accepte=TraiterEscale122(c,cmd,seatPermit.Generation,revision);
                    lock(reponses138)if(seatPermit.Generation==Volatile.Read(ref generation))message=accepte?"":"La situation a changé. Examinez à nouveau la proposition avant tout envoi.";
                }else if(cmd?.Group117!=null){
                    int done=MineBatch117.Run(cmd.Group117,seatPermit.Generation,seatPermit.Turn,revision,view.User,
                        o=>!state.Cash.Frozen && c.Execute(o,seatPermit.Generation,revision));
                    // Une fois par envoi, y compris si seule la tête du lot a abouti.
                    if(done>0 && !state.Cash.Frozen)c.Decide();
                    groupResult117=done+1;
                }else if(cmd!=null){
                    ReplyNote result;
                    bool ok=c.Apply(cmd,seatPermit.Generation,revision,out result);
                    lock(reponses138){
                        if(seatPermit.Generation==Volatile.Read(ref generation)){
                            lastDecision=c.LastResult;
                            if(result!=null)reply=result;
                            message=cmd.Action==Act.ProposeAirport?"":ok && cmd.Action>=Act.Autoriser32 && cmd.Action<=Act.Refuser33
                                ?string.Empty
                                :ok && cmd.Action==Act.Support &&
                                !String.IsNullOrEmpty(c.LastResult.Report)?c.LastResult.Report:ok?(cmd.PrivateBid?cmd.Action==Act.PullBid?"Engagement libéré":"En souscription":
                                "Décision enregistrée • consultez le journal"):"Action non confirmée";
                        }
                    }
                }
                Pulse(3,seatPermit.Turn,tick,cmd);
                Exercise(c); if(Rules109.Enabled(Modules109.Airports))c.SuivreProjet29();
                Pulse(4,seatPermit.Turn);
                Native.ReleaseCompleted();
                waitingOrder=state.Rulings.Exists(v=>v.State==RulingState.Posted) || state.Calls.Exists(a=>a.State==CallState.Posted) || state.Tensions.Exists(t=>t.State==Escalation.Posted);
                if(state.Cash.Frozen)throw new InvalidOperationException("Vérifiez les deux trésoreries avant de reprendre");
                if(tick || invitationsChanged || verdictChanged || c.CrisisChanged || cmd!=null || prev!=state.Cash.Entries.Count || revision==0)revision++;
                if(Rules109.Enabled(Modules109.Airports|Modules109.Congress))bank.PublishAir(c);
                worldBound=true;
                var report=c.Project(view.User,seatPermit.Generation,revision);
                if(Rules109.Enabled(Modules109.Fund))PublishAura102(report,bank,tick || seatsChanged || cmd!=null);
                int cibleAir35=open?lecteur122:-2;
                ConcertStopovers.Natif.Liaison.Publier(c,report,cibleAir35);
                if(Rules109.Enabled(Modules109.Airports))c.PublierProjet29(report,cibleAir35>=-1 || open && projet29,System.Math.Max(-1,cibleAir35));
                state.Observer132(report);
                if(seatPermit.Generation==Volatile.Read(ref generation))PublishReport(report,bank);
                if(groupResult117>0)Volatile.Write(ref cmd.Completed117,groupResult117);
                int followed=view.TrackedEmpires(view.User);
                if(followed!=loggedTracking || (followed>0 && loggedTurn!=view.Turn)){
                    loggedTracking=followed;
                    Logger.LogInfo("CONCERT SUIVI • tour "+view.Turn+" • empires suivis par le joueur "+followed);
                }
                if(tick || eventPending || c.CrisisChanged || prev!=state.Cash.Entries.Count || loggedTurn!=view.Turn){
                    bool firstReading=loggedTurn!=view.Turn;
                    loggedTurn=view.Turn;
                    if((tick || firstReading) && state.FundSurvey116!=null && state.FundSurvey116.Turn==view.Turn)
                        Logger.LogInfo("CONCERT FONDS • tour "+view.Turn+" • "+state.FundSurvey116);
                    int wars=0,rivals=0,claims=0,supported=0;
                    if(c.HasExchange || state.Bonds.Count>0){
                        int openBooks=0,raised=0;
                        foreach(var b in state.Bonds){
                            if(b.Borrower!=view.User && !view.Met(view.User,b.Borrower))continue;
                            if(b.Live)openBooks++;
                            if(b.Status==AuctionState.Placed && b.End==view.Turn)raised+=Bond.Unit*b.Raised;
                        }
                        Logger.LogInfo("CONCERT MARCHÉ • tour "+view.Turn+" • ouvert "+c.HasExchange+
                            " • émissions visibles "+openBooks+" • levées publiques du tour "+raised);
                        if(bank.ForecastUnavailable)Logger.LogWarning("CONCERT MARCHÉ • projection de chantier indisponible");
                    }
                    if(firstReading)
                        Logger.LogInfo("CONCERT SESSION • tour "+view.Turn+" • congrès "+view.Rules.Congress+
                            " • agents "+view.Rules.Agents+" • pacifique "+(view.Rules.PeacefulMode?.ToString()??"?")+
                            " • vassalisation "+(view.Rules.Vassalization?.ToString()??"?")+
                            " • lecture aéroports "+(view.Air!=null));
                    if(bank.TrackingError!=null)Logger.LogWarning("CONCERT SUIVI • lecture incomplète • "+bank.TrackingError);
                    if(bank.ReadError!=null)Logger.LogWarning("CONCERT LECTURE • "+bank.ReadError);
                    for(int i=0;i<view.Count;i++)for(int j=0;j<view.Count;j++){
                        if(i<j && (view.Relation[i,j]==7 || view.Relation[j,i]==7)){
                            wars++;
                            if(c.ConfirmedWar(i,j) && (i==view.User || view.Met(view.User,i)) &&
                               (j==view.User || view.Met(view.User,j))){
                                var front=view.Fronts[i,j];
                                Logger.LogInfo("CONCERT FRONT • "+front.First+" > "+(front.First==i?j:i)+" • début "+front.Start);
                            }
                        }
                        if(c.Rivalry(i,j)>0)rivals++;
                        var issue=view.Disputes[i,j];
                        if(issue!=null){claims++;if(issue.Actionable(view.Turn))supported++;}
                    }
                    Logger.LogInfo("CONCERT OBS • tour "+view.Turn+" • conflits "+wars+" • rivalités "+rivals+
                        " • scores natifs inchangés • événements "+eventPending);
                    Logger.LogInfo("CONCERT DIFFÉRENDS • demandes "+claims+" • soutien suffisant hors arbitrage "+supported+
                        " • congrès "+view.CongressOpen);
                    foreach(var t in state.Tensions)if(t.Actor==view.User || t.Target==view.User)
                        Logger.LogInfo("CONCERT ESCALADE • "+t.Actor+" > "+t.Target+
                        " • "+t.Kind+" • "+t.State+" • avertissement "+t.Warned+" • ordre "+t.Sent);
                    foreach(var a in report.Leases)if(a.Built && a.Status==Phase.Current)
                        Logger.LogInfo("CONCERT SITE • "+a.Id+" • actif "+Dispatches.Producing(a,view.Turn)+" • attribution "+a.Due+"/"+a.Quantity);
                }
                Pulse(5,seatPermit.Turn);
                if(tick || prev!=state.Cash.Entries.Count) Logger.LogInfo("CONCERT T"+view.Turn+" • règlements "+(state.Cash.Entries.Count-prev));
            }finally{
                if(bank.Changed && bank.CanPublish144())bank.Publish();
                Pulse(6,seatPermit.Turn);
            }
        }
    }
}
