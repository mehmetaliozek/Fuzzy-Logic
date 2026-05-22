using UnityEngine;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
    [SerializeField]
    private ExternalProcessManager.Settings processSettings;

    public override void InstallBindings()
    {
        Container.BindInstance(processSettings).AsSingle();

        Container.BindInterfacesAndSelfTo<ExternalProcessManager>().AsSingle();
        Container.BindInitializableExecutionOrder<ExternalProcessManager>(-10);

        Container.BindInterfacesAndSelfTo<TcpNetworkService>().AsSingle();
        Container.BindInitializableExecutionOrder<TcpNetworkService>(10);

        Container.BindInterfacesAndSelfTo<InputHandler>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<EventBus>().AsSingle().NonLazy();
    }
}