namespace Concert {
    public sealed partial class Plugin {
        void LocalSection(Panel p,int id){
            Choose(p,id);
            if(id==9 && ruleMode==3)ruleMode=0;
        }
        bool CongressReady()=>atCongress && ReadyWindow(congressScreen) && congressScreen.UITransform.InteractiveGlobally;
    }
}
