using EduCenter.Exceptions;
using EduCenter.Models;
using EduCenter.Services;

namespace EduCenter.UI
{
    public class GroupMenu
    {
        private readonly GroupService _groups;
        private readonly StudentService _students;

        public GroupMenu(GroupService groups, StudentService students)
        {
            _groups = groups;
            _students = students;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Группы ---");
                Console.WriteLine("1. Список");
                Console.WriteLine("2. Добавить");
                Console.WriteLine("3. Изменить");
                Console.WriteLine("4. Удалить");
                Console.WriteLine("0. Назад");

                int choice = ConsoleHelper.ReadInt("Выберите пункт: ");

                try
                {
                    switch (choice)
                    {
                        case 1: await ShowAllAsync(); break;
                        case 2: await AddAsync(); break;
                        case 3: await EditAsync(); break;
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

        private async Task ShowAllAsync()
        {
            var groups = await _groups.GetAllAsync();
            var students = await _students.GetAllAsync();

            if (groups.Count == 0)
            {
                Console.WriteLine("Групп пока нет");
                return;
            }

            foreach (var g in groups)
            {
                int active = students.Count(s => s.GroupId == g.Id && s.IsActive);
                Console.WriteLine($"{g.Id}. {g.Name} | {g.Teacher} | {g.MonthlyFee} сом | активных студентов: {active}");
            }
        }

        private async Task AddAsync()
        {
            var group = new StudyGroup
            {
                Name = ConsoleHelper.ReadRequired("Название: "),
                Teacher = ConsoleHelper.ReadRequired("Преподаватель: "),
                MonthlyFee = ConsoleHelper.ReadDecimal("Цена в месяц: "),
                StartDate = ConsoleHelper.ReadDate("Дата старта (дд.мм.гггг): ")
            };
             var saved = await _groups.AddAsync(group);
            Console.WriteLine($"Группа добавлена, Id: {saved.Id}");
        }
        private async Task EditAsync()
        {
            int id = ConsoleHelper.ReadInt("Id группы: ");
            var group = await _groups.GetByIdAsync(id);   // нет такой → NotFoundException

            Console.WriteLine("Enter — оставить как есть");
            group.Name = ConsoleHelper.ReadOptional("Название", group.Name);
            group.Teacher = ConsoleHelper.ReadOptional("Преподаватель", group.Teacher);
            group.MonthlyFee = ConsoleHelper.ReadOptionalDecimal("Цена в месяц", group.MonthlyFee);
            group.StartDate = ConsoleHelper.ReadOptionalDate("Дата старта", group.StartDate);

            await _groups.UpdateAsync(group);
            Console.WriteLine("Группа изменена");
        }

        private async Task DeleteAsync()
        {
            int id = ConsoleHelper.ReadInt("Id группы: ");
            var group = await _groups.GetByIdAsync(id);

            if (!ConsoleHelper.Confirm($"Удалить группу «{group.Name}»?"))
            {
                Console.WriteLine("Отменено");
                return;
            }

            await _groups.DeleteAsync(id);   // есть студенты → ValidationException
            Console.WriteLine("Группа удалена");
        }
    }
}