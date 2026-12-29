using System;
using UnityEngine;
namespace Concert {
    public sealed partial class Plugin {
        // Un nom inconnu, abrégé ou ambigu ne donne accès à aucune donnée privée.
        static readonly DiplomacyTheme.Tint Bleu37=new DiplomacyTheme.Tint(143,187,255);
        static readonly DiplomacyTheme.Tint Ambre37=new DiplomacyTheme.Tint(255,176,112);
        DiplomacyTheme.Tint Premier37=Bleu37,Secondaire37=Ambre37;
        DiplomacyTheme.Tint Teinte37(string nom,DiplomacyTheme.Tint secours){
            var p=drawing;
            if(p==null || string.IsNullOrEmpty(nom) || p.Links==null)return secours;
            int id=nom==L.T("Vous") || nom==Person(p,p.Who)?p.Who:-1;
            foreach(var lien in p.Links){
                if(lien.Empire==p.Who || !Introduced(lien.Empire) || Person(p,lien.Empire)!=nom)continue;
                if(id>=0)return secours;
                id=lien.Empire;
            }
            if(id<0)return secours;
            var e=ResolveEmblem(p,id);
            if(!e.Valid || e.Primary.a<.3f)return secours;
            Color32 rgb=e.Primary;
            return Tip16.Contraste37(rgb.r,rgb.g,rgb.b);
        }
        void Identifier37(string texte){
            Premier37=Teinte37(Tip16.Nom37(texte,true),Bleu37);
            Secondaire37=Teinte37(Tip16.Nom37(texte,false),Ambre37);
        }
    }
}
