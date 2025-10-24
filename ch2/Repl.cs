namespace Monkey;

public class Repl
{
    private const string Prompt = "<< ";

    public static void Start(TextReader reader, TextWriter writer)
    {
        while (true)
        {
            writer.Write(Prompt);
            var line = reader.ReadLine();
            if (line == null)
            {
                return;
            }

            var lexer = new Lexer(line);

            Token tok;
            do
            {
                tok = lexer.NextToken();
                writer.WriteLine(tok);
            } while (tok.Type != TokenType.Eof);
        }
    }
}