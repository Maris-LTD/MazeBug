using UnityEngine;

namespace Game
{
    public interface IMovementStrategy
    {
        Vector2Int? TryGetNextPosition(Vector2Int currentPos, MazeData data);
    }
}
