using Monkey;

namespace ch2.Tests;

[TestClass]
public class ParserTests
{
    [TestMethod]
    public void TestLetStatements()
    {
        var tests = new (string input, string expectedIdentifier, object expectedValue)[]
        {
            ("let x = 5;", "x", 5),
            ("let y = true;", "y", true),
            ("let foobar = y;", "foobar", "y")
        };
        foreach (var tt in tests)
        {
            var l = new Lexer(tt.input);
            var p = new Parser(l);
            var program = p.ParseProgram();
            CheckParserErrors(p);
            Assert.AreEqual(1, program.Statements.Count,
                $"program.Statements does not contain 1 statements. got={program.Statements.Count}");

            var stmt = program.Statements[0];
            Assert.IsTrue(TestLetStatement(stmt, tt.expectedIdentifier));

            var val = ((LetStatement)stmt).Value;
            Assert.IsTrue(TestLiteralExpression(val, tt.expectedValue));
        }
    }

    [TestMethod]
    public void TestReturnStatements()
    {
        var tests = new (string input, object expectedValue)[]
        {
            ("return 5;", 5),
            ("return true;", true),
            ("return foobar;", "foobar"),
        };
        foreach (var tt in tests)
        {
            var l = new Lexer(tt.input);
            var p = new Parser(l);
            var program = p.ParseProgram();
            CheckParserErrors(p);
            Assert.AreEqual(1, program.Statements.Count,
                $"program.Statements does not contain 1 statements. got={program.Statements.Count}");

            var s = program.Statements[0];
            if (s is not ReturnStatement returnStmt)
            {
                Assert.Fail($"s not LetStatement. got={s.GetType()}");
                continue;
            }

            Assert.AreEqual("return", returnStmt.TokenLiteral());

            TestLiteralExpression(returnStmt.ReturnValue, tt.expectedValue);
        }
    }

    private void CheckParserErrors(Parser p)
    {
        var errors = p.Errors();
        if (errors.Count == 0)
            return;
        Assert.Fail($"parser has {errors.Count} errors: {string.Join(", ", errors)}");
    }

    private bool TestLetStatement(IStatement s, string name)
    {
        if (s.TokenLiteral() != "let")
        {
            Assert.Fail($"s.TokenLiteral not 'let'. got={s.TokenLiteral()}");
            return false;
        }

        if (s is not LetStatement letStmt)
        {
            Assert.Fail($"s not LetStatement. got={s.GetType()}");
            return false;
        }

        if (letStmt.Name?.Value == name) return true;
        Assert.Fail($"letStmt.Name.Value not '{name}'. got={letStmt.Name?.Value}");
        return false;
    }

    [TestMethod]
    public void TestIdentifierExpression()
    {
        var input = "foobar;";
        var l = new Lexer(input);
        var p = new Parser(l);
        var program = p.ParseProgram();
        CheckParserErrors(p);
        Assert.AreEqual(1, program.Statements.Count,
            $"program.Statements does not contain 1 statements. got={program.Statements.Count}");

        var s = program.Statements[0];
        if (s is not ExpressionStatement stmt)
        {
            Assert.Fail($"program.Statements[0] not ExpressionStatement. got={s.GetType()}");
            return;
        }

        if (stmt.Expression is not Identifier ident)
        {
            Assert.Fail($"exp not Identifier. got={stmt.Expression}");
            return;
        }

        Assert.AreEqual("foobar", ident.Value);
        Assert.AreEqual("foobar", ident.TokenLiteral());
    }

    [TestMethod]
    public void TestIntegerExpression()
    {
        var input = "5;";
        var l = new Lexer(input);
        var p = new Parser(l);
        var program = p.ParseProgram();
        CheckParserErrors(p);
        Assert.AreEqual(1, program.Statements.Count,
            $"program.Statements does not contain 1 statements. got={program.Statements.Count}");

        var s = program.Statements[0];
        if (s is not ExpressionStatement stmt)
        {
            Assert.Fail($"program.Statements[0] not ExpressionStatement. got={s.GetType()}");
            return;
        }

        if (stmt.Expression is not IntegerLiteral literal)
        {
            Assert.Fail($"exp not IntegerLiteral. got={stmt.Expression}");
            return;
        }

        Assert.AreEqual(5, literal.Value);
        Assert.AreEqual("5", literal.TokenLiteral());
    }

