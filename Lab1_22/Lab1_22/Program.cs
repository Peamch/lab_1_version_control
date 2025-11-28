// Програма для обчислення факторіалу числа n!
// Використовує BigInteger для роботи з великими числами
using System;
using System.Numerics;

namespace FactorialApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Обчислення факторіалу числа");
            Console.Write("Введіть число n: ");

            string input = Console.ReadLine();
            int n = Convert.ToInt32(input);

            if (n < 0)
            {
                Console.WriteLine("Факторіал визначений тільки для невід'ємних чисел!");
            }
            else if (n == 0 || n == 1)
            {
                Console.WriteLine($"{n}! = 1");
            }
            else
            {
                // Використовує BigInteger для великих чисел
                BigInteger factorial = CalculateFactorial(n);
                Console.WriteLine($"{n}! = {factorial}");

                Console.WriteLine($"\nОбчислення покроково:");
                BigInteger result = 1;
                for (int i = 1; i <= n; i++)
                {
                    result *= i;
                    Console.WriteLine($"{i}! = {result}");
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }

        // Метод для обчислення факторіалу ітеративним способом
        static BigInteger CalculateFactorial(int n)
        {
            if (n <= 1)
                return 1;

            BigInteger result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}