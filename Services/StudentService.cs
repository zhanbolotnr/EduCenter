using System.Text.RegularExpressions;
using EduCenter.Exceptions;
using EduCenter.Models;
using EduCenter.Repositories;

namespace EduCenter.Services
{
    public class StudentService
    {
        private readonly IRepository<Student> _students;
        private readonly IRepository<StudyGroup> _groups;
        private readonly IRepository<Payment> _payments;

        public StudentService(
            IRepository<Student> students,
            IRepository<StudyGroup> groups,
            IRepository<Payment> payments)
        {
            _students = students;
            _groups = groups;
            _payments = payments;
        }

        public async Task<IReadOnlyList<Student>> GetAllAsync()
        {
            var students = await _students.GetAllAsync();
            return students.OrderBy(s => s.FullName).ToList();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            var student = await _students.GetByIdAsync(id);

            if (student == null)
                throw new NotFoundException($"Студент {id} не найден");

            return student;
        }
        public async Task<Student> AddAsync(Student student)
        {
            await ValidateAsync(student);

            student.IsActive = true;
            student.CreatedAt = DateTime.Now;

            return await _students.AddAsync(student);
        }

        public async Task UpdateAsync(Student student)
        {
            await ValidateAsync(student);
            await _students.UpdateAsync(student);
        }

        public async Task<bool> HasPaymentsAsync(int studentId)
        {
            var payments = await _payments.GetAllAsync();
            return payments.Any(p => p.StudentId == studentId);
        }

        public async Task DeactivateAsync(int id)
        {
            var student = await GetByIdAsync(id);
            student.IsActive = false;
            await _students.UpdateAsync(student);
        }

        public async Task DeleteAsync(int id)
        {
            await GetByIdAsync(id);

            if (await HasPaymentsAsync(id))
                throw new ValidationException("У студента есть оплаты");

            await _students.DeleteAsync(id);
        }

        private async Task ValidateAsync(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.FullName) || student.FullName.Trim().Length < 3)
                throw new ValidationException("ФИО должно быть не короче 3 символов");

            if (!Regex.IsMatch(student.Phone, @"^\+996\d{9}$"))
                throw new ValidationException("Телефон должен быть в формате +996XXXXXXXXX");

            var students = await _students.GetAllAsync();

            if (students.Any(s => s.Phone == student.Phone && s.Id != student.Id))
                throw new ValidationException("Студент с таким телефоном уже есть");

            var group = await _groups.GetByIdAsync(student.GroupId);

            if (group == null)
                throw new NotFoundException($"Группа {student.GroupId} не найдена");
        }

        public async Task<IReadOnlyList<Student>> SearchAsync(string? query, int? groupId)
        {
            IEnumerable<Student> result = await GetAllAsync();   // уже по ФИО

            if (!string.IsNullOrWhiteSpace(query))
                result = result.Where(s => s.FullName.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase));

            if (groupId != null)
                result = result.Where(s => s.GroupId == groupId);

            return result.ToList();
        }
    }
}