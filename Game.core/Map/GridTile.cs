using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Map
{
    public class GridTile
    {
        public int X { get; }
        public int Y { get; }

        public int HeightLevel { get; set; }

        public bool BlocksMovement { get; set; }

        public bool IsOccupied { get; private set; }

        public GridTile(int x, int y)
        {
            X = x;
            Y = y;
            HeightLevel = 0;
            BlocksMovement = false;
            IsOccupied = false;
        }

        public void SetOccupied(bool occupied)
        {
            IsOccupied = occupied;
        }
    }
}
