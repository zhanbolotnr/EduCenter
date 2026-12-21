using EduCenter.Models;
using EduCenter.Repositories;
using EduCenter.Services;
using EduCenter.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.Unicode;

// Репозитории: каждый со своим файлом
var groupRepo = new JsonRepository<StudyGroup>("data/groups.json");
var studentRepo = new JsonRepository<Student>("data/students.json");
var paymentRepo = new JsonRepository<Payment>("data/payments.json");

// Сервисы
var groupService = new GroupService(groupRepo, studentRepo);
var studentService = new StudentService(studentRepo, groupRepo, paymentRepo);
var paymentService = new PaymentService(paymentRepo, studentRepo);
var reportService = new ReportService(groupRepo, studentRepo, paymentRepo);

// Меню
var groupMenu = new GroupMenu(groupService, studentService);
var studentMenu = new StudentMenu(studentService, groupService);
var paymentMenu = new PaymentMenu(paymentService, studentService);
/*var menu = new MainMenu(groupMenu, studentMenu, paymentMenu);*/
var reportMenu = new ReportMenu(reportService);
var menu = new MainMenu(groupMenu, studentMenu, paymentMenu, reportMenu);
await menu.RunAsync();