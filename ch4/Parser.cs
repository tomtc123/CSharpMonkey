namespace Monkey;

public class Parser
{
    public enum Precedence
    {
        Lowest,
        Assignment,
        Equals, // ==
        LessGreater, // > or <
        Sum, // +
        Product, // *
        Prefix, // -X or !X
        Call, // myFunction(X)
        Index, //array[index]
    }

    private readonly Dictionary<TokenType, Precedence> _precedences = new()
    {
        { TokenType.Assign, Precedence.Assignment },
        { TokenType.Equal, Precedence.Equals },
        { TokenType.NotEqual, Precedence.Equals },
        { TokenType.Less, Precedence.LessGreater },
        { TokenType.Greater, Precedence.LessGreater },
        { TokenType.Plus, Precedence.Sum },
        { TokenType.Minus, Precedence.Sum },
        { TokenType.Slash, Precedence.Product },
        { TokenType.Star, Precedence.Product },
        { TokenType.LeftParen, Precedence.Call },
        { TokenType.LeftBracket, Precedence.Index },
    };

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
            { TokenType.True, ParseBooleanLiteral },
            { TokenType.False, ParseBooleanLiteral },
            { TokenType.LeftParen, ParseGroupedExpression },
            { TokenType.If, ParseIfExpression },
            { TokenType.Function, ParseFunctionLiteral },
            { TokenType.String, ParseStringLiteral },
            { TokenType.LeftBracket, ParseArrayLiteral },
            { TokenType.LeftBrace, ParseHashLiteral },
        };

        _infixParseFns = new()
        {
            { TokenType.Plus, ParseInfixExpression },
            { TokenType.Minus, ParseInfixExpression },
            { TokenType.Slash, ParseInfixExpression },
            { TokenType.Star, ParseInfixExpression },
            { TokenType.Equal, ParseInfixExpression },
            { TokenType.NotEqual, ParseInfixExpression },
            { TokenType.Assign, ParseAssignExpression },
            { TokenType.Less, ParseInfixExpression },
            { TokenType.Greater, ParseInfixExpression },
            { TokenType.LeftParen, ParseCallExpression },
            { TokenType.LeftBracket, ParseIndexExpression },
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

    private Precedence PeekPrecedence()
    {
        return _precedences.GetValueOrDefault(_peekToken.Type, Precedence.Lowest);
    }

    private Precedence CurPrecedence()
    {
        return _precedences.GetValueOrDefault(_curToken.Type, Precedence.Lowest);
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
        stmt.ReturnValue = ParseExpression(Precedence.Lowest);
        if (PeekTokenIs(TokenType.Semicolon))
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
        while (!PeekTokenIs(TokenType.Semicolon) && precedence < PeekPrecedence())
        {
            if (!_infixParseFns.TryGetValue(_peekToken.Type, out var infix))
            {
                return leftExp;
            }

            NextToken();
            leftExp = infix(leftExp);
        }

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

    private IExpression ParseStringLiteral()
    {
        return new StringLiteral() { Token = _curToken, Value = _curToken.Literal };
    }

    private BooleanLiteral ParseBooleanLiteral()
    {
        return new BooleanLiteral() { Token = _curToken, Value = CurTokenIs(TokenType.True) };
    }

    private IExpression ParsePrefixExpression()
    {
        var exp = new PrefixExpression() { Token = _curToken, Operator = _curToken.Literal };
        NextToken();
        exp.Right = ParseExpression(Precedence.Prefix);
        return exp;
    }

    private IExpression ParseInfixExpression(IExpression left)
    {
        var exp = new InfixExpression()
        {
            Token = _curToken,
            Operator = _curToken.Literal,
            Left = left
        };
        var precedence = CurPrecedence();
        NextToken();
        exp.Right = ParseExpression(precedence);
        return exp;
    }

    private IExpression ParseAssignExpression(IExpression left)
    {
        // assignment target must be identifier
        if (left is not Identifier ident)
        {
            AppendError("invalid assignment target");
            return null;
        }

        var exp = new AssignmentExpression() { Token = _curToken, Name = ident };
        var precedence = CurPrecedence();
        // move to expression on the right-hand side
        NextToken();
        // assignment should be right-associative: parse RHS with one lower precedence
        var rhsPrecedence = (Precedence)((int)precedence - 1);
        exp.Value = ParseExpression(rhsPrecedence);
        return exp;
    }

    private IExpression ParseGroupedExpression()
    {
        NextToken();
        var exp = ParseExpression(Precedence.Lowest);
        if (!ExpectPeek(TokenType.RightParen))
        {
            return null;
        }

        return exp;
    }

    private BlockStatement? ParseBlockStatement()
    {
        var block = new BlockStatement() { Token = _curToken };
        NextToken();
        while (!CurTokenIs(TokenType.RightBrace) && !CurTokenIs(TokenType.Eof))
        {
            var stmt = ParseStatement();
            if (stmt != null)
                block.Statements.Add(stmt);
            NextToken();
        }

        return block;
    }

    private IExpression ParseIfExpression()
    {
        var exp = new IfExpression() { Token = _curToken };
        if (!ExpectPeek(TokenType.LeftParen))
            return null;
        NextToken();
        exp.Condition = ParseExpression(Precedence.Lowest);
        if (!ExpectPeek(TokenType.RightParen))
            return null;
        if (!ExpectPeek(TokenType.LeftBrace))
            return null;
        exp.Then = ParseBlockStatement();
        if (PeekTokenIs(TokenType.Else))
        {
            NextToken();
            if (!ExpectPeek(TokenType.LeftBrace))
                return null;
            exp.Else = ParseBlockStatement();
        }

        return exp;
    }

    private List<Identifier> ParseFunctionParameters()
    {
        var identifiers = new List<Identifier>();
        if (PeekTokenIs(TokenType.RightParen))
        {
            NextToken();
            return identifiers;
        }

        NextToken();
        var ident = new Identifier() { Token = _curToken, Value = _curToken.Literal };
        identifiers.Add(ident);
        while (PeekTokenIs(TokenType.Comma))
        {
            NextToken();
            NextToken();
            ident = new Identifier() { Token = _curToken, Value = _curToken.Literal };
            identifiers.Add(ident);
        }

        if (!ExpectPeek(TokenType.RightParen))
            return null;
        return identifiers;
    }

    private IExpression ParseFunctionLiteral()
    {
        var lit = new FunctionLiteral() { Token = _curToken };
        if (!ExpectPeek(TokenType.LeftParen))
            return null;
        lit.Parameters = ParseFunctionParameters();
        if (!ExpectPeek(TokenType.LeftBrace))
            return null;
        lit.Body = ParseBlockStatement();
        return lit;
    }

    private IExpression ParseCallExpression(IExpression function)
    {
        var exp = new CallExpression() { Token = _curToken, Function = function };
        exp.Arguments = ParseExpressionList(TokenType.RightParen);
        return exp;
    }

    private IExpression ParseArrayLiteral()
    {
        var array = new ArrayLiteral() { Token = _curToken };
        array.Elements = ParseExpressionList(TokenType.RightBracket);
        return array;
    }

    private List<IExpression> ParseExpressionList(TokenType end)
    {
        var args = new List<IExpression>();
        if (PeekTokenIs(end))
        {
            NextToken();
            return args;
        }

        NextToken();
        args.Add(ParseExpression(Precedence.Lowest));
        while (PeekTokenIs(TokenType.Comma))
        {
            NextToken();
            if (PeekTokenIs(end))
            {
                //allowing semicolon termination
                break;
            }

            NextToken();
            args.Add(ParseExpression(Precedence.Lowest));
        }

        if (!ExpectPeek(end))
            return null;
        return args;
    }

    private IExpression ParseIndexExpression(IExpression left)
    {
        var exp = new IndexExpression() { Token = _curToken, Left = left };
        NextToken();
        exp.Index = ParseExpression(Precedence.Lowest);
        if (!ExpectPeek(TokenType.RightBracket))
            return null;
        return exp;
    }

    private IExpression ParseHashLiteral()
    {
        var hash = new HashLiteral() { Token = _curToken };
        while (!PeekTokenIs(TokenType.RightBrace))
        {
            NextToken();
            var key = ParseExpression(Precedence.Lowest);
            if (!ExpectPeek(TokenType.Colon))
                return null;
            NextToken();
            var value = ParseExpression(Precedence.Lowest);
            hash.Pairs[key] = value;
            if (!PeekTokenIs(TokenType.RightBrace) && !ExpectPeek(TokenType.Comma))
                return null;
        }

        if (!ExpectPeek(TokenType.RightBrace))
            return null;

        return hash;
    }
}