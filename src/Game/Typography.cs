using System;
using System.Collections.Generic;
using System.Linq;
using Amplitude.Graphics.Text;
using UnityEngine;
namespace Concert {
    // Use the active game font assets. Nothing is installed, persisted or exported.
    sealed class GameFace {
        struct Letter {
            public float Advance,X,BearingY,W,H;
            public Rect Uv;
        }
        readonly Dictionary<char,Letter> letters=new Dictionary<char,Letter>();
        readonly Texture2D texture;
        const int Em=36;
        // Caractères propres aux guides et aux phrases hors catalogue de la langue active.
        internal static string Complement138=>
            L.Code=="ko-KR"? "것겨골꺼낸냅년놓눠닌닥됐둔둡떻똑란례멈밀볼봅붙빈삼얻옮왕울웃잠짓첩춥춰친칠캘혀흉" :
            L.Code=="zh-CN"? "乱二五仓传兵升叛吗告唯四址培堂够它巡座很挂授晋暴曝歉王环础种秘积粮纵聚舍落虑访谍贴赁赋途速逻邻钩问阻露非音顺题齐" :
            L.Code=="zh-TW"? "亂二五佇倉光兵升叛告唯問嗎四址堂夠它客巡座很慮捨授掛早晉普暴曝樣歉王環礎秘種積糧縱聚落訪諜讓象貼賃賦途速邏鄰鉤阻露非音順題齊" :
            "";
        internal readonly bool Wide;
        public readonly string Name;
        public GameFace(FontAsset asset,FontAsset latin=null,bool wide=false){
            Wide=wide;
            int Width=wide?2048:1024,Height=wide?1024:L.Code=="ru-RU"?768:512;
            Name=asset.name;
            var original=asset.FreeTypeFont;
            var fallback=latin?.FreeTypeFont;
            if(original==null)throw new InvalidOperationException("Police indisponible");
            var canvas=new Color32[Width*Height];
            for(int i=0;i<canvas.Length;i++)canvas[i]=new Color32(255,255,255,0);
            int x=1,y=1,next=1;
            var extra="ŒœŸ–—’«»…€→−•‹› ŁłİıŞşĞğ";
            var language=(String.Concat(L.Texts)+GameFace.Complement138);
            var symbols=(language+Layout.Caption(language)).Where(c=>c>255 && (wide || c<0x2e80));
            var chars=Enumerable.Range(32,95).Concat(Enumerable.Range(160,96)).Select(n=>(char)n).Concat(extra).Concat(symbols).Distinct();
            foreach(char ch in chars){
                var face=original.IsGlyphDefined(ch)?original:fallback;
                if(face==null || !face.IsGlyphDefined(ch) || ch=='\u202f')continue;
                FreeTypeFont.GlyphPositioningInformation pos;
                if(!face.GetGlyphPositioningInformation(ch,Em,out pos))continue;
                byte[] pixels;uint w,h;
                var cell=new Letter{Advance=pos.Advance,X=pos.BearingX,BearingY=pos.BearingY};
                if(ch!=' ' && ch!='\u00a0' && face.RasterGlyph(ch,Em,out pixels,out w,out h) && pixels!=null){
                    if(x+w+2>=Width){x=1;y=next;}
                    if(y+h+2>Height)throw new InvalidOperationException("Atlas de texte trop petit");
                    for(int j=0;j<h;j++)for(int i=0;i<w;i++)
                        canvas[(y+(int)h-1-j)*Width+x+i]=new Color32(255,255,255,pixels[j*(int)w+i]);
                    cell.Uv=new Rect((float)x/Width,(float)y/Height,(float)w/Width,(float)h/Height);
                    if(ch=='?'){
                        int x0=(int)w,y0=(int)h,x1=-1,y1=-1;
                        for(int j=0;j<h;j++)for(int i=0;i<w;i++)if(pixels[j*(int)w+i]>=80){
                            x0=Math.Min(x0,i);y0=Math.Min(y0,j);x1=Math.Max(x1,i);y1=Math.Max(y1,j);
                        }
                        centreEncre133=new Vector2((x0+x1+1)*.5f,(y0+y1+1)*.5f);
                    }
                    cell.W=w;cell.H=h;x+=(int)w+3;next=Math.Max(next,y+(int)h+3);
                }
                letters[ch]=cell;
            }
            if(!letters.ContainsKey('e') || !letters.ContainsKey(' ') || !wide && !letters.ContainsKey('é'))throw new InvalidOperationException("Accents absents");
            texture=new Texture2D(Width,Height,TextureFormat.RGBA32,false);
            texture.wrapMode=TextureWrapMode.Clamp;texture.filterMode=FilterMode.Bilinear;
            texture.SetPixels32(canvas);texture.Apply(false,true);
        }
        Vector2 centreEncre133;
        internal bool Question133(Rect box,Color color){
            if(texture==null || !letters.TryGetValue('?',out var l) || l.W<=0 || l.H<=0)return false;
            float echelle=Mathf.Min(12f/Em,Mathf.Min(box.width/l.W,box.height/l.H));
            var origine=box.center-centreEncre133*echelle;
            var old=GUI.color;
            try{
                GUI.color=color;
                GUI.DrawTextureWithTexCoords(new Rect(origine.x,origine.y,l.W*echelle,l.H*echelle),texture,l.Uv,true);
            }finally{GUI.color=old;}
            return true;
        }
        internal bool Covers(string text){
            return Layout.FaceText(text,letters.ContainsKey)!=null;
        }
        internal int Coverage(string sample){return sample.Count(letters.ContainsKey);}
        internal void Dispose(){if(texture!=null)UnityEngine.Object.Destroy(texture);}
        float Measure(string s,float tracking){
            float w=0;
            foreach(char c in s){Letter l;if(letters.TryGetValue(c,out l))w+=l.Advance;}
            return w+Math.Max(0,s.Length-1)*tracking;
        }
        internal float WidthOf(string s,float size,float spacing=0){
            float tracking=spacing*Em/size;
            return Layout.CaptionWidth(s,letters.ContainsKey,line=>Measure(line,tracking))*size/Em;
        }
        internal bool Paint(Rect box,string value,Color color,float size,TextAnchor anchor,float spacing=0,float leading=1.20f,float minimum=0){
            if(String.IsNullOrEmpty(value) || Event.current.type!=EventType.Repaint)return true;
            value=Layout.FaceText(value,letters.ContainsKey);
            if(value==null)return false;
            float initial=size,scale,step,track;
            string[] lines;
            if(minimum==0)minimum=Mathf.Min(size,Mathf.Max(Wide?10f:9.6f,size*.78f));
            while(true){
                scale=size/Em;step=size*leading;track=spacing/scale;
                int max=Math.Max(1,Mathf.FloorToInt((box.height+2)/step));
                lines=Layout.Lines(value,(box.width-1)/scale,max,t=>Measure(t,track));
                if(size<=minimum || lines.Length==0 || !lines[lines.Length-1].EndsWith("…",StringComparison.Ordinal)
                    || value.EndsWith("…",StringComparison.Ordinal) && lines.Length==1 && lines[0].Length==value.Length)break;
                size=Mathf.Max(minimum,size-.65f);
                spacing=Mathf.Min(spacing,.35f)*size/initial;
            }
            float baseline=box.center.y-step*lines.Length*.5f+size*.94f;
            float zoom=GUI.matrix.m11;
            Color old=GUI.color;GUI.color=color;
            try{
                foreach(var line in lines){
                    // La fenêtre et ses groupes peuvent démarrer entre deux pixels.
                    // Repartir de la position idéale à chaque ligne, sans cumuler les arrondis.
                    float screenY=GUIUtility.GUIToScreenPoint(new Vector2(0,baseline)).y;
                    var grid=new GlyphLine99(baseline,screenY,zoom,scale);
                    float start=box.x;
                    if(anchor!=TextAnchor.MiddleLeft)start+=(box.width-Measure(line,track)*scale)*(anchor==TextAnchor.MiddleCenter?.5f:1f);
                    foreach(char ch in line){
                        Letter l;
                        if(!letters.TryGetValue(ch,out l))continue;
                        if(l.W>0 && l.H>0){
                            grid.Place(l.BearingY,l.H,out float y,out float h);
                            GUI.DrawTextureWithTexCoords(new Rect(start+scale*l.X,y,scale*l.W,h),texture,l.Uv,true);
                        }
                        start+=scale*l.Advance+spacing;
                    }
                    baseline+=step;
                }
            }finally{GUI.color=old;}
            return true;
        }
    }

