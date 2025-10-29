using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CableNetworkApp
{
    class Subscriber
    {
        private int contractNumber;
        private string lastName;
        private string firstName;
        private string address;
        private string phone;

        public int ContractNumber
        {
            get => contractNumber;
            set
            {
                if (value <= 0)
                    throw new Exception("Номер договору має бути додатним числом!");
                contractNumber = value;
            }
        }

        public string LastName
        {
            get => lastName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Прізвище не може бути порожнім!");
                lastName = value;
            }
        }

        public string FirstName
        {
            get => firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Ім’я не може бути порожнім!");
                firstName = value;
            }
        }

        public string Address
        {
            get => address;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Адреса не може бути порожньою!");
                address = value;
            }
        }

        public string Phone
        {
            get => phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Телефон не може бути порожнім!");
                phone = value;
            }
        }

        public Subscriber() { }

        public Subscriber(int contractNumber, string lastName, string firstName, string address, string phone)
        {
            ContractNumber = contractNumber;
            LastName = lastName;
            FirstName = firstName;
            Address = address;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"{ContractNumber,-10} | {LastName,-12} | {FirstName,-12} | {Address,-20} | {Phone,-12}";
        }

        public string ToFileString()
        {
            return $"{ContractNumber};{LastName};{FirstName};{Address};{Phone}";
        }

        public static Subscriber FromFileString(string line)
        {
            var parts = line.Split(';');
            return new Subscriber(
                int.Parse(parts[0]),
                parts[1],
                parts[2],
                parts[3],
                parts[4]
            );
        }
    }

    class Program
    {
        static string filePath = "abonents.txt";
        static List<Subscriber> subscribers = new List<Subscriber>();

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            LoadFromFile();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ КАБЕЛЬНОЇ МЕРЕЖІ ===");
                Console.WriteLine("A - Додати абонента");
                Console.WriteLine("E - Редагувати абонента");
                Console.WriteLine("D - Видалити абонента");
                Console.WriteLine("S - Показати всіх абонентів");
                Console.WriteLine("F - Пошук за прізвищем");
                Console.WriteLine("T - Сортувати за номером договору");
                Console.WriteLine("R - Видалити текстовий файл");
                Console.WriteLine("Enter - Вихід");
                Console.Write("\nВаш вибір: ");

                ConsoleKey key = Console.ReadKey().Key;
                Console.Clear();

                switch (key)
                {
                    case ConsoleKey.A: AddSubscriber(); break;
                    case ConsoleKey.E: EditSubscriber(); break;
                    case ConsoleKey.D: DeleteSubscriber(); break;
                    case ConsoleKey.S: ShowSubscribers(); break;
                    case ConsoleKey.F: SearchByLastName(); break;
                    case ConsoleKey.T: SortByContract(); break;
                    case ConsoleKey.R: DeleteFile(); break;
                    case ConsoleKey.Enter:
                        SaveToFile();
                        Console.WriteLine("Дані збережено. Вихід із програми.");
                        return;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
                Console.ReadKey();
            }
        }

        static void LoadFromFile()
        {
            if (!File.Exists(filePath))
            {
                // створюємо початкові 10 записів
                subscribers = new List<Subscriber>
                {
                    new Subscriber(1,"Іваненко","Іван","Київ, вул. Лесі Українки, 5","0501234567"),
                    new Subscriber(2,"Петренко","Олег","Львів, вул. Грушевського, 10","0672345678"),
                    new Subscriber(3,"Сидоренко","Марія","Одеса, вул. Дерибасівська, 7","0939876543"),
                    new Subscriber(4,"Коваленко","Ірина","Харків, вул. Сумська, 22","0637771122"),
                    new Subscriber(5,"Шевченко","Петро","Дніпро, вул. Поля, 33","0954442233"),
                    new Subscriber(6,"Гончар","Оксана","Полтава, вул. Київська, 15","0971115566"),
                    new Subscriber(7,"Мельник","Андрій","Житомир, вул. Вокзальна, 3","0689998877"),
                    new Subscriber(8,"Кравчук","Наталія","Тернопіль, вул. Замкова, 9","0736667788"),
                    new Subscriber(9,"Бондар","Віктор","Вінниця, вул. Соборна, 40","0663332211"),
                    new Subscriber(10,"Романюк","Анна","Чернівці, вул. Головна, 1","0934445566")
                };
                SaveToFile();
            }
            else
            {
                subscribers = File.ReadAllLines(filePath)
                                  .Where(line => !string.IsNullOrWhiteSpace(line))
                                  .Select(Subscriber.FromFileString)
                                  .ToList();
            }
        }

        static void SaveToFile()
        {
            File.WriteAllLines(filePath, subscribers.Select(s => s.ToFileString()));
        }

        static void AddSubscriber()
        {
            try
            {
                Console.Write("Номер договору: ");
                int num = int.Parse(Console.ReadLine());

                Console.Write("Прізвище: ");
                string last = Console.ReadLine();

                Console.Write("Ім’я: ");
                string first = Console.ReadLine();

                Console.Write("Адреса: ");
                string addr = Console.ReadLine();

                Console.Write("Телефон: ");
                string phone = Console.ReadLine();

                subscribers.Add(new Subscriber(num, last, first, addr, phone));
                SaveToFile();
                Console.WriteLine("✅ Абонента додано!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Помилка: {ex.Message}");
            }
        }

        static void EditSubscriber()
        {
            Console.Write("Введіть номер договору для редагування: ");
            if (int.TryParse(Console.ReadLine(), out int num))
            {
                var sub = subscribers.FirstOrDefault(s => s.ContractNumber == num);
                if (sub != null)
                {
                    Console.WriteLine("Залиште поле порожнім, якщо не хочете змінювати:");
                    Console.Write($"Прізвище ({sub.LastName}): ");
                    string last = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(last)) sub.LastName = last;

                    Console.Write($"Ім’я ({sub.FirstName}): ");
                    string first = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(first)) sub.FirstName = first;

                    Console.Write($"Адреса ({sub.Address}): ");
                    string addr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(addr)) sub.Address = addr;

                    Console.Write($"Телефон ({sub.Phone}): ");
                    string phone = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(phone)) sub.Phone = phone;

                    SaveToFile();
                    Console.WriteLine("✅ Дані оновлено!");
                }
                else Console.WriteLine("Абонента не знайдено!");
            }
            else Console.WriteLine("Некоректне число!");
        }

        static void DeleteSubscriber()
        {
            Console.Write("Введіть номер договору для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int num))
            {
                var sub = subscribers.FirstOrDefault(s => s.ContractNumber == num);
                if (sub != null)
                {
                    subscribers.Remove(sub);
                    SaveToFile();
                    Console.WriteLine("✅ Абонента видалено!");
                }
                else Console.WriteLine("Абонента не знайдено!");
            }
            else Console.WriteLine("Некоректне число!");
        }

        static void ShowSubscribers()
        {
            Console.WriteLine("{0,-10} | {1,-12} | {2,-12} | {3,-20} | {4,-12}",
                "Договір", "Прізвище", "Ім’я", "Адреса", "Телефон");
            Console.WriteLine(new string('-', 80));
            foreach (var s in subscribers)
                Console.WriteLine(s);
        }

        static void SearchByLastName()
        {
            Console.Write("Введіть прізвище для пошуку: ");
            string last = Console.ReadLine();
            var found = subscribers.Where(s => s.LastName.Equals(last, StringComparison.OrdinalIgnoreCase)).ToList();

            if (found.Count > 0)
            {
                Console.WriteLine("Знайдені абоненти:");
                foreach (var s in found)
                    Console.WriteLine(s);
            }
            else Console.WriteLine("Абонента не знайдено!");
        }

        static void SortByContract()
        {
            subscribers = subscribers.OrderBy(s => s.ContractNumber).ToList();
            SaveToFile();
            Console.WriteLine("✅ Відсортовано за номером договору!");
        }

        static void DeleteFile()
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                subscribers.Clear();
                Console.WriteLine("✅ Файл бази даних видалено!");
            }
            else
            {
                Console.WriteLine("❌ Файл не знайдено!");
            }
        }
    }
}
