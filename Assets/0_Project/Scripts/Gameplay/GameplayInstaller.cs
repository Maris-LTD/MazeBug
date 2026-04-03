using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game
{
    public class GameplayInstaller : ABaseInstaller
    {
        [SerializeField] private GameObject floorPrefab;
        [SerializeField] private GameObject wallPrefab;

        public override void Install(IContainerBuilder builder)
        {
            builder.RegisterInstance(new MazeGeneratorSettings
            {
                FloorPrefab = floorPrefab,
                WallPrefab = wallPrefab
            });

            builder.Register<MazeGenerator>(Lifetime.Scoped).AsImplementedInterfaces();
            builder.Register<BFSPathfinder>(Lifetime.Scoped).AsImplementedInterfaces();
            builder.Register<GameplayState>(Lifetime.Scoped);
            builder.Register<ManualMovementStrategy>(Lifetime.Scoped);
            builder.Register<AutoMovementStrategy>(Lifetime.Scoped);
            builder.Register<LevelResultCalculator>(Lifetime.Scoped).AsImplementedInterfaces();
            builder.RegisterComponentInHierarchy<PlayerMover>();
            builder.RegisterComponentInHierarchy<GameplayController>();
        }
    }
}
