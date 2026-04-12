using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        public Book? GetBookByTitleAndAuthor(string title, string author)
        {
            return context.Books.FirstOrDefault(b => b.Title.ToLower() == title.Trim().ToLower() && b.Author.ToLower() == author.Trim().ToLower());
        }

        public bool AddBook(Book book)
        {
            try
            {
                context.Books.Add(book);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool UpdateBook(Book book)
        {
            try
            {
                var existingBook = context.Books.FirstOrDefault(b => b.ID == book.ID);

                if (existingBook != null)
                {
                    context.Entry(existingBook).State = EntityState.Detached;
                }

                context.Books.Update(book);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteBook(int bookId)
        {
            try
            {
                Book toDelete = context.Books.Find(bookId) ?? throw new ArgumentException($"Cannot find a book with id: {bookId}");

                context.Books.Remove(toDelete);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
