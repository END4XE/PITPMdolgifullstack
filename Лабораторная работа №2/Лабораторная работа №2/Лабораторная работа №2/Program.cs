using System;
using System.Globalization;
using System.Text;

namespace LabWork2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Лабораторная работа №2 (Вариант 12) ===");
                Console.WriteLine("1. Вычислить f(x) = sqrt(x^2 - 0.25) / (x + 1)");
                Console.WriteLine("2. Проверить строку на соответствие формату ИНН");
                Console.WriteLine("3. Выполнить автоматический прогон всех тестов из отчета");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        RunFunctionInteractive();
                        break;
                    case "2":
                        RunInnInteractive();
                        break;
                    case "3":
                        RunAllTests();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }

        // Задание 5.1 (Вариант 12): f(x) = sqrt(x^2 - 0.25) / (x + 1)
        // ОДЗ: (-inf; -1) U (-1; -0.5] U [0.5; +inf)
        public static bool TryCalculateFunction(double x, out double result, out string error)
        {
            if (Math.Abs(x + 1.0) < 1e-12)
            {
                result = double.NaN;
                error = "Вычисление невозможно (деление на ноль)";
                return false;
            }

            double underRoot = x * x - 0.25;
            if (underRoot < 0)
            {
                result = double.NaN;
                error = "Вычисление невозможно (отрицательное подкоренное выражение)";
                return false;
            }

            result = Math.Sqrt(underRoot) / (x + 1.0);
            error = string.Empty;
            return true;
        }

        // Задание 5.2 (Вариант 12 -> 5 по циклу): проверка формата ИНН (10 или 12 цифр)
        public static bool IsValidInnFormat(string? input)
        {
            if (string.IsNullOrEmpty(input))
                return false;

            if (input.Length != 10 && input.Length != 12)
                return false;

            foreach (char c in input)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }

        static void RunFunctionInteractive()
        {
            Console.Write("Введите значение x: ");
            string? raw = Console.ReadLine()?.Trim().Replace(',', '.');

            if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double x))
            {
                Console.WriteLine("Некорректный ввод числа.");
                return;
            }

            if (TryCalculateFunction(x, out double res, out string error))
            {
                string formatted = Math.Abs(res) < 1e-12 ? "0" : res.ToString("F4", new CultureInfo("ru-RU"));
                Console.WriteLine($"Результат: f({x.ToString(new CultureInfo("ru-RU"))}) = {formatted}");
            }
            else
            {
                Console.WriteLine(error);
            }
        }

        static void RunInnInteractive()
        {
            Console.Write("Введите строку для проверки формата ИНН: ");
            string? input = Console.ReadLine();

            if (IsValidInnFormat(input))
                Console.WriteLine("Результат: Соответствует формату ИНН.");
            else
                Console.WriteLine("Результат: Не соответствует формату ИНН.");
        }

        static void RunAllTests()
        {
            var ru = new CultureInfo("ru-RU");

            Console.WriteLine("\n--- Тестирование 5.1: Метод граничных значений ---");
            double[] testX = { -1.01, -1.0, -0.99, -0.51, -0.5, -0.49, 0.0, 0.49, 0.5, 0.51 };
            for (int i = 0; i < testX.Length; i++)
            {
                double x = testX[i];
                if (TryCalculateFunction(x, out double res, out string err))
                {
                    string val = Math.Abs(res) < 1e-12 ? "0" : res.ToString("F4", ru);
                    Console.WriteLine($"{i + 1,2}. x = {x.ToString(ru),6} -> {val}");
                }
                else
                {
                    Console.WriteLine($"{i + 1,2}. x = {x.ToString(ru),6} -> {err}");
                }
            }

            Console.WriteLine("\n--- Тестирование 5.2: Метод классов эквивалентности (ИНН) ---");
            string[] testInn =
            {
                "7707083893",
                "500100732259",
                "",
                "123456789",
                "12345678901",
                "1234567890123",
                "770708389a",
                "7707 08389",
                "7707-08389"
            };
            for (int i = 0; i < testInn.Length; i++)
            {
                string s = testInn[i];
                string display = string.IsNullOrEmpty(s) ? "(пусто)" : s;
                string status = IsValidInnFormat(s) ? "Соответствует" : "Не соответствует";
                Console.WriteLine($"{i + 1,2}. \"{display}\" -> {status}");
            }
        }
    }
}
