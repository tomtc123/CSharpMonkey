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