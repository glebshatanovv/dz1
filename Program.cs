using System;
class Program
{
    static void Main()
    {
        //a)
        Random random = new Random();
        int[] digits = new int[12];
        Console.Write("Штрихкод: ");
        for (int i = 0; i < 12; i++)
        {
            digits[i] = random.Next(0, 10);
            Console.Write(digits[i]);
        }
        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            if (i % 2 == 0)
                sum += digits[i];
            else
                sum += digits[i] * 3;
        }
        int control = (10 - sum % 10) % 10;
        Console.WriteLine(control);
        
        //b)
        Console.Write("Введите 12 цифр штрихкода: ");
        string code = Console.ReadLine();
        if (code.Length != 12 || !long.TryParse(code, out _))
        {
            Console.WriteLine("Ошибка! Нужно ввести 12 цифр.");
            return;
        }
        int sum1 = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit1 = code[i] - '0';
            if (i % 2 == 0)
                sum1 += digit1;
            else
                sum1 += digit1 * 3;
        }
        int control1 = (10 - sum1 % 10) % 10;
        Console.WriteLine("Контрольная цифра: " + control1);
        Console.WriteLine("Полный штрихкод: " + code + control1);
    }
}