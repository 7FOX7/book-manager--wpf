using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext context;

        public BookService(AppDbContext context)
        {
            this.context = context;
        }

        public List<Book> GetBooksById(int userId)
        {
            return [.. context.Books.Where(b => b.UserID == userId)];
        }
    }
}
