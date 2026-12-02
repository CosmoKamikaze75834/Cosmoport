using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<Ship>().FromComponentsInHierarchy().AsCached();
        Container.Bind<SphereCastChecker>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ScreenOrientationDetector>().FromComponentInHierarchy().AsSingle();

        Container.Bind<GameplayInputBlocker>().AsSingle();
        Container.Bind<ShipMovementBlocker>().AsSingle();
    }
}