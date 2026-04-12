using System.Collections.Generic;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public interface IBookService
    {
        List<Book> GetBooksById(int userId);

        Book? GetBookByTitleAndAuthor(string title, string author);

        bool AddBook(Book book);

        bool UpdateBook(Book book);

        bool DeleteBook(int bookId);
    }
}
