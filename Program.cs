using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите певрое число:");
        double a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите второе число:");
        double b = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Среднее арифметическое: {(a+b)/2}");
        Console.WriteLine($"Среднее геометрическое: {Math.Sqrt(a*b)}");
    }
}