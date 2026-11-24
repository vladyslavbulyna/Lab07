// Автосалон, лабораторна 10 (варіант 16). Облік машин на паралельних масивах.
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
                Console.WriteLine("3 — заповнити прикладами");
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
                    FillDemo();
                }
                else
                {
                    Console.WriteLine("Немає такого пункту.");
                }
            }
        }

        // пункт меню 3: 5–7 готових записів, щоб не вводити все руками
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

        // додавання без питань: ті самі перевірки, що й у ручному введенні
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
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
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

            Console.WriteLine($"{"№",4}{"VIN",-19}{"Марка",-12}{"Модель",7}{"Рік",6}{"Пробіг",9}{"Колір",10}{"Ціна",8}{"Продано",9}");
            Console.WriteLine(new string('-', 82));

            // обхід тільки заповненої частини масивів
            for (int i = 0; i < count; i++)
            {
                string mark = sold[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4} {vins[i],-19}{brands[i],-12}{modelCodes[i],7}{years[i],6}{mileages[i],9}{colors[i],10}{prices[i],8}{mark,9}");
            }

            Console.WriteLine(new string('-', 82));
            Console.WriteLine($"Записів: {count}.");
            Console.WriteLine($"Середня ціна: {AveragePrice(prices, count)} $");
            Console.WriteLine($"Продано: {SoldCount(sold, count)} із {count}");
        }

        // підсумок теми: середня ціна. Нічого не друкує, лише повертає число.
        static int AveragePrice(int[] prices, int count)
        {
            if (count == 0) return 0;   // ділення на нуль не буде

            int sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
            }

            return sum / count;
        }

        // скільки авто продано
        static int SoldCount(bool[] sold, int count)
        {
            int result = 0;
            for (int i = 0; i < count; i++)
            {
                if (sold[i]) result++;
            }

            return result;
        }
    }
}
