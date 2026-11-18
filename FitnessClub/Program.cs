// Фітнес-клуб, лабораторна 10 (варіант 3). Сутність: Абонемент на паралельних масивах.
using System;
using System.Globalization;
using System.Text;

namespace FitnessClub
{
    internal class Program
    {
        const int Capacity = 100;

        // паралельні масиви сутності «Абонемент» (7 полів)
        static int[] ids = new int[Capacity];
        static string[] clients = new string[Capacity];
        static int[] typeCodes = new int[Capacity];
        static DateTime[] startDates = new DateTime[Capacity];
        static int[] months = new int[Capacity];
        static double[] prices = new double[Capacity];
        static bool[] active = new bool[Capacity];

        static int count = 0;
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("=== ФІТНЕС-КЛУБ ===");
                Console.WriteLine("1 — показати всі абонементи");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                if (choice == "0")
                {
                    Console.WriteLine("До побачення!");
                    break;
                }

                if (choice == "1") ShowAll();
                else Console.WriteLine("Немає такого пункту.");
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
            Console.WriteLine(new string('-', 76));
            Console.WriteLine($"Записів: {count}.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine(
                $"{"№",4} {"Клієнт",-18} {"Тип",5} {"Початок",10} {"Міс.",5} {"Ціна, грн",11} {"Статус",9}");
            Console.WriteLine(new string('-', 76));
        }

        static void PrintSubscription(int i)
        {
            string status = active[i] ? "активний" : "закритий";
            Console.WriteLine(
                $"{ids[i],4} {clients[i],-18} {typeCodes[i],5} {startDates[i]:dd.MM.yyyy} {months[i],5} {prices[i],11:F2} {status,9}");
        }
    }
}
