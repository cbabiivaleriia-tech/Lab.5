using System.IO;
using System.Security.Cryptography;
using System.Text;

class Flowers
{
    public int Id;
    public string Name;
    public string Category;
    public double Price;
    public int Quantity;
    public DateTime DateAdded;

    public Flowers(int id, string name, string category, double price, int quantity, DateTime date)
    {
        Id = id;
        Name = name;
        Category = category;
        Price = price;
        Quantity = quantity;
        DateAdded = date;
    }

    public string ToCsv()
    {
        return $"{Id},{Name},{Category},{Price},{Quantity},{DateAdded}";
    }

    public static bool TryFromCsv(string line, out Flowers flower)
    {
        flower = null;
        var p = line.Split(',');
        if (p.Length != 6) return false;

        if (!int.TryParse(p[0], out int id)) return false;
        if (!double.TryParse(p[3], out double price)) return false;
        if (!int.TryParse(p[4], out int qty)) return false;
        if (!DateTime.TryParse(p[5], out DateTime date)) return false;

        flower = new Flowers(id, p[1], p[2], price, qty, date);
        return true;
    }

    public double TotalValue()
    {
        return Price * Quantity;
    }

    public void PrintRow(int index)
    {
        Console.WriteLine(
            "{0,-4} | {1,-15} | {2,-12} | {3,8:N2} | {4,6} | {5,-10}",
            index, Name, Category, Price, Quantity, DateAdded.ToShortDateString()
        );
    }
}
static class FlowerCsv
{
    public static void Init()
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "Id,Name,Category,Price,Quantity,DateAdded" + Environment.NewLine);
        }
    }

    static string filePath = "flowers.csv";
    static string header = "Id,Name,Category,Price,Quantity,DateAdded";

    static void EnsureFile()
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, header + Environment.NewLine);
        }
    }

    public static List<Flowers> LoadAll()
    {
        EnsureFile();
        var list = new List<Flowers>();
        var lines = File.ReadAllLines(filePath);

        if (lines.Length == 0 || lines[0] != header)
            return list;

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            if (Flowers.TryFromCsv(lines[i], out Flowers f))
                list.Add(f);
        }

        return list;
    }

    public static int GetNextId()
    {
        int max = 0;
        foreach (var f in LoadAll())
            if (f.Id > max) max = f.Id;
        return max + 1;
    }

    public static void Add(Flowers flower)
    {
        EnsureFile();
        File.AppendAllText(filePath, flower.ToCsv() + Environment.NewLine);
    }

    public static void Overwrite(List<Flowers> flowers)
    {
        EnsureFile();
        var lines = new List<string> { header };
        foreach (var f in flowers)
            lines.Add(f.ToCsv());
        File.WriteAllLines(filePath, lines);
    }

    public static void DeleteById(int id)
    {
        var list = LoadAll();
        list.RemoveAll(f => f.Id == id);
        Overwrite(list);
    }
    
    public static void Update(Flowers updated)
    {
        var list = LoadAll();
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].Id == updated.Id)
            {
                list[i] = updated;
                break;
            }
        }
        Overwrite(list);
    }
}

class Program
{
    // ------------------ КОЛЕКЦІЇ ------------------
    static List<Flowers> flowers = new List<Flowers>();
    static List<string> systemLog = new List<string>();

    static double[] purchaseHistory = new double[200];
    static int purchaseIndex = 0;

    // ------------------ ЛІЧИЛЬНИКИ ------------------
    static int flowerIdCounter = 0;
    const int MAX_FLOWERS = 100;

    // ------------------ ФАЙЛ ЖУРНАЛУ ------------------
    static string logFile = "system_log.csv"; 

    // ------------------ ПОКУПКА ------------------
    static double lastTotalPrice = 0;
    static double lastDiscount = 0;
    static DateTime lastPurchaseDate;
    static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Login();

