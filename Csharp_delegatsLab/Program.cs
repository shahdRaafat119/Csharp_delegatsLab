using System;
using System.Collections.Generic;

namespace Csharp_delegatslab
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string isbnValue, string titleValue, string[] authorsList, DateTime pubDate, decimal priceValue)
        {
            ISBN = isbnValue;
            Title = titleValue;
            Authors = authorsList;
            PublicationDate = pubDate;
            Price = priceValue;
        }

        public override string ToString()
        {
            return $"ISBN: {ISBN}, Title: {Title}, Price: {Price:C}";
        }
    }

    public class BookFunctions
    {
        public static string GetTitle(Book targetBook) => targetBook?.Title ?? "No Title";
        public static string GetAuthors(Book targetBook) => string.Join(", ", targetBook.Authors);
        public static string GetPrice(Book targetBook) => targetBook.Price.ToString("C");
    }

    public delegate string BookDetailsHandler(Book targetBook);

    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> libraryBooks, Func<Book, string> processingFunction)
        {
            foreach (Book currentBook in libraryBooks)
            {
                Console.WriteLine(processingFunction(currentBook));
            }
        }

        public static void ProcessBooks(List<Book> libraryBooks, BookDetailsHandler customFunction)
        {
            foreach (Book currentBook in libraryBooks)
            {
                Console.WriteLine(customFunction(currentBook));
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> collection = new List<Book>
            {
                new Book("111-222", "Advanced C#", new string[] { "Omar", "Tarek" }, new DateTime(2022, 8, 10), 200.00m),
                new Book("333-444", "Design Patterns", new string[] { "Nour" }, new DateTime(2019, 3, 22), 180.50m)
            };

            BookDetailsHandler titleExtractor = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks(collection, titleExtractor);

            Func<Book, string> priceExtractor = BookFunctions.GetPrice;
            LibraryEngine.ProcessBooks(collection, priceExtractor);

            LibraryEngine.ProcessBooks(collection, (BookDetailsHandler)delegate (Book currentBook)
            {
                return currentBook.ISBN;
            });

            LibraryEngine.ProcessBooks(collection, (Func<Book, string>)(currentBook => currentBook.PublicationDate.ToShortDateString()));
        }
    }
}