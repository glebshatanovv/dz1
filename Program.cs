using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите число:");
        int a = Convert.ToInt32(Console.ReadLine());
        int b = a % 10;
        int c = a / 10;
        Console.WriteLine($"Полученное число: {b*100+c}");
    }
}