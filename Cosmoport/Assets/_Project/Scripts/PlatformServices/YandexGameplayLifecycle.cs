using UnityEngine;
using YG;

public class YandexGameplayLifecycle : IGameplayLifecycle
{
    public void StartGameplay()
    {
        YG2.GameplayStart();
    }

    public void StopGameplay()
    {
        YG2.GameplayStop();
    }
}