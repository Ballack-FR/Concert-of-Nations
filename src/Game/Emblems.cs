using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Helpers;
using Amplitude.UI;
using Amplitude.UI.Renderers;
using UnityEngine;
using UiGame=Amplitude.Mercury.Interop.Snapshots;

namespace Concert {
    public sealed partial class Plugin {
        // Seule la surface privée du lot est lue. Deux témoins vérifient son sens
        // et l'encodage du blanc prémultiplié avant le retour vers IMGUI.
        static class Pixels139e {
            internal static bool Temoins(Color32[] v,int w,int h,out bool haut,out bool lin){
                haut=false;lin=false;
                if(v==null || w<8 || h<12 || v.Length!=w*h)return false;
                var a=v[w+1];var b=v[(h-2)*w+1];
                haut=b.a>248;
                var opaque=haut?b:a;
                if(opaque.a<249 || opaque.r<249 || (haut?a:b).a>4)return false;
                var gris=v[(haut?h-2:1)*w+5];
                lin=gris.r>157;
                return Math.Abs(gris.a-128)<=4 && Math.Abs(gris.r-(lin?188:128))<=5;
            }
            internal static byte Canal(byte c,byte a,bool lin){
                if(a==255 || c==0)return c;
                if(a==0)return 0;
                if(!lin)return (byte)Math.Min(255,(255*c+a/2)/a);
                double t=c/255.0;
                t=Math.Min(1.0,(t<=.04045?t/12.92:Math.Pow((t+.055)/1.055,2.4))*255/a);
                return (byte)Math.Round(255*(t<=.0031308?t*12.92:1.055*Math.Pow(t,1.0/2.4)-.055));
            }
            // Deux épreuves transparentes par image. La présence d'un symbole ou
            // d'un cadre ne dépend ni de sa couleur, ni du rayon des ornements.
            internal static bool Lisible(Color32[] v,int w,int h,int x,int y,int n,int pas,bool haut,bool vote){
                int signe=0,cadre=0;
                for(int j=0;j<n;j++){
                    int p=(haut?h-1-y-j:y+j)*w+x;
                    if((j==0 || j==n-1) && (v[p].a>=110 || v[p+n-1].a>=110))return false;
                    if(j==n/2 && v[p+n/2].a<190)return false;
                    for(int i=0;i<n;i++){
                        if(v[p+pas+i].a>=48)signe++;
                        if(!vote && v[p+2*pas+i].a>=48)cadre++;
                    }
                }
                return signe>=Math.Max(2,n/5) && signe<n*n && (vote || (cadre>=n/2 && cadre<n*n));
            }
            internal static Color32[] Lire(Color32[] v,int w,int h,int x,int y,int n,bool haut,bool lin){
                var r=new Color32[n*n];
                for(int j=0;j<n;j++){
                    int ligne=y+n-1-j,source=(haut?h-1-ligne:ligne)*w+x;
                    for(int i=0;i<n;i++){
                        var c=v[source+i];
                        r[j*n+i]=c.a==255?c:new Color32(Canal(c.r,c.a,lin),Canal(c.g,c.a,lin),Canal(c.b,c.a,lin),c.a);
                    }
                }
                return r;
            }
        }
        sealed class Epreuve139e {
            internal int N,X,Y,Pas,Revoir;
            internal bool Incomplet;
            internal bool Vote;
            internal Emblem Portrait;
            internal Texture2D Resultat;
            internal UITexture Fond;
            internal UIAbstractImage Picto,Modele;
            internal bool Identique(Emblem e,int n,bool vote,UIAbstractImage source){
                var p=Portrait;
                return ReferenceEquals(Modele,source) && p.Siege==e.Siege && p.Id==e.Id && Vote==vote && N==n && p.Primary==e.Primary &&
                    p.Symbol==e.Symbol && (vote || p.Rim==e.Rim);
            }
        }
        UIAbstractImage fond139e,signe139e,bord139e,bulletin139e;
        Rect icone139e;
        int lu139e=-1;
        void LireBulletin139e(){
            if(lu139e==Time.frameCount)return;
            lu139e=Time.frameCount;
            bulletin139e=null;
            var panel=PartOf<object>(congressScreen,"civicVotePanel");
            var detail=PartOf<object>(panel,"voteDetail");
            var choix=PartOf<object>(detail,"voteSideSample");
            var modele=PartOf<object>(choix,"empireBlipSample");
            var image=PartOf<UIAbstractImage>(modele,"picto");
            var disque=PartOf<UIComponent>(modele,"backgroundWidget");
            if(image==null || disque==null || image.UITransform==null || disque.UITransform==null)return;
            var b=disque.UITransform.GlobalRect;var r=image.UITransform.GlobalRect;
            if(b.width<=0 || b.height<=0)return;
            var part=new Rect((r.x-b.x)/b.width,(r.y-b.y)/b.height,r.width/b.width,r.height/b.height);
            if(part.width<.4f || part.width>1 || part.height<.4f || part.height>1 ||
               Mathf.Abs(part.center.x-.5f)>.05f || Mathf.Abs(part.center.y-.5f)>.05f)return;
            bulletin139e=image;
            icone139e=part;
        }
        static readonly FieldInfo decoupe139e=typeof(UIImage).GetField("textureSlicingMode",BindingFlags.Instance|BindingFlags.NonPublic);
        // Aucune copie du bouton de diplomatie ou de ses gestionnaires.
        sealed class Atelier139e : UIAbstractRenderRequest {
            readonly Plugin p;
            readonly UITransform hote;
            internal readonly UIRenderingManager Moteur;
            internal readonly List<Epreuve139e> Serie=new List<Epreuve139e>(16);
            internal readonly int Debut=Time.frameCount;
            internal RenderTexture Surface;
            internal bool Fini,Invalide;
            internal int Image;
            internal Atelier139e(Plugin parent,UITransform host,UIRenderingManager manager):base(host){
                p=parent;hote=host;Moteur=manager;
            }
            public override void BindRenderCommands(UIView view){
                try{
                    if(hote==null || Fini || Invalide || view==null || view!=UIHierarchyManager.Instance?.MainFullscreenView)return;
                    int couche=hote.LayerIdentifierGlobally;
                    if(!view.HasLayer(couche) || !view.ShouldBeViewed(hote.GroupIndexGlobally,couche))return;
                    var cmd=new UIRenderCommand(long.MaxValue-139,view,couche,Dessiner,hote);
                    AddRenderCommand(view,ref cmd);
                }catch(Exception ex){Invalide=true;p.ReportEmblem(ex);}
            }
            static bool Calque(UIPrimitiveDrawer d,ref UIAtomId m,UIAbstractImage image,Rect r,UITexture t,Color c){
                var nom=image.Material.Id;
                var uv=image.TextureTransformation;
                var mode=image.BlendType;
                if(image is UIRoundImage cercle){
                    var mat=UIMaterialCollection.ResolveMaterial(UIPrimitiveType.Circle,mode,nom,out var info);
                    if(!mat.Defined || mat.Material==null)return false;
                    d.Circle(ref m,ref r,cercle.FillMode,cercle.StrokeWidth,nom,t,ref uv,ref c,image.Gradient,
                             image.GetMaterialPropertiesAtomId(info),mode);
                }else if(image is UIImage picto){
                    if(Amplitude.StaticString.IsNullOrEmpty(nom))nom=UIMaterialCollection.DefaultMaterialNameId;
                    var mat=UIMaterialCollection.ResolveMaterial(UIPrimitiveType.Rect,mode,nom,out var info);
                    if(!mat.Defined || mat.Material==null)return false;
                    var donnees=new UIPrimitiveRectData{
                        Position=r,Texcoords=t.Coordinates,Color=c,TexTransform=uv,TransformId=m.Index,
                        TexSlicingSize=picto.TextureSlicingSize,TexSlicingUvs=picto.TextureSlicingUvs,
                        GradientId=image.Gradient==null?-1:image.Gradient.GetAtomId().Index,
                        StrokeWidth=picto.FillMode==FillMode.Fill?-1:picto.StrokeWidth,
                        MaterialPropertyOverridesId=image.GetMaterialPropertiesAtomId(info).Index
                    };
                    if(decoupe139e?.GetValue(picto) is UIImage.TextureSlicingModeEnum decoupe)donnees.SetSlicingMode(decoupe);
                    var id=UIAtomContainer<UIPrimitiveRectData>.AllocateTemporary(ref donnees);
                    d.Rect(ref id,t,mat);
                }else return false;
                return true;
            }
            void Graver(UIPrimitiveDrawer d,ref UIAtomId m,Epreuve139e item){
                var e=item.Portrait;
                var r=new Rect(item.X,item.Y,item.N,item.N);
                var preuve=r;preuve.x+=item.Pas;
                if(item.Vote){
                    var uv=AffineTransform2d.Identity;
                    d.Circle(ref m,ref r,FillMode.Fill,-1,UIMaterialCollection.DefaultMaterialNameId,UITexture.White,
                             ref uv,ref e.Primary,null,null,UIBlendType.Standard);
                    var marque=Within(r,e.Center);
                    var controle=Within(preuve,e.Center);
                    var blanc=Color.white;
                    if(item.Picto!=null){
                        item.Incomplet=!Calque(d,ref m,item.Picto,marque,e.Symbol,blanc) ||
                            !Calque(d,ref m,item.Picto,controle,e.Symbol,blanc);
                    }else{
                        d.Rect(ref m,ref marque,e.Symbol,ref blanc);
                        d.Rect(ref m,ref controle,e.Symbol,ref blanc);
                    }
                    return;
                }
                var cadre=preuve;cadre.x+=item.Pas;
                item.Incomplet=!Calque(d,ref m,e.Ground,Within(r,e.Disk),item.Fond,e.Primary) ||
                    !Calque(d,ref m,e.Mark,Within(r,e.Center),e.Symbol,e.Mark.Color) ||
                    !Calque(d,ref m,e.Border,r,e.Rim,e.Border.Color) ||
                    !Calque(d,ref m,e.Mark,Within(preuve,e.Center),e.Symbol,e.Mark.Color) ||
                    !Calque(d,ref m,e.Border,cadre,e.Rim,e.Border.Color);
            }
            void Dessiner(UIPrimitiveDrawer d){
                if(Fini || Invalide || Serie.Count==0 || d.CurrentOffsetScreenStackSize!=0)return;
                try{
                    int pas=Serie.Max(t=>t.N)+4;
                    int w=Math.Min(4,Serie.Count)*3*pas,h=((Serie.Count+3)/4)*pas+8;
                    var rw=d.View.ColorSpace==ColorSpace.Linear?RenderTextureReadWrite.sRGB:RenderTextureReadWrite.Linear;
                    Surface=new RenderTexture(w,h,0,RenderTextureFormat.ARGB32,rw);
                    if(!Surface.Create()){Invalide=true;return;}
                    UIPrimitiveDrawer.FillProjectionMatrixForOffscreenRender(0,w,0,h,out var proj,out var inv);
                    var identite=Matrix4x4.identity;
                    var m=UIAtomContainer<Matrix4x4>.AllocateTemporary(ref identite);
                    d.BeginCommandSubmission();
                    try{
                        d.StartOffscreenRenderPass(Surface,ref proj,ref inv,true,Color.clear);
                        d.EndCommandSubmission();
                        var r=new Rect(0,0,4,4);
                        var blanc=Color.white;
                        d.Rect(ref m,ref r,UITexture.White,ref blanc);
                        r.x=4;blanc.a=.5f;
                        d.Rect(ref m,ref r,UITexture.White,ref blanc);
                        for(int i=0;i<Serie.Count;i++){
                            var item=Serie[i];
                            item.Pas=pas;item.X=2+(i%4)*3*pas;item.Y=6+(i/4)*pas;
                            try{Graver(d,ref m,item);}
                            catch(Exception ex){item.Incomplet=true;p.ReportEmblem(ex);}
                        }
                    }finally{
                        if(d.CurrentOffsetScreenStackSize>0){
                            try{d.BeginCommandSubmission();}
                            finally{d.CloseOffscreenRenderPass();d.EndCommandSubmission();}
                        }
                    }
                    Image=Time.frameCount;
                    Fini=true;
                }catch(Exception ex){Invalide=true;p.ReportEmblem(ex);}
            }
        }
        Atelier139e atelier139e;
        int siege139e=-1,revision139e,generation139e,echecs139e,attente139e;
        bool annonce139e;
        readonly List<Epreuve139e> dessins139e=new List<Epreuve139e>();
        static bool Charge139e(ref UITexture t,bool fond=false){
            if(!t.IsDefined)return false;
            t.RequestAsset();
            var asset=t.GetAsset();
            return asset!=null && t.Loaded && (fond || (t!=UITexture.White && asset!=Texture2D.whiteTexture));
        }
        static bool Compatible139e(UIAbstractImage image)=>image!=null && (image is UIImage || image is UIRoundImage);
        bool Tirage139e(Emblem e,Rect rect,bool vote){
            if(!ready || !e.Valid || e.Siege<0)return false;
            try{
                var moteur=UIRenderingManager.Instance;
                if(moteur==null)return false;
                int gen=System.Threading.Volatile.Read(ref generation);
                if(siege139e!=e.Siege || revision139e!=moteur.CurrentTextureRevision || generation139e!=gen){
                    Vider139e();
                    siege139e=e.Siege;revision139e=moteur.CurrentTextureRevision;generation139e=gen;
                }
                rect=Caler139c(rect);
                int n=Mathf.RoundToInt(rect.width*Mathf.Abs(GUI.matrix.m00));
                if(n<8 || n>128 || Mathf.Abs(rect.width-rect.height)>1)return false;
                if(vote)LireBulletin139e();
                bool lois=!vote && Compatible139e(fond139e) && Compatible139e(signe139e) && Compatible139e(bord139e);
                var source=vote?bulletin139e:lois?signe139e:e.Mark;
                for(int i=dessins139e.Count-1;i>=0;i--){
                    var im=dessins139e[i];
                    if(!im.Identique(e,n,vote,source))continue;
                    if(im.Resultat==null){
                        if(Time.frameCount<im.Revoir)return false;
                        dessins139e.RemoveAt(i);break;
                    }
                    var sauvegarde=GUI.color;
                    try{GUI.color=Color.white;GUI.DrawTexture(rect,im.Resultat);}
                    finally{GUI.color=sauvegarde;}
                    return true;
                }
                if(Time.frameCount<attente139e || !Charge139e(ref e.Symbol))return false;
                UITexture fond=UITexture.White;
                UIAbstractImage modele=null;
                if(vote){
                    e.Center=new Rect(.145f,.145f,.71f,.71f);
                    if(Compatible139e(bulletin139e)){
                        modele=bulletin139e;
                        e.Center=icone139e;
                    }
                }else{
                    if(lois){
                        e.Ground=fond139e;e.Mark=signe139e;e.Border=bord139e;
                        e.Center=marqueLois132;e.Disk=fondLois132;
                    }
                    if(!Compatible139e(e.Ground) || !Compatible139e(e.Mark) || !Compatible139e(e.Border) ||
                       !Charge139e(ref e.Rim) || e.Mark.Color.a<=0 || e.Border.Color.a<=0)return false;
                    if(e.Ground.TextureRef.IsDefined)fond=e.Ground.TextureRef;
                    if(!Charge139e(ref fond,true))return false;
                }
                if(atelier139e==null){
                    var host=inPane98 && congressScreen!=null?congressScreen.UITransform:
                        NativeDraw && nativeFrame.Root!=null?nativeFrame.Root:
                        banner!=null?banner.UITransform:pauseMenu!=null?pauseMenu.UITransform:null;
                    if(host==null)return false;
                    atelier139e=new Atelier139e(this,host,moteur);
                    moteur.AddRenderRequest(atelier139e);
                }
                var a=atelier139e;
                if(!a.Invalide && !a.Fini && a.Serie.Count<16 && !a.Serie.Any(im=>im.Identique(e,n,vote,source)))
                    a.Serie.Add(new Epreuve139e{N=n,Portrait=e,Vote=vote,Fond=fond,Picto=modele,Modele=source});
            }catch(Exception ex){ReportEmblem(ex);}
            return false;
        }
        bool Recevoir139e(Atelier139e a){
            var bloc=a.Surface;
            if(bloc==null || !bloc.IsCreated())return false;
            var avant=RenderTexture.active;
            Texture2D lecture=null;
            Color32[] v;
            try{
                RenderTexture.active=bloc;
                lecture=new Texture2D(bloc.width,bloc.height,TextureFormat.RGBA32,false,!bloc.sRGB);
                lecture.ReadPixels(new Rect(0,0,bloc.width,bloc.height),0,0,false);
                v=lecture.GetPixels32();
            }finally{
                RenderTexture.active=avant;
                if(lecture!=null)Destroy(lecture);
            }
            if(!Pixels139e.Temoins(v,bloc.width,bloc.height,out var haut,out var lin))return false;
            int recus=0;
            foreach(var im in a.Serie){
                int n=im.N;
                try{
                    if(!im.Incomplet && Pixels139e.Lisible(v,bloc.width,bloc.height,im.X,im.Y,n,im.Pas,haut,im.Vote)){
                        var c=Pixels139e.Lire(v,bloc.width,bloc.height,im.X,im.Y,n,haut,lin);
                        var tex=new Texture2D(n,n,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                        try{tex.SetPixels32(c);tex.Apply(false,true);im.Resultat=tex;recus++;}
                        finally{if(im.Resultat==null)Destroy(tex);}
                    }
                }catch(Exception ex){ReportEmblem(ex);}
                // Une image manquante ne suspend ni ses voisines, ni un autre format.
                if(im.Resultat==null)im.Revoir=Time.frameCount+180;
                if(dessins139e.Count>=128){
                    if(dessins139e[0].Resultat!=null)Destroy(dessins139e[0].Resultat);
                    dessins139e.RemoveAt(0);
                }
                dessins139e.Add(im);
            }
            if(!annonce139e || (recus<a.Serie.Count && Time.frameCount>=trace139f)){
                annonce139e=true;trace139f=Time.frameCount+600;
                Logger.LogInfo("CONCERT portraits "+recus+"/"+a.Serie.Count+" calques incomplets "+a.Serie.Count(t=>t.Incomplet));
            }
            return true;
        }
        int trace139f;
        void Retirer139e(){
            var a=atelier139e;atelier139e=null;
            if(a==null)return;
            a.Invalide=true;
            try{if(a.Moteur!=null)a.Moteur.RemoveRenderRequest(a);}
            catch(Exception ex){ReportEmblem(ex);}
            finally{if(a.Surface!=null){a.Surface.Release();Destroy(a.Surface);}}
        }
        void Entretien139e(){
            var a=atelier139e;
            if(a==null)return;
            if(!ready || a.Moteur==null || a.Moteur!=UIRenderingManager.Instance || revision139e!=a.Moteur.CurrentTextureRevision || generation139e!=System.Threading.Volatile.Read(ref generation)){
                Vider139e();return;
            }
            if(!a.Invalide && (a.Fini?Time.frameCount<=a.Image:Time.frameCount-a.Debut<8))return;
            try{
                if(!a.Invalide && a.Fini && Recevoir139e(a)){
                    echecs139e=attente139e=0;return;
                }
            }catch(Exception ex){ReportEmblem(ex);}
            finally{Retirer139e();}
            echecs139e=Math.Min(3,echecs139e+1);
            attente139e=Time.frameCount+60*echecs139e;
            if(echecs139e==1)Logger.LogWarning("CONCERT surface indisponible");
        }
        void Vider139e(){
            Retirer139e();
            foreach(var im in dessins139e)if(im.Resultat!=null)Destroy(im.Resultat);
            dessins139e.Clear();
            attente139e=echecs139e=0;siege139e=-1;
        }

        // Only the three passive layers of the diplomatic portrait are used. The
        // live button, camera link, notifications and their listeners stay in the HUD.
        static readonly FieldInfo portraitItems=typeof(DiplomaticBanner).GetField("itemsPerEmpireIndex",BindingFlags.Instance|BindingFlags.NonPublic),
            portraitSample=typeof(DiplomaticBanner).GetField("itemSample",BindingFlags.Instance|BindingFlags.NonPublic),
            portraitGround=typeof(DiplomaticPortrait).GetField("background",BindingFlags.Instance|BindingFlags.NonPublic),
            portraitMark=typeof(DiplomaticPortrait).GetField("picto",BindingFlags.Instance|BindingFlags.NonPublic),
            portraitBorder=typeof(DiplomaticPortrait).GetField("frame",BindingFlags.Instance|BindingFlags.NonPublic),
            portraitData=typeof(ResourceDepositPin).Assembly.GetType("Amplitude.Mercury.UI.Utils")?.GetField("DataUtils",BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public);

        struct Emblem {
            internal int Id,Siege;
            internal UIAbstractImage Ground,Mark,Border;
            internal UITexture Symbol,Rim;
            internal Color Primary;
            internal Rect Disk,Center;
            internal bool Valid=>Symbol.IsDefined && Symbol!=UITexture.White;
            internal Color Ink=>Mark!=null && Mark.Color.a>.3f?Mark.Color:(Color)new Color32(231,190,126,255);
            internal Color Tint=>Border!=null && Border.Color.a>.3f?Border.Color:Color.white;
        }

        // Measurements are relative to the frame, unaffected by screen/UI scaling.
        static Rect RelativeImage(UIAbstractImage item,UIAbstractImage frame,float fallback){
            if(item!=null && frame!=null && item.UITransform!=null && frame.UITransform!=null){
                var r=item.UITransform.GlobalRect;var b=frame.UITransform.GlobalRect;
                if(b.width>0 && b.height>0){
                    var part=new Rect((r.x-b.x)/b.width,(r.y-b.y)/b.height,r.width/b.width,r.height/b.height);
                    if(part.width>=.26f && part.width<=1.05f && part.height>=.26f && part.height<=1.05f &&
                       Mathf.Abs(part.center.x-.5f)<.12f && Mathf.Abs(part.center.y-.5f)<.12f)return part;
                }
            }
            return new Rect((1-fallback)/2,(1-fallback)/2,fallback,fallback);
        }
        static Rect Within(Rect r,Rect part)=>new Rect(r.x+r.width*part.x,r.y+r.height*part.y,r.width*part.width,r.height*part.height);
        // InternationalScreen_MemberItem uses DiplomaticPortrait.Refresh.
        // The frame describes the relation shown to this seat, not the culture.
        static UITexture PortraitRim100(int seat,int id){
            var data=portraitData?.GetValue(null) as DataUtils;
            UIMapper mapper;
            if(id==seat)mapper=data?.UIMappers?.NeutralEmpire;
            else{
                var relations=UiGame.DiplomaticSnapshot?.PresentationData?.LocalEmpireDiplomaticSummary.RelationSummaries;
                if(relations==null || id<0 || id>=relations.Length || relations[id].OwnerEmpireIndex!=seat ||
                    relations[id].OtherEmpireIndex!=id)return UITexture.None;
                mapper=data?.EnumUIMappers?.GetEnumUIMapper(relations[id].FeedbackedStateType);
            }
            return mapper==null?UITexture.None:mapper.GetImage(DataUtils.ImageSize.DiplomaticPortraitFrame);
        }
        bool emblemWarning;
        void ReportEmblem(Exception e){
            if(emblemWarning)return;
            emblemWarning=true;
            Logger.LogWarning("CONCERT EMBLÈMES • "+e);
        }
        Emblem ResolveEmblem(Panel p,int id){
            try{
                var game=UiGame.GameSnapshot?.PresentationData;
                if(game==null || game.EmpireInfo==null || !EmpireLabels.Visible(p,game.LocalEmpireInfo.EmpireIndex,id,game.EmpireInfo.Length,Introduced) ||
                    game.EmpireInfo[id].EmpireIndex!=id || game.EmpireInfo[p.Who].EmpireIndex!=p.Who)return default;
                var helper=infoHelper?.GetValue(null) as GameUtils;
                if(helper==null)return default;
                // This is the same lookup as DiplomaticPortrait.Bind. Neither the
                // current culture nor the order of the horizontal strip is an ID.
                var visual=new Emblem{Id=id,Siege=p.Who,Primary=helper.GetEmpireColor(id,EmpireColor.Primary,false),
                    Symbol=helper.GetEmpireIcon(id,0,false)};
                if(!visual.Valid)return default;
                var items=banner==null?null:portraitItems?.GetValue(banner) as DiplomaticPortrait[];
                var portrait=items!=null && id<items.Length?items[id]:null;
                bool bound=portrait!=null && portrait.EmpireIndex==id;
                if(!bound)portrait=banner==null?null:portraitSample?.GetValue(banner) as DiplomaticPortrait;
                if(portrait!=null){
                    visual.Ground=portraitGround?.GetValue(portrait) as UIAbstractImage;
                    visual.Mark=portraitMark?.GetValue(portrait) as UIAbstractImage;
                    visual.Border=portraitBorder?.GetValue(portrait) as UIAbstractImage;
                    if(bound && visual.Border!=null && visual.Border.enabled)visual.Rim=visual.Border.TextureRef;
                }
                try{
                    var frame=PortraitRim100(p.Who,id);
                    if(frame.IsDefined)visual.Rim=frame;
                }catch(Exception ex){ReportEmblem(ex);} // Keep the bound portrait and icon.
                visual.Disk=RelativeImage(visual.Ground,visual.Border,.81f);
                visual.Center=RelativeImage(visual.Mark,visual.Border,.52f);
                return visual;
            }catch(Exception e){ReportEmblem(e);return default;}
        }

        sealed partial class NativeFrame {
            internal sealed class Medallion {
                readonly UITransform area;
                readonly UIAbstractImage ground,mark,border;
                internal Medallion(UITransform host,int slot,Emblem sample){
                    area=Layer(host,"Concert_Embleme_"+slot);
                    area.VisibleSelf=false;area.InteractiveSelf=false;
                    try{
                        ground=Image("Fond",sample.Ground,true);
                        mark=Image("Symbole",sample.Mark,false);
                        border=Image("Couronne",sample.Border,false);
                    }catch{area.gameObject.SetActive(false);UnityEngine.Object.Destroy(area.gameObject);throw;}
                }
                UIAbstractImage Image(string name,UIAbstractImage model,bool disk){
                    var layer=Layer(area,"Concert_"+name);
                    // Explicit allow-list. A modded subclass must not install a controller.
                    UIAbstractImage image;
                    if(model is UIRoundImage || (model==null && disk))image=layer.gameObject.AddComponent<UIRoundImage>();
                    else if(model is UISquircleImage)image=layer.gameObject.AddComponent<UISquircleImage>();
                    else image=layer.gameObject.AddComponent<UIImage>();
                    image.LoadIfNecessary();
                    if(model!=null){
                        image.Material=model.Material;
                        image.Gradient=model.Gradient;
                        image.TextureTransformation=model.TextureTransformation;
                        image.AspectRatioOption=model.AspectRatioOption;
                        if(model is UIImage source && image is UIImage dest){
                            dest.FillMode=source.FillMode;
                            dest.TextureSlicingUvs=source.TextureSlicingUvs;
                            dest.TextureSlicingSize=source.TextureSlicingSize;
                        }
                        if(model is UIRoundImage circle && image is UIRoundImage round){
                            round.FillMode=circle.FillMode;round.StrokeWidth=circle.StrokeWidth;
                        }
                        if(model is UISquircleImage a && image is UISquircleImage b){
                            b.Fill=a.Fill;b.StrokeWidth=a.StrokeWidth;
                            b.TopLeftRadius=a.TopLeftRadius;b.TopRightRadius=a.TopRightRadius;
                            b.BottomLeftRadius=a.BottomLeftRadius;b.BottomRightRadius=a.BottomRightRadius;
                        }
                    }
                    return image;
                }
                static void Paint(UIAbstractImage layer,Rect rect,UITexture texture,Color color){
                    SetLocalRect(layer.UITransform,rect);
                    if(layer.TextureRef!=texture)layer.Texture=texture;
                    if(layer.Color!=color)layer.Color=color;
                    Display(layer.UITransform,true);
                }
                internal void Hide()=>Display(area,false);
                internal bool OnScreen(Rect box)=>area!=null && area.VisibleGlobally && Matches(area.GlobalRect,box);
                internal void Show(Rect bounds,Emblem e){
                    SetLocalRect(area,bounds);
                    var box=new Rect(0,0,bounds.width,bounds.height);
                    UITexture texture=UITexture.White;
                    if(e.Ground!=null && e.Ground.TextureRef.IsDefined)texture=e.Ground.TextureRef;
                    Paint(ground,Within(box,e.Disk),texture,e.Primary);
                    var glyph=Within(box,e.Center);
                    Paint(mark,glyph,e.Symbol,e.Ink);
                    if(e.Rim.IsDefined)Paint(border,box,e.Rim,e.Tint);
                    else Display(border.UITransform,false);
                    Display(area,true);
                }
            }
            readonly List<Medallion> medals=new List<Medallion>(12);
            int medalCount;
            bool medalFallback;
            internal int Emblems=>medalCount;
            internal bool PlaceMedal(Rect rect,Emblem e){
                if(medalFallback || medalCount>=24)return false;
                try{
                    if(medalCount==medals.Count)medals.Add(new Medallion(Root,medalCount,e));
                    medals[medalCount].Show(Place(rect.x,rect.y,rect.width,rect.height),e);
                    medalCount++;
                    return true;
                }catch{medalFallback=true;throw;}
            }
            void HideMedals(int first){
                for(int i=first;i<medals.Count;i++)medals[i].Hide();
            }
        }

        // Conservative fallback if the native frame is not ready yet. Resolve the
        // actual atlas region. Never draw the whole texture atlas or a random crest.
        enum Trace139c {Ordinaire,Portrait,Bulletin,BulletinClair}
        sealed class MedalMask100 {
            internal Texture Sheet;
            internal Rect Uv;
            internal bool Glyph; internal Trace139c Style;
            internal Texture2D Mask; internal int Pixels;
        }
        readonly List<MedalMask100> masks100=new List<MedalMask100>();
        bool noMask100;
        void ClearEmblemMasks100(){
            Vider139e();
            foreach(var entry in masks100)if(entry.Mask!=null)Destroy(entry.Mask);
            masks100.Clear();
        }
        Texture2D MedalMask(Texture sheet,Rect uv,bool glyph,Trace139c style,int diametre){
            foreach(var entry in masks100)
                if(entry.Sheet==sheet && entry.Uv==uv && entry.Glyph==glyph && entry.Style==style && entry.Pixels==diametre)return entry.Mask;
            // Read only the validated atlas tile, never the active framebuffer.
            int w=Mathf.Clamp(Mathf.RoundToInt(uv.width*sheet.width),1,192);
            int h=Mathf.Clamp(Mathf.RoundToInt(uv.height*sheet.height),1,192);
            var saved=RenderTexture.active;
            bool srgb=GL.sRGBWrite;
            var tile=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);
            Texture2D mask=null;
            try{
                Graphics.Blit(sheet,tile,uv.size,uv.position);
                RenderTexture.active=tile;
                mask=new Texture2D(w,h,TextureFormat.RGBA32,false);
                mask.ReadPixels(new Rect(0,0,w,h),0,0,false);
                var pixels=mask.GetPixels32();
                if(style==Trace139c.Ordinaire){
                    // Les portraits ordinaires conservent leurs couleurs et leur rendu.
                    for(int i=0;i<pixels.Length;i++){
                        var c=pixels[i];
                        byte l=Emblem100.Light(c.r,c.g,c.b,glyph);
                        pixels[i]=new Color32(l,l,l,Emblem100.Coverage(c.a));
                    }
                }else if(style==Trace139c.Portrait){
                    pixels=Couronne139d.Frapper(pixels,w,h,diametre,glyph);
                    if(w!=diametre || h!=diametre){
                        Destroy(mask);
                        mask=new Texture2D(diametre,diametre,TextureFormat.RGBA32,false);
                    }
                }else Relief139c.Graver(pixels,w,glyph,true,style==Trace139c.BulletinClair);
                mask.SetPixels32(pixels);
                mask.wrapMode=TextureWrapMode.Clamp;
                mask.filterMode=style==Trace139c.Portrait?FilterMode.Point:FilterMode.Bilinear;
                mask.Apply(false,true);
                if(masks100.Count>=80){
                    Destroy(masks100[0].Mask);
                    masks100.RemoveAt(0);
                }
                masks100.Add(new MedalMask100{Sheet=sheet,Uv=uv,Glyph=glyph,Style=style,Pixels=diametre,Mask=mask});
                return mask;
            }catch{if(mask!=null)Destroy(mask);throw;}
            finally{
                RenderTexture.active=saved;
                GL.sRGBWrite=srgb;
                RenderTexture.ReleaseTemporary(tile);
            }
        }
        // Seul le dessin est calé sur les pixels. Ne pas déplacer le survol.
        static Rect Caler139c(Rect cadre){
            float zoom=GUI.matrix.m11;
            if(zoom<=0 || Mathf.Abs(zoom-GUI.matrix.m00)>.001f)return cadre;
            var point=GUIUtility.GUIToScreenPoint(new Vector2(cadre.x,cadre.y));
            cadre.x+=(Mathf.Round(point.x)-point.x)/zoom;
            cadre.y+=(Mathf.Round(point.y)-point.y)/zoom;
            cadre.width=Mathf.Max(1,Mathf.Round(cadre.width*zoom))/zoom;
            cadre.height=Mathf.Max(1,Mathf.Round(cadre.height*zoom))/zoom;
            return cadre;
        }
        bool AtlasPart(UITexture part,Rect rect,bool glyph,Color original,Trace139c style=Trace139c.Ordinaire){
            if(!part.IsDefined)return false;
            part.RequestAsset();
            var asset=part.GetAsset();
            if(asset==null || asset==Texture2D.whiteTexture)return false;
            var size=part.WidthHeight;
            var uv=EmblemAtlas99.UnityUv(ToBox(part.Coordinates),asset.width,asset.height,size.x,size.y);
            if(!uv.Valid)return false;
            var old=GUI.color;
            try{
                Texture2D mask=null;
                if(!noMask100){
                    try{
                        int diametre=0;
                        if(style==Trace139c.Portrait){
                            rect=Caler139c(rect);
                            diametre=Mathf.Clamp(Mathf.RoundToInt(rect.width*Mathf.Abs(GUI.matrix.m00)),6,192);
                        }
                        mask=MedalMask(asset,ToRect(uv),glyph,style,diametre);
                    }
                    catch(Exception ex){noMask100=true;ReportEmblem(ex);}
                }
                if(mask==null){
                    GUI.color=original;
                    GUI.DrawTextureWithTexCoords(rect,asset,ToRect(uv),true);
                }else{
                    GUI.color=style!=Trace139c.Ordinaire?Color.white:(Color)(glyph?new Color32(255,222,157,255):new Color32(236,191,127,255));
                    if(style!=Trace139c.Ordinaire && style!=Trace139c.Portrait)rect=Caler139c(rect);
                    GUI.DrawTexture(rect,mask);
                }
            }
            finally{GUI.color=old;}
            return true;
        }
        bool FallbackMedal(Emblem e,Rect r)=>PortraitLois132(e,r);

