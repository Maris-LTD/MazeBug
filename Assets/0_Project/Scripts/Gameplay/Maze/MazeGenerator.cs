using UnityEngine;

namespace Game
{
    public class MazeGeneratorSettings
    {
        public GameObject FloorPrefab;
        public GameObject WallPrefab;
    }

    public class MazeGenerator : IMazeGenerator
    {
        private readonly MazeGeneratorSettings _settings;
        private readonly IPoolManager _pool;

        public MazeGenerator(MazeGeneratorSettings settings, IPoolManager pool)
        {
            _settings = settings;
            _pool = pool;
        }

        public MazeData Generate(int levelIndex, int width, int height, float holeProbability, Transform levelRoot)
        {
            _pool.ReturnAll(_settings.FloorPrefab);
            _pool.ReturnAll(_settings.WallPrefab);

            var rng = new System.Random(levelIndex);
            var data = new MazeData
            {
                Width = width,
                Height = height,
                HWalls = new bool[width + 1, height],
                VWalls = new bool[width, height + 1]
            };

            var st = new int[width, height];

            void Dfs(int x, int y)
            {
                st[x, y] = 1;
                _pool.Get(_settings.FloorPrefab, new Vector3(x, y), Quaternion.identity, levelRoot);

                var order = new[] { 0, 1, 2, 3 };
                for (int i = 3; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    (order[i], order[j]) = (order[j], order[i]);
                }

                int[] nxArr = { x - 1, x + 1, x,     x     };
                int[] nyArr = { y,     y,      y - 1, y + 1 };
                int[] wxArr = { x,     x + 1,  x,     x     };
                int[] wyArr = { y,     y,       y,     y + 1 };
                float[] shX = { 0.5f,  0.5f,   0,     0     };
                float[] shY = { 0,     0,      0.5f,  0.5f  };
                int[] ang   = { 90,    90,      0,     0     };
                bool[][,] walls = { data.HWalls, data.HWalls, data.VWalls, data.VWalls };

                foreach (var i in order)
                {
                    int nx = nxArr[i], ny = nyArr[i];
                    bool inBounds = 0 <= nx && nx < width && 0 <= ny && ny < height;

                    if (!inBounds || (st[nx, ny] == 2 && rng.NextDouble() > holeProbability))
                    {
                        walls[i][wxArr[i], wyArr[i]] = true;
                        var wallPos = new Vector3(wxArr[i] - shX[i], wyArr[i] - shY[i]);
                        _pool.Get(_settings.WallPrefab, wallPos, Quaternion.Euler(0, 0, ang[i]), levelRoot);
                    }
                    else if (st[nx, ny] == 0)
                    {
                        Dfs(nx, ny);
                    }
                }

                st[x, y] = 2;
            }

            Dfs(0, 0);

            Vector2Int goal;
            float minDistSq = ((width + height) / 4f) * ((width + height) / 4f);
            int maxAttempts = width * height;
            int attempts = 0;
            do
            {
                goal = new Vector2Int(rng.Next(0, width), rng.Next(0, height));
                attempts++;
            }
            while (goal.sqrMagnitude < minDistSq && attempts < maxAttempts);

            data.GoalPosition = goal;
            return data;
        }
    }
}
