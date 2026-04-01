using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WpfApp1.Models
{
    public class User
    {
        public int ID { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // 1:M relationship
        public ICollection<Book> Books { get; set; } = [];

        public User() { }

        public User(int id, string username, string passwordHash)
        {
            ID = id;
            Username = username;
            PasswordHash = passwordHash;
        }
    }
}
