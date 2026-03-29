using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WpfApp1.Models
{
    class Status
    {
        public int ID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public Status() { }

        public Status(int id, string name)
        {
            ID = id;
            Name = name; 
        }
    }
}
