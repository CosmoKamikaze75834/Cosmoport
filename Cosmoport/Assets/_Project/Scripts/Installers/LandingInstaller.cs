using Zenject;

public class LandingInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<LandingValidator>().AsSingle();
        Container.Bind<LandingPadDetector>().FromComponentInHierarchy().AsSingle();
        Container.Bind<LandingPadReservationHandler>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ShipLandingTracker>().FromComponentInHierarchy().AsSingle();

        Container.BindInterfacesTo<LevelPreparingTest>().AsSingle();
        Container.Bind<LandingPadReservationService>().AsSingle();
    }
}