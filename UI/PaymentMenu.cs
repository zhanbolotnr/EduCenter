using EduCenter.Exceptions;
using EduCenter.Models;
using EduCenter.Services;

namespace EduCenter.UI
{
    public class PaymentMenu
    {
        private readonly PaymentService _payments;
        private readonly StudentService _students;

        public PaymentMenu(PaymentService payments, StudentService students)
        {
            _payments = payments;
            _students = students;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Оплаты ---");
                Console.WriteLine("1. Внести оплату");
                Console.WriteLine("2. Оплаты студента");
                Console.WriteLine("3. Оплаты за месяц");
                Console.WriteLine("4. Удалить оплату");
                Console.WriteLine("0. Назад");

                int choice = ConsoleHelper.ReadInt("Выберите пункт: ");

                try
                {
                    switch (choice)
                    {
                        case 1: await AddAsync(); break;
                        case 2: await ShowByStudentAsync(); break;
                        case 3: await ShowByMonthAsync(); break;
                        case 4: await DeleteAsync(); break;
                        case 0: return;
                        default: Console.WriteLine("Нет такого пункта"); break;
                    }
                }
                catch (ValidationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (NotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private async Task AddAsync()
        {
            var payment = new Payment
            {
                StudentId = ConsoleHelper.ReadInt("Id студента: "),
                Amount = ConsoleHelper.ReadDecimal("Сумма: "),
                Year = ConsoleHelper.ReadInt("Год: "),
                Month = ConsoleHelper.ReadInt("Месяц (1-12): ")
            };

            Console.Write("Комментарий (Enter — без комментария): ");
            string? comment = Console.ReadLine();
            payment.Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();

            var saved = await _payments.AddAsync(payment);
            Console.WriteLine($"Оплата внесена, Id: {saved.Id}");
        }

        private async Task ShowByStudentAsync()
        {
            int studentId = ConsoleHelper.ReadInt("Id студента: ");
            var payments = await _payments.GetByStudentAsync(studentId);

            if (payments.Count == 0)
            {
                Console.WriteLine("Оплат нет");
                return;
            }

            foreach (var p in payments)
                Console.WriteLine($"{p.Id}. {p.Month:00}.{p.Year} | {p.Amount} сом | внесено {p.PaidAt:dd.MM.yyyy} | {p.Comment}");

            Console.WriteLine($"Итого: {payments.Sum(p => p.Amount)} сом");
        }

        private async Task ShowByMonthAsync()
        {
            int year = ConsoleHelper.ReadInt("Год: ");
            int month = ConsoleHelper.ReadInt("Месяц (1-12): ");

            var payments = await _payments.GetByMonthAsync(year, month);
            var students = await _students.GetAllAsync();

            if (payments.Count == 0)
            {
                Console.WriteLine("Оплат за этот месяц нет");
                return;
            }

            foreach (var p in payments)
            {
                var student = students.FirstOrDefault(s => s.Id == p.StudentId);
                string name = student?.FullName ?? "—";
                Console.WriteLine($"{p.Id}. {name} | {p.Amount} сом | {p.Comment}");
            }

            Console.WriteLine($"Итого: {payments.Count} оплат на {payments.Sum(p => p.Amount)} сом");
        }

        private async Task DeleteAsync()
        {
            int id = ConsoleHelper.ReadInt("Id оплаты: ");

            if (!ConsoleHelper.Confirm($"Удалить оплату {id}?"))
            {
                Console.WriteLine("Отменено");
                return;
            }

            await _payments.DeleteAsync(id);   // нет такой → NotFoundException
            Console.WriteLine("Оплата удалена");
        }
    }
}