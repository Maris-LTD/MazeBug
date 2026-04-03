using VContainer;

namespace Game
{
    public class PoolManagerInstaller : ABaseInstaller
    {
        public override void Install(IContainerBuilder builder)
        {
            builder.Register<PoolManager>(Lifetime.Scoped).AsImplementedInterfaces();
        }
    }
}
