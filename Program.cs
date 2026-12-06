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
                        ShowAbout();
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
                        Console.Write("Кількість днів (рядків, від 1 до 20): ");
                        if (!int.TryParse(Console.ReadLine(), out int rows) || rows < 1 || rows > 20)
                        {
                            Console.WriteLine("Кількість днів має бути цілим числом від 1 до 20.");
                            Pause();
                            break;
                        }

                        Console.Write("Кількість типів місць (стовпців, від 1 до 20): ");
                        if (!int.TryParse(Console.ReadLine(), out int columns) || columns < 1 || columns > 20)
                        {
                            Console.WriteLine("Кількість типів має бути цілим числом від 1 до 20.");
                            Pause();
                            break;
                        }

                        int[,] bookedHours = new int[rows, columns];
                        int[] rowTotals = new int[rows];
                        int[] columnTotals = new int[columns];
                        int grandTotal = 0;
                        bool inputIsValid = true;

                        for (int row = 0; row < rows && inputIsValid; row++)
                        {
                            for (int column = 0; column < columns; column++)
                            {
                                Console.Write($"День {row + 1}, тип місця {column + 1} — заброньовано годин (0–24): ");
                                if (!int.TryParse(Console.ReadLine(), out int hours) || hours < 0 || hours > 24)
                                {
                                    Console.WriteLine("Кількість годин має бути цілим числом від 0 до 24. Таблицю не побудовано.");
                                    inputIsValid = false;
                                    break;
                                }

                                bookedHours[row, column] = hours;
                                rowTotals[row] += hours;
                                columnTotals[column] += hours;
                                grandTotal += hours;
                            }
                        }

                        if (!inputIsValid)
                        {
                            Pause();
                            break;
                        }

                        Console.WriteLine();
                        Console.Write("{0,14}", "День / тип");
                        for (int column = 0; column < columns; column++)
                        {
                            Console.Write($"{("Тип " + (column + 1)),10}");
                        }
                        Console.WriteLine("{0,12}", "Разом");

                        for (int row = 0; row < rows; row++)
                        {
                            Console.Write($"{("День " + (row + 1)),14}");
                            for (int column = 0; column < columns; column++)
                            {
                                Console.Write($"{bookedHours[row, column],10}");
                            }
                            Console.WriteLine($"{rowTotals[row],12}");
                        }

                        Console.Write("{0,14}", "Разом");
                        for (int column = 0; column < columns; column++)
                        {
                            Console.Write($"{columnTotals[column],10}");
                        }
                        Console.WriteLine($"{grandTotal,12}");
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

        static void ShowAbout()
        {
            Console.WriteLine("Тема: Коворкінг.");
            Console.WriteLine("Головна сутність: бронювання місця.");
            Console.WriteLine("Поля бронювання:");
            Console.WriteLine("номер — int; назва місця — string; код типу — int;");
            Console.WriteLine("орендар — string; дата — DateTime; кількість годин — int;");
            Console.WriteLine("ціна за годину — double; чи сплачено — bool.");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