        string emblemTip;
        Access.Box tipBox;
        readonly LabelHover labelHover=new LabelHover();
        float tipAnchorX,tipAnchorY;
        bool tipLive;
        string measuredTip,measuredLanguage;
        Tip16.Sheet tipSheet;
        GameFace TipFont(Tip16.Ink ink)=>ink==Tip16.Ink.Title || ink==Tip16.Ink.Section || ink==Tip16.Ink.Strong || ink==Tip16.Ink.Gold?medium??plain??regular:HintFace;
        float TipMeasure(string text,Tip16.Ink ink)=>RunWidth(TipFont(ink),text,Tip16.Size(ink),Tip16.Spacing(ink));

        string PlayerTip(int id){
            string shortName=NameOf(id);
            try{
                var p=drawing;var data=UiGame.GameSnapshot.PresentationData;
                if(!EmpireLabels.Visible(p,data.LocalEmpireInfo.EmpireIndex,id,data.EmpireInfo.Length,Introduced) ||
                    data.EmpireInfo[id].EmpireIndex!=id || data.EmpireInfo[p.Who].EmpireIndex!=p.Who)return shortName;
                var peers=p.Links.Where(x=>Introduced(x.Empire)).Select(x=>x.Empire);
                string name=Dispatches.FullLabel(id,i=>PlayerName(data.EmpireInfo[i]),peers);
                if(id==p.Who)return name==shortName?name:name+"\n"+shortName;
                var link=p.Links.FirstOrDefault(x=>x.Empire==id);
                return link==null?name:name+"\n"+(link.Warning.HasValue?L.F("Dipl01"):Status(link.Relation));
            }catch{return shortName;}
        }
        void PlayerHover(Rect anchor,int id){
            if(Event.current.type==EventType.Repaint && anchor.Contains(Event.current.mousePosition))
                NameTip(anchor,Aides128.Empire(PlayerTip(id)));
        }
        void NameTip(Rect anchor,string caption,bool live=false){
            caption=Layout.Label(caption);
            if(String.IsNullOrEmpty(caption) || Event.current.type!=EventType.Repaint)return;
            if(measuredTip!=caption || measuredLanguage!=L.Code || tipSheet==null){
                tipSheet=Tip16.Arrange(caption,TipMeasure);
                Identifier37(caption);
                measuredTip=caption;measuredLanguage=L.Code;
            }
            if(tipSheet.Rows.Count==0)return;
            var mouse=Event.current.mousePosition;
            tipBox=tipSheet.Place(ToBox(anchor),mouse.x,mouse.y+offsetY-40);
            hintAnchor=anchor;tipAnchorX=anchor.x;tipAnchorY=anchor.y;
            tipLive=live;emblemTip=caption;
        }
        void ShowNameTip(){
            HintLight();
            float opacity=labelHover.Alpha(emblemTip,tipAnchorX,tipAnchorY,Time.frameCount,clock.ElapsedMilliseconds,tipLive);
            if(opacity<=0 || tipSheet==null)return;
            AfficherAide139(tipBox,opacity,false);
        }

