using System;

class Program
{
    static void Main()
    {
        ILibraryService library = new LibraryService();

        library.LoadFromFile();

        while (true)
        {
            try{
            Console.WriteLine("\n===== Library Management System =====");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Update Book");
            Console.WriteLine("3. Delete Book");
            Console.WriteLine("4. Search Book");
            Console.WriteLine("5. Borrow Book");
            Console.WriteLine("6. Return Book");
            Console.WriteLine("7. View All Books");
            Console.WriteLine("8. Save Data");
            Console.WriteLine("9. Exit");

            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddBook(library);
                    break;

                case "2":
                    Console.Write("Enter Book ID: ");
                    int updateId = int.Parse(Console.ReadLine()!);
                    library.UpdateBook(updateId);
                    break;

                case "3":
                    Console.Write("Enter Book ID: ");
                    int deleteId = int.Parse(Console.ReadLine()!);
                    library.DeleteBook(deleteId);
                    break;

                case "4":
                    Console.Write("Enter book title to search: ");
                    string title = Console.ReadLine() ?? "";
                    library.SearchBook(title);
                    break;

                case "5":
                    Console.Write("Enter Book ID: ");
                    int borrowId = int.Parse(Console.ReadLine()!);
                    library.BorrowBook(borrowId);
                    break;

                case "6":
                    Console.Write("Enter Book ID: ");
                    int returnId = int.Parse(Console.ReadLine()!);
                    library.ReturnBook(returnId);
                    break;

                case "7":
                    library.ViewAllBooks();
                    break;

                case "8":
                    library.SaveToFile();
                    break;

                case "9":
                    library.SaveToFile();
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Something went wrong: " + ex.Message);
            }
        }
    }

    static void AddBook(ILibraryService library)
    {
        Console.Write("Enter Book ID: ");
        int id = int.Parse(Console.ReadLine()!);

        Console.Write("Enter Book Title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("Enter Author: ");
        string author = Console.ReadLine() ?? "";

        Book book = new Book
        {
            Id = id,
            Title = title,
            Author = author,
            IsBorrowed = false
        };

        library.AddBook(book);
    }
}
