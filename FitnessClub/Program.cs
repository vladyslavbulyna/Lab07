// Фітнес-клуб, лабораторна 16 (варіант 3). Експорт та імпорт CSV з обробкою винятків.
using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace FitnessClub
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 50;
        const string Separator = ";";

        // паралельні масиви сутності «Абонемент» (7 полів)
        static int[] ids = new int[Capacity];
        static string[] clients = new string[Capacity];
        static int[] typeCodes = new int[Capacity];
        static DateTime[] startDates = new DateTime[Capacity];
        static int[] months = new int[Capacity];
        static double[] prices = new double[Capacity];
        static bool[] active = new bool[Capacity];

        static int count = 0;   // скільки абонементів збережено
        static int nextId = 1;  // номер для наступного абонемента

        // довідник типів абонементів
        static int[] catIds = new int[CatCapacity];
        static string[] catNames = new string[CatCapacity];
        static bool[] catActive = new bool[CatCapacity];
        static int catCount = 0;
        static int nextCatId = 1;

        // третя сутність: користувачі
        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] hashes = new int[UserCapacity];
        static string[] fullNames = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static int currentUser = -1;
        static bool hasChanges = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine($"Папка даних: {AppContext.BaseDirectory}");
            LoadAll(false);
            EnsureDefaultAdmin();
            if (!AuthMenu())
            {
                Console.WriteLine("До побачення!");
                return;
            }

            while (true)
            {
                bool admin = IsAdmin();
                Console.WriteLine($"=== ФІТНЕС-КЛУБ ({logins[currentUser]} — {roles[currentUser]}) ===");
                Console.WriteLine("1 — показати всі абонементи");
                if (admin) Console.WriteLine("2 — додати абонемент");
                Console.WriteLine("3 — пошук за текстом");
                Console.WriteLine("4 — знайти за діапазоном ціни");
                if (admin) Console.WriteLine("5 — змінити абонемент");
                if (admin) Console.WriteLine("6 — видалити абонемент");
                Console.WriteLine("7 — підсумки");
                if (admin) Console.WriteLine("8 — заповнити прикладами");
                if (admin) Console.WriteLine("9 — довідник типів абонементів");
                if (admin) Console.WriteLine("10 — додати тип у довідник");
                if (admin) Console.WriteLine("11 — вимкнути тип у довіднику");
                Console.WriteLine("12 — зведена таблиця");
                Console.WriteLine("13 — дослід кодів символів (Unicode / UTF-8)");
                Console.WriteLine("14 — змінити пароль");
                Console.WriteLine("15 — вийти з акаунта");
                if (admin) Console.WriteLine("16 — зберегти всі дані у файли");
                if (admin) Console.WriteLine("17 — завантажити всі дані з файлів");
                if (admin) Console.WriteLine("18 — експорт абонементів у CSV");
                if (admin) Console.WriteLine("19 — імпорт абонементів із CSV");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Normalize(ReadLineSafe());
                Console.WriteLine();

                if (choice == "0")
                {
                    PromptSaveBeforeExit();
                    Console.WriteLine("До побачення!");
                    break;
                }

                if (choice == "1") ShowAll();
                else if (choice == "2") AddSubscription();
                else if (choice == "3") SearchByText();
                else if (choice == "4") FindByPriceRange();
                else if (choice == "5") EditSubscription();
                else if (choice == "6") DeleteSubscription();
                else if (choice == "7") ShowTotals();
                else if (choice == "8") FillDemo();
                else if (choice == "9") ShowCategories();
                else if (choice == "10") AddCategory();
                else if (choice == "11") DisableCategory();
                else if (choice == "12") ShowPivotTable();
                else if (choice == "13") InspectTextCodes();
                else if (choice == "14") ChangePassword();
                else if (choice == "15")
                {
                    currentUser = -1;
                    if (!AuthMenu())
                    {
                        PromptSaveBeforeExit();
                        Console.WriteLine("До побачення!");
                        break;
                    }
                }
                else if (choice == "16")
                {
                    if (RequireAdmin()) SaveAll();
                }
                else if (choice == "17")
                {
                    if (RequireAdmin())
                    {
                        LoadAll(true);
                        EnsureDefaultAdmin();
                    }
                }
                else if (choice == "18")
                {
                    if (RequireAdmin()) ExportCsv();
                }
                else if (choice == "19")
                {
                    if (RequireAdmin()) ImportCsv();
                }
                else Console.WriteLine("Немає такого пункту.");
            }
        }

        static string ReadLineSafe()
        {
            return Console.ReadLine() ?? "";
        }

        // нормалізація: прибирає крайні пробіли й стискає подвійні всередині
        static string Normalize(string input)
        {
            if (input == null) return "";

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        // обрізання задовгого значення з трикрапкою і доповнення короткого
        static string Fit(string value, int width)
        {
            if (value == null) value = "";
            if (value.Length <= width) return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }

        // перевірка прізвища або назви: тільки літери, пробіли, дефіс і апостроф, мінімум 2 літери
        static bool LooksLikeName(string value)
        {
            if (value == null || value.Length < 2) return false;

            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letters++;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false;
                }
            }
            return letters >= 2;
        }

        static string Escape(string value)
        {
            if (value == null) return "";

            bool needQuotes = value.Contains(Separator)
                || value.Contains("\"")
                || value.Contains("\n");

            if (!needQuotes) return value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // експорт абонементів у csv
        static void ExportCsv()
        {
            Console.WriteLine("=== ЕКСПОРТ У CSV ===");
            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];

            lines[0] = string.Join(Separator,
                "Номер", "Клієнт", "Код типу", "Дата початку", "Місяців", "Ціна", "Активний");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(Separator,
                    ids[i].ToString(),
                    Escape(clients[i]),
                    typeCodes[i].ToString(),
                    startDates[i].ToString("dd.MM.yyyy"),
                    months[i].ToString(),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    active[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папку для збереження файлу не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на запис у цей файл.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel.");
            }
        }

        // імпорт абонементів з csv
        static void ImportCsv()
        {
            Console.WriteLine("=== ІМПОРТ ІЗ CSV ===");
            Console.WriteLine("1 — додати до наявних записів");
            Console.WriteLine("2 — замінити всі записи");
            int mode = ReadInt("Оберіть режим: ", 1, 2);

            string path = PathTo("records.csv");

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл records.csv не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папку з файлом не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на читання файлу.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel.");
                return;
            }

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл порожній.");
                return;
            }

            if (mode == 2)
            {
                count = 0;
                nextId = 1;
            }

            string[] errors = new string[lines.Length];
            int errorCount = 0;
            int readRows = 0;
            int accepted = 0;
            int overflowCount = 0;
            int startIndex = 0;

            // якщо перше поле не число, то це заголовок
            string[] firstParts = lines[0].Split(Separator);
            if (firstParts.Length > 0 && !int.TryParse(firstParts[0].Trim(), out int testId))
            {
                startIndex = 1;
            }

            for (int i = startIndex; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;

                readRows++;
                int lineNum = i + 1;

                if (count == Capacity)
                {
                    overflowCount++;
                    continue;
                }

                string[] parts = lines[i].Split(Separator);

                if (parts.Length != 7)
                {
                    errors[errorCount] = $"рядок {lineNum}: полів {parts.Length} замість 7";
                    errorCount++;
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id))
                {
                    errors[errorCount] = $"рядок {lineNum}: «{parts[0]}» не є числом";
                    errorCount++;
                    continue;
                }

                string client = Normalize(parts[1].Trim('"'));
                if (client.Length < 2)
                {
                    errors[errorCount] = $"рядок {lineNum}: порожнє прізвище";
                    errorCount++;
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), out int typeCode))
                {
                    errors[errorCount] = $"рядок {lineNum}: код типу «{parts[2]}» не є числом";
                    errorCount++;
                    continue;
                }

                if (!DateTime.TryParseExact(parts[3].Trim(), "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate))
                {
                    errors[errorCount] = $"рядок {lineNum}: дата «{parts[3]}» не існує";
                    errorCount++;
                    continue;
                }

                if (!int.TryParse(parts[4].Trim(), out int monthCount) || monthCount < 1 || monthCount > 24)
                {
                    errors[errorCount] = $"рядок {lineNum}: місяців «{parts[4]}» некоректно";
                    errorCount++;
                    continue;
                }

                string priceText = parts[5].Trim().Replace(',', '.');
                if (!double.TryParse(priceText, NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || price <= 0)
                {
                    errors[errorCount] = $"рядок {lineNum}: ціна «{parts[5]}» не є числом";
                    errorCount++;
                    continue;
                }

                ids[count] = id;
                clients[count] = client;
                typeCodes[count] = typeCode;
                startDates[count] = startDate;
                months[count] = monthCount;
                prices[count] = price;
                active[count] = parts[6].Trim() == "1";
                count++;
                accepted++;

                if (id >= nextId) nextId = id + 1;
            }

            if (accepted > 0 || mode == 2) hasChanges = true;

            Console.WriteLine($"Прочитано рядків: {readRows}");
            Console.WriteLine($"Прийнято: {accepted}");
            Console.WriteLine($"Відкинуто: {errorCount}");
            for (int i = 0; i < errorCount; i++)
            {
                Console.WriteLine($"  {errors[i]}");
            }
            if (overflowCount > 0)
            {
                Console.WriteLine($"Не вмістилося (переповнення): {overflowCount}");
            }
        }

        // повний шлях до файлу поруч із виконуваним файлом програми
        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        // збереження абонементів у records.txt (дата dd.MM.yyyy, ціна з крапкою)
        static bool SaveRecords()
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                    + clients[i] + ";"
                    + typeCodes[i] + ";"
                    + startDates[i].ToString("dd.MM.yyyy") + ";"
                    + months[i] + ";"
                    + prices[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + (active[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено абонементів: {count}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти records.txt: {e.Message}");
                return false;
            }
        }

        // завантаження абонементів із records.txt
        static void LoadRecords()
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл records.txt не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати records.txt: {e.Message}");
                return;
            }

            count = 0;
            nextId = 1;
            int skipped = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == Capacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 7)
                {
                    skipped++;
                    continue;
                }

                bool okId = int.TryParse(parts[0], out int id);
                bool okType = int.TryParse(parts[2], out int typeCode);
                bool okDate = DateTime.TryParseExact(parts[3], "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                bool okMonths = int.TryParse(parts[4], out int monthCount);
                bool okPrice = double.TryParse(parts[5], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double price);

                if (!okId || !okType || !okDate || !okMonths || !okPrice)
                {
                    skipped++;
                    continue;
                }

                ids[count] = id;
                clients[count] = parts[1];
                typeCodes[count] = typeCode;
                startDates[count] = startDate;
                months[count] = monthCount;
                prices[count] = price;
                active[count] = parts[6] == "1";
                count++;

                if (id >= nextId) nextId = id + 1;
            }

            if (skipped > 0)
                Console.WriteLine($"Завантажено абонементів: {count} (пропущено битих рядків: {skipped}).");
            else
                Console.WriteLine($"Завантажено абонементів: {count}.");
        }

        // збереження довідника типів у categories.txt
        static bool SaveCategories()
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[catCount];

            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";" + catNames[i] + ";" + (catActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено типів у довіднику: {catCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти categories.txt: {e.Message}");
                return false;
            }
        }

        // завантаження довідника типів із categories.txt
        static void LoadCategories()
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл categories.txt не знайдено, довідник порожній.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати categories.txt: {e.Message}");
                return;
            }

            catCount = 0;
            nextCatId = 1;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (catCount == CatCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3) continue;
                if (!int.TryParse(parts[0], out int id)) continue;

                catIds[catCount] = id;
                catNames[catCount] = parts[1];
                catActive[catCount] = parts[2] == "1";
                catCount++;

                if (id >= nextCatId) nextCatId = id + 1;
            }

            Console.WriteLine($"Завантажено типів у довіднику: {catCount}.");
        }

        // збереження користувачів у users.txt
        static bool SaveUsers()
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];

            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";" + logins[i] + ";" + hashes[i] + ";"
                    + fullNames[i] + ";" + roles[i] + ";" + (userActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти users.txt: {e.Message}");
                return false;
            }
        }

        // завантаження користувачів із users.txt
        static void LoadUsers()
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл users.txt не знайдено, буде створено адміністратора за замовчуванням.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати users.txt: {e.Message}");
                return;
            }

            userCount = 0;
            nextUserId = 1;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == UserCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6) continue;

                bool okId = int.TryParse(parts[0], out int id);
                bool okHash = int.TryParse(parts[2], out int hash);
                if (!okId || !okHash) continue;

                userIds[userCount] = id;
                logins[userCount] = parts[1];
                hashes[userCount] = hash;
                fullNames[userCount] = parts[3];
                roles[userCount] = parts[4];
                userActive[userCount] = parts[5] == "1";
                userCount++;

                if (id >= nextUserId) nextUserId = id + 1;
            }

            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }

        static bool SaveAll()
        {
            Console.WriteLine("=== ЗБЕРЕЖЕННЯ ДАНИХ ===");
            bool okCat = SaveCategories();
            bool okRec = SaveRecords();
            bool okUsr = SaveUsers();
            if (okCat && okRec && okUsr)
            {
                hasChanges = false;
                return true;
            }
            return false;
        }

        // запит при виході, якщо дані змінювалися після останнього збереження
        static void PromptSaveBeforeExit()
        {
            if (!hasChanges) return;
            Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
            string answer = Normalize(ReadLineSafe()).ToLower();
            if (answer == "так") SaveAll();
        }

        // спершу довідник типів, потім абонементи, потім користувачі
        static void LoadAll(bool showTitle)
        {
            if (showTitle) Console.WriteLine("=== ЗАВАНТАЖЕННЯ ДАНИХ ===");
            LoadCategories();
            LoadRecords();
            LoadUsers();
            hasChanges = false;
        }

        // навчальний відбиток пароля (сам пароль не зберігається)
        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        // введення пароля без показу символів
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
                password += key.KeyChar;
                Console.Write("*");
            }
        }

        // створення першого адміністратора, якщо користувачів ще немає
        static void EnsureDefaultAdmin()
        {
            if (userCount > 0) return;
            userIds[userCount] = nextUserId;
            logins[userCount] = "admin";
            hashes[userCount] = PasswordHash("admin");
            fullNames[userCount] = "Адміністратор";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;
        }

        static bool AuthMenu()
        {
            while (true)
            {
                Console.WriteLine("=== ФІТНЕС-КЛУБ: ВХІД ===");
                Console.WriteLine("1 — увійти");
                Console.WriteLine("2 — зареєструватися");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Normalize(ReadLineSafe());
                Console.WriteLine();

                if (choice == "0") return false;
                if (choice == "1")
                {
                    int idx = Login();
                    if (idx != -1)
                    {
                        currentUser = idx;
                        Console.WriteLine($"Вітаємо, {fullNames[currentUser]} ({roles[currentUser]})!\n");
                        return true;
                    }
                }
                else if (choice == "2")
                {
                    Register();
                }
                else
                {
                    Console.WriteLine("Немає такого пункту.");
                }
            }
        }

        static bool Register()
        {
            Console.WriteLine("=== РЕЄСТРАЦІЯ ===");
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadText("Логін: ", 3, 20);
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль: ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий (мінімум 4 символи).");
                return false;
            }

            string fullName = ReadName("Прізвище та ім'я: ", 40);

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;
            hasChanges = true;

            Console.WriteLine($"Користувача «{login}» створено.");
            return true;
        }

        static int Login()
        {
            Console.WriteLine("=== ВХІД ===");
            string login = ReadText("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower() && hashes[i] == hash && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static bool IsAdmin()
        {
            return currentUser >= 0 && roles[currentUser] == "адміністратор";
        }

        // перевірка прав всередині самого методу (а не лише приховування пункту меню)
        static bool RequireAdmin()
        {
            if (IsAdmin()) return true;
            Console.WriteLine("Доступ заборонено: потрібні права адміністратора.");
            return false;
        }

        static void ChangePassword()
        {
            Console.WriteLine("=== ЗМІНА ПАРОЛЯ ===");
            string current = ReadPassword("Поточний пароль: ");
            if (PasswordHash(current) != hashes[currentUser])
            {
                Console.WriteLine("Поточний пароль неправильний.");
                return;
            }

            string next1 = ReadPassword("Новий пароль: ");
            if (next1.Length < 4)
            {
                Console.WriteLine("Пароль закороткий (мінімум 4 символи).");
                return;
            }

            string next2 = ReadPassword("Повторіть новий пароль: ");
            if (next1 != next2)
            {
                Console.WriteLine("Нові паролі не збігаються.");
                return;
            }

            hashes[currentUser] = PasswordHash(next1);
            hasChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        // дослід кодів символів та обсягу тексту в UTF-8
        static void InspectTextCodes()
        {
            Console.WriteLine("=== ДОСЛІД КОДІВ СИМВОЛІВ (UNICODE / UTF-8) ===");
            Console.Write("Введіть рядок: ");
            string text = ReadLineSafe();

            if (text.Length == 0)
            {
                Console.WriteLine("Рядок порожній.");
                return;
            }

            Console.WriteLine($"{"Символ",-10} {"Код",8} {"Байтів UTF-8",14}");
            Console.WriteLine(new string('-', 34));

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                int code = (int)c;
                int bytes = Encoding.UTF8.GetByteCount(c.ToString());
                string shown = c == ' ' ? "[пробіл]" : c.ToString();
                Console.WriteLine($"{shown,-10} {code,8} {bytes,14}");
            }

            Console.WriteLine(new string('-', 34));
            Console.WriteLine($"Символів (Length): {text.Length}");
            Console.WriteLine($"Байтів у UTF-8: {Encoding.UTF8.GetByteCount(text)}");
        }

        // заповнення 6 готовими абонементами для перевірки
        static void FillDemo()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== ЗАПОВНИТИ ПРИКЛАДАМИ ===");
            if (catCount == 0)
            {
                AddCategoryOne("Ранковий", true);
                AddCategoryOne("Денний", true);
                AddCategoryOne("Повний день", true);
                AddCategoryOne("Безліміт", true);
                AddCategoryOne("VIP", true);
                AddCategoryOne("Студентський", false);
            }

            DateTime today = DateTime.Today;
            AddOne("Коваль", 1, today.AddMonths(-1).AddDays(3), 1, 950.00, true);
            AddOne("Петренко-Сидоренко", 3, today.AddMonths(-3).AddDays(5), 3, 2850.50, true);
            AddOne("Пилип'юк", 4, today.AddDays(-10), 6, 5400.00, true);
            AddOne("Мельник", 2, today.AddMonths(-2), 1, 1100.00, false);
            AddOne("Шевченко", 5, today.AddDays(-20), 12, 11900.00, true);
            AddOne("Бондар", 6, today.AddMonths(-6), 6, 3600.50, false);
            hasChanges = true;
            Console.WriteLine($"Записів: {count}.");
        }

        static void AddOne(string client, int typeCode, DateTime startDate, int monthCount, double price, bool isActive)
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            ids[count] = nextId;
            clients[count] = client;
            typeCodes[count] = typeCode;
            startDates[count] = startDate;
            months[count] = monthCount;
            prices[count] = price;
            active[count] = isActive;
            count++;
            nextId++;
        }

        static void AddCategoryOne(string name, bool isActive)
        {
            if (catCount == CatCapacity) return;
            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = isActive;
            catCount++;
            nextCatId++;
        }

        static void ShowCategories()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== ДОВІДНИК ТИПІВ АБОНЕМЕНТІВ ===");
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4} {"Назва",-18} {"Статус",-10}");
            Console.WriteLine(new string('-', 34));
            for (int i = 0; i < catCount; i++)
            {
                string status = catActive[i] ? "Активний" : "Вимкнений";
                Console.WriteLine($"{catIds[i],4} {Fit(catNames[i], 18)} {status,-10}");
            }
        }

        static void AddCategory()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== ДОДАТИ ТИП АБОНЕМЕНТА ===");
            if (catCount == CatCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadName("Назва типу: ", 50);
            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == name.ToLower())
                {
                    Console.WriteLine("Такий тип уже є в довіднику.");
                    return;
                }
            }

            AddCategoryOne(name, true);
            hasChanges = true;
            Console.WriteLine($"Тип «{name}» додано з кодом {nextCatId - 1}.");
        }

        static void DisableCategory()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== ВИМКНУТИ ТИП АБОНЕМЕНТА ===");
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            ShowCategories();
            int id = ReadInt("Код типу для вимкнення: ", 1, 100);
            int idx = CategoryIndex(id);
            if (idx == -1)
            {
                Console.WriteLine("Тип не знайдено.");
                return;
            }
            if (!catActive[idx])
            {
                Console.WriteLine("Цей тип уже вимкнений.");
                return;
            }

            catActive[idx] = false;
            hasChanges = true;
            Console.WriteLine($"Тип «{catNames[idx]}» вимкнено.");
        }

        static int CategoryIndex(int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) return i;
            }
            return -1;
        }

        static string CategoryName(int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) return catNames[i];
            }
            return "(невідомий)";
        }

        static int ChooseActiveCategoryId()
        {
            int activeCount = 0;
            Console.WriteLine("Доступні типи абонементів:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine($"  {catIds[i]} — {catNames[i]}");
                    activeCount++;
                }
            }

            if (activeCount == 0)
            {
                Console.WriteLine("Немає активних типів. Спочатку додайте тип у довідник.");
                return -1;
            }

            while (true)
            {
                int id = ReadInt("Оберіть код типу: ", 1, int.MaxValue);
                int idx = CategoryIndex(id);
                if (idx != -1 && catActive[idx]) return id;
                Console.WriteLine("Такого коду немає або тип вимкнений.");
            }
        }

        static void AddSubscription()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== ДОДАТИ АБОНЕМЕНТ ===");
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            int typeCode = ChooseActiveCategoryId();
            if (typeCode == -1) return;

            string client = ReadName("Прізвище клієнта: ", 50);
            DateTime startDate = ReadDate("Дата початку (дд.мм.рррр): ");
            int monthCount = ReadInt("Кількість місяців (1–24): ", 1, 24);
            double price = ReadDouble("Ціна, грн: ", 100, 100000);
            int isActive = ReadInt("Активний? (1 — так, 0 — ні): ", 0, 1);

            AddOne(client, typeCode, startDate, monthCount, price, isActive == 1);
            hasChanges = true;
            Console.WriteLine($"Додано абонемент №{ids[count - 1]}.");
        }

        static string ReadText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(ReadLineSafe());
                if (text.Length < minLength)
                {
                    Console.WriteLine($"Треба щонайменше {minLength} символи.");
                    continue;
                }
                if (text.Length > maxLength)
                {
                    Console.WriteLine($"Не більше {maxLength} символів.");
                    continue;
                }
                return text;
            }
        }

        static string ReadName(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(ReadLineSafe());
                if (text.Length > maxLength)
                {
                    Console.WriteLine($"Не більше {maxLength} символів.");
                    continue;
                }
                if (!LooksLikeName(text))
                {
                    Console.WriteLine("Дозволені лише літери, пробіли, дефіси й апострофи (мінімум 2 літери).");
                    continue;
                }
                return text;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(ReadLineSafe(), out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLineSafe().Trim().Replace(',', '.');
                if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLineSafe().Trim();
                if (DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Введіть дату у форматі дд.мм.рррр (наприклад, 01.12.2026).");
            }
        }

        static void ShowAll()
        {
            Console.WriteLine("=== СПИСОК АБОНЕМЕНТІВ ===");
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintSubscription(i);
            }
            Console.WriteLine(new string('-', 82));
            Console.WriteLine($"Записів: {count}.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine(
                $"{"№",4} {"Клієнт",-18} {"Тип",-14} {"Початок",10} {"Міс.",5} {"Ціна, грн",11} {"Статус",9}");
            Console.WriteLine(new string('-', 82));
        }

        static void PrintSubscription(int i)
        {
            string status = active[i] ? "активний" : "закритий";
            string typeName = CategoryName(typeCodes[i]);
            Console.WriteLine(
                $"{ids[i],4} {Fit(clients[i], 18)} {Fit(typeName, 14)} {startDates[i]:dd.MM.yyyy} {months[i],5} {prices[i],11:F2} {status,9}");
        }

        static bool Matches(string text, string query, bool startsOnly)
        {
            if (startsOnly) return text.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            return text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static string AppendField(string list, string field)
        {
            if (list.Length == 0) return field;
            return list + ", " + field;
        }

        // пошук без урахування регістру за всіма текстовими полями з перемикачем режиму
        static void SearchByText()
        {
            Console.WriteLine("=== ПОШУК ЗА ТЕКСТОМ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            Console.WriteLine("Режим пошуку:");
            Console.WriteLine("1 — будь-де в рядку");
            Console.WriteLine("2 — тільки з початку значення");
            int mode = ReadInt("Оберіть режим: ", 1, 2);
            bool startsOnly = mode == 2;

            Console.Write("Запит для пошуку: ");
            string query = Normalize(ReadLineSafe());
            if (query.Length == 0)
            {
                Console.WriteLine("Рядок пошуку порожній.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string typeName = CategoryName(typeCodes[i]);
                string status = active[i] ? "активний" : "закритий";
                string matched = "";

                if (Matches(clients[i], query, startsOnly))
                    matched = AppendField(matched, "Прізвище");
                if (Matches(typeName, query, startsOnly))
                    matched = AppendField(matched, "Тип абонемента");
                if (Matches(status, query, startsOnly))
                    matched = AppendField(matched, "Статус");

                if (matched.Length > 0)
                {
                    if (found == 0) PrintTableHeader();
                    PrintSubscription(i);
                    Console.WriteLine($"     -> збіг у полі: {matched}");
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"Збігів за «{query}» немає.");
            else
            {
                Console.WriteLine(new string('-', 82));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void FindByPriceRange()
        {
            Console.WriteLine("=== ПОШУК ЗА ЦІНОЮ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            double from = ReadDouble("Ціна від, грн: ", 0, 100000);
            double to = ReadDouble("Ціна до, грн: ", 0, 100000);
            if (from > to)
            {
                Console.WriteLine("Нижня межа більша за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (found == 0) PrintTableHeader();
                    PrintSubscription(i);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"У діапазоні {from:F2}–{to:F2} грн записів немає.");
            else Console.WriteLine($"Знайдено записів: {found}.");
        }

        static int FindIndexById(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id) return i;
            }
            return -1;
        }

        static void EditSubscription()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== ЗМІНИТИ АБОНЕМЕНТ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер абонемента: ", 1, int.MaxValue);
            int index = FindIndexById(id);
            if (index == -1)
            {
                Console.WriteLine($"Абонемента №{id} немає.");
                return;
            }

            PrintTableHeader();
            PrintSubscription(index);
            Console.WriteLine("Порожній Enter лишає поле без змін.");

            clients[index] = ReadOptionalName($"Прізвище [{clients[index]}]: ", clients[index], 50);
            Console.WriteLine($"Поточний тип: {CategoryName(typeCodes[index])}");
            int newType = ChooseActiveCategoryId();
            if (newType != -1) typeCodes[index] = newType;
            startDates[index] = ReadOptionalDate($"Дата початку [{startDates[index]:dd.MM.yyyy}]: ", startDates[index]);
            months[index] = ReadOptionalInt($"Місяців (1–24) [{months[index]}]: ", 1, 24, months[index]);
            prices[index] = ReadOptionalDouble($"Ціна, грн [{prices[index]:F2}]: ", 100, 100000, prices[index]);

            int curActive = active[index] ? 1 : 0;
            int newActive = ReadOptionalInt($"Активний? (1 — так, 0 — ні) [{curActive}]: ", 0, 1, curActive);
            active[index] = newActive == 1;
            hasChanges = true;

            Console.WriteLine($"Абонемент №{id} змінено.");
            PrintTableHeader();
            PrintSubscription(index);
        }

        static string ReadOptionalName(string prompt, string current, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(ReadLineSafe());
                if (text.Length == 0) return current;
                if (text.Length > maxLength)
                {
                    Console.WriteLine($"Не більше {maxLength} символів.");
                    continue;
                }
                if (!LooksLikeName(text))
                {
                    Console.WriteLine("Дозволені лише літери, пробіли, дефіси й апострофи (мінімум 2 літери).");
                    continue;
                }
                return text;
            }
        }

        static int ReadOptionalInt(string prompt, int min, int max, int current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLineSafe().Trim();
                if (text.Length == 0) return current;
                if (int.TryParse(text, out int value) && value >= min && value <= max) return value;
                Console.WriteLine($"Потрібне ціле число від {min} до {max} або порожній Enter.");
            }
        }

        static double ReadOptionalDouble(string prompt, double min, double max, double current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLineSafe().Trim().Replace(',', '.');
                if (text.Length == 0) return current;
                if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max) return value;
                Console.WriteLine($"Потрібне число від {min} до {max} або порожній Enter.");
            }
        }

        static DateTime ReadOptionalDate(string prompt, DateTime current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLineSafe().Trim();
                if (text.Length == 0) return current;
                if (DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date)) return date;
                Console.WriteLine("Формат дати дд.мм.рррр або порожній Enter.");
            }
        }

        static void DeleteSubscription()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== ВИДАЛИТИ АБОНЕМЕНТ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер абонемента: ", 1, int.MaxValue);
            int index = FindIndexById(id);
            if (index == -1)
            {
                Console.WriteLine($"Абонемента №{id} немає.");
                return;
            }

            Console.Write($"Видалити абонемент №{id} ({clients[index]})? (так/ні): ");
            if (ReadLineSafe().Trim().ToLower() != "так")
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                clients[i] = clients[i + 1];
                typeCodes[i] = typeCodes[i + 1];
                startDates[i] = startDates[i + 1];
                months[i] = months[i + 1];
                prices[i] = prices[i + 1];
                active[i] = active[i + 1];
            }
            count--;
            hasChanges = true;
            Console.WriteLine($"Абонемент №{id} видалено. Лишилося: {count}.");
        }

        static void ShowTotals()
        {
            Console.WriteLine("=== ПІДСУМКИ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int activeCount = 0;
            int endingSoon = 0;
            double totalSum = 0;
            double maxPrice = prices[0];
            double minPrice = prices[0];
            int maxId = ids[0];
            int minId = ids[0];

            DateTime today = DateTime.Today;
            DateTime weekAhead = today.AddDays(7);

            for (int i = 0; i < count; i++)
            {
                totalSum += prices[i];
                if (active[i])
                {
                    activeCount++;
                    DateTime endDate = startDates[i].AddMonths(months[i]);
                    if (endDate >= today && endDate <= weekAhead)
                    {
                        endingSoon++;
                    }
                }
                if (prices[i] > maxPrice) { maxPrice = prices[i]; maxId = ids[i]; }
                if (prices[i] < minPrice) { minPrice = prices[i]; minId = ids[i]; }
            }

            Console.WriteLine($"Усього абонементів: {count}");
            Console.WriteLine($"Активних: {activeCount}");
            Console.WriteLine($"Добігають кінця протягом тижня: {endingSoon}");
            Console.WriteLine($"Загальна вартість: {totalSum:F2} грн");
            Console.WriteLine($"Найдорожчий: №{maxId} — {maxPrice:F2} грн");
            Console.WriteLine($"Найдешевший: №{minId} — {minPrice:F2} грн");
            Console.WriteLine($"Середня ціна: {totalSum / count:F2} грн");
        }

        static void ShowPivotTable()
        {
            Console.WriteLine("=== ЗВЕДЕНА ТАБЛИЦЯ (ТИП x ТРИВАЛІСТЬ) ===");
            if (catCount == 0)
            {
                Console.WriteLine("Довідник типів порожній.");
                return;
            }

            Console.WriteLine("1 — кількість абонементів");
            Console.WriteLine("2 — сума вартостей (грн)");
            int mode = ReadInt("Оберіть режим: ", 1, 2);
            bool bySum = mode == 2;

            double[,] grid = BuildGrid(bySum);
            Console.WriteLine();
            PrintPivotTable(grid, bySum);
        }

        static int MonthsColumn(int m)
        {
            if (m <= 1) return 0;
            if (m <= 3) return 1;
            if (m <= 6) return 2;
            return 3;
        }

        static double[,] BuildGrid(bool bySum)
        {
            double[,] grid = new double[catCount, 4];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(typeCodes[k]);
                int col = MonthsColumn(months[k]);
                if (row >= 0)
                {
                    if (bySum) grid[row, col] += prices[k];
                    else grid[row, col]++;
                }
            }
            return grid;
        }

        static void PrintPivotTable(double[,] grid, bool bySum)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string[] headers = { "1 міс", "2-3 міс", "4-6 міс", "7+ міс" };

            Console.Write($"{"Тип",-14} |");
            for (int j = 0; j < cols; j++) Console.Write($"{headers[j],10}");
            Console.WriteLine($" | {"Разом",10}");
            Console.WriteLine(new string('-', 16 + cols * 10 + 13));

            double[] colTotals = new double[cols];
            double sumOfRows = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write($"{Fit(catNames[i], 14)} |");
                for (int j = 0; j < cols; j++)
                {
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                    if (bySum) Console.Write($"{grid[i, j],10:F0}");
                    else Console.Write($"{(int)grid[i, j],10}");
                }
                if (bySum) Console.WriteLine($" | {rowTotal,10:F0}");
                else Console.WriteLine($" | {(int)rowTotal,10}");
                sumOfRows += rowTotal;
            }

            Console.WriteLine(new string('-', 16 + cols * 10 + 13));
            Console.Write($"{"Всього:",-14} |");
            double sumOfCols = 0;
            for (int j = 0; j < cols; j++)
            {
                if (bySum) Console.Write($"{colTotals[j],10:F0}");
                else Console.Write($"{(int)colTotals[j],10}");
                sumOfCols += colTotals[j];
            }
            if (bySum) Console.WriteLine($" | {sumOfCols,10:F0}");
            else Console.WriteLine($" | {(int)sumOfCols,10}");

            Console.WriteLine($"\nПеревірка: сума рядків ({sumOfRows:F0}) == сума стовпців ({sumOfCols:F0})");
        }
    }
}
