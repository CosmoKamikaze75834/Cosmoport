using System;
using Zenject;

public class TimeBoosterPresenter : IInitializable, IDisposable
{
    private readonly TimeBoosterView _timeBoosterView;
    private readonly TimeBooster _timeBooster;
    private readonly BoosterInventory _boosterInventory;

    [Inject]
    public TimeBoosterPresenter(TimeBoosterView timeBoosterView, TimeBooster timeBooster, BoosterInventory boosterInventory)
    {
        _timeBoosterView = timeBoosterView;
        _timeBooster = timeBooster;
        _boosterInventory = boosterInventory;
    }

    public void Initialize()
    {
        _timeBoosterView.BoosterRequested += OnBoosterRequested;
        _boosterInventory.BoosterCountChanged += OnBoosterCountChanged;

        _timeBoosterView.SetBoosterCount(_boosterInventory.BoosterCount);
    }

    public void Dispose()
    {
        _timeBoosterView.BoosterRequested -= OnBoosterRequested;
        _boosterInventory.BoosterCountChanged -= OnBoosterCountChanged;
    }

    private void OnBoosterRequested()
    {
        _timeBooster.TryUseBooster();
    }

    private void OnBoosterCountChanged(int count)
    {
        _timeBoosterView.SetBoosterCount(count);
    }
}