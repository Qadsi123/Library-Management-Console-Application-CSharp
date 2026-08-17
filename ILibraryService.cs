using System.Collections.Generic;
interface ILibraryService
{
    void AddBook(Book book);
    void UpdateBook(int Id);
    void DeleteBook(int Id);
    void SearchBook(string title);
    void BorrowBook(int Id);
    void ReturnBook(int Id);
    void ViewAllBooks();
    void SaveToFile();
    void LoadFromFile();
}