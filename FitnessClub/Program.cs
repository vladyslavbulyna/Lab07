using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        // Умови автокредиту, за якими табулюється платіж.
        const double CarPrice = 18500.0;
        const double AdvancePart = 0.20;
        const double AnnualRate = 0.149;


        static void Main(string[] args)
        {
            // UTF-8, інакше українські літери в консолі стають знаками питання
            Console.OutputEncoding = Encoding.UTF8;

            // Довідник моделей і весь каталог тепер оголошені тут.
            // Методи не беруть їх зі static-полів — усе приходить параметрами
            // Довідник моделей. Автомобіль зберігає тільки код моделі,
            // а назву й марку беремо звідси. Останній рядок — модель,
            // яку зняли з обліку, тому в списку вона показується словами.
            int[] modelCodes = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            string[] modelNames = { "A4", "3 Series", "Corolla", "Golf", "E-Class", "Octavia",
                                    "Focus", "Civic", "Superb" };
            string[] modelBrands = { "Audi", "BMW", "Toyota", "Volkswagen", "Mercedes", "Skoda",
                                     "Ford", "Honda", "Skoda" };
            bool[] modelActual = { true, true, true, true, true, true, true, true, false };

            // Автомобілі салону. Кожне поле сутності лежить в окремому масиві,
            // а один номер означає той самий автомобіль у всіх масивах.
            string[] vin = {
                "WAUBH48P5BA012345", "WBA5R11070FH12345", "JTDBR32E7P0123456",
                "WVWZZZ1KZBM234567", "WDDHF8JB4MA345678", "TMBJF7NE2K0456789",
                "WF0AXXGCDA5678901", "JHMFC1F3JX6789012", "TMBJJ7NP1H7901234"
            };
            string[] carBrand = { "Audi", "BMW", "Toyota", "Volkswagen", "Mercedes", "Skoda",
                                  "Ford", "Honda", "Skoda" };
            int[] carModel = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            int[] yearMade = { 2019, 2021, 2020, 2018, 2022, 2017, 2016, 2019, 2017 };
            int[] mileage = { 78000, 41000, 52000, 96000, 28000, 134000, 152000, 87000, 122000 };
            string[] color = { "Чорний", "Синій", "Білий", "Сірий", "Чорний", "Білий", "Червоний",
                               "Сірий", "Зелений" };
            double[] carPrice = { 18900, 29400, 17300, 14250, 41800, 10900, 8900, 15600, 13500 };
            bool[] sold = { true, true, false, true, false, true, true, false, false };

            // Продажі за дванадцять місяців: рядок — марка, стовпець — місяць.
            string[] brands = { "Audi", "BMW", "Toyota", "Volkswagen", "Mercedes", "Skoda",
                                "Ford", "Honda" };
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер",
                                "Жов", "Лис", "Гру" };
            int[,] sales = {
                { 3, 2, 4, 1, 5, 2, 3, 0, 4, 2, 1, 3 },
                { 2, 1, 3, 2, 2, 4, 1, 2, 3, 1, 2, 2 },
                { 5, 4, 6, 3, 7, 4, 5, 3, 6, 4, 3, 5 },
                { 4, 3, 5, 2, 4, 3, 4, 1, 3, 3, 2, 4 },
                { 1, 1, 2, 1, 1, 2, 1, 0, 2, 1, 1, 1 },
                { 6, 5, 7, 4, 8, 5, 6, 4, 7, 5, 4, 6 },
                { 3, 2, 3, 2, 2, 3, 2, 1, 3, 2, 2, 3 },
                { 2, 2, 3, 1, 3, 2, 2, 1, 2, 2, 1, 2 }
            };


            // Ціни, які користувач вводить сам: масив на 100 клітинок і лічильник
            double[] prices = new double[100];
            int count = 0;

            // Назви моделей для списку рахуються один раз: код моделі
            // перетворює на назву окремий метод
            string[] modelNamesForList = new string[vin.Length];
            for (int i = 0; i < vin.Length; i++)
            {
                modelNamesForList[i] = ModelName(carModel[i], modelCodes, modelNames, modelActual);
            }

            bool running = true;

            // Меню крутиться, доки користувач не вибере 0
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                // у Main лишилися тільки виклики, а дані передаються параметрами
                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2":
                        ShowCars(vin, carBrand, modelNamesForList, yearMade,
                                 mileage, color, carPrice, sold);
                        Pause();
                        break;
                    case "3":
                        ShowAveragePrice(brands, carBrand, carPrice, sold, vin.Length);
                        Pause();
                        break;
                    case "4": RunSalesTable(brands, months, sales); Pause(); break;
                    case "5": RunCreditTable(); Pause(); break;
                    case "6":
                        AddPrice(prices, ref count, ReadDouble("Ціна надходження, $: ", 1000, 200000));
                        Pause();
                        break;
                    case "7": ShowPrices(prices, count); Pause(); break;
                    case "8": ShowPriceStatistics(prices, count); Pause(); break;
                    case "9":
                        int number = ReadInt("Номер ціни для видалення: ", 1, prices.Length);
                        RemovePriceAt(prices, ref count, number);
                        Pause();
                        break;
                    case "10": ShowReferenceDemo(); Pause(); break;
                    case "0": running = false; Console.WriteLine("До побачення!"); break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Пункти меню живуть окремо: Main показує перелік дій, а не малює рамку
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
            Console.WriteLine("6 — додати ціну надходження");
            Console.WriteLine("7 — показати ціни надходжень");
            Console.WriteLine("8 — статистика цін");
            Console.WriteLine("9 — видалити ціну за номером");
            Console.WriteLine("10 — дослід: значиме та посилальне передавання");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пауза перед поверненням у меню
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

        // Довідка про програму: тема, сутність і поля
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

        // Список автомобілів. Усі масиви прийшли параметрами, назви моделей
        // уже пораховані в Main, ціну зі знижкою рахує DiscountedPrice
        static void ShowCars(string[] vin, string[] carBrand, string[] modelNamesForList,
                             int[] yearMade, int[] mileage, string[] color,
                             double[] carPrice, bool[] sold)
        {
            Console.WriteLine("=== СПИСОК АВТОМОБІЛІВ ===");
            Console.Write($"{"VIN",-19} {"Марка",-12} {"Модель",-16}{"Рік",7}{"Пробіг",10} ");
            Console.WriteLine($"{"Колір",-10}{"Ціна",12}{"Зі знижкою",12}{"Продано",10}");
            Console.WriteLine(new string('-', 111));

            for (int i = 0; i < vin.Length; i++)
            {
                double finalPrice = DiscountedPrice(carPrice[i], yearMade[i], mileage[i]);
                string status = sold[i] ? "так" : "ні";

                Console.Write($"{vin[i],-19} {carBrand[i],-12} {modelNamesForList[i],-16}");
                Console.Write($"{yearMade[i],7}");
                Console.Write($"{mileage[i],10} {color[i],-10}{carPrice[i],12:F2}");
                Console.WriteLine($"{finalPrice,12:F2}{status,10}");
            }

            Console.WriteLine(new string('-', 111));
            Console.WriteLine($"Усього в салоні: {vin.Length} авто.");
        }

        // Код моделі перетворюється на назву. Довідник прийшов параметрами,
        // тому метод не залежить від жодного поля класу
        static string ModelName(int code, int[] modelCodes, string[] modelNames, bool[] modelActual)
        {
            for (int j = 0; j < modelCodes.Length; j++)
            {
                if (modelCodes[j] == code && modelActual[j])
                {
                    return modelNames[j];
                }
            }

            return "знято з обліку";
        }

        // Ціна зі знижкою: 3 % за кожен рік і 5 % за кожні 100 тис. км,
        // але не більше 30 %. Метод тільки рахує й повертає число
        static double DiscountedPrice(double price, int year, int mileageKm)
        {
            int age = DateTime.Now.Year - year;
            double discount = age * 0.03 + mileageKm / 100000.0 * 0.05;

            if (discount > 0.30)
            {
                discount = 0.30;
            }

            return price * (1 - discount);
        }

        // Середня ціна за марками: марки прийшли параметром,
        // каталог теж, тому метод можна викликати для будь-якого набору даних
        static void ShowAveragePrice(string[] brands, string[] carBrand, double[] carPrice,
                                     bool[] sold, int count)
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
                int cars = 0;
                int soldCount = 0;

                for (int i = 0; i < count; i++)
                {
                    if (carBrand[i] == brands[b])
                    {
                        sum += carPrice[i];
                        cars++;

                        if (sold[i])
                        {
                            revenue += carPrice[i];
                            soldCount++;
                        }
                    }
                }

                // марка без жодного авто не дає середнього: ділити нема на що
                if (cars == 0)
                {
                    Console.WriteLine($"{brands[b],-14}{0,7}{"—",16}{0,9}{0.0,14:F2}");
                    continue;
                }

                Console.Write($"{brands[b],-14}{cars,7}{sum / cars,16:F2}");
                Console.WriteLine($"{soldCount,9}{revenue,14:F2}");

                allCars += cars;
                allSold += soldCount;
                allSum += sum;
                allRevenue += revenue;
            }

            Console.WriteLine(new string('-', 60));
            double averageAll = allCars > 0 ? allSum / allCars : 0;
            Console.Write($"{"Разом",-14}{allCars,7}");
            Console.WriteLine($"{averageAll,16:F2}{allSold,9}{allRevenue,14:F2}");
        }

        // Збирає розміри таблиці: усе введення тут, малювання — у ShowSalesTable
        static void RunSalesTable(string[] brands, string[] months, int[,] sales)
        {
            Console.WriteLine("=== ПРОДАЖІ ЗА МАРКАМИ ТА МІСЯЦЯМИ ===");

            int rows = ReadInt($"Скільки марок показати (1–{brands.Length}): ", 1, brands.Length);
            int cols = ReadInt($"Скільки місяців показати (1–{months.Length}): ", 1, months.Length);

            Console.WriteLine();
            ShowSalesTable(brands, months, sales, rows, cols);
        }

        // Таблиця продажів малюється за готовими розмірами:
        // усередині вже нічого не питається
        static void ShowSalesTable(string[] brands, string[] months, int[,] sales, int rows, int cols)
        {
            // підсумок стовпця накопичується поза рядковим циклом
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
                // підсумок рядка свій для кожної марки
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
        }

        // Збирає межі та крок табулювання. Числа читає ReadDouble,
        // тому помилкове введення не вибиває в меню, а перепитується
        static void RunCreditTable()
        {
            Console.WriteLine("=== ПЛАТІЖ ЗА АВТОКРЕДИТОМ ===");
            Console.WriteLine($"Авто за {CarPrice:F0} $, аванс {AdvancePart:P0}, " +
                              $"ставка {AnnualRate:P1} річних");

            double from = ReadDouble("Початок строку, років: ", 0.5, 10);
            double to = ReadDouble("Кінець строку, років: ", from, 10);
            double step = ReadDouble("Крок, років: ", 0.1, 5);

            Console.WriteLine();
            ShowCreditTable(from, to, step);
        }

        // Таблиця платежу за кредитом: межі прийшли параметрами,
        // а сам платіж рахує CalculateMonthlyPayment
        static void ShowCreditTable(double from, double to, double step)
        {
            // кредит — це ціна без авансу
            double loan = CarPrice * (1 - AdvancePart);

            Console.Write($"{"Строк, років",13}{"Місяців",9}{"Платіж, $",12}");
            Console.WriteLine($"{"Усього, $",12}{"Переплата, $",13}");
            Console.WriteLine(new string('-', 59));

            // 1e-9 компенсує похибку double, інакше останній рядок
            // для кроку 0,5 може зникнути через 5,4999999
            for (double years = from; years <= to + 1e-9; years += step)
            {
                double monthCount = years * 12;
                double payment = CalculateMonthlyPayment(loan, monthCount, AnnualRate);
                double total = payment * monthCount;

                Console.Write($"{years,13:F1}{monthCount,9:F0}{payment,12:F2}");
                Console.WriteLine($"{total,12:F2}{total - loan,13:F2}");
            }

            Console.WriteLine(new string('-', 59));
        }

        // Ануїтетний платіж: P * r / (1 - (1 + r)^-n), де r — місячна ставка.
        // Метод нічого не виводить, тому його можна викликати будь-де
        static double CalculateMonthlyPayment(double loan, double months, double annualRate)
        {
            double monthRate = annualRate / 12;
            return loan * monthRate / (1 - Math.Pow(1 + monthRate, -months));
        }

        // Читає дробове число й повертає його. Поки введення не число
        // або не входить у межі — повідомляє про помилку й питає знову.
        // Крім підказки та повідомлень про помилку, метод нічого не друкує
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine() ?? "";

                if (!double.TryParse(text, out double value))
                {
                    Console.WriteLine("Помилка: це не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min:F1} до {max:F1}.");
                    continue;
                }

                return value;
            }
        }

        // Те саме для цілих чисел: кількість рядків, стовпців і номер запису
        // не може бути дробовим
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine() ?? "";

                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Додає ціну в першу вільну клітинку масиву. Масив іде без ref —
        // він посилальний, а лічильник int довелося б повертати окремо,
        // тому його передаємо через ref: без ref збільшення забулося б
        static void AddPrice(double[] prices, ref int count, double value)
        {
            if (count == prices.Length)
            {
                Console.WriteLine("Місця більше немає: масив на 100 цін заповнений.");
                return;
            }

            prices[count] = value;
            count++;

            Console.WriteLine($"Додано {value:F2} $. Усього цін у списку: {count}.");
        }

        // Показує заповнену частину масиву таблицею з номерами.
        // Нічого не питає: масив і лічильник прийшли параметрами
        static void ShowPrices(double[] prices, int count)
        {
            Console.WriteLine("=== ЦІНИ НАДХОДЖЕНЬ ===");

            if (count == 0)
            {
                Console.WriteLine("Список порожній: спочатку додайте ціну (п. 6).");
                return;
            }

            Console.WriteLine($"{"№",5}{"Ціна, $",14}");
            Console.WriteLine(new string('-', 19));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,5}{prices[i],14:F2}");
            }

            Console.WriteLine(new string('-', 19));
            Console.WriteLine($"Заповнено {count} з {prices.Length} клітинок масиву.");
        }

        // Видаляє ціну із заданим номером: зсуває наступні елементи вліво
        // й зменшує лічильник. Номер неправильний — повідомлення й вихід без змін
        static void RemovePriceAt(double[] prices, ref int count, int index)
        {
            if (index < 1 || index > count)
            {
                Console.WriteLine($"Немає ціни №{index}: у списку {count}. Змін немає.");
                return;
            }

            // зсув ліворуч: кожен наступний запис стає на місце видаленого
            for (int i = index - 1; i < count - 1; i++)
            {
                prices[i] = prices[i + 1];
            }

            count--;

            // останню клітинку затираємо, щоб старе значення не лишилося за лічильником
            prices[count] = 0;

            Console.WriteLine($"Видалено ціну №{index}. У списку: {count}.");
        }

        // Сума й середнє за заповненою частиною масиву. Два результати
        // повертаються через out, бо return віддає лише одне значення
        static void PriceStatistics(double[] prices, int count, out double sum, out double average)
        {
            sum = 0;

            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
            }

            // без перевірки count > 0 порожній список дав би ділення на нуль,
            // а double тихо повернув би NaN і зіпсував подальші обчислення
            average = count > 0 ? sum / count : 0;
        }

        // Найбільша ціна та її номер. Порожній список оброблено окремо:
        // до prices[0] не звертаємось, поки count == 0
        static void FindMaxPrice(double[] prices, int count, out double max, out int number)
        {
            max = 0;
            number = 0;

            if (count == 0)
            {
                return;
            }

            max = prices[0];
            number = 1;

            for (int i = 1; i < count; i++)
            {
                if (prices[i] > max)
                {
                    max = prices[i];
                    number = i + 1;
                }
            }
        }

        // Підсумкові показники списку цін. Метод лише виводить:
        // числа він отримує з out-параметрів інших методів
        static void ShowPriceStatistics(double[] prices, int count)
        {
            Console.WriteLine("=== СТАТИСТИКА ЦІН ===");

            // порожній список — окремий випадок, а не «нульове середнє»
            if (count == 0)
            {
                Console.WriteLine("Список порожній: рахувати нема з чого.");
                return;
            }

            PriceStatistics(prices, count, out double sum, out double average);
            FindMaxPrice(prices, count, out double max, out int number);

            Console.WriteLine($"Записів: {count}");
            Console.WriteLine($"Сума: {sum:F2} $");
            Console.WriteLine($"Середня ціна: {average:F2} $");
            Console.WriteLine($"Найдорожче авто: {max:F2} $ (запис №{number})");
        }

        // Намагається збільшити int-параметр без ref. Метод отримав копію,
        // тому в Main число не зміниться
        static void TryIncrease(int summary)
        {
            summary = summary + 500;
        }

        // Те саме число, але через ref: метод працює з оригіналом
        static void IncreaseRef(ref int summary)
        {
            summary = summary + 500;
        }

        // Міняє елемент масиву. Масив посилальний, тому зміна клітинки
        // видно в Main без ref і без return
        static void IncreaseFirst(double[] prices)
        {
            prices[0] = prices[0] + 500;
        }

        // Пункт 10: дослід зі значимим і посилальним передаванням.
        // Друкує стан до і після кожного виклику
        static void ShowReferenceDemo()
        {
            Console.WriteLine("=== ДОСЛІД: ЗНАЧИМЕ ТА ПОСИЛАЛЬНЕ ПЕРЕДАВАННЯ ===");

            int summary = 10000;
            Console.WriteLine($"int summary до виклику: {summary}");

            TryIncrease(summary);
            Console.WriteLine($"після TryIncrease(summary): {summary}");
            Console.WriteLine("   не змінилося: метод міняв копію, а не оригінал");

            IncreaseRef(ref summary);
            Console.WriteLine($"після IncreaseRef(ref summary): {summary}");
            Console.WriteLine("   змінилося: працювали з оригіналом через ref");

            double[] sample = { 12500.0, 18900.0, 24300.0 };
            Console.WriteLine($"double[] sample[0] до виклику: {sample[0]:F2}");

            IncreaseFirst(sample);
            Console.WriteLine($"після IncreaseFirst(sample): {sample[0]:F2}");
            Console.WriteLine("   змінилося: копіювалася лише адреса масиву, дані ті самі");
        }
    }
}
