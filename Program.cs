using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите число(>999):");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Число сотен: {(a%1000)/100}");
        Console.WriteLine($"Число тысяч: {(a%10000)/1000}");
    }
}