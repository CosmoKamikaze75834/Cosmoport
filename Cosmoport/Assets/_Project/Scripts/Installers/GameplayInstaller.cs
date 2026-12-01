using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IRouteInput>().To<RouteInputHandler>().FromComponentInHierarchy().AsSingle();
        Container.Bind<Ship>().FromComponentsInHierarchy().AsCached();
        Container.Bind<ScreenToWorldConverter>().FromComponentInHierarchy().AsSingle();

        Container.Bind<SphereCastChecker>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ShipRouteLineFactory>().FromComponentInHierarchy().AsSingle();

        Container.Bind<RouteBuilder>().AsSingle();
        Container.Bind<RouteValidator>().AsSingle();
        Container.Bind<RouteSmoother>().AsSingle();
        Container.Bind<RouteProcessor>().AsSingle();
        Container.Bind<ShipRouteRegistry>().AsSingle();
        Container.Bind<ShipDetector>().AsSingle();

        Container.BindInterfacesAndSelfTo<RouteDrawingSession>().AsSingle();

        Container.Bind<IRouteConstraint>().To<MapBoundsValidator>().FromComponentInHierarchy().AsSingle();
        Container.Bind<IRouteConstraint>().To<ObstacleValidator>().AsSingle();

        Container.Bind<LandingValidator>().AsSingle();
        Container.Bind<LandingPadDetector>().FromComponentInHierarchy().AsSingle();
        Container.Bind<LandingPadReservationHandler>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ScreenOrientationDetector>().FromComponentInHierarchy().AsSingle();

        Container.BindInterfacesAndSelfTo<LevelTimer>().AsSingle();
        Container.Bind<LevelTimerView>().FromComponentInHierarchy().AsSingle();
        Container.BindInterfacesTo<LevelTimerPresenter>().AsSingle();
        Container.BindInterfacesTo<LevelTimerTest>().AsSingle();

        Container.Bind<LevelStateMachineFactory>().AsSingle();
        Container.BindInterfacesAndSelfTo<LevelSession>().AsSingle();
    }
}