        Tip16.Sheet origine139,colonne139,marge139,compacte139;
        Access.Box dessin139,cible139;
        float largeur139,opacite139,echelle139;
        int image139,onglet139,page139,selection139;
        Rect bureau139;
        Panel panneau139;
        string langue139;

        void AfficherAide139(Access.Box proche,float opacite,bool tribune){
            var souris=Event.current.mousePosition;
            var cible=ToBox(hintAnchor);
            if(tipSheet.Longue139 && !tipLive){
                if(origine139!=tipSheet){
                    origine139=tipSheet;largeur139=0;compacte139=null;
                }
                float w=Screen.width/deskScale,h=Screen.height/deskScale;
                if(inPane98){
                    // Les lignes et le bandeau utilisent le repère de la salle. Le corps
                    // ordinaire ajoute la colonne de l'article et son groupe vertical.
                    float x=position.x+(tribune || WideVote115(drawing)?0:room100.Article);
                    float y=position.y+(tribune?0:40);
                    var zone=new Access.Box(15,position.y+AgendaPane98.First+4,w-30,Height-AgendaPane98.First-10);
                    var ancre=new Access.Box(x+cible.X,y+cible.Y,cible.W,cible.H);
                    var fiche=Compacte139();
                    var b=fiche.Bord139(zone,ancre,x+souris.x,y+souris.y);
                    if(b.Valid){RetenirMarge139(fiche,b,opacite,ancre);return;}
                }else if(!viaDiplomacy && !atCongress){
                    var zone=Tip16.Sheet.Marge139(w,h,position.x);
                    if(zone.Valid){
                        float largeur=Math.Min(tipSheet.Width,zone.W);
                        if(largeur139!=largeur){
                            largeur139=largeur;
                            colonne139=largeur<tipSheet.Width?Tip16.Arrange(emblemTip,TipMeasure,largeur):tipSheet;
                        }
                        var b=colonne139.Exterieur139(zone);
                        if(b.Valid){
                            RetenirMarge139(colonne139,b,opacite,new Access.Box(position.x+cible.X,position.y+40+cible.Y,cible.W,cible.H));
                            return;
                        }
                    }
                }
                if(!tribune){
                    var fiche=Compacte139();
                    var b=fiche.Bord139(new Access.Box(16,3,872,519),cible,souris.x,souris.y);
                    if(b.Valid){DrawHintSheet96(fiche,b,opacite);return;}
                }
            }
            if(proche.Valid)DrawHintSheet96(tipSheet,proche,opacite);
        }
        Tip16.Sheet Compacte139(){
            // Dégager les champs du centre même sans marge extérieure. Préférer
            // la fiche large si le retour à la ligne atteint les actions du bas.
            if(tipSheet.Width<=334)return tipSheet;
            if(compacte139==null)compacte139=Tip16.Arrange(emblemTip,TipMeasure,334);
            return compacte139.Coupee139 || compacte139.Height>435?tipSheet:compacte139;
        }
        void RetenirMarge139(Tip16.Sheet fiche,Access.Box cadre,float opacite,Access.Box cible){
            marge139=fiche;dessin139=cadre;opacite139=opacite;cible139=cible;
            panneau139=drawing;image139=Time.frameCount;bureau139=position;echelle139=deskScale;
            onglet139=tab;page139=page;selection139=selected;langue139=L.Code;
        }
        // Uniquement après la sortie de GUI.Window ou des groupes du Congrès.
        // Unity peut rejouer Content après le retour de la fenêtre. Dans ce cas
        // n'accepter qu'une image de retard sur la même cible et la même projection.
        void PeindreMarge139(){
            if(Event.current.type!=EventType.Repaint || marge139==null)return;
            var fiche=marge139;marge139=null;
            int age=Time.frameCount-image139;
            var souris=Event.current.mousePosition;
            if(age<0 || age>1 || !open || !ReferenceEquals(panneau139,drawing) ||
               tab!=onglet139 || page!=page139 || selected!=selection139 || langue139!=L.Code ||
               position!=bureau139 || deskScale!=echelle139 || pageGuide128>=0 ||
               age>0 && !ToRect(cible139).Contains(souris))return;
            DrawHintSheet96(fiche,dessin139,opacite139);
        }

