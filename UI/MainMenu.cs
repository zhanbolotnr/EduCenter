using System;
using System.Collections.Generic;
using System.Text;

namespace EduCenter.UI
{
        public class MainMenu
    {
        private readonly GroupMenu _groupMenu;
        private readonly StudentMenu _studentMenu;

        private readonly PaymentMenu _paymentMenu;
        private readonly ReportMenu _reportMenu;

        public MainMenu(GroupMenu groupMenu, StudentMenu studentMenu, PaymentMenu paymentMenu, ReportMenu reportMenu)
        {
            _groupMenu = groupMenu;
            _studentMenu = studentMenu;
            _paymentMenu = paymentMenu;
            _reportMenu = reportMenu;
        }


        public async Task RunAsync()
            {
                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("=== Учебный центр ===");
                    Console.WriteLine("1. Группы");
                    Console.WriteLine("2. Студенты");
                    Console.WriteLine("3. Оплаты");
                    Console.WriteLine("4. Отчёты");
                    Console.WriteLine("0. Выход");

                    int choice = ConsoleHelper.ReadInt("Выберите пункт: ");

                    try
                    {
                        switch (choice)
                        {
                        case 1:
                            await _groupMenu.RunAsync();
                            break;
                        case 2:
                            await _studentMenu.RunAsync();
                            break;
                        case 3:
                            await _paymentMenu.RunAsync();
                            break;
                        case 4:
                            await _reportMenu.RunAsync();
                            break;

                        case 0:
                                return;   // выход из RunAsync, программа закончится

                            default:
                                Console.WriteLine("Нет такого пункта");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
                    }
                } 
            }
        }
}
