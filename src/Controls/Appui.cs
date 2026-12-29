using HarmonyLib;
using UnityEngine;
using Amplitude.Mercury.UI;
using Amplitude.UI.Interactables;

namespace Concert {
    // Une entrée du bandeau peut être remise en réserve et réaffectée sans que
    // le bouton Unity change. Conserver les deux identités pendant le geste.
    readonly struct Cible42 {
        readonly TurnTarget area;
        internal readonly object Owner;
        internal readonly UIControlResponder Responder;
        internal readonly bool Immediate;
        readonly Mandatory obligation;
        readonly int id;
        internal object Button=>area.Button;
        internal Cible42(TurnTarget zone,object owner,UIControlResponder responder,bool immediate,
            Mandatory mandatory,int number){
            area=zone;Owner=owner;Responder=responder;Immediate=immediate;
            obligation=mandatory;id=number;
        }
        internal bool Same(Cible42 other)=>area.Same(other.area) && ReferenceEquals(Owner,other.Owner) &&
            ReferenceEquals(Responder,other.Responder) && Immediate==other.Immediate &&
            ReferenceEquals(obligation,other.obligation) && id==other.id;
    }

    sealed class TurnPress {
        Cible42 start;
        int forwarded;
        bool valid,bound,confirmed,leave;
        object previous;
        Vector2 previousPoint;
        bool previousMandatory;
        long quietUntil;
        internal bool Held=>start.Button!=null;
        internal bool Down=>forwarded==33 && Held;
        internal UIControlResponder Bound=>bound?start.Responder:null;
        internal bool LeaveDesk42=>leave || confirmed && start.Owner is MandatoryBanner_Item;
        internal void Clear(bool forget=true){
            start=default;forwarded=0;valid=bound=confirmed=leave=false;
            if(forget){previous=null;quietUntil=0;previousMandatory=false;}
        }
        // L'obligation peut fermer Concert et découvrir Tour juste sous le
        // deuxième clic. Cette garde ne s'arme qu'après notre propre geste.
        internal bool Rebound42(long now)=>previousMandatory && now<quietUntil &&
            ((Vector2)Input.mousePosition-previousPoint).sqrMagnitude<25;
        internal bool RequestDetach(){valid=false;return !Held;}
        internal bool Before(int id,int key,Cible42 target,long now){
            forwarded=0;
            if(now>=quietUntil)previous=null;
            if(id==40 && Held)valid&=start.Same(target);
            if(key!=0 || id!=33 && id!=34)return false;
            if(id==33){
                if(Held){valid=false;return false;}
                if(target.Button==null || now<quietUntil && ReferenceEquals(previous,target.Button))return false;
                start=target;valid=true;
            }else{
                if(!Held)return false;
                Release42(target);
                return true;
            }
            forwarded=id;
            return true;
        }
        internal void Release42(Cible42 target){
            valid&=start.Same(target);
            forwarded=34;
        }

        // L'ordre de distribution vient du jeu. La première cible géométrique
        // n'est pas forcément le premier répondant sous le pointeur.
        internal bool Bind(Cible42 actual,long now){
            if(!Down || !valid || bound || actual.Button==null ||
               now<quietUntil && ReferenceEquals(previous,actual.Button))return false;
            if(ReferenceEquals(actual.Responder,start.Responder) && !start.Same(actual))return false;
            start=actual;bound=true;return true;
        }
        static readonly System.Reflection.FieldInfo control=AccessTools.Field(typeof(UIControlResponder),"interactable");
        internal static UIControl Control42(UIControlResponder receiver)=>control?.GetValue(receiver) as UIControl;
        internal bool Miss(UIControlResponder receiver,bool interactive,bool caught){
            if(forwarded!=34 || !interactive)return false;
            if(!ReferenceEquals(receiver,Bound)){
                // Préserver le veto d’un contrôle superposé sans attribuer un
                // relâchement isolé aux couches transparentes de la fenêtre.
                var item=Control42(receiver);
                if(item==null || (item.BlockedEvents&UIEventBlockingMask.LeftMouseUp)!=0)valid=false;
                return true;
            }
            if(valid && !caught && start.Owner is UIControl)leave=true;
            return !valid;
        }
        internal bool Confirm(Cible42 current,object owner,object button,long now){
            if(!valid || !bound || confirmed || forwarded!=(start.Immediate?33:34) ||
               !ReferenceEquals(start.Owner,owner) || !ReferenceEquals(start.Button,button) ||
               !start.Same(current))return false;
            confirmed=true;valid=false;
            previous=button;quietUntil=now+300;
            previousMandatory=owner is MandatoryBanner_Item;
            previousPoint=(Vector2)Input.mousePosition;
            return true;
        }
        internal bool After(int id,int key){
            if(forwarded==0 || id!=forwarded || key!=0)return false;
            forwarded=0;
            if(id==34)Clear(false);
            return true;
        }
    }
}
