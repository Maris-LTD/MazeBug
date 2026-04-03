namespace Game{
    using VContainer;
    using VContainer.Unity;

    public class StagesInstallers : ABaseInstaller{
        public override void Install(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<StagesManager>();
        }
    }
}