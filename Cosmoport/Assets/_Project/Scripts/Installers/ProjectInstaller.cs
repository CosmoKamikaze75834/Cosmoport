using UnityEngine;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<SceneLoader>().AsSingle();
        Container.Bind<BoosterInventory>().AsSingle();
        Container.Bind<IGameplayLifecycle>().To<YandexGameplayLifecycle>().AsSingle();
    }
}