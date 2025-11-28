// Програма для розв'язання квадратного рівняння ax² + bx + c = 0
// Обчислює дискримінант і знаходить дійсні або комплексні корені
using System;

namespace QuadraticEquationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Розв'язання квадратного рівняння ax² + bx + c = 0");

            Console.Write("Введіть коефіцієнт a: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть коефіцієнт b: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть коефіцієнт c: ");
            double c = Convert.ToDouble(Console.ReadLine());

            if (a == 0)
            {
                Console.WriteLine("Це не квадратне рівняння (a = 0)");
                if (b == 0)
                {
                    if (c == 0)
                        Console.WriteLine("Рівняння має безліч розв'язків");
                    else
                        Console.WriteLine("Рівняння не має розв'язків");
                }
                else
                {
                    double x = -c / b;
                    Console.WriteLine($"Лінійне рівняння має один корінь: x = {x:F2}");
                }
            }
            else
            {
                double discriminant = b * b - 4 * a * c;
                Console.WriteLine($"Дискримінант D = {discriminant:F2}");

                if (discriminant > 0)
                {
                    double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                    Console.WriteLine($"Рівняння має два дійсних корені:");
                    Console.WriteLine($"x₁ = {x1:F2}");
                    Console.WriteLine($"x₂ = {x2:F2}");
                }
                else if (discriminant == 0)
                {
                    double x = -b / (2 * a);
                    Console.WriteLine($"Рівняння має один корінь: x = {x:F2}");
                }
                else
                {
                    Console.WriteLine("Рівняння не має дійсних коренів");
                    double realPart = -b / (2 * a);
                    double imaginaryPart = Math.Sqrt(-discriminant) / (2 * a);
                    Console.WriteLine($"Комплексні корені:");
                    Console.WriteLine($"x₁ = {realPart:F2} + {imaginaryPart:F2}i");
                    Console.WriteLine($"x₂ = {realPart:F2} - {imaginaryPart:F2}i");
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}