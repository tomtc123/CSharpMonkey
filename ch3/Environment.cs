namespace Monkey;

public class Environment
{
    private readonly Dictionary<string, IObject> _store = new();

    public (IObject? result, bool) Get(string key)
    {
        return _store.TryGetValue(key, out var result) ? (result, true) : (null, false);
    }

    public IObject Set(string key, IObject value)
    {
        _store[key] = value;
        return value;
    }
}