using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IRouteInput>().To<RouteInputHandler>().FromComponentInHierarchy().AsSingle();
        Container.Bind<Ship>().FromComponentsInHierarchy().AsCached();
        Container.Bind<ScreenToWorldConverter>().FromComponentInHierarchy().AsSingle();

        Container.Bind<ShipDetector>().FromComponentInHierarchy().AsSingle();
        Container.Bind<SphereCastChecker>().FromComponentInHierarchy().AsSingle();

        Container.Bind<RouteBuilder>().AsSingle();
        Container.Bind<RouteValidator>().AsSingle();

        Container.BindInterfacesTo<RouteDrawingSession>().AsSingle();

        Container.Bind<IRouteConstraint>().To<MapBoundsValidator>().FromComponentInHierarchy().AsSingle();
        Container.Bind<IRouteConstraint>().To<ObstacleValidator>().FromComponentInHierarchy().AsSingle();
    }
}