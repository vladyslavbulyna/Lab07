using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        const int Capacity = 100;

        static int[] ids = new int[Capacity];
        static string[] vins = new string[Capacity];
        static string[] brands = new string[Capacity];
        static int[] modelCodes = new int[Capacity];
        static int[] years = new int[Capacity];
        static int[] mileages = new int[Capacity];
        static string[] colors = new string[Capacity];
        static double[] prices = new double[Capacity];
        static bool[] sold = new bool[Capacity];

        static int count = 0;
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("=== АВТОСАЛОН ===");
                Console.WriteLine("1 — показати всі записи");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAll();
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

        static void ShowAll()
        {
            Console.WriteLine("=== СПИСОК АВТОМОБІЛІВ ===");

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.Write($"{"№",4} {"VIN",-19}{"Марка",-12}{"Мод.",6}{"Рік",6}{"Пробіг",9} ");
            Console.WriteLine($"{"Колір",-10}{"Ціна",11}{"Продано",9}");
            Console.WriteLine(new string('-', 88));

            for (int i = 0; i < count; i++)
            {
                string mark = sold[i] ? "так" : "ні";
                Console.Write($"{ids[i],4} {vins[i],-19}{brands[i],-12}{modelCodes[i],6}{years[i],6}{mileages[i],9} ");
                Console.WriteLine($"{colors[i],-10}{prices[i],11:F0}{mark,9}");
            }

            Console.WriteLine(new string('-', 88));
            Console.WriteLine($"Записів: {count}.");
        }
    }
}
