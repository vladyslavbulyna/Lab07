// Автосалон, лабораторна 11 (варіант 16). Пошук, зміна, видалення й підсумки.
using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        const int Capacity = 100;

        // паралельні масиви: один запис — один індекс у кожному масиві
        static int[] ids = new int[Capacity];
        static string[] vins = new string[Capacity];
        static string[] brands = new string[Capacity];
        static int[] modelCodes = new int[Capacity];
        static int[] years = new int[Capacity];
        static int[] mileages = new int[Capacity];
        static string[] colors = new string[Capacity];
        static int[] prices = new int[Capacity];
        static bool[] sold = new bool[Capacity];

        static int count = 0;   // скільки комірок зайнято
        static int nextId = 1;  // номер для наступного запису

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("=== АВТОСАЛОН ===");
                Console.WriteLine("1 — показати всі записи");
                Console.WriteLine("2 — додати запис");
                Console.WriteLine("3 — знайти за частиною марки");
                Console.WriteLine("4 — знайти за діапазоном ціни");
                Console.WriteLine("5 — змінити запис");
                Console.WriteLine("6 — видалити запис");
                Console.WriteLine("7 — підсумки");
                Console.WriteLine("8 — заповнити прикладами");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                if (choice == "0")
                {
                    Console.WriteLine("До побачення!");
                    break;
                }

                if (choice == "1")
                {
                    ShowAll();
                }
                else if (choice == "2")
                {
                    AddCar();
                }
                else if (choice == "3")
                {
                    FindByBrand();
                }
                else if (choice == "4")
                {
                    FindByPriceRange();
                }
                else if (choice == "5")
                {
                    EditCar();
                }
                else if (choice == "6")
                {
                    DeleteCar();
                }
                else if (choice == "7")
                {
                    ShowTotals();
                }
                else if (choice == "8")
                {
                    FillDemo();
                }
                else
                {
                    Console.WriteLine("Немає такого пункту.");
                }
            }
        }

        // пункт меню 8: 5–7 готових записів, щоб не вводити все руками
        static void FillDemo()
        {
            Console.WriteLine("=== ЗАПОВНИТИ ПРИКЛАДАМИ ===");
            AddOne("ABM-101", "Toyota", 1, 2018, 85000, "Білий", 14500, 1);
            AddOne("CDE-202", "BMW", 3, 2021, 30000, "Чорний", 27900, 0);
            AddOne("KLM-303", "Audi", 4, 2019, 64000, "Сірий", 19800, 1);
            AddOne("NOP-404", "Volkswagen", 2, 2017, 120000, "Синій", 11200, 0);
            AddOne("QRS-505", "Renault", 6, 2015, 175000, "Червоний", 7600, 1);
            AddOne("TUV-606", "Хюндай", 5, 2022, 15000, "Білий", 25400, 0);
            Console.WriteLine($"Записів: {count}.");
        }

        // додавання готового запису: масиви пишуться в одному місці, як і в AddCar
        static void AddOne(string vin, string brand, int modelCode, int year, int mileage,
                           string color, int price, int isSold)
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            ids[count] = nextId;
            vins[count] = vin;
            brands[count] = brand;
            modelCodes[count] = modelCode;
            years[count] = year;
            mileages[count] = mileage;
            colors[count] = color;
            prices[count] = price;
            sold[count] = isSold == 1;
            count++;
            nextId++;
        }

        static void AddCar()
        {
            Console.WriteLine("=== ДОДАТИ АВТОМОБІЛЬ ===");

            // без цієї перевірки 101-й запис дав би помилку
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            string vin = ReadText("VIN: ");
            string brand = ReadText("Марка: ");
            int modelCode = ReadInt("Код моделі (1–9): ", 1, 9);
            int year = ReadInt("Рік (1990–2026): ", 1990, 2026);
            int mileage = ReadInt("Пробіг, км: ", 0, 500000);
            string color = ReadText("Колір: ");
            int price = ReadInt("Ціна, $: ", 1000, 1000000);
            int isSold = ReadInt("Продано? (1 — так, 0 — ні): ", 0, 1);

            // у масиви пишемо тільки після того, як усі поля зібрані й перевірені
            ids[count] = nextId;
            vins[count] = vin;
            brands[count] = brand;
            modelCodes[count] = modelCode;
            years[count] = year;
            mileages[count] = mileage;
            colors[count] = color;
            prices[count] = price;
            sold[count] = isSold == 1;
            count++;
            nextId++;

            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text.Length > 0) return text;
                Console.WriteLine("Поле не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value)
                    && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static void ShowAll()
        {
            Console.WriteLine("=== СПИСОК АВТОМОБІЛІВ ===");

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();

            // обхід тільки заповненої частини масивів
            for (int i = 0; i < count; i++)
            {
                PrintCar(i);
            }

            Console.WriteLine(new string('-', 85));
            Console.WriteLine($"Записів: {count}.");
            Console.WriteLine("Підсумки — пункт меню 7.");
        }

        // шапка й один рядок таблиці — щоб пошук і список виводили однаково
        static void PrintTableHeader()
        {
            Console.WriteLine(
                $"{"№",4} {"VIN",-19}{"Марка",-12}{"Модель",7}{"Рік",6}"
                + $"{"Пробіг",9}{"Колір",10}{"Ціна",8}{"Продано",9}");
            Console.WriteLine(new string('-', 85));
        }

        static void PrintCar(int i)
        {
            string mark = sold[i] ? "так" : "ні";
            Console.WriteLine(
                $"{ids[i],4} {vins[i],-19}{brands[i],-12}{modelCodes[i],7}{years[i],6}"
                + $"{mileages[i],9}{colors[i],10}{prices[i],8}{mark,9}");
        }

        // пункт 3: пошук за частиною марки, чутливий до регістру (як у теорії)
        static void FindByBrand()
        {
            Console.WriteLine("=== ПОШУК ЗА МАРКОЮ ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє — шукати немає в чому.");
                return;
            }

            Console.Write("Частина назви марки: ");
            string query = (Console.ReadLine() ?? "").Trim();

            if (query.Length == 0)
            {
                Console.WriteLine("Рядок пошуку порожній.");
                return;
            }

            int found = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (brands[i].Contains(query))
                {
                    // шапку друкуємо лише тоді, коли є бодай один збіг
                    if (!headerPrinted)
                    {
                        PrintTableHeader();
                        headerPrinted = true;
                    }

                    PrintCar(i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"Збігів за «{query}» немає.");
                return;
            }

            Console.WriteLine(new string('-', 85));
            Console.WriteLine($"Знайдено записів: {found}.");
        }

        // пункт 4: пошук за діапазоном ціни з перевіркою нижньої межі
        static void FindByPriceRange()
        {
            Console.WriteLine("=== ПОШУК ЗА ЦІНОЮ ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє — шукати немає в чому.");
                return;
            }

            int from = ReadInt("Ціна від, $: ", 0, 1000000);
            int to = ReadInt("Ціна до, $: ", 0, 1000000);

            // інакше пошук мовчки нічого не знайде, і помилку важко помітити
            if (from > to)
            {
                Console.WriteLine("Нижня межа більша за верхню — пошук скасовано.");
                return;
            }

            int found = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (!headerPrinted)
                    {
                        PrintTableHeader();
                        headerPrinted = true;
                    }

                    PrintCar(i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"У діапазоні {from}–{to} $ записів немає.");
                return;
            }

            Console.WriteLine(new string('-', 85));
            Console.WriteLine($"Знайдено записів: {found}.");
        }

        // лінійний пошук за номером: повертає індекс або -1
        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id) return i;
            }

            return -1;
        }

        // пункт 5: зміна запису; порожній Enter лишає поле як було
        static void EditCar()
        {
            Console.WriteLine("=== ЗМІНИТИ ЗАПИС ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє — змінювати немає чого.");
                return;
            }

            int id = ReadInt("Номер запису: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.WriteLine("Поточний запис:");
            PrintTableHeader();
            PrintCar(index);
            Console.WriteLine("Порожній Enter лишає поле без змін.");

            // номер (ids) не редагується ніколи, тому його тут немає
            vins[index] = ReadOptionalText($"VIN [{vins[index]}]: ", vins[index]);
            brands[index] = ReadOptionalText($"Марка [{brands[index]}]: ", brands[index]);
            modelCodes[index] = ReadOptionalInt(
                $"Код моделі (1–9) [{modelCodes[index]}]: ", 1, 9, modelCodes[index]);
            years[index] = ReadOptionalInt(
                $"Рік (1990–2026) [{years[index]}]: ", 1990, 2026, years[index]);
            mileages[index] = ReadOptionalInt(
                $"Пробіг, км [{mileages[index]}]: ", 0, 500000, mileages[index]);
            colors[index] = ReadOptionalText($"Колір [{colors[index]}]: ", colors[index]);
            prices[index] = ReadOptionalInt(
                $"Ціна, $ [{prices[index]}]: ", 1000, 1000000, prices[index]);

            int isSold = ReadOptionalInt(
                $"Продано? (1 — так, 0 — ні) [{(sold[index] ? 1 : 0)}]: ",
                0, 1, sold[index] ? 1 : 0);
            sold[index] = isSold == 1;

            Console.WriteLine($"Запис №{id} змінено.");
            PrintTableHeader();
            PrintCar(index);
        }

        // порожній Enter означає «лишити поточне значення»
        static string ReadOptionalText(string prompt, string current)
        {
            Console.Write(prompt);
            string text = (Console.ReadLine() ?? "").Trim();
            return text.Length == 0 ? current : text;
        }

        static int ReadOptionalInt(string prompt, int min, int max, int current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                if (text.Length == 0) return current;

                if (int.TryParse(text, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine(
                    $"Потрібне ціле число від {min} до {max} або порожній Enter.");
            }
        }

        // пункт 6: видалення зі зсувом усіх паралельних масивів
        static void DeleteCar()
        {
            Console.WriteLine("=== ВИДАЛИТИ ЗАПИС ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє — видаляти немає чого.");
                return;
            }

            int id = ReadInt("Номер запису: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            // видалення підтверджують, щоб не втратити запис випадково
            Console.Write($"Видалити запис №{id} ({brands[index]} {vins[index]})? (так/ні): ");
            string answer = (Console.ReadLine() ?? "").Trim().ToLower();

            if (answer != "так")
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            // зсуваємо всі масиви в одному циклі: інакше поля записів перемішаються
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                vins[i] = vins[i + 1];
                brands[i] = brands[i + 1];
                modelCodes[i] = modelCodes[i + 1];
                years[i] = years[i + 1];
                mileages[i] = mileages[i + 1];
                colors[i] = colors[i + 1];
                prices[i] = prices[i + 1];
                sold[i] = sold[i + 1];
            }

            // остання комірка тепер поза count — її перезапише наступне додавання
            count--;
            Console.WriteLine($"Запис №{id} видалено. Лишилося записів: {count}.");
        }

        // пункт 7: підсумки за один прохід масиву
        static void ShowTotals()
        {
            Console.WriteLine("=== ПІДСУМКИ ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє — підсумків немає.");
                return;
            }

            int records, soldCount, soldTotal;
            int maxPrice, maxId, minPrice, minId;
            double average;

            // усі величини рахуються в одному циклі й повертаються через out
            CalcTotals(prices, sold, ids, count,
                       out records, out soldCount, out soldTotal,
                       out maxPrice, out maxId, out minPrice, out minId,
                       out average);

            Console.WriteLine($"Записів: {records}");
            Console.WriteLine($"Продано автомобілів: {soldCount}");
            Console.WriteLine($"Загальна вартість проданих: {soldTotal} $");
            Console.WriteLine($"Найдорожчий: №{maxId} — {maxPrice} $");
            Console.WriteLine($"Найдешевший: №{minId} — {minPrice} $");
            Console.WriteLine($"Середня ціна: {average:F2} $");
        }

        // один прохід: сума, підсумок за умовою, максимум, мінімум і середнє
        static void CalcTotals(int[] prices, bool[] sold, int[] ids, int count,
                               out int records, out int soldCount, out int soldTotal,
                               out int maxPrice, out int maxId,
                               out int minPrice, out int minId, out double average)
        {
            records = count;
            soldCount = 0;
            soldTotal = 0;

            // починаємо з першого елемента, а не з нуля: у даних бувають від'ємні числа
            maxPrice = prices[0];
            maxId = ids[0];
            minPrice = prices[0];
            minId = ids[0];

            double sum = 0;

            for (int i = 0; i < count; i++)
            {
                sum += prices[i];

                if (sold[i])
                {
                    soldCount++;
                    soldTotal += prices[i];
                }

                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxId = ids[i];
                }

                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minId = ids[i];
                }
            }

            // count > 0 перевірено в ShowTotals, тому ділення безпечне
            average = sum / count;
        }
    }
}
