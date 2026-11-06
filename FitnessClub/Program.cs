using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // UTF-8, інакше українські літери в консолі стають знаками питання
            Console.OutputEncoding = Encoding.UTF8;

            bool running = true;

            // Меню крутиться, доки користувач не вибере 0
            while (running)
            {
                Console.WriteLine("============================================================");
                Console.WriteLine("                        АВТОСАЛОН");
                Console.WriteLine("============================================================");
                Console.WriteLine("1 — про програму");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                // вибір читаємо рядком: інакше Enter або буква валять програму
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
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
            Console.WriteLine("=== ПРО ПРОГРАМУ ===");
            Console.WriteLine("Тема проєкту: Автосалон");
            Console.WriteLine();
            Console.WriteLine("Головна сутність: Автомобіль, 8 полів");
            Console.WriteLine("  1. string VIN — ідентифікаційний номер кузова");
            Console.WriteLine("  2. string марка — виробник авто");
            Console.WriteLine("  3. int код моделі — назва береться з довідника моделей");
            Console.WriteLine("  4. int рік випуску — рік, з якого авто в салоні");
            Console.WriteLine("  5. int пробіг — кілометраж, км");
            Console.WriteLine("  6. string колір — колір кузова");
            Console.WriteLine("  7. double ціна — ціна в доларах");
            Console.WriteLine("  8. bool чи проданий — true, якщо авто продане");
            Console.WriteLine();
            Console.WriteLine("Довідник «Модель»: int код, string назва, " +
                              "string марка, bool чи актуальна.");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина теми: середня ціна за марками");
            Console.WriteLine("та кількість проданих авто за місяць.");
        }

        static void Pause()
        {
            Console.Write("\nНатисніть будь-яку клавішу...");

            // під час запуску з файлу зчитати клавішу неможливо, тому просто йдемо далі
            if (Console.IsInputRedirected)
            {
                Console.WriteLine();
                return;
            }

            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
