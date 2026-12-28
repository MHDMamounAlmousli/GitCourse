using ConsoleApp1.Features;

internal class Program
{
    static void Print()
    {
        Console.WriteLine("Printing...");
        System.Console.WriteLine("Printing from System.Console");
    }
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Print();
        Print();
        Print();
        Login.Print();
    }
}