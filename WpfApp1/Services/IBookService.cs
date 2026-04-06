using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public interface IBookService
    {
        List<Book> GetBooksById(int userId);

        Book? GetBookByTitleAndAuthor(string title, string author);

        void AddBook(Book book);

        void UpdateBook(Book book); 

        void DeleteBook(int bookId); 
    }
}
