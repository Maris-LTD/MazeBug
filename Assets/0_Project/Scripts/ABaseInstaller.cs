using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game{
    public abstract class ABaseInstaller : MonoBehaviour, IInstaller{
        public abstract void Install(IContainerBuilder builder);
    }
}