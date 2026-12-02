using System;

public class GameplayInputBlocker: Blocker
{
    public event Action InputBlocked;

    protected override void OnBlocked()
    {
        InputBlocked?.Invoke();
    }
}