    [TestMethod]
    public void TestParsingPrefixExpressions()
    {
        var tests = new (string input, string opt, object value)[]
        {
            ("!5;", "!", 5),
            ("-5;", "-", 5),
            ("!foobar;", "!", "foobar"),
        };
        foreach (var tt in tests)
        {
            var l = new Lexer(tt.input);
            var p = new Parser(l);
            var program = p.ParseProgram();
            CheckParserErrors(p);
            Assert.AreEqual(1, program.Statements.Count,
                $"program.Statements does not contain 1 statements. got={program.Statements.Count}");

            var s = program.Statements[0];
            if (s is not ExpressionStatement stmt)
            {
                Assert.Fail($"program.Statements[0] not ExpressionStatement. got={s.GetType()}");
                return;
            }

            if (stmt.Expression is not PrefixExpression expression)
            {
                Assert.Fail($"exp not PrefixExpression. got={stmt.Expression}");
                return;
            }

            Assert.AreEqual(tt.opt, expression.Operator);
            TestLiteralExpression(expression.Right, tt.value);
        }
    }

    [TestMethod]
    public void TestParingInfixExpressions()
    {
        var tests = new (string input, object leftValue, string opt, object rightValue)[]
        {
            ("5 + 5;", 5, "+", 5),
            ("5 - 5;", 5, "-", 5),
            ("5 * 5;", 5, "*", 5),
            ("5 / 5;", 5, "/", 5),
            ("5 > 5;", 5, ">", 5),
            ("5 < 5;", 5, "<", 5),
            ("5 == 5;", 5, "==", 5),
            ("5 != 5;", 5, "!=", 5),
        };
        foreach (var tt in tests)
        {
            var l = new Lexer(tt.input);
            var p = new Parser(l);
            var program = p.ParseProgram();
            CheckParserErrors(p);
            Assert.AreEqual(1, program.Statements.Count,
                $"program.Statements does not contain 1 statements. got={program.Statements.Count}");

            var s = program.Statements[0];
            if (s is not ExpressionStatement stmt)
            {
                Assert.Fail($"program.Statements[0] not ExpressionStatement. got={s.GetType()}");
                return;
            }

            if (stmt.Expression is not InfixExpression expression)
            {
                Assert.Fail($"exp not InfixExpression. got={stmt.Expression}");
                return;
            }

            Assert.AreEqual(tt.opt, expression.Operator);
            TestInfixExpression(expression, tt.leftValue, tt.opt, tt.rightValue);
        }
    }

    [TestMethod]
    public void TestOperatorPrecedenceParsing()
    {
        var tests = new (string input, string expected)[]
        {
            ("-a * b", "((-a) * b)"),
            ("!-a", "(!(-a))"),
            ("5 > 4 == 3 < 4", "((5 > 4) == (3 < 4))"),
            ("(5 + 5) * 2 * (5 + 5)", "(((5 + 5) * 2) * (5 + 5))"),
        };
        foreach (var tt in tests)
        {
            var l = new Lexer(tt.input);
            var p = new Parser(l);
            var program = p.ParseProgram();
            CheckParserErrors(p);
            Assert.AreEqual(tt.expected, program.ToString());
        }
    }

    [TestMethod]
    public void TestIfExpression()
    {
        var input = "if (x < y) { x }";
        var l  = new Lexer(input);
        var p = new Parser(l);
        var program = p.ParseProgram();
        CheckParserErrors(p);
        Assert.AreEqual(1, program.Statements.Count,
            $"program.Statements does not contain 1 statements. got={program.Statements.Count}");

        var s = program.Statements[0];
        if (s is not ExpressionStatement stmt)
        {
            Assert.Fail($"program.Statements[0] not ExpressionStatement. got={s.GetType()}");
            return;
        }

        if (stmt.Expression is not IfExpression expression)
        {
            Assert.Fail($"exp not IfExpression. got={stmt.Expression}");
            return;
        }

        if (!TestInfixExpression(expression.Condition, "x", "<", "y"))
            return;

        Assert.AreEqual(1, expression.Then.Statements.Count);
        var then = expression.Then.Statements[0] as ExpressionStatement;
        
        TestIdentifier(then.Expression, "x");
    }
    
