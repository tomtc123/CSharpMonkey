namespace Monkey;

public class Parser
{
    public enum Precedence
    {
        Lowest,
        Equals, // ==
        LessGreater, // > or <
        Sum, // +
        Product, // *
        Prefix, // -X or !X
        Call, // myFunction(X)
    }

    private delegate IExpression PrefixParseFn();

    private delegate IExpression InfixParseFn(IExpression left);

    private Lexer _lexer;
    private List<string> _errors = new();
    private Token _curToken;
    private Token _peekToken;
    private readonly Dictionary<TokenType, PrefixParseFn> _prefixParseFns = new();
    private readonly Dictionary<TokenType, InfixParseFn> _infixParseFns = new();

    public Parser(Lexer lexer)
    {
        _lexer = lexer;

        _prefixParseFns = new()
        {
            { TokenType.Identifier, ParseIdentifier },
            { TokenType.Integer, ParseIntegerLiteral },
            { TokenType.Bang, ParsePrefixExpression },
            { TokenType.Minus, ParsePrefixExpression },
        };

        // Read two tokens, so curToken and peekToken are both set
        NextToken();
        NextToken();
    }

    private void NextToken()
    {
        _curToken = _peekToken;
        _peekToken = _lexer.NextToken();
    }

    private bool CurTokenIs(TokenType t)
    {
        return _curToken.Type == t;
    }

    private bool PeekTokenIs(TokenType t)
    {
        return _peekToken.Type == t;
    }

    private bool ExpectPeek(TokenType t)
    {
        if (PeekTokenIs(t))
        {
            NextToken();
            return true;
        }

        PeekError(t);
        return false;
    }

    public List<string> Errors()
    {
        return _errors;
    }

    private void AppendError(string error)
    {
        _errors.Add(error);
    }

    private void PeekError(TokenType t)
    {
        AppendError($"expected next token to be {t}, got {_peekToken.Type} instead");
    }

    private void NoPrefixParseFnError(TokenType t)
    {
        AppendError($"no prefix parse function for {t} found");
    }

    public Ast ParseProgram()
    {
        var ast = new Ast();
        while (!CurTokenIs(TokenType.Eof))
        {
            var stmt = ParseStatement();
            if (stmt != null)
                ast.Statements.Add(stmt);
            NextToken();
        }

        return ast;
    }

    private IStatement? ParseStatement()
    {
        switch (_curToken.Type)
        {
            case TokenType.Let:
                return ParseLetStatement();
            case TokenType.Return:
                return ParseReturnStatement();
            default:
                return ParseExpressionStatement();
        }
    }

    private LetStatement? ParseLetStatement()
    {
        var stmt = new LetStatement() { Token = _curToken };
        if (!ExpectPeek(TokenType.Identifier))
            return null;

        stmt.Name = new Identifier() { Token = _curToken, Value = _curToken.Literal };

        if (!ExpectPeek(TokenType.Assign))
            return null;
        NextToken();
        stmt.Value = ParseExpression(Precedence.Lowest);
        if (PeekTokenIs(TokenType.Semicolon))
            NextToken();
        return stmt;
    }

    private ReturnStatement? ParseReturnStatement()
    {
        var stmt = new ReturnStatement() { Token = _curToken };
        NextToken();
        //TODO
        while (!CurTokenIs(TokenType.Semicolon))
        {
            NextToken();
        }

        return stmt;
    }

    private ExpressionStatement? ParseExpressionStatement()
    {
        var stmt = new ExpressionStatement() { Token = _curToken };
        stmt.Expression = ParseExpression(Precedence.Lowest);
        if (PeekTokenIs(TokenType.Semicolon))
            NextToken();
        return stmt;
    }

    private IExpression? ParseExpression(Precedence precedence)
    {
        if (!_prefixParseFns.TryGetValue(_curToken.Type, out var prefix))
        {
            NoPrefixParseFnError(_curToken.Type);
            return null;
        }

        var leftExp = prefix();
        return leftExp;
    }

    private IExpression ParseIdentifier()
    {
        return new Identifier() { Token = _curToken, Value = _curToken.Literal };
    }

    private IExpression ParseIntegerLiteral()
    {
        var lit = new IntegerLiteral() { Token = _curToken };
        if (!long.TryParse(_curToken.Literal, out var l))
        {
            AppendError($"could not parse {_curToken.Literal} as a number");
            return null;
        }

        lit.Value = l;
        return lit;
    }

    private IExpression ParsePrefixExpression()
    {
        var exp = new PrefixExpression() { Token = _curToken, Operator = _curToken.Literal };
        NextToken();
        exp.Right = ParseExpression(Precedence.Prefix);
        return exp;
    }
}