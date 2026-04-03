using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext context;

        public User? CurrentUser { get; private set; }

        public AuthService() { }

        public AuthService(AppDbContext context) 
        {
            this.context = context; 
        } 

        public bool Register(string username, string password)
        {
            // if a user with the same username already exists - exit
            if (context.Users.Any(u => u.Username == username))
            {
                return false;
            }

            User newUser = new() { Username = username, PasswordHash = BCrypt.Net.BCrypt.HashPassword(password) }; 

            context.Users.Add(newUser);

            context.SaveChanges();

            // set a current user
            CurrentUser = newUser; 
            return true;
        }

        public User? Login(string username, string password)
        {
            var user = context.Users.SingleOrDefault(u => u.Username == username);

            if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                return null;
            }

            // set a current user
            CurrentUser = user; 
            return user;
        }
    }
}
