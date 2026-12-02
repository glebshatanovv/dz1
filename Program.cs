using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Гарри: Привет!");
        Console.WriteLine("Дневник: Как тебя зовут? ");
        string name = Console.ReadLine();
        Console.WriteLine($"Дневник: Привет,{name}!");
        Console.WriteLine("Гарри: Ты что-нибудь знаешь о Тайной комнате?");
        Console.WriteLine("Дневник: Да.");
        Console.WriteLine("Гарри: Можешь рассказать?");
        Console.WriteLine("Дневник: Нет.");
        Thread.Sleep(5000);
        Console.WriteLine("Дневник: Но могу показать!");
        Random random = new Random();
        Console.ForegroundColor = (ConsoleColor)random.Next(1, 16);
        Console.WriteLine("Тайная комната открыта!");
    }
}