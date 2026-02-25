using Game.core.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Utilities
{
    public static class SpatialUtility
    {
        public static bool IsInRange(PositionComponent a, PositionComponent b, int range)
        {
            GetBounds(a, out int aLeft, out int aRight, out int aTop, out int aBottom);
            GetBounds(b, out int bLeft, out int bRight, out int bTop, out int bBottom);

            int dx = Math.Max(0, Math.Max(aLeft - bRight, bLeft - aRight));
            int dy = Math.Max(0, Math.Max(aTop - bBottom, bTop - aBottom));

            int chebyshevDistance = Math.Max(dx, dy);

            return chebyshevDistance <= range;
        }

        private static void GetBounds(
            PositionComponent p,
            out int left,
            out int right,
            out int top,
            out int bottom)
        {
            int half = p.Size / 2;

            left = p.X - half;
            right = p.X + half;
            top = p.Y - half;
            bottom = p.Y + half;
        }
    }
}
