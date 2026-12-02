using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите x:");
        int number = Convert.ToInt32(Console.ReadLine());
        double result = Math.Cos(number); // double потому что кос не целое как int
        Console.WriteLine(result);
    }
}