using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public interface IAuthService
    {
        public User? CurrentUser { get; }

        public bool Register(string username, string password);

        public User? Login(string username, string password);
    }
}
