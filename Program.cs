using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Первая точка:");
        Console.WriteLine("Введите певрую координату:");
        double a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите вторую координату:");
        double b = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Вторая точка");
        Console.WriteLine("Введите певрую координату:");
        double c = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите вторую координату:");
        double d = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Расстояние между точками: {Math.Sqrt((a-c)*(a-c) + (b-d)*(b-d))}");
        
    }
}