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

        // Продажі за дванадцять місяців: рядок — марка, стовпець — місяць.
        static string[] brands = { "Audi", "BMW", "Toyota", "Volkswagen", "Mercedes", "Skoda",
                                   "Ford", "Honda" };
        static string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер",
                                   "Жов", "Лис", "Гру" };
        static int[,] sales = {
            { 3, 2, 4, 1, 5, 2, 3, 0, 4, 2, 1, 3 },
            { 2, 1, 3, 2, 2, 4, 1, 2, 3, 1, 2, 2 },
            { 5, 4, 6, 3, 7, 4, 5, 3, 6, 4, 3, 5 },
            { 4, 3, 5, 2, 4, 3, 4, 1, 3, 3, 2, 4 },
            { 1, 1, 2, 1, 1, 2, 1, 0, 2, 1, 1, 1 },
            { 6, 5, 7, 4, 8, 5, 6, 4, 7, 5, 4, 6 },
            { 3, 2, 3, 2, 2, 3, 2, 1, 3, 2, 2, 3 },
            { 2, 2, 3, 1, 3, 2, 2, 1, 2, 2, 1, 2 }
        };

        // Умови автокредиту, за якими табулюється платіж.
        const double CarPrice = 18500.0;
        const double AdvancePart = 0.20;
        const double AnnualRate = 0.149;

        static void Main(string[] args)
        {
            // UTF-8, інакше українські літери в консолі стають знаками питання
            Console.OutputEncoding = Encoding.UTF8;

            bool running = true;

            // Меню крутиться, доки користувач не вибере 0
            while (running)
            {
                ShowMenu();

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

                    case "4":
                    {
                        Console.WriteLine("=== ПРОДАЖІ ЗА МАРКАМИ ТА МІСЯЦЯМИ ===");
                        Console.Write($"Скільки марок показати (1–{brands.Length}): ");
                        string sizeRows = Console.ReadLine() ?? "";
                        Console.Write($"Скільки місяців показати (1–{months.Length}): ");
                        string sizeCols = Console.ReadLine() ?? "";

                        // розміри таблиці перевіряємо окремо: при помилці
                        // повертаємось у меню, нічого не малюючи
                        if (!int.TryParse(sizeRows, out int rows) || rows < 1 || rows > brands.Length)
                        {
                            Console.WriteLine($"Помилка: кількість марок — ціле число " +
                                              $"від 1 до {brands.Length}.");
                            Pause();
                            break;
                        }
                        if (!int.TryParse(sizeCols, out int cols) || cols < 1 || cols > months.Length)
                        {
                            Console.WriteLine($"Помилка: кількість місяців — ціле число " +
                                              $"від 1 до {months.Length}.");
                            Pause();
                            break;
                        }

                        Console.WriteLine();

                        // підсумок стовпця накопичується поза рядковим циклом,
                        // тому масив під нього створюємо до таблиці
                        int[] colSums = new int[cols];
                        int grand = 0;

                        Console.Write($"{"Марка",-13}");
                        for (int c = 0; c < cols; c++)
                        {
                            Console.Write($"{months[c],7}");
                        }
                        Console.WriteLine($"{"Разом",8}");
                        Console.WriteLine(new string('-', 13 + cols * 7 + 8));

                        for (int r = 0; r < rows; r++)
                        {
                            // підсумок рядка свій для кожної марки, тому він
                            // оголошений саме всередині зовнішнього циклу
                            int rowSum = 0;
                            Console.Write($"{brands[r],-13}");

                            for (int c = 0; c < cols; c++)
                            {
                                int value = sales[r, c];
                                Console.Write($"{value,7}");
                                rowSum += value;
                                colSums[c] += value;
                            }

                            Console.WriteLine($"{rowSum,8}");
                            grand += rowSum;
                        }

                        Console.WriteLine(new string('-', 13 + cols * 7 + 8));
                        Console.Write($"{"Всього",-13}");
                        for (int c = 0; c < cols; c++)
                        {
                            Console.Write($"{colSums[c],7}");
                        }
                        Console.WriteLine($"{grand,8}");

                        // найжвавіший місяць у вибраному діапазоні
                        int best = 0;
                        for (int c = 1; c < cols; c++)
                        {
                            if (colSums[c] > colSums[best])
                            {
                                best = c;
                            }
                        }
                        Console.WriteLine($"Найбільше продано в місяці: {months[best]} — " +
                                          $"{colSums[best]} авто.");

                        Pause();
                        break;
                    }

                    case "5":
                    {
                        Console.WriteLine("=== ПЛАТІЖ ЗА АВТОКРЕДИТОМ ===");
                        Console.WriteLine($"Авто за {CarPrice:F0} $, аванс {AdvancePart:P0}, " +
                                          $"ставка {AnnualRate:P1} річних");
                        Console.Write("Початок строку, років: ");
                        string textFrom = Console.ReadLine() ?? "";
                        Console.Write("Кінець строку, років: ");
                        string textTo = Console.ReadLine() ?? "";
                        Console.Write("Крок, років: ");
                        string textStep = Console.ReadLine() ?? "";

                        if (!double.TryParse(textFrom, out double from) || from < 0.5 || from > 10)
                        {
                            Console.WriteLine("Помилка: початок строку — число від 0,5 до 10.");
                            Pause();
                            break;
                        }
                        if (!double.TryParse(textTo, out double to) || to < from || to > 10)
                        {
                            Console.WriteLine("Помилка: кінець строку — число не менше початку " +
                                              "і не більше 10.");
                            Pause();
                            break;
                        }
                        if (!double.TryParse(textStep, out double step) || step < 0.1 || step > 5)
                        {
                            Console.WriteLine("Помилка: крок — число від 0,1 до 5.");
                            Pause();
                            break;
                        }

                        // кредит — це ціна без авансу, ставка — місячна
                        double loan = CarPrice * (1 - AdvancePart);
                        double monthRate = AnnualRate / 12;

                        Console.WriteLine();
                        Console.Write($"{"Строк, років",13}{"Місяців",9}{"Платіж, $",12}");
                        Console.WriteLine($"{"Усього, $",12}{"Переплата, $",13}");
                        Console.WriteLine(new string('-', 59));

                        // 1e-9 компенсує похибку double, інакше останній рядок
                        // для кроку 0,5 може зникнути через 5,4999999
                        for (double years = from; years <= to + 1e-9; years += step)
                        {
                            double monthCount = years * 12;
                            // формула ануїтетного платежу: P * r / (1 - (1 + r)^-n)
                            double payment = loan * monthRate
                                             / (1 - Math.Pow(1 + monthRate, -monthCount));
                            double total = payment * monthCount;

                            Console.Write($"{years,13:F1}{monthCount,9:F0}{payment,12:F2}");
                            Console.WriteLine($"{total,12:F2}{total - loan,13:F2}");
                        }

                        Console.WriteLine(new string('-', 59));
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

        // Пункти меню живуть окремо: Main має показувати перелік дій,
        // а не малювати рамку з текстом
        static void ShowMenu()
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("                        АВТОСАЛОН");
            Console.WriteLine("============================================================");
            Console.WriteLine("1 — про програму");
            Console.WriteLine("2 — список автомобілів");
            Console.WriteLine("3 — середня ціна за марками");
            Console.WriteLine("4 — продажі за марками та місяцями");
            Console.WriteLine("5 — платіж за автокредитом");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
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
