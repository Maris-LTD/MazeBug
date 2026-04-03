using UnityEngine;

namespace Game
{
    public interface IMazeGenerator
    {
        MazeData Generate(int levelIndex, int width, int height, float holeProbability, Transform levelRoot);
    }
}
