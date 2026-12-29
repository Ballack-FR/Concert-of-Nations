using System;
using System.Collections.Generic;
using Amplitude.Mercury.UI;
using Amplitude.Mercury.UI.Helpers;
using Amplitude.Mercury.UI.Tooltips;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Layouts;
using Amplitude.UI.Renderers;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Concert {
    // UIHierarchyManager notifie les contrôles après la mise à jour des ancres.
    // Aucune surveillance par image ni interception de la résolution du jeu.
    sealed class LobbyResize114 : MonoBehaviour,IUIResolutionDependent {
        internal Action Changed;
        public void OnResolutionChanged(float oldWidth,float oldHeight,float newWidth,float newHeight){
            Changed?.Invoke();
        }
    }

    public sealed partial class Plugin {
        sealed class LobbyTab110 {
            GameObject copy;
            LobbyResize114 resize;
            UIToggle toggle;
            UITransform content,menu,icons,reference;
            bool separate;
            UILabel heading,detail;
            UITooltip tooltip;
            readonly TitleAndDescription description=new TitleAndDescription();
            UILayout layout;
            readonly List<UILayout> manual=new List<UILayout>();
            void HoldLayout(Transform parent){
                if(parent==null)return;
                var owner=parent.GetComponent<UILayout>();
                if(owner==null || !owner.isActiveAndEnabled || !owner.AutoArrange || manual.Contains(owner))return;
                manual.Add(owner);
                owner.AutoArrange=false;
            }
            UITable1D table;
            readonly List<Row> preceding=new List<Row>(),following=new List<Row>();
            float shift,spacing;

            internal UIToggle Create(LobbyScreen screen){
                var maps=PartOf<UIToggle>(screen,"mapsTabToggle");
                var dlc=PartOf<UIToggle>(screen,"dlcTabToggle");
                if(maps==null)throw new InvalidOperationException("Bouton Cartes absent");
                if(dlc==null)throw new InvalidOperationException("Bouton Contenu absent");
                if(toggle!=null)return toggle;
                if(copy!=null)Dispose();
                var parent=maps.transform.parent;
                if(parent==null)throw new InvalidOperationException("Parent de Cartes absent");
                var model=maps.UITransform??maps.GetComponent<UITransform>();
                if(model==null)throw new InvalidOperationException("Transform de Cartes absent");
                reference=model;
                // Contenu peut être dans un bloc avec ses pictogrammes. Insérer
                // au niveau de Cartes, juste avant le bloc, jamais dans le bloc.
                var block=dlc.transform;
                while(block.parent!=null && block.parent!=parent)block=block.parent;
                separate=block.parent!=parent;
                content=separate?null:block.GetComponent<UITransform>();
                if(content==null){
                    content=dlc.UITransform??dlc.GetComponent<UITransform>();
                    separate=true;
                }
                if(content==null)throw new InvalidOperationException("Transform de Contenu absent");
                var button=PartOf<UIButton>(screen,"mainMenuButton");
                menu=button==null?null:button.GetComponent<UITransform>();
                icons=PartOf<UITransform>(screen,"dlcItemsGroup");
                layout=parent.GetComponent<UILayout>();
                try{
                    if(separate || layout==null || !layout.isActiveAndEnabled || model.IgnoreLayout || content.IgnoreLayout){
                        if(separate){
                            // Les deux colonnes n'ont pas de table commune. Ne pas
                            // laisser AutoArrange écraser le décalage après Layout.
                            HoldLayout(parent);
                            HoldLayout(content.transform.parent);
                        }
                        layout=null;
                        Measure(screen,parent);
                    }else if(layout is UITable1D list && list.Direction==Direction.TopToBottom && !list.EvenlySpaced){
                        table=list;
                        spacing=list.Spacing;
                    }
                    copy=Object.Instantiate(maps.gameObject,parent);
                    copy.name="Concert_LobbyTab";
                    copy.transform.SetSiblingIndex(separate?maps.transform.GetSiblingIndex()+1:block.GetSiblingIndex());
                    copy.SetActive(true);
                    toggle=copy.GetComponent<UIToggle>();
                    toggle.LoadIfNecessary();
                    if(!toggle.Loaded || toggle.UITransform==null)throw new InvalidOperationException("Commande Concert indisponible");
                    toggle.State=false;
                    toggle.ClickDoesntSwitchOff=true;
                    toggle.UITransform.InteractiveSelf=true;
                    toggle.UITransform.VisibleSelf=true;

                    // L'ordre des deux libellés de Cartes peut varier.
                    var source=maps.GetComponentsInChildren<UILabel>(true);
                    var labels=copy.GetComponentsInChildren<UILabel>(true);
                    int index=Array.IndexOf(source,PartOf<UILabel>(screen,"selectedMapLabel"));
                    if(index<0 || labels.Length!=source.Length || labels.Length<2)
                        throw new InvalidOperationException("Titres de la rubrique Cartes absents");
                    detail=labels[index];
                    heading=labels[index==0?1:0];
                    detail.LoadIfNecessary();
                    heading.LoadIfNecessary();
                    if(detail.UITransform!=null)detail.UITransform.VisibleSelf=true;
                    var tips=copy.GetComponentsInChildren<UITooltip>(true);
                    if(tips.Length>0){
                        int id=Array.IndexOf(maps.GetComponentsInChildren<UITooltip>(true),PartOf<UITooltip>(screen,"mapsTabToggleTooltip"));
                        tooltip=tips[id>=0 && id<tips.Length?id:0];
                        foreach(var tip in tips)if(tip!=tooltip)tip.enabled=false;
                    }else tooltip=copy.AddComponent<UITooltip>();
                    tooltip.LoadIfNecessary();
                    if(layout==null){
                        var ui=toggle.UITransform;
                        if(separate)ui.IgnoreLayout=true;
                        ui.TopAnchor=ui.TopAnchor.SetAttach(false);
                        ui.BottomAnchor=ui.BottomAnchor.SetAttach(false);
                        ui.PivotYAnchor=ui.PivotYAnchor.SetAttach(false);
                    }
                    Layout();
                    resize=copy.AddComponent<LobbyResize114>();
                    resize.Changed=()=>{
                        if(toggle==null || !toggle.Loaded)return;
                        try{
                            if(table!=null)table.Spacing=spacing;
                            Layout();
                        }catch(Exception){
                            // Laisser le salon traiter une hiérarchie en transition
                            // dans son rappel habituel, sans bloquer les autres vues.
                            if(screen!=null)screen.Dirtyfy();
                        }
                    };
                    return toggle;
                }catch{Dispose();throw;}
            }

            internal void Title(string text,string summary,string hint){
                if(heading.Text!=text)heading.Text=text;
                if(detail.Text!=summary)detail.Text=summary;
                if(tooltip.Target==description && description.Title==text && description.Description==hint)return;
                description.Title=text;
                description.Description=hint;
                tooltip.Bind(TooltipUtils.TitleAndDescription,description,null);
            }

            // Mesurer avant insertion. Un autre mod peut déjà se trouver entre
            // Cartes et Contenu. Garder absolument fixe le retour au menu.
            void Measure(LobbyScreen screen,Transform parent){
                float slot=content.GlobalRect.yMin;
                foreach(var item in PartOf<IUIToggle[]>(screen,"leftTabToggles")){
                    var other=item as UIToggle;
                    if(other==null || (!separate && other.transform.parent!=parent) || other.UITransform==null)continue;
                    var ui=other.UITransform;
                    if(ui==content || HoldsMenu(ui))continue;
                    if(ui.GlobalRect.yMin>=slot-.5f)continue;
                    preceding.Add(new Row(ui));
                }
                preceding.Sort((a,b)=>a.Top.CompareTo(b.Top));
                if(separate){
                    following.Add(new Row(content));
                    if(icons!=null && !icons.transform.IsChildOf(content.transform) && !content.transform.IsChildOf(icons.transform))
                        following.Add(new Row(icons));
                    return;
                }
                for(int i=0;i<parent.childCount;i++){
                    var ui=parent.GetChild(i).GetComponent<UITransform>();
                    if(ui==null || HoldsMenu(ui))continue;
                    if(ui==content || icons!=null && icons.transform.IsChildOf(ui.transform) ||
                        ui.Top>=content.Top-.5f && ui.Right>content.Left && ui.Left<content.Right)
                        following.Add(new Row(ui));
                }
            }
            bool HoldsMenu(UITransform ui)=>menu!=null && menu.transform.IsChildOf(ui.transform);

            // Les ancres basses se décalent en sens inverse. Partir des valeurs
            // initiales évite les décalages cumulatifs au rafraîchissement.
            sealed class Row {
                readonly UITransform ui;
                readonly float top;
                readonly UIBorderAnchor upper,lower;
                readonly UIPivotAnchor pivot;
                float applied;
                internal float Space;
                internal float Top=>ui.GlobalRect.yMin-applied;
                internal float Height=>ui.Height;
                internal bool Visible=>ui!=null && ui.VisibleSelf && ui.gameObject.activeSelf;
                internal Row(UITransform item){
                    ui=item;
                    top=ui.Top;
                    upper=ui.TopAnchor;
                    lower=ui.BottomAnchor;
                    pivot=ui.PivotYAnchor;
                }
                internal void Place(float delta){
                    if(ui==null)return;
                    if(upper.Attach)ui.TopAnchor=upper.SetOffset(upper.Offset+delta);
                    if(lower.Attach)ui.BottomAnchor=lower.SetOffset(lower.Offset-delta);
                    if(pivot.Attach)ui.PivotYAnchor=pivot.SetOffset(pivot.Offset+delta);
                    if(!upper.Attach && !lower.Attach && !pivot.Attach)ui.Top=top+delta;
                    applied=delta;
                }
            }

            float Clearance(){
                if(menu==null || menu.Height<=0 || menu.GlobalRect.yMin<=0)return float.PositiveInfinity;
                float bottom=content.GlobalRect.yMax;
                if(icons!=null && icons.VisibleSelf)bottom=Mathf.Max(bottom,icons.GlobalRect.yMax);
                return menu.GlobalRect.yMin-bottom;
            }

            internal void Layout(){
                if(toggle==null)return;
                if(layout==null)ArrangeColumn();
                else{
                    layout.ArrangeChildren();
                    if(table!=null && Clearance()<12){
                        int gaps=0;
                        var parent=toggle.transform.parent;
                        for(int i=0;i<=toggle.transform.GetSiblingIndex();i++){
                            var child=parent.GetChild(i).GetComponent<UITransform>();
                            if(child!=null && child.VisibleSelf && !child.IgnoreLayout && child.gameObject.activeSelf)gaps++;
                        }
                        if(gaps>0 && table.Spacing>4){
                            table.Spacing=Mathf.Max(4,table.Spacing-(12-Clearance())/gaps);
                            table.ArrangeChildren();
                        }
                    }
                }
                if(Clearance()<3.5f)throw new InvalidOperationException("Hauteur insuffisante avant le retour au menu");
            }

            void ArrangeColumn(){
                var tab=toggle.UITransform;
                // Coordonnées logiques courantes. Un parent ancré en bas peut
                // descendre de 456 unités en 5:4 alors que Cartes reste en haut.
                float origin=reference.GlobalRect.yMin-reference.Top;
                float native=content.GlobalRect.yMin-shift;

                // Récupérer seulement la place nécessaire dans les intervalles
                // libres. Les hauteurs, polices et marges des pictogrammes restent
                // natives. Une rubrique masquée libère aussi son emplacement.
                float room=0,last=0,gap=10;
                bool first=true;
                foreach(var row in preceding){
                    if(!row.Visible)continue;
                    float y=row.Top;
                    if(!first){
                        float margin=y-last;
                        if(margin>=4 && margin<tab.Height)gap=margin;
                        room+=Mathf.Max(0,margin-4);
                    }
                    row.Space=room;
                    last=y+row.Height;
                    first=false;
                }
                // Quand le bloc Contenu suit un autre ancrage, reprendre
                // l'intervalle de la colonne au lieu d'étirer le dernier rang.
                float slot=native;
                if(!first){
                    float margin=native-last;
                    if(margin>=4 && margin<tab.Height)gap=margin;
                    slot=last+gap;
                    room+=gap-4;
                }
                float move=slot+tab.Height+gap-native;
                float need=Mathf.Max(0,12-Clearance()+move-shift);
                float before=room;
                room+=gap-4;
                float fraction=room>0?Mathf.Clamp01(need/room):0;
                foreach(var row in preceding)row.Place(row.Visible?-row.Space*fraction:0);
                tab.Top=slot-origin-before*fraction;
                shift=move-room*fraction;
                foreach(var row in following)row.Place(shift);
            }

            internal void Dispose(){
                if(resize!=null)resize.Changed=null;
                resize=null;
                if(copy!=null){
                    if(tooltip!=null && tooltip.Loaded && tooltip.IsBound)tooltip.Unbind(false);
                    copy.SetActive(false);
                    Object.Destroy(copy);
                }
                foreach(var row in preceding)row.Place(0);
                foreach(var row in following)row.Place(0);
                preceding.Clear();following.Clear();shift=0;
                foreach(var owner in manual)if(owner!=null)owner.AutoArrange=true;
                manual.Clear();
                if(table!=null)table.Spacing=spacing;
                if(layout!=null && layout.isActiveAndEnabled)layout.ArrangeChildren();
                copy=null;toggle=null;content=menu=icons=reference=null;separate=false;layout=null;table=null;
                heading=detail=null;tooltip=null;
            }
        }
    }
}
