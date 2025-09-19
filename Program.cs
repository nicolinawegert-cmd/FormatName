using System;

class Program

{
    static void Main()
    {
        Console.WriteLine(FormatName("Anna", "Svensson"));
        Console.WriteLine(FormatName("Anna", "Maria", "Svensson"));
    }
    static string FormatName(string first, string last)
    {
        return $"{first} {last}";
    }
    static string FormatName(string first, string middle, string last)
    {
        return $"{first} {middle} {last}";
    }
}  