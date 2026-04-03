using VContainer;

namespace Game
{
    public class DataInstaller : ABaseInstaller
    {
        public override void Install(IContainerBuilder builder)
        {
            builder.Register<StageProgressService>(Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}
