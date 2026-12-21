using EduCenter.Exceptions;
using EduCenter.Models;
using EduCenter.Repositories;
using Microsoft.VisualBasic;

namespace EduCenter.Services
{
    public class PaymentService
    {
        private readonly IRepository<Payment> _payments;
        private readonly IRepository<Student> _students;

        public PaymentService(IRepository<Payment> payments, IRepository<Student> students)
        {
            _payments = payments;
            _students = students;
        }

        // Оплаты одного студента, по порядку месяцев
        public async Task<IReadOnlyList<Payment>> GetByStudentAsync(int studentId)
        {
            var student = await _students.GetByIdAsync(studentId);
            if (student == null)
                throw new NotFoundException($"Студент {studentId} не найден");

            var all = await _payments.GetAllAsync();
            return all
                .Where(p => p.StudentId == studentId)
                .OrderBy(p => p.Year)
                .ThenBy(p => p.Month)
                .ToList();
        }

        // Все оплаты за месяц
        public async Task<IReadOnlyList<Payment>> GetByMonthAsync(int year, int month)
        {
            var all = await _payments.GetAllAsync();
            return all
                .Where(p => p.Year == year && p.Month == month)
                .ToList();
        }

        public async Task<Payment> AddAsync(Payment payment)
        {
            var student = await _students.GetByIdAsync(payment.StudentId);
            if (student == null)
                throw new NotFoundException($"Студент {payment.StudentId} не найден");

            if (!student.IsActive)
                throw new ValidationException("Студент неактивен — оплату внести нельзя");

            if (payment.Amount <= 0)
                throw new ValidationException("Сумма должна быть больше 0");

            if (payment.Year < 2020 || payment.Year > 2100)
                throw new ValidationException("Год должен быть от 2020 до 2100");

            if (payment.Month < 1 || payment.Month > 12)
                throw new ValidationException("Месяц должен быть от 1 до 12");

            if (payment.Comment != null && payment.Comment.Length > 200)
                throw new ValidationException("Комментарий не длиннее 200 символов");

            payment.PaidAt = DateTime.Now;
            return await _payments.AddAsync(payment);
        }

        public async Task DeleteAsync(int id)
        {
            var payment = await _payments.GetByIdAsync(id);
            if (payment == null)
                throw new NotFoundException($"Оплата {id} не найдена");

            await _payments.DeleteAsync(id);
        }
    }
}