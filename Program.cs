using System;
class Program
{
    static void Main(string[] args)
    {
        int n = 143249; // секунды
        Console.WriteLine($"полных часов прошло с начала суток: {(n/3600)%24}");
        Console.WriteLine($"полных минут прошло с начала очередного часа: {(n/60)%60}" );
        Console.WriteLine($"полных секунд прошло с начала очередной минуты: {(n%60)}");
    }
}