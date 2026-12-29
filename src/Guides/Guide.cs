using System;
using UnityEngine;
namespace Concert {
    sealed class Page128 {
        internal readonly string Titre,Accroche;
        internal readonly string[] Libelles,Details;
        internal Page128(string titre,string accroche,string l1,string d1,string l2,string d2,string l3,string d3){
            Titre=titre;Accroche=accroche;
            Libelles=new[]{l1,l2,l3};Details=new[]{d1,d2,d3};
        }
    }
    enum Sujet128 { Pret,Fonds,Sanctions,Coalition,Gisements,Aeroports,Congres }
    static partial class Guide128 {
        static string T128(params string[] formes)=>formes[Math.Max(0,Array.IndexOf(L.Languages,L.Code))];
        static string langue;
        static Page128[] directs,fonds,sanctions,collectives,coalitions,gisements,aeroports;
        internal static Page128[] Livre(Sujet128 sujet){
            if(langue!=L.Code || directs==null)Pages(false);
            switch(sujet){
                case Sujet128.Sanctions:return sanctions??(sanctions=new[]{Sanctions()});
                case Sujet128.Congres:return collectives??(collectives=new[]{Scrutin(),SortieSanctions()});
                case Sujet128.Coalition:return coalitions??(coalitions=new[]{Coalition(),Soutien(),Garantie()});
                case Sujet128.Gisements:return gisements??(gisements=new[]{Gisement(),Convention(),FinConvention()});
                case Sujet128.Aeroports:return aeroports??(aeroports=new[]{Financer(),Louer(),Transit()});
                default:return sujet==Sujet128.Fonds?fonds:directs;
            }
        }
        internal static string Titre(Sujet128 sujet){
            switch(sujet){
                case Sujet128.Congres:return Livre(sujet)[0].Titre;
                case Sujet128.Sanctions:return L.F("A016");
                case Sujet128.Coalition:return L.F("LbSupport");
                case Sujet128.Gisements:return L.F("LbMines");
                case Sujet128.Aeroports:return Civil126.Titre;
                default:return L.F(sujet==Sujet128.Fonds?"LbFund":"LbCredit");
            }
        }
        internal static string Apercu(Sujet128 sujet,int index){
            var livre=Livre(sujet);
            var active=livre[index];

            return Tip16.Card(Titre(sujet),Tip16.Strong(active.Titre)+"\n"+Aides128.Chiffres(active.Accroche));
        }
        internal static string Aide(Sujet128 sujet,int index,int ligne){
            var f=Livre(sujet)[index];
            return Tip16.Card(f.Titre,Aides128.Chiffres(f.Accroche),f.Libelles[ligne],Aides128.Chiffres(f.Details[ligne])+
                (sujet==Sujet128.Congres && index==0?"\n"+LectureImport139(ligne):""));
        }
        internal static Page128[] Pages(bool institution){
            if(directs==null || langue!=L.Code){
                directs=new[]{IntroPret130(),Retards(),Sortie()};
                fonds=new[]{IntroFonds130(),Comptes130(),Note(),Bareme(),Historique(),RetardsFonds(),SortieFonds(),Voix140()};
                sanctions=collectives=coalitions=gisements=aeroports=null;
                lignes=Noms128();langue=L.Code;
            }
            return institution?fonds:directs;
        }
    }

