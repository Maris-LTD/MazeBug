using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public interface IPathfinder
    {
        List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal, MazeData data);
    }
}
