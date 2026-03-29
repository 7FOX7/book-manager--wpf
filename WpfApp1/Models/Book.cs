using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WpfApp1.Models
{
    class Book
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
    }
}
