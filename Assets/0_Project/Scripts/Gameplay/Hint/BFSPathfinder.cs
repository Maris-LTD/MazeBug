using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class BFSPathfinder : IPathfinder
    {
        private readonly Dictionary<Vector2Int, Vector2Int> _prev = new();
        private readonly Queue<Vector2Int> _queue = new();
        private readonly List<Vector2Int> _path = new();

        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.left,
            Vector2Int.right,
            Vector2Int.down,
            Vector2Int.up
        };

        public List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal, MazeData data)
        {
            if (start == goal) return new List<Vector2Int>();

            _prev.Clear();
            _queue.Clear();

            _queue.Enqueue(start);
            _prev[start] = start;

            while (_queue.Count > 0)
            {
                var curr = _queue.Dequeue();
                if (curr == goal) break;

                foreach (var dir in Directions)
                {
                    var next = curr + dir;
                    if (!data.IsInBounds(next)) continue;
                    if (data.HasWall(curr, next)) continue;
                    if (_prev.ContainsKey(next)) continue;

                    _prev[next] = curr;
                    _queue.Enqueue(next);
                }
            }

            if (!_prev.ContainsKey(goal)) return new List<Vector2Int>();

            _path.Clear();
            var node = goal;
            while (node != start)
            {
                _path.Add(node);
                node = _prev[node];
            }
            _path.Reverse();
            return _path;
        }
    }
}
