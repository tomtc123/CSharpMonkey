namespace Monkey;

[TestClass]
public class LexerTests
{
    [TestMethod]
    public void LexerTest()
    {
        var input = """
                    "foobar"
                    "foo bar"
                    """;
        var tests = new (TokenType expectedType, string expectedLiteral)[]
        {
            (expectedType: TokenType.String, "foobar"),
            (expectedType: TokenType.String, "foo bar"),
        };
        var l = new Lexer(input);
        foreach (var tt in tests)
        {
            var token = l.NextToken();
            Assert.AreEqual(tt.expectedType, token.Type);
            Assert.AreEqual(tt.expectedLiteral, token.Literal);
        }
    }
}