using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        // Місткість сховища: стільки комірок виділено під кожне поле.
        // Масиви не ростуть: щоб збільшити сховище, змінюється лише це число.
        const int Capacity = 100;

        // Паралельні масиви: один масив на поле запису.
        // Значення одного автомобіля лежать у всіх масивах під однаковим індексом.
        static int[] ids = new int[Capacity];
        static string[] vins = new string[Capacity];
        static string[] brands = new string[Capacity];
        static int[] modelCodes = new int[Capacity];
        static int[] years = new int[Capacity];
        static int[] mileages = new int[Capacity];
        static string[] colors = new string[Capacity];
        static double[] prices = new double[Capacity];
        static bool[] sold = new bool[Capacity];

        // count — скільки комірок зайнято: перебирати масиви треба саме до нього,
        // а не до Capacity, інакше в таблицю потрапляють порожні рядки.
        static int count = 0;

        // nextId — номер, який отримає наступний запис. Номер видає програма,
        // користувач його не вводить, тому nextId ведеться окремо від count.
        static int nextId = 1;

        static void Main(string[] args)
        {
            // UTF-8, щоб українські літери в консолі не перетворювалися на знаки питання
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAll();
                        Pause();
                        break;
                    case "2":
                        AddCar();
                        Pause();
                        break;
                    case "3":
                        FillDemo();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== АВТОСАЛОН ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — заповнити готовими даними");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.Write("\nНатисніть будь-яку клавішу...");
            if (Console.IsInputRedirected)
            {
                Console.WriteLine();
                return;
            }

            Console.ReadKey(true);
            Console.Clear();
        }

        static void AddCar()
        {
            Console.WriteLine("=== ДОДАТИ АВТОМОБІЛЬ ===");

            // Без цієї перевірки 101-й запис дав би IndexOutOfRangeException
            // і програму закрило б, тому вона стоїть на початку, а не після запису.
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене, додати більше не можна.");
                return;
            }

            // Спершу всі поля збираються в локальні змінні й перевіряються.
            // У масиви запис іде цілком: якщо користувач перерве введення,
            // у сховищі не лишиться напівзаповненого рядка.
            string vin = ReadText("VIN: ");
            string brand = ReadText("Марка: ");
            int model = ReadInt("Код моделі (1–9): ", 1, 9);
            int year = ReadInt("Рік випуску (1990–2026): ", 1990, 2026);
            int mileage = ReadInt("Пробіг, км (0–500000): ", 0, 500000);
            string color = ReadText("Колір: ");
            double price = ReadDouble("Ціна, $ (1000–1000000): ", 1000, 1000000);
            bool isSold = ReadInt("Продано? (1 — так, 0 — ні): ", 0, 1) == 1;

            Add(vin, brand, model, year, mileage, color, price, isSold);

            // count уже збільшено, тому номер останнього запису — ids[count - 1]
            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        // Єдине місце в програмі, де пишуться масиви записів.
        // Індекси не розсинхронізуються, бо всі масиви змінюються в одному місці.
        static void Add(string vin, string brand, int model, int year, int mileage,
                        string color, double price, bool isSold)
        {
            ids[count] = nextId;
            vins[count] = vin;
            brands[count] = brand;
            modelCodes[count] = model;
            years[count] = year;
            mileages[count] = mileage;
            colors[count] = color;
            prices[count] = price;
            sold[count] = isSold;
            count++;
            nextId++;
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text.Length > 0)
                {
                    return text;
                }
                Console.WriteLine("Поле не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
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
                if (double.TryParse(Console.ReadLine(), out double value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static void FillDemo()
        {
            Console.WriteLine("=== ГОТОВІ ДАНІ ===");

            if (count + 6 > Capacity)
            {
                Console.WriteLine("Сховище заповнене, додати більше не можна.");
                return;
            }

            Add("WAUBH48P5BA012345", "Audi", 1, 2019, 78000, "Чорний", 18900, true);
            Add("WBA5R11070FH12345", "BMW", 2, 2021, 41000, "Синій", 29400, true);
            Add("JTDBR32E7P0123456", "Toyota", 3, 2020, 52000, "Білий", 17300, false);
            Add("WVWZZZ1KZBM234567", "Volkswagen", 4, 2018, 96000, "Сірий", 14250, true);
            Add("WDDHF8JB4MA345678", "Mercedes", 5, 2022, 28000, "Чорний", 41800, false);
            Add("TMBJF7NE2K0456789", "Skoda", 6, 2017, 134000, "Білий", 10900, true);

            Console.WriteLine($"Додано 6 записів. Усього в сховищі: {count}.");
        }

        static void ShowAll()
        {
            Console.WriteLine("=== СПИСОК АВТОМОБІЛІВ ===");

            // Порожнє сховище: таблицю не малюємо, бо всі комірки містять нулі й null
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.Write($"{"№",4} {"VIN",-19}{"Марка",-12}{"Мод.",6}{"Рік",6}{"Пробіг",9} ");
            Console.WriteLine($"{"Колір",-10}{"Ціна",11}{"Продано",9}");
            Console.WriteLine(new string('-', 88));

            // Обхід заповненої частини масивів: від 0 до count, а не до Capacity
            for (int i = 0; i < count; i++)
            {
                string mark = sold[i] ? "так" : "ні";
                Console.Write($"{ids[i],4} {vins[i],-19}{brands[i],-12}{modelCodes[i],6}{years[i],6}{mileages[i],9} ");
                Console.WriteLine($"{colors[i],-10}{prices[i],11:F0}{mark,9}");
            }

            Console.WriteLine(new string('-', 88));
            Console.WriteLine($"Записів: {count}.");
            Console.WriteLine($"Середня ціна: {AveragePrice(prices, count):F0} $");
            Console.WriteLine($"Продано: {SoldCount(sold, count)} із {count}");
        }

        // Підсумок теми: середня ціна за заповненою частиною. Масиви й лічильник
        // приходять параметрами, метод нічого не друкує — лише повертає число.
        static double AveragePrice(double[] prices, int count)
        {
            // Порожнє сховище: ділення на нуль недопустиме, тому повертаємо 0
            if (count == 0)
            {
                return 0;
            }

            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
            }

            return sum / count;
        }

        // Другий підсумок: скільки проданих авто серед записів.
        static int SoldCount(bool[] sold, int count)
        {
            int result = 0;

            for (int i = 0; i < count; i++)
            {
                if (sold[i])
                {
                    result++;
                }
            }

            return result;
        }
    }
}
