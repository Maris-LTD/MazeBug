using VContainer;
using VContainer.Unity;

namespace Game
{
    public class PopupsInstaller : ABaseInstaller
    {
        public override void Install(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<WinPopup>();
            builder.RegisterComponentInHierarchy<LosePopup>();
            builder.RegisterComponentInHierarchy<PausePopup>();
            builder.RegisterComponentInHierarchy<PopupManager>();
        }
    }
}
