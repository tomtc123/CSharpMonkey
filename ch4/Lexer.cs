using System.Text;

namespace Monkey;

public class Lexer
{
    private readonly string _source;
    private int _position;
    private int _line;
    private int _column;

    public Lexer(string source)
    {
        _source = source;
        _line = 1;
        _column = 1;
        _position = 0;
    }

    public Token? NextToken()
    {
        SkipWhitespace();

        if (IsAtEnd())
            return new Token(TokenType.Eof, "", _line, _column);
        
        var startLine = _line;
        var startColumn = _column;
        var c = Advance();
        switch (c)
        {
            case '=':
                if (Peek() == '=')
                {
                    Advance();
                    return new Token(TokenType.Equal, "==", startLine, startColumn);
                }

                return new Token(TokenType.Assign, "=", startLine, startColumn);
            case '+':
                return new Token(TokenType.Plus, "+", startLine, startColumn);
            case '-':
                return new Token(TokenType.Minus, "-", startLine, startColumn);
            case '*':
                return new Token(TokenType.Star, "*", startLine, startColumn);
            case '/':
                return new Token(TokenType.Slash, "/", startLine, startColumn);
            case '!':
                if (Peek() == '=')
                {
                    Advance();
                    return new Token(TokenType.NotEqual, "!=", startLine, startColumn);
                }

                return new Token(TokenType.Bang, "!", startLine, startColumn);
            case '<':
                return new Token(TokenType.Less, "<", startLine, startColumn);
            case '>':
                return new Token(TokenType.Greater, ">", startLine, startColumn);
            case ',':
                return new Token(TokenType.Comma, ",", startLine, startColumn);
            case ';':
                return new Token(TokenType.Semicolon, ";", startLine, startColumn);
            case ':':
                return new Token(TokenType.Colon, ":", startLine, startColumn);
            case '(':
                return new Token(TokenType.LeftParen, "(", startLine, startColumn);
            case ')':
                return new Token(TokenType.RightParen, ")", startLine, startColumn);
            case '{':
                return new Token(TokenType.LeftBrace, "{", startLine, startColumn);
            case '}':
                return new Token(TokenType.RightBrace, "}", startLine, startColumn);
            case '[':
                return new Token(TokenType.LeftBracket, "[", startLine, startColumn);
            case ']':
                return new Token(TokenType.RightBracket, "]", startLine, startColumn);
            case '\0':
                return new Token(TokenType.Eof, "", startLine, startColumn);
            case '"':
                return ScanString(startLine, startColumn);
            default:
                if (char.IsDigit(c))
                {
                    return ScanNumber(c, startLine, startColumn);
                }

                if (char.IsLetter(c))
                {
                    return ScanIdentifier(c, startLine, startColumn);
                }

                return new Token(TokenType.Illegal, c.ToString(), startLine, startColumn);
        }
    }

    private char Advance()
    {
        _column++;
        return _source[_position++];
    }

    private char Peek(int offset = 0)
    {
        var target = _position + offset;
        return target >= _source.Length ? '\0' : _source[target];
    }

    private bool IsAtEnd()
    {
        return _position >= _source.Length;
    }

    private void SkipWhitespace()
    {
        while (!IsAtEnd())
        {
            var c = Peek();
            if (c == ' ' || c == '\t' || c == '\r')
            {
                Advance();
            }
            else if (c == '\n')
            {
                _line++;
                _column = 0;
                Advance();
            }
            else
            {
                break;
            }
        }
    }

    private Token ScanNumber(char c, int line, int column)
    {
        var sb = new StringBuilder();
        sb.Append(c);
        while (!IsAtEnd() && char.IsDigit(Peek()))
        {
            sb.Append(Advance());
        }

        return new Token(TokenType.Integer, sb.ToString(), line, column);
    }

    private bool IsLetter(char c)
    {
        return char.IsLetterOrDigit(c) || c == '_';
    }

    private Token ScanIdentifier(char c, int line, int column)
    {
        var sb = new StringBuilder();
        sb.Append(c);
        while (!IsAtEnd() && IsLetter(Peek()))
        {
            sb.Append(Advance());
        }

        var value = sb.ToString();
        var type = Token.LookupIdent(value);
        return new Token(type, value, line, column);
    }

    private Token ScanString(int line, int column)
    {
        var sb = new StringBuilder();
        while (true)
        {
            if (IsAtEnd() || Peek() == '"')
                break;
            sb.Append(Advance());
        }

        if (Peek() == '"')
            Advance();
        return new Token(TokenType.String, sb.ToString(), line, column);
    }
}