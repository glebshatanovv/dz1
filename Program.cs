using System;

class Program
{
    static void Main(string[] args)
    {
        Random rnd = new Random();
        for (int i = 0; i < 4; i++)
        {
            int number =  rnd.Next(1, 101);
            Console.WriteLine(number);
        }
    }
}