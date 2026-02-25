using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Components
{
    public struct PositionComponent
    {
        /// <summary>
        /// Center tile X coordinate.
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// Center tile Y coordinate.
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// Footprint size (odd number recommended).
        /// Default for human-sized unit is 3 (3x3).
        /// </summary>
        public int Size { get; set; }

        public PositionComponent(int x, int y, int size = 3)
        {
            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size), "Size must be positive.");

            if (size % 2 == 0)
                throw new ArgumentException("Size should be an odd number for center-based positioning.", nameof(size));

            X = x;
            Y = y;
            Size = size;
        }
    }
}
