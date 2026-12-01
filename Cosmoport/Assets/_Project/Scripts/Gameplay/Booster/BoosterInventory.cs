using System;

public class BoosterInventory
{
    private int _boosterCount;

    public int BoosterCount => _boosterCount;

    public event Action<int> BoosterCountChanged;

    public void AddBooster()
    {
        _boosterCount++;

        BoosterCountChanged?.Invoke(_boosterCount);
    }

    public bool TryConsumeBooster()
    {
        if (_boosterCount <= 0)
            return false;

        _boosterCount--;

        BoosterCountChanged?.Invoke(_boosterCount);

        return true;
    }
}