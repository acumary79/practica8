using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Task1()
        {
            Console.Write("Введите длину прямоугольника: ");
            if (!double.TryParse(Console.ReadLine(), out double length))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }

            Console.Write("Введите ширину прямоугольника: ");
            if (!double.TryParse(Console.ReadLine(), out double width))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }

            if (length <= 0 || width <= 0)
            {
                Console.WriteLine("Ошибка: длина и ширина должны быть положительными.");
                return;
            }

            double perimeter = CalculatePerimeter(length, width);
            Console.WriteLine($"Периметр прямоугольника: {perimeter:F2}");
        }

        static double CalculatePerimeter(double length, double width)
        {
            return 2 * (length + width);
        }

        // 2
        static void Task2()
        {
            Console.Write("Введите строку: ");
            string inputString = Console.ReadLine();

            if (string.IsNullOrEmpty(inputString))
            {
                Console.WriteLine("Ошибка: строка пуста или null.");
                return;
            }

            Console.Write("Введите минимальную длину: ");
            if (!int.TryParse(Console.ReadLine(), out int minLength) || minLength <= 0)
            {
                Console.WriteLine("Ошибка: минимальная длина должна быть положительным числом.");
                return;
            }

            bool isLongEnough = IsStringLongEnough(inputString, minLength);

            if (isLongEnough)
                Console.WriteLine($"Строка '{inputString}' достаточно длинная.");
            else
                Console.WriteLine($"Строка '{inputString}' слишком короткая.");
        }

        static bool IsStringLongEnough(string input, int minLength)
        {
            return input.Length >= minLength;
        }

        // 3
        static void Task3()
        {
            Console.Write("Введите число: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }

            Console.Write("Введите величину увеличения: ");
            if (!int.TryParse(Console.ReadLine(), out int increment) || increment < 0)
            {
                Console.WriteLine("Ошибка: величина увеличения должна быть неотрицательной.");
                return;
            }

            Console.WriteLine($"До увеличения: {number}");
            IncreaseNumber(ref number, increment);
            Console.WriteLine($"После увеличения: {number}");
        }

        static void IncreaseNumber(ref int num, int increment)
        {
            num += increment;
        }

        // 4
        static void Task4()
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine();

            if (!SplitIntoWords(input, out string firstWord, out int wordCount))
            {
                Console.WriteLine("Ошибка: строка пуста или содержит только пробелы.");
                return;
            }

            Console.WriteLine($"Первое слово: {firstWord}");
            Console.WriteLine($"Количество слов: {wordCount}");
        }

        static bool SplitIntoWords(string input, out string firstWord, out int wordCount)
        {
            firstWord = string.Empty;
            wordCount = 0;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            string[] words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0)
                return false;

            firstWord = words[0];
            wordCount = words.Length;
            return true;
        }

        // 5
        static void Task5()
        {
            Console.Write("Введите число n (0–20): ");
            if (!int.TryParse(Console.ReadLine(), out int n))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }

            if (n < 0 || n > 20)
            {
                Console.WriteLine("Ошибка: число должно быть в диапазоне 0–20.");
                return;
            }

            long factorial = CalculateFactorial(n);
            Console.WriteLine($"Факториал {n}! = {factorial}");
        }

        static long CalculateFactorial(int n)
        {
            long result = 1;
            for (int i = 1; i <= n; i++)
                result *= i;
            return result;
        }
    }
}
