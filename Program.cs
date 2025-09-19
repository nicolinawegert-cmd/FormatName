using System;

class Program

{
    static void Main()
    {
        Console.WriteLine(FormatName("Anna", "Svensson"));
    }
    static string FormatName(string first, string last)
    {
        return $"{first} {last}";
    }
}  