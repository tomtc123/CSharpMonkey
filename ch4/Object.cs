using System.Text;

namespace Monkey;

public enum ObjectType
{
    Null,
    Error,

    Integer,
    Boolean,
    String,

    ReturnValue,

    Function,
    Builtin,

    Array,
}

public interface IObject
{
    ObjectType Type();
    string Inspect();
}

public class Integer : IObject
{
    public long Value { get; set; }
    public ObjectType Type() => ObjectType.Integer;
    public string Inspect() => Value.ToString();
}

public class Boolean : IObject
{
    public bool Value { get; set; }
    public ObjectType Type() => ObjectType.Boolean;
    public string Inspect() => Value.ToString();
}

public class Null : IObject
{
    public ObjectType Type() => ObjectType.Null;
    public string Inspect() => "null";
}

public class ReturnValue : IObject
{
    public IObject Value { get; set; }
    public ObjectType Type() => ObjectType.ReturnValue;
    public string Inspect() => Value.Inspect();
}

public class Error : IObject
{
    public string Message { get; set; }
    public ObjectType Type() => ObjectType.Error;
    public string Inspect() => $"ERROR: {Message}";

    public Error(string message)
    {
        Message = message;
    }
}

public class Function : IObject
{
    public List<Identifier> Parameters { get; set; } = new();
    public BlockStatement Body { get; set; }
    public Environment Env { get; set; }
    public ObjectType Type() => ObjectType.Function;

    public string Inspect()
    {
        var sb = new StringBuilder();
        sb.Append($"fn({string.Join(", ", Parameters)})");
        sb.Append("{");
        sb.Append(Body);
        sb.Append("}");
        return sb.ToString();
    }
}

public class String : IObject
{
    public string Value { get; set; }
    public ObjectType Type() => ObjectType.String;
    public string Inspect() => Value;
}

public class Builtin : IObject
{
    public delegate IObject BuiltinFunction(params IObject[] args);

    public BuiltinFunction Fn { get; set; }
    public ObjectType Type() => ObjectType.Builtin;

    public Builtin(BuiltinFunction fn)
    {
        Fn = fn;
    }

    public string Inspect()
    {
        return "builtin";
    }
}

public class Array : IObject
{
    public ObjectType Type() => ObjectType.Array;
    public List<IObject> Elements { get; set; } = new();

    public string Inspect()
    {
        var elements = new List<string>();
        foreach (var e in Elements)
            elements.Add(e.Inspect());
        return $"[{string.Join(",", elements)}]";
    }
}