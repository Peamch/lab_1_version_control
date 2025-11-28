// Програма для знаходження неперервного ділянки з 10 елементів з максимальною сумою
// У масиві з 180 елементів зі значеннями від 0 до 100
using System;

namespace MaxSumSubarrayApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Створює масив з 180 елементів
            int[] array = new int[180];
            Random random = new Random();

            Console.WriteLine("Генеруємо масив з 180 елементів (діапазон 0-100):");

            // Заповнює масив випадковими числами від 0 до 100
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(0, 101); // 0 включно, 101 виключно
            }

            // Бере перші 20 елементів для перевірки
            Console.WriteLine("Перші 20 елементів масиву:");
            for (int i = 0; i < 20; i++)
            {
                Console.Write($"{array[i]} ");
                if ((i + 1) % 10 == 0) Console.WriteLine();
            }
            Console.WriteLine("...");

            // Знаходк неперервну ділянку з 10 елементів з максимальною сумою
            int maxSum = 0;
            int maxSumIndex = 0;

            // Обчислює суму перших 10 елементів
            int currentSum = 0;
            for (int i = 0; i < 10; i++)
            {
                currentSum += array[i];
            }

            maxSum = currentSum;
            maxSumIndex = 0;

            for (int i = 1; i <= array.Length - 10; i++)
            {
                currentSum = currentSum - array[i - 1] + array[i + 9];

                if (currentSum > maxSum)
                {
                    maxSum = currentSum;
                    maxSumIndex = i;
                }
            }

            Console.WriteLine($"\nРезультати пошуку:");
            Console.WriteLine($"Максимальна сума 10 послідовних елементів: {maxSum}");
            Console.WriteLine($"Початковий індекс ділянки: {maxSumIndex}");
            Console.WriteLine($"Кінцевий індекс ділянки: {maxSumIndex + 9}");

            Console.WriteLine($"\nЕлементи знайденої ділянки:");
            for (int i = maxSumIndex; i < maxSumIndex + 10; i++)
            {
                Console.Write($"[{i}] {array[i]}  ");
            }
            Console.WriteLine();

            // Перевіряє правильність обчислення суми
            int verificationSum = 0;
            for (int i = maxSumIndex; i < maxSumIndex + 10; i++)
            {
                verificationSum += array[i];
            }
            Console.WriteLine($"\nПеревірка: сума елементів = {verificationSum}");

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}