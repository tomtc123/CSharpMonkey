namespace Monkey;

public static class Builtins
{
    private static Dictionary<string, Builtin> _builtins = new()
    {
        { "len", new Builtin() { Fn = Length } }
    };

    private static IObject Length(params IObject[] args)
    {
        if (args.Length < 1)
            return new Error("wrong number of arguments");
        if (args[0] is String str)
        {
            return new Integer() { Value = str.Value.Length };
        }
        return new Error($"argument to 'len' not supported, got {args[0].GetType()}");
    }

    public static (Builtin, bool) GetBuiltin(string name)
    {
        if (_builtins.TryGetValue(name, out var value))
        {
            return (value, true);
        }

        return (null, false);
    }
}