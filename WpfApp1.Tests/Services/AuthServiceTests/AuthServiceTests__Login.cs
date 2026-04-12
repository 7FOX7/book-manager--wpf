using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Tests.Services.AuthServiceTests
{
    public partial class AuthServiceTests
    {
        [Fact]
        public void Login_WrongCredentials()
        {
            using var context = CreateContext();

            AuthService authService = new AuthService(context);

            // add a user
            context.Add(new User(1, "mike", BCrypt.Net.BCrypt.HashPassword("123")));

            context.SaveChanges();

            // wrong username
            User? result1 = authService.Login("john", "123");
            // wrong password
            User? result2 = authService.Login("mike", "222");

            // assert
            Assert.Null(result1); 
            Assert.Null(result2);
            Assert.Null(authService.CurrentUser);
        }

        [Fact]
        public void Login_CorrectCredentials()
        {
            using var context = CreateContext();

            AuthService authService = new AuthService(context);

            // add a user
            context.Add(new User(1, "mike", BCrypt.Net.BCrypt.HashPassword("123")));

            context.SaveChanges();

            // existing user
            User? result = authService.Login("mike", "123");

            // assert
            Assert.NotNull(result); 
            Assert.NotNull(authService.CurrentUser);
            Assert.Equal("mike", authService.CurrentUser.Username);
        }
    }
}
