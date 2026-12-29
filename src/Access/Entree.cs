using System;
using Amplitude.Mercury.Interop;
using Amplitude.UI.Interactables;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        readonly Acces35 acces35=new Acces35();
        volatile bool actualiser35;
        void AnnulerAcces35(){actualiser35=false;acces35.Annuler();}

        // Avant la projection du premier contact, le curseur natif et les deux
        // portraits identifient la demande. PairNow reste exigé à l’ouverture.
        int Portrait35(Permit local,Panel p){
            if(local==null || !local.SameSeat(permit) || !local.Shows(p) || p.Revision<0 ||
                !viaDiplomacy || !ReadyWindow(relations) || SwitchingPartner() || changingEmpire==null ||
                partnerIndex==null || !Active(localPortrait) || !Active(otherPortrait))return -1;
            var data=Snapshots.GameSnapshot?.PresentationData;
            var curseur=Snapshots.DiplomaticCursorSnapshot?.PresentationData;
            int id=(int)partnerIndex.GetValue(relations);
            return data!=null && data.GameID==local.Id && data.CurrentTurn==local.Turn &&
                data.LocalEmpireInfo.EmpireIndex==local.Local && data.EmpireInfo!=null &&
                id>=0 && id!=local.Local && id<p.Institution && id<data.EmpireInfo.Length &&
                data.EmpireInfo[id].EmpireIndex==id && data.EmpireInfo[id].IsAlive &&
                curseur!=null && curseur.MyEmpireIndex==local.Local && curseur.OtherEmpireIndex==id &&
                localPortrait.EmpireIndex==local.Local && otherPortrait.EmpireIndex==id?id:-1;
        }
        void Appui35(IUIControl source,Vector2 point){
            AnnulerAcces35();
            try{
                if(!ready || open || !embassyAllowed || !showEntry || onEmbassy==null ||
                    !ReferenceEquals(displayed,onEmbassy) || !ReferenceEquals(source,onEmbassy.Press) ||
                    !onEmbassy.CanClick || !onEmbassy.Area.GlobalRect.Contains(point))return;
                var local=ReadPermit();
                acces35.Appuyer(local,Portrait35(local,panel),ToBox(onEmbassy.Area.GlobalRect));
            }catch(Exception e){EntryError(e);}
        }
        void Clic35(Permit local){
            acces35.Relacher(local,Portrait35(local,panel),ToBox(onEmbassy.Area.GlobalRect),clock.ElapsedMilliseconds);
            SuivreAcces35();
        }
        void SuivreAcces35(){
            if(!acces35.Attente)return;
            if(!ready || open || fault!=null || !embassyAllowed || !showEntry || onEmbassy==null ||
               !ReferenceEquals(displayed,onEmbassy) || !onEmbassy.CanClick){AnnulerAcces35();return;}
            var local=ReadPermit();
            var vue=panel;
            int portrait=Portrait35(local,vue);
            int cible=acces35.Prendre(local,vue,portrait,portrait<0?-1:PairNow(vue),clock.ElapsedMilliseconds);
            if(acces35.Attente && !actualiser35)Logger.LogInfo("CONCERT AUDIENCE • actualisation du premier contact");
            actualiser35=acces35.Attente;
            if(cible<0)return;
            var zone=FreePlace(false,true);
            if(zone.Valid && Matches(onEmbassy.Area.GlobalRect,ToRect(zone)))Reveal(attendu35:cible);
        }
    }
}
