using VContainer;
using VContainer.Unity;

namespace Game
{
    public class InGameInstaller : ABaseInstaller
    {
        public override void Install(IContainerBuilder builder)
        {
            builder.Register<CountdownController>(Lifetime.Scoped).AsImplementedInterfaces();
            builder.RegisterComponentInHierarchy<CountdownBar>();
            builder.RegisterComponentInHierarchy<InGameScreen>();
        }
    }
}
