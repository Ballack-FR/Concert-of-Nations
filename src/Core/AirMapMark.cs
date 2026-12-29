namespace Concert {
    static class AirMapMark {
        internal static bool CanEnter(bool map,bool embassy,int target,int other)=>
            other>=0 && (embassy?target==other:map);

        // Screen projection uses bottom-left coordinates. IMGUI uses top-left coordinates.
        internal static bool Locate(float x,float y,float depth,float near,float far,float height,
            Access.Box view,Access.Box card,out Access.Box ring){
            const float radius=17;
            ring=new Access.Box(x-radius,height-y-radius,2*radius,2*radius);
            return depth>=near && depth<=far && view.Valid && view.Contains(new Access.Box(
                x-radius,y-radius,2*radius,2*radius)) && ring.Valid && !card.Conflicts(ring);
        }
    }
}
