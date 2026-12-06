using System;
using System.Text;

namespace Coworking
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Облік коворкінгу ===");
                Console.WriteLine("1 — про програму");
                Console.WriteLine("2 — табулювання вартості оренди");
                Console.WriteLine("3 — таблиця завантаженості");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Тема: Коворкінг.");
                        Console.WriteLine("Головна сутність: бронювання місця.");
                        Console.WriteLine("Поля: номер, назва місця, тип, орендар, дата, кількість годин, ціна за годину, оплата.");
                        Pause();
                        break;

                    case "2":
                        Console.WriteLine("Табулювання вартості оренди поки не зроблено.");
                        Pause();
                        break;

                    case "3":
                        Console.WriteLine("Таблицю завантаженості поки не зроблено.");
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
