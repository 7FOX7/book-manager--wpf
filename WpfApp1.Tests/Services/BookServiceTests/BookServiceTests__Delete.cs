using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Tests.Services.BookServiceTests
{
    public partial class BookServiceTests
    {
        [Fact]
        public void DeleteBook_BookExists()
        {
            using var context = CreateContext();

            BookService bookService = new BookService(context);

            // add a user
            context.Add(new User(1, "mike", "123"));

            // add a book 
            context.Add(new Book
            {
                ID = 1,
                Title = "Book A",
                Author = "Author A",
                Genre = "Genre A",
                UserID = 1
            });

            context.SaveChanges();

            // pre check
            Assert.Equal(1, context.Books.Count());
            Assert.Equal(1, context.Books!.FirstOrDefault()!.ID);

            // DELETE
            bool result = bookService.DeleteBook(1);

            // assert
            Assert.True(result);
            Assert.Empty(context.Books);
        }

        [Fact]
        public void DeleteBook_NoBookExists()
        {
            using var context = CreateContext();

            BookService bookService = new BookService(context);

            // add a user
            context.Add(new User(1, "mike", "123"));

            // add a book 
            context.Add(new Book
            {
                ID = 1,
                Title = "Book A",
                Author = "Author A",
                Genre = "Genre A",
                UserID = 1
            });

            context.SaveChanges();

            // DELETE
            bool result = bookService.DeleteBook(2);

            // assert
            Assert.False(result);
            Assert.Equal(1, context.Books.Count());
            Assert.Equal(1, context.Books!.FirstOrDefault()!.ID);
        }
    }
}
