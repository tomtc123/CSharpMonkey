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
        return nameof(LetStatement);
    }
}

public class ReturnStatement : IStatement
{
    public Token? Token { get; set; }
    public IExpression ReturnValue { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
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
}

public class BooleanLiteral : IExpression
{
    public Token? Token { get; set; }
    public bool Value { get; set; }

    public string TokenLiteral()
    {
        return Token == null ? string.Empty : Token.Literal;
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
}