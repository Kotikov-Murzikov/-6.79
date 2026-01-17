
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        bool h = true;
        int p = n % 10;
        n /= 10;
        while (n > 0)
        {
            int c = n % 10;
            if (c < p)
            {
                h = false;
                break;
            }
            p = c;
            n /= 10;
        }

        Console.WriteLine($"{h}");
    }
}