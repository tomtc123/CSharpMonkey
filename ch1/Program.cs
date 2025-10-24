namespace Monkey;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Hello mrnugget! This is the Monkey programming language!");
        Console.WriteLine("Fell free to type in commands\n");
        Repl.Start(Console.In, Console.Out);
    }
}