using System;
using System.Collections.Generic;
using Amplitude.Framework.Simulation;
using Amplitude.Mercury;
using Amplitude.Mercury.Interop;
using Amplitude.Mercury.Simulation;
using ConcertStopovers.Natif;

namespace Concert {
    sealed partial class Native {
        // Appel de diagnostic ponctuel uniquement, jamais depuis le fil graphique.
        internal AvisGarnison33 LireGarnison33(Garnison33 m,int tour,int ennemi,out int refus){
            refus=-1;
            const AvisGarnison33 non=AvisGarnison33.Incoherent;
            try {
                if(!MainTurn(sandbox) || !ReferenceEquals(Current,sandbox) || Online(sandbox) ||
                   Id(sandbox)!=m.Partie || Turn(sandbox)!=tour)return non;
                object Champ(object obj,string nom)=>Field(obj.GetType(),nom).GetValue(obj);
                object Lien(object obj,string nom)=>Entity(Champ(obj,nom));

                var troupes=Training.armies.GetValue(At(m.Garant));
                object armee=null;
                for(int i=0;i<(int)Training.count.GetValue(troupes,null);i++){
                    var a=Training.item.GetValue(troupes,new object[]{i});
                    if(a!=null && Aviation.Key(a)==m.Armee){
                        if(armee!=null)return non;
                        armee=a;
                    }
                }
                if(armee==null || (int)Training.nation.GetValue(armee,null)!=m.Garant ||
                    (int)Champ(armee,"MercenaryIndex")!=-1 || (int)Training.hire.GetValue(armee)>0 ||
                    ((ArmyFlags)Champ(armee,"Flags") & ArmyFlags.IsDecoy)!=0 ||
                    (bool)Prop(Training.army,"AtSea").GetValue(armee,null) ||
                    Lien(armee,"DependentSquadron")!=null || Champ(armee,"State").ToString()!="Idle")return non;
                var position=(WorldPosition)Champ(armee,"WorldPosition");
                if(!position.IsWorldPositionValid())return non;
                int tile=position.ToTileIndex();
                var carte=(SimulationEntityGUID[])Field(AirportWorks.districts.DeclaringType,"ArmyMap").GetValue(null);
                if(tile<0 || tile>=carte.Length || (ulong)carte[tile]!=m.Armee || !Aviation.Visible(tile,m.Garant))return non;
                var ville=CityAt(tile);
                if(ville==null || Aviation.Key(ville)!=m.Ville || !ReferenceEquals(Lien(ville,"Empire"),At(m.Hote)))return non;
                var quartier=Ground.getDistrict.Invoke(ville,new object[]{tile});
                if(quartier==null || Aviation.Tile(quartier)!=tile || !ReferenceEquals(Lien(quartier,"Settlement"),ville) ||
                    !(bool)Champ(Champ(quartier,"Borough"),"IsMain"))return non;
                var centre=(WorldPosition)Champ(ville,"WorldPosition");
                if(!centre.IsWorldPositionValid() || !Aviation.Visible(centre.ToTileIndex(),m.Garant))return non;

                var unites=Training.units.GetValue(armee);
                var ids=new ulong[(int)Training.size.GetValue(unites,null)];
                for(int i=0;i<ids.Length;i++){
                    var u=Training.at.GetValue(unites,new object[]{i});
                    if(u==null || !ReferenceEquals(Lien(u,"UnitCollection"),armee) ||
                       ((EditableProperty)Training.health.GetValue(u)).Value.Raw<=0)return non;
                    ids[i]=Aviation.Key(u);
                }
                if(!m.MemeEffectif(ids))return non;
                var siege=Lien(ville,"Siege");
                if(siege==null || Champ(siege,"SiegeState").ToString()!="Assault" ||
                   !ReferenceEquals(Lien(siege,"BesiegedCity"),ville) ||
                   !ReferenceEquals(Lien(siege,"MainDefender"),At(m.Hote)) ||
                   !ReferenceEquals(Lien(siege,"MainBesieger"),At(ennemi)))return non;
                var bataille=Champ(siege,"Battle");
                if(bataille==null || !ReferenceEquals(Champ(bataille,"Siege"),siege) ||
                   (bool)Champ(bataille,"IsFinished") || Champ(bataille,"BattleState").ToString()!="Confirmation")return non;
                var defense=Champ(bataille,"DefenderGroup");
                var attaque=Champ(bataille,"AttackerGroup");
                var contient=Method(SimType("BattleGroup"),"ContainsArmy",typeof(SimulationEntityGUID));
                var cle=new object[]{(SimulationEntityGUID)m.Armee};
                if((int)Champ(defense,"LeaderEmpireIndex")!=m.Hote || (int)Champ(attaque,"LeaderEmpireIndex")!=ennemi)return non;
                bool attaquante=(bool)contient.Invoke(attaque,cle),defensive=(bool)contient.Invoke(defense,cle);

                // Le moteur verrouille aussi les témoins. Ne jamais lever ce verrou.
                var verrous=(List<ulong>)Champ(armee,"LockedByBattles");
                if(verrous.Count!=0){
                    ulong id=(SimulationEntityGUID)Champ(bataille,"GUID");
                    return Garnison33.Temoin(id,verrous,attaquante,defensive) ?
                        AvisGarnison33.ImmobiliseeSansParticipation:non;
                }
                if(attaquante || defensive)return non;
                switch(Garde31.Diagnostiquer(m.Garant,m.Hote,ennemi,m.Ville,m.Armee,ids,out refus)){
                    case AvisGarde31.PretImpose:return AvisGarnison33.PretImpose;
                    case AvisGarde31.MauvaisCamp:return AvisGarnison33.MauvaisCamp;
                    case AvisGarde31.RefusNatif:return AvisGarnison33.RefusNatif;
                    default:return non;
                }
            } catch(Exception){
                refus=-1;
                return non;
            }
        }
    }
}
