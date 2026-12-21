using System;
using System.Drawing;

namespace mage
{
    public abstract class RoomObject
    {
        public abstract Rectangle DrawingBounds { get; }

        /// <summary>
        /// The tiles the object occupies, in tile units. Used by the warning system.
        /// </summary>
        public abstract Rectangle TileBounds { get; }

        public abstract RoomObject Copy();

        public abstract void SetValue(RoomObject newObj);

        public abstract RoomObject Move(Point diff, int num);

        public abstract void Add(Point pos);


    }
}