    public sealed partial class Plugin {
        // Le lecteur garde son propre état. Le formulaire sous la fiche conserve sa sélection.
        int pageGuide128=-1,ongletGuide128,partieGuide128,tourGuide128,siegeGuide128,portraitGuide128;
        Sujet128 sujetGuide128;
        bool congresGuide128;
        int pression130=-1;
        void FermerGuide128(){pageGuide128=pression130=-1;}
        bool LectureActive128(Panel p){
            if(pageGuide128<0)return false;
            if(ongletGuide128==tab && partieGuide128==p.Generation && tourGuide128==p.Turn &&
                siegeGuide128==p.Who && portraitGuide128==Peer109 && congresGuide128==inPane98 &&
                !mailView.Active && answering==null && sideId<=0 && !visit.Waiting &&
                pendingCredit==null && pendingFund119==null)return true;
            FermerGuide128();
            return false;
        }
        void NoteEntete128(Panel p){
            if(Event.current.type!=EventType.Repaint)return;
            var zone=new Rect(660,122,144,41);
            Legend(zone,L.F("LoanRating",p.Rating),plain??regular,Gold,14,.2f,TextAnchor.MiddleRight,12);
            string fiche=Guide128.NotePersonnelle(p);
            Cue(810,134,fiche);
            Help(zone,fiche);
        }
        bool LoupeGuide128(Panel p,bool institution,int debut=0){
            if(visit.Waiting || pendingCredit!=null || pendingFund119!=null || queued!=null)return false;
            bool offre=tab==6 && creditMode==0;
            var zone=offre?new Rect(400,384,34,34):new Rect(837,126,34,34);
            return OuvrirGuide128(p,institution?Sujet128.Fonds:Sujet128.Pret,debut,zone);
        }

