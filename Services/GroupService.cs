using EduCenter.Exceptions;
using EduCenter.Models;
using EduCenter.Repositories;

namespace EduCenter.Services
{
    public class GroupService
    {
        private readonly IRepository<StudyGroup> _groups;
        private readonly IRepository<Student> _students;

        public GroupService(IRepository<StudyGroup> groups, IRepository<Student> students)
        {
            _groups = groups;
            _students = students;
        }

        public async Task<IReadOnlyList<StudyGroup>> GetAllAsync()
        {
            return await _groups.GetAllAsync();
        }

        public async Task<StudyGroup> GetByIdAsync(int id)
        {
            var group = await _groups.GetByIdAsync(id); 
           
            if (group == null) 
                throw new NotFoundException($"Группа {id} не найдена"); 
            
            return group; 
        }
        public async Task<StudyGroup> AddAsync(StudyGroup group)
        {
            await ValidateAsync(group);              // сначала правила
            return await _groups.AddAsync(group);    // потом сохранение
        }

        public async Task UpdateAsync(StudyGroup group)
        {

            await ValidateAsync(group);
            await _groups.UpdateAsync(group);
        }

        public async Task DeleteAsync(int id)
        {
            await GetByIdAsync(id);   

            var students = await _students.GetAllAsync();
            int count = students.Count(s => s.GroupId == id);

            if (count > 0)
                throw new ValidationException($"В группе есть студенты: {count}. Сначала переведите их");
            await _groups.DeleteAsync(id);
        }

        private async Task ValidateAsync(StudyGroup group)
        {
            if (string.IsNullOrWhiteSpace(group.Name))
                throw new ValidationException("Название группы обязательно");

            if (string.IsNullOrWhiteSpace(group.Teacher))
                throw new ValidationException("Преподаватель обязателен");
                 
            if (group.MonthlyFee <= 0)
                throw new ValidationException("Цена должна быть больше 0");

            var all = await _groups.GetAllAsync();
            bool exists = all.Any(g => g.Id != group.Id
                && g.Name.Equals(group.Name, StringComparison.OrdinalIgnoreCase));
            if (exists)
                throw new ValidationException("Группа с таким названием уже есть");
        }
    }
}
