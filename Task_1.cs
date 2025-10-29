using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp
{
    class Book
    {
        public string Author { get; set; }
        public string Title { get; set; }
        public string Publisher { get; set; }
        public int Year { get; set; }
        public int Quantity { get; set; }

        public Book(string author, string title, string publisher, int year, int quantity)
        {
            Author = author;
            Title = title;
            Publisher = publisher;
            Year = year;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"{Author,-20} | {Title,-25} | {Publisher,-15} | {Year,5} | {Quantity,5}";
        }
    }

    class Program
    {
        static List<Book> books = new List<Book>();

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // Створимо 10 записів
            books.AddRange(new[]
            {
                new Book("Стівен Кінг", "11/22/63", "А-ба-ба-га-ла-ма-га", 2013, 5),
                new Book("Дж. К. Ролінґ", "Гаррі Поттер", "Bloomsbury", 2003, 12),
                new Book("Федір Достоєвський", "Злочин і кара", "Ранок", 1999, 7),
                new Book("Тарас Шевченко", "Кобзар", "Освіта", 2010, 10),
                new Book("Джордж Орвелл", "1984", "Penguin", 2005, 8),
                new Book("Рей Бредбері", "451° за Фаренгейтом", "Folio", 2001, 6),
                new Book("Марк Твен", "Том Сойєр", "Освіта", 1998, 4),
                new Book("Іван Франко", "Захар Беркут", "Літопис", 2008, 3),
                new Book("Ден Браун", "Код да Вінчі", "Doubleday", 2004, 9),
                new Book("Антуан де Сент-Екзюпері", "Маленький принц", "Ранок", 2015, 11)
            });

            while (true)
            {
                Console.Clear(); // Очищуємо консоль перед показом меню

                Console.WriteLine("\n========== МЕНЮ ==========");
                Console.WriteLine("1. Вивести всі книги");
                Console.WriteLine("2. Додати книгу");
                Console.WriteLine("3. Вивести книги після 2000 року");
                Console.WriteLine("4. Порахувати кількість таких книг");
                Console.WriteLine("5. Видалити книгу");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть пункт меню: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllBooks();
                        break;
                    case "2":
                        AddBook();
                        break;
                    case "3":
                        ShowBooksAfter2000();
                        break;
                    case "4":
                        CountBooksAfter2000();
                        break;
                    case "5":
                        DeleteBook();
                        break;
                    case "0":
                        Console.WriteLine("Програму завершено.");
                        return;
                    default:
                        Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                        break;
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися до меню...");
                Console.ReadKey(); // Чекаємо натискання клавіші перед повторним показом меню
            }
        }

        static void ShowAllBooks()
        {
            Console.WriteLine("\n{0,-20} | {1,-25} | {2,-15} | {3,5} | {4,5}",
                              "Автор", "Назва", "Видавництво", "Рік", "К-сть");
            Console.WriteLine(new string('-', 80));
            foreach (var book in books)
                Console.WriteLine(book);
        }

        static void AddBook()
        {
            try
            {
                Console.Write("Автор: ");
                string author = Console.ReadLine();

                Console.Write("Назва: ");
                string title = Console.ReadLine();

                Console.Write("Видавництво: ");
                string publisher = Console.ReadLine();

                Console.Write("Рік видання: ");
                if (!int.TryParse(Console.ReadLine(), out int year) || year < 0 || year > DateTime.Now.Year)
                    throw new Exception("Некоректний рік!");

                Console.Write("Кількість штук: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
                    throw new Exception("Кількість має бути додатним числом!");

                books.Add(new Book(author, title, publisher, year, quantity));
                Console.WriteLine("✅ Книгу успішно додано!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Помилка: {ex.Message}");
            }
        }

        static void DeleteBook()
        {
            Console.Write("Введіть назву книги, яку хочете видалити: ");
            string title = Console.ReadLine();

            var bookToRemove = books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (bookToRemove != null)
            {
                books.Remove(bookToRemove);
                Console.WriteLine($"✅ Книга '{title}' успішно видалена!");
            }
            else
            {
                Console.WriteLine($"❌ Книгу '{title}' не знайдено!");
            }
        }

        static void ShowBooksAfter2000()
        {
            var filtered = books.Where(b => b.Year > 2000).ToList();

            if (filtered.Count == 0)
            {
                Console.WriteLine("Немає книг, виданих після 2000 року.");
                return;
            }

            Console.WriteLine("\n{0,-20} | {1,-25} | {2,-15} | {3,5} | {4,5}",
                              "Автор", "Назва", "Видавництво", "Рік", "К-сть");
            Console.WriteLine(new string('-', 80));
            foreach (var book in filtered)
                Console.WriteLine(book);
        }

        static void CountBooksAfter2000()
        {
            int total = books.Where(b => b.Year > 2000).Sum(b => b.Quantity);
            Console.WriteLine($"\nЗагальна кількість книг, виданих після 2000 року: {total}");
        }
    }
}
