using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите число:");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Вы ввели число: {a}");
    }
}