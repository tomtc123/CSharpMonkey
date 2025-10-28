namespace Monkey;

[TestClass]
public class EvaluatorTests
{
    private IObject TestEval(string input)
    {
        var l = new Lexer(input);
        var p = new Parser(l);
        var program = p.ParseProgram();
        var env = new Environment();
        return Evaluator.Eval(program, env);
    }

    [TestMethod]
    public void TestEvalIntegerExpression()
    {
        var tests = new (string input, long expected)[]
        {
            ("5", 5),
            ("10", 10),
            ("-5", -5),
            ("1 + 2 * 3", 7),
            ("-1 - 2 + 5", 2),
        };
        foreach (var tt in tests)
        {
            var evaluated = TestEval(tt.input);
            Assert.AreEqual(tt.expected, ((Integer)evaluated).Value);
        }
    }

    [TestMethod]
    public void TestStringLiteral()
    {
        var input = "\"hello world\"";
        var evaluated = TestEval(input);
        Assert.AreEqual(typeof(Monkey.String), evaluated.GetType());
    }
}