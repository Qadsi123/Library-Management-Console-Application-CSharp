using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class LibraryService : ILibraryService
{
    private List<Book> books = new List<Book>();

    private string fileName = "books.txt";

    // Add Book
    public void AddBook(Book book)
    {
        books.Add(book);

        Console.WriteLine("Book added successfully.");
    }

    // Update Book
    public void UpdateBook(int id)
    {
        Book? book = books.FirstOrDefault(b => b.Id == id);

        if (book != null)
        {
            Console.Write("Enter new title: ");
            book.Title = Console.ReadLine() ?? "";

            Console.Write("Enter new author: ");
            book.Author = Console.ReadLine() ?? "";

            Console.WriteLine("Book updated successfully.");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // Delete Book
    public void DeleteBook(int id)
    {
        Book? book = books.FirstOrDefault(b => b.Id == id);

        if (book != null)
        {
            books.Remove(book);

            Console.WriteLine("Book deleted successfully.");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // Search Book using LINQ
    public void SearchBook(string title)
    {
        var results = books
            .Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

        if (results.Any())
        {
            foreach (Book book in results)
            {
                Console.WriteLine(
                    $"ID: {book.Id}, Title: {book.Title}, Author: {book.Author}"
                );
            }
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // Borrow Book
    public void BorrowBook(int id)
    {
        Book? book = books.FirstOrDefault(b => b.Id == id);

        if (book != null)
        {
            if (!book.IsBorrowed)
            {
                book.IsBorrowed = true;
                Console.WriteLine("Book borrowed successfully.");
            }
            else
            {
                Console.WriteLine("Book is already borrowed.");
            }
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // Return Book
    public void ReturnBook(int id)
    {
        Book? book = books.FirstOrDefault(b => b.Id == id);

        if (book != null)
        {
            if (book.IsBorrowed)
            {
                book.IsBorrowed = false;
                Console.WriteLine("Book returned successfully.");
            }
            else
            {
                Console.WriteLine("Book is already available.");
            }
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // View All Books
    public void ViewAllBooks()
    {
        if (!books.Any())
        {
            Console.WriteLine("No books available.");
            return;
        }

        foreach (Book book in books)
        {
            string status = book.IsBorrowed ? "Borrowed" : "Available";

            Console.WriteLine(
                $"ID: {book.Id} | Title: {book.Title} | Author: {book.Author} | Status: {status}"
            );
        }
    }

    // Save Data to File
    public void SaveToFile()
    {
        try
        {
            List<string> lines = books.Select(book =>
                $"{book.Id}|{book.Title}|{book.Author}|{book.IsBorrowed}"
            ).ToList();

            File.WriteAllLines(fileName, lines);

            Console.WriteLine("Data saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving data: " + ex.Message);
        }
    }

    // Load Data from File
    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(fileName))
            {
                return;
            }

            string[] lines = File.ReadAllLines(fileName);

            books.Clear();

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                if (parts.Length == 4)
                {
                    Book book = new Book
                    {
                        Id = int.Parse(parts[0]),
                        Title = parts[1],
                        Author = parts[2],
                        IsBorrowed = bool.Parse(parts[3])
                    };

                    books.Add(book);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error loading data: " + ex.Message);
        }
    }
}