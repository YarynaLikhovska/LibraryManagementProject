using System;
using System.Collections.Generic;

namespace LibraryManagementProject
{
    // Interface for objects that can be borrowed and returned
    public interface IBorrowable
    {
        bool Borrow();
        bool Return();
    }

    // Base class
    public class LibraryItem
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }

        public LibraryItem(string title, int year)
        {
            Title = title;
            Year = year;
            IsAvailable = true;
        }

        public virtual string GetInfo()
        {
            return $"Title: {Title}, Year: {Year}, Available: {IsAvailable}";
        }
    }

    // Book class inherits from LibraryItem and implements IBorrowable
    public class Book : LibraryItem, IBorrowable
    {
        public string Author { get; set; }

        public Book(string title, string author, int year)
            : base(title, year)
        {
            Author = author;
        }

        public bool Borrow()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                return true;
            }

            return false;
        }

        public bool Return()
        {
            if (!IsAvailable)
            {
                IsAvailable = true;
                return true;
            }

            return false;
        }

        public override string GetInfo()
        {
            return $"Book: {Title}, Author: {Author}, Year: {Year}, Available: {IsAvailable}";
        }
    }

    // User class
    public class User
    {
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; }

        public User(string name)
        {
            Name = name;
            BorrowedBooks = new List<Book>();
        }

        public void BorrowBook(Book book)
        {
            if (book.Borrow())
            {
                BorrowedBooks.Add(book);
                Console.WriteLine($"{Name} borrowed the book: {book.Title}");
            }
            else
            {
                Console.WriteLine($"The book \"{book.Title}\" is not available.");
            }
        }

        public void ReturnBook(Book book)
        {
            if (BorrowedBooks.Contains(book))
            {
                if (book.Return())
                {
                    BorrowedBooks.Remove(book);
                    Console.WriteLine($"{Name} returned the book: {book.Title}");
                }
            }
            else
            {
                Console.WriteLine($"{Name} does not have this book.");
            }
        }

        public void ShowBorrowedBooks()
        {
            Console.WriteLine($"\nBooks borrowed by {Name}:");

            if (BorrowedBooks.Count == 0)
            {
                Console.WriteLine("No borrowed books.");
                return;
            }

            foreach (Book book in BorrowedBooks)
            {
                Console.WriteLine(book.GetInfo());
            }
        }
    }

    // Library class
    public class Library
    {
        public List<Book> Books { get; set; }
        public List<User> Users { get; set; }

        public Library()
        {
            Books = new List<Book>();
            Users = new List<User>();
        }

        public void AddBook(Book book)
        {
            Books.Add(book);
            Console.WriteLine($"Book added: {book.Title}");
        }

        public void AddUser(User user)
        {
            Users.Add(user);
            Console.WriteLine($"User added: {user.Name}");
        }

        public Book FindBookByTitle(string title)
        {
            foreach (Book book in Books)
            {
                if (book.Title.ToLower() == title.ToLower())
                {
                    return book;
                }
            }

            return null;
        }

        public User FindUserByName(string name)
        {
            foreach (User user in Users)
            {
                if (user.Name.ToLower() == name.ToLower())
                {
                    return user;
                }
            }

            return null;
        }

        public void BorrowBook(string userName, string bookTitle)
        {
            User user = FindUserByName(userName);
            Book book = FindBookByTitle(bookTitle);

            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            user.BorrowBook(book);
        }

        public void ReturnBook(string userName, string bookTitle)
        {
            User user = FindUserByName(userName);
            Book book = FindBookByTitle(bookTitle);

            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            user.ReturnBook(book);
        }

        public void ShowAllBooks()
        {
            Console.WriteLine("\nAll books in the library:");

            foreach (Book book in Books)
            {
                Console.WriteLine(book.GetInfo());
            }
        }

        public void ShowAllUsers()
        {
            Console.WriteLine("\nAll users:");

            foreach (User user in Users)
            {
                Console.WriteLine($"User: {user.Name}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            library.AddBook(new Book("The Hobbit", "J. R. R. Tolkien", 1937));
            library.AddBook(new Book("Harry Potter", "J. K. Rowling", 1997));
            library.AddBook(new Book("1984", "George Orwell", 1949));

            library.AddUser(new User("Anna"));
            library.AddUser(new User("Ivan"));

            while (true)
            {
                Console.WriteLine("\n===== Library Management System =====");
                Console.WriteLine("1 - Show all books");
                Console.WriteLine("2 - Show all users");
                Console.WriteLine("3 - Borrow book");
                Console.WriteLine("4 - Return book");
                Console.WriteLine("5 - Show user borrowed books");
                Console.WriteLine("0 - Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                if (choice == "0")
                {
                    break;
                }

                switch (choice)
                {
                    case "1":
                        library.ShowAllBooks();
                        break;

                    case "2":
                        library.ShowAllUsers();
                        break;

                    case "3":
                        Console.Write("Enter user name: ");
                        string borrowUserName = Console.ReadLine();

                        Console.Write("Enter book title: ");
                        string borrowBookTitle = Console.ReadLine();

                        library.BorrowBook(borrowUserName, borrowBookTitle);
                        break;

                    case "4":
                        Console.Write("Enter user name: ");
                        string returnUserName = Console.ReadLine();

                        Console.Write("Enter book title: ");
                        string returnBookTitle = Console.ReadLine();

                        library.ReturnBook(returnUserName, returnBookTitle);
                        break;

                    case "5":
                        Console.Write("Enter user name: ");
                        string userName = Console.ReadLine();

                        User user = library.FindUserByName(userName);

                        if (user != null)
                        {
                            user.ShowBorrowedBooks();
                        }
                        else
                        {
                            Console.WriteLine("User not found.");
                        }

                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }

            Console.WriteLine("Program finished.");
        }
    }
}
