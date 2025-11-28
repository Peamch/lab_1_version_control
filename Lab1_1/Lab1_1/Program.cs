// Програма для пошуку заданого рядкового фрагменту в масиві рядків
// Використовує метод IndexOf для знаходження позиції підрядка
using System;

namespace StringSearchApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Введіть кількість рядків:");
            int n = Convert.ToInt32(Console.ReadLine());

            string[] strings = new string[n];

            Console.WriteLine("Введіть рядки:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Рядок {i + 1}: ");
                strings[i] = Console.ReadLine();
            }

            Console.WriteLine("Введіть фрагмент для пошуку:");
            string searchFragment = Console.ReadLine();

            Console.WriteLine("\nРезультати пошуку:");
            bool found = false;

            for (int i = 0; i < strings.Length; i++)
            {
                if (strings[i].IndexOf(searchFragment) != -1)
                {
                    Console.WriteLine($"Знайдено в рядку {i + 1}: \"{strings[i]}\"");
                    Console.WriteLine($"Позиція початку фрагменту: {strings[i].IndexOf(searchFragment)}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Фрагмент не знайдено в жодному рядку.");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}