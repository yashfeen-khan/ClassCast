namespace ClassCast.Web.Services;

public class HandService
{
    private readonly HashSet<string> _raised = new(); 
    private readonly object _lock = new();
    public event Action? Changed;

    public bool IsRaised(string roll)
    {
        lock (_lock) return _raised.Contains(roll);
    }

    public void Toggle(string roll)
    {
        lock (_lock)
        {
            if (!_raised.Remove(roll)) _raised.Add(roll);
        }
        Changed?.Invoke(); 
    }
}