    public sealed partial class Plugin {
        GameFace roman,regular,medium,plain,book,capitals,regional;
        // Rubik Regular gives the small tooltip lettering more weight than the desk's Rubik Light.
        GameFace HintFace=>plain??regular;
        Font systemScript;
        static int MatchScript(FontAsset font,string sample){
            try{
                var face=font.FreeTypeFont;
                return face==null?0:sample.Count(c=>face.IsGlyphDefined(c));
            }catch{return 0;}
        }
        // One atlas for the active script. Keep the original game faces where they cover the text.
        // Foreign names not found in the interface vocabulary still have a platform fallback.
        void ScriptSupport(FontAsset[] fonts,FontAsset ordinary){
            if(!L.Cjk)return;
            string sample=L.Code=="ko-KR"?"자금외교협정국가요청회수자원승인정책차관":L.Code=="zh-TW"?"礦產貸款協議開採預算資源外交總額貿易":"矿产贷款协议开采预算资源外交总额贸易";
            var found=fonts.Where(f=>f!=null).Select(f=>new{Font=f,Count=MatchScript(f,sample)})
                .OrderByDescending(x=>x.Count).ThenBy(x=>x.Font.name,StringComparer.Ordinal).FirstOrDefault();
            if(found==null || found.Count==0)return;
            string needed=new string((String.Concat(L.Texts)+GameFace.Complement138).Where(c=>c>=0x2e80).Distinct().ToArray());
            regional=new GameFace(found.Font,ordinary,true);
            Logger.LogInfo("CONCERT GLYPHES • "+L.Code+" • "+regional.Name+" • "+regional.Coverage(needed)+"/"+needed.Length);
        }
        GameFace SelectFace(GameFace desired,string value){
            if(desired!=null && desired.Covers(value))return desired;
            if(regional!=null && regional.Covers(value))return regional;
            if(plain!=null && plain!=desired && plain.Covers(value))return plain;
            if(regular!=null && regular!=desired && regular.Covers(value))return regular;
            return null;
        }
        GUIStyle SystemFont(float size){
            if(textStyle==null){
                textStyle=new GUIStyle(GUI.skin.label){richText=false,wordWrap=true,clipping=TextClipping.Clip,padding=new RectOffset(0,0,0,0)};
                try{
                    string first=L.Code=="ko-KR"?"Malgun Gothic":L.Code=="zh-TW"?"Microsoft JhengHei":L.Code=="zh-CN"?"Microsoft YaHei":"Segoe UI";
                    systemScript=Font.CreateDynamicFontFromOSFont(new[]{first,"Segoe UI","Microsoft YaHei","Microsoft JhengHei","Malgun Gothic","Arial"},18);
                    if(systemScript!=null)textStyle.font=systemScript;
                }catch(Exception e){Logger.LogWarning("CONCERT POLICE • "+e.Message);}
            }
            textStyle.fontStyle=FontStyle.Normal;textStyle.fontSize=Mathf.RoundToInt(size);
            return textStyle;
        }
        float RunWidth(GameFace face,string value,float size,float spacing){
            value=Layout.Label(value);
            return FaceWidth(SelectFace(face,value),value,size,spacing);
        }
        float FaceWidth(GameFace chosen,string value,float size,float spacing){
            if(chosen!=null)return chosen.WidthOf(value,size,spacing);
            return SystemFont(size).CalcSize(new GUIContent(value)).x;
        }
        bool looked;
        void Skin(){
            if(looked)return;
            looked=true;
            try{
                var fonts=Resources.FindObjectsOfTypeAll<FontAsset>();
                Func<string[],FontAsset> pick=keys=>keys.Select(k=>fonts.FirstOrDefault(x=>x!=null &&
                    ((x.name??"")+" "+(x.FilePath??"")).Replace("-","").Replace(" ","").IndexOf(k,StringComparison.OrdinalIgnoreCase)>=0)).FirstOrDefault(x=>x!=null);
                var title=pick(new[]{"CormorantSCBold","CormorantGaramondSemiBold","CormorantInfantBold","CormorantSC"});
                var body=pick(new[]{"RubikLight","RubikRegular","Rubik"});
                var ordinary=pick(new[]{"RubikRegular"});
                var prose=fonts.FirstOrDefault(x=>x!=null && (x.name??"").Replace("-","")=="CormorantGaramondLight")??pick(new[]{"CormorantGaramondRegular","CormorantInfantRegular"});
                var lightCaps=pick(new[]{"CormorantSCLight"});
                var strong=pick(new[]{"RubikMedium","RubikBold"});
                if(body!=null)regular=UseFace(body);
                if(ordinary!=null && ordinary!=body)plain=UseFace(ordinary);
                if(prose!=null)book=UseFace(prose);
                if(lightCaps!=null)capitals=UseFace(lightCaps);
                if(strong!=null && strong!=body)medium=UseFace(strong);
                if(title!=null)roman=UseFace(title);
                try{ScriptSupport(fonts,ordinary??body);}
                catch(Exception e){Logger.LogWarning("CONCERT GLYPHES • "+e.Message);}
                Logger.LogInfo("CONCERT STYLE • "+(roman?.Name??"titre de secours")+" / "+(regular?.Name??"texte de secours")+" / "+(medium?.Name??"gras de secours")+
                    " / "+(plain?.Name??"") + " / "+(book?.Name??"")+" / "+(capitals?.Name??""));
            }catch(Exception e){Logger.LogWarning("Polices natives indisponibles • "+e.Message);}
        }
        GameFace UseFace(FontAsset source){
            try{return new GameFace(source);}
            catch(Exception e){Logger.LogWarning("CONCERT STYLE • "+source.name+" • "+e.Message);return null;}
        }
        void ClearSkin(){
            roman?.Dispose();regular?.Dispose();medium?.Dispose();
            plain?.Dispose();book?.Dispose();capitals?.Dispose();
            regional?.Dispose();regional=null;
            if(systemScript!=null)Destroy(systemScript);
            systemScript=null;textStyle=null;
            roman=regular=medium=plain=book=capitals=null;looked=false;
            ClearDécor();
        }
    }
}
