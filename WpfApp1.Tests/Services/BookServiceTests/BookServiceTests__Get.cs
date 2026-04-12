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
        public void GetBoooksById_ForCurrentUser()
        {
            using var context = CreateContext();

            BookService bookService = new BookService(context);

            // add a couple of users
            context.Add(new User(1, "mike", "123"));
            context.Add(new User(2, "nick", "123"));

            // add books (user 1)
            context.Add(new Book
            {
                ID = 1,
                Title = "Book A",
                Author = "Author A",
                UserID = 1
            });

            context.Add(new Book
            {
                ID = 2,
                Title = "Book B",
                Author = "Author B",
                UserID = 1
            });

            // add books (user 2)
            context.Add(new Book
            {
                ID = 3,
                Title = "Book C",
                Author = "Author C",
                UserID = 2
            });

            context.SaveChanges();

            var result = bookService.GetBooksById(1);

            // assert
            Assert.Equal(2, result.Count());
            Assert.All(result, b => Assert.Equal(1, b.UserID));
        }

        [Fact]
        public void GetBookByTitleAndAuthor_Match()
        {
            using var context = CreateContext();

            BookService bookService = new BookService(context);

            // add a user
            context.Add(new User(1, "mike", "123"));

            // add books
            context.Add(new Book
            {
                ID = 1,
                Title = "Book A",
                Author = "Author A",
                UserID = 1
            });

            context.Add(new Book
            {
                ID = 2,
                Title = "Book B",
                Author = "Author B",
                UserID = 2
            });

            context.SaveChanges();

            var result = bookService.GetBookByTitleAndAuthor("Book B", "Author B");

            // assert
            Assert.NotNull(result);
            Assert.Equal("Book B", result.Title);
        }

        [Fact]
        public void GetBookByTitleAndAuthor_NoMatch()
        {
            using var context = CreateContext();

            BookService bookService = new BookService(context);

            // add a user
            context.Add(new User(1, "mike", "123"));

            // add books
            context.Add(new Book
            {
                ID = 1,
                Title = "Book A",
                Author = "Author A",
                UserID = 1
            });

            context.Add(new Book
            {
                ID = 2,
                Title = "Book B",
                Author = "Author B",
                UserID = 2
            });

            context.SaveChanges();

            var result = bookService.GetBookByTitleAndAuthor("Book C", "Author C");

            // assert
            Assert.Null(result);
        }

        [Fact]
        public void GetBookByTitleAndAuthor_AnyCase()
        {
            using var context = CreateContext();

            BookService bookService = new BookService(context);

            // add a user
            context.Add(new User(1, "mike", "123"));

            // add books
            context.Add(new Book
            {
                ID = 1,
                Title = "Book A",
                Author = "Author A",
                UserID = 1
            });

            context.SaveChanges();

            var result = bookService.GetBookByTitleAndAuthor("   booK a", "      AUTHOR A  ");

            // assert
            Assert.NotNull(result);
            Assert.Equal("Book A", result.Title);
        }
    }
}
