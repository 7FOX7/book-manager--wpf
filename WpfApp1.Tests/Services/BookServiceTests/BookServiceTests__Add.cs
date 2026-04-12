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
        public void AddBook()
        {
            using var context = CreateContext();

            BookService bookService = new BookService(context);

            // add a user
            context.Add(new User(1, "mike", "123"));

            context.SaveChanges();

            bool result = bookService.AddBook(
                new Book
                {
                    Title = "New Book",
                    Author = "New Author",
                    Genre = "New Genre",
                    UserID = 1
                }
            );

            // assert
            Assert.True(result);
            Assert.Equal("New Book", context.Books!.FirstOrDefault()!.Title);
        }
    }
}
