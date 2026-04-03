using UnityEngine;

namespace Game
{
    public class MazeData
    {
        public int Width;
        public int Height;
        public bool[,] HWalls;
        public bool[,] VWalls;
        public Vector2Int GoalPosition;

        public bool HasWall(Vector2Int from, Vector2Int to)
        {
            int dx = to.x - from.x;
            int dy = to.y - from.y;
            if (dx == -1) return HWalls[from.x, from.y];
            if (dx == 1)  return HWalls[to.x, from.y];
            if (dy == -1) return VWalls[from.x, from.y];
            if (dy == 1)  return VWalls[from.x, to.y];
            return true;
        }

        public bool IsInBounds(Vector2Int pos)
        {
            return pos.x >= 0 && pos.x < Width && pos.y >= 0 && pos.y < Height;
        }
    }
}
