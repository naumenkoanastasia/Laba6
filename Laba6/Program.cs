
using System;

namespace ExceptionsLab
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n========== ГОЛОВНЕ МЕНЮ ==========");
                Console.WriteLine("1 - Перше завдання (робота з файлами)");
                Console.WriteLine("2 - Друге завдання (власні винятки)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1.Run();
                        break;

                    case "2":
                        Task2.Run();
                        break;

                    case "0":
                        Console.WriteLine("Програму завершено.");
                        return;

                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }
    }
}
