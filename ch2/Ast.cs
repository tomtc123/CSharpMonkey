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