using System;
using System.Reflection;
using DiplomaticAbility=Amplitude.Mercury.Data.Simulation.DiplomaticAbility;
using System.Threading;
using Amplitude;
using Amplitude.Framework.Simulation;
using Services=Amplitude.Framework.Services;
using Amplitude.Framework.Session;

namespace Concert {
    // All mutable simulation references stay on the sandbox thread.
    sealed partial class Native : IBank, IAirWorks {
        void IAirWorks.Refresh(Frame w){w.Air=ReadAir(w);}
        const string Sim="Amplitude.Mercury.Simulation.";
        const string Box="Amplitude.Mercury.Sandbox.";
        internal static readonly Type Sandbox=Type.GetType(Box+"Sandbox, Amplitude.Mercury.Firstpass",true);
        internal static readonly Type Manager=Type.GetType(Box+"SandboxManager, Amplitude.Mercury.Firstpass",true);
        internal static readonly Type Main=Type.GetType(Box+"SandboxState_TurnMain, Amplitude.Mercury.Firstpass",true);
        static readonly Type Empire=Type.GetType(Sim+"Empire, Amplitude.Mercury.Firstpass",true);
        static readonly Type Major=Type.GetType(Sim+"MajorEmpire, Amplitude.Mercury.Firstpass",true);
        static readonly Type Treasury=Type.GetType(Sim+"DepartmentOfTheTreasury, Amplitude.Mercury.Firstpass",true);
        static readonly Type Relation=Type.GetType(Sim+"DiplomaticRelation, Amplitude.Mercury.Firstpass",true);
        const BindingFlags Declared=BindingFlags.DeclaredOnly|BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        static T Find<T>(Type cls,string name,Func<Type,T> get) where T:MemberInfo{
            for(var current=cls;current!=null;current=current.BaseType){
                T entry=get(current);
                if(entry!=null)return entry;
            }
            throw new MissingMemberException(cls.FullName,name);
        }
        static FieldInfo Field(Type cls,string name){return Find(cls,name,c=>c.GetField(name,Declared));}
        static PropertyInfo Prop(Type cls,string name){return Find(cls,name,c=>c.GetProperty(name,Declared));}
        static readonly FieldInfo root=Field(Manager,"Sandbox"),thread=Field(Sandbox,"ThreadId"),
            sync=Field(Sandbox,"needSynchronization"), majors=Field(Sandbox,"MajorEmpires"), size=Field(Sandbox,"NumberOfMajorEmpires"),
            balance=Field(Major,"MoneyStock"),department=Field(Major,"DepartmentOfTheTreasury"),net=Field(Empire,"MoneyNet"),
            era=Field(Empire,"EraLevel"),index=Field(Empire,"Index"),alive=Field(Empire,"IsAlive"),personality=Field(Major,"Archetypes"),
            relations=Field(Major,"DiplomaticRelationByOtherEmpireIndex"),stance=Field(Relation,"CurrentState");
        static readonly PropertyInfo human=Prop(Empire,"IsControlledByHuman"),online=Prop(Sandbox,"IsSessionOnline"),
            guid=Prop(Sandbox,"GUID"),turn=Prop(Sandbox,"Turn"),local=Prop(Sandbox,"LocalEmpireIndex"),phase=Prop(Sandbox,"CurrentStateName");
        static readonly MethodInfo gain=Method(Treasury,"GainMoney",typeof(FixedPoint));
        internal static object Current {get{return root.GetValue(null);}}
        internal static string Id(object box){return guid.GetValue(box,null).ToString();}
        internal static int Turn(object box){return (int)turn.GetValue(box,null);}
        internal static int Local(object box){return (int)local.GetValue(box,null);}
        // Début S144
        internal static object LocalSession144(object box)=>LocalSession144(box,out _);
        // Une session non établie n'autorise aucun effet de Concert.
        internal static object LocalSession144(object box,out bool unknown){
            unknown=false;
            try{
                if(box==null || !ReferenceEquals(box,Current) || (bool)online.GetValue(box,null))return null;
                var session=Services.GetService<ISessionService>()?.Session;
                if(session!=null && session.IsOpened)return session.SessionMode==SessionMode.Offline?session:null;
            }catch(Exception){}
            unknown=true;
            return null;
        }
        // Une ancienne inspection ne peut plus publier après une nouvelle partie,
        // même si le moteur réutilise la même instance de monde et de session.
        readonly object epoch144=Plugin.ActiveEpoch144;
        internal bool CanPublish144()=>Plugin.OwnedWorld144(sandbox,epoch144) && OnThread(sandbox);
        // Fin S144
        internal static bool Online(object box)=>!Plugin.Solo144(box);
        internal static int Size(object box){return (int)size.GetValue(box);}
        internal static bool MainTurn(object box){
            return (int)thread.GetValue(box)==Thread.CurrentThread.ManagedThreadId &&
                (string)phase.GetValue(box,null)=="SandboxState_TurnMain";
        }
        readonly Array empires;
        readonly object sandbox;
        public int Count {get;private set;}
        public bool Changed {get;private set;}
        internal Native(object box) {
            sandbox=box;
            Count=Size(box);
            empires=(Array)majors.GetValue(box);
            if(Count<2 || Count>32 || empires==null || empires.Length<Count)throw new InvalidOperationException("Empires absents");
        }
        object At(int who){
            var e=empires.GetValue(who);
            if(e==null || (int)index.GetValue(e)!=who)throw new InvalidOperationException("Identité invalide");
            return e;
        }
        public int Raw(int who){return ((EditableProperty)balance.GetValue(At(who))).Value.Raw;}
        public void Add(int who,int units){
            if(!MainTurn(sandbox) || !ReferenceEquals(Current,sandbox) || Online(sandbox) || units < -Ledger.Limit || units>Ledger.Limit)
                throw new InvalidOperationException("Mutation interdite");
            var d=department.GetValue(At(who));
            FixedPoint delta=units;
            if(delta.Raw!=units*1000L || d==null)throw new InvalidOperationException("Montant ou trésorerie invalide");
            Changed=true;
            gain.Invoke(d,new object[]{delta});
        }
        public void Publish(){
            if(!Changed || !CanPublish144())return;
            sync.SetValue(sandbox,true);
            if(CanPublish144())SimulationController.RefreshAll();
        }
        // Use the same fame property as the native standings. A missing value is neutral.
        static readonly FieldInfo ranking=Major.GetField("FameScore",Declared);
        // Même requête que le moteur d'achat, avant les mesures de Concert.
        // Le droit de traverser un territoire n'est pas une autorisation d'achat.
        static byte LireDroits139h(object empire,int autre){
            var office=Affairs.foreign.GetValue(empire);
            if(office==null || Trade.service.GetValue(null)==null)return Frame.Indisponible139h;
            bool Droit(DiplomaticAbility droit)=>(bool)Transit133.droit.Invoke(office,new object[]{autre,droit,false});
            try{
                return (byte)((Droit(DiplomaticAbility.LuxuryTrade)?1:0) |
                    (Droit(DiplomaticAbility.Trade)?2:0) |
                    (Droit(DiplomaticAbility.AllowCrossTerritoryWithTradeRoads)?Frame.Passage139h:0));
            }catch(TargetInvocationException){return Frame.Indisponible139h;}
        }
        internal Frame Inspect(int now) {
            var w=new Frame(this,now,Local(sandbox)){Fields=this,Response=this,Market=this,Projects=ReadInvestments};
            for(int i=0;i<Count;i++){
                var e=At(i);
                var c=w.Countries[i];
                c.Alive=(bool)alive.GetValue(e);
                c.Human=(bool)human.GetValue(e,null);
                if(!c.Alive)continue;
                Institutions.Read(w,c,e);
                c.Forces=((EditableProperty)Affairs.strength.GetValue(e)).Value.Raw/1000;
                c.IncomeRaw=((Property)net.GetValue(e)).Value.Raw;
                c.Net=(int)Math.Round(c.IncomeRaw.Value/1000m,MidpointRounding.AwayFromZero);
                c.Era=((EditableProperty)era.GetValue(e)).Value.Raw/1000;
                c.Traits=Convert.ToInt32(personality.GetValue(e));
                if(ranking?.GetValue(e) is EditableProperty value)c.Fame=value.Value.Raw;
                var rel=(Array)relations.GetValue(e);
                for(int j=0;j<Count && rel!=null && j<rel.Length;j++){
                    var row=rel.GetValue(j);
                    if(row==null || i==j)continue;
                    w.Relation[i,j]=Convert.ToInt32(stance.GetValue(row));
                    if(w.Relation[i,j]==7){
                        c.Wars++;w.Fronts[i,j]=WarFront(row);
                        if(Rules109.Enabled(Modules109.Trade))w.TradeRights139h[i,j]=LireDroits139h(e,j);
                    }
                }
            }
            ObserveDiplomacy(w);
            ObserveArmies(w);
            w.Air=ReadAir(w);
            w.AirWorks=this;
            return w;
        }
    }
}
