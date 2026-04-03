using VContainer;

namespace Game{
    public class GameEventInstaller : ABaseInstaller{
        public override void Install(IContainerBuilder builder)
        {
            builder.Register<GameEvent>(Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}