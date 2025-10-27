namespace Monkey;

public class Environment
{
    private readonly Dictionary<string, IObject> _store = new();
    private Environment? _outer;

    public static Environment NewEnclosedEnvironment(Environment outer)
    {
        var env = new Environment() { _outer = outer };
        return env;
    }

    public (IObject? result, bool) Get(string key)
    {
        if (_store.TryGetValue(key, out var result))
        {
            return (result, true);
        }

        if (_outer != null)
            return _outer.Get(key);
        return (null, false);
    }

    public IObject Set(string key, IObject value)
    {
        _store[key] = value;
        return value;
    }
}