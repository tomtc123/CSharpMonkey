namespace Monkey;

public class Token
{
    public TokenType Type { get; set; }
    public string Value { get; set; }
    public int Line { get; set; }
    public int Column { get; set; }

    private static readonly Dictionary<string, TokenType> Keywords = new()
    {
        { "fn", TokenType.Function },
        { "if", TokenType.If },
        { "else", TokenType.Else },
        { "let", TokenType.Let },
        { "return", TokenType.Return },
        { "true", TokenType.True },
        { "false", TokenType.False },
    };

    public static TokenType LookupIdent(string ident)
    {
        return Keywords.GetValueOrDefault(ident, TokenType.Identifier);
    }

    public Token(TokenType type, string value, int line, int column)
    {
        Type = type;
        Value = value;
        Line = line;
        Column = column;
    }
    
    public override string ToString()
    {
        return $"Token({Type}, '{Value}', {Line}:{Column})";
    }
}