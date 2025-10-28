namespace Monkey;

public class Repl
{
    private const string Prompt = "<< ";

    private const string MonkeyFace = """"""""
                                                 __,__
                                        .--.  .-"     "-.  .--.
                                       / .. \/  .-. .-.  \/ .. \
                                      | |  '|  /   Y   \  |'  | |
                                      | \   \  \ 0 | 0 /  /   / |
                                       \ '- ,\.-"""""""-./, -' /
                                        ''-' /_   ^ ^   _\ '-''
                                            |  \._   _./  |
                                            \   \ '~' /   /
                                             '._ '-=-' _.'
                                                '-----'
                                      """""""";

    public static void Start(TextReader reader, TextWriter writer)
    {
        var env = new Environment();
        while (true)
        {
            writer.Write(Prompt);
            var line = reader.ReadLine();
            if (line == null)
            {
                return;
            }

            var lexer = new Lexer(line);
            var parser = new Parser(lexer);
            var program = parser.ParseProgram();
            var errors = parser.Errors();
            if (errors.Count != 0)
            {
                PrintParserErrors(writer, errors);
                continue;
            }
            
            var evaluated = Evaluator.Eval(program, env);
            if (evaluated != null)
            {
                writer.Write(evaluated.Inspect());
                writer.WriteLine();
            }
        }
    }

    private static void PrintParserErrors(TextWriter writer, IList<string> errors)
    {
        writer.WriteLine(MonkeyFace);
        writer.WriteLine("Woops! We ran into some monkey business here!");
        writer.WriteLine(" parser errors:");
        foreach (var msg in errors)
        {
            writer.Write("\t" + msg + "\n");
        }
    }
}