        flowers = FlowerCsv.LoadAll();
        if (flowers.Count == 0)
        {
            SeedTestData(); 
            FlowerCsv.Overwrite(flowers); 
        }
        MainMenu();
    }

    // АВТОРИЗАЦІЯ
    static void Login()
        {
            string correctLogin = "admin";
            string correctPassword = "1234";
            int attempts = 3;

            while (attempts > 0)
            {
                Console.Clear();
                Console.WriteLine("========= ВХІД У СИСТЕМУ =========");
                Console.Write("Логін: ");
                string login = Console.ReadLine();
                Console.Write("Пароль: ");
                string password = Console.ReadLine();

                if (login == correctLogin && password == correctPassword)
                {
                systemLog.Add("Успішний вхід у систему");
                Log("Успішний вхід у систему");
                return;
                }

                attempts--;
                Console.WriteLine($"Помилка. Спроб залишилось: {attempts}");
                Console.ReadKey();
            }

            Console.WriteLine("Доступ заборонено.");
            Environment.Exit(0);
        }

        // ГОЛОВНЕ МЕНЮ
        static void MainMenu()
        {
            bool work = true;

            while (work)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("============== КВІТКОВИЙ МАГАЗИН ==============");
                Console.ResetColor();

                Console.WriteLine("1. Покупка квітів");
                Console.WriteLine("2. Додати квіти на склад");
                Console.WriteLine("3. Управління складом");
                Console.WriteLine("4. Аналітика та статистика");
                Console.WriteLine("5. Звіт (чек)");
                Console.WriteLine("6. Журнал дій");
                Console.WriteLine("7. Додаткові операції");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1: PurchaseMenu(); break;
                    case 2: AddFlowersMenu(); break;
                    case 3: InventoryMenu(); break;
                    case 4: StatisticsMenu(); break;
                    case 5: PrintReceipt(); break;
                    case 6: ShowLog(); break;
                    case 7: ExtraMenu(); break;
                    case 0: work = false; break;
                    default: Pause(); break;
                }
            }
        }

        // ПОКУПКА
        static void PurchaseMenu()
        {
            Console.Clear();

            double priceRose = 80;
            double priceTulip = 60;
            double priceLily = 150;
            double priceChamomile = 20;
            double pricePeony = 240;
            double priceChrysanthemum = 85;

            Console.WriteLine("КВІТИ В НАЯВНОСТІ");
            Console.WriteLine($"Троянди – {priceRose}");
            Console.WriteLine($"Тюльпани – {priceTulip}");
            Console.WriteLine($"Лілії – {priceLily}");
            Console.WriteLine($"Ромашки – {priceChamomile}");
            Console.WriteLine($"Півонії – {pricePeony}");
            Console.WriteLine($"Хризантеми – {priceChrysanthemum}");

            Console.WriteLine("\nВведіть кількість:");

            Console.Write("Троянди: "); double r = ReadDouble();
            Console.Write("Тюльпани: "); double t = ReadDouble();
            Console.Write("Лілії: "); double l = ReadDouble();
            Console.Write("Ромашки: "); double c = ReadDouble();
            Console.Write("Півонії: "); double p = ReadDouble();
            Console.Write("Хризантеми: "); double h = ReadDouble();

            double total =
                r * priceRose +
                t * priceTulip +
                l * priceLily +
                c * priceChamomile +
                p * pricePeony +
                h * priceChrysanthemum;

            Random rnd = new Random();
            lastDiscount = rnd.Next(5, 21);
            lastTotalPrice = Math.Round(total, 2);
            lastPurchaseDate = DateTime.Now;

            double finalPrice = lastTotalPrice - lastTotalPrice * lastDiscount / 100;

            purchaseHistory[purchaseIndex++] = finalPrice;

            Console.WriteLine("\n--------------------------------");
            Console.WriteLine($"Сума: {lastTotalPrice} грн");
            Console.WriteLine($"Знижка: {lastDiscount}%");
            Console.WriteLine($"До оплати: {finalPrice:N2} грн");
            Console.WriteLine("--------------------------------");

            systemLog.Add("Покупка на суму " + finalPrice);
            Pause();
        }

    // ДОДАВАННЯ КВІТІВ
    static void AddFlowersMenu()
    {
        Console.Clear();
        Console.Write("Скільки позицій додати: ");
        int count = ReadInt();

        for (int i = 0; i < count; i++)
        {
            Console.Clear();
            Console.WriteLine($"Додавання квітки #{i + 1}");

            Console.Write("Назва: ");
            string name = Console.ReadLine();

            Console.Write("Категорія: ");
            string category = Console.ReadLine();

            Console.Write("Ціна: ");
            double price = ReadDouble();

            Console.Write("Кількість: ");
            int qty = ReadInt();

            int id = FlowerCsv.GetNextId();
            DateTime date = DateTime.Now;

            Flowers flower = new Flowers(id, name, category, price, qty, date);
            FlowerCsv.Add(flower);

            systemLog.Add($"Додано квітку: {name}, ID {id}");
        }

        flowers = FlowerCsv.LoadAll();
        Pause();
    }

    // СКЛАД
    static void InventoryMenu()
    {
        bool back = false;

        while (!back)
        {
            flowers = FlowerCsv.LoadAll();

            Console.Clear();
            Console.WriteLine("=== УПРАВЛІННЯ СКЛАДОМ (CSV) ===");
            Console.WriteLine("1. Перегляд таблиці");
            Console.WriteLine("2. Пошук за назвою");
            Console.WriteLine("3. Видалення за ID");
            Console.WriteLine("4. Сортування за ціною");
            Console.WriteLine("0. Назад");
            Console.Write("Вибір: ");

            int c = ReadInt();

            switch (c)
            {
                case 1: ShowTable(); break;
                case 2: SearchByName(); break;
                case 3: DeleteById(); break;
                case 4: SortByPriceCsv(); break;
                case 0: back = true; break;
            }
        }
    }

    static void ShowTable()
    {
        flowers = FlowerCsv.LoadAll();

        Console.Clear();
        if (flowers.Count == 0)
        {
            Console.WriteLine("Склад порожній");
            Pause();
            return;
        }

        Console.WriteLine("-------------------------------------------------------------------");
        Console.WriteLine("ID  | Назва           | Категорія   | Ціна     | К-сть | Дата");
        Console.WriteLine("-------------------------------------------------------------------");

        foreach (var f in flowers)
        {
            Console.WriteLine(
                "{0,-3} | {1,-15} | {2,-12} | {3,8:N2} | {4,6} | {5,-10}",
                f.Id, f.Name, f.Category, f.Price, f.Quantity, f.DateAdded.ToShortDateString()
            );
        }

        Console.WriteLine("-------------------------------------------------------------------");
        Pause();
    }
    static void DeleteById()
    {
        Console.Write("Введіть ID для видалення: ");
        int id = ReadInt();

        FlowerCsv.DeleteById(id);
        systemLog.Add($"Видалено квітку з ID {id}");

        Pause();
    }

    static void SortByPriceCsv()
    {
        var list = FlowerCsv.LoadAll();
        list.Sort((a, b) => a.Price.CompareTo(b.Price));
        FlowerCsv.Overwrite(list);

        systemLog.Add("Сортування за ціною (CSV)");
        Pause();
    }


    static void SearchByName()
        {
            Console.Write("Введіть назву: ");
            string q = Console.ReadLine().ToLower();
            bool found = false;

            for (int i = 0; i < flowers.Count; i++)
            {
                if (flowers[i].Name.ToLower().Contains(q))
                {
                    flowers[i].PrintRow(i);
                    found = true;
                }
            }

            if (!found) Console.WriteLine("Нічого не знайдено");
            Pause();
        }

    // АНАЛІТИКА
    static void StatisticsMenu()
    {
        var list = FlowerCsv.LoadAll();
        if (list.Count == 0)
        {
            Console.WriteLine("Немає даних");
            Pause();
            return;
        }

        double min = list.Min(f => f.Price);
        double max = list.Max(f => f.Price);
        double sum = list.Sum(f => f.Price * f.Quantity);
        double avg = list.Average(f => f.Price);

        Console.WriteLine($"Кількість: {list.Count}");
        Console.WriteLine($"Мін ціна: {min}");
        Console.WriteLine($"Макс ціна: {max}");
        Console.WriteLine($"Сума складу: {sum}");
        Console.WriteLine($"Середня ціна: {avg}");

        Pause();
    }

    static void Log(string action)
    {
        File.AppendAllText(logFile,
            $"{DateTime.Now},{action}{Environment.NewLine}");
    }

    // ЗВІТ
    static void PrintReceipt()
        {
            Console.Clear();

            if (lastTotalPrice == 0)
            {
                Console.WriteLine("Покупок ще не було");
                Pause();
                return;
            }

            Console.WriteLine("=========== ФОРМАТОВАНИЙ ЧЕК ===========");
            Console.WriteLine($"Дата: {lastPurchaseDate}");
            Console.WriteLine($"Сума: {lastTotalPrice}");
            Console.WriteLine($"Знижка: {lastDiscount}%");
            Console.WriteLine($"До сплати: {lastTotalPrice - lastTotalPrice * lastDiscount / 100:N2}");
            Console.WriteLine("=======================================");
            Pause();
        }

        // ЖУРНАЛ
        static void ShowLog()
        {
            Console.Clear();
            Console.WriteLine("=== ЖУРНАЛ ДІЙ ===");

            foreach (string s in systemLog)
                Console.WriteLine("- " + s);

            Pause();
        }
        static void ExtraMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== ДОДАТКОВІ ОПЕРАЦІЇ ===");
                Console.WriteLine("1. Історія покупок");
                Console.WriteLine("2. ТОП-3 найдорожчих квітів");
                Console.WriteLine("3. Списання зі складу");
                Console.WriteLine("4. Сортування квітів за ціною");
                Console.WriteLine("0. Назад");
                Console.Write("Вибір: ");

                int c = ReadInt();

                switch (c)
                {
                    case 1: ShowPurchaseHistory(); break;
                    case 2: ShowTopFlowers(); break;
                    case 3: WriteOffFlowers(); break;
                    case 4: SortFlowersMenu(); break;
                    case 0: back = true; break;
                }
            }
        }

        // СОРТУВАННЯ КВІТІВ
        static void SortFlowersMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=============== СОРТУВАННЯ КВІТІВ ===============");
            Console.ResetColor();

            if (flowers.Count == 0)
            {
                Console.WriteLine("Список квітів порожній. Нічого сортувати.");
                Pause();
                return;
            }

            bool sorted = false;

            while (!sorted)
            {
                Console.WriteLine("1. За зростанням ціни (від дешевих до дорогих)");
                Console.WriteLine("2. За спаданням ціни (від дорогих до дешевих)");
                Console.WriteLine("0. Назад");
                Console.Write("Введіть номер опції (0-2): ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        flowers.Sort((a, b) => a.Price.CompareTo(b.Price));
                        Console.WriteLine("\nТовари відсортовано за зростанням ціни.");
                        sorted = true;
                        break;
                    case 2:
                        flowers.Sort((a, b) => b.Price.CompareTo(a.Price));
                        Console.WriteLine("\nТовари відсортовано за спаданням ціни.");
                        sorted = true;
                        break;
                    case 0:
                        return; 
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");
                        Console.ResetColor();
                        Pause();
                        break;
                }
            }

            ShowTable(); 
            Pause();
        }


        static void ShowPurchaseHistory()
        {
            Console.Clear();

            if (purchaseIndex == 0)
            {
                Console.WriteLine("Покупок ще не було");
                Pause();
                return;
            }

            double sum = 0;

            for (int i = 0; i < purchaseIndex; i++)
            {
                Console.WriteLine($"Покупка #{i + 1}: {purchaseHistory[i]:N2} грн");
                sum += purchaseHistory[i];
            }

            Console.WriteLine("----------------------------");
            Console.WriteLine($"Загальна сума: {sum:N2} грн");
            Pause();
        }

        static void ShowTopFlowers()
        {
            Console.Clear();

            if (flowers.Count == 0)
            {
                Console.WriteLine("Склад порожній");
                Pause();
                return;
            }

            List<Flowers> temp = new List<Flowers>(flowers);

            temp.Sort((a, b) => b.Price.CompareTo(a.Price));

            int limit = temp.Count < 3 ? temp.Count : 3;

            Console.WriteLine("ТОП НАЙДОРОЖЧИХ КВІТІВ");

            for (int i = 0; i < limit; i++)
            {
                Console.WriteLine($"{i + 1}. {temp[i].Name} – {temp[i].Price} грн");
            }

            Pause();
        }

        static void WriteOffFlowers()
        {
            Console.Clear();
            ShowTableShort();

            Console.Write("Індекс квітки: ");
            int idx = ReadInt();

            if (idx < 0 || idx >= flowers.Count)
            {
                Console.WriteLine("Невірний індекс");
                Pause();
                return;
            }

            Console.Write("Кількість для списання: ");
            int qty = ReadInt();

            if (qty <= 0 || qty > flowers[idx].Quantity)
            {
                Console.WriteLine("Невірна кількість");
                Pause();
                return;
            }

            flowers[idx].Quantity -= qty;
            systemLog.Add("Списано " + qty + " з " + flowers[idx].Name);

            if (flowers[idx].Quantity == 0)
                flowers.RemoveAt(idx);

            Pause();
        }

        static void ShowTableShort()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Інд | Назва           | К-сть");
            Console.WriteLine("----------------------------------");

            for (int i = 0; i < flowers.Count; i++)
                Console.WriteLine($"{i,-3} | {flowers[i].Name,-15} | {flowers[i].Quantity}");

            Console.WriteLine("----------------------------------");
        }
        
        static void SeedTestData()
        {
        flowers.Add(new Flowers(++flowerIdCounter, "Троянда", "Весільні", 80, 50, DateTime.Now));
        flowers.Add(new Flowers(++flowerIdCounter, "Лілія", "Святкові", 150, 30, DateTime.Now));
        flowers.Add(new Flowers(++flowerIdCounter, "Тюльпан", "Весняні", 60, 100, DateTime.Now));
        flowers.Add(new Flowers(++flowerIdCounter, "Півонія", "Преміум", 240, 20, DateTime.Now));
        flowers.Add(new Flowers(++flowerIdCounter, "Ромашка", "Польові", 20, 200, DateTime.Now));

    }

    // ДОПОМІЖНІ МЕТОДИ
    static int ReadInt()
        {
            int v;
            while (!int.TryParse(Console.ReadLine(), out v))
                Console.Write("Помилка. Введіть ціле число: ");
            return v;
        }

        static double ReadDouble()
        {
            double v;
            while (!double.TryParse(Console.ReadLine(), out v))
                Console.Write("Помилка. Введіть число: ");
            return v;
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть Enter...");
            Console.ReadLine();
        }
    }

