using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        // Довідник моделей. Автомобіль зберігає тільки код моделі,
        // а назву й марку беремо звідси. Останній рядок — модель,
        // яку зняли з обліку, тому в списку вона показується словами.
        static int[] modelCodes = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        static string[] modelNames = { "A4", "3 Series", "Corolla", "Golf", "E-Class", "Octavia",
                                       "Focus", "Civic", "Superb" };
        static string[] modelBrands = { "Audi", "BMW", "Toyota", "Volkswagen", "Mercedes",
                                        "Skoda", "Ford", "Honda", "Skoda" };
        static bool[] modelActual = { true, true, true, true, true, true, true, true, false };

        // Автомобілі салону. Кожне поле сутності лежить в окремому масиві,
        // а один номер означає той самий автомобіль у всіх масивах.
        static string[] vin = {
            "WAUBH48P5BA012345", "WBA5R11070FH12345", "JTDBR32E7P0123456",
            "WVWZZZ1KZBM234567", "WDDHF8JB4MA345678", "TMBJF7NE2K0456789",
            "WF0AXXGCDA5678901", "JHMFC1F3JX6789012", "TMBJJ7NP1H7901234"
        };
        static string[] carBrand = { "Audi", "BMW", "Toyota", "Volkswagen", "Mercedes", "Skoda",
                                     "Ford", "Honda", "Skoda" };
        static int[] carModel = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        static int[] yearMade = { 2019, 2021, 2020, 2018, 2022, 2017, 2016, 2019, 2017 };
        static int[] mileage = { 78000, 41000, 52000, 96000, 28000, 134000, 152000, 87000, 122000 };
        static string[] color = { "Чорний", "Синій", "Білий", "Сірий", "Чорний", "Білий",
                                  "Червоний", "Сірий", "Зелений" };
        static double[] price = { 18900, 29400, 17300, 14250, 41800, 10900, 8900, 15600, 13500 };
        static bool[] sold = { true, true, false, true, false, true, true, false, false };

        // Марки салону: за ними рахується середня ціна
        static string[] brands = { "Audi", "BMW", "Toyota", "Volkswagen", "Mercedes", "Skoda",
                                   "Ford", "Honda" };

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
                Console.WriteLine("2 — список автомобілів");
                Console.WriteLine("3 — середня ціна за марками");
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
                    {
                        Console.WriteLine("=== СПИСОК АВТОМОБІЛІВ ===");
                        Console.Write($"{"VIN",-19} {"Марка",-12} {"Модель",-16}{"Рік",7}{"Пробіг",10} ");
                        Console.WriteLine($"{"Колір",-10}{"Ціна",12}{"Зі знижкою",12}{"Продано",10}");
                        Console.WriteLine(new string('-', 111));

                        for (int i = 0; i < vin.Length; i++)
                        {
                            // код моделі перетворюємо на назву через довідник
                            string modelName = "знято з обліку";
                            for (int j = 0; j < modelCodes.Length; j++)
                            {
                                if (modelCodes[j] == carModel[i] && modelActual[j])
                                {
                                    modelName = modelNames[j];
                                    break;
                                }
                            }

                            // знижка: 3 % за кожен рік і 5 % за кожні 100 тис. км,
                            // але не більше 30 % — інакше старі авто стають безцінь
                            int age = DateTime.Now.Year - yearMade[i];
                            double discount = age * 0.03 + mileage[i] / 100000.0 * 0.05;
                            if (discount > 0.30)
                            {
                                discount = 0.30;
                            }
                            double finalPrice = price[i] * (1 - discount);

                            string status = sold[i] ? "так" : "ні";
                            Console.Write($"{vin[i],-19} {carBrand[i],-12} {modelName,-16}");
                            Console.Write($"{yearMade[i],7}{mileage[i],10} ");
                            Console.Write($"{color[i],-10}{price[i],12:F2}");
                            Console.WriteLine($"{finalPrice,12:F2}{status,10}");
                        }

                        Console.WriteLine(new string('-', 111));
                        Console.WriteLine($"Усього в салоні: {vin.Length} авто.");
                        Pause();
                        break;
                    }

                    case "3":
                    {
                        Console.WriteLine("=== СЕРЕДНЯ ЦІНА ЗА МАРКАМИ ===");
                        Console.Write($"{"Марка",-14}{"Авто",7}{"Середня ціна",16}");
                        Console.WriteLine($"{"Продано",9}{"Виручка",14}");
                        Console.WriteLine(new string('-', 60));

                        int allCars = 0;
                        int allSold = 0;
                        double allSum = 0;
                        double allRevenue = 0;

                        for (int b = 0; b < brands.Length; b++)
                        {
                            double sum = 0;
                            double revenue = 0;
                            int count = 0;
                            int soldCount = 0;

                            for (int i = 0; i < carBrand.Length; i++)
                            {
                                if (carBrand[i] == brands[b])
                                {
                                    sum += price[i];
                                    count++;
                                    if (sold[i])
                                    {
                                        revenue += price[i];
                                        soldCount++;
                                    }
                                }
                            }

                            // марка без жодного авто не дає середнього: ділити нема на що
                            if (count == 0)
                            {
                                Console.WriteLine($"{brands[b],-14}{0,7}{"—",16}{0,9}{0.0,14:F2}");
                                continue;
                            }

                            Console.Write($"{brands[b],-14}{count,7}{sum / count,16:F2}");
                            Console.WriteLine($"{soldCount,9}{revenue,14:F2}");

                            allCars += count;
                            allSold += soldCount;
                            allSum += sum;
                            allRevenue += revenue;
                        }

                        Console.WriteLine(new string('-', 60));
                        double averageAll = allCars > 0 ? allSum / allCars : 0;
                        Console.Write($"{"Разом",-14}{allCars,7}");
                        Console.WriteLine($"{averageAll,16:F2}{allSold,9}{allRevenue,14:F2}");
                        Pause();
                        break;
                    }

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
