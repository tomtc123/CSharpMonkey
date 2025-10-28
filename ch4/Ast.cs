using System.Linq.Expressions;
using System.Text;

namespace Monkey;

public interface INode
{
    string TokenLiteral();
}

public interface IStatement : INode
{
}

public interface IExpression : INode
{
}

public class Ast : INode
{
    public List<IStatement> Statements { get; set; } = new();

    public string TokenLiteral()
    {
        if (Statements.Count > 0)
            return Statements[0].TokenLiteral();
        return string.Empty;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        foreach (var statement in Statements)
        {
            sb.Append(statement);
        }

        return sb.ToString();
    }
}

// Statements
public class LetStatement : IStatement
{
    public Token? Token { get; set; }
    public Identifier? Name { get; set; }
    public IExpression? Value { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append(TokenLiteral() + " ");
        sb.Append($"{Name}");
        sb.Append(" = ");
        if (Value != null)
            sb.Append(Value);
        sb.Append(';');
        return sb.ToString();
    }
}

public class ReturnStatement : IStatement
{
    public Token? Token { get; set; }
    public IExpression? ReturnValue { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append(TokenLiteral() + " ");
        if (ReturnValue != null)
            sb.Append(ReturnValue);
        sb.Append(';');
        return sb.ToString();
    }
}

public class ExpressionStatement : IStatement
{
    public Token? Token { get; set; }
    public IExpression? Expression { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        return Expression == null ? string.Empty : Expression.ToString();
    }
}

public class BlockStatement : IStatement
{
    public Token? Token { get; set; }
    public List<IStatement> Statements { get; set; } = new();

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        foreach (var s in Statements)
        {
            sb.AppendLine(s.ToString());
        }

        return sb.ToString();
    }
}

// Expressions
public class Identifier : IExpression
{
    public Token? Token { get; set; }
    public string Value { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        return Value;
    }
}

public class BooleanLiteral : IExpression
{
    public Token? Token { get; set; }
    public bool Value { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        return TokenLiteral();
    }
}

public class IntegerLiteral : IExpression
{
    public Token? Token { get; set; }
    public long Value { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        return TokenLiteral();
    }
}

public class PrefixExpression : IExpression
{
    public Token? Token { get; set; }
    public string Operator { get; set; }
    public IExpression? Right { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append($"({Operator}{Right})");
        return sb.ToString();
    }
}

public class InfixExpression : IExpression
{
    public Token? Token { get; set; }
    public IExpression? Left { get; set; }
    public string Operator { get; set; }
    public IExpression? Right { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append($"({Left} {Operator} {Right})");
        return sb.ToString();
    }
}

public class IfExpression : IExpression
{
    public Token? Token { get; set; }
    public IExpression? Condition { get; set; }
    public BlockStatement? Then { get; set; }
    public BlockStatement? Else { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append($"if {Condition} {Then}");
        if (Else != null)
        {
            sb.Append($"else {Else}");
        }

        return sb.ToString();
    }
}

public class FunctionLiteral : IExpression
{
    public Token? Token { get; set; }
    public List<Identifier> Parameters { get; set; } = new();
    public BlockStatement Body { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append(TokenLiteral());
        sb.Append($"({string.Join(", ", Parameters)})");
        sb.Append(Body);
        return sb.ToString();
    }
}

public class CallExpression : IExpression
{
    public Token? Token { get; set; }
    public IExpression Function { get; set; }
    public List<IExpression> Arguments { get; set; } = new();

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append($"{Function}({string.Join(", ", Arguments)})");
        return sb.ToString();
    }
}

public class AssignmentExpression : IExpression
{
    public Token? Token { get; set; }
    public Identifier Name { get; set; }
    public IExpression Value { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        return $"({Name} = {Value})";
    }
}

public class StringLiteral : IExpression
{
    public Token? Token { get; set; }
    public string Value { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        return TokenLiteral();
    }
}

public class ArrayLiteral : IExpression
{
    public Token? Token { get; set; }
    public List<IExpression> Elements { get; set; } = new();

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append($"[{string.Join(", ", Elements)}]");
        return sb.ToString();
    }
}

public class IndexExpression : IExpression
{
    public Token? Token { get; set; }
    public IExpression Left { get; set; }
    public IExpression Index { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        return $"({Left}[{Index}])";
    }
}

public class HashLiteral : IExpression
{
    public Token? Token { get; set; }
    public Dictionary<IExpression, IExpression> Pairs { get; set; } = new();

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        foreach (var item in Pairs)
        {
            sb.Append($"{item.Key}:{item.Value}");
        }

        var result = new StringBuilder();
        result.Append('{');
        result.Append(string.Join(",", sb));
        result.Append('}');
        return result.ToString();
    }
}