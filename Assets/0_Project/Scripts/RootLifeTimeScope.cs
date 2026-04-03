using Game;
using VContainer;
using VContainer.Unity;
using UnityEngine;

public class RootLifeTimeScope : LifetimeScope
{
    [SerializeField] private ABaseInstaller[] installers;

    protected override void Awake()
    {
        base.Awake();
        if(FindObjectsByType<RootLifeTimeScope>(FindObjectsSortMode.None).Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 60;
    }

    protected override void Configure(IContainerBuilder builder)
    {
        foreach (var installer in installers)
        {
            installer.Install(builder);
        }
    }
}
