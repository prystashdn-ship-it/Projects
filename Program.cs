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

        const int UserCapacity = 50;
        static int[] userIds = new int[UserCapacity];
        static string[] userLogins = new string[UserCapacity];
        static int[] passwordHashes = new int[UserCapacity];
        static string[] userFullNames = new string[UserCapacity];
        static string[] userRoles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static bool hasUnsavedChanges = false;

        static int currentUserIndex = -1;

        static void Main()
        {

            {
                Console.OutputEncoding = Encoding.UTF8;
                PrintDataPaths();
                LoadAllData();
                Console.WriteLine();

                bool programRunning = true;

                while (programRunning)
                {
                    currentUserIndex = Authenticate(ref programRunning);
                    if (!programRunning || currentUserIndex < 0)
                        break;

                    bool sessionRunning = true;
                    while (sessionRunning)
                    {
                        ShowRoleMenu();
                        string choice = Normalize(Console.ReadLine());
                        Console.WriteLine();

                        switch (choice)
                        {
                            case "1": ShowAllBookings(); Pause(); break;
                            case "2": AddBooking(); Pause(); break;
                            case "3": SearchBooking(); Pause(); break;
                            case "4": UpdateBooking(); Pause(); break;
                            case "5": DeleteBooking(); Pause(); break;
                            case "6": ShowSummaryTable(); Pause(); break;
                            case "7": SaveAllData(); Pause(); break;
                            case "8": LoadAllData(); Pause(); break;
                            case "9": ManageCsv(); Pause(); break;
                            case "10": ManageCategories(); Pause(); break;
                            case "11": ChangePassword(); Pause(); break;
                            case "12": ShowCharEncodingResearch(); Pause(); break;
                            case "13": sessionRunning = false; currentUserIndex = -1; break;
                            case "0": sessionRunning = false; programRunning = false; break;
                            default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                        }
                    }
                }

                ConfirmExitIfUnsaved();
            }

            static void SaveAllData()
            {
                SaveCategories();
                SaveBookings();
                SaveUsers();
                hasUnsavedChanges = false;
            }

            static void LoadAllData()
            {
                LoadCategories();
                LoadBookings();
                LoadUsers();
                hasUnsavedChanges = false;
            }

            static void ConfirmExitIfUnsaved()
            {
                if (!hasUnsavedChanges)
                    return;

                if (ReadBool("Є незбережені зміни. Зберегти перед виходом (так/ні): "))
                {
                    SaveAllData();
                }
            }

            static void SaveCategories()
            {
                string path = PathTo("categories.txt");
                string[] lines = new string[catCount];
                for (int i = 0; i < catCount; i++)
                {
                    lines[i] = catIds[i] + ";"
                        + catNames[i] + ";"
                        + catActive[i].ToString(CultureInfo.InvariantCulture);
                }

                try
                {
                    File.WriteAllLines(path, lines, Encoding.UTF8);
                    Console.WriteLine($"Збережено категорій: {catCount}.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не вдалося зберегти категорії: {ex.Message}");
                }
            }

            static void LoadCategories()
            {
                string path = PathTo("categories.txt");
                if (!File.Exists(path))
                {
                    Console.WriteLine("Файл довідника категорій не знайдено, починаємо з порожнього довідника.");
                    catCount = 0;
                    nextCatId = 1;
                    return;
                }

                string[] lines;
                try
                {
                    lines = File.ReadAllLines(path, Encoding.UTF8);
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не вдалося прочитати файл категорій: {ex.Message}");
                    return;
                }

                catCount = 0;
                int maxId = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0)
                        continue;
                    if (catCount >= CatCapacity)
                        break;

                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 3)
                        continue;

                    if (!int.TryParse(parts[0], out int id) || id <= 0)
                        continue;

                    string name = Normalize(parts[1]);
                    if (name.Length == 0 || name.Length > 50 || !IsValidTextField(name, 2))
                        continue;

                    bool duplicate = false;
                    for (int j = 0; j < catCount; j++)
                    {
                        if (string.Equals(catNames[j], name, StringComparison.OrdinalIgnoreCase))
                        {
                            duplicate = true;
                            break;
                        }
                    }
                    if (duplicate)
                        continue;

                    if (!bool.TryParse(parts[2], out bool active))
                        continue;

                    catIds[catCount] = id;
                    catNames[catCount] = name;
                    catActive[catCount] = active;

                    if (id > maxId)
                        maxId = id;

                    catCount++;
                }

                nextCatId = maxId + 1;
                Console.WriteLine($"Завантажено категорій: {catCount}.");
            }

            static void SaveUsers()
            {
                string path = PathTo("users.txt");
                string[] lines = new string[userCount];
                for (int i = 0; i < userCount; i++)
                {
                    lines[i] = userIds[i] + ";"
                        + userLogins[i] + ";"
                        + passwordHashes[i] + ";"
                        + userFullNames[i] + ";"
                        + userRoles[i] + ";"
                        + userActive[i].ToString(CultureInfo.InvariantCulture);
                }

                try
                {
                    File.WriteAllLines(path, lines, Encoding.UTF8);
                    Console.WriteLine($"Збережено користувачів: {userCount}.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не вдалося зберегти користувачів: {ex.Message}");
                }
            }

            static void LoadUsers()
            {
                string path = PathTo("users.txt");
                if (!File.Exists(path))
                {
                    Console.WriteLine("Файл користувачів не знайдено, створюємо адміністратора за замовчуванням.");
                    userCount = 0;
                    nextUserId = 1;
                    EnsureDefaultAdmin();
                    return;
                }

                string[] lines;
                try
                {
                    lines = File.ReadAllLines(path, Encoding.UTF8);
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не вдалося прочитати файл користувачів: {ex.Message}");
                    EnsureDefaultAdmin();
                    return;
                }

                userCount = 0;
                int maxId = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0)
                        continue;
                    if (userCount >= UserCapacity)
                        break;

                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 6)
                        continue;

                    if (!int.TryParse(parts[0], out int id) || id <= 0)
                        continue;

                    string login = Normalize(parts[1]);
                    if (login.Length < 3 || login.Length > 20 || login.Contains(" "))
                        continue;

                    bool loginExists = false;
                    for (int j = 0; j < userCount; j++)
                    {
                        if (string.Equals(userLogins[j], login, StringComparison.OrdinalIgnoreCase))
                        {
                            loginExists = true;
                            break;
                        }
                    }
                    if (loginExists)
                        continue;

                    if (!int.TryParse(parts[2], out int hash))
                        continue;

                    string fullName = Normalize(parts[3]);
                    if (fullName.Length < 2 || fullName.Length > 40 || !IsValidTextField(fullName, 2))
                        continue;

                    string role = Normalize(parts[4]);
                    if (role != "адміністратор" && role != "користувач")
                        continue;

                    if (!bool.TryParse(parts[5], out bool active))
                        continue;

                    userIds[userCount] = id;
                    userLogins[userCount] = login;
                    passwordHashes[userCount] = hash;
                    userFullNames[userCount] = fullName;
                    userRoles[userCount] = role;
                    userActive[userCount] = active;

                    if (id > maxId)
                        maxId = id;

                    userCount++;
                }

                nextUserId = maxId + 1;
                if (userCount == 0)
                {
                    EnsureDefaultAdmin();
                }
                Console.WriteLine($"Завантажено користувачів: {userCount}.");
            }

            static string PathTo(string fileName)
            {
                return Path.Combine(AppContext.BaseDirectory, fileName);
            }

            static void PrintDataPaths()
            {
                Console.WriteLine($"Шлях до бронювань: {PathTo("records.txt")}");
                Console.WriteLine($"Шлях до категорій: {PathTo("categories.txt")}");
                Console.WriteLine($"Шлях до користувачів: {PathTo("users.txt")}");
            }

            static void SaveBookings()
            {
                string path = PathTo("records.txt");
                string[] lines = new string[count];
                for (int i = 0; i < count; i++)
                {
                    lines[i] = bookingIds[i] + ";"
                        + workspaceNames[i] + ";"
                        + typeCodes[i] + ";"
                        + tenants[i] + ";"
                        + bookingDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
                        + hourlyRates[i].ToString(CultureInfo.InvariantCulture) + ";"
                        + hoursCounts[i] + ";"
                        + isPaidFlags[i].ToString(CultureInfo.InvariantCulture);
                }

                try
                {
                    File.WriteAllLines(path, lines, Encoding.UTF8);
                    Console.WriteLine($"Збережено бронювань: {count}.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не вдалося зберегти бронювання: {ex.Message}");
                }
            }

            static void LoadBookings()
            {
                string path = PathTo("records.txt");
                if (!File.Exists(path))
                {
                    Console.WriteLine("Файл бронювань не знайдено, починаємо з порожнього сховища.");
                    count = 0;
                    nextId = 1;
                    return;
                }

                string[] lines;
                try
                {
                    lines = File.ReadAllLines(path, Encoding.UTF8);
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не вдалося прочитати файл бронювань: {ex.Message}");
                    return;
                }

                count = 0;
                int maxId = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0)
                        continue;
                    if (count >= Capacity)
                        break;

                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 8)
                        continue;

                    if (!int.TryParse(parts[0], out int id) || id <= 0)
                        continue;

                    string name = Normalize(parts[1]);
                    if (name.Length == 0 || name.Length > 100 || !IsValidTextField(name, 2))
                        continue;

                    if (!int.TryParse(parts[2], out int typeCode) || typeCode <= 0)
                        continue;
                    if (FindCategoryIndexById(typeCode) < 0)
                        continue;

                    string tenant = Normalize(parts[3]);
                    if (tenant.Length == 0 || tenant.Length > 100 || !IsValidTextField(tenant, 2))
                        continue;

                    if (!DateTime.TryParseExact(parts[4], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                        continue;

                    if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double rate)
                        || double.IsNaN(rate) || double.IsInfinity(rate) || rate < 0 || rate > 1000000)
                        continue;

                    if (!int.TryParse(parts[6], out int hours) || hours < 1 || hours > 24)
                        continue;

                    if (!bool.TryParse(parts[7], out bool paid))
                        continue;

                    bookingIds[count] = id;
                    workspaceNames[count] = name;
                    typeCodes[count] = typeCode;
                    tenants[count] = tenant;
                    bookingDates[count] = date;
                    hourlyRates[count] = rate;
                    hoursCounts[count] = hours;
                    isPaidFlags[count] = paid;

                    if (id > maxId)
                        maxId = id;

                    count++;
                }

                nextId = maxId + 1;
                Console.WriteLine($"Завантажено бронювань: {count}.");
            }

            static int Authenticate(ref bool programRunning)
            {
                while (true)
                {
                    Console.WriteLine("=== Облік коворкінгу — Вхід ===");
                    Console.WriteLine("1 — увійти");
                    Console.WriteLine("2 — зареєструватися");
                    Console.WriteLine("0 — вихід");
                    Console.Write("Ваш вибір: ");
                    string choice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    if (choice == "1")
                    {
                        int idx = LoginUser();
                        if (idx >= 0)
                        {
                            Pause();
                            return idx;
                        }
                        Pause();
                    }
                    else if (choice == "2")
                    {
                        RegisterUser();
                        Pause();
                    }
                    else if (choice == "0")
                    {
                        programRunning = false;
                        return -1;
                    }
                    else
                    {
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                    }
                }
            }

            static void ShowRoleMenu()
            {
                string role = userRoles[currentUserIndex];
                Console.WriteLine($"=== Облік коворкінгу | Користувач: {userLogins[currentUserIndex]} ({role}) ===");
                Console.WriteLine("1 — показати всі бронювання");
                if (role == "адміністратор")
                {
                    Console.WriteLine("2 — додати бронювання");
                }
                Console.WriteLine("3 — знайти бронювання");
                if (role == "адміністратор")
                {
                    Console.WriteLine("4 — змінити бронювання");
                    Console.WriteLine("5 — видалити бронювання");
                }
                Console.WriteLine("6 — зведена таблиця");
                Console.WriteLine("7 — зберегти у файл");
                Console.WriteLine("8 — завантажити з файлу");
                Console.WriteLine("9 — експорт у CSV");
                if (role == "адміністратор")
                {
                    Console.WriteLine("10 — довідник типів місць");
                }
                Console.WriteLine("11 — змінити пароль");
                Console.WriteLine("12 — дослід кодів символів (ASCII / Unicode / UTF-8)");
                Console.WriteLine("13 — вийти з облікового запису");
                Console.WriteLine("0 — вихід з програми");
                Console.Write("Ваш вибір: ");
            }

            static void ManageCsv()
            {
                Console.WriteLine("1 — експортувати бронювання у CSV");
                Console.WriteLine("2 — імпортувати бронювання з CSV");
                int action = ReadInt("Ваш вибір: ", 1, 2);
                Console.WriteLine();

                if (action == 1)
                    ExportBookingsCsv();
                else
                    ImportBookingsCsv();
            }

            const string CsvSeparator = ";";

            static string EscapeCsv(string value)
            {
                if (value == null) return "";
                bool needsQuotes = value.Contains(CsvSeparator)
                    || value.Contains("\"")
                    || value.Contains("\n")
                    || value.Contains("\r");
                if (!needsQuotes) return value;
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            static void ExportBookingsCsv()
            {
                string path = PathTo("records.csv");
                string[] lines = new string[count + 1];
                lines[0] = string.Join(CsvSeparator,
                    "Номер", "Місце", "Тип", "Орендар", "Дата", "ЦінаЗаГодину", "Години", "Оплачено");

                for (int i = 0; i < count; i++)
                {
                    string typeLabel = CategoryName(typeCodes[i]);
                    lines[i + 1] = string.Join(CsvSeparator,
                        bookingIds[i].ToString(CultureInfo.InvariantCulture),
                        EscapeCsv(workspaceNames[i]),
                        EscapeCsv(typeLabel),
                        EscapeCsv(tenants[i]),
                        bookingDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                        hourlyRates[i].ToString("F2", CultureInfo.InvariantCulture),
                        hoursCounts[i].ToString(CultureInfo.InvariantCulture),
                        isPaidFlags[i].ToString(CultureInfo.InvariantCulture));
                }

                try
                {
                    File.WriteAllLines(path, lines, Encoding.UTF8);
                    Console.WriteLine($"Експортовано записів: {count}.");
                    Console.WriteLine($"Файл: {path}");
                }
                catch (DirectoryNotFoundException ex)
                {
                    Console.WriteLine($"Не знайдено каталог для файлу: {ex.Message}");
                }
                catch (UnauthorizedAccessException ex)
                {
                    Console.WriteLine($"Немає прав доступу до файлу: {ex.Message}");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Помилка запису файлу (можливо, файл відкритий в Excel): {ex.Message}");
                }
            }

            static bool SplitCsvLine(string line, string separator, out string[] fields)
            {
                fields = new string[8];
                int fieldIndex = 0;
                bool inQuotes = false;
                StringBuilder current = new StringBuilder();

                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];
                    if (inQuotes)
                    {
                        if (c == '"')
                        {
                            if (i + 1 < line.Length && line[i + 1] == '"')
                            {
                                current.Append('"');
                                i++;
                            }
                            else
                            {
                                inQuotes = false;
                            }
                        }
                        else
                        {
                            current.Append(c);
                        }
                    }
                    else
                    {
                        if (c == '"')
                        {
                            inQuotes = true;
                        }
                        else if (i + separator.Length <= line.Length && line.Substring(i, separator.Length) == separator)
                        {
                            if (fieldIndex >= fields.Length)
                            {
                                fieldIndex++;
                                i += separator.Length - 1;
                                current.Clear();
                                continue;
                            }
                            fields[fieldIndex] = current.ToString();
                            fieldIndex++;
                            current.Clear();
                            i += separator.Length - 1;
                        }
                        else
                        {
                            current.Append(c);
                        }
                    }
                }

                if (inQuotes)
                    return false;

                if (fieldIndex >= fields.Length)
                    return false;

                fields[fieldIndex] = current.ToString();
                fieldIndex++;

                return fieldIndex == 8;
            }

            static int ResolveCategoryCodeForImport(string rawType)
            {
                string cleaned = Normalize(rawType);
                if (cleaned.Length == 0)
                    return -1;

                if (int.TryParse(cleaned, out int code) && code > 0)
                {
                    int idx = FindCategoryIndexById(code);
                    if (idx >= 0)
                        return catIds[idx];
                }

                for (int i = 0; i < catCount; i++)
                {
                    if (string.Equals(Normalize(catNames[i]), cleaned, StringComparison.OrdinalIgnoreCase))
                        return catIds[i];
                }

                return -1;
            }

            static void ImportBookingsCsv()
            {
                if (!IsCurrentUserAdmin())
                {
                    Console.WriteLine("Відмовлено у доступі: імпорт доступний лише адміністратору.");
                    return;
                }

                string path = PathTo("records.csv");
                string[] lines;

                try
                {
                    lines = File.ReadAllLines(path, Encoding.UTF8);
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine($"Файл «{path}» не знайдено.");
                    return;
                }
                catch (DirectoryNotFoundException ex)
                {
                    Console.WriteLine($"Каталог для файлу не знайдено: {ex.Message}");
                    return;
                }
                catch (UnauthorizedAccessException ex)
                {
                    Console.WriteLine($"Немає прав на читання файлу: {ex.Message}");
                    return;
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не вдалося прочитати файл (можливо, він відкритий в Excel): {ex.Message}");
                    return;
                }

                Console.WriteLine("1 — додати прочитане до наявних записів");
                Console.WriteLine("2 — замінити наявні записи даними з файлу");
                int mode = ReadInt("Оберіть режим імпорту: ", 1, 2);

                int[] tempIds = new int[Capacity];
                string[] tempNames = new string[Capacity];
                int[] tempTypeCodes = new int[Capacity];
                string[] tempTenants = new string[Capacity];
                DateTime[] tempDates = new DateTime[Capacity];
                double[] tempRates = new double[Capacity];
                int[] tempHours = new int[Capacity];
                bool[] tempPaid = new bool[Capacity];
                int tempCount = 0;

                int startIndex = 0;
                if (mode == 1)
                {
                    for (int i = 0; i < count; i++)
                    {
                        tempIds[tempCount] = bookingIds[i];
                        tempNames[tempCount] = workspaceNames[i];
                        tempTypeCodes[tempCount] = typeCodes[i];
                        tempTenants[tempCount] = tenants[i];
                        tempDates[tempCount] = bookingDates[i];
                        tempRates[tempCount] = hourlyRates[i];
                        tempHours[tempCount] = hoursCounts[i];
                        tempPaid[tempCount] = isPaidFlags[i];
                        tempCount++;
                    }
                }

                int[] rejectedLineNums = new int[lines.Length];
                string[] rejectedReasons = new string[lines.Length];
                int rejectedCount = 0;

                int readRows = 0;
                int acceptedRows = 0;
                int overflowRows = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    string rawLine = lines[i];
                    if (rawLine.Trim().Length == 0)
                        continue;

                    readRows++;
                    int lineNumber = i + 1;

                    if (i == startIndex)
                    {
                        string firstToken = rawLine.Split(new[] { CsvSeparator }, StringSplitOptions.None)[0].Trim().Trim('"');
                        if (string.Equals(firstToken, "Номер", StringComparison.OrdinalIgnoreCase) || !int.TryParse(firstToken, out _))
                        {
                            startIndex = i + 1;
                            readRows--;
                            continue;
                        }
                    }

                    if (!SplitCsvLine(rawLine, CsvSeparator, out string[] parts))
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = "некоректна структура або кількість полів (очікується 8)";
                        rejectedCount++;
                        continue;
                    }

                    if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = $"«{parts[0]}» не є коректним номером";
                        rejectedCount++;
                        continue;
                    }

                    string placeName = Normalize(parts[1]);
                    if (placeName.Length < 2 || placeName.Length > 100 || !IsValidTextField(placeName, 2))
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = $"некоректна назва місця «{parts[1]}»";
                        rejectedCount++;
                        continue;
                    }

                    int resolvedTypeCode = ResolveCategoryCodeForImport(parts[2]);
                    if (resolvedTypeCode < 0)
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = $"невідомий тип місця «{parts[2]}»";
                        rejectedCount++;
                        continue;
                    }

                    string tenant = Normalize(parts[3]);
                    if (tenant.Length < 2 || tenant.Length > 100 || !IsValidTextField(tenant, 2))
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = $"некоректне ім'я орендаря «{parts[3]}»";
                        rejectedCount++;
                        continue;
                    }

                    if (!DateTime.TryParseExact(parts[4].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = $"дата «{parts[4].Trim()}» некоректна";
                        rejectedCount++;
                        continue;
                    }

                    if (!double.TryParse(parts[5].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double rate)
                        || double.IsNaN(rate) || double.IsInfinity(rate) || rate < 0 || rate > 1000000)
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = $"ціна «{parts[5].Trim()}» не є коректним числом";
                        rejectedCount++;
                        continue;
                    }

                    if (!int.TryParse(parts[6].Trim(), out int hours) || hours < 1 || hours > 24)
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = $"кількість годин «{parts[6].Trim()}» поза межами 1–24";
                        rejectedCount++;
                        continue;
                    }

                    string paidRaw = Normalize(parts[7]).ToLower();
                    bool paid;
                    if (paidRaw == "true" || paidRaw == "так" || paidRaw == "т" || paidRaw == "1")
                        paid = true;
                    else if (paidRaw == "false" || paidRaw == "ні" || paidRaw == "н" || paidRaw == "0")
                        paid = false;
                    else
                    {
                        rejectedLineNums[rejectedCount] = lineNumber;
                        rejectedReasons[rejectedCount] = $"ознака оплати «{parts[7]}» некоректна";
                        rejectedCount++;
                        continue;
                    }

                    if (tempCount >= Capacity)
                    {
                        overflowRows++;
                        continue;
                    }

                    bool duplicateId = false;
                    for (int k = 0; k < tempCount; k++)
                    {
                        if (tempIds[k] == id)
                        {
                            duplicateId = true;
                            break;
                        }
                    }
                    int assignedId = duplicateId ? (GetMaxBookingId(tempIds, tempCount) + 1) : id;

                    tempIds[tempCount] = assignedId;
                    tempNames[tempCount] = placeName;
                    tempTypeCodes[tempCount] = resolvedTypeCode;
                    tempTenants[tempCount] = tenant;
                    tempDates[tempCount] = date;
                    tempRates[tempCount] = rate;
                    tempHours[tempCount] = hours;
                    tempPaid[tempCount] = paid;
                    tempCount++;
                    acceptedRows++;
                }

                if (acceptedRows > 0 || mode == 2)
                {
                    count = 0;
                    int maxId = 0;
                    for (int i = 0; i < tempCount; i++)
                    {
                        bookingIds[i] = tempIds[i];
                        workspaceNames[i] = tempNames[i];
                        typeCodes[i] = tempTypeCodes[i];
                        tenants[i] = tempTenants[i];
                        bookingDates[i] = tempDates[i];
                        hourlyRates[i] = tempRates[i];
                        hoursCounts[i] = tempHours[i];
                        isPaidFlags[i] = tempPaid[i];
                        if (bookingIds[i] > maxId)
                            maxId = bookingIds[i];
                        count++;
                    }
                    nextId = maxId + 1;
                    hasUnsavedChanges = true;
                }

                Console.WriteLine($"\nПрочитано рядків: {readRows}");
                Console.WriteLine($"Прийнято: {acceptedRows}");
                Console.WriteLine($"Відкинуто: {rejectedCount}");
                for (int r = 0; r < rejectedCount; r++)
                {
                    Console.WriteLine($"  рядок {rejectedLineNums[r]}: {rejectedReasons[r]}");
                }
                if (overflowRows > 0)
                {
                    Console.WriteLine($"Поза межами сховища (місткість {Capacity}) залишилося рядків: {overflowRows}");
                }
            }

            static int GetMaxBookingId(int[] ids, int itemCount)
            {
                int max = 0;
                for (int i = 0; i < itemCount; i++)
                {
                    if (ids[i] > max)
                        max = ids[i];
                }
                return max;
            }

            static bool IsCurrentUserAdmin()
            {
                return currentUserIndex >= 0 && currentUserIndex < userCount && userRoles[currentUserIndex] == "адміністратор";
            }

            static bool RegisterUser()
            {
                if (userCount >= UserCapacity)
                {
                    Console.WriteLine("Досягнуто ліміт користувачів.");
                    return false;
                }

                string login;
                while (true)
                {
                    login = ReadValidatedText("Логін (без пробілів, мін. 3 символи): ", 3, 20);
                    if (login.Contains(" "))
                    {
                        Console.WriteLine("Помилка: логін не повинен містити пробілів.");
                        continue;
                    }
                    bool exists = false;
                    for (int i = 0; i < userCount; i++)
                    {
                        if (string.Equals(userLogins[i], login, StringComparison.OrdinalIgnoreCase))
                        {
                            exists = true;
                            break;
                        }
                    }
                    if (exists)
                    {
                        Console.WriteLine("Такий логін уже існує.");
                        return false;
                    }
                    break;
                }

                string password = ReadPassword("Пароль (мін. 4 символи): ");
                if (password.Length < 4)
                {
                    Console.WriteLine("Пароль закороткий.");
                    return false;
                }

                string fullName = ReadValidatedText("Прізвище та ім'я: ", 2, 40);

                userIds[userCount] = nextUserId++;
                userLogins[userCount] = login;
                passwordHashes[userCount] = PasswordHash(password);
                userFullNames[userCount] = fullName;
                userRoles[userCount] = "користувач";
                userActive[userCount] = true;
                userCount++;

                Console.WriteLine($"Користувача «{login}» зареєстровано з роллю «користувач».");
                hasUnsavedChanges = true;
                return true;
            }

            static int LoginUser()
            {
                Console.Write("Логін: ");
                string login = Normalize(Console.ReadLine());
                string password = ReadPassword("Пароль: ");
                int hash = PasswordHash(password);

                for (int i = 0; i < userCount; i++)
                {
                    if (string.Equals(userLogins[i], login, StringComparison.OrdinalIgnoreCase)
                        && passwordHashes[i] == hash
                        && userActive[i])
                    {
                        return i;
                    }
                }

                Console.WriteLine("Неправильний логін або пароль.");
                return -1;
            }

            static void ChangePassword()
            {
                if (currentUserIndex < 0)
                {
                    Console.WriteLine("Необхідно увійти в систему.");
                    return;
                }

                string currentPass = ReadPassword("Поточний пароль: ");
                if (PasswordHash(currentPass) != passwordHashes[currentUserIndex])
                {
                    Console.WriteLine("Неправильний поточний пароль.");
                    return;
                }

                string newPass1 = ReadPassword("Новий пароль (мін. 4 символи): ");
                if (newPass1.Length < 4)
                {
                    Console.WriteLine("Новий пароль закороткий.");
                    return;
                }

                string newPass2 = ReadPassword("Повторіть новий пароль: ");
                if (newPass1 != newPass2)
                {
                    Console.WriteLine("Паролі не збігаються.");
                    return;
                }

                passwordHashes[currentUserIndex] = PasswordHash(newPass1);
                Console.WriteLine("Пароль успішно змінено.");
                hasUnsavedChanges = true;
            }

            static void EnsureDefaultAdmin()
            {
                if (userCount > 0) return;
                userIds[userCount] = nextUserId++;
                userLogins[userCount] = "admin";
                passwordHashes[userCount] = PasswordHash("admin123");
                userFullNames[userCount] = "Адміністратор Системи";
                userRoles[userCount] = "адміністратор";
                userActive[userCount] = true;
                userCount++;
            }

            static int PasswordHash(string password)
            {
                int hash = 7;
                for (int i = 0; i < password.Length; i++)
                {
                    hash = hash * 31 + (int)password[i];
                }
                return hash;
            }

            static string ReadPassword(string prompt)
            {
                Console.Write(prompt);
                string password = "";
                while (true)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        return password;
                    }
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        if (password.Length > 0)
                        {
                            password = password.Substring(0, password.Length - 1);
                            Console.Write("\b \b");
                        }
                        continue;
                    }
                    if (!char.IsControl(key.KeyChar))
                    {
                        password += key.KeyChar;
                        Console.Write("*");
                    }
                }
            }

            static void ShowCharEncodingResearch()
            {
                Console.Write("Введіть рядок для дослідження: ");
                string text = Console.ReadLine() ?? "";
                if (text.Length == 0)
                {
                    Console.WriteLine("Рядок порожній.");
                    return;
                }

                Console.WriteLine($"\n{Fit("Символ", 10)} {"Код",10} {"Байт (UTF-8)",14}");
                int i = 0;
                while (i < text.Length)
                {
                    if (i + 1 < text.Length && char.IsSurrogatePair(text[i], text[i + 1]))
                    {
                        int codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                        string pair = text.Substring(i, 2);
                        int bytesCount = Encoding.UTF8.GetByteCount(pair);
                        Console.WriteLine($"{Fit(pair, 10)} {codePoint,10} {bytesCount,14}");
                        i += 2;
                    }
                    else
                    {
                        char c = text[i];
                        int code = (int)c;
                        int bytesCount = Encoding.UTF8.GetByteCount(c.ToString());
                        string displayChar = char.IsWhiteSpace(c) ? $"[{c}]" : c.ToString();
                        Console.WriteLine($"{Fit(displayChar, 10)} {code,10} {bytesCount,14}");
                        i++;
                    }
                }

                int totalBytes = Encoding.UTF8.GetByteCount(text);
                Console.WriteLine($"\nСимволів (Length): {text.Length}");
                Console.WriteLine($"Байтів у UTF-8: {totalBytes}");
            }

            static bool MatchesQuery(string fieldValue, string query, bool startsWithOnly)
            {
                if (startsWithOnly)
                    return fieldValue.StartsWith(query, StringComparison.OrdinalIgnoreCase);

                return fieldValue.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }

            static string Fit(string value, int width)
            {
                if (value == null) value = "";
                if (width <= 0) return "";
                if (value.Length <= width) return value.PadRight(width);
                if (width == 1) return "…";
                return value.Substring(0, width - 1) + "…";
            }

            static string Normalize(string? input)
            {
                if (input == null) return "";
                string result = input.Trim();
                while (result.Contains("  "))
                {
                    result = result.Replace("  ", " ");
                }
                return result;
            }

            static bool IsValidTextField(string value, int minLetters)
            {
                if (string.IsNullOrWhiteSpace(value)) return false;
                int letterCount = 0;
                for (int i = 0; i < value.Length; i++)
                {
                    char c = value[i];
                    if (char.IsLetter(c))
                    {
                        letterCount++;
                    }
                    else if (c != ' ' && c != '-' && c != '\'')
                    {
                        return false;
                    }
                }
                return letterCount >= minLetters;
            }

            static string ReadValidatedText(string prompt, int minLetters, int maxLength)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string value = Normalize(Console.ReadLine());
                    if (value.Length == 0)
                    {
                        Console.WriteLine("Помилка: поле не може бути порожнім.");
                        continue;
                    }
                    if (value.Length > maxLength)
                    {
                        Console.WriteLine($"Помилка: довжина не може перевищувати {maxLength} символів.");
                        continue;
                    }
                    if (!IsValidTextField(value, minLetters))
                    {
                        Console.WriteLine($"Помилка: дозволені лише літери, пробіли, дефіси та апострофи (щонайменше {minLetters} літери).");
                        continue;
                    }
                    return value;
                }
            }

            static void ShowAllBookings()
            {
                if (count == 0)
                {
                    Console.WriteLine("Сховище порожнє.");
                    return;
                }

                Console.WriteLine($"{"№",4} {Fit("Місце", 20)} {Fit("Тип", 16)} {Fit("Орендар", 20)} {"Дата",10} {"Год",4} {"Ціна",9} {"Оплата",6}");
                for (int i = 0; i < count; i++)
                {
                    string paidText = isPaidFlags[i] ? "так" : "ні";
                    string typeLabel = CategoryName(typeCodes[i]);
                    Console.WriteLine($"{bookingIds[i],4} {Fit(workspaceNames[i], 20)} {Fit(typeLabel, 16)} {Fit(tenants[i], 20)} {bookingDates[i],10:dd.MM.yyyy} {hoursCounts[i],4} {hourlyRates[i],9:F2} {paidText,6}");
                }
                Console.WriteLine($"\nУсього записів: {count}.");
            }

            static int ReadActiveCategoryCode(string prompt)
            {
                ShowCategories();
                while (true)
                {
                    int code = ReadInt(prompt, 1, int.MaxValue);
                    int idx = FindCategoryIndexById(code);
                    if (idx == -1)
                    {
                        Console.WriteLine("Помилка: категорії з таким кодом не існує.");
                        continue;
                    }
                    if (!catActive[idx])
                    {
                        Console.WriteLine("Помилка: ця категорія вимкнена.");
                        continue;
                    }
                    return code;
                }
            }

            static void AddBooking()
            {
                if (!IsCurrentUserAdmin())
                {
                    Console.WriteLine("Відмовлено у доступі: дія доступна лише адміністратору.");
                    return;
                }

                if (count >= Capacity)
                {
                    Console.WriteLine("Сховище заповнене. Додати бронювання неможливо.");
                    return;
                }

                if (catCount == 0)
                {
                    Console.WriteLine("Довідник типів місць порожній. Спочатку додайте тип місця.");
                    return;
                }

                string workspaceName = ReadValidatedText("Назва місця: ", 2, 100);
                int typeCode = ReadActiveCategoryCode("Код типу з довідника: ");
                string tenant = ReadValidatedText("Орендар: ", 2, 100);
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
                hasUnsavedChanges = true;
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

            static void SearchBooking()
            {
                if (count == 0)
                {
                    Console.WriteLine("Сховище порожнє.");
                    return;
                }

                Console.WriteLine("1 — пошук за текстом");
                Console.WriteLine("2 — пошук за ціною за годину");
                int mode = ReadInt("Оберіть спосіб пошуку: ", 1, 2);
                Console.WriteLine();

                if (mode == 1)
                    SearchBookingByText();
                else
                    SearchBookingByRange();
            }

            static void SearchBookingByText()
            {
                Console.Write("Введіть пошуковий запит: ");
                string query = Normalize(Console.ReadLine());
                if (query.Length == 0)
                {
                    Console.WriteLine("Порожній запит: пошук не виконано.");
                    return;
                }

                Console.WriteLine("1 — шукати будь-де в рядку");
                Console.WriteLine("2 — шукати лише з початку значення");
                int matchMode = ReadInt("Оберіть режим збігу: ", 1, 2);
                bool startsWithOnly = matchMode == 2;

                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    string typeLabel = CategoryName(typeCodes[i]);
                    bool matchWorkspace = MatchesQuery(workspaceNames[i], query, startsWithOnly);
                    bool matchTenant = MatchesQuery(tenants[i], query, startsWithOnly);
                    bool matchType = MatchesQuery(typeLabel, query, startsWithOnly);

                    if (matchWorkspace || matchTenant || matchType)
                    {
                        if (found == 0)
                            Console.WriteLine($"{"№",4} {Fit("Місце", 18)} {Fit("Тип", 14)} {Fit("Орендар", 18)} {"Дата",10} {"Год",4} {"Ціна",8} {"Оплата",6} {Fit("Збіг у полі", 22)}");

                        string matchedFields = "";
                        if (matchWorkspace) matchedFields += "назва місця";
                        if (matchTenant) matchedFields += (matchedFields.Length > 0 ? ", " : "") + "орендар";
                        if (matchType) matchedFields += (matchedFields.Length > 0 ? ", " : "") + "тип";

                        string paidText = isPaidFlags[i] ? "так" : "ні";
                        Console.WriteLine($"{bookingIds[i],4} {Fit(workspaceNames[i], 18)} {Fit(typeLabel, 14)} {Fit(tenants[i], 18)} {bookingDates[i],10:dd.MM.yyyy} {hoursCounts[i],4} {hourlyRates[i],8:F2} {paidText,6} {Fit(matchedFields, 22)}");
                        found++;
                    }
                }

                if (found == 0)
                    Console.WriteLine($"За запитом «{query}» збігів не знайдено.");
                else
                    Console.WriteLine($"\nЗнайдено записів: {found}.");
            }

            static void SearchBookingByRange()
            {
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
                            Console.WriteLine($"{"№",4} {Fit("Місце", 20)} {Fit("Тип", 16)} {Fit("Орендар", 20)} {"Дата",10} {"Год",4} {"Ціна",9} {"Оплата",6}");

                        string paidText = isPaidFlags[i] ? "так" : "ні";
                        string typeLabel = CategoryName(typeCodes[i]);
                        Console.WriteLine($"{bookingIds[i],4} {Fit(workspaceNames[i], 20)} {Fit(typeLabel, 16)} {Fit(tenants[i], 20)} {bookingDates[i],10:dd.MM.yyyy} {hoursCounts[i],4} {hourlyRates[i],9:F2} {paidText,6}");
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
                if (!IsCurrentUserAdmin())
                {
                    Console.WriteLine("Відмовлено у доступі: дія доступна лише адміністратору.");
                    return;
                }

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
                string nameInput = Normalize(Console.ReadLine());
                if (nameInput.Length > 0)
                {
                    if (nameInput.Length <= 100 && IsValidTextField(nameInput, 2))
                        workspaceNames[index] = nameInput;
                    else
                        Console.WriteLine("Некоректна назва місця — поле залишено без змін.");
                }

                Console.Write($"Код типу [{typeCodes[index]}]: ");
                string typeInput = Normalize(Console.ReadLine());
                if (typeInput.Length > 0)
                {
                    if (int.TryParse(typeInput, out int newType))
                    {
                        int catIdx = FindCategoryIndexById(newType);
                        if (catIdx >= 0 && catActive[catIdx])
                            typeCodes[index] = newType;
                        else
                            Console.WriteLine("Некоректний або вимкнений код типу — поле залишено без змін.");
                    }
                    else
                        Console.WriteLine("Некоректний код типу — поле залишено без змін.");
                }

                Console.Write($"Орендар [{tenants[index]}]: ");
                string tenantInput = Normalize(Console.ReadLine());
                if (tenantInput.Length > 0)
                {
                    if (tenantInput.Length <= 100 && IsValidTextField(tenantInput, 2))
                        tenants[index] = tenantInput;
                    else
                        Console.WriteLine("Некоректне ім'я орендаря — поле залишено без змін.");
                }

                Console.Write($"Дата [{bookingDates[index]:dd.MM.yyyy}] (дд.мм.рррр): ");
                string dateInput = Normalize(Console.ReadLine());
                if (dateInput.Length > 0)
                {
                    if (DateTime.TryParseExact(dateInput, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate))
                        bookingDates[index] = newDate;
                    else
                        Console.WriteLine("Некоректна дата — поле залишено без змін.");
                }

                Console.Write($"Кількість годин [{hoursCounts[index]}] (1–24): ");
                string hoursInput = Normalize(Console.ReadLine());
                if (hoursInput.Length > 0)
                {
                    if (int.TryParse(hoursInput, out int newHours) && newHours >= 1 && newHours <= 24)
                        hoursCounts[index] = newHours;
                    else
                        Console.WriteLine("Некоректна кількість годин — поле залишено без змін.");
                }

                Console.Write($"Ціна за годину [{hourlyRates[index]:F2}]: ");
                string rateInput = Normalize(Console.ReadLine());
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
                string paidInput = Normalize(Console.ReadLine()).ToLower();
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
                hasUnsavedChanges = true;
            }

            static void DeleteBooking()
            {
                if (!IsCurrentUserAdmin())
                {
                    Console.WriteLine("Відмовлено у доступі: дія доступна лише адміністратору.");
                    return;
                }

                if (count == 0)
                {
                    Console.WriteLine("Сховище порожнє.");
                    return;
                }

                int id = ReadInt("Введіть номер бронювання для видалення: ", 1, int.MaxValue);
                int index = FindBookingIndexById(bookingIds, count, id);
                if (index == -1)
                {
                    Console.WriteLine($"Бронювання №{id} не знайдено.");
                    return;
                }

                for (int i = index; i < count - 1; i++)
                {
                    bookingIds[i] = bookingIds[i + 1];
                    workspaceNames[i] = workspaceNames[i + 1];
                    typeCodes[i] = typeCodes[i + 1];
                    tenants[i] = tenants[i + 1];
                    bookingDates[i] = bookingDates[i + 1];
                    hoursCounts[i] = hoursCounts[i + 1];
                    hourlyRates[i] = hourlyRates[i + 1];
                    isPaidFlags[i] = isPaidFlags[i + 1];
                }

                count--;
                Console.WriteLine($"Бронювання №{id} видалено.");
                hasUnsavedChanges = true;
            }

            static void ManageCategories()
            {
                if (!IsCurrentUserAdmin())
                {
                    Console.WriteLine("Відмовлено у доступі: дія доступна лише адміністратору.");
                    return;
                }

                Console.WriteLine("1 — показати довідник типів місць");
                Console.WriteLine("2 — додати тип місця");
                Console.WriteLine("3 — увімкнути або вимкнути тип місця");
                int action = ReadInt("Ваш вибір: ", 1, 3);
                Console.WriteLine();

                if (action == 1)
                    ShowCategories();
                else if (action == 2)
                    AddCategory();
                else
                    ToggleCategory();
            }

            static int FindCategoryIndexById(int id)
            {
                for (int i = 0; i < catCount; i++)
                {
                    if (catIds[i] == id)
                        return i;
                }
                return -1;
            }

            static string CategoryName(int id)
            {
                int index = FindCategoryIndexById(id);
                if (index >= 0)
                    return catNames[index];

                return "(невідома)";
            }

            static void AddCategory()
            {
                if (catCount >= CatCapacity)
                {
                    Console.WriteLine("Довідник заповнений.");
                    return;
                }

                string name = ReadValidatedText("Назва категорії: ", 2, 50);
                for (int i = 0; i < catCount; i++)
                {
                    if (string.Equals(Normalize(catNames[i]), name, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Така категорія вже є у довіднику.");
                        return;
                    }
                }

                catIds[catCount] = nextCatId;
                catNames[catCount] = name;
                catActive[catCount] = true;
                catCount++;
                nextCatId++;

                Console.WriteLine($"Додано категорію №{catIds[catCount - 1]}.");
                hasUnsavedChanges = true;
            }

            static void ShowCategories()
            {
                if (catCount == 0)
                {
                    Console.WriteLine("Довідник категорій порожній.");
                    return;
                }

                Console.WriteLine($"{"Код",6} {Fit("Назва", 25)} {Fit("Стан", 12)}");
                for (int i = 0; i < catCount; i++)
                {
                    string state = catActive[i] ? "активна" : "вимкнена";
                    Console.WriteLine($"{catIds[i],6} {Fit(catNames[i], 25)} {Fit(state, 12)}");
                }
            }

            static void ToggleCategory()
            {
                if (catCount == 0)
                {
                    Console.WriteLine("Довідник категорій порожній.");
                    return;
                }

                ShowCategories();
                int id = ReadInt("Введіть код категорії для зміни стану: ", 1, int.MaxValue);
                int index = FindCategoryIndexById(id);
                if (index == -1)
                {
                    Console.WriteLine($"Категорію з кодом {id} не знайдено.");
                    return;
                }

                catActive[index] = !catActive[index];
                string state = catActive[index] ? "активовано" : "вимкнено";
                Console.WriteLine($"Категорію «{catNames[index]}» {state}.");
                hasUnsavedChanges = true;
            }

            static int[,] BuildSummaryGrid(bool sumHours)
            {
                int[,] grid = new int[catCount, 12];
                for (int k = 0; k < count; k++)
                {
                    int row = FindCategoryIndexById(typeCodes[k]);
                    int col = bookingDates[k].Month - 1;
                    if (row >= 0 && col >= 0 && col < 12)
                    {
                        if (sumHours)
                            grid[row, col] += hoursCounts[k];
                        else
                            grid[row, col]++;
                    }
                }
                return grid;
            }

            static void ShowSummaryTable()
            {
                if (catCount == 0)
                {
                    Console.WriteLine("Довідник категорій порожній.");
                    return;
                }
                if (count == 0)
                {
                    Console.WriteLine("Немає записів бронювань для зведеної таблиці.");
                    return;
                }

                int mode = ReadInt("Режим (1 — кількість бронювань, 2 — сума годин): ", 1, 2);
                bool sumHours = mode == 2;
                int[,] grid = BuildSummaryGrid(sumHours);

                int rows = grid.GetLength(0);
                int cols = grid.GetLength(1);
                int[] colTotals = new int[cols];
                int rowTotalsSum = 0;
                int colTotalsSum = 0;
                int grandTotal = 0;

                Console.WriteLine(sumHours ? "\nЗведена таблиця (кількість годин):" : "\nЗведена таблиця (кількість бронювань):");
                Console.Write($"{Fit("Категорія", 22)}");
                for (int m = 1; m <= cols; m++)
                    Console.Write($"{m,6}");
                Console.WriteLine($"{"Разом",8}");

                for (int i = 0; i < rows; i++)
                {
                    int rowTotal = 0;
                    Console.Write($"{Fit(catNames[i], 22)}");
                    for (int j = 0; j < cols; j++)
                    {
                        int val = grid[i, j];
                        Console.Write($"{val,6}");
                        rowTotal += val;
                        colTotals[j] += val;
                    }
                    Console.WriteLine($"{rowTotal,8}");
                    rowTotalsSum += rowTotal;
                    grandTotal += rowTotal;
                }

                Console.Write($"{Fit("Разом", 22)}");
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{colTotals[j],6}");
                    colTotalsSum += colTotals[j];
                }
                Console.WriteLine($"{grandTotal,8}");
                Console.WriteLine($"Перевірка підсумків: по рядках = {rowTotalsSum}, по стовпцях = {colTotalsSum}.");
            }

            static DateTime ReadDate(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string input = Normalize(Console.ReadLine());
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
                    string answer = Normalize(Console.ReadLine()).ToLower();
                    if (answer == "так" || answer == "т")
                        return true;
                    if (answer == "ні" || answer == "н")
                        return false;

                    Console.WriteLine("Помилка: введіть «так» або «ні».");
                }
            }

            static double ReadDouble(string prompt, double min, double max)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string input = Normalize(Console.ReadLine());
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
                    string input = Normalize(Console.ReadLine());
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
        }
    }
}