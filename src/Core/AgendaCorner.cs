using System;
using Box=Concert.Access.Box;

namespace Concert {
    static class AgendaCorner101 {
        // Use the live cells, including the narrower pair on a fixed strip.
        // Match the native row tolerance in standardized view coordinates.
        internal static bool Touch(Box a,Box b)=>a.Valid && b.Valid && Math.Abs(a.Right-b.X)<.75f &&
            Math.Abs(a.Y-b.Y)<.75f && Math.Abs(a.Bottom-b.Bottom)<.75f;
        internal static bool Joined(Box crisis,Box sanctions,Box fund)=>
            Touch(crisis,sanctions) && Touch(sanctions,fund);
    }
}
