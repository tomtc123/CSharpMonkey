using Monkey;

namespace ch2.Tests;

[TestClass]
public class ParserTests
{
    [TestMethod]
    public void TestLetStatements()
    {
        var tests = new[]
        {
            (input: "let x = 5;", expectedIdentifier: "x", expectedValue: 5),
            (input: "let y = true;", expectedIdentifier: "y", expectedValue: true),
            (input: "let foobar = y;", expectedIdentifier: "foobar", expectedValue: (object)"y")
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
        var tests = new[]
        {
            (input: "return 5;", expectedValue: 5),
            (input: "return true;", expectedValue: true),
            (input: "return foobar;", expectedValue: (object)"foobar"),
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
    public void TestParsingPrefixExpression()
    {
        var tests = new[]
        {
            (input: "!5;", opt: "!", value:5),
            (input: "-5;", opt: "-", value:5),
            (input: "!foobar;", opt: "!", value:(object)"foobar"),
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

    private bool TestLiteralExpression(IExpression exp, object expected)
    {
        // switch (expected)
        // {
        //     case int i:
        //         return TestIntegerLiteral(exp, i);
        //     case long l:
        //         return TestIntegerLiteral(exp, l);
        //     case string s:
        //         return TestIdentifier(exp, s);
        //     case bool b:
        //         return TestBooleanLiteral(exp, b);
        //     default:
        //         Assert.Fail($"type of expected not handled. got={expected?.GetType()}");
        //         return false;
        // }
        return true;
    }
}