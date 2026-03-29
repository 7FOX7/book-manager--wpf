using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WpfApp1.Models
{
    class User
    {
        public int ID { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        // 1:M relationship
        public Collection<Book> Books { get; set; } = []; 

        public User() { }

        public User(int id, string username, string password)
        {
            ID = id; 
            Username = username;
            Password = password; 
        }
    }
}
