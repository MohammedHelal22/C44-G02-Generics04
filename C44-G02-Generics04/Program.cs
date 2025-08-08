using System;
using System.Collections.Generic;

namespace Assignment03
{
    #region Book Class
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        public override string ToString()
        {
            // A simple way to represent the book object as a string
            return $"ISBN: {ISBN}, Title: {Title}, Price: {Price:C}";
        }
    }
    #endregion

    #region BookFunctions Class
    public class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
            // a bit of formatting for the authors
            return string.Join(", ", B.Authors);
        }

        public static string GetPrice(Book B)
        {
            return B.Price.ToString("C"); // C for currency format
        }
    }
    #endregion

    #region LibraryEngine Class
    // First, we define the user-defined delegate as requested
    public delegate string BookFuncDelegate(Book b);

    public class LibraryEngine
    {
        // a. Using a User Defined Delegate Datatype
        public static void ProcessBooksUserDefined(List<Book> bList, BookFuncDelegate fPtr)
        {
            Console.WriteLine("\n--- Processing with User-Defined Delegate ---");
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }

        // b. Using BCL Delegates (Func<T, TResult>)
        public static void ProcessBooksBCL(List<Book> bList, Func<Book, string> fPtr)
        {
            Console.WriteLine("\n--- Processing with BCL Delegate (Func) ---");
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }

        // c. and d. are implemented directly in the Main method below
    }
    #endregion

    class Program
    {
        static void Main(string[] args)
        {
            // Let's create a list of books to work with
            List<Book> booklist = new List<Book>
            {
                new Book("123-456-789", "Advanced C#", new string[] { "John Doe" }, new DateTime(2023, 5, 10), 49.99m),
                new Book("987-654-321", "ASP.NET Core Basics", new string[] { "Jane Smith", "Peter Jones" }, new DateTime(2022, 11, 20), 35.50m)
            };

            // a. User Defined Delegate
            // We create an instance of our delegate and point it to the GetTitle function
            BookFuncDelegate titleDelegate = new BookFuncDelegate(BookFunctions.GetTitle);
            LibraryEngine.ProcessBooksUserDefined(booklist, titleDelegate);

            // b. BCL Delegate
            // We use the built-in Func delegate to point to the GetAuthors function
            Func<Book, string> authorsDelegate = BookFunctions.GetAuthors;
            LibraryEngine.ProcessBooksBCL(booklist, authorsDelegate);

            // c. Anonymous Method (for GetISBN)
            Console.WriteLine("\n--- Processing with Anonymous Method (GetISBN) ---");
            // Here we use an anonymous method directly without defining it in BookFunctions
            LibraryEngine.ProcessBooksBCL(booklist, delegate (Book b)
            {
                return $"ISBN is: {b.ISBN}";
            });

            // d. Lambda Expression (for GetPublicationDate)
            Console.WriteLine("\n--- Processing with Lambda Expression (GetPublicationDate) ---");
            // This is the modern, shorter way to do the same thing using a lambda expression
            LibraryEngine.ProcessBooksBCL(booklist, b => $"Published on: {b.PublicationDate.ToShortDateString()}");

            Console.ReadKey();
        }
    }
}

