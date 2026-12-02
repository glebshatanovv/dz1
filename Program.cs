using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите большее основание трапеции:");
        int a =Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите меньшее основание трапеции:");
        int b =Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите высоту трапеции:");
        int h =Convert.ToInt32(Console.ReadLine());
        double c = Math.Sqrt(((a - b) / 2) * ((a - b) / 2) + h * h);
        Console.WriteLine($"Периметр равен: {c*2 + a + b}");
    }
}