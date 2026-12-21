using EduCenter.Exceptions;
using EduCenter.Models;
using EduCenter.Repositories;

namespace EduCenter.Services
{
    public class ReportService
    {
        private readonly IRepository<StudyGroup> _groups;
        private readonly IRepository<Student> _students;
        private readonly IRepository<Payment> _payments;

        public ReportService(
            IRepository<StudyGroup> groups,
            IRepository<Student> students,
            IRepository<Payment> payments)
        {
            _groups = groups;
            _students = students;
            _payments = payments;
        }

        public async Task<IReadOnlyList<DebtorRow>> GetDebtorsAsync(int year, int month)
        {
            ValidatePeriod(year, month);

            var groups = await _groups.GetAllAsync();
            var students = await _students.GetAllAsync();
            var payments = await _payments.GetAllAsync();

            var lastDay = new DateOnly(year, month, DateTime.DaysInMonth(year, month));

            return students
                .Where(s => s.IsActive && DateOnly.FromDateTime(s.CreatedAt) <= lastDay)
                .Select(s =>
                {
                    var group = groups.FirstOrDefault(g => g.Id == s.GroupId);
                    decimal fee = group?.MonthlyFee ?? 0;

                    decimal paid = payments
                        .Where(p => p.StudentId == s.Id && p.Year == year && p.Month == month)
                        .Sum(p => p.Amount);

                    return new DebtorRow(s.FullName, group?.Name ?? "—", paid, fee - paid);
                })
                .Where(r => r.Debt > 0)
                .OrderByDescending(r => r.Debt)
                .ThenBy(r => r.FullName)
                .ToList();
        }

        public async Task<IReadOnlyList<IncomeRow>> GetIncomeAsync(int year, int month)
        {
            ValidatePeriod(year, month);

            var groups = await _groups.GetAllAsync();
            var students = await _students.GetAllAsync();
            var payments = await _payments.GetAllAsync();

            return payments
                .Where(p => p.Year == year && p.Month == month)
                .GroupBy(p =>
                {
                    var student = students.FirstOrDefault(s => s.Id == p.StudentId);
                    var group = groups.FirstOrDefault(g => g.Id == student?.GroupId);
                    return group?.Name ?? "—";
                })
                .Select(g => new IncomeRow(g.Key, g.Count(), g.Sum(p => p.Amount)))
                .OrderByDescending(r => r.Total)
                .ToList();
        }

        private static void ValidatePeriod(int year, int month)
        {
            if (year < 2020 || year > 2100)
                throw new ValidationException("Год должен быть от 2020 до 2100");

            if (month < 1 || month > 12)
                throw new ValidationException("Месяц должен быть от 1 до 12");
        }
    }
}