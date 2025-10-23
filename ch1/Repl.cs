namespace ch1;

public class Repl
{
    private const string Prompt = "< ";

    public static void Start(TextReader reader, TextWriter writer)
    {
        writer.WriteLine($"Monkey {Lexer.Version} Copyright (c) 2025");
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