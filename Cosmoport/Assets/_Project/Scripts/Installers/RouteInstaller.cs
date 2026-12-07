using Zenject;

public class RouteInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IRouteInput>().To<RouteInputHandler>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ScreenToWorldConverter>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ShipRouteLineFactory>().FromComponentInHierarchy().AsSingle();

        Container.Bind<RouteBuilder>().AsSingle();
        Container.Bind<RouteValidator>().AsSingle();
        Container.Bind<RouteSmoother>().AsSingle();
        Container.Bind<RouteProcessor>().AsSingle();
        Container.Bind<ShipRouteRegistry>().AsSingle();
        Container.Bind<ShipDetector>().AsSingle();
        Container.Bind<ShipSeparationChecker>().AsSingle();
        Container.Bind<RouteDraft>().AsSingle();

        Container.BindInterfacesAndSelfTo<RouteDrawingSession>().AsSingle();

        Container.Bind<IRouteConstraint>().To<MapBoundsValidator>().FromComponentInHierarchy().AsSingle();
        Container.Bind<IRouteConstraint>().To<ObstacleValidator>().AsSingle();
    }
}