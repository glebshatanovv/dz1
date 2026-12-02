using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите имя:");
        string a = Console.ReadLine();
        Console.WriteLine(a);
        Console.WriteLine($"Привет, {a}");
    }
}