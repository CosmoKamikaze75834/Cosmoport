using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IRouteInput>().To<RouteInputHandler>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ShipInteractionArea>().FromComponentsInHierarchy().AsCached();
        Container.Bind<ScreenToWorldConverter>().FromComponentInHierarchy().AsSingle();
    }
}