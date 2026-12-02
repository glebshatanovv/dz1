using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите коэфициент а:");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите коэфициент b:");
        int b = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите коэфициент c:");
        int c = Convert.ToInt32(Console.ReadLine());
        double d = b * b - 4 * a * c;
        if (d < 0 )
            Console.WriteLine("Действительных корней нет.");
        else if (d == 0)
        {
            double x = (-b  / (2 * a));
            Console.WriteLine($"Единтсвенный корень: {x}");
        }
        else
        {
            double x1 = (-b + Math.Sqrt(d)) / (2 * a);
            double x2 = (-b - Math.Sqrt(d)) / (2 * a);
            Console.WriteLine($"Первый корень: {x1}");
            Console.WriteLine($"Второй корень: {x2}");
        }
        
    }
}