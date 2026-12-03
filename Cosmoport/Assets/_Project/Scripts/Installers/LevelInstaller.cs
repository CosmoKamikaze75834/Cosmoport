using Zenject;

public class LevelInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<LevelTimer>().AsSingle();

        Container.BindInterfacesAndSelfTo<LevelVictoryChecker>().AsSingle();
        Container.BindInterfacesAndSelfTo<LevelDefeatChecker>().AsSingle();

        Container.Bind<LevelTimerView>().FromComponentInHierarchy().AsSingle();
        Container.BindInterfacesTo<LevelTimerPresenter>().AsSingle();

        Container.Bind<LevelStateMachineFactory>().AsSingle();
        Container.BindInterfacesAndSelfTo<LevelSession>().AsSingle();

        Container.Bind<TimeBoosterView>().FromComponentInHierarchy().AsSingle();
        Container.Bind<TimeBooster>().AsSingle();
        Container.BindInterfacesTo<TimeBoosterPresenter>().AsSingle();
        Container.BindInterfacesTo<GameplayLifecycleReporter>().AsSingle();
    }
}