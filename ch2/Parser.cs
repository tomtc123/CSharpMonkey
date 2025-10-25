namespace Monkey;

public class Parser
{
    private Lexer _lexer;
    private List<string> _errors = new();
    private Token _curToken;
    private Token _peekToken;

    public Parser(Lexer lexer)
    {
        _lexer = lexer;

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

    private void PeekError(TokenType t)
    {
        _errors.Add($"expected next token to be {t}, got {_peekToken.Type} instead");
    }

    private void NoPrefixParseFnError(TokenType t)
    {
        _errors.Add($"no prefix parse function for {t} found");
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
        stmt.Value = ParseExpression();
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

    private IExpression? ParseExpression()
    {
        return null;
    }

    private ExpressionStatement? ParseExpressionStatement()
    {
        return null;
    }
}