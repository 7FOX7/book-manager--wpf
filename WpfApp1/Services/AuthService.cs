using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    class AuthService : IAuthService
    {
        // will be used to create dbcontext (can pass any dbcontext)
        private readonly IDbContextFactory<AppDbContext> contextFactory;

        // will provide properties and methods for checking currently logged in user
        private readonly SessionManager sessionManager; 

        public AuthService(IDbContextFactory<AppDbContext> contextFactory, SessionManager sessionManager)
        {
            this.contextFactory = contextFactory;
            this.sessionManager = sessionManager;
        }

        public bool Register(string username, string password)
        {
            // context will be disposed of after usage
            using (var context = contextFactory.CreateDbContext())
            {
                if (context.Users.Any(u => u.Username == username))
                {
                    return false;
                }

                context.Users.Add(new User
                {
                    Username = username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
                });

                context.SaveChanges();
                return true;
            }
        }

        public User? Login(string username, string password)
        {
            // context will be disposed of after usage
            using (var context = contextFactory.CreateDbContext())
            {
                var user = context.Users.SingleOrDefault(u => u.Username == username);

                if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    return null;
                }

                sessionManager.SetUser(user);
                return user;
            }
        }
    }
}
