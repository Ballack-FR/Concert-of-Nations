namespace Concert {
    // Both rectangles and the pointer use the native view's standardized coordinates.
    internal readonly struct TurnTarget {
        internal readonly object Button;
        readonly int generation,turn,who,revision;
        readonly object action39;
        readonly bool ignore39,fin39;
        readonly int host,tab,page,selected;
        readonly Access.Box area,desk;
        readonly Rotation43 rotation;
        internal TurnTarget(Panel p,object button,int host,int tab,int page,int selected,
            Access.Box area,Access.Box desk,float x,float y,bool inside,object action=null,bool ignore=false,bool fin=false,bool anime=false){
            this=default;
            if(p==null || !inside || !area.Valid || !desk.Valid ||
                // La forme et ses bords ont déjà été testés par le bouton du jeu.
                x>=desk.X && x<=desk.Right && y>=desk.Y && y<=desk.Bottom)return;
            generation=p.Generation;turn=p.Turn;who=p.Who;revision=p.Revision;
            Button=button;action39=action;ignore39=ignore;fin39=fin;this.host=host;this.tab=tab;this.page=page;this.selected=selected;
            this.area=area;this.desk=desk;rotation=new Rotation43(anime,x,y);
        }
        static bool SameBox(Access.Box a,Access.Box b)=>a.X==b.X && a.Y==b.Y && a.W==b.W && a.H==b.H;
        internal bool Same(TurnTarget other)=>Button!=null && Button==other.Button && generation==other.generation && turn==other.turn && who==other.who && revision==other.revision &&
            ReferenceEquals(action39,other.action39) && ignore39==other.ignore39 && fin39==other.fin39 &&
            host==other.host && tab==other.tab && page==other.page && selected==other.selected &&
            (SameBox(area,other.area) || rotation.Continue(other.rotation,area,other.area)) && SameBox(desk,other.desk);
    }

}
