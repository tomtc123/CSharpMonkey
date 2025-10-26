namespace Monkey;

[TestClass]
public class LexerTests
{
    [TestMethod]
    public void LexerTest()
    {
        var input =
            @"let five = 5;";
        Token[] tests =
        [
            new(TokenType.Let, "let", 1, 1),
            new(TokenType.Identifier, "five", 1, 5),
            new(TokenType.Assign, "=", 1, 10),
            new(TokenType.Integer, "5", 1, 12),
            new(TokenType.Semicolon, ";", 1, 13),
            
            new(TokenType.Eof, "", 1, 14)
        ];

        var lexer = new Lexer(input);
        foreach (var test in tests)
        {
            var token = lexer.NextToken();
            Assert.AreEqual(test.Type, token.Type);
            Assert.AreEqual(test.Literal, token.Literal);
            Assert.AreEqual(test.Line, token.Line);
            Assert.AreEqual(test.Column, token.Column);
        }
    }
}