using EduCenter.Exceptions;
using EduCenter.Services;

namespace EduCenter.UI
{
    public class ReportMenu
    {
        private readonly ReportService _reports;

        public ReportMenu(ReportService reports)
        {
            _reports = reports;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Отчёты ---");
                Console.WriteLine("1. Должники за месяц");
                Console.WriteLine("2. Доход за месяц");
                Console.WriteLine("0. Назад");

                int choice = ConsoleHelper.ReadInt("Выберите пункт: ");

                try
                {
                    switch (choice)
                    {
                        case 1: await ShowDebtorsAsync(); break;
                        case 2: await ShowIncomeAsync(); break;
                        case 0: return;
                        default: Console.WriteLine("Нет такого пункта"); break;
                    }
                }
                catch (ValidationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private async Task ShowDebtorsAsync()
        {
            int year = ConsoleHelper.ReadInt("Год: ");
            int month = ConsoleHelper.ReadInt("Месяц (1-12): ");

            var rows = await _reports.GetDebtorsAsync(year, month);

            if (rows.Count == 0)
            {
                Console.WriteLine("Должников нет");
                return;
            }

            Console.WriteLine($"Должники за {month:00}.{year}:");
            int n = 1;
            foreach (var r in rows)
            {
                Console.WriteLine($"{n}. {r.FullName} | {r.GroupName} | долг {r.Debt} сом");
                n++;
            }

            Console.WriteLine($"Должников: {rows.Count}, общий долг: {rows.Sum(r => r.Debt)} сом");
        }

        private async Task ShowIncomeAsync()
        {
            int year = ConsoleHelper.ReadInt("Год: ");
            int month = ConsoleHelper.ReadInt("Месяц (1-12): ");

            var rows = await _reports.GetIncomeAsync(year, month);

            if (rows.Count == 0)
            {
                Console.WriteLine("Оплат за этот месяц нет");
                return;
            }

            Console.WriteLine($"Доход за {month:00}.{year}:");
            foreach (var r in rows)
                Console.WriteLine($"{r.GroupName} | оплат: {r.Count} | {r.Total} сом");

            Console.WriteLine($"Итого: {rows.Sum(r => r.Count)} оплат на {rows.Sum(r => r.Total)} сом");
        }
    }
}
