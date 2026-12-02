public abstract class Blocker
{
    private bool _isBlocked = true;

    public bool IsBlocked => _isBlocked;

    public void Block()
    {
        if (_isBlocked)
            return;

        _isBlocked = true;

        OnBlocked();
    }

    public void Unblock()
    {
        _isBlocked = false;
    }

    protected virtual void OnBlocked()
    {

    }
}