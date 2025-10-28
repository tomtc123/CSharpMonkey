namespace Monkey;

public static class Builtins
{
    private static Dictionary<string, Builtin> _builtins = new()
    {
        { "len", new Builtin(Length) },
        { "type", new Builtin(TypeOf) },
        { "print", new Builtin(Print) },
    };

    private static IObject Length(params IObject[] args)
    {
        if (args.Length < 1)
            return new Error("wrong number of arguments");
        if (args[0] is String str)
        {
            return new Integer() { Value = str.Value.Length };
        }

        if (args[0] is Array array)
        {
            return new Integer() { Value = array.Elements.Count };
        }

        return new Error($"argument to 'len' not supported, got {args[0].GetType()}");
    }

    private static IObject TypeOf(params IObject[] args)
    {
        if (args.Length < 1)
            return new Error("wrong number of arguments");
        if (args[0] == null)
            return new String() { Value = "unknown type" };
        return new String() { Value = args[0].GetType().ToString() };
    }

    private static IObject Print(params IObject[] args)
    {
        foreach (var arg in args)
        {
            Console.WriteLine(arg.Inspect());
        }

        return null;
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