using System;
using System.Linq;
using UnityEngine;
using static Concert.LibelleGarantie31;

namespace Concert {
    public sealed partial class Plugin {
        int garantieCible31=-1;
        PositionAppel136 position136;

        // Fond, survol et texte sont peints dans le même calque. Le « ? » est hors cible.
        bool Tuile125(int x,int image,string titre,string aide,bool active,int autre){
            var bandeau=new Rect(x,114,432,58);
            var zone=new Rect(x,114,384,58);
            string cle="accord/"+autre+"/"+image;
            bool changer=Tap(zone,cle,false);
            if(Event.current.type==EventType.Repaint){
                Fond35(bandeau);
                PaintedStrip107(image,zone);
                Tile(bandeau,new Color32(11,28,47,105),0);
                SubTabLight(zone,cle,active,15);
                var encre=active || zone.Contains(Event.current.mousePosition)?Gold:White;
                Icon(image==16?3:1,new Rect(x+16,130,26,26),encre);
                Legend(new Rect(x+54,118,324,49),titre,roman??medium??regular,encre,19,.32f,TextAnchor.MiddleLeft,14);
                Cue(x+396,134,aide);
            }
            return changer && !active;
        }

        void Accords125(Panel p,int autre){
            bool ouvert=garantieCible31==autre;
            bool pacte=Tuile125(20,16,Libelle125.Pacte,Guide128.Aide(Sujet128.Coalition,0,1),!ouvert,autre);
            bool garantie=Tuile125(452,21,Titre,Guide128.Aide(Sujet128.Coalition,2,0),ouvert,autre);
            if(garantie || pacte){
                garantieCible31=garantie?autre:-1;position136=default;
                confirmKey="";GUI.FocusControl(null);
                return;
            }
            if(!ouvert){CoalitionAudience109(p,autre);return;}
            var accord=p.Garanties31.FirstOrDefault(g=>g.Garant==autre || g.Protege==autre);
            bool libre=accord==null && p.Garantissables31.Contains(autre);
            int garant=accord?.Garant??p.Who,protege=accord?.Protege??autre;
            int debut=(accord?.Signature??p.Turn)+1,fin=accord?.Fin??(p.Turn+12);
            var motif=p.Motifs125.TryGetValue(autre,out var cause)?cause:Motif125.Indisponible;
            string raison=Libelle125.Motif(motif);
            if(motif==Motif125.Occupé){
                var autreAccord=p.Garanties31.FirstOrDefault(g=>g.Garant==p.Who);
                if(autreAccord!=null)raison+="    "+L.F("H145",autreAccord.Fin);
            }
            if(Event.current.type==EventType.Repaint){
                var ligne=new Rect(20,174,864,76);
                Tile(ligne,new Color32(23,46,74,130),0);
                TwinName(garant,43,188,350,Libelle125.Garant,false,44);
                TwinName(protege,511,188,350,Beneficiaire33,true,44);
                Icon(3,new Rect(434,194,36,36),Gold);
                Rule(250,20,864);
            }
            string etat=accord==null?Libelle125.Statut:accord.Suspendue?Libelle125.Suspendue:L.F("I037");
            int reste=Math.Max(0,fin-Math.Max(p.Turn,debut)+1);
            string periode=reste==1?L.F("RelOne"):L.F("RelRates",reste);
            if(accord!=null || libre)periode+="    "+L.F("OilRange",debut,fin);
            Text(43,255,353,36,etat,accord?.Suspendue==true?Rust:Gold,17,true);
            Text(399,255,460,36,periode,White,16,true,TextAnchor.MiddleRight);
            if(accord!=null || libre)Help(new Rect(399,255,460,36),Guide128.Aide(Sujet128.Coalition,2,1));
            Text(43,294,816,36,Libelle125.Effet,White,16,true);
            Text(43,330,816,58,Aide34,Quiet,15);
            Rule(390);
            if(accord==null){
                Text(43,393,450,54,libre?Libelle125.Garant+"    "+NameOf(p.Who):raison,libre?White:Gold,15,true);
                if(Button(508,399,350,42,Libelle125.Declarer,true,libre) && libre){
                    SubmitOrder(p,new Order{Action=Act.Garantie31,Other=autre});
                    return;
                }
                Help(new Rect(508,399,350,42),libre?Guide128.Aide(Sujet128.Coalition,2,2):
                    Tip16.Card(Titre,Tip16.Gold(raison),L.F("TooltipTerms16"),Guide128.Livre(Sujet128.Coalition)[2].Details[0]));
            }else if(accord.Suspendue)Text(43,393,815,54,raison,Gold,15,true);
            else{
                Text(43,393,815,54,(garant==p.Who?Libelle125.Garant:Beneficiaire33)+"    "+NameOf(p.Who),Gold,16,true);
            }
            var appels=p.AppelsGarantie31.Where(a=>SupportTabs.Ally(p,a)==autre).ToArray();
            Rule(451);
            if(appels.Length==0){
                position136=default;
                Text(43,456,815,50,L.F("C035"),Quiet,14);
                return;
            }
            int rang=position136.Rang(p,appels),avant=rang;
            if(appels.Length>1)Stepper(43,477,164,appels.Length,ref rang);
            var appel=appels[rang];
            position136=new PositionAppel136(p,appel);
            if(avant!=rang){confirmKey="";GUI.FocusControl(null);return;}
            SingleLine(new Rect(43,452,164,appels.Length>1?25:54),L.F("I047",appel.Id),plain??regular,Gold,13);
            int index=SupportFor(p).CallIndex(appel.Id);
            var zone=new Rect(219,454,639,52);
            if(index>=0 && Tap(zone,"garantie136/"+autre+"/"+appel.Id)){
                var aLire=Dispatches.Mail(p,autre).Where(q=>q.Tab==8 && q.Mode==2 && q.Id==appel.Id).ToArray();
                if(aLire.Length>0){inbox.Sync(p);inbox.ReadVisible(aLire);embassyLight121.Read(p,aLire);}
                var origine=new Return117(false,false,0,autre){Garantie125=true,Position136=position136,Courrier125=return117?.Mail==true?return117:null};
                ChangeSheet();pactMode=2;page=index;supportPick=appel.Id;return117=origine;
                GUI.FocusControl(null);return;
            }
            if(Event.current.type!=EventType.Repaint)return;
            var ligneAppel=new DefenceRow117{Call=appel};
            bool ancien=p.AppelsAnterieurs31.Contains(appel.Id);
            bool repondre=SupportTabs.NeedsReply(p,appel);
            string cible=L.F("BoardAttack117",Mark(appel.Target));
            People(225,ancien?476:454,284,ancien?30:52,cible,White,14,true);
            if(ancien)SingleLine(new Rect(225,452,284,24),Precedente,plain??regular,Gold,13);
            string termes=appel.Pending?L.Expanded(L.F("ReplyDate",appel.Due)):ligneAppel.Terms;
            string statut=ligneAppel.Status;
            if(appel.Pending && appel.Amount>0)statut+="    "+Units(appel.Amount);
            SingleLine(new Rect(521,454,292,26),statut,plain??regular,repondre?Gold:White,14);
            SingleLine(new Rect(521,480,292,26),termes,plain??regular,Quiet,13);
            if(index>=0)Legend(new Rect(824,454,28,52),"›",plain??regular,White,21,0);
            string destination=index>=0?L.T("Ouvrir le dossier"):L.F("I064");
            Help(zone,Tip16.Card(destination,L.F("I047",appel.Id)+"\n"+L.F("BoardAttack117",NameOf(appel.Target))+"\n"+statut+"\n"+termes));
        }
    }
}