        void DrawHintSheet96(Tip16.Sheet sheet,Access.Box box,float opacity){
            float x=box.X,y=box.Y,w=box.W;
            HintBackground(new Rect(x,y,w,box.H),opacity);
            foreach(var row in sheet.Rows){
                bool title=row.Style==Tip16.Ink.Title,section=row.Style==Tip16.Ink.Section;
                var area=new Rect(x,y+row.Y,w,row.Height);
                if(title){
                    float corner=row.Y==0?4:0;
                    Plate(area,PaintTint(DiplomacyTheme.HintTitle,opacity),corner,corner,0,0);
                    if(crestEdge!=null)Plate(new Rect(x,area.y,w*.39f,row.Height),new Color(0,0,0,opacity),corner,0,0,0,crestEdge);
                }else if(section)Tile(area,PaintTint(DiplomacyTheme.HintBand,opacity),0);
                foreach(var run in row.Runs){
                    var ink=title?DiplomacyTheme.HintHead:section?DiplomacyTheme.HintSub:
                        run.Style==Tip16.Ink.First?Premier37:
                        run.Style==Tip16.Ink.Second?Secondaire37:
                        run.Style==Tip16.Ink.Strong?DiplomacyTheme.HintStrong:
                        run.Style==Tip16.Ink.Gold?DiplomacyTheme.HintGold:DiplomacyTheme.HintText;
                    float size=Tip16.Size(row.Style);
                    var cell=new Rect(x+9+run.X,area.y,Mathf.Min(w-17-run.X,run.Width+2),area.height);
                    if(cell.width<1)continue;
                    Legend(cell,run.Text,TipFont(run.Style),PaintTint(ink,opacity),size,Tip16.Spacing(row.Style),
                        title || section?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,size,1.15f);
                }
            }
        }

        bool ShowMedal(Emblem e,Rect rect){
            if(!e.Valid || Event.current.type!=EventType.Repaint)return false;
            bool placed=false;
            // Les blasons natifs sont sous IMGUI. Sur un fond opaque, reprendre leur atlas au premier plan.
            if(NativeDraw && !SurFond35(rect)){
                var r=rect;r.y+=offsetY;
                try{placed=nativeFrame.PlaceMedal(r,e);}
                catch(Exception ex){ReportEmblem(ex);}
            }
            if(!placed && !FallbackMedal(e,rect))return false;
            PlayerHover(rect,e.Id);
            return true;
        }
        bool Medal(int id,Rect rect)=>Event.current.type==EventType.Repaint && ShowMedal(ResolveEmblem(drawing,id),rect);
    }
}
