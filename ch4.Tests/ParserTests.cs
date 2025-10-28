namespace Monkey;

[TestClass]
public class ParserTests
{
    [TestMethod]
    public void TestStringLiteralExpression()
    {
        var input = """
                    "hello world"
                    """;
        var l = new Lexer(input);
        var p = new Parser(l);
        var program = p.ParseProgram();
        Assert.AreEqual(1, program.Statements.Count);
        var st = program.Statements[0] as ExpressionStatement;
        Assert.IsNotNull(st);
        var literal = st.Expression as StringLiteral;
        Assert.AreEqual(typeof(StringLiteral), st.Expression.GetType());
        Assert.AreEqual("hello world", literal.Value);
    }
}