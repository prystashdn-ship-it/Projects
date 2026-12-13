using System;
using System.Globalization;
using System.Text;

namespace Coworking
{
    internal class Program
    {
        const int Capacity = 100;
        static int[] bookingIds = new int[Capacity];
        static string[] workspaceNames = new string[Capacity];
        static int[] typeCodes = new int[Capacity];
        static string[] tenants = new string[Capacity];
        static DateTime[] bookingDates = new DateTime[Capacity];
        static int[] hoursCounts = new int[Capacity];
        static double[] hourlyRates = new double[Capacity];
        static bool[] isPaidFlags = new bool[Capacity];
        static int count = 0;
        static int nextId = 1;

        const int CatCapacity = 20;
        static int[] catIds = new int[CatCapacity];
        static string[] catNames = new string[CatCapacity];
        static bool[] catActive = new bool[CatCapacity];
        static int catCount = 0;
        static int nextCatId = 1;
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            const int Capacity = 100;
            double[] hourlyRates = new double[Capacity];
            int ratesCount = 0;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(); Pause(); break;
                    case "3": ShowOccupancyTable(); Pause(); break;
                    case "4":
                        double newRate = ReadDouble("Введіть погодинну ставку (грн): ", 0, 1000000);
                        AddValue(hourlyRates, ref ratesCount, newRate, Capacity);
                        Pause();
                        break;
                    case "5": ShowValues(hourlyRates, ratesCount); Pause(); break;
                    case "6":
                        FindMaximum(hourlyRates, ratesCount, out double maximum, out int maximumIndex);
                        if (maximumIndex == -1)
                            Console.WriteLine("Масив порожній — найбільшого значення немає.");
                        else
                            Console.WriteLine($"Найбільша ставка: {maximum:F2} грн; її номер: {maximumIndex + 1}.");
                        Pause();
                        break;
                    case "7": ShowPassingDemo(); Pause(); break;
                    case "8":
                        ShowValues(hourlyRates, ratesCount);
                        if (ratesCount > 0)
                        {
                            int numberToRemove = ReadInt("Введіть номер ставки для видалення: ", 1, ratesCount);
                            RemoveAt(hourlyRates, ref ratesCount, numberToRemove - 1);
                        }
                        else Console.WriteLine("Немає значень для видалення.");
                        Pause();
                        break;
                    case "9":
                        CalculateStatistics(hourlyRates, ratesCount, out double sum, out double average);
                        if (ratesCount == 0)
                            Console.WriteLine("Масив порожній — статистику обчислити неможливо.");
                        else
                        {
                            Console.WriteLine($"Кількість ставок: {ratesCount}");
                            Console.WriteLine($"Сума: {sum:F2} грн");
                            Console.WriteLine($"Середнє значення: {average:F2} грн");
                        }
                        Pause();
                        break;
                    case "10": AddBooking(); Pause(); break;
                    case "11": SearchBookingByText(); Pause(); break;
                    case "12": SearchBookingByRange(); Pause(); break;
                    case "13": UpdateBooking(); Pause(); break;
                    case "0": running = false; Console.WriteLine("До побачення."); break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене. Додати значення неможливо.");
                return;
            }
            values[count] = newValue;
            count++;
            Console.WriteLine("Погодинну ставку додано.");
        }

        static void ShowValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив поки порожній.");
                return;
            }
            Console.WriteLine("№        Погодинна ставка, грн");
            for (int i = 0; i < count; i++)
                Console.WriteLine($"{i + 1,-8}{values[i],12:F2}");
        }

        static void FindMaximum(double[] values, int count, out double maximum, out int index)
        {
            maximum = 0;
            index = -1;
            if (count <= 0) return;

            maximum = values[0];
            index = 0;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > maximum)
                {
                    maximum = values[i];
                    index = i;
                }
            }
        }

        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++) sum += values[i];
            average = count > 0 ? sum / count : 0;
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Неправильний номер. Масив не змінено.");
                return;
            }
            for (int i = index; i < count - 1; i++) values[i] = values[i + 1];
            count--;
            Console.WriteLine("Ставку видалено.");
        }

        static void ChangeIntegerWithoutRef(int value)
        {
            value += 100;
            Console.WriteLine($"Усередині методу int дорівнює {value}.");
        }

        static void ChangeArrayElement(double[] values)
        {
            if (values.Length > 0) values[0] += 100;
        }

        static void ShowPassingDemo()
        {
            int price = 50;
            Console.WriteLine($"До виклику методу int: {price}");
            ChangeIntegerWithoutRef(price);
            Console.WriteLine($"Після виклику методу int: {price} — значення не змінилося.");

            double[] demoPrices = { 50, 70, 90 };
            Console.WriteLine($"До зміни масиву: {demoPrices[0]:F2}");
            ChangeArrayElement(demoPrices);
            Console.WriteLine($"Після зміни масиву: {demoPrices[0]:F2} — елемент змінився.");
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Облік коворкінгу ===");
            Console.WriteLine("1 — про програму");
            Console.WriteLine("2 — табулювання вартості оренди");
            Console.WriteLine("3 — таблиця завантаженості");
            Console.WriteLine("4 — додати погодинну ставку");
            Console.WriteLine("5 — показати всі ставки");
            Console.WriteLine("6 — знайти найбільшу ставку");
            Console.WriteLine("7 — дослід передавання за значенням і посиланням");
            Console.WriteLine("8 — видалити ставку за номером");
            Console.WriteLine("9 — статистика ставок");
            Console.WriteLine("10 — Бронювання місця");
            Console.WriteLine("11 — пошук бронювань за текстом");
            Console.WriteLine("12 — пошук бронювань за ціною");
            Console.WriteLine("13 — змінити бронювання");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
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

        
        static double CalculateCost(double hours, double hourlyRate)
        {
            return hours * hourlyRate;
        }

        
        static void PrintDurationTable(double start, double end, double step)
        {
            Console.WriteLine("\nТривалість оренди:");
            Console.WriteLine("{0,12}", "Години");
            for (double hours = start; hours <= end + 1e-9; hours += step)
            {
                Console.WriteLine($"{hours,12:F2}");
            }
        }

        static void ShowCostTable()
        {
            double hourlyRate = ReadDouble("Введіть ціну за одну годину оренди (грн): ", 0.01, 1000000);
            double from = ReadDouble("Початкова тривалість оренди (год): ", 0.01, 9999.99);
            double to = ReadDouble("Кінцева тривалість оренди (год): ", from + 0.01, 10000);
            double step = ReadDouble("Крок (год): ", 0.01, 10000);

            double estimatedRows = Math.Floor((to - from) / step + 1e-9) + 1;
            if (estimatedRows < 8 || estimatedRows > 1000)
            {
                Console.WriteLine("Для таблиці потрібно від 8 до 1000 рядків. Змініть межі або крок.");
                return;
            }

            PrintDurationTable(from, to, step);
            Console.WriteLine("\nВартість оренди:");
            Console.WriteLine("{0,12}{1,18}", "Години", "Вартість, грн");
            for (double hours = from; hours <= to + 1e-9; hours += step)
            {
                double cost = CalculateCost(hours, hourlyRate);
                Console.WriteLine($"{hours,12:F2}{cost,18:F2}");
            }
        }

        static void ShowOccupancyTable()
        {
            int rows = ReadInt("Кількість днів (рядків, від 1 до 20): ", 1, 20);
            int columns = ReadInt("Кількість типів місць (стовпців, від 1 до 20): ", 1, 20);

            int[,] bookedHours = new int[rows, columns];
            int[] rowTotals = new int[rows];
            int[] columnTotals = new int[columns];
            int grandTotal = 0;

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int hours = ReadInt($"День {row + 1}, тип місця {column + 1} — заброньовано годин (0–24): ", 0, 24);
                    bookedHours[row, column] = hours;
                    rowTotals[row] += hours;
                    columnTotals[column] += hours;
                    grandTotal += hours;
                }
            }

            Console.WriteLine();
            Console.Write("{0,14}", "День / тип");
            for (int column = 0; column < columns; column++)
                Console.Write($"{("Тип " + (column + 1)),10}");
            Console.WriteLine("{0,12}", "Разом");

            for (int row = 0; row < rows; row++)
            {
                Console.Write($"{("День " + (row + 1)),14}");
                for (int column = 0; column < columns; column++)
                    Console.Write($"{bookedHours[row, column],10}");
                Console.WriteLine($"{rowTotals[row],12}");
            }

            Console.Write("{0,14}", "Разом");
            for (int column = 0; column < columns; column++)
                Console.Write($"{columnTotals[column],10}");
            Console.WriteLine($"{grandTotal,12}");
        }

        
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
                    || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введіть коректне число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
        static void AddBooking()
        {
            if (count >= Capacity)
            {
                Console.WriteLine("Сховище заповнене. Додати бронювання неможливо.");
                return;
            }

            string workspaceName = ReadText("Назва місця: ");
            int typeCode = ReadInt("Код типу (1–10): ", 1, 10);
            string tenant = ReadText("Орендар: ");
            DateTime bookingDate = ReadDate("Дата (дд.мм.рррр): ");
            int hours = ReadInt("Кількість годин (1–24): ", 1, 24);
            double rate = ReadDouble("Ціна за годину (грн): ", 0, 1000000);
            bool isPaid = ReadBool("Чи сплачено (так/ні): ");

            bookingIds[count] = nextId;
            workspaceNames[count] = workspaceName;
            typeCodes[count] = typeCode;
            tenants[count] = tenant;
            bookingDates[count] = bookingDate;
            hoursCounts[count] = hours;
            hourlyRates[count] = rate;
            isPaidFlags[count] = isPaid;

            count++;
            nextId++;

            Console.WriteLine($"Додано бронювання №{bookingIds[count - 1]}.");
        }
        static int FindBookingIndexById(int[] ids, int itemCount, int id)
        {
            for (int i = 0; i < itemCount; i++)
            {
                if (ids[i] == id)
                    return i;
            }
            return -1;
        }

        static void SearchBookingByText()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            string query = ReadText("Введіть частину назви місця або орендаря: ");
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (workspaceNames[i].Contains(query) || tenants[i].Contains(query))
                {
                    if (found == 0)
                        Console.WriteLine($"{"№",4}{"Місце",-20}{"Тип",5}{"Орендар",-20}{"Дата",12}{"Год",5}{"Ціна",10}{"Оплата",8}");

                    string paidText = isPaidFlags[i] ? "так" : "ні";
                    Console.WriteLine($"{bookingIds[i],4}{workspaceNames[i],-20}{typeCodes[i],5}{tenants[i],-20}{bookingDates[i],12:dd.MM.yyyy}{hoursCounts[i],5}{hourlyRates[i],10:F2}{paidText,8}");
                    found++;
                }
            }

            if (found == 0)
                Console.WriteLine("Збігів не знайдено.");
            else
                Console.WriteLine($"\nЗнайдено записів: {found}.");
        }
        static void SearchBookingByRange()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            double minRate = ReadDouble("Мінімальна ціна за годину (грн): ", 0, 1000000);
            double maxRate = ReadDouble("Максимальна ціна за годину (грн): ", 0, 1000000);

            if (minRate > maxRate)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (hourlyRates[i] >= minRate && hourlyRates[i] <= maxRate)
                {
                    if (found == 0)
                        Console.WriteLine($"{"№",4}{"Місце",-20}{"Тип",5}{"Орендар",-20}{"Дата",12}{"Год",5}{"Ціна",10}{"Оплата",8}");

                    string paidText = isPaidFlags[i] ? "так" : "ні";
                    Console.WriteLine($"{bookingIds[i],4}{workspaceNames[i],-20}{typeCodes[i],5}{tenants[i],-20}{bookingDates[i],12:dd.MM.yyyy}{hoursCounts[i],5}{hourlyRates[i],10:F2}{paidText,8}");
                    found++;
                }
            }

            if (found == 0)
                Console.WriteLine("Записів у вказаному діапазоні не знайдено.");
            else
                Console.WriteLine($"\nЗнайдено записів: {found}.");
        }
        static void UpdateBooking()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть номер бронювання для зміни: ", 1, int.MaxValue);
            int index = FindBookingIndexById(bookingIds, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Бронювання №{id} не знайдено.");
                return;
            }

            Console.Write($"Назва місця [{workspaceNames[index]}]: ");
            string nameInput = (Console.ReadLine() ?? "").Trim();
            if (nameInput.Length > 0)
                workspaceNames[index] = nameInput;

            Console.Write($"Код типу [{typeCodes[index]}] (1–10): ");
            string typeInput = (Console.ReadLine() ?? "").Trim();
            if (typeInput.Length > 0)
            {
                if (int.TryParse(typeInput, out int newType) && newType >= 1 && newType <= 10)
                    typeCodes[index] = newType;
                else
                    Console.WriteLine("Некоректний код типу — поле залишено без змін.");
            }

            Console.Write($"Орендар [{tenants[index]}]: ");
            string tenantInput = (Console.ReadLine() ?? "").Trim();
            if (tenantInput.Length > 0)
                tenants[index] = tenantInput;

            Console.Write($"Дата [{bookingDates[index]:dd.MM.yyyy}] (дд.мм.рррр): ");
            string dateInput = (Console.ReadLine() ?? "").Trim();
            if (dateInput.Length > 0)
            {
                if (DateTime.TryParseExact(dateInput, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate))
                    bookingDates[index] = newDate;
                else
                    Console.WriteLine("Некоректна дата — поле залишено без змін.");
            }

            Console.Write($"Кількість годин [{hoursCounts[index]}] (1–24): ");
            string hoursInput = (Console.ReadLine() ?? "").Trim();
            if (hoursInput.Length > 0)
            {
                if (int.TryParse(hoursInput, out int newHours) && newHours >= 1 && newHours <= 24)
                    hoursCounts[index] = newHours;
                else
                    Console.WriteLine("Некоректна кількість годин — поле залишено без змін.");
            }

            Console.Write($"Ціна за годину [{hourlyRates[index]:F2}]: ");
            string rateInput = (Console.ReadLine() ?? "").Trim();
            if (rateInput.Length > 0)
            {
                if (double.TryParse(rateInput, NumberStyles.Float, CultureInfo.CurrentCulture, out double newRate)
                    && !double.IsNaN(newRate) && !double.IsInfinity(newRate)
                    && newRate >= 0 && newRate <= 1000000)
                    hourlyRates[index] = newRate;
                else
                    Console.WriteLine("Некоректна ціна — поле залишено без змін.");
            }

            string currentPaid = isPaidFlags[index] ? "так" : "ні";
            Console.Write($"Чи сплачено [{currentPaid}] (так/ні): ");
            string paidInput = (Console.ReadLine() ?? "").Trim().ToLower();
            if (paidInput.Length > 0)
            {
                if (paidInput == "так" || paidInput == "т")
                    isPaidFlags[index] = true;
                else if (paidInput == "ні" || paidInput == "н")
                    isPaidFlags[index] = false;
                else
                    Console.WriteLine("Некоректне значення — поле залишено без змін.");
            }

            Console.WriteLine($"Бронювання №{id} оновлено.");
        }
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length > 0)
                    return input;

                Console.WriteLine("Помилка: поле не може бути порожнім.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    return date;

                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (answer == "так" || answer == "т")
                    return true;
                if (answer == "ні" || answer == "н")
                    return false;

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }
    }
}