    [TestMethod]
    public void TestIfElseExpression()
    {
        var input = "if (x < y) { x } else { y }";
        var l  = new Lexer(input);
        var p = new Parser(l);
        var program = p.ParseProgram();
        CheckParserErrors(p);
        Assert.AreEqual(1, program.Statements.Count,
            $"program.Statements does not contain 1 statements. got={program.Statements.Count}");

        var s = program.Statements[0];
        if (s is not ExpressionStatement stmt)
        {
            Assert.Fail($"program.Statements[0] not ExpressionStatement. got={s.GetType()}");
            return;
        }

        if (stmt.Expression is not IfExpression expression)
        {
            Assert.Fail($"exp not IfExpression. got={stmt.Expression}");
            return;
        }

        if (!TestInfixExpression(expression.Condition, "x", "<", "y"))
            return;

        Assert.AreEqual(1, expression.Then.Statements.Count);
        var then = expression.Then.Statements[0] as ExpressionStatement;
        TestIdentifier(then.Expression, "x");
        
        Assert.AreEqual(1, expression.Else.Statements.Count);
        var elseStmt =  expression.Else.Statements[0] as ExpressionStatement;
        TestIdentifier(elseStmt.Expression, "y");
    }

    private bool TestInfixExpression(IExpression exp, object left, string opt, object right)
    {
        if (exp is not InfixExpression opExp)
        {
            Assert.Fail($"exp not InfixExpression. got={exp}");
            return false;
        }

        if (!TestLiteralExpression(opExp.Left, left))
            return false;
        if (opExp.Operator != opt)
        {
            Assert.Fail($"exp operator is not {opExp}. got={opExp.Operator}");
            return false;
        }

        if (!TestLiteralExpression(opExp.Right, right))
            return false;
        return true;
    }

    private bool TestIntegerLiteral(IExpression exp, long expectedValue)
    {
        if (exp is not IntegerLiteral literal)
        {
            Assert.Fail($"exp not IntegerLiteral. got={exp}");
            return false;
        }

        if (literal.Value != expectedValue)
        {
            Assert.Fail($"IntegerLiteral Value not {expectedValue}. got={literal.Value}");
            return false;
        }

        if (literal.TokenLiteral() != expectedValue.ToString())
        {
            Assert.Fail($"IntegerLiteral TokenLiteral not  {expectedValue}. got={literal.TokenLiteral()}");
            return false;
        }

        return true;
    }

    private bool TestIdentifier(IExpression exp, string expected)
    {
        if (exp is not Identifier ident)
        {
            Assert.Fail($"exp not Identifier: {exp}");
            return false;
        }

        if (ident.Value != expected)
        {
            Assert.Fail($"Identifier value not {expected}. got={ident.Value}");
            return false;
        }

        if (ident.TokenLiteral() != expected)
        {
            Assert.Fail($"Identifier TokenLiteral not {expected}. got={ident.TokenLiteral()}");
            return false;
        }

        return true;
    }

    private bool TestBooleanLiteral(IExpression exp, bool expected)
    {
        if (exp is not BooleanLiteral literal)
        {
            Assert.Fail($"exp not BooleanLiteral: {exp}");
            return false;
        }

        if (literal.Value != expected)
        {
            Assert.Fail($"BooleanLiteral value not {expected}. got={literal.Value}");
            return false;
        }

        if (literal.TokenLiteral() != expected.ToString().ToLower())
        {
            Assert.Fail($"BooleanLiteral TokenLiteral not {expected}. got={literal.TokenLiteral()}");
            return false;
        }

        return true;
    }

    private bool TestLiteralExpression(IExpression exp, object expected)
    {
        switch (expected)
        {
            case int i:
                return TestIntegerLiteral(exp, i);
            case long l:
                return TestIntegerLiteral(exp, l);
            case string s:
                return TestIdentifier(exp, s);
            case bool b:
                return TestBooleanLiteral(exp, b);
            default:
                Assert.Fail($"type of expected not handled. got={expected.GetType()}");
                return false;
        }
    }
}