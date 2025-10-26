namespace Monkey;

public enum ObjectType
{
    Null,
    Error,
    Integer,
    Boolean,
    ReturnValue,
    Function,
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