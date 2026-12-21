using EduCenter.Exceptions;
using EduCenter.Models;
using EduCenter.Services;

namespace EduCenter.UI
{
    public class StudentMenu
    {
        private readonly StudentService _students;
        private readonly GroupService _groups;

        public StudentMenu(StudentService students, GroupService groups)
        {
            _students = students;
            _groups = groups;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Студенты ---");
                Console.WriteLine("1. Список");
                Console.WriteLine("2. Добавить");
                Console.WriteLine("3. Изменить");
                Console.WriteLine("4. Удалить");
                Console.WriteLine("5. Поиск");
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
                        case 5: await SearchAsync(); break;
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
        /*private async Task ShowAllAsync()
        {
            var students = await _students.GetAllAsync();   
            var groups = await _groups.GetAllAsync();

            if (students.Count == 0)
            {
                Console.WriteLine("Студентов пока нет");
                return;
            }

            foreach (var s in students)
            {
                var group = groups.FirstOrDefault(g => g.Id == s.GroupId);
                string groupName = group?.Name ?? "—";
                string status = s.IsActive ? "активен" : "неактивен";

                Console.WriteLine($"{s.Id}. {s.FullName} | {s.Phone} | {groupName} | {status}");
            }
        }*/

        private async Task AddAsync()
        {
            var student = new Student
            {
                FullName = ConsoleHelper.ReadRequired("ФИО: "),
                Phone = ConsoleHelper.ReadRequired("Телефон (+996XXXXXXXXX): "),
                GroupId = ConsoleHelper.ReadInt("Id группы: ")
            };

            var saved = await _students.AddAsync(student);
            Console.WriteLine($"Студент добавлен, Id: {saved.Id}");
        }

        private async Task EditAsync()
        {
            int id = ConsoleHelper.ReadInt("Id студента: ");
            var student = await _students.GetByIdAsync(id);

            Console.WriteLine("Enter — оставить как есть");
            student.FullName = ConsoleHelper.ReadOptional("ФИО", student.FullName);
            student.Phone = ConsoleHelper.ReadOptional("Телефон", student.Phone);
            student.GroupId = ConsoleHelper.ReadOptionalInt("Id группы", student.GroupId);

            await _students.UpdateAsync(student);
            Console.WriteLine("Студент изменён");
        }

        private async Task DeleteAsync()
        {
            int id = ConsoleHelper.ReadInt("Id студента: ");
            var student = await _students.GetByIdAsync(id);

            if (await _students.HasPaymentsAsync(id))
            {
                if (ConsoleHelper.Confirm("У студента есть оплаты. Перевести в неактивные?"))
                {
                    await _students.DeactivateAsync(id);
                    Console.WriteLine("Студент переведён в неактивные");
                }
                else
                {
                    Console.WriteLine("Отменено");
                }
                return;
            }

            if (!ConsoleHelper.Confirm($"Удалить студента «{student.FullName}»?"))
            {
                Console.WriteLine("Отменено");
                return;
            }

            await _students.DeleteAsync(id);
            Console.WriteLine("Студент удалён");
        }
        private async Task ShowAllAsync()
        {
            var students = await _students.GetAllAsync();
            await PrintAsync(students);
        }

        private async Task SearchAsync()
        {
            Console.Write("Часть ФИО (Enter — все): ");
            string? query = Console.ReadLine();
            int? groupId = ConsoleHelper.ReadNullableInt("Id группы (Enter — все): ");

            var students = await _students.SearchAsync(query, groupId);
            await PrintAsync(students);
        }

        private async Task PrintAsync(IReadOnlyList<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Студенты не найдены");
                return;
            }

            var groups = await _groups.GetAllAsync();

            foreach (var s in students)
            {
                var group = groups.FirstOrDefault(g => g.Id == s.GroupId);
                string groupName = group?.Name ?? "—";
                string status = s.IsActive ? "активен" : "неактивен";

                Console.WriteLine($"{s.Id}. {s.FullName} | {s.Phone} | {groupName} | {status}");
            }
        }
    }
}
