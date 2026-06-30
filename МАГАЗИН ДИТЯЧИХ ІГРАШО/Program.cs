using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ToyStoreApp
{
    class Toy
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string AgeGroup { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Manufacturer { get; set; }

        public string ToFileRow()
        {
            return $"{Id};{Name};{Category};{AgeGroup};{Price};{Quantity};{Manufacturer}";
        }

        public static Toy FromFileRow(string row)
        {
            var parts = row.Split(';');
            if (parts.Length < 7) return null;

            return new Toy
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Category = parts[2],
                AgeGroup = parts[3],
                Price = decimal.Parse(parts[4]),
                Quantity = int.Parse(parts[5]),
                Manufacturer = parts[6]
            };
        }
    }

    class Program
    {
        private static readonly string FilePath = "toys.txt";
        private static List<Toy> _toys = new List<Toy>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            LoadDataFromFile();

            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("   АВТОМАТИЗОВАНА СИСТЕМА ОБЛІКУ «МАГАЗИН ІГРАШОК»");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Показати весь асортимент (Read)");
                Console.WriteLine("2. Додати нову іграшку (Create)");
                Console.WriteLine("3. Редагувати дані іграшки (Update)");
                Console.WriteLine("4. Видалити іграшку з бази (Delete)");
                Console.WriteLine("5. Пошук та фільтрація товарів");
                Console.WriteLine("6. Сортування асортименту");
                Console.WriteLine("0. Зберегти зміни та вийти з програми");
                Console.WriteLine("==================================================");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": DisplayToys(_toys); break;
                    case "2": CreateToy(); break;
                    case "3": UpdateToy(); break;
                    case "4": DeleteToy(); break;
                    case "5": SearchAndFilterMenu(); break;
                    case "6": SortMenu(); break;
                    case "0":
                        SaveDataToFile();
                        isRunning = false;
                        Console.WriteLine("\nДані успішно збережено. До побачення!");
                        break;
                    default:
                        Console.WriteLine("\nНекоректний вибір! Натисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void DisplayToys(List<Toy> toyList)
        {
            Console.Clear();
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------");
            Console.WriteLine($"| {"ID",-4} | {"Назва",-20} | {"Категорія",-15} | {"Вік",-6} | {"Ціна (грн)",-11} | {"Кількість",-9} | {"Виробник",-15} |");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------");

            if (toyList.Count == 0)
            {
                Console.WriteLine($"| {"База даних порожня або немає збігів за фільтрами.",-105} |");
            }
            else
            {
                foreach (var toy in toyList)
                {
                    Console.WriteLine($"| {toy.Id,-4} | {Truncate(toy.Name, 20),-20} | {Truncate(toy.Category, 15),-15} | {toy.AgeGroup,-6} | {toy.Price,-11:F2} | {toy.Quantity,-9} | {Truncate(toy.Manufacturer, 15),-15} |");
                }
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey();
        }

        private static void CreateToy()
        {
            Console.Clear();
            Console.WriteLine("=== ДОДАННЯ НОВОГО ТОВАРУ ===");

            int id = _toys.Count > 0 ? _toys.Max(t => t.Id) + 1 : 1;
            Console.WriteLine($"Артикул (ID) товару: {id}");

            Console.Write("Введіть назву іграшки: ");
            string name = ReadNonEmptyString();

            Console.Write("Введіть категорію: ");
            string category = ReadNonEmptyString();

            Console.Write("Введіть вікову групу: ");
            string ageGroup = ReadNonEmptyString();

            Console.Write("Введіть ціну (грн): ");
            decimal price = ReadPositiveDecimal();

            Console.Write("Введіть кількість на складі: ");
            int quantity = ReadPositiveInt();

            Console.Write("Введіть виробника: ");
            string manufacturer = ReadNonEmptyString();

            _toys.Add(new Toy
            {
                Id = id,
                Name = name,
                Category = category,
                AgeGroup = ageGroup,
                Price = price,
                Quantity = quantity,
                Manufacturer = manufacturer
            });

            Console.WriteLine("\nТовар успішно додано! Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        private static void UpdateToy()
        {
            Console.Clear();
            Console.WriteLine("=== РЕДАГУВАННЯ ДАНИХ ТОВАРУ ===");
            Console.Write("Введіть ID іграшки для редагування: ");
            int id = ReadPositiveInt();

            Toy toy = _toys.FirstOrDefault(t => t.Id == id);
            if (toy == null)
            {
                Console.WriteLine("\nТовар з таким ID не знайдено! Натисніть клавішу...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nРедагуємо товар: {toy.Name} (Поточна ціна: {toy.Price} грн, Кількість: {toy.Quantity} шт)");
            Console.WriteLine("Залиште поле порожнім, якщо не хочете його змінювати.\n");

            Console.Write($"Нова назва [{toy.Name}]: ");
            string name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) toy.Name = name;

            Console.Write($"Нова категорія [{toy.Category}]: ");
            string category = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(category)) toy.Category = category;

            Console.Write($"Нова вікова група [{toy.AgeGroup}]: ");
            string ageGroup = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(ageGroup)) toy.AgeGroup = ageGroup;

            Console.Write($"Нова ціна [{toy.Price}]: ");
            string priceInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(priceInput) && decimal.TryParse(priceInput, out decimal price) && price >= 0) toy.Price = price;

            Console.Write($"Нова кількість [{toy.Quantity}]: ");
            string qtyInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(qtyInput) && int.TryParse(qtyInput, out int qty) && qty >= 0) toy.Quantity = qty;

            Console.Write($"Новий виробник [{toy.Manufacturer}]: ");
            string manufacturer = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(manufacturer)) toy.Manufacturer = manufacturer;

            Console.WriteLine("\nДані товару успішно оновлено! Натисніть клавішу...");
            Console.ReadKey();
        }

        private static void DeleteToy()
        {
            Console.Clear();
            Console.WriteLine("=== ВИДАЛЕННЯ ТОВАРУ ===");
            Console.Write("Введіть ID іграшки для видалення: ");
            int id = ReadPositiveInt();

            Toy toy = _toys.FirstOrDefault(t => t.Id == id);
            if (toy == null)
            {
                Console.WriteLine("\nТовар з таким ID не знайдено! Натисніть клавішу...");
                Console.ReadKey();
                return;
            }

            Console.Write($"Ви дійсно хочете видалити '{toy.Name}'? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                _toys.Remove(toy);
                Console.WriteLine("\nТовар успішно видалено!");
            }
            else
            {
                Console.WriteLine("\nВидалення скасовано.");
            }
            Console.ReadKey();
        }

        private static void SearchAndFilterMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ПОШУК ТА ФІЛЬТРАЦІЯ ===");
            Console.WriteLine("1. Пошук за назвою");
            Console.WriteLine("2. Фільтрація за категорією");
            Console.WriteLine("3. Фільтрація за віковою групою");
            Console.Write("Оберіть варіант: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Введіть текст для пошуку в назві: ");
                    string query = Console.ReadLine().ToLower();
                    var searchResult = _toys.Where(t => t.Name.ToLower().Contains(query)).ToList();
                    DisplayToys(searchResult);
                    break;
                case "2":
                    Console.Write("Введіть категорію для фільтрації: ");
                    string cat = Console.ReadLine().ToLower();
                    var catResult = _toys.Where(t => t.Category.ToLower() == cat).ToList();
                    DisplayToys(catResult);
                    break;
                case "3":
                    Console.Write("Введіть вікову групу: ");
                    string age = Console.ReadLine().ToLower();
                    var ageResult = _toys.Where(t => t.AgeGroup.ToLower() == age).ToList();
                    DisplayToys(ageResult);
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Натисніть клавішу...");
                    Console.ReadKey();
                    break;
            }
        }

        private static void SortMenu()
        {
            Console.Clear();
            Console.WriteLine("=== СОРТУВАННЯ АСОРТИМЕНТУ ===");
            Console.WriteLine("1. За ціною (від дешевих до дорогих)");
            Console.WriteLine("2. За ціною (від дорогих до дешевих)");
            Console.WriteLine("3. За назвою (А-Я)");
            Console.Write("Оберіть варіант: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    DisplayToys(_toys.OrderBy(t => t.Price).ToList());
                    break;
                case "2":
                    DisplayToys(_toys.OrderByDescending(t => t.Price).ToList());
                    break;
                case "3":
                    DisplayToys(_toys.OrderBy(t => t.Name).ToList());
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Натисніть клавішу...");
                    Console.ReadKey();
                    break;
            }
        }

        private static void LoadDataFromFile()
        {
            if (!File.Exists(FilePath)) return;

            try
            {
                var rows = File.ReadAllLines(FilePath);
                foreach (var row in rows)
                {
                    if (string.IsNullOrWhiteSpace(row)) continue;
                    Toy toy = Toy.FromFileRow(row);
                    if (toy != null) _toys.Add(toy);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при завантаженні даних: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void SaveDataToFile()
        {
            try
            {
                var rows = _toys.Select(t => t.ToFileRow()).ToArray();
                File.WriteAllLines(FilePath, rows);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при збереженні даних: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static string ReadNonEmptyString()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                Console.Write("Поле не може бути порожнім! Спробуйте ще раз: ");
            }
        }   

        private static decimal ReadPositiveDecimal()
        {
            while (true)
            {
                if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= 0)
                    return result;
                Console.Write("Некоректне значення! Введіть додатне число: ");
            }
        }

        private static int ReadPositiveInt()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int result) && result >= 0)
                    return result;
                Console.Write("Некоректне значення! Введіть ціле додатне число: ");
            }
        }

        private static string Truncate(string value, int maxChars)
        {
            return value.Length <= maxChars ? value : value.Substring(0, maxChars - 3) + "...";
        }
    }
}