        // Les accès diplomatiques restent sur la ligne des rubriques, hors du bandeau de l'action.
        bool AccesGuide128(Panel p){
            if(tab<8 || tab>10 || mailView.Active || answering!=null || sideId>0 ||
                visit.Waiting || pendingCredit!=null || pendingFund119!=null || queued!=null)return false;
            Sujet128 sujet;
            int debut;
            float x=837;
            if(tab==8){
                if(pactMode==3 || !Rules109.Enabled(Modules109.Support))return false;
                sujet=Sujet128.Coalition;
                debut=pactMode==1 || pactMode==2 || reading?.Resolve(p,false)?.IsPactWar==true?1:
                    viaDiplomacy && garantieCible31>=0 && garantieCible31==Peer109?2:0;
                if(FicheVolet32.Rubriques(p,Peer109).Length>2)x=865;
            }else if(tab==9){
                if((atCongress || ruleMode==3) && caseRuling>=0)return false;
                if(atCongress || ruleMode==3)return AccesCongres132(p);
                sujet=Sujet128.Sanctions;
                debut=0;
            }else if(Air31.Page(tab,mineMode)==Air31.Bureau){
                if(suivi126 || projet29 || escale122!=null)return false;
                sujet=Sujet128.Aeroports;
                var accord=archiveId134>0?Array.Find(p.Archives134,a=>a.Id==archiveId134 &&
                    (Peer109<0 || a.Partenaire(p.Who)==Peer109))?.Accord:
                    portId>0?Array.Find(p.AccessDeals,a=>a.Id==portId):null;
                debut=projectId>0 || airPlanning?0:accord!=null?(accord.Start>=0?2:accord.Project>0?0:1):
                    registreCivil39 || portSite!=0?1:0;
            }else{
                sujet=Sujet128.Gisements;
                debut=mineMode==0?(mineChoice!=null || batchReview117?1:0):
                    archives34 || minePane==1?2:1;
            }
            return OuvrirGuide128(p,sujet,debut,new Rect(x,63,34,34));
        }
        bool OuvrirGuide128(Panel p,Sujet128 sujet,int debut,Rect zone){
            string cle="guide128/"+(int)sujet+"/"+debut;
            if(Tap(zone,cle,false,cle)){
                if(!String.IsNullOrEmpty(confirmKey))message="";
                confirmKey="";gesture.Cancel();GUI.FocusControl(null);
                pression130=-1;pageGuide128=debut;sujetGuide128=sujet;ongletGuide128=tab;
                partieGuide128=p.Generation;tourGuide128=p.Turn;siegeGuide128=p.Who;
                portraitGuide128=Peer109;congresGuide128=inPane98;
                return true;
            }
            if(Event.current.type==EventType.Repaint){
                bool survol=zone.Contains(Event.current.mousePosition);
                var cadre=new Rect(zone.x+5,zone.y+5,24,24);
                if(!ShowButton(cadre,"",false,survol,true,survol && PressedHere(zone,cle))){
                    Tile(cadre,Color.white,DiplomacyTheme.ButtonRadius,survol?copper:blue);
                    Tile(cadre,survol?White:Brass,DiplomacyTheme.ButtonRadius,null,.86f);
                }
                Icon(20,new Rect(zone.x+8,zone.y+8,18,18),survol?Gold:White);
                Help(zone,Guide128.Apercu(sujet,debut));
            }
            return false;
        }
        // Coordonnées du cadre relatives au bureau. La tribune peut l'élargir pour un scrutin.
        static readonly Rect Cadre130=new Rect(30,116,844,438);
        static Rect Point130(int i,int nombre)=>new Rect(452+(2*i-nombre+1)*17-16,504,32,34);
        static Rect Fleche130(int sens,int nombre)=>new Rect(452+sens*(17*nombre+34)-17,503,34,36);
        static readonly Rect Retour130=new Rect(44,122,165,36),Croix130=new Rect(827,122,36,36);
        // Une pression doit finir sur la même commande. Un relâchement isolé ne déclenche rien.
        // La légende et le relâchement utilisent la même destination.
        internal static int Destination137(int cible,int courant,int nombre){
            if(cible<2)return -1;
            int dest=cible==2?courant-1:cible==3?courant+1:cible-4;
            return dest>=0 && dest<nombre?dest:-1;
        }
        int Cible130(Vector2 point,int n,int count){
            if(Retour130.Contains(point))return 0;
            if(Croix130.Contains(point))return 1;
            if(count>1){
                if(n>0 && Fleche130(-1,count).Contains(point))return 2;
                if(n+1<count && Fleche130(1,count).Contains(point))return 3;
                for(int i=0;i<count;i++)if(n!=i && Point130(i,count).Contains(point))return 4+i;
            }
            return -1;
        }
        bool FiltrerLecture130(Panel p,float centre){
            var ev=Event.current;
            if(!LectureActive128(p))return false;
            var point=ev.mousePosition-new Vector2(centre,0);
            bool dedans=Cadre130.Contains(point);
            if(ev.type==EventType.MouseDown && !dedans){
                FermerGuide128();
                return false;
            }
            if(ev.type!=EventType.MouseDown && ev.type!=EventType.MouseUp &&
                ev.type!=EventType.MouseDrag && ev.type!=EventType.ScrollWheel && ev.type!=EventType.ContextClick)return false;
            if(!dedans && pression130==-1)return false;
            var cible=Cible130(point,pageGuide128,Guide128.Livre(sujetGuide128).Length);
            if(ev.button==0 && ev.type==EventType.MouseDown){
                gesture.Cancel();
                // Un appui sur le fond doit aussi retenir le relâchement hors cadre.
                pression130=cible<0?-2:cible;
            }else if(ev.button==0 && ev.type==EventType.MouseUp){
                if(cible>=0 && pression130==cible){
                    if(cible<=1)FermerGuide128();
                    else{
                        int dest=Destination137(cible,pageGuide128,Guide128.Livre(sujetGuide128).Length);
                        if(dest>=0)pageGuide128=dest;
                    }
                }
                pression130=-1;
            }
            ev.Use();
            return true;
        }
        void Touche130(Rect r,string glyph,bool hot,bool available=true){
            var carre=new Rect(r.center.x-12,r.center.y-12,24,24);
            Color ink=available?(hot?White:Brass):(Color)new Color32(189,200,215,105);
            Tile(carre,Color.white,3,hot?copper:blue);
            Tile(carre,ink,3,null,1);
            if(glyph=="×")Cross(carre,ink);
            else Legend(carre,glyph,regular,available?White:ink,20,0);
        }
        void LireGuide128(Panel p){
            var sujet=sujetGuide128;
            var livre=Guide128.Livre(sujet);
            int n=pageGuide128;
            var fiche=livre[n];
            var souris=Event.current.mousePosition;
            int cible=Cible130(souris,n,livre.Length);
            if(Cadre130.Contains(souris))overControl=true;
            Tile(new Rect(27,119,850,441),new Color32(5,13,30,125),8);
            Tile(Cadre130,new Color32(29,48,75,255),6);
            Plate(new Rect(31,117,842,47),new Color32(61,79,107,255),5,5,0,0);
            Tile(Cadre130,Brass,6,null,1);
            Touche130(new Rect(44,122,36,36),"‹",cible==0);
            Legend(new Rect(86,122,123,36),L.T("Retour"),plain??regular,cible==0?Gold:White,14,.2f,TextAnchor.MiddleLeft,11);
            Caps(new Rect(212,121,480,38),Guide128.Titre(sujet),Gold,11.4f);
            Touche130(Croix130,"×",cible==1);
            int image=sujet==Sujet128.Aeroports?3:sujet==Sujet128.Gisements?14:
                sujet==Sujet128.Coalition?(n==2?21:n==1?4:16):
                sujet==Sujet128.Sanctions?17:sujet==Sujet128.Congres?7:sujet==Sujet128.Fonds?6:1;
            PaintedStrip107(image,new Rect(31,164,842,72),432);
            Legend(new Rect(55,169,398,60),fiche.Titre,roman??medium??regular,White,21,.35f,TextAnchor.MiddleLeft,16);
            if(sujet==Sujet128.Fonds && n==1)BilanFonds130(p);
            else{
                Legend(new Rect(55,239,794,58),fiche.Accroche,plain??regular,Gold,15,.23f,TextAnchor.MiddleLeft);
                for(int i=0;i<3;i++){
                    int y=301+i*62;
                    Tile(new Rect(55,y,794,1),new Color32(196,208,222,72),0);
                    Legend(new Rect(55,y+2,208,58),fiche.Libelles[i]+(sujet==Sujet128.Congres && n==0 && i>0?"\n"+Guide128.ExempleImport139()+(i==1?"   −34":"   −37\n(34 + 3 = 37)"):""),medium??plain??regular,White,14,.26f,TextAnchor.MiddleLeft);
                    Legend(new Rect(276,y+2,573,58),fiche.Details[i],plain??regular,Quiet,14,.2f,TextAnchor.MiddleLeft);
                }
            }
            Tile(new Rect(55,487,794,1),new Color32(196,208,222,84),0);
            if(livre.Length<2)return;
            Touche130(Fleche130(-1,livre.Length),"‹",cible==2,n>0);
            Touche130(Fleche130(1,livre.Length),"›",cible==3,n+1<livre.Length);
            for(int i=0;i<livre.Length;i++){
                var zone=Point130(i,livre.Length);
                var x=zone.center.x;
                if(n==i)Tile(new Rect(x-8,513,16,16),Brass,8,null,1);
                Tile(new Rect(x-4,517,8,8),n==i?Gold:cible==4+i?White:Quiet,4);
            }
            int destination=Destination137(cible,n,livre.Length);
            if(destination<0){
                for(int i=0;i<livre.Length;i++)
                    if(Point130(i,livre.Length).Contains(souris)){destination=i;break;}
            }
            if(destination>=0){
                // Laisser la flèche libre, y compris avec les huit points du Fonds.
                float largeur=Math.Min(231,Fleche130(-1,livre.Length).x-45-6);
                var zoneTitre=new Rect(destination>n?859-largeur:45,493,largeur,54);
                Legend(zoneTitre,livre[destination].Titre,plain??regular,Gold,13,.1f,TextAnchor.MiddleCenter,11);
            }
        }
    }
}
