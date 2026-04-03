namespace Game
{
    using VContainer.Unity;
    using VContainer;
    using UnityEngine;

    public class SceneLifeTimeScope : LifetimeScope
    {
        [SerializeField] private ABaseInstaller[] installers;
        protected override void Configure(IContainerBuilder builder)
        {
            foreach (var installer in installers)
            {
                installer.Install(builder);
            }
        }
    }
}
