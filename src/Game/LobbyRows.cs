using System;
using Amplitude.Mercury.UI;
using Amplitude.UI;
using Amplitude.UI.Interactables;
using Amplitude.UI.Renderers;

namespace Concert {
    public sealed partial class Plugin {
        sealed class LobbyRows110 {
            static readonly bool[] choices={false,true};
            readonly Row[] rows=new Row[Salon110.Flags.Length];
            Action<int,bool> changed;
            object language;

            sealed class Row {
                internal UITransform Root;
                internal UIDropList List;
                internal UILabel Title;
                internal UITooltip Tooltip;
                internal string Caption,Hint;
                internal Modules109 Option;

                internal void Paint(UITransform item,object value){
                    string state=L.F((bool)value?"LbYes":"LbNo");
                    if(Title==null && item==List.CurrentItem)state=Caption+" ("+state+")";
                    item.GetComponent<DropListItemText>().Refresh(state,Salon110.RowHint(Option,(bool)value,Hint));
                }
                internal static void Clear(UITransform item){
                    item.GetComponent<DropListItemText>().Clear();
                }
            }

            internal bool Ready=>changed!=null;

            // Une ligne déjà liée convient si les contrôles à modifier sont tous
            // dans sa hiérarchie. Unity pourra alors les dupliquer avec elle.
            static bool CanCopy(DropListOptionItem item,bool optionalTitle=false){
                if(item==null)return false;
                var list=PartOf<UIDropList>(item,"dropList");
                var title=PartOf<UILabel>(item,"title");
                var tip=PartOf<UITooltip>(item,"titleTooltip");
                return list!=null && list.transform.IsChildOf(item.transform) &&
                    (title==null?optionalTitle:title.transform.IsChildOf(item.transform)) &&
                    (tip==null || tip.transform.IsChildOf(item.transform)) &&
                    list.CurrentItem!=null && list.CurrentItem.transform.IsChildOf(item.transform) &&
                    list.ItemsTable!=null && list.ItemsTable.transform.IsChildOf(item.transform) &&
                    list.Popup!=null && list.Popup.transform.IsChildOf(item.transform);
            }

            static DropListOptionItem Model(GameOptionsGroup group){
                if(group==null)return null;
                var sample=PartOf<DropListOptionItem>(group,"dropListOptionItemSample");
                if(CanCopy(sample))return sample;
                var pool=PartOf<UITransform>(group,"optionItemsPool");
                if(pool!=null)foreach(var row in pool.GetComponentsInChildren<DropListOptionItem>(true))
                    if(CanCopy(row))return row;
                foreach(var row in group.GetComponentsInChildren<DropListOptionItem>(true))
                    if(CanCopy(row))return row;
                return null;
            }

            static DropListOptionItem FindModel(GameOptionsGroup group,LobbyScreen screen){
                var sample=Model(group);
                if(sample!=null)return sample;
                foreach(var other in screen.GetComponentsInChildren<GameOptionsGroup>(true)){
                    if(other==group)continue;
                    sample=Model(other);
                    if(sample!=null)return sample;
                }
                var session=PartOf<LobbyScreen_SessionPanel>(screen,"sessionPanel");
                sample=PartOf<DropListOptionItem>(session,"startingEraDropListOptionItem");
                if(CanCopy(sample))return sample;
                foreach(var row in screen.GetComponentsInChildren<DropListOptionItem>(true))
                    if(CanCopy(row))return row;
                // L'ère initiale peut n'avoir aucun libellé séparé. Afficher alors
                // le nom de règle uniquement dans la valeur sélectionnée.
                return CanCopy(sample,true)?sample:null;
            }

