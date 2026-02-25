using Game.core.Components;
using System;
using System.Collections.Generic;
using System.Text;
namespace Game.core.Map
{
    public class GridMap
    {
        private readonly GridTile[,] _tiles;

        public int Width { get; }
        public int Height { get; }

        public GridMap(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Map dimensions must be positive.");

            Width = width;
            Height = height;

            _tiles = new GridTile[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    _tiles[x, y] = new GridTile(x, y);
                }
            }
        }

        public bool IsWithinBounds(int x, int y)
        {
            return x >= 0 && y >= 0 && x < Width && y < Height;
        }

        public GridTile GetTile(int x, int y)
        {
            if (!IsWithinBounds(x, y))
                throw new ArgumentOutOfRangeException();

            return _tiles[x, y];
        }

        public bool CanPlace(PositionComponent position)
        {
            int half = position.Size / 2;

            for (int dx = -half; dx <= half; dx++)
            {
                for (int dy = -half; dy <= half; dy++)
                {
                    int tileX = position.X + dx;
                    int tileY = position.Y + dy;

                    if (!IsWithinBounds(tileX, tileY))
                        return false;

                    var tile = _tiles[tileX, tileY];

                    if (tile.BlocksMovement || tile.IsOccupied)
                        return false;
                }
            }

            return true;
        }

        public void Occupy(PositionComponent position)
        {
            int half = position.Size / 2;

            for (int dx = -half; dx <= half; dx++)
            {
                for (int dy = -half; dy <= half; dy++)
                {
                    int tileX = position.X + dx;
                    int tileY = position.Y + dy;

                    _tiles[tileX, tileY].SetOccupied(true);
                }
            }
        }

        public void Release(PositionComponent position)
        {
            int half = position.Size / 2;

            for (int dx = -half; dx <= half; dx++)
            {
                for (int dy = -half; dy <= half; dy++)
                {
                    int tileX = position.X + dx;
                    int tileY = position.Y + dy;

                    _tiles[tileX, tileY].SetOccupied(false);
                }
            }
        }
    }
}
