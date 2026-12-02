using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите певрое число:");
        double a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите второе число:");
        double b = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите третье число:");
        double c = Convert.ToInt32(Console.ReadLine());
        double a1 = a;
        double b1 = b;  
        double c1 = c;
        //a
        Console.WriteLine("Способ а)");
        double d = b;
        b = c;
        c = a;
        a = d;
        Console.WriteLine($"Новые числа: {a}, {b}, {c}");
        //b
        Console.WriteLine("Способ б)");
        double d1 = b1;
        b1 = a1;
        a1 = c1;
        c1 = d1;
        Console.WriteLine($"Новые числа: {a1}, {b1}, {c1}");
    }
}