            internal void Build(GameOptionsGroup group,Action<int,bool> onChange,LobbyScreen screen){
                if(Ready)return;
                var table=PartOf<UITransform>(group,"optionItemsTable");
                if(table==null)throw new InvalidOperationException("optionItemsTable absent");
                var sample=FindModel(group,screen);
                if(sample==null)throw new InvalidOperationException("Aucune liste autonome dans les groupes du salon ni dans le choix d’ère");

                // Les lignes préinstallées de la copie ne doivent pas apparaître
                // derrière les huit options. Ne toucher à aucun panneau d'origine.
                foreach(var old in table.GetComponentsInChildren<OptionItem>(true))
                    if(old.gameObject!=table.gameObject)old.gameObject.SetActive(false);
                table.LoadIfNecessary();
                table.InteractiveSelf=true;
                try{
                    for(int i=0;i<rows.Length;i++){
                        var row=rows[i]=new Row();
                        row.Root=table.InstantiateChild(sample.transform,"Concert_Option_"+i);
                        row.Root.gameObject.SetActive(true);
                        row.Root.LoadIfNecessary();
                        var item=row.Root.GetComponent<DropListOptionItem>();
                        item.LoadIfNecessary();
                        var list=PartOf<UIDropList>(item,"dropList");
                        row.Title=PartOf<UILabel>(item,"title");
                        row.Tooltip=PartOf<UITooltip>(item,"titleTooltip");
                        if(item==sample || !item.Loaded || !CanCopy(item,true) || !list.Loaded)
                            throw new InvalidOperationException("Liste de Concert indisponible • "+i+" • chargée "+item.Loaded+" • titre "+(row.Title!=null)+" • sélecteur "+(list!=null && list.Loaded));

                        // Le modèle reste lié au jeu. Vider uniquement la copie si elle
                        // possède déjà des entrées ou une liaison avant Configure.
                        if(item.GameOption!=null || list.EntriesCount!=0)item.Unbind();
                        row.List=list;
                        list.UpdatePopupVisibility(false,true);
                        row.Root.VisibleSelf=true;
                        row.Root.InteractiveSelf=true;
                    }
                    Translate();
                    changed=onChange;
                }catch{Dispose();throw;}
            }

            internal bool NeedsBinding {
                get{
                    foreach(var row in rows)
                        if(row?.List!=null && row.List.Loaded && row.List.EntriesCount==0)return true;
                    return false;
                }
            }

            void Translate(){
                for(int i=0;i<rows.Length;i++){
                    var row=rows[i];
                    if(!row.List.Loaded)continue;
                    row.Caption=Choix125.Label(i);
                    if(row.Title!=null)row.Title.Text=row.Caption;
                    row.Option=Salon110.Flags[i];
                    row.Hint=Choix125.Hint(i);
                    // Unity peut vider les entrées au déchargement du composant.
                    if(row.List.EntriesCount==0){
                        row.List.Configure(row.Paint,Row.Clear);
                        row.List.SelectionChange-=Select;
                        row.List.SelectionChange+=Select;
                    }
                    row.List.Bind(choices);
                    row.List.EnableIndex(0,true);
                    row.List.EnableIndex(1,true);
                }
                language=L.Identity;
            }

            void Select(IUIDropList source,int index){
                if(changed==null || index<0 || index>=choices.Length)return;
                for(int i=0;i<rows.Length;i++){
                    if(!ReferenceEquals(source,rows[i].List))continue;
                    changed(i,choices[index]);
                    return;
                }
            }

            internal void Sync(Modules109 options){
                if(changed==null)return;
                if(!ReferenceEquals(language,L.Identity) || NeedsBinding)Translate();
                for(int i=0;i<rows.Length;i++){
                    if(!rows[i].List.Loaded)continue;
                    int index=(options&Salon110.Flags[i])!=0?1:0;
                    var row=rows[i];
                    if(row.Tooltip!=null)row.Tooltip.Message=Salon110.RowHint(row.Option,index==1,row.Hint);
                    row.List.SelectIndex(index,true,true);
                }
            }

            internal void Close(){
                foreach(var row in rows)
                    if(row!=null && row.List!=null && row.List.Loaded)row.List.UpdatePopupVisibility(false,true);
            }

            internal void Dispose(){
                changed=null;
                Close();
                for(int i=0;i<rows.Length;i++){
                    var row=rows[i];
                    rows[i]=null;
                    if(row==null)continue;
                    if(row.List!=null){
                        // Le responder conserve ses abonnements même après UIDropList.Unload.
                        row.List.SelectionChange-=Select;
                        if(row.List.Loaded)row.List.Unbind();
                    }
                    if(row.Root!=null){
                        row.Root.gameObject.SetActive(false);
                        UnityEngine.Object.Destroy(row.Root.gameObject);
                    }
                }
            }
        }
    }
}
