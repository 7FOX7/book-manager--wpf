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
        public void Register_UserAlreadyExists()
        {
            using var context = CreateContext();

            AuthService authService = new AuthService(context);

            // add a user
            context.Add(new User(1, "mike", "123"));

            context.SaveChanges();

            bool result = authService.Register("mike", "123");

            // assert
            Assert.False(result);
            Assert.Null(authService.CurrentUser); 
        }

        [Fact]
        public void Register_NoUserExists()
        {
            using var context = CreateContext();

            AuthService authService = new AuthService(context);

            // add a user
            context.Add(new User(1, "mike", "123"));

            context.SaveChanges();

            bool result = authService.Register("john", "123");

            // assert
            Assert.True(result);
            Assert.NotNull(authService.CurrentUser);
            Assert.Equal("john", authService.CurrentUser.Username);
        }
    }
}
