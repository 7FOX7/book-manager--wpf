using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using WpfApp1.Enums;

namespace WpfApp1.Models
{
    public class Book
    {
        public int ID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Author { get; set;  } = string.Empty;

        [Required]
        public string Genre { get; set; } = string.Empty;

        [Required]
        public StatusType Status { get; set; }

        public int? Rating { get; set; }

        public string? Notes { get; set; }

        public string? CoverUrl { get; set; } 

        [Required]
        public int UserID { get; set; }

        public User? User { get; set; }

        public Book() { }

        public Book(int id, string title, string author, string genre, StatusType status, int? rating, string? notes, string? coverUrl, int userID)
        {
            ID = id;
            Title = title;
            Author = author;
            Genre = genre;
            Status = status;
            Rating = rating;
            Notes = notes;
            CoverUrl = coverUrl;
            UserID = userID;
        }
    }
}
