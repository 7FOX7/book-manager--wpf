using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WpfApp1.Models
{
    public enum StatusType
    {
        Finished = 1,

        [Display(Name = "Currently reading")]
        CurrentlyReading,

        [Display(Name = "Want to read")]
        WantToRead 
    }
}
