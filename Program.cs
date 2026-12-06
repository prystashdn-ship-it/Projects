using System;
using System.Globalization;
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
                        Console.WriteLine("Поля: номер, назва місця, код типу, орендар, дата, кількість годин, ціна за годину, ознака оплати.");
                        Pause();
                        break;

                    case "2":
                        Console.Write("Введіть ціну за одну годину оренди (грн): ");
                        if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out double hourlyRate) || hourlyRate <= 0 || double.IsInfinity(hourlyRate) || double.IsNaN(hourlyRate))
                        {
                            Console.WriteLine("Ціна має бути додатним числом.");
                            Pause();
                            break;
                        }

                        Console.Write("Початкова тривалість оренди (год): ");
                        if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out double from) || from <= 0 || double.IsInfinity(from) || double.IsNaN(from))
                        {
                            Console.WriteLine("Початкова тривалість має бути додатним числом.");
                            Pause();
                            break;
                        }

                        Console.Write("Кінцева тривалість оренди (год): ");
                        if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out double to) || to <= from || double.IsInfinity(to) || double.IsNaN(to))
                        {
                            Console.WriteLine("Кінцева тривалість має бути більшою за початкову.");
                            Pause();
                            break;
                        }

                        Console.Write("Крок (год): ");
                        if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out double step) || step <= 0 || double.IsInfinity(step) || double.IsNaN(step))
                        {
                            Console.WriteLine("Крок має бути додатним числом.");
                            Pause();
                            break;
                        }

                        double estimatedRows = Math.Floor((to - from) / step + 1e-9) + 1;
                        if (estimatedRows < 8)
                        {
                            Console.WriteLine("Для таблиці потрібно щонайменше 8 рядків. Зменште крок або збільште проміжок.");
                            Pause();
                            break;
                        }

                        Console.WriteLine();
                        Console.WriteLine("{0,12}{1,18}", "Години", "Вартість, грн");
                        for (double hours = from; hours <= to + 1e-9; hours += step)
                        {
                            double cost = hours * hourlyRate;
                            Console.WriteLine($"{hours,12:F2}{cost,18:F2}");
                        }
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
