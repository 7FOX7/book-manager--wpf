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
        public void UpdateBook()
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
            Assert.Equal("Book A", context.Books!.FirstOrDefault()!.Title);
            Assert.Equal("Author A", context.Books!.FirstOrDefault()!.Author);
            Assert.Equal("Genre A", context.Books!.FirstOrDefault()!.Genre);

            // UPDATE
            bool result = bookService.UpdateBook(
                new Book
                {
                    ID = 1,
                    Title = "New Book",
                    Author = "New Author",
                    Genre = "New Genre",
                }
            );

            // assert
            Assert.True(result);
            Assert.Equal("New Book", context.Books!.FirstOrDefault()!.Title);
            Assert.Equal("New Author", context.Books!.FirstOrDefault()!.Author);
            Assert.Equal("New Genre", context.Books!.FirstOrDefault()!.Genre);
        }
    }
}
