using System;
using System.Collections.Generic;
using System.Text;

namespace EduCenter.UI
{
    public static class ConsoleHelper
    {
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? text = Console.ReadLine();

                if (int.TryParse(text, out int value))
                    return value;

                Console.WriteLine("Введите целое число");
            }
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? text = Console.ReadLine();

                if (decimal.TryParse(text, out decimal value))
                    return value;

                Console.WriteLine("Введите число");
            }
        }

        public static DateOnly ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? text = Console.ReadLine();

                if (DateOnly.TryParseExact(text, "dd.MM.yyyy", out DateOnly date))
                    return date;

                Console.WriteLine("Введите дату в формате дд.мм.гггг");
            }
        }

        public static string ReadRequired(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? text = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(text))
                    return text.Trim();

                Console.WriteLine("Поле обязательно");
            }
        }

        public static bool Confirm(string question)
        {
            Console.Write(question + " (д/н): ");
            string? answer = Console.ReadLine();

            return answer?.Trim().ToLower() == "д";
        }
        public static string ReadOptional(string prompt, string current)
        {
            Console.Write($"{prompt} [{current}]: ");
            string? text = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(text))
                return current;          // Enter: оставить как было

            return text.Trim();
        }

        public static decimal ReadOptionalDecimal(string prompt, decimal current)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}]: ");
                string? text = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(text))
                    return current;

                if (decimal.TryParse(text, out decimal value))
                    return value;

                Console.WriteLine("Введите число");
            }
        }
        public static DateOnly ReadOptionalDate(string prompt, DateOnly current)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current:dd.MM.yyyy}]: ");
                string? text = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(text))
                    return current;

                if (DateOnly.TryParseExact(text, "dd.MM.yyyy", out DateOnly date))
                    return date;

                Console.WriteLine("Введите дату в формате дд.мм.гггг");
            }
        }
        public static int ReadOptionalInt(string prompt, int current)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}]: ");
                string? text = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(text))
                    return current;

                if (int.TryParse(text, out int value))
                    return value;

                Console.WriteLine("Введите целое число");
            }
        }
        public static int? ReadNullableInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? text = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(text))
                    return null;             // Enter: без фильтра

                if (int.TryParse(text, out int value))
                    return value;

                Console.WriteLine("Введите целое число");
            }
        }